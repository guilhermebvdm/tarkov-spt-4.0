using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;
using TRLDynamicSpawn.Helpers;
using EFT.Communications;
using HarmonyLib;
using Newtonsoft.Json;
using SPT.Common.Http;
using TRLDynamicSpawn.Models;

namespace TRLDynamicSpawn.Components
{
    public class DynamicSpawnManager : MonoBehaviour
    {
        public static DynamicSpawnManager Instance { get; private set; }
        public static bool IsGeneratingDynamicWave = false;
        public static bool IsWarmupActive = true;
        public static bool RaidInitialElitesSpawned = false;

        // ref: 021 — rastreia, por Profile.Id, o intervalo real entre "mod disparou o spawn" e "OnBotCreated
        // confirmou o bot pronto" (cobre a espera de peer do FIKA — ver 021-medir-janela-real-spawn-bot-02-spec-tech.md §1).
        // Só populado quando Settings.enablePerfInstrumentation está ligado (zero custo em uso normal).
        private static readonly Dictionary<string, float> _materializingWindows = new Dictionary<string, float>();

        // FIKA desiste de esperar peer carregar um bot em 120s (HostGameController.cs:83 do fork modded-V4).
        // 150s dá margem pra não fechar a janela um instante antes do log de timeout do FIKA aparecer.
        private const float MaterializationSafetyTimeoutSeconds = 150f;

        public static int MaterializingBotCount => _materializingWindows.Count;

        // Chamado antes de disparar TryToSpawnInZoneAndDelay no caminho de bot único.
        private static void OpenMaterializationWindow(string profileId)
        {
            if (!Settings.enablePerfInstrumentation.Value || string.IsNullOrEmpty(profileId)) return;
            _materializingWindows[profileId] = Time.realtimeSinceStartup;
        }

        // Assinado em OnBotCreated (filtra pelo Profile.Id, mesmo padrão de onLeaderCreated/onFollowerCreated)
        // e também varrido pelo monitor de hitch (Update()) pra fechar janelas órfãs que estouraram o teto
        // de segurança (bot cancelado/erro — nunca dispara OnBotCreated).
        private static void CloseMaterializationWindow(string profileId, string reason)
        {
            if (!_materializingWindows.TryGetValue(profileId, out var startedAt)) return;
            _materializingWindows.Remove(profileId);
            // ref: CR-01-03 (021) — sem gate de enableDebugLogs: a janela só existe com a instrumentação ligada,
            // e a duração é a medição do item. safety-timeout é anomalia → Warning.
            float elapsedMs = (Time.realtimeSinceStartup - startedAt) * 1000f;
            string msg = $"[TRL-DynamicSpawn][PERF-INSTR] Bot materialization window closed ({reason}): {elapsedMs:F1}ms";
            if (reason == "safety-timeout") Plugin.LogSource.LogWarning(msg);
            else Plugin.LogSource.LogInfo(msg);
        }

        // ref: 022 — pausa o disparo de ondas novas enquanto >=1 peer está entrando na raid (host/solo only).
        public static bool IsJoinPauseActive => _pendingPeerJoins > 0;

        private static int _pendingPeerJoins = 0;
        private static float _joinPauseDeadline = 0f;
        private static int _deferredWaveCount = 0;
        private static bool _joinPauseWatcherRunning = false;

        // FIKA desiste de esperar peer carregar um bot em 120s (HostGameController.cs:83 do fork modded-V4).
        // 90s é o teto acordado pra este mecanismo — menor que o do FIKA de propósito: nunca trava o host
        // por mais tempo do que o próprio FIKA já travaria sozinho.
        private const float JoinPauseSafetyTimeoutSeconds = 90f;

        public static void OnPeerJoinStarted()
        {
            _hadPeerThisRaid = true;   // ref: 029 / PA-01-02 — prazo de formação de convidado (150 s) pelo resto da raid
            _pendingPeerJoins++;
            _joinPauseDeadline = Time.time + JoinPauseSafetyTimeoutSeconds; // cada novo peer estende o teto
            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Peer conectando — pausa de ondas ativa (pendentes: {_pendingPeerJoins}).");

            TryStartJoinPauseWatcherIfNeeded();
        }

        public static void OnPeerJoinEnded(string reason)
        {
            if (_pendingPeerJoins <= 0) return;
            _pendingPeerJoins--;
            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Peer join concluído ({reason}) — pendentes: {_pendingPeerJoins}.");
        }

        // ref: PA-01-01 (review 01) — um peer que conecta ANTES do componente terminar de se injetar
        // (janela de até 30s, DynamicSpawnManagerPatch.cs:69) incrementa _pendingPeerJoins com Instance
        // == null, o watcher nunca inicia e nada decrementaria o contador — IsJoinPauseActive ficaria
        // true pro resto da raid. ref: CR-01-01 — resolvido zerando o contador no fim de Init() (esses
        // peers são os do início da raid); este helper só é chamado de OnPeerJoinStarted() com Instance != null.
        private static void TryStartJoinPauseWatcherIfNeeded()
        {
            if (_pendingPeerJoins > 0 && !_joinPauseWatcherRunning && Instance != null)
            {
                _joinPauseWatcherRunning = true;
                Instance.StartCoroutine(Instance.JoinPauseWatcherCoroutine());
            }
        }

        private IEnumerator JoinPauseWatcherCoroutine()
        {
            int lastAliveHumans = GetAliveHumanCount();
            while (_pendingPeerJoins > 0)
            {
                yield return new WaitForSeconds(1f);

                int aliveHumans = GetAliveHumanCount();
                if (aliveHumans > lastAliveHumans)
                {
                    int newlyJoined = aliveHumans - lastAliveHumans;
                    for (int i = 0; i < newlyJoined && _pendingPeerJoins > 0; i++)
                    {
                        OnPeerJoinEnded("player-alive-in-gameworld");
                    }
                }
                lastAliveHumans = aliveHumans;

                if (_pendingPeerJoins > 0 && Time.time >= _joinPauseDeadline)
                {
                    Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Pausa de join excedeu {JoinPauseSafetyTimeoutSeconds}s — retomando ondas por segurança (pendentes descartados: {_pendingPeerJoins}).");
                    _pendingPeerJoins = 0;
                }
            }

            if (_deferredWaveCount > 0 && Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Pausa de join encerrada — {_deferredWaveCount} onda(s) adiada(s) durante a pausa.");

            _deferredWaveCount = 0;
            _joinPauseWatcherRunning = false;
        }

        // ref: 025 — espera inicial por mapa e por perfil (MapSettings.DelayBeforeFirstWave); o reenchimento do aquecimento
        // tem ritmo próprio e fixo, desacoplado dessa espera (decisão do usuário em 2026-11-09).
        private const int DefaultDelayBeforeFirstWave = 30;
        private const int MaxDelayBeforeFirstWave = 120;          // faixa do painel (0 a 120, passo 10)
        private const int WarmupRepeatIntervalSeconds = 30;
        private int _delayBeforeFirstWave = DefaultDelayBeforeFirstWave;
        private int _secondsBetweenWaves = 360;
        private float _nextWaveTime = 0f;
        
        public static float NextWaveTime => Instance != null ? Instance._nextWaveTime : 0f;
        
        private string _factionDistribution = "Balanced";
        private string _activePerformancePreset = "Balanced";
        private TRLConfig _serverConfig;
        public TRLConfig ServerConfig => ServerConfigProvider.Config ?? _serverConfig;
        
        // Caching settings
        private GameWorld _gameWorld;
        private IBotCreator _botCreator;
        private BotsController _botsController;
        private Coroutine _activeWaveCoroutine;
        private Coroutine _cultistDawnCoroutine;
        private bool _sptQueueClearedThisRaid;   // ref: AUD-01-05 — instance field: the component is re-created per raid (DynamicSpawnManagerPatch.cs:60)
        private string _cachedFikaStatus;
        private BotZone _lastSelectedZone;

        // ==== ref: 026 — quantidade mínima de bots comuns vivos (reposição orientada a evento) ====
        // Campos de instância: o componente é recriado a cada raid (DynamicSpawnManagerPatch.cs:60) e StopSpawnLoops zera tudo.
        private const int DefaultMinAliveBots = 3;
        private const int MaxMinAliveBots = 10;                       // faixa do painel (0 a 10; 0 = desligado)
        private const float MinCheckDebounceSeconds = 5f;              // várias mortes seguidas = uma verificação
        private const float MinCheckRetrySeconds = 10f;                // ainda abaixo depois da reposição / pausa de join
        private const float MinSafetyPollSeconds = 15f;                // rede de segurança O(1)
        private const int MinReconcileEveryPolls = 4;                  // 4 × 15 s = reconciliação de 60 s com a contagem real
        private const float PendingExpirySeconds = 150f;               // perfil "a caminho" que nunca nasceu

        private int _minAlive = DefaultMinAliveBots;                   // PA-01-02: resolvido 1x/raid
        private int _playerCapCached;
        private bool _minCappedWarned;
        private int _commonAlive;                                      // bots comuns vivos (contagem mantida por evento)
        private readonly Dictionary<string, WildSpawnType> _pendingBots = new Dictionary<string, WildSpawnType>();
        private readonly Dictionary<string, float> _pendingSince = new Dictionary<string, float>();
        private readonly List<string> _pendingExpiredBuffer = new List<string>();
        // PA-01-01: slots comuns planejados e ainda sem perfil. Um campo por dono (onda normal / reposição) e atribuído (=)
        // no planejamento: um StopCoroutine não roda o finally do iterador, então a próxima onda sobrescreve o valor velho.
        private int _plannedCommonWave;
        private int _plannedCommonReplenish;
        private int PlannedCommon => _plannedCommonWave + _plannedCommonReplenish;
        private bool _firstWaveDispatched;
        private bool _minCheckScheduled;
        private Coroutine _replenishCoroutine;

        public void Init(GameWorld gameWorld, IBotCreator botCreator, BotsController botsController)
        {
            Instance = this;
            _gameWorld = gameWorld;
            _botCreator = botCreator;
            _botsController = botsController;

            ZoneCache.Initialize();
            if (_botsController?.BotSpawner != null)
            {
                _botsController.BotSpawner.OnBotCreated += OnBotCreatedSafetySnap;
                _botsController.BotSpawner.OnBotRemoved += OnCommonBotRemoved;   // ref: 026 — Assembly-CSharp/EFT/BotSpawner.cs:204/:672
            }
            StartCoroutine(FetchServerConfigAndStart());
            _cultistDawnCoroutine = StartCoroutine(CultistDawnEvacuationWatcher());

            // ref: PA-01-01 + CR-01-01 (022) — peers que conectaram antes do componente existir são os do início da
            // raid (tela de carregamento), não join em andamento: descartar o contador evita pausa presa (PA-01-01)
            // e atraso/aviso falso em coop normal, sem perder o evento em silêncio (spec 022 §corner cases).
            if (_pendingPeerJoins > 0)
            {
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] {_pendingPeerJoins} peer(s) conectado(s) antes da inicialização — tratados como início de raid, sem pausa de ondas.");
                _pendingPeerJoins = 0;
                _joinPauseDeadline = 0f;
            }
        }

        private void OnDestroy()
        {
            if (_botsController?.BotSpawner != null)
            {
                _botsController.BotSpawner.OnBotCreated -= OnBotCreatedSafetySnap;
            }
            if (_cultistDawnCoroutine != null)
            {
                StopCoroutine(_cultistDawnCoroutine);
                _cultistDawnCoroutine = null;
            }
        }

        // PERF-INSTR AUD-018-02 — temporary, remove after validation (item 018).
        // Monitor de quadro travado: zero alocação/log a não ser no raro caso de detectar um
        // quadro acima do limite configurado — ref: CR-018-01, spt-performance-analysis §6.
        private void Update()
        {
            if (!Settings.enablePerfInstrumentation.Value) return;

            float deltaMs = Time.unscaledDeltaTime * 1000f;
            if (deltaMs >= Settings.hitchThresholdMs.Value)
            {
                // ref: 021 — reporta tanto a chamada síncrona quanto a janela real de materialização
                // (cobre a espera de peer do FIKA no host)
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn][PERF-INSTR] Frame hitch: {deltaMs:F1}ms at t={Time.realtimeSinceStartup:F2}s (SyncCall={IsGeneratingDynamicWave}, MaterializingBots={MaterializingBotCount})");
            }

            // ref: 021 — varredura de segurança: fecha janelas órfãs (bot nunca criado — cancelado/erro)
            // sem precisar de evento. Dict pequeno (limitado a bots em voo, tipicamente < 10) — custo
            // desprezível mesmo todo frame, e só roda com a instrumentação ligada (mesmo gate acima).
            if (_materializingWindows.Count > 0)
            {
                float now = Time.realtimeSinceStartup;
                List<string> expired = null;
                foreach (var kv in _materializingWindows)
                {
                    if (now - kv.Value >= MaterializationSafetyTimeoutSeconds)
                    {
                        (expired ??= new List<string>()).Add(kv.Key);
                    }
                }
                if (expired != null)
                {
                    foreach (var profileId in expired)
                    {
                        CloseMaterializationWindow(profileId, "safety-timeout");
                    }
                }
            }
        }

        public static Dictionary<string, List<Vector3Model>> PmcSpawns = new();
        public static Dictionary<string, List<Vector3Model>> ScavSpawns = new();
        public static Dictionary<string, List<Vector3Model>> SniperSpawns = new();

        public static readonly HashSet<string> AllowedSniperZones = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public static readonly HashSet<string> BlockedSniperZones = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static bool IsSniperZoneBlocked(string zoneName)
        {
            if (string.IsNullOrEmpty(zoneName)) return false;
            return BlockedSniperZones.Contains(zoneName);
        }

        public static bool IsSniperZoneAllowed(string zoneName)
        {
            if (AllowedSniperZones.Count == 0) return false;
            if (string.IsNullOrEmpty(zoneName)) return false;
            return AllowedSniperZones.Contains(zoneName);
        }

        private static readonly System.Reflection.FieldInfo _maxPersonsField = AccessTools.Field(typeof(BotZone), "_maxPersons");

        public static void ClearStaticState()
        {
            PmcSpawns.Clear();
            ScavSpawns.Clear();
            SniperSpawns.Clear();
            AllowedSniperZones.Clear();
            BlockedSniperZones.Clear();
            IsGeneratingDynamicWave = false;
            IsWarmupActive = true;
            RaidInitialElitesSpawned = false;
            ZoneCache.Clear();
            LoSCache.Clear();
            _materializingWindows.Clear(); // ref: 021 — estado raid-scoped, não pode vazar pra próxima raid
            _pendingPeerJoins = 0; // ref: 022 — idem; a coroutine watcher morre sozinha com o GameObject destruído
            _deferredWaveCount = 0;
            _joinPauseWatcherRunning = false;
            _hadPeerThisRaid = false;   // ref: 029
            TRLDynamicSpawn.Patches.TryToSpawnInZoneAndDelayPatch.LastChosenPoint = null;   // ref: CR-01-02 (029)
            CustomSpawnRegistry.Clear();   // ref: 028 — solta as referências a BotZone da raid
        }
        
        private IEnumerator FetchServerConfigAndStart()
        {
            if (FikaHelper.IsClient())
            {
                Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] Client peer detected. Spawning is managed by the host. Disabling manager loop.");
                yield break;
            }


            try 
            {
                // ref: AUD-01-01 — same HTTP response as ServerConfigProvider (1 fetch per raid), private copy
                // because the preset modifiers below mutate _serverConfig (NR-6).
                // bypassBackoff: this is the raid's one-shot consumer — an earlier failure by another reader
                // must not deny its single attempt (PA-01-02). Cache hit → no HTTP.
                string json = ServerConfigProvider.GetConfigJson(bypassBackoff: true);
                if (string.IsNullOrEmpty(json))
                    throw new InvalidOperationException("ServerConfig unavailable (see provider warning).");
                _serverConfig = JsonConvert.DeserializeObject<TRLConfig>(json);
                _factionDistribution = !string.IsNullOrEmpty(_serverConfig.FactionDistribution) ? _serverConfig.FactionDistribution : _serverConfig.ActivePreset;
                if (string.IsNullOrEmpty(_factionDistribution)) _factionDistribution = "Balanced";

                // Handle Random Faction Distribution Selection
                if (_factionDistribution == "Random")
                {
                    string[] availablePresets = { "Balanced", "PMC War", "Scav Infestation", "Quiet Raid", "Warzone" };
                    _factionDistribution = availablePresets[UnityEngine.Random.Range(0, availablePresets.Length)];
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Aleatorio rolled faction distribution: {_factionDistribution}");
                }

                _activePerformancePreset = Settings.activePerformancePreset?.Value;
                if (string.IsNullOrEmpty(_activePerformancePreset) || _activePerformancePreset == "default")
                {
                    _activePerformancePreset = _serverConfig.ActivePreset ?? "Balanced";
                }

                string currentMapName = GetCurrentMapName();
                _delayBeforeFirstWave = GetDelayBeforeFirstWaveForMap(currentMapName, out _);
                _secondsBetweenWaves = GetSecondsBetweenWavesForMap(currentMapName);
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Connected to Server. Faction Distribution: {_factionDistribution} | Performance Preset: {_activePerformancePreset}");

                // Apply Faction Distribution Modifiers
                if (_factionDistribution == "Quiet Raid")
                {
                    if (_serverConfig.EliteConfig != null)
                    {
                        _serverConfig.EliteConfig.Usec.MaxGroupSize = Mathf.Min(_serverConfig.EliteConfig.Usec.MaxGroupSize, 2);
                        _serverConfig.EliteConfig.Bear.MaxGroupSize = Mathf.Min(_serverConfig.EliteConfig.Bear.MaxGroupSize, 2);
                        _serverConfig.EliteConfig.Scav.MaxGroupSize = Mathf.Min(_serverConfig.EliteConfig.Scav.MaxGroupSize, 2);
                    }
                }
                else if (_factionDistribution == "Warzone")
                {
                    if (_serverConfig.EliteConfig != null)
                    {
                        _serverConfig.EliteConfig.RandomRaiderGroup = true;
                        _serverConfig.EliteConfig.RandomRaiderGroupChance = 30;
                        _serverConfig.EliteConfig.RandomRogueGroup = true;
                        _serverConfig.EliteConfig.RandomRogueGroupChance = 30;
                    }
                }
                else if (_factionDistribution == "PMC War")
                {
                    if (_serverConfig.EliteConfig != null)
                    {
                        _serverConfig.EliteConfig.Usec.GroupChance = 80;
                        _serverConfig.EliteConfig.Bear.GroupChance = 80;
                        _serverConfig.EliteConfig.Usec.MaxGroupSize += 1;
                        _serverConfig.EliteConfig.Bear.MaxGroupSize += 1;
                    }
                }
                else if (_factionDistribution == "Scav Infestation")
                {
                    if (_serverConfig.EliteConfig != null)
                    {
                        _serverConfig.EliteConfig.Scav.GroupChance = 90;
                        _serverConfig.EliteConfig.Scav.MaxGroupSize += 2;
                    }
                }

                if (_serverConfig.CustomSpawnsConfig != null)
                {
                    if (_serverConfig.CustomSpawnsConfig.EnableCustomPmcSpawns)
                    {
                        string pmcJson = RequestHandler.GetJson("/trldynamicspawn/getPmcSpawns");
                        PmcSpawns = JsonConvert.DeserializeObject<Dictionary<string, List<Vector3Model>>>(pmcJson);
                    }
                    if (_serverConfig.CustomSpawnsConfig.EnableCustomScavSpawns)
                    {
                        string scavJson = RequestHandler.GetJson("/trldynamicspawn/getScavSpawns");
                        ScavSpawns = JsonConvert.DeserializeObject<Dictionary<string, List<Vector3Model>>>(scavJson);
                    }
                    if (_serverConfig.CustomSpawnsConfig.EnableCustomSniperSpawns)
                    {
                        string sniperJson = RequestHandler.GetJson("/trldynamicspawn/getSniperSpawns");
                        SniperSpawns = JsonConvert.DeserializeObject<Dictionary<string, List<Vector3Model>>>(sniperJson);
                    }

                    // ref: 028 — registro de pontos próprios da raid (somados aos do jogo no nascimento, seguidores e teleporte)
                    if (_botsController?.BotSpawner != null)
                    {
                        var cs = _serverConfig.CustomSpawnsConfig;
                        CustomSpawnRegistry.Build(_botsController.BotSpawner, MapNameHelper.Normalize(GetCurrentMapName()),
                            cs.EnableCustomPmcSpawns ? PmcSpawns : null,
                            cs.EnableCustomScavSpawns ? ScavSpawns : null,
                            cs.EnableCustomSniperSpawns ? SniperSpawns : null);
                    }
                }

                // Pre-populate SPT Bot Creator Backup target for PMCs to resolve profile generation empty queues
                if (_botCreator != null)
                {
                    // ref: AUD-01-04 / AC-X2 / CR-01-01 — AddToTargetBackup is NOT "request N profiles now": it registers a
                    // STANDING cache level per (role, difficulty) that SPT keeps replenished for the whole raid (GClass684.cs:258-263
                    // registers the key only if absent; a 5 s timer refills it, GClass684.cs:129-192). The level is configurable
                    // (was fixed 30/30). assault/marksman are NOT registered here: vanilla already holds them at 8 per difficulty
                    // (GClass684.cs:113-118) and a second call for the same key is a no-op.
                    int preload = Settings.initialProfilePreload.Value;
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Registering standing PMC profile cache levels (USEC/BEAR normal = {preload}; Scav levels are vanilla's 8/difficulty) + Rogues/Goons per config...");
                    _botCreator.AddToTargetBackup(BotDifficulty.normal, WildSpawnType.pmcUSEC, preload);
                    _botCreator.AddToTargetBackup(BotDifficulty.normal, WildSpawnType.pmcBEAR, preload);
                    if (_serverConfig?.EliteConfig?.Rogues != null && _serverConfig.EliteConfig.Rogues.Enable)
                    {
                        _botCreator.AddToTargetBackup(BotDifficulty.normal, WildSpawnType.exUsec, 10);
                    }
                    if (_serverConfig?.EliteConfig?.BossKnight != null && _serverConfig.EliteConfig.BossKnight.Enable)
                    {
                        _botCreator.AddToTargetBackup(BotDifficulty.normal, WildSpawnType.bossKnight, 5);
                        _botCreator.AddToTargetBackup(BotDifficulty.normal, WildSpawnType.followerBigPipe, 5);
                        _botCreator.AddToTargetBackup(BotDifficulty.normal, WildSpawnType.followerBirdEye, 5);
                    }
                }

                // Ajusta as waves de boss originais do vanilla baseado nas configurações recebidas do servidor
                AdjustVanillaBossWaves();

                // Inicializa e sorteia individualmente cada zona de sniper física da raid
                InitializeSniperZonesForRaid(GetCurrentMapName());
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error fetching config from server: {ex.Message}");
                _serverConfig = new TRLConfig(); // Fallback
            }

            // ref: 026 / PA-01-02 / PA-01-04 — mínimo, teto e contagem inicial resolvidos uma vez por raid; rede de segurança
            ResolveMinAliveOncePerRaid();
            StartCoroutine(MinAliveSafetyLoop());   // ref: CR-01-01 (026) — morre no StopAllCoroutines de StopSpawnLoops

            yield return StartCoroutine(SpawnHordeLoop());
        }

        private void ClearSptQueue()
        {
            if (Singleton<BotEventHandler>.Instantiated)
            {
                Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] Clearing pending/stuck bot profile creation queue in SPT...");
                Singleton<BotEventHandler>.Instance.StopBotSpawn();
            }
        }

        private int GetSecondsBetweenWavesForMap(string mapName)
        {
            int seconds = 360;
            var mapSettings = MapNameHelper.GetMapSettings(_serverConfig, mapName);
            if (mapSettings != null && mapSettings.SecondsBetweenWaves > 0)
            {
                seconds = mapSettings.SecondsBetweenWaves;
            }
            else if (_serverConfig?.MapTimers != null && _serverConfig.MapTimers.ContainsKey("global") && _serverConfig.MapTimers["global"].SecondsBetweenWaves > 0)
            {
                seconds = _serverConfig.MapTimers["global"].SecondsBetweenWaves;
            }

            if (_factionDistribution == "Quiet Raid")
            {
                seconds = (int)(seconds * 1.5f);
            }
            else if (_factionDistribution == "Warzone")
            {
                seconds = (int)(seconds * 0.5f);
            }

            return seconds;
        }

        // ref: 025 — fonte única: MapSettings do perfil em uso (GetMapSettings já aplica F12 > servidor e os apelidos de mapa).
        // A seção antiga mapTimers NÃO é lida para isto: o modelo do servidor a recria com 60 s por mapa.
        private int GetDelayBeforeFirstWaveForMap(string mapName, out string source)
        {
            var ms = MapNameHelper.GetMapSettings(_serverConfig, mapName);
            if (ms == null)
            {
                source = "padrão (mapa sem configuração)";
                return DefaultDelayBeforeFirstWave;
            }

            int v = ms.DelayBeforeFirstWave;
            int clamped = Mathf.Clamp(v, 0, MaxDelayBeforeFirstWave);
            if (clamped != v)
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Espera inicial de '{mapName}' fora da faixa ({v}); usando {clamped}.");
            source = "configuração do mapa (painel)";
            return clamped;
        }

        public int GetRealAliveBotsCount()
        {
            if (_botsController == null || _botsController.Bots == null || _botsController.Bots.BotOwners == null)
                return 0;

            int count = 0;
            var botArray = _botsController.Bots.BotOwners.ToArray();
            for (int i = 0; i < botArray.Length; i++)
            {
                var b = botArray[i];
                if (b != null && b.GetPlayer != null && b.HealthController != null && b.HealthController.IsAlive)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Alive human players (host + Fika guests), ignoring bots and the headless "player".
        /// ref: AUD-01-06 — waves are only computed while someone is alive to spawn for.
        /// ref: Assembly-CSharp/EFT/GameWorld.cs:556 (AllAlivePlayersList : List&lt;Player&gt;)
        /// </summary>
        public int GetAliveHumanCount()
        {
            if (_gameWorld == null) return 0;
            var list = _gameWorld.AllAlivePlayersList;
            if (list == null) return 0;
            int n = 0;
            for (int i = 0; i < list.Count; i++)
            {
                var p = list[i];
                if (p == null || p.IsAI || IsHeadlessPlayer(p)) continue;
                if (p.HealthController != null && p.HealthController.IsAlive) n++;
            }
            return n;
        }

        /// <summary>
        /// Raid end (called by RaidLifecycle.OnRaidEnd from the first end hook that fires). Stops every spawn coroutine
        /// of this manager and resets the static flags. ref: AUD-01-06
        /// </summary>
        public static void StopSpawnLoops()
        {
            // Static flags FIRST: called from the GameWorld.OnDestroy prefix, the manager (same GameObject) may already
            // be destroyed (Unity fake-null) and the early return below would skip the reset. ref: PA-01-06
            IsGeneratingDynamicWave = false;
            IsWarmupActive = false;
            RaidInitialElitesSpawned = false;
            AllowedSniperZones.Clear();
            BlockedSniperZones.Clear();
            TRLDynamicSpawn.Patches.TryToSpawnInZoneAndDelayPatch.LastChosenPoint = null;   // ref: CR-01-02 (029)
            if (Instance == null) return;
            if (Instance._botsController?.BotSpawner != null)
            {
                Instance._botsController.BotSpawner.OnBotCreated -= Instance.OnBotCreatedSafetySnap;
                Instance._botsController.BotSpawner.OnBotRemoved -= Instance.OnCommonBotRemoved;   // ref: 026
            }
            Instance.StopAllCoroutines();   // SpawnHordeLoop, FetchServerConfigAndStart, ProcessWave, SpawnGroupBotsCoroutine
            Instance._activeWaveCoroutine = null;
            Instance.ResetMinAliveState();   // ref: 026
            Instance.ResetGroupFormationState();   // ref: 029 / PA-02-02 — handlers de formação e de chefe
        }

        // ref: 024 — a lista de roles controlados pelo mod (assault, cursedAssault, pmcUSEC, pmcBEAR) passou para
        // SpawnPointHelper.IsNormalBotRole/IsSpecialRole, fonte única também usada pelo BotDespawnManager.

        /// <summary>
        /// Conta bots vivos que NÃO são controlados pelo TRL-DynamicSpawn
        /// (bosses, guards/followers, rogues, raiders, cultistas, snipers, etc.).
        /// </summary>
        public int GetSpecialBotsCount()
        {
            if (_gameWorld?.RegisteredPlayers == null) return 0;
            return _gameWorld.RegisteredPlayers.Count(p =>
                p.IsAI &&
                p.HealthController != null &&
                p.HealthController.IsAlive &&
                p.Profile?.Info?.Settings != null &&
                SpawnPointHelper.IsSpecialRole(p.Profile.Info.Settings.Role));
        }

        /// <summary>
        /// Detecta se o mod SAIN está presente na sessão.
        /// </summary>
        private static bool? _cachedIsSainInstalled = null;
        public static bool IsSainInstalled()
        {
            if (_cachedIsSainInstalled.HasValue) return _cachedIsSainInstalled.Value;
            try
            {
                if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("me.sol.sain") ||
                    BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("SAIN"))
                {
                    _cachedIsSainInstalled = true;
                    return true;
                }

                var assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
                bool found = assemblies.Any(a => a.GetName().Name.StartsWith("SAIN", StringComparison.OrdinalIgnoreCase));
                _cachedIsSainInstalled = found;
                return found;
            }
            catch
            {
                _cachedIsSainInstalled = false;
                return false;
            }
        }

        /// <summary>
        /// Amostragem ponderada de dificuldade com base nas porcentagens do painel Web.
        /// </summary>
        public BotDifficulty GetRandomDifficulty(Dictionary<string, double> diffWeights)
        {
            if (diffWeights == null || diffWeights.Count == 0) return BotDifficulty.normal;

            double easy = diffWeights.TryGetValue("easy", out double e) ? e : 0;
            double normal = diffWeights.TryGetValue("normal", out double n) ? n : 0;
            double hard = diffWeights.TryGetValue("hard", out double h) ? h : 0;
            double impossible = diffWeights.TryGetValue("impossible", out double imp) ? imp : 0;

            double totalWeight = easy + normal + hard + impossible;
            if (totalWeight <= 0) return BotDifficulty.normal;

            double roll = UnityEngine.Random.Range(0f, (float)totalWeight);
            if (roll < easy) return BotDifficulty.easy;
            roll -= easy;
            if (roll < normal) return BotDifficulty.normal;
            roll -= normal;
            if (roll < hard) return BotDifficulty.hard;
            return BotDifficulty.impossible;
        }

        /// <summary>
        /// Retorna o teto dinâmico de bots = playerCap + bots especiais vivos.
        /// Garante que PMCs e Scavs sempre tenham suas cotas completas.
        /// </summary>
        public int GetDynamicCap(string mapName)
        {
            int playerCap = Settings.GetMapCap(mapName);
            int specialBots = GetSpecialBotsCount();
            return playerCap + specialBots;
        }

        /// <summary>
        /// Aplica o teto dinâmico no motor do EFT (BotsController, BotSpawner, ZonesLeaveController).
        /// Chamado a cada wave e a cada ciclo do SpawnHordeLoop.
        /// </summary>
        private void ApplyDynamicMaxBot(int dynamicCap)
        {
            if (_botsController == null) return;
            _botsController.MaxCount = dynamicCap;
            _botsController.BotSpawner?.SetMaxBots(dynamicCap);
            _botsController.ZonesLeaveController?.SetMaxBots(dynamicCap);
        }

        private IEnumerator SpawnHordeLoop()
        {
            // 0. Checagem de desativação global de bots via RaidSettings (AI amount = "None" / EBotAmount.NoBots)
            try
            {
                var app = Comfort.Common.Singleton<ClientApplication<ISession>>.Instance as TarkovApplication;
                if (app != null)
                {
                    var field = typeof(TarkovApplication).GetField("_raidSettings", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    var raidSettings = field?.GetValue(app) as RaidSettings;
                    if (raidSettings != null && (raidSettings.BotSettings.BotAmount == EFT.Bots.EBotAmount.NoBots || raidSettings.WavesSettings.BotAmount == EFT.Bots.EBotAmount.NoBots))
                    {
                        Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] AI Amount set to 'None' (NoBots) in Raid Settings. DynamicSpawn is DISABLED for this raid.");
                        IsWarmupActive = false;
                        yield break;
                    }
                }
            }
            catch (System.Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error checking RaidSettings BotAmount: {ex.Message}");
            }

            // 1. Janela Vanilla Inicial (DelayBeforeFirstWave configurável)
            IsWarmupActive = true;

            string mapName = GetCurrentMapName();
            _delayBeforeFirstWave = GetDelayBeforeFirstWaveForMap(mapName, out string delaySource);

            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Initial Vanilla Window active. Waiting {_delayBeforeFirstWave}s for native bosses/snipers before taking control... (mapa={mapName}, perfil={_activePerformancePreset}, origem={delaySource})");   // ref: 025
            _nextWaveTime = Time.time + _delayBeforeFirstWave;

            if (_delayBeforeFirstWave > 0)
            {
                yield return new WaitForSeconds(_delayBeforeFirstWave);
            }

            // 2. Trava do Spawn Vanilla após o atraso inicial
            IsWarmupActive = false;
            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Initial {_delayBeforeFirstWave}s elapsed. Vanilla normal spawns LOCKED. DynamicSpawn taking 100% control.");

            // 3. Loop Contínuo do Mod (Warmup lendo DelayBeforeFirstWave <-> Cooldown de Horda)
            while (true)
            {
                string currentMap = GetCurrentMapName();
                int playerCap = Settings.GetMapCap(currentMap);
                int dynamicCap = GetDynamicCap(currentMap);
                ApplyDynamicMaxBot(dynamicCap);

                int aliveRealBots = GetRealAliveBotsCount();
                _secondsBetweenWaves = GetSecondsBetweenWavesForMap(currentMap);
                int warmupInterval = WarmupRepeatIntervalSeconds;   // ref: 025 — desacoplado da espera inicial

                // ESTÁGIO A: Se os BOTS REALMENTE VIVOS forem menores que o dynamicCap, roda o Warmup com o intervalo configurado
                if (aliveRealBots < dynamicCap)
                {
                    int warmupAttempt = 1;
                    while (true)
                    {
                        yield return new WaitForSeconds(1f);

                        // ref: AUD-01-06 / AC-X3 — no human alive → nothing to spawn for. Stop the wave in flight
                        // (the child SpawnGroupBotsCoroutine finishes its current group — Unity limitation) and keep
                        // re-checking; the raid is ending anyway.
                        if (GetAliveHumanCount() == 0)
                        {
                            if (_activeWaveCoroutine != null) { StopCoroutine(_activeWaveCoroutine); _activeWaveCoroutine = null; }
                            IsGeneratingDynamicWave = false;
                            _nextWaveTime = 0f;
                            yield return new WaitForSeconds(5f);
                            continue;
                        }

                        // ref: AUD-01-05 — ONE clean-up of the SPT creation queue per raid (item 006 intent preserved).
                        // It used to run every 1 s here: BotEventHandler.StopBotSpawn() cancels EVERY BotCreationDataClass
                        // in flight (vanilla and the mod's own) → Create returns null → 44 NRE/raid in TrySpawnFreeInner.
                        if (!_sptQueueClearedThisRaid)
                        {
                            _sptQueueClearedThisRaid = true;
                            ClearSptQueue();
                        }

                        currentMap = GetCurrentMapName();
                        playerCap = Settings.GetMapCap(currentMap);
                        dynamicCap = GetDynamicCap(currentMap);
                        ApplyDynamicMaxBot(dynamicCap);
                        aliveRealBots = GetRealAliveBotsCount();
                        warmupInterval = WarmupRepeatIntervalSeconds;   // ref: 025

                        if (aliveRealBots >= dynamicCap)
                        {
                            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Map is 100% full of REAL alive bots ({aliveRealBots}/{dynamicCap} | playerCap={playerCap}). Stopping {warmupInterval}s Warmup loop.");
                            break;
                        }

                        // ref: 022 — suspende o disparo de onda nova (inclusive o próprio retrigger) enquanto
                        // um peer está entrando. Ondas já em StartCoroutine(ProcessWave(...)) anteriores
                        // continuam normalmente — esta checagem só impede que UMA NOVA comece.
                        if (IsJoinPauseActive)
                        {
                            _deferredWaveCount++;
                            if (Settings.enableDebugLogs.Value)
                                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Warmup Wave suspenso — jogador entrando na partida ({_pendingPeerJoins} pendente(s), {_deferredWaveCount} onda(s) adiada(s) até agora).");
                            yield return new WaitForSeconds(1f);
                            continue;
                        }

                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Map needs bots (REAL Alive: {aliveRealBots}/{dynamicCap} | playerCap={playerCap}). Triggering {warmupInterval}s Warmup Wave (Attempt {warmupAttempt})...");

                        if (_activeWaveCoroutine != null) StopCoroutine(_activeWaveCoroutine);
                        bool isFirstWave = (warmupAttempt == 1);
                        _activeWaveCoroutine = StartCoroutine(ProcessWave(isFirstWave));
                        _firstWaveDispatched = true;   // ref: 026 — porta da reposição do mínimo
                        _nextWaveTime = Time.time + warmupInterval;

                        bool capReachedEarly = false;
                        for (int elapsed = 0; elapsed < warmupInterval; elapsed++)
                        {
                            yield return new WaitForSeconds(1f);

                            // ref: CR-01-02 / AC-X3 — reach the wave in flight within 1 s, not after warmupInterval:
                            // stop it here and fall through (capReachedEarly stays false → warmupAttempt++ → top of the
                            // inner while → the pause branch takes over with its 5 s re-check).
                            if (GetAliveHumanCount() == 0)
                            {
                                if (_activeWaveCoroutine != null) { StopCoroutine(_activeWaveCoroutine); _activeWaveCoroutine = null; }
                                _plannedCommonWave = 0;   // ref: 026 — onda parada: o finally do iterador não roda
                                IsGeneratingDynamicWave = false;
                                _nextWaveTime = 0f;
                                break;
                            }

                            currentMap = GetCurrentMapName();
                            playerCap = Settings.GetMapCap(currentMap);
                            dynamicCap = GetDynamicCap(currentMap);
                            ApplyDynamicMaxBot(dynamicCap);
                            aliveRealBots = GetRealAliveBotsCount();

                            if (aliveRealBots >= dynamicCap)
                            {
                                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Max cap reached early with REAL alive bots ({aliveRealBots}/{dynamicCap} | playerCap={playerCap}) at {elapsed + 1}s during Warmup. Interrupting {warmupInterval}s timer immediately.");
                                capReachedEarly = true;
                                break;
                            }
                        }

                        if (capReachedEarly)
                        {
                            break;
                        }

                        warmupAttempt++;
                    }
                }

                // ESTÁGIO B: Mapa 100% cheio de BOTS REAIS -> Entra no Cooldown Longo (SecondsBetweenWaves, ex: 600s)
                currentMap = GetCurrentMapName();
                playerCap = Settings.GetMapCap(currentMap);
                dynamicCap = GetDynamicCap(currentMap);
                ApplyDynamicMaxBot(dynamicCap);
                aliveRealBots = GetRealAliveBotsCount();
                _secondsBetweenWaves = GetSecondsBetweenWavesForMap(currentMap);

                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Map is 100% full with REAL alive bots ({aliveRealBots}/{dynamicCap} | playerCap={playerCap} | specialBots={GetSpecialBotsCount()}). Wave Cooldown active for '{currentMap}'. Next Warmup check in {_secondsBetweenWaves}s...");
                _nextWaveTime = Time.time + _secondsBetweenWaves;

                float waitNormal = Mathf.Max(1f, _secondsBetweenWaves);
                yield return new WaitForSeconds(waitNormal);
            }
        }

        private class DummyToken : GInterface22
        {
            private System.Threading.CancellationTokenSource _cts = new System.Threading.CancellationTokenSource();
            public System.Threading.CancellationToken GetCancelToken()
            {
                return _cts.Token;
            }
        }


        private string GetCurrentMapName()
        {
            if (_gameWorld.MainPlayer != null && !string.IsNullOrEmpty(_gameWorld.MainPlayer.Location))
                return _gameWorld.MainPlayer.Location;
            
            var anyPlayer = _gameWorld.RegisteredPlayers.OfType<Player>().FirstOrDefault(p => p != null && !string.IsNullOrEmpty(p.Location));
            return anyPlayer != null ? anyPlayer.Location : "factory4_day";
        }

        // ref: 026 — replenish=true: reposição do mínimo de bots comuns (sem bosses/Raiders/Rogues, limitada a slotLimit,
        // somando os bots "a caminho" por tipo antes do déficit). A onda normal (replenish=false) segue como antes.
        private IEnumerator ProcessWave(bool isFirstWave, int slotLimit = int.MaxValue, bool replenish = false)
        {
            // ref: CR-01-03 — `_isSpawningWave` removed (dead field, never read); `_activeWaveCoroutine != null` is the real gate.
            // ref: 026 / PA-01-01 — a reserva deste dono começa zerada (um StopCoroutine da onda anterior não roda o finally)
            if (replenish) _plannedCommonReplenish = 0; else _plannedCommonWave = 0;

            string currentMap = GetCurrentMapName();
            int playerCap = Settings.GetMapCap(currentMap);
            int specialBots = GetSpecialBotsCount();
            int dynamicCap = playerCap + specialBots;
            ApplyDynamicMaxBot(dynamicCap);

            int aliveBots = GetRealAliveBotsCount();
            int availableSlots = Mathf.Max(0, dynamicCap - aliveBots);
            availableSlots = Mathf.Min(availableSlots, slotLimit);   // ref: 026 — reposição só cobre o que falta para o mínimo

            if (Settings.enableDebugLogs.Value)   // ref: AUD-01-07
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Calculating Wave{(replenish ? " (min-alive replenish)" : "")}: PlayerCap={playerCap}, SpecialBots={specialBots}, DynamicCap={dynamicCap}, Alive={aliveBots}, Available={availableSlots}");

            // ref: AUD-01-04 / CR-01-01 — the fixed 10/10/10 'normal' AddToTargetBackup per wave was removed: the key
            // (role, normal) is already registered at raid start, so those calls were no-ops (GClass684.cs:260).

            if (availableSlots <= 0)
            {
                // ref: 026 — a reposição pode tentar a cada 10 s com o teto ocupado por especiais: log só com debug
                if (!replenish || Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] No slots available for this wave. Skipping.");
                yield break;
            }

            List<Tuple<SpawnGroupData, BotZone>> spawnList = new List<Tuple<SpawnGroupData, BotZone>>();

            // ======================================
            // PROCESS ELITES / BOSSES (Handled by vanilla now, skipping manual queue)
            // ======================================
            var mapName = currentMap.ToLower();
            var eliteConfig = _serverConfig?.EliteConfig;

            // Group Splitting Local Function
            void GenerateAndEnqueueGroups(WildSpawnType role, BotDifficulty diff, int totalSlots, EliteLocationInfo info, BotZone overrideZone = null)
            {
                int slotsRemaining = totalSlots;
                while (slotsRemaining > 0)
                {
                    int groupSize = 1;
                    if (info != null && info.GroupChance > 0 && UnityEngine.Random.Range(1, 101) <= info.GroupChance)
                    {
                        int maxSize = Mathf.Max(2, info.MaxGroupSize);
                        groupSize = UnityEngine.Random.Range(2, maxSize + 1);
                    }
                    if (groupSize > slotsRemaining) groupSize = slotsRemaining;

                    var gData = new SpawnGroupData
                    {
                        Role = role,
                        Difficulty = diff,
                        GroupSize = groupSize,
                        Info = info
                    };

                    BotZone zoneToUse = overrideZone ?? GetHotzone(info, mapName, role);
                    spawnList.Add(new Tuple<SpawnGroupData, BotZone>(gData, zoneToUse));
                    slotsRemaining -= groupSize;
                }
            }

            // ref: 031 — grupos de PMC mistos. Líder sorteado do saco (peso pelos restantes); os ajustes da facção do LÍDER
            // decidem tamanho (mesma regra de GenerateAndEnqueueGroups) e zona; demais membros sorteados livremente do saco.
            void GenerateAndEnqueueMixedPmcGroups(int bearLeft, int usecLeft, BotDifficulty diff)
            {
                while (bearLeft + usecLeft > 0)
                {
                    bool leaderBear = UnityEngine.Random.Range(0, bearLeft + usecLeft) < bearLeft;
                    WildSpawnType leader = leaderBear ? WildSpawnType.pmcBEAR : WildSpawnType.pmcUSEC;
                    if (leaderBear) bearLeft--; else usecLeft--;
                    var info = leaderBear ? eliteConfig?.Bear : eliteConfig?.Usec;

                    int groupSize = 1;
                    if (info != null && info.GroupChance > 0 && UnityEngine.Random.Range(1, 101) <= info.GroupChance)
                    {
                        int maxSize = Mathf.Max(2, info.MaxGroupSize);
                        groupSize = UnityEngine.Random.Range(2, maxSize + 1);
                    }
                    groupSize = Mathf.Min(groupSize, 1 + bearLeft + usecLeft);

                    var roles = new List<WildSpawnType>(groupSize) { leader };
                    for (int m = 1; m < groupSize; m++)
                    {
                        bool bear = UnityEngine.Random.Range(0, bearLeft + usecLeft) < bearLeft;
                        roles.Add(bear ? WildSpawnType.pmcBEAR : WildSpawnType.pmcUSEC);
                        if (bear) bearLeft--; else usecLeft--;
                    }

                    var gData = new SpawnGroupData { Role = leader, Difficulty = diff, GroupSize = groupSize, Info = info, Roles = roles };
                    spawnList.Add(new Tuple<SpawnGroupData, BotZone>(gData, GetHotzone(info, mapName, leader)));
                }
            }

            // ======================================
            // PROCESS NON-NATIVE ELITES / ROGUES / BOSSES
            // ======================================
            // ref: CR-016-01 — item 016 (elite-nao-nativo-clona-boss). Antes deste fix, todo chefe único
            // não-nativo (ex: Sanitar em Labs) podia sortear um "grupo" de 2-3 clones do próprio boss em
            // vez de nascer com os guardas dele. Agora só Rogues/Raiders/Bloodhounds (grunts genéricos
            // sem identidade única) formam grupo de clones; todo chefe único nasce sempre sozinho + N
            // guardas dedicados (EliteFollowerMap), nunca clones dele mesmo.
            if (!replenish && isFirstWave && !RaidInitialElitesSpawned && eliteConfig != null && !eliteConfig.DisableBosses)   // ref: 026
            {
                var eliteEntries = new (EliteLocationInfo info, WildSpawnType role, string bossName)[]
                {
                    (eliteConfig.Rogues, WildSpawnType.exUsec, "exusec"),
                    (eliteConfig.Raiders, WildSpawnType.pmcBot, "pmcbot"),
                    (eliteConfig.Bloodhounds, WildSpawnType.arenaFighterEvent, "arenafighterevent"),
                    (eliteConfig.Cultists, WildSpawnType.sectantPriest, "sectantpriest"),
                    (eliteConfig.BossKnight, WildSpawnType.bossKnight, "bossknight"),
                    (eliteConfig.BossTagilla, WildSpawnType.bossTagilla, "bosstagilla"),
                    (eliteConfig.BossKilla, WildSpawnType.bossKilla, "bosskilla"),
                    (eliteConfig.BossZryachiy, WildSpawnType.bossZryachiy, "bosszryachiy"),
                    (eliteConfig.BossGluhar, WildSpawnType.bossGluhar, "bossgluhar"),
                    (eliteConfig.BossSanitar, WildSpawnType.bossSanitar, "bosssanitar"),
                    (eliteConfig.BossKolontay, WildSpawnType.bossKolontay, "bosskolontay"),
                    (eliteConfig.BossReshala, WildSpawnType.bossBully, "bossbully"),
                    (eliteConfig.BossKaban, WildSpawnType.bossBoar, "bossboar"),
                    (eliteConfig.BossShturman, WildSpawnType.bossKojaniy, "bosskojaniy"),
                    (eliteConfig.BossPartisan, WildSpawnType.bossPartisan, "bosspartisan"),
                    (eliteConfig.BossGifter, WildSpawnType.gifter, "gifter")
                };

                foreach (var entry in eliteEntries)
                {
                    if (entry.info == null || !entry.info.Enable) continue;

                    // Regra Vanilla: Cultistas (sectantPriest) só nascem de noite (22:00 às 06:00)
                    if (entry.role == WildSpawnType.sectantPriest && !IsNightTimeForCultists())
                    {
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Skipping Cultists (sectantPriest) spawn on {mapName}: Raid hour is day time (Cultists only spawn between 22:00 and 06:00).");
                        continue;
                    }

                    int spawnChance = GetBossChanceForMap(entry.info.SpawnChance, mapName);
                    if (spawnChance <= 0) continue;

                    // Se o mapa JÁ possui uma wave vanilla nativa para este chefe/elite (ex: Rogues no Lighthouse
                    // ou Reshala no Customs), a wave vanilla é ajustada no AdjustVanillaBossWaves() e controlada
                    // nativamente — caminho intocado por este fix.
                    if (HasNativeVanillaWave(entry.bossName)) continue;

                    // Se NÃO possui wave nativa no mapa, geramos o spawn dinamicamente.
                    if (UnityEngine.Random.Range(1, 101) > spawnChance) continue;

                    BotZone selectedZone = GetZoneFromConfig(entry.info, mapName, entry.role);
                    bool isGruntSquad = entry.role == WildSpawnType.exUsec
                        || entry.role == WildSpawnType.pmcBot
                        || entry.role == WildSpawnType.arenaFighterEvent; // Bloodhounds — igual Rogue/Raiders

                    if (isGruntSquad)
                    {
                        // Rogues/Raiders/Bloodhounds são esquadrões genéricos sem identidade única: "grupo" é
                        // literalmente N clones do mesmo role. ref: 029 — grupo comum: quem nascer primeiro lidera
                        // (regra do jogo); SpawnGroupBotsCoroutine só liga os demais ao chefe e nomeia um líder
                        // apenas se o grupo terminar sem nenhum chefe vivo.
                        int squadSize = GetBossGroupSizeForMap(entry.info, mapName);
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Non-Native Elite Invasion: Queueing squad of {squadSize}x {entry.role} ({entry.bossName}) on {mapName} in zone '{selectedZone?.NameZone ?? "Random"}' (Chance: {spawnChance}%)...");
                        spawnList.Add(new Tuple<SpawnGroupData, BotZone>(new SpawnGroupData { Role = entry.role, Difficulty = BotDifficulty.normal, GroupSize = squadSize, Info = entry.info }, selectedZone));
                        continue;
                    }

                    // Todo chefe único nasce como 1 unidade — nunca clone. groupChance/maxGroupSize/disableFollowers
                    // passam a decidir SE e QUANTOS guardas dedicados dele acompanham.
                    // ref: 029 — chefe e guardas entram como UMA unidade (antes: itens soltos, embaralhados com as
                    // demais elites, guarda podendo nascer antes do chefe e sem SetBoss).
                    WildSpawnType[] followerRoles = entry.info.DisableFollowers ? new WildSpawnType[0] : EliteFollowerMap.GetFollowers(entry.role);
                    if (followerRoles.Length == 0)
                    {
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Non-Native Elite Invasion: Queueing {entry.bossName} (solo boss) on {mapName} in zone '{selectedZone?.NameZone ?? "Random"}' (Chance: {spawnChance}%)...");
                        spawnList.Add(new Tuple<SpawnGroupData, BotZone>(new SpawnGroupData { Role = entry.role, Difficulty = BotDifficulty.normal, GroupSize = 1, Info = entry.info }, selectedZone));
                        continue;
                    }

                    // GroupChance decide SE o grupo de guardas forma — não o tamanho dele. GroupChance=0
                    // nunca forma grupo; GroupChance>=100 sempre forma no teto do mapa (determinístico, sem
                    // sorteio de tamanho); entre 0 e 100, sorteia se forma e, se sim, sorteia o tamanho entre
                    // 2 e o teto.
                    int totalSquadSize = 1;
                    if (entry.info.GroupChance > 0)
                    {
                        // Cap por mapa (maxGroupSizeByMap) em vez do campo flat — antes descartado pra chefes.
                        int maxSquad = Mathf.Max(2, GetBossGroupSizeForMap(entry.info, mapName));
                        bool groupForms = entry.info.GroupChance >= 100 || UnityEngine.Random.Range(1, 101) <= entry.info.GroupChance;
                        if (groupForms)
                        {
                            totalSquadSize = entry.info.GroupChance >= 100 ? maxSquad : UnityEngine.Random.Range(2, maxSquad + 1);
                        }
                    }

                    int guardCount = totalSquadSize - 1;
                    var guardRoles = new WildSpawnType[guardCount];
                    for (int gIdx = 0; gIdx < guardCount; gIdx++)
                    {
                        guardRoles[gIdx] = followerRoles[gIdx % followerRoles.Length]; // round-robin entre tipos de guarda
                    }
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Non-Native Elite Invasion: Queueing {entry.bossName} with {guardCount} guard(s) on {mapName} in zone '{selectedZone?.NameZone ?? "Random"}' (Chance: {spawnChance}%)...");
                    spawnList.Add(new Tuple<SpawnGroupData, BotZone>(new SpawnGroupData { Role = entry.role, Difficulty = BotDifficulty.normal, GroupSize = 1, Info = entry.info, Guards = guardCount > 0 ? guardRoles : null }, selectedZone));
                }
            }

            // ======================================
            // PROCESS REGULAR HORDE (PMCs/Scavs)
            // ======================================
            if (availableSlots > 0)
            {
                if (!replenish && isFirstWave && !RaidInitialElitesSpawned && eliteConfig != null && !eliteConfig.DisableBosses)   // ref: 026
                {
                    int raiderMapChance = GetBossChanceForMap(eliteConfig.Raiders?.SpawnChance, mapName);
                    if (eliteConfig.RandomRaiderGroup && (eliteConfig.Raiders?.Enable ?? true) && raiderMapChance > 0 && UnityEngine.Random.Range(1, 101) <= eliteConfig.RandomRaiderGroupChance)
                    {
                        int configuredRaiderSquad = GetBossGroupSizeForMap(eliteConfig.Raiders, mapName);
                        int raiderSlots = Mathf.Min(availableSlots, configuredRaiderSquad > 0 ? configuredRaiderSquad : UnityEngine.Random.Range(2, 5));
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] RANDOM RAIDER GROUP INVASION! Spawning {raiderSlots} Raiders on {mapName}.");
                        GenerateAndEnqueueGroups(WildSpawnType.pmcBot, BotDifficulty.normal, raiderSlots, eliteConfig.Raiders);
                        availableSlots -= raiderSlots;
                    }

                    int rogueMapChance = GetBossChanceForMap(eliteConfig.Rogues?.SpawnChance, mapName);
                    if (eliteConfig.RandomRogueGroup && (eliteConfig.Rogues?.Enable ?? true) && rogueMapChance > 0 && availableSlots > 0 && UnityEngine.Random.Range(1, 101) <= eliteConfig.RandomRogueGroupChance)
                    {
                        int configuredRogueSquad = GetBossGroupSizeForMap(eliteConfig.Rogues, mapName);
                        int rogueSlots = Mathf.Min(availableSlots, configuredRogueSquad > 0 ? configuredRogueSquad : UnityEngine.Random.Range(2, 5));
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] RANDOM ROGUE GROUP INVASION! Spawning {rogueSlots} Rogues on {mapName}.");
                        GenerateAndEnqueueGroups(WildSpawnType.exUsec, BotDifficulty.normal, rogueSlots, eliteConfig.Rogues);
                        availableSlots -= rogueSlots;
                    }
                }

                if (isFirstWave)
                {
                    RaidInitialElitesSpawned = true;
                }

                float pmcRatio = 0.5f;
                if (_factionDistribution == "PMC War") pmcRatio = 0.7f;
                else if (_factionDistribution == "Scav Infestation") pmcRatio = 0.3f;
                else if (_factionDistribution == "Warzone") pmcRatio = UnityEngine.Random.Range(0.2f, 0.8f);

                int aliveBears = _gameWorld.RegisteredPlayers.Count(p => p.IsAI && p.HealthController != null && p.HealthController.IsAlive && p.Profile.Side == EPlayerSide.Bear);
                int aliveUsecs = _gameWorld.RegisteredPlayers.Count(p => p.IsAI && p.HealthController != null && p.HealthController.IsAlive && p.Profile.Side == EPlayerSide.Usec);
                int alivePMCs = aliveBears + aliveUsecs;
                
                int aliveBotsTotal = _gameWorld.RegisteredPlayers.Count(p => p.IsAI && p.HealthController != null && p.HealthController.IsAlive);
                
                // Scavs normais (Assault / CursedAssault) — Bots especiais (Rogues, Bosses, Raiders) NÃO contam como Scav!
                int aliveNormalScavs = _gameWorld.RegisteredPlayers.Count(p => p.IsAI && p.HealthController != null && p.HealthController.IsAlive && (p.Profile.Info.Settings.Role == WildSpawnType.assault || p.Profile.Info.Settings.Role == WildSpawnType.cursedAssault));

                // ref: 026 — na reposição, bots comuns "a caminho" (perfil criado, ainda não nasceram) contam como vivos por
                // tipo, senão a reposição duplicaria um grupo que ainda está nascendo. A onda normal não soma (como antes).
                if (replenish)
                {
                    foreach (var kv in _pendingBots)
                    {
                        if (kv.Value == WildSpawnType.pmcBEAR) aliveBears++;
                        else if (kv.Value == WildSpawnType.pmcUSEC) aliveUsecs++;
                        else aliveNormalScavs++;
                    }
                    alivePMCs = aliveBears + aliveUsecs;
                }

                // idealPMCs e idealScavs usam playerCap (cota que o player definiu),
                // NÃO o dynamicCap — bots especiais expandem o teto mas não roubam vagas normais.
                bool isLabs = mapName == "laboratory" || mapName == "lab";
                int idealPMCs = isLabs ? playerCap : Mathf.RoundToInt(playerCap * pmcRatio);
                int idealScavs = isLabs ? 0 : (playerCap - idealPMCs);

                int pmcSlots = Mathf.Max(0, idealPMCs - alivePMCs);
                int scavSlots = isLabs ? 0 : Mathf.Max(0, idealScavs - aliveNormalScavs);

                int totalTarget = pmcSlots + scavSlots;
                if (totalTarget > availableSlots && totalTarget > 0)
                {
                    float scale = (float)availableSlots / totalTarget;
                    pmcSlots = Mathf.RoundToInt(pmcSlots * scale);
                    scavSlots = isLabs ? 0 : Mathf.Max(0, availableSlots - pmcSlots);
                }


                // Balanceamento interno (BEAR vs USEC)
                int idealBears = Mathf.RoundToInt(idealPMCs * 0.5f);
                int idealUsecs = idealPMCs - idealBears;

                int bearDeficit = Mathf.Max(0, idealBears - aliveBears);
                int usecDeficit = Mathf.Max(0, idealUsecs - aliveUsecs);
                int totalDeficit = bearDeficit + usecDeficit;

                int bearSlots = 0;
                int usecSlots = 0;

                if (totalDeficit > 0 && pmcSlots > 0)
                {
                    if (totalDeficit <= pmcSlots)
                    {
                        bearSlots = bearDeficit;
                        usecSlots = usecDeficit;
                        int leftover = pmcSlots - totalDeficit;
                        bearSlots += Mathf.RoundToInt(leftover * 0.5f);
                        usecSlots += leftover - Mathf.RoundToInt(leftover * 0.5f);
                    }
                    else
                    {
                        // Se não tem vagas suficientes para sanar o déficit, distribui proporcionalmente
                        float bearScale = (float)bearDeficit / totalDeficit;
                        bearSlots = Mathf.RoundToInt(pmcSlots * bearScale);
                        usecSlots = pmcSlots - bearSlots;
                    }
                }
                else if (pmcSlots > 0)
                {
                    bearSlots = Mathf.RoundToInt(pmcSlots * 0.5f);
                    usecSlots = pmcSlots - bearSlots;
                }

                int pScavSlots = Mathf.RoundToInt(scavSlots * 0.5f);
                int normalScavSlots = scavSlots - pScavSlots;

                bool isSainActive = IsSainInstalled();
                bool debugLogs = Settings.enableDebugLogs.Value;   // ref: AUD-01-07 — gate before formatting; Info level
                if (isSainActive && debugLogs)
                {
                    Plugin.LogSource.LogInfo("[TRL-DynamicSpawn][SPY] SAIN Mod detected! DynamicSpawn difficulty override disabled. SAIN controls AI difficulty.");
                }

                BotDifficulty pmcDiff = isSainActive ? BotDifficulty.normal : GetRandomDifficulty(_serverConfig?.PmcDifficulty);
                BotDifficulty scavDiff = isSainActive ? BotDifficulty.normal : GetRandomDifficulty(_serverConfig?.ScavDifficulty);

                if (debugLogs)
                {
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Sampled Wave Difficulties (SAIN Active: {isSainActive}): PMC={pmcDiff}, Scav={scavDiff}");
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Horde Breakdown (Faction: {_factionDistribution} | Preset: {_activePerformancePreset}):");
                    Plugin.LogSource.LogInfo($"  PlayerCap={playerCap} | SpecialBots={specialBots} | DynamicCap={dynamicCap} | Available={availableSlots}");
                    Plugin.LogSource.LogInfo($"  Alive Bots: {aliveBotsTotal} | PMCs: {alivePMCs} ({aliveBears} BEAR, {aliveUsecs} USEC) | Normal Scavs: {aliveNormalScavs}");
                    Plugin.LogSource.LogInfo($"  Spawning PMCs ({pmcDiff}): {pmcSlots} ({bearSlots} BEAR, {usecSlots} USEC)");
                    Plugin.LogSource.LogInfo($"  Spawning Scavs ({scavDiff}): {scavSlots} ({normalScavSlots} Normal, {pScavSlots} pScav)");
                }

                // ref: CR-01-01 — these calls register a STANDING cache level for (role, sampled difficulty), kept replenished
                // by SPT for the rest of the raid; a second call for the same key is ignored (GClass684.cs:258-263). The number
                // of keys is bounded (2 PMC roles × 4 difficulties; assault easy/normal/hard already vanilla's), so the pool
                // stays bounded — this is what keeps the per-wave difficulty feature alive without SAIN. With SAIN the
                // difficulty is always 'normal' (key already registered at raid start → no-op).
                if (_botCreator != null && !isSainActive)
                {
                    if (usecSlots > 0) _botCreator.AddToTargetBackup(pmcDiff, WildSpawnType.pmcUSEC, usecSlots);
                    if (bearSlots > 0) _botCreator.AddToTargetBackup(pmcDiff, WildSpawnType.pmcBEAR, bearSlots);
                    int totalScavSlots = normalScavSlots + pScavSlots;
                    if (totalScavSlots > 0 && scavDiff == BotDifficulty.impossible)   // easy/normal/hard: vanilla key exists (no-op)
                        _botCreator.AddToTargetBackup(scavDiff, WildSpawnType.assault, totalScavSlots);
                    if (debugLogs)
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Standing backup targets ensured for this wave: USEC/BEAR ({pmcDiff}) = {usecSlots}/{bearSlots}, Scav ({scavDiff}) = {totalScavSlots} (no-op if key already registered).");
                }

                // ref: 031 — grupos de PMC mistos por padrão (sorteio livre do saco BEAR/USEC, ajustes da facção do líder);
                // a chave global do painel volta aos grupos de uma facção só. Os totais de BEAR/USEC da onda não mudam.
                if (_serverConfig != null && _serverConfig.PmcGroupsSingleFaction)
                {
                    GenerateAndEnqueueGroups(WildSpawnType.pmcUSEC, pmcDiff, usecSlots, eliteConfig?.Usec);
                    GenerateAndEnqueueGroups(WildSpawnType.pmcBEAR, pmcDiff, bearSlots, eliteConfig?.Bear);
                }
                else
                {
                    GenerateAndEnqueueMixedPmcGroups(bearSlots, usecSlots, pmcDiff);
                }
                GenerateAndEnqueueGroups(WildSpawnType.assault, scavDiff, normalScavSlots, eliteConfig?.Scav);
                GenerateAndEnqueueGroups(WildSpawnType.assault, scavDiff, pScavSlots, eliteConfig?.Scav);
            }

            if (Settings.enableDebugLogs.Value)   // ref: AUD-01-07
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Profiles generated. Starting smooth injection...");



            // Embaralha as sublistas, mas intercala de forma balanceada PMCs e Scavs
            var rng = new System.Random();
            var pmcs = spawnList.Where(t => t.Item1.Role == WildSpawnType.pmcUSEC || t.Item1.Role == WildSpawnType.pmcBEAR).OrderBy(x => rng.Next()).ToList();
            var scavs = spawnList.Where(t => t.Item1.Role == WildSpawnType.assault || t.Item1.Role == WildSpawnType.marksman).OrderBy(x => rng.Next()).ToList();
            var elites = spawnList.Except(pmcs).Except(scavs).OrderBy(x => rng.Next()).ToList();

            var interleavedList = new List<Tuple<SpawnGroupData, BotZone>>();
            interleavedList.AddRange(elites);

            int pIdx = 0, sIdx = 0;
            int diff = System.Math.Abs(pmcs.Count - scavs.Count);

            // 1. Otimização do Equilíbrio: Spawna as diferenças primeiro para nivelar o mapa rapidamente
            if (pmcs.Count > scavs.Count)
            {
                for (int i = 0; i < diff; i++) interleavedList.Add(pmcs[pIdx++]);
            }
            else if (scavs.Count > pmcs.Count)
            {
                for (int i = 0; i < diff; i++) interleavedList.Add(scavs[sIdx++]);
            }

            // 2. Agora que o mapa está "nivelado", alterna 1:1 (começando aleatoriamente)
            bool pmcTurn = rng.Next(2) == 0;
            while (pIdx < pmcs.Count || sIdx < scavs.Count)
            {
                if (pmcTurn)
                {
                    if (pIdx < pmcs.Count) interleavedList.Add(pmcs[pIdx++]);
                    else if (sIdx < scavs.Count) interleavedList.Add(scavs[sIdx++]);
                }
                else
                {
                    if (sIdx < scavs.Count) interleavedList.Add(scavs[sIdx++]);
                    else if (pIdx < pmcs.Count) interleavedList.Add(pmcs[pIdx++]);
                }
                pmcTurn = !pmcTurn;
            }

            spawnList = interleavedList;

            // ref: 026 / PA-01-01 — reserva os slots comuns planejados desta onda (grupos ainda sem perfil); cada grupo sai
            // da reserva no finally abaixo (nasceu, descartado ou adiado) e o que sobrar é zerado no fim do laço.
            int plannedThisWave = 0;
            for (int pi = 0; pi < spawnList.Count; pi++)
                if (SpawnPointHelper.IsNormalBotRole(spawnList[pi].Item1.Role)) plannedThisWave += spawnList[pi].Item1.GroupSize;
            if (replenish) _plannedCommonReplenish = plannedThisWave; else _plannedCommonWave = plannedThisWave;

            // Then, inject regular horde
            foreach (var tuple in spawnList)
            {
                int reservedSlots = SpawnPointHelper.IsNormalBotRole(tuple.Item1.Role) ? tuple.Item1.GroupSize : 0;   // ref: 026  (corpo do try reindentado: CR-01-01)
                try
                {
                    if (_botsController.AliveAndLoadingBotsCount >= dynamicCap)
                    {
                        Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] Max dynamic cap reached during smooth spawn. Stopping wave.");
                        break;
                    }

                    SpawnGroupData gData = tuple.Item1;
                    List<BotZone> altZonePool = null;   // ref: 030
                    BotZone preferredZone = tuple.Item2;
                
                    BotZone selectedZone = preferredZone;

                    if (selectedZone == null)
                    {
                        // Se este grupo for um Elite/Boss configurado com zonas específicas no painel web,
                        // mas nenhuma zona pôde ser selecionada (ou não foi encontrada), NÃO caia na seleção aleatória de Scavs/PMCs!
                        if (gData.Info != null)
                        {
                            string configuredZones = GetBossZoneForMap(gData.Info.BossZone, mapName);
                            if (!string.IsNullOrEmpty(configuredZones))
                            {
                                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Dropping spawn for {gData.Role}: Configured zone(s) '{configuredZones}' unavailable. Disallowing spawn in unconfigured map zones.");
                                continue;
                            }
                        }

                        if (SpawnPointHelper.IsSniperRole(gData.Role))
                        {
                            var snipeZones = ZoneCache.GetSniperZones();
                            var validSnipeZones = new List<BotZone>();
                            for (int zIdx = 0; zIdx < snipeZones.Count; zIdx++)
                            {
                                var sz = snipeZones[zIdx];
                                if (sz == null) continue;
                                if (IsSniperZoneBlocked(sz.NameZone)) continue;
                                var botsInZone = _botsController.Bots.GetListByZone(sz);
                                if (botsInZone == null || botsInZone.Count == 0)
                                {
                                    validSnipeZones.Add(sz);
                                }
                            }

                            if (validSnipeZones.Count > 0)
                            {
                                selectedZone = validSnipeZones[UnityEngine.Random.Range(0, validSnipeZones.Count)];
                            }
                        }
                        else
                        {
                            var regularZones = ZoneCache.GetRegularZones();
                            // ref: 020 — PMC comum (USEC/BEAR) nunca deve cair em BotZoneGate1/BotZoneGate2 na Labs
                            // (zonas fechadas, exclusivas de Raiders). Remover do pool AQUI garante que nem o
                            // sorteio normal nem o "último recurso" (poolToPick[startIndex] em IsValidSpawnZone)
                            // consigam escolher essas zonas pra esse role.
                            // ref: CR-01-01 — checa o mapa primeiro (comparação de string, sem alocação) pra não
                            // criar um List<BotZone> novo em todo mapa/toda onda quando só a Labs precisa do filtro.
                            if (string.Equals(mapName, "laboratory", StringComparison.OrdinalIgnoreCase) && SpawnPointHelper.IsCommonPmcRole(gData.Role))
                            {
                                var filteredRegularZones = new List<BotZone>(regularZones.Count);
                                for (int rzIdx = 0; rzIdx < regularZones.Count; rzIdx++)
                                {
                                    var rz = regularZones[rzIdx];
                                    if (rz != null && SpawnPointHelper.IsRaiderExclusiveZone(mapName, rz.NameZone)) continue;
                                    filteredRegularZones.Add(rz);
                                }
                                regularZones = filteredRegularZones;
                            }
                            float maxDistBuffer = 300f + 50f;
                            var mapSettings = MapNameHelper.GetMapSettings(_serverConfig, mapName);
                            if (mapSettings != null)
                            {
                                maxDistBuffer = mapSettings.SpawnBubbleDistance + 50f;
                            }
                            float maxDistBufferSq = maxDistBuffer * maxDistBuffer;

                            var playersList = _gameWorld.AllAlivePlayersList;
                            var aliveHumans = new List<Player>();
                            if (playersList != null)
                            {
                                for (int plIdx = 0; plIdx < playersList.Count; plIdx++)
                                {
                                    var p = playersList[plIdx];
                                    if (p == null || p.Profile == null) continue;
                                    if (p.IsAI && !p.IsYourPlayer) continue;
                                    if (IsHeadlessPlayer(p)) continue;
                                    aliveHumans.Add(p);
                                }
                            }

                            var roughZones = new List<BotZone>();
                            for (int zIdx = 0; zIdx < regularZones.Count; zIdx++)
                            {
                                var z = regularZones[zIdx];
                                if (z == null) continue;

                                if (aliveHumans.Count == 0)
                                {
                                    roughZones.Add(z);
                                    continue;
                                }

                                Vector3 zoneCenter = z.transform.position;
                                bool isWithinBuffer = false;
                                for (int hIdx = 0; hIdx < aliveHumans.Count; hIdx++)
                                {
                                    Vector3 dPos = aliveHumans[hIdx].Position - zoneCenter;
                                    if (dPos.sqrMagnitude <= maxDistBufferSq)
                                    {
                                        isWithinBuffer = true;
                                        break;
                                    }
                                }
                                if (isWithinBuffer)
                                {
                                    roughZones.Add(z);
                                }
                            }

                            if (roughZones.Count > 0)
                            {
                                Player mainPlayer = _gameWorld.MainPlayer;
                                List<BotZone> candidateZones = roughZones;

                                if (mainPlayer != null)
                                {
                                    Vector3 moveDir = (mainPlayer.MovementContext != null && mainPlayer.MovementContext.Velocity.sqrMagnitude > 0.1f)
                                                      ? mainPlayer.MovementContext.Velocity.normalized
                                                      : mainPlayer.LookDirection;

                                    var forwardZones = new List<BotZone>();
                                    for (int rIdx = 0; rIdx < roughZones.Count; rIdx++)
                                    {
                                        var rz = roughZones[rIdx];
                                        Vector3 dirToZone = (rz.transform.position - mainPlayer.Position).normalized;
                                        if (Vector3.Dot(moveDir, dirToZone) > 0f)
                                        {
                                            forwardZones.Add(rz);
                                        }
                                    }

                                    if (forwardZones.Count > 0)
                                    {
                                        candidateZones = forwardZones;
                                    }
                                }

                                var nonRecentZones = new List<BotZone>();
                                for (int cIdx = 0; cIdx < candidateZones.Count; cIdx++)
                                {
                                    var cz = candidateZones[cIdx];
                                    if (cz != _lastSelectedZone)
                                    {
                                        nonRecentZones.Add(cz);
                                    }
                                }

                                var poolToPick = nonRecentZones.Count > 0 ? nonRecentZones : candidateZones;
                                altZonePool = poolToPick;   // ref: 030 / PA-01-02 — uma zona alternativa se o grupo for adiado
                                BotZone validatedZone = null;

                                // Sorteia e valida com IsValidSpawnZone
                                int startIndex = UnityEngine.Random.Range(0, poolToPick.Count);
                                for (int tryCount = 0; tryCount < poolToPick.Count; tryCount++)
                                {
                                    int idx = (startIndex + tryCount) % poolToPick.Count;
                                    var candidate = poolToPick[idx];
                                    if (IsValidSpawnZone(candidate, mapName, gData.Role))
                                    {
                                        validatedZone = candidate;
                                        break;
                                    }
                                }

                                selectedZone = validatedZone ?? poolToPick[startIndex];
                                _lastSelectedZone = selectedZone;
                            }
                            else
                            {
                                selectedZone = TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController.BotSpawner, SpawnPointHelper.IsSniperRole(gData.Role), mapName, gData.Role);
                                _lastSelectedZone = selectedZone;
                            }
                        }
                    }

                    if (selectedZone != null && gData.Guards != null && gData.Guards.Length > 0)
                    {
                        // ref: 029 — chefe com guardas espera o chefe à parte (até 2×prazo): a onda não fica presa
                        StartCoroutine(SpawnBossWithGuardsCoroutine(gData, selectedZone));
                    }
                    else if (selectedZone != null)
                    {
                        bool groupDeferred = false;   // ref: CR-01-01 (030) — resultado só deste grupo
                        yield return StartCoroutine(SpawnGroupBotsCoroutine(gData.Role, gData.Difficulty, gData.GroupSize, selectedZone, d => groupDeferred = d, gData.Roles));

                        // ref: 030 / PA-01-02 — grupo adiado por falta de ponto fora de vista: tenta UMA zona alternativa
                        if (groupDeferred && altZonePool != null && altZonePool.Count > 1)
                        {
                            BotZone alt = null;
                            for (int az = 0; az < altZonePool.Count; az++)
                            {
                                var cand = altZonePool[az];
                                if (cand != null && cand != selectedZone && IsValidSpawnZone(cand, mapName, gData.Role)) { alt = cand; break; }
                            }
                            if (alt != null)
                            {
                                if (Settings.enableDebugLogs.Value)
                                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Group deferred in '{selectedZone.NameZone}'; trying alternative zone '{alt.NameZone}'.");
                                yield return StartCoroutine(SpawnGroupBotsCoroutine(gData.Role, gData.Difficulty, gData.GroupSize, alt, null, gData.Roles));
                            }
                        }
                    }
                    else
                    {
                        Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] FAILED: Could not find any safe/LoS-free zone in the map for this bot group. Dropping group.");
                    }

                    if (TRLDynamicSpawn.Helpers.Settings.enableSmoothSpawning.Value)
                    {
                        yield return new WaitForSeconds(TRLDynamicSpawn.Helpers.Settings.smoothSpawningDelay.Value);
                    }
                    else
                    {
                        yield return null; // Just wait 1 frame to not lock main thread
                    }
                }
                finally
                {
                    // ref: 026 / PA-01-01 — o grupo sai da reserva (seus perfis, se criados, já estão em _pendingBots)
                    if (replenish) _plannedCommonReplenish = Mathf.Max(0, _plannedCommonReplenish - reservedSlots);
                    else _plannedCommonWave = Mathf.Max(0, _plannedCommonWave - reservedSlots);
                }
            } // End foreach

            // ref: 026 — "break" por teto: os grupos não iterados também saem da reserva
            if (replenish) _plannedCommonReplenish = 0; else _plannedCommonWave = 0;
        }

        public class SpawnGroupData
        {
            public WildSpawnType Role;
            public BotDifficulty Difficulty;
            public int GroupSize;
            public EliteLocationInfo Info;
            public WildSpawnType[] Guards;   // ref: 029 — chefe com guardas: unidade única (chefe primeiro, guardas depois)
            public List<WildSpawnType> Roles;  // ref: 031 — papel por membro (grupo misto BEAR/USEC), líder primeiro; null = todos Role
        }

        // =====================================================================================================
        // ref: 029 — pedido de spawn, criação de perfis e nascimento de grupos
        // Grupo comum: quem nasce primeiro lidera (regra do jogo, BotSpawner.cs:1012-1016); o mod pede o líder e os
        // demais em seguida, sem esperar a confirmação do líder. Chefe com guardas: o chefe nasce primeiro e os guardas
        // só são pedidos depois da confirmação; até 2 tentativas. O mod só nomeia líder se o grupo não tem nenhum vivo
        // e nunca rebaixa ninguém.
        // =====================================================================================================

        // ref: 029 / PA-02-05 — todo pedido de spawn do mod passa por aqui (a flag é lida pelos patches do mod).
        // Devolve o ponto usado: o passado pelo chamador ou o escolhido pelo prefix do mod (null se o jogo escolher).
        // Nunca passar lista VAZIA: o jogo trata lista não-nula como "pontos já escolhidos" (BotSpawner.cs:524-526).
        private ISpawnPoint RequestModSpawn(BotZone zone, BotCreationDataClass data, List<ISpawnPoint> points)
        {
            if (points != null && points.Count == 0) points = null;
            TRLDynamicSpawn.Patches.TryToSpawnInZoneAndDelayPatch.LastChosenPoint = null;
            IsGeneratingDynamicWave = true;
            try
            {
                _botsController.BotSpawner.TryToSpawnInZoneAndDelay(zone, data, false, true, points, true);
            }
            finally
            {
                IsGeneratingDynamicWave = false;
            }
            var chosen = (points != null && points.Count > 0) ? points[0] : TRLDynamicSpawn.Patches.TryToSpawnInZoneAndDelayPatch.LastChosenPoint;
            TRLDynamicSpawn.Patches.TryToSpawnInZoneAndDelayPatch.LastChosenPoint = null;
            return chosen;
        }

        // ==== ref: 030 — pré-escolha do ponto (nunca à vista, nunca devolvido ao jogo) ====
        // ref: CR-01-01 (030) — o "grupo adiado" volta por callback (onDeferred) de cada chamada, não por campo compartilhado:
        // a onda normal e a reposição do mínimo (026) rodam SpawnGroupBotsCoroutine ao mesmo tempo.
        private float _lastDeferredWarnAt = -1000f;
        private int _deferredSinceWarn;
        private const float DeferredWarnIntervalSeconds = 30f;

        // Escolhe o ponto com o seletor e pede o spawn com ele (lista de 1 ponto). false = sem ponto aprovado (o chamador adia).
        private bool TryRequestModSpawn(BotZone zone, BotCreationDataClass data, WildSpawnType role, Vector3? preferNear, out ISpawnPoint chosen)
        {
            chosen = SpawnPointSelector.Choose(zone, role, true, preferNear, out var stage, out var nearest);
            if (chosen == null) return false;
            LogSpawnPoint(stage, zone, role, nearest, preferNear.HasValue ? "member" : "mod");
            RequestModSpawn(zone, data, new List<ISpawnPoint> { chosen });
            return true;
        }

        /// <summary>ref: 030 — log por nascimento (debug): etapa, zona, papel e distância ao humano mais próximo.</summary>
        public static void LogSpawnPoint(SpawnStage stage, BotZone zone, WildSpawnType role, float nearestHuman, string source)
        {
            if (!Settings.enableDebugLogs.Value) return;
            string near = nearestHuman < float.MaxValue ? $"{nearestHuman:F0}m" : "-";
            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Spawn point: stage={(int)stage} ({stage}) zone={zone?.NameZone} role={role} nearestHuman={near} inView=false source={source}");
        }

        /// <summary>ref: 030 — rede de segurança do prefix: pedido do mod sem ponto foi cancelado.</summary>
        public static void NotifySpawnDeferred(BotZone zone, WildSpawnType role)
        {
            if (Instance != null) Instance.WarnSpawnDeferredThrottled(zone, role);
        }

        // Aviso com limite: no máximo 1 a cada 30 s, contando os adiamentos do intervalo
        private void WarnSpawnDeferredThrottled(BotZone zone, WildSpawnType role)
        {
            _deferredSinceWarn++;
            if (Time.time - _lastDeferredWarnAt < DeferredWarnIntervalSeconds) return;
            Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Spawn adiado: nenhum ponto fora de vista e fora da distância segura (mapa {GetCurrentMapName()}, zona '{zone?.NameZone}', {role}; {_deferredSinceWarn} adiamento(s) nos últimos {DeferredWarnIntervalSeconds:F0}s). Nova tentativa na próxima onda/reposição.");
            _lastDeferredWarnAt = Time.time;
            _deferredSinceWarn = 0;
        }

        // ref: 021 — janela de materialização correlacionada por Profile.Id, fechada pelo OnBotCreated real; zero custo
        // com a instrumentação desligada (CR-01-02 do 021). Se o bot nunca nascer, o monitor em Update() fecha por prazo.
        private void OpenMaterializationIfInstrumented(string profileId)
        {
            if (!Settings.enablePerfInstrumentation.Value || string.IsNullOrEmpty(profileId)) return;
            OpenMaterializationWindow(profileId);
            Action<BotOwner> onMaterialized = null;
            onMaterialized = (b) =>
            {
                if (b?.Profile != null && b.Profile.Id == profileId)
                {
                    CloseMaterializationWindow(profileId, "OnBotCreated");
                    _botsController.BotSpawner.OnBotCreated -= onMaterialized;
                }
            };
            _botsController.BotSpawner.OnBotCreated += onMaterialized;
        }

        // ref: 029 / PA-02-01 — criação de perfis (nova tentativa em 0,1 s, recuo para dificuldade normal), registro de
        // "a caminho" do item 026 e pré-carregamento de bundles. Antes vivia dentro de SpawnGroupBotsCoroutine.
        private IEnumerator CreateBotDataCoroutine(WildSpawnType role, BotDifficulty diff, int count, BotSpawnParams spawnParams, Action<BotCreationDataClass> onDone)
        {
            EPlayerSide side = EPlayerSide.Savage;
            if (role == WildSpawnType.pmcUSEC) side = EPlayerSide.Usec;
            else if (role == WildSpawnType.pmcBEAR) side = EPlayerSide.Bear;

            var botProfile = new BotProfileDataClass(side, role, diff, 0f, spawnParams);

            // PERF-INSTR AUD-018-03 — temporary, remove after validation (item 018)
            bool perfInstr = Settings.enablePerfInstrumentation.Value;
            float perfT0 = perfInstr ? Time.realtimeSinceStartup : 0f;

            // ref: CR-012-01 — Geração atômica de esquadrão em uma única Task assíncrona
            var task = BotCreationDataClass.Create(botProfile, _botCreator, count, _botsController.BotSpawner);
            while (!task.IsCompleted)
            {
                yield return null;
            }

            // PERF-INSTR AUD-018-03 — temporary, remove after validation (item 018)
            if (perfInstr)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] Profile gen: {(Time.realtimeSinceStartup - perfT0) * 1000f:F1}ms for {role} (group={count})");

            BotCreationDataClass botResult = task.Result;
            if (botResult == null)
            {
                yield return new WaitForSeconds(0.1f);
                var retryTask = BotCreationDataClass.Create(botProfile, _botCreator, count, _botsController.BotSpawner);
                while (!retryTask.IsCompleted)
                {
                    yield return null;
                }
                botResult = retryTask.Result;
            }

            if (botResult == null && diff != BotDifficulty.normal)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn][SPY-FALLBACK] Profile creation returned NULL for {role} at difficulty {diff}! Triggering safety fallback to BotDifficulty.normal for group size {count}...");
                var fallbackProfile = new BotProfileDataClass(side, role, BotDifficulty.normal, 0f, spawnParams);
                var fallbackTask = BotCreationDataClass.Create(fallbackProfile, _botCreator, count, _botsController.BotSpawner);
                while (!fallbackTask.IsCompleted)
                {
                    yield return null;
                }
                botResult = fallbackTask.Result;
            }

            if (botResult != null && botResult.Profiles != null && botResult.Profiles.Count > 0)
            {
                // ref: 026 — perfis comuns criados entram em "a caminho" até o OnBotCreated (ou expiram em 150 s);
                // cobre onda normal, reposição e membros de grupo que ainda vão nascer.
                if (SpawnPointHelper.IsNormalBotRole(role))
                {
                    float nowPending = Time.time;
                    for (int prIdx = 0; prIdx < botResult.Profiles.Count; prIdx++)
                    {
                        var pr = botResult.Profiles[prIdx];
                        if (pr == null || string.IsNullOrEmpty(pr.Id)) continue;
                        _pendingBots[pr.Id] = role;
                        _pendingSince[pr.Id] = nowPending;
                    }
                }

                // ref: CR-012-02 — Pré-Carregamento Assíncrono de Bundles (Pre-warming)
                var poolManager = Singleton<PoolManagerClass>.Instance;
                if (poolManager != null)
                {
                    var allResourceKeys = new List<ResourceKey>();
                    for (int pIdx = 0; pIdx < botResult.Profiles.Count; pIdx++)
                    {
                        var p = botResult.Profiles[pIdx];
                        if (p != null)
                        {
                            var paths = p.GetAllPrefabPaths(allCustomization: false);
                            if (paths != null) allResourceKeys.AddRange(paths);
                        }
                    }

                    if (allResourceKeys.Count > 0)
                    {
                        if (Settings.enableDebugLogs.Value)
                            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] PRE-WARMING BUNDLES: Loading {allResourceKeys.Count} prefab keys for {role} squad ({botResult.Profiles.Count} bots)...");

                        // PERF-INSTR AUD-018-03 — temporary, remove after validation (item 018)
                        float perfT1 = perfInstr ? Time.realtimeSinceStartup : 0f;

                        var prewarmTask = poolManager.LoadBundlesAndCreatePools(
                            PoolManagerClass.PoolsCategory.Raid,
                            PoolManagerClass.AssemblyType.Local,
                            allResourceKeys.ToArray(),
                            JobPriorityClass.General,
                            null,
                            PoolManagerClass.DefaultCancellationToken
                        );
                        while (!prewarmTask.IsCompleted)
                        {
                            yield return null;
                        }

                        // PERF-INSTR AUD-018-03 — temporary, remove after validation (item 018)
                        if (perfInstr)
                            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][PERF-INSTR] Pre-warm: {(Time.realtimeSinceStartup - perfT1) * 1000f:F1}ms for {allResourceKeys.Count} keys ({role})");
                    }
                }
            }

            onDone?.Invoke(botResult);
        }

        private IEnumerator SpawnGroupBotsCoroutine(WildSpawnType role, BotDifficulty diff, int groupSize, BotZone zone, Action<bool> onDeferred = null, List<WildSpawnType> roles = null)
        {
            if (groupSize <= 0) yield break;
            if (zone == null)
            {
                zone = TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController?.BotSpawner, false, GetCurrentMapName(), role);
                if (zone == null) yield break;
            }
            if (roles != null && roles.Count != groupSize) roles = null;   // ref: 031 — lista inconsistente: todos do papel do líder

            bool isSain = IsSainInstalled();
            if (Settings.enableDebugLogs.Value)   // ref: AUD-01-07
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] SQUAD SPAWN INITIATED: Role={role}, Difficulty={diff}, GroupSize={groupSize}, Zone={zone.NameZone}, SAIN Active={isSain}");

            BotSpawnParams spawnParams = new BotSpawnParams();
            if (groupSize > 1)
            {
                spawnParams.ShallBeGroup = new ShallBeGroupParams(true, true, groupSize);
            }

            // ref: 030 / PA-01-01 — pré-checagem barata ANTES de criar perfis: sem ponto fora de vista, adia sem consumir o pool
            if (SpawnPointSelector.Choose(zone, role, true, null, out _, out _) == null)
            {
                onDeferred?.Invoke(true);   // ref: CR-01-01 (030)
                WarnSpawnDeferredThrottled(zone, role);
                yield break;
            }

            // ref: 031 — perfis por membro. Grupo misto: um CreateBotDataCoroutine por facção, todos com o MESMO spawnParams
            // (mesmo ShallBeGroupParams → a regra "primeiro criado é o chefe" vale para o grupo inteiro). Cada perfil guarda o
            // BotCreationDataClass da sua facção (MakeMemberCreationData usa o _profileData de origem).
            var profiles = new List<Profile>(groupSize);
            var sources = new List<BotCreationDataClass>(groupSize);
            var memberRoles = new List<WildSpawnType>(groupSize);

            bool mixed = false;
            if (roles != null)
                for (int r = 1; r < roles.Count; r++) if (roles[r] != roles[0]) { mixed = true; break; }

            if (!mixed)
            {
                BotCreationDataClass botResult = null;
                yield return StartCoroutine(CreateBotDataCoroutine(role, diff, groupSize, spawnParams, r => botResult = r));
                if (botResult?.Profiles != null)
                {
                    for (int i = 0; i < botResult.Profiles.Count; i++)
                    {
                        if (botResult.Profiles[i] == null) continue;
                        profiles.Add(botResult.Profiles[i]); sources.Add(botResult); memberRoles.Add(role);
                    }
                }
            }
            else
            {
                var counts = new Dictionary<WildSpawnType, int>();
                for (int r = 0; r < roles.Count; r++) counts[roles[r]] = counts.TryGetValue(roles[r], out int c) ? c + 1 : 1;
                var queues = new Dictionary<WildSpawnType, Queue<Profile>>();
                var dataByRole = new Dictionary<WildSpawnType, BotCreationDataClass>();
                var distinct = new List<WildSpawnType>(counts.Keys);
                for (int k = 0; k < distinct.Count; k++)
                {
                    var kRole = distinct[k];
                    BotCreationDataClass d = null;
                    yield return StartCoroutine(CreateBotDataCoroutine(kRole, diff, counts[kRole], spawnParams, r => d = r));
                    if (d?.Profiles == null || d.Profiles.Count == 0) continue;
                    dataByRole[kRole] = d;
                    queues[kRole] = new Queue<Profile>(d.Profiles);
                }
                for (int r = 0; r < roles.Count; r++)   // ordem do sorteio, líder primeiro
                {
                    if (!queues.TryGetValue(roles[r], out var q) || q.Count == 0) continue;
                    var pr = q.Dequeue();
                    if (pr == null) continue;
                    profiles.Add(pr); sources.Add(dataByRole[roles[r]]); memberRoles.Add(roles[r]);
                }
            }

            if (profiles.Count == 0)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Bot profile creation skipped for {role} in zone '{zone?.NameZone ?? "Unknown"}'. Member safely skipped.");
                yield break;
            }

            // ref: 031 — todo grupo do mod é fechado (inclusive o bot sozinho): ticket por grupo
            var ticket = RegisterGroupTicket(profiles, $"{role}@{zone.NameZone}");

            int squadCount = profiles.Count;
            if (squadCount == 1)
            {
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] SINGLE BOT SPAWN: {memberRoles[0]} ({diff}) in {zone.NameZone}");

                OpenMaterializationIfInstrumented(profiles[0]?.Id);   // ref: 021
                // ref: 030 — segunda escolha imediatamente antes do pedido (o jogador pode ter se movido)
                var singleData = sources[0].Profiles.Count == 1 ? sources[0] : MakeMemberCreationData(sources[0], profiles[0]);
                if (!TryRequestModSpawn(zone, singleData, memberRoles[0], null, out _))
                {
                    CancelPending(profiles);   // item 026
                    onDeferred?.Invoke(true);   // ref: CR-01-01 (030)
                    WarnSpawnDeferredThrottled(zone, role);
                }
                yield break;
            }

            if (Settings.enableDebugLogs.Value)
            {
                int bears = 0, usecs = 0;
                for (int i = 0; i < memberRoles.Count; i++) { if (memberRoles[i] == WildSpawnType.pmcBEAR) bears++; else if (memberRoles[i] == WildSpawnType.pmcUSEC) usecs++; }
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] STAGGERED SQUAD SPAWN START: {role} ({diff}) Size={squadCount} in {zone.NameZone}" + (bears + usecs > 0 ? $" | Group composition: {bears} BEAR, {usecs} USEC" : ""));
            }

            float staggerDelay = Settings.enableSmoothSpawning.Value
                ? Mathf.Clamp(Settings.smoothSpawningDelay.Value, 0.8f, 1.8f)
                : UnityEngine.Random.Range(1.2f, 1.5f);

            // ref: 029 — grupo em formação: protege do teleporte e registra quem nasce, em ordem
            var g = BeginForming(profiles, spawnParams.ShallBeGroup, $"{role}@{zone.NameZone}");
            g.Ticket = ticket;   // ref: 031

            // 1. Membro 0, com o ponto escolhido pelo seletor imediatamente antes do pedido (030). Sem ponto fora de vista,
            // o grupo inteiro é adiado: sai de "a caminho" (026) e a formação é cancelada (029).
            if (!TryRequestModSpawn(zone, MakeMemberCreationData(sources[0], profiles[0]), memberRoles[0], null, out ISpawnPoint groupPoint))
            {
                CancelPending(profiles);
                CancelForming(g);
                onDeferred?.Invoke(true);   // ref: CR-01-01 (030)
                WarnSpawnDeferredThrottled(zone, role);
                yield break;
            }
            Vector3? groupPointPos = groupPoint != null ? groupPoint.Position : (Vector3?)null;

            // 2. Membros 1..N, no ritmo atual e SEM esperar a confirmação do membro 0: quem nascer primeiro lidera.
            for (int mIdx = 1; mIdx < squadCount; mIdx++)
            {
                yield return new WaitForSeconds(staggerDelay);
                if (g.Cancelled) yield break;   // adiado pelo item 030

                var followerProfile = profiles[mIdx];

                // Referência: primeiro membro já nascido; senão, o ponto pedido para o membro 0.
                // ref: 030 / PA-02-06 do 029 — o ponto do seguidor também passa pelo seletor (nunca à vista), preferindo o
                // aprovado mais perto da referência. Sem ponto, o seguidor não é pedido e sai da formação e de "a caminho".
                Vector3? refPos = FirstAliveCreatedPosition(g) ?? groupPointPos;
                if (!TryRequestModSpawn(zone, MakeMemberCreationData(sources[mIdx], followerProfile), memberRoles[mIdx], refPos, out _))
                {
                    CancelPending(new List<Profile> { followerProfile });
                    DropExpectedMember(g, followerProfile.Id);
                    WarnSpawnDeferredThrottled(zone, role);
                }
            }

            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] STAGGERED SQUAD SPAWN REQUESTED: Size={squadCount} in {zone.NameZone} (formation continues until all are born or the deadline)");
        }

        // Cada membro usa o mesmo _profileData (e portanto o mesmo ShallBeGroupParams) — ref: BotCreationDataClass.CreateWithoutProfile
        private BotCreationDataClass MakeMemberCreationData(BotCreationDataClass source, Profile profile)
        {
            var data = BotCreationDataClass.CreateWithoutProfile(source._profileData);
            data.AddProfiles(new List<Profile> { profile });
            data.IBotCreator = _botCreator;
            data.Ginterface22_0 = _botsController.BotSpawner;
            return data;
        }

        // ref: 030 — NearestRegularPoint removido: seguidores e guardas escolhem o ponto pelo SpawnPointSelector (preferNear).

        // ==== ref: 029 — estado de grupo em formação ====
        private sealed class FormingGroup
        {
            public readonly HashSet<string> Expected = new HashSet<string>();
            public readonly List<BotOwner> Created = new List<BotOwner>();   // ordem de nascimento
            public ShallBeGroupParams Group;                                  // ref: Assembly-CSharp/ShallBeGroupParams.cs:13
            public float StartedAt;
            public float Deadline;
            public bool Ended;
            public bool Cancelled;
            public Action<BotOwner> Handler;
            public string Label;
            public ModGroupTicket Ticket;   // ref: 031
        }

        private readonly List<FormingGroup> _forming = new List<FormingGroup>();
        private readonly Dictionary<string, FormingGroup> _formingByProfile = new Dictionary<string, FormingGroup>();
        private readonly List<Action<BotOwner>> _bossUnitHandlers = new List<Action<BotOwner>>();   // PA-02-02
        private const float FormingDeadlineSoloSeconds = 30f;
        private const float FormingDeadlineGuestSeconds = 150f;   // cobre os 120 s por bot do FIKA
        private const int BossMaxAttempts = 2;                    // decisão do usuário: nunca uma terceira
        private const float FormingWatchdogStepSeconds = 0.5f;
        private static bool _hadPeerThisRaid;                     // PA-01-02: marcado em OnPeerJoinStarted; limpo em ClearStaticState

        /// <summary>ref: 029 — consultado por BotDespawnManager.IsGroupEligibleForTeleport (itens 024/027).</summary>
        public static bool IsGroupForming(BotOwner bot)
        {
            var id = bot?.Profile?.Id;
            return Instance != null && id != null && Instance._formingByProfile.ContainsKey(id);
        }

        private float CurrentFormingDeadlineSeconds()
            => (GetAliveHumanCount() > 1 || _hadPeerThisRaid || IsJoinPauseActive) ? FormingDeadlineGuestSeconds : FormingDeadlineSoloSeconds;

        private FormingGroup BeginForming(IList<Profile> profiles, ShallBeGroupParams group, string label)
        {
            var g = new FormingGroup { Group = group, StartedAt = Time.time, Label = label };
            for (int i = 0; i < profiles.Count; i++)
            {
                var id = profiles[i]?.Id;
                if (string.IsNullOrEmpty(id)) continue;
                g.Expected.Add(id);
                _formingByProfile[id] = g;
            }
            g.Deadline = Time.time + CurrentFormingDeadlineSeconds();

            // Handler único da formação. NÃO olha IamBoss: OnBotCreated dispara antes do SetBoss do jogo
            // (ref: Assembly-CSharp/EFT/BotSpawner.cs:1007 vs :1012-1016).
            g.Handler = (b) =>
            {
                var id = b?.Profile?.Id;
                if (id == null || g.Ended || !g.Expected.Contains(id)) return;
                g.Created.Add(b);
                EnsureNotOwnEnemy(b);   // ref: 031 — membro de outra facção não fica na lista de inimigos do próprio grupo
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Group member created: group={g.Label} id={b.Id} role={b.Profile.Info.Settings.Role} order={g.Created.Count}/{g.Expected.Count} t=+{Time.time - g.StartedAt:F1}s");
                StartCoroutine(LinkMemberNextFrame(g, b));
                if (g.Created.Count >= g.Expected.Count) EndForming(g, "completo");
            };
            _botsController.BotSpawner.OnBotCreated += g.Handler;
            _forming.Add(g);
            StartCoroutine(FormationWatchdog(g));
            return g;
        }

        // Prazo da formação; não corre durante a pausa de entrada de jogador (item 022)
        private IEnumerator FormationWatchdog(FormingGroup g)
        {
            while (!g.Ended)
            {
                yield return new WaitForSeconds(FormingWatchdogStepSeconds);
                if (g.Ended) yield break;
                if (IsJoinPauseActive) g.Deadline += FormingWatchdogStepSeconds;
                if (Time.time >= g.Deadline) EndForming(g, "prazo");
            }
        }

        private void EndForming(FormingGroup g, string reason)
        {
            if (g == null || g.Ended) return;   // idempotente: handler, watchdog e cancelamento podem chegar juntos
            g.Ended = true;
            if (g.Handler != null && _botsController?.BotSpawner != null)
                _botsController.BotSpawner.OnBotCreated -= g.Handler;
            foreach (var id in g.Expected)
            {
                if (_formingByProfile.TryGetValue(id, out var owner) && owner == g) _formingByProfile.Remove(id);
            }
            _forming.Remove(g);

            if (!g.Cancelled) EnsureSingleLeader(g);
            DetectTwoChiefs(g.Created, g.Label);

            // ref: 031 — grupo misto sem fogo amigo (segunda passada), bot de fora e vigia de morte do chefe
            for (int i = 0; i < g.Created.Count; i++) EnsureNotOwnEnemy(g.Created[i]);
            if (g.Ticket != null && !g.Cancelled)
            {
                CheckOutsiders(g.Ticket);
                for (int i = 0; i < g.Created.Count; i++)
                {
                    var m = g.Created[i];
                    if (IsAliveBot(m) && m.Boss != null && m.Boss.IamBoss) { WatchChief(g.Ticket, m); break; }
                }
            }

            if (Settings.enableDebugLogs.Value)
            {
                BotOwner chief = null;
                for (int i = 0; i < g.Created.Count; i++)
                    if (IsAliveBot(g.Created[i]) && g.Created[i].Boss != null && g.Created[i].Boss.IamBoss) { chief = g.Created[i]; break; }
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Group formed ({reason}): group={g.Label} expected={g.Expected.Count} created={g.Created.Count} missing={g.Expected.Count - g.Created.Count} chief={(chief != null ? chief.Id.ToString() : "-")} chiefFollowers={(chief != null ? chief.Boss.Followers.Count : 0)} t=+{Time.time - g.StartedAt:F1}s");
            }
        }

        /// <summary>ref: 029 — usado pelo item 030 quando um grupo é adiado: para os pedidos restantes e encerra a formação.</summary>
        private void CancelForming(FormingGroup g)
        {
            if (g == null || g.Ended) return;
            g.Cancelled = true;
            EndForming(g, "cancelado");
        }

        // ==== ref: 031 — grupo fechado: ticket por grupo do mod (perfis → grupo do jogo) ====
        private sealed class ModGroupTicket
        {
            public BotsGroup Group;
            public readonly List<BotOwner> Bots = new List<BotOwner>(4);   // PA-01-01 — quem já recebeu o grupo (ativado ou não)
            public string Label;
            public bool OutsiderWarned;
            public BotOwner WatchedChief;
        }

        private readonly Dictionary<string, ModGroupTicket> _groupTickets = new Dictionary<string, ModGroupTicket>();
        private readonly List<KeyValuePair<BotBoss, Action<BotOwner, List<BotOwner>>>> _chiefDeathSubs = new List<KeyValuePair<BotBoss, Action<BotOwner, List<BotOwner>>>>();
        private const float ChiefSuccessionWaitSeconds = 2f;   // PA-01-03 (b) — dá tempo para a troca do próprio jogo

        private ModGroupTicket RegisterGroupTicket(IList<Profile> profiles, string label)
        {
            var t = new ModGroupTicket { Label = label };
            for (int i = 0; i < profiles.Count; i++)
                if (!string.IsNullOrEmpty(profiles[i]?.Id)) _groupTickets[profiles[i].Id] = t;
            return t;
        }

        private void AddProfileToTicket(ModGroupTicket t, Profile p)
        {
            if (t != null && !string.IsNullOrEmpty(p?.Id)) _groupTickets[p.Id] = t;
        }

        private static bool IsAliveOrPending(BotOwner b)
            => b != null && !b.IsDead && (b.HealthController == null || b.HealthController.IsAlive);

        /// <summary>ref: 031 / PA-01-04 — consultado por ModGroupAssignPatch. hasAliveBot vem da lista do ticket, não de BotsGroup.Members.</summary>
        internal bool TryGetModGroup(string profileId, out BotsGroup group, out bool hasAliveBot)
        {
            group = null; hasAliveBot = false;
            if (string.IsNullOrEmpty(profileId) || !_groupTickets.TryGetValue(profileId, out var t)) return false;
            group = t.Group;
            for (int i = 0; i < t.Bots.Count; i++) if (IsAliveOrPending(t.Bots[i])) { hasAliveBot = true; break; }
            return true;
        }

        /// <summary>ref: 031 — chamado pelo patch ao entregar (created=false) ou criar (created=true) o grupo do bot.</summary>
        internal void OnModGroupAssigned(string profileId, BotOwner bot, BotsGroup group, bool created)
        {
            if (string.IsNullOrEmpty(profileId) || group == null || !_groupTickets.TryGetValue(profileId, out var t)) return;
            if (bot != null && !t.Bots.Contains(bot)) t.Bots.Add(bot);
            if (!created) return;
            t.Group = group;
            group.Lock();   // ref: Assembly-CSharp/BotsGroup.cs:350 — só a busca da zona lê Locked (BotZoneGroupsDictionary.cs:66)
            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Group closed: {t.Label}");
        }

        // ref: 031 — ao juntar, method_4 (BotSpawner.cs:861-877) pode ter marcado o membro de outra facção como inimigo do
        // próprio grupo; depois de membro, AddEnemy o recusa (BotsGroup.cs:643-649). RemoveEnemy também limpa Neutrals e a
        // memória dos membros (BotsGroup.cs:733-748). O SAIN lê essa mesma lista (EnemyListController.cs:354).
        private static void EnsureNotOwnEnemy(BotOwner member)
        {
            try
            {
                var grp = member?.BotsGroup;
                string pid = member?.Profile?.Id;
                if (grp?.Enemies == null || string.IsNullOrEmpty(pid)) return;
                // Procura pela própria chave IPlayer da lista (evita converter Player → IPlayer, que exige a DLL de voz)
                IPlayer found = null;
                foreach (var kv in grp.Enemies)
                {
                    if (kv.Key != null && kv.Key.ProfileId == pid) { found = kv.Key; break; }
                }
                if (found != null) grp.RemoveEnemy(found);
            }
            catch (Exception ex)
            {
                if (Settings.enableDebugLogs.Value) Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] EnsureNotOwnEnemy: {ex.Message}");
            }
        }

        // Aviso único por grupo: alguém no grupo do mod que não é dele (o mod não remove)
        private void CheckOutsiders(ModGroupTicket t)
        {
            var grp = t?.Group;
            if (grp == null || t.OutsiderWarned) return;
            for (int i = 0; i < grp.MembersCount; i++)
            {
                var m = grp.Member(i);
                if (m == null || t.Bots.Contains(m)) continue;
                t.OutsiderWarned = true;
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Bot de fora no grupo do mod: {t.Label} mapa={GetCurrentMapName()} bot={m.Profile?.Info?.Nickname ?? m.Id.ToString()} ({m.Profile?.Info?.Settings?.Role}). O mod não o remove.");
                return;
            }
        }

        // PA-01-03 (b) — vigia a morte do chefe de um grupo do mod (exceção à regra do 029: só nos grupos do mod)
        private void WatchChief(ModGroupTicket t, BotOwner chief)
        {
            if (t == null || chief?.Boss == null || t.WatchedChief == chief) return;
            t.WatchedChief = chief;
            Action<BotOwner, List<BotOwner>> h = null;
            h = (dead, followers) =>
            {
                Vector3 deadPos = dead != null ? dead.Position : Vector3.zero;
                if (this != null && isActiveAndEnabled) StartCoroutine(ChiefSuccession(t, dead, deadPos));
            };
            chief.Boss.OnBossDead += h;   // ref: Assembly-CSharp/BotBoss.cs:72, disparado em Dispose (:317-331)
            _chiefDeathSubs.Add(new KeyValuePair<BotBoss, Action<BotOwner, List<BotOwner>>>(chief.Boss, h));
        }

        private IEnumerator ChiefSuccession(ModGroupTicket t, BotOwner dead, Vector3 deadPos)
        {
            yield return new WaitForSeconds(ChiefSuccessionWaitSeconds);   // o jogo pode ter promovido alguém (BossGroup.cs:18-29)
            var alive = new List<BotOwner>(t.Bots.Count);
            for (int i = 0; i < t.Bots.Count; i++)
            {
                var b = t.Bots[i];
                if (b == dead || !IsAliveBot(b)) continue;
                if (b.Boss != null && b.Boss.IamBoss) { WatchChief(t, b); yield break; }   // já tem chefe: não mexe
                alive.Add(b);
            }
            if (alive.Count < 2) yield break;   // sozinho não precisa de chefe

            BotOwner next = null;
            float best = float.MaxValue;
            for (int i = 0; i < alive.Count; i++)
            {
                float d = (alive[i].Position - deadPos).sqrMagnitude;
                if (d < best) { best = d; next = alive[i]; }
            }
            if (next?.Boss == null) yield break;

            int released = 0;
            try
            {
                // Soltar quem ainda segue o chefe morto (BotFollower.cs:50 HaveBoss = BossToFollow != null; :249-258)
                for (int i = 0; i < alive.Count; i++)
                {
                    var f = alive[i].BotFollower;
                    if (f?.BossToFollow != null && !f.BossToFollow.IsAlive) { f.BossToFollow = null; released++; }
                }
                next.Boss.SetBoss(alive.Count - 1);   // ref: Assembly-CSharp/BotBoss.cs:151
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Chief succession error ({t.Label}): {ex.Message}");
                yield break;
            }
            WatchChief(t, next);
            DetectTwoChiefs(alive, t.Label);
            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Chief succession: {next.Id} ({next.Profile?.Info?.Settings?.Role}) named chief of {t.Label} ({alive.Count - 1} followers, {released} released).");
        }

        // ref: 030 — membro que não será pedido (sem ponto fora de vista) sai dos esperados; a formação pode terminar já
        private void DropExpectedMember(FormingGroup g, string profileId)
        {
            if (g == null || g.Ended || string.IsNullOrEmpty(profileId)) return;
            if (!g.Expected.Remove(profileId)) return;
            if (_formingByProfile.TryGetValue(profileId, out var owner) && owner == g) _formingByProfile.Remove(profileId);
            if (g.Created.Count >= g.Expected.Count) EndForming(g, "completo (membro sem ponto descartado)");
        }

        // Só nomeia se NENHUM membro vivo é chefe; nunca rebaixa (decisão do usuário em 2026-11-09)
        private void EnsureSingleLeader(FormingGroup g)
        {
            BotOwner firstAlive = null;
            int alive = 0;
            for (int i = 0; i < g.Created.Count; i++)
            {
                var m = g.Created[i];
                if (!IsAliveBot(m)) continue;
                if (m.Boss != null && m.Boss.IamBoss) return;   // já tem chefe: não mexe
                alive++;
                if (firstAlive == null) firstAlive = m;
            }
            if (firstAlive == null || alive < 2 || firstAlive.Boss == null) return;   // sozinho não precisa de chefe
            try
            {
                // ref: CR-01-01 (029) — quem ainda "segue" o chefe morto recusa o convite do novo chefe (BotBoss.cs:195,
                // HaveBoss = BossToFollow != null, BotFollower.cs:50), e o BotFollower.Dispose do jogo só limpa a referência
                // se o chefe ainda estiver vivo (BotFollower.cs:249-258). Solta só os membros vivos deste grupo; não mexe em
                // IamBoss de ninguém.
                int released = 0;
                for (int i = 0; i < g.Created.Count; i++)
                {
                    var m = g.Created[i];
                    if (!IsAliveBot(m) || m.BotFollower == null) continue;
                    var followed = m.BotFollower.BossToFollow;
                    if (followed != null && !followed.IsAlive)
                    {
                        m.BotFollower.BossToFollow = null;
                        released++;
                    }
                }

                firstAlive.Boss.SetBoss(alive - 1);              // ref: Assembly-CSharp/BotBoss.cs:151 (UpdateFollowers convida o grupo)
                if (g.Group != null) g.Group.IsBossSetted = true; // ref: Assembly-CSharp/ShallBeGroupParams.cs:13
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Group without living chief: {firstAlive.Id} named chief of {g.Label} ({alive - 1} followers, {released} released from dead chief).");
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] EnsureSingleLeader error ({g.Label}): {ex.Message}");
            }
        }

        // Detector sempre ligado: mais de um chefe vivo no mesmo grupo do mod
        private void DetectTwoChiefs(List<BotOwner> members, string label)
        {
            int chiefs = 0;
            string ids = "";
            for (int i = 0; i < members.Count; i++)
            {
                var m = members[i];
                if (!IsAliveBot(m) || m.Boss == null || !m.Boss.IamBoss) continue;
                chiefs++;
                ids += (ids.Length > 0 ? ", " : "") + (m.Profile?.Info?.Nickname ?? m.Id.ToString());
            }
            if (chiefs > 1)
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Grupo com {chiefs} chefes: {label} mapa={GetCurrentMapName()} chefes=[{ids}]");
        }

        private static bool IsAliveBot(BotOwner b)
            => b != null && !b.IsDead && b.HealthController != null && b.HealthController.IsAlive;

        private static Vector3? FirstAliveCreatedPosition(FormingGroup g)
        {
            for (int i = 0; i < g.Created.Count; i++)
                if (IsAliveBot(g.Created[i])) return g.Created[i].Position;
            return null;
        }

        // Liga um membro ao chefe vivo do grupo, um quadro depois do nascimento (o jogo nomeia depois do OnBotCreated)
        private IEnumerator LinkMemberNextFrame(FormingGroup g, BotOwner member)
        {
            yield return null;
            BotOwner chief = null;
            for (int i = 0; i < g.Created.Count; i++)
            {
                var m = g.Created[i];
                if (IsAliveBot(m) && m.Boss != null && m.Boss.IamBoss) { chief = m; break; }
            }
            LinkToChief(chief, member);
        }

        // Nunca chama SetBoss: só junta ao BotsGroup do chefe e oferece o membro como seguidor (ref: BotBoss.cs:185-202)
        private void LinkToChief(BotOwner chief, BotOwner member)
        {
            if (chief == null || member == null || chief == member || !IsAliveBot(chief) || !IsAliveBot(member)) return;
            try
            {
                if (chief.Boss == null || !chief.Boss.IamBoss) return;
                if (chief.BotsGroup != null && member.BotsGroup != chief.BotsGroup)
                    chief.BotsGroup.AddMember(member, onActivation: false);
                if (member.BotFollower != null && !member.BotFollower.HaveBoss && member.Boss != null && !member.Boss.IamBoss)
                    chief.Boss.OfferSelf(member);
                if (member.BotFollower != null && member.BotFollower.HaveBoss)
                    member.Tactic?.SetTactic(BotsGroup.BotCurrentTactic.Protect);
            }
            catch (Exception ex)
            {
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Follower link warning: {ex.Message}");
            }
        }

        private void AddUnitHandler(Action<BotOwner> h)
        {
            _botsController.BotSpawner.OnBotCreated += h;
            _bossUnitHandlers.Add(h);
        }

        private void RemoveUnitHandler(Action<BotOwner> h)
        {
            if (_botsController?.BotSpawner != null) _botsController.BotSpawner.OnBotCreated -= h;
            _bossUnitHandlers.Remove(h);
        }

        // PA-02-02 — a Unity não roda o finally de corrotina parada: tudo que ficou assinado sai aqui (StopSpawnLoops)
        private void ResetGroupFormationState()
        {
            var spawner = _botsController?.BotSpawner;
            for (int i = 0; i < _forming.Count; i++)
            {
                _forming[i].Ended = true;
                if (spawner != null && _forming[i].Handler != null) spawner.OnBotCreated -= _forming[i].Handler;
            }
            _forming.Clear();
            _formingByProfile.Clear();
            for (int i = 0; i < _bossUnitHandlers.Count; i++)
                if (spawner != null) spawner.OnBotCreated -= _bossUnitHandlers[i];
            _bossUnitHandlers.Clear();

            // ref: 031 — tickets de grupo e vigias de morte do chefe
            for (int i = 0; i < _chiefDeathSubs.Count; i++)
            {
                try { if (_chiefDeathSubs[i].Key != null) _chiefDeathSubs[i].Key.OnBossDead -= _chiefDeathSubs[i].Value; } catch { }
            }
            _chiefDeathSubs.Clear();
            _groupTickets.Clear();
        }

        // ==== ref: 029 — chefe com guardas: chefe primeiro, guardas depois da confirmação, até 2 tentativas ====
        private IEnumerator SpawnBossWithGuardsCoroutine(SpawnGroupData unit, BotZone firstZone)
        {
            string map = GetCurrentMapName();
            BotZone zone = firstZone;

            for (int attempt = 1; attempt <= BossMaxAttempts; attempt++)
            {
                if (attempt > 1 && unit.Info != null)
                {
                    // PA-02-04 — a zona pode ter sido a causa: escolhe de novo pela regra do painel
                    var rezone = GetZoneFromConfig(unit.Info, map.ToLower(), unit.Role);
                    if (rezone != null) zone = rezone;
                }
                if (zone == null)
                    zone = TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController?.BotSpawner, false, map, unit.Role);

                BotOwner boss = null;
                float waited = 0f;
                string noPointReason = null;
                ModGroupTicket unitTicket = null;   // ref: 031
                // ref: 030 — o chefe também nunca nasce à vista: pré-checagem antes de criar o perfil; sem ponto = tentativa falha
                if (zone != null && SpawnPointSelector.Choose(zone, unit.Role, true, null, out _, out _) == null)
                    noPointReason = "sem ponto fora de vista";
                if (zone != null && noPointReason == null)
                {
                    BotCreationDataClass bossData = null;
                    yield return StartCoroutine(CreateBotDataCoroutine(unit.Role, unit.Difficulty, 1, new BotSpawnParams(), r => bossData = r));

                    string bossId = (bossData?.Profiles != null && bossData.Profiles.Count > 0) ? bossData.Profiles[0]?.Id : null;
                    if (bossId != null)
                    {
                        unitTicket = RegisterGroupTicket(bossData.Profiles, $"{unit.Role}+guardas");   // ref: 031 — grupo fechado do chefe
                        Action<BotOwner> onBoss = (b) => { if (b?.Profile != null && b.Profile.Id == bossId) boss = b; };
                        AddUnitHandler(onBoss);
                        OpenMaterializationIfInstrumented(bossId);
                        // ref: 030 — segunda escolha imediatamente antes do pedido
                        if (!TryRequestModSpawn(zone, bossData, unit.Role, null, out _))
                        {
                            RemoveUnitHandler(onBoss);
                            noPointReason = "sem ponto fora de vista";
                            bossData = null;
                        }

                        if (bossData != null)
                        {
                            float deadline = Time.time + CurrentFormingDeadlineSeconds();
                            while (boss == null && !bossData.SpawnStopped && Time.time < deadline)
                            {
                                if (IsJoinPauseActive) deadline += Time.deltaTime;   // item 022
                                waited += Time.deltaTime;
                                yield return null;
                            }
                            RemoveUnitHandler(onBoss);

                            // Cancela a tentativa: se o chefe terminar de nascer depois, o jogo o retira do mapa sem OnBotCreated
                            // (ref: Assembly-CSharp/BotCreationDataClass.cs:142-146; EFT/BotSpawner.cs:981-995)
                            if (boss == null) bossData.StopSpawn();
                        }
                    }
                }

                if (boss == null)
                {
                    string why = noPointReason != null ? noPointReason : $"não nasceu em {waited:F0}s";
                    string msg = $"[TRL-DynamicSpawn] Chefe {unit.Role}: {why} (tentativa {attempt}/{BossMaxAttempts}, mapa {map}, zona '{zone?.NameZone ?? "nenhuma"}').";
                    if (attempt < BossMaxAttempts) Plugin.LogSource.LogWarning(msg + " Tentando de novo.");
                    else Plugin.LogSource.LogError(msg + " Chefe e guardas descartados.");
                    continue;
                }

                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Boss unit: {unit.Role} born (attempt {attempt}, {waited:F1}s) in '{zone?.NameZone}'; spawning {unit.Guards.Length} guard(s).");

                yield return null;   // o jogo pode estar terminando de configurar o bot (OnBotCreated vem antes do resto, BotSpawner.cs:1007)
                yield return StartCoroutine(SpawnGuardsForBoss(unit, boss, zone, unitTicket));
                yield break;
            }
        }

        private IEnumerator SpawnGuardsForBoss(SpawnGroupData unit, BotOwner boss, BotZone requestedZone, ModGroupTicket unitTicket = null)
        {
            var guards = unit.Guards;
            string label = $"{unit.Role}+{guards.Length} guardas";

            // Verifica antes de nomear: só chama SetBoss se o chefe ainda não é chefe (ref: Assembly-CSharp/BotBoss.cs:151)
            try
            {
                if (IsAliveBot(boss) && boss.Boss != null && !boss.Boss.IamBoss) boss.Boss.SetBoss(guards.Length);
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Boss SetBoss error ({label}): {ex.Message}");
            }

            // PA-02-03 — guardas na zona real do chefe: mesmo BotsGroup (BotSpawner.cs:327) e busca de chefe (BotFollower.cs:215)
            BotZone guardZone = boss.BotsGroup?.BotZone ?? requestedZone;

            var members = new List<BotOwner> { boss };
            var expectedIds = new HashSet<string>();
            Action<BotOwner> onGuard = (b) =>
            {
                var id = b?.Profile?.Id;
                if (id == null || !expectedIds.Contains(id)) return;
                members.Add(b);
                StartCoroutine(LinkGuardNextFrame(boss, b, unitTicket));   // ref: CR-01-01 (031) — liga ao chefe atual (boss ou guarda promovido)
            };
            AddUnitHandler(onGuard);

            float staggerDelay = Settings.enableSmoothSpawning.Value
                ? Mathf.Clamp(Settings.smoothSpawningDelay.Value, 0.8f, 1.8f)
                : UnityEngine.Random.Range(1.2f, 1.5f);

            for (int i = 0; i < guards.Length; i++)
            {
                BotCreationDataClass guardData = null;
                yield return StartCoroutine(CreateBotDataCoroutine(guards[i], unit.Difficulty, 1, new BotSpawnParams(), r => guardData = r));
                string guardId = (guardData?.Profiles != null && guardData.Profiles.Count > 0) ? guardData.Profiles[0]?.Id : null;
                if (guardId == null) continue;

                // ref: 030 — guarda também nunca nasce à vista: ponto aprovado mais perto do chefe; sem ponto, o guarda não nasce
                expectedIds.Add(guardId);
                if (unitTicket != null) AddProfileToTicket(unitTicket, guardData.Profiles[0]);   // ref: 031 — entra no grupo do chefe
                OpenMaterializationIfInstrumented(guardId);
                Vector3? nearBoss = IsAliveBot(boss) ? boss.Position : (Vector3?)null;
                if (!TryRequestModSpawn(guardZone, guardData, guards[i], nearBoss, out _))
                {
                    expectedIds.Remove(guardId);
                    WarnSpawnDeferredThrottled(guardZone, guards[i]);
                    continue;
                }
                yield return new WaitForSeconds(staggerDelay);
            }

            // Guardas que chegam tarde (FIKA) continuam sendo ligados até o prazo da unidade
            float deadline = Time.time + CurrentFormingDeadlineSeconds();
            while (members.Count - 1 < expectedIds.Count && Time.time < deadline)
            {
                if (IsJoinPauseActive) deadline += FormingWatchdogStepSeconds;
                yield return new WaitForSeconds(FormingWatchdogStepSeconds);
            }
            RemoveUnitHandler(onGuard);

            DetectTwoChiefs(members, label);

            // ref: CR-01-01 (031) — regra do usuário (2026-11-10): chefe morto → um guarda vira líder; se esse guarda morrer,
            // outro guarda vira líder (mesma ChiefSuccession dos esquadrões: espera 2 s, checa antes, nunca rebaixa).
            // Os guardas de um chefe são "compatíveis" entre si no jogo (BotSettingsRepoClass.cs:286-380), então aceitam o colega.
            if (unitTicket != null)
            {
                if (IsAliveBot(boss)) WatchChief(unitTicket, boss);
                else
                {
                    Vector3 bossPos = Vector3.zero;
                    try { bossPos = boss.Position; } catch { }
                    StartCoroutine(ChiefSuccession(unitTicket, boss, bossPos));   // chefe morreu enquanto os guardas nasciam
                }
            }

            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Boss unit formed: {label} guardsBorn={members.Count - 1}/{expectedIds.Count} bossIsChief={(boss.Boss != null && boss.Boss.IamBoss)} bossFollowers={(boss.Boss != null ? boss.Boss.Followers.Count : 0)}");
        }

        private IEnumerator LinkGuardNextFrame(BotOwner boss, BotOwner guard, ModGroupTicket unitTicket = null)
        {
            yield return null;
            // ref: CR-01-01 (031) — se o chefe original morreu, liga ao guarda que virou líder (o mod não promove aqui)
            BotOwner chief = IsAliveBot(boss) ? boss : unitTicket?.WatchedChief;
            LinkToChief(chief, guard);
        }

        public bool IsValidSpawnZone(BotZone zone, string mapName, WildSpawnType? role = null, Vector3? overridePosition = null, double? overrideSafeDistance = null)
        {
            if (zone == null && overridePosition == null) return false;

            var mapSettings = MapNameHelper.GetMapSettings(_serverConfig, mapName);
            double safeDist = overrideSafeDistance ?? (mapSettings != null ? mapSettings.SafeZoneDistance : (mapName == "factory4_day" || mapName == "factory4_night" || mapName == "sandbox" || mapName == "sandbox_high" ? 15.0 : 30.0));
            bool enableLos = TRLDynamicSpawn.Helpers.Settings.enableLoSCulling.Value;
            float losDist = TRLDynamicSpawn.Helpers.Settings.losCullingDistance.Value;

            var playersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
            if (playersList == null || playersList.Count == 0) return true;

            var players = new List<Player>();
            foreach (var p in playersList)
            {
                if (p == null || p.Profile == null || p.Profile.Info == null) continue;
                if (p.IsAI && !p.IsYourPlayer) continue;
                if (IsHeadlessPlayer(p)) continue;

                players.Add(p);
            }

            if (players.Count == 0) return true;

            // Use the override custom position if provided, else the BotZone's center
            Vector3 zonePos = overridePosition ?? zone.transform.position;

            // Se for bot comum (PMC ou Scav), ele deve estar dentro da bolha de spawn
            if (role != null)
            {
                WildSpawnType rType = role.Value;

                // ref: 020 — defesa adicional (o fallback principal já exclui essas zonas do pool,
                // mas isso cobre o chamador de GetZoneFromConfig e qualquer refator futuro).
                if (SpawnPointHelper.IsCommonPmcRole(rType) && zone != null && SpawnPointHelper.IsRaiderExclusiveZone(mapName, zone.NameZone))
                {
                    return false;
                }

                bool isCommonBot = rType == WildSpawnType.pmcUSEC || rType == WildSpawnType.pmcBEAR || rType == WildSpawnType.assault;
                if (isCommonBot)
                {
                    float maxDist = 300f;
                    bool isBubbleEnabled = TRLDynamicSpawn.Helpers.Settings.enableSpawnBubble.Value;

                    if (mapSettings != null)
                    {
                        isBubbleEnabled = isBubbleEnabled && mapSettings.EnableSpawnBubble;
                        maxDist = mapSettings.SpawnBubbleDistance;
                    }

                    if (isBubbleEnabled)
                    {
                        float maxDistSq = maxDist * maxDist;
                        bool closeEnoughToAnyPlayer = false;
                        for (int pIdx = 0; pIdx < players.Count; pIdx++)
                        {
                            var player = players[pIdx];
                            if (player == null || player.Profile == null || player.Profile.Info == null) continue;
                            if (player.IsAI && !player.IsYourPlayer) continue;

                            Vector3 diff = player.Position - zonePos;
                            if (diff.sqrMagnitude <= maxDistSq)
                            {
                                closeEnoughToAnyPlayer = true;
                                break;
                            }
                        }
                        if (!closeEnoughToAnyPlayer)
                        {
                            return false; // Fora do raio da bolha, inválida
                        }
                    }
                }
            }

            float heightLimit = (mapName.Contains("factory") || mapName.Contains("sandbox") || mapName.Contains("laboratory") || mapName.Contains("interchange") || mapName.Contains("tarkovstreets") || mapName.Contains("shoreline") || mapName.Contains("rezervbase")) ? 4.0f : 15.0f;

            foreach (var player in players)
            {
                if (player == null || player.Profile == null || player.Profile.Info == null) continue;
                if (player.IsAI && !player.IsYourPlayer) continue;

                // Safe Zone Distance Check (Losango 3D / Bipirâmide Otimizado sem alocação de Heap)
                float dx = player.Position.x - zonePos.x;
                float dz = player.Position.z - zonePos.z;
                float dh = (float)System.Math.Sqrt(dx * dx + dz * dz);
                float dv = System.Math.Abs(player.Position.y - zonePos.y);

                float limitW = System.Math.Max((float)safeDist, 5f);
                float limitH = System.Math.Max(heightLimit, 3f);

                if ((dh / limitW) + (dv / limitH) <= 1.0f)
                {
                    return false;
                }
            }

            // Checagem de LoS com cache e filtro de 150m: se algum jogador possuir linha de visão direta, a zona é recusada
            if (enableLos && LoSCache.CheckLoSToPlayers(zonePos, players, losDist))
            {
                return false;
            }

            return true;
        }


        private BotZone GetHotzone(EliteLocationInfo info, string mapName, WildSpawnType role = WildSpawnType.assault)
        {
            if (info == null) return null;
            int chance = GetChanceForMap(info, mapName);
            if (chance > 0 && UnityEngine.Random.Range(1, 101) <= chance)
            {
                string zonesString = GetZonesForMap(info, mapName);
                if (!string.IsNullOrEmpty(zonesString))
                {
                    string[] possibleZones = zonesString.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToArray();
                    if (possibleZones.Length > 0)
                    {
                        string selectedZoneName = possibleZones[UnityEngine.Random.Range(0, possibleZones.Length)];

                        // ref: 020 — mesmo que alguém configure BotZoneGate1/BotZoneGate2 manualmente como
                        // hotzone pra sptUsec/sptBear no painel web, a zona é fisicamente inadequada (fechada,
                        // sem rota de fuga, reservada a Raiders) — recusar aqui. Se BossZone.Laboratory estiver
                        // configurado (não-vazio), isso faz o slot ser descartado neste ciclo (comportamento já
                        // existente abaixo em SpawnGroup pra "zona configurada indisponível"); se BossZone.Laboratory
                        // estiver vazio (cenário padrão/relatado), cai no pool genérico já filtrado.
                        if (SpawnPointHelper.IsCommonPmcRole(role) && SpawnPointHelper.IsRaiderExclusiveZone(mapName, selectedZoneName))
                        {
                            return null;
                        }

                        var allZones = LocationScene.GetAllObjects<BotZone>();
                        return allZones != null ? allZones.FirstOrDefault(z => z.NameZone == selectedZoneName) : null;
                    }
                }
            }
            return null;
        }

        private int GetChanceForMap(EliteLocationInfo info, string mapName)
        {
            switch (mapName)
            {
                case "bigmap": return info.SpawnChance.Customs;
                case "factory4_day":
                case "factory4_night": return info.SpawnChance.Factory4Day;
                case "interchange": return info.SpawnChance.Interchange;
                case "laboratory": return info.SpawnChance.Laboratory;
                case "lighthouse": return info.SpawnChance.Lighthouse;
                case "rezervbase": return info.SpawnChance.Reserve;
                case "shoreline": return info.SpawnChance.Shoreline;
                case "tarkovstreets": return info.SpawnChance.TarkovStreets;
                case "woods": return info.SpawnChance.Woods;
                case "sandbox":
                case "sandbox_high": return info.SpawnChance.GroundZero;
                default: return 0;
            }
        }

        private string GetZonesForMap(EliteLocationInfo info, string mapName)
        {
            switch (mapName)
            {
                case "bigmap": return info.BossZone.Customs;
                case "factory4_day":
                case "factory4_night": return info.BossZone.Factory4Day;
                case "interchange": return info.BossZone.Interchange;
                case "laboratory": return info.BossZone.Laboratory;
                case "lighthouse": return info.BossZone.Lighthouse;
                case "rezervbase": return info.BossZone.Reserve;
                case "shoreline": return info.BossZone.Shoreline;
                case "tarkovstreets": return info.BossZone.TarkovStreets;
                case "woods": return info.BossZone.Woods;
                case "sandbox":
                case "sandbox_high": return info.BossZone.GroundZero;
                default: return "";
            }
        }

        private void InitializeSniperZonesForRaid(string mapName)
        {
            AllowedSniperZones.Clear();
            BlockedSniperZones.Clear();

            try
            {
                var currentMapSettings = MapNameHelper.GetMapSettings(_serverConfig, mapName);
                int mapSniperChance = currentMapSettings != null ? currentMapSettings.SniperChance : 30;

                var snipeZones = ZoneCache.GetSniperZones();
                if (snipeZones == null || snipeZones.Count == 0) return;

                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Initializing {snipeZones.Count} physical sniper zones on {mapName} with SniperChance={mapSniperChance}%...");

                foreach (var sz in snipeZones)
                {
                    if (sz == null) continue;

                    // Trava estrita anti-fusão de corpos: cravando 1 bot máximo por zona de sniper
                    _maxPersonsField?.SetValue(sz, 1);

                    // Sorteio individual para cada torre / ponto de sniper do mapa
                    bool allowed = UnityEngine.Random.Range(1, 101) <= mapSniperChance;
                    if (allowed)
                    {
                        AllowedSniperZones.Add(sz.NameZone);
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Sniper Zone '{sz.NameZone}': ALLOWED (Passed {mapSniperChance}% chance roll). MaxPersons=1.");
                    }
                    else
                    {
                        BlockedSniperZones.Add(sz.NameZone);
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Sniper Zone '{sz.NameZone}': BLOCKED (Failed {mapSniperChance}% chance roll).");

                        // Bloqueia a zona no controlador nativo de zonas da EFT
                        _botsController?.ZonesLeaveController?.BlockZoneFor(sz, WildSpawnType.marksman);
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error in InitializeSniperZonesForRaid: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void AdjustVanillaBossWaves()
        {
            try
            {
                var game = Singleton<IBotGame>.Instance;
                if (game == null || game.BossSpawnScenario == null || game.BossSpawnScenario.BossSpawnWaves == null)
                {
                    Plugin.LogSource.LogWarning("[TRL-DynamicSpawn] BossSpawnScenario or BossSpawnWaves is null. Cannot adjust vanilla boss waves.");
                    return;
                }

                string mapName = GetCurrentMapName().ToLower();
                if (string.IsNullOrEmpty(mapName)) return;

                var waves = game.BossSpawnScenario.BossSpawnWaves;
                bool debugLogs = Settings.enableDebugLogs.Value;
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Adjusting {waves.Length} vanilla boss waves using server configurations...");

                foreach (var wave in waves)
                {
                    if (wave == null || wave.BossName == null) continue;

                    string bossNameLower = wave.BossName.ToLower();

                    if (debugLogs)
                    {
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Native wave found: Name={wave.BossName}, VanillaChance={wave.BossChance}%, VanillaZone='{wave.BossZone}', IgnoreMaxBots(snapshot)={wave.IgnoreMaxBots}, Trigger='{wave.TriggerName}:{wave.TriggerId}', Time={wave.Time}");   // ref: 024 / PA-01-02 — instantâneo ~30 s após o início, NÃO o valor de origem (o valor de origem está no log "Special wave Spawn")
                    }

                    EliteLocationInfo bossInfo = null;

                    if (bossNameLower == "bossknight") bossInfo = _serverConfig?.EliteConfig?.BossKnight;
                    else if (bossNameLower == "bosstagilla") bossInfo = _serverConfig?.EliteConfig?.BossTagilla;
                    else if (bossNameLower == "bosskilla") bossInfo = _serverConfig?.EliteConfig?.BossKilla;
                    else if (bossNameLower == "bosszryachiy") bossInfo = _serverConfig?.EliteConfig?.BossZryachiy;
                    else if (bossNameLower == "bossgluhar") bossInfo = _serverConfig?.EliteConfig?.BossGluhar;
                    else if (bossNameLower == "bosssanitar") bossInfo = _serverConfig?.EliteConfig?.BossSanitar;
                    else if (bossNameLower == "bosskolontay") bossInfo = _serverConfig?.EliteConfig?.BossKolontay;
                    else if (bossNameLower == "bossreshala" || bossNameLower == "bossbully") bossInfo = _serverConfig?.EliteConfig?.BossReshala;
                    else if (bossNameLower == "bosskaban" || bossNameLower == "bossboar") bossInfo = _serverConfig?.EliteConfig?.BossKaban;
                    else if (bossNameLower == "bossshturman" || bossNameLower == "bosskojaniy") bossInfo = _serverConfig?.EliteConfig?.BossShturman;
                    else if (bossNameLower == "bosspartisan") bossInfo = _serverConfig?.EliteConfig?.BossPartisan;
                    // "pmcbot" (Raiders) removido deliberadamente — ref: CR-017-01. Raiders são facção/esquadrão com
                    // várias ondas nativas por mapa (16 em Labs), não chefe único; a config do painel pra Raiders é só
                    // pra fila de bots adicionais/RandomRaiderGroup, nunca pra onda nativa. Único controle sobre a
                    // onda nativa é DisableVanillaRaiders (Patches.cs:547).
                    else if (bossNameLower == "arenafighterevent") bossInfo = _serverConfig?.EliteConfig?.Bloodhounds;
                    else if (bossNameLower == "sectantpriest") bossInfo = _serverConfig?.EliteConfig?.Cultists;
                    else if (bossNameLower == "gifter") bossInfo = _serverConfig?.EliteConfig?.BossGifter;
                    else if (bossNameLower == "exusec") bossInfo = _serverConfig?.EliteConfig?.Rogues;
                    // "exusec" (Rogues) mantido por ora — fora de escopo do item 017. Rogues nascem normalmente em
                    // Lighthouse hoje apesar do mesmo acoplamento; o log acima existe pra reunir dado real antes de
                    // decidir se um item futuro remove esta linha também.

                    if (bossInfo != null)
                    {
                        // Regra Vanilla: Se for wave de Cultistas nativos e a raid for diurna, desativa o spawn nativo
                        if (bossNameLower == "sectantpriest" && !IsNightTimeForCultists())
                        {
                            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Disabling native Cultists (sectantpriest) wave on {mapName} due to day time.");
                            wave.BossChance = 0;
                            continue;
                        }

                        int spawnChance = GetBossChanceForMap(bossInfo.SpawnChance, mapName);
                        string spawnZones = GetBossZoneForMap(bossInfo.BossZone, mapName);

                        wave.BossChance = (float)spawnChance;
                        if (!string.IsNullOrEmpty(spawnZones))
                        {
                            wave.BossZone = spawnZones;
                            var configuredZoneNames = spawnZones.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToArray();
                            var allZones = ZoneCache.GetAllZones();
                            if (allZones != null && configuredZoneNames.Length > 0)
                            {
                                var matchingBotZones = allZones.Where(z => z != null && configuredZoneNames.Any(cz => string.Equals(cz, z.NameZone, StringComparison.OrdinalIgnoreCase))).ToList();
                                if (matchingBotZones.Count > 0)
                                {
                                    wave.PossibleShuffledZones = matchingBotZones;
                                    wave.BornZone = matchingBotZones[UnityEngine.Random.Range(0, matchingBotZones.Count)].NameZone;
                                }
                            }
                        }

                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Configured vanilla boss wave {wave.BossName}: Chance={wave.BossChance}%, Zones='{wave.BossZone}'");
                    }
                    else if (debugLogs)
                    {
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Native wave '{wave.BossName}' not recognized by any panel config — left 100% untouched (VanillaChance={wave.BossChance}%, VanillaZone='{wave.BossZone}').");
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error adjusting vanilla boss waves: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private bool HasNativeVanillaWave(string bossNameLower)
        {
            var game = Singleton<IBotGame>.Instance;
            if (game == null || game.BossSpawnScenario == null || game.BossSpawnScenario.BossSpawnWaves == null)
                return false;

            return game.BossSpawnScenario.BossSpawnWaves.Any(w =>
            {
                if (w == null || w.BossName == null) return false;
                string wName = w.BossName.ToLower();
                if (wName == bossNameLower) return true;

                if ((bossNameLower == "bossbully" || bossNameLower == "bossreshala") && (wName == "bossbully" || wName == "bossreshala")) return true;
                if ((bossNameLower == "bossboar" || bossNameLower == "bosskaban") && (wName == "bossboar" || wName == "bosskaban")) return true;
                if ((bossNameLower == "bosskojaniy" || bossNameLower == "bossshturman") && (wName == "bosskojaniy" || wName == "bossshturman")) return true;

                return false;
            });
        }

        public static bool IsNightTimeForCultists()
        {
            try
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                if (gameWorld == null || gameWorld.GameDateTime == null) return true;

                DateTime currentInRaidTime = gameWorld.GameDateTime.Calculate();
                int hour = currentInRaidTime.Hour;

                // Regra Vanilla Tarkov: Cultistas só nascem de noite (22:00 às 06:00)
                return hour >= 22 || hour < 6;
            }
            catch
            {
                return true;
            }
        }

        private IEnumerator CultistDawnEvacuationWatcher()
        {
            // Se a raid já iniciou em horário diurno, cultistas nunca spawnam e a rotina encerra imediatamente sem custo de CPU
            if (!IsNightTimeForCultists())
            {
                Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] Raid started in daytime. Cultist dawn evacuation watcher completed (no-op).");
                yield break;
            }

            Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] Night raid detected. Cultist dawn evacuation watcher active (heartbeat: 30s)...");

            while (true)
            {
                yield return new WaitForSeconds(30f);

                // Ao amanhecer (06:00 às 21:59)
                if (!IsNightTimeForCultists())
                {
                    Plugin.LogSource.LogInfo("[TRL-DynamicSpawn] Dawn reached (06:00). Initiating organic evacuation for all alive cultists...");

                    try
                    {
                        var botOwners = _botsController?.Bots?.BotOwners;
                        if (botOwners != null)
                        {
                            int cultistCount = 0;
                            foreach (var bot in botOwners)
                            {
                                if (bot == null || bot.Profile?.Info?.Settings == null) continue;

                                if (SpawnPointHelper.IsCultistRole(bot.Profile.Info.Settings.Role))
                                {
                                    if (bot.HealthController != null && bot.HealthController.IsAlive &&
                                        bot.LeaveData != null && !bot.LeaveData.WannaLeave)
                                    {
                                        bot.LeaveData.DoLeaveExternal();
                                        cultistCount++;
                                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Ordered cultist {bot.Profile.Info.Settings.Role} ('{bot.Profile.Nickname}') to extract from map.");
                                    }
                                }
                            }
                            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Successfully commanded {cultistCount} cultist(s) to extract organically.");
                        }

                        // Atualiza as travas de zonas nativas de cultistas na engine EFT
                        _botsController?.ZonesLeaveController?.RunScenarionTimeChecks();
                    }
                    catch (Exception ex)
                    {
                        Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error in CultistDawnEvacuationWatcher: {ex.Message}\n{ex.StackTrace}");
                    }

                    // Encerra permanentemente pelo restante da raid
                    yield break;
                }
            }
        }

        private BotZone GetZoneFromConfig(EliteLocationInfo info, string mapName, WildSpawnType role = WildSpawnType.assault)
        {
            if (info != null)
            {
                string zonesString = GetBossZoneForMap(info.BossZone, mapName);
                if (!string.IsNullOrEmpty(zonesString))
                {
                    string[] possibleZones = zonesString.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToArray();
                    if (possibleZones.Length > 0)
                    {
                        var allZones = LocationScene.GetAllObjects<BotZone>();
                        var matchingZones = allZones?.Where(z => z != null && possibleZones.Any(pz => string.Equals(pz, z.NameZone, StringComparison.OrdinalIgnoreCase))).ToList();
                        if (matchingZones != null && matchingZones.Count > 0)
                        {
                            for (int i = 0; i < matchingZones.Count; i++)
                            {
                                var candidate = matchingZones[UnityEngine.Random.Range(0, matchingZones.Count)];
                                if (IsValidSpawnZone(candidate, mapName, role))
                                {
                                    return candidate;
                                }
                            }
                            return matchingZones[UnityEngine.Random.Range(0, matchingZones.Count)];
                        }

                        Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Configured zone(s) '{zonesString}' not found in scene for {role} on {mapName}. Aborting spawn outside configured areas.");
                        return null;
                    }
                }
            }

            // Regra Especial: Zryachiy fora de Lighthouse procura preferencialmente uma SnipeZone no mapa (ex: Pedra do Sniper em Woods)
            if (role == WildSpawnType.bossZryachiy && mapName.ToLower() != "lighthouse")
            {
                try
                {
                    var allZones = LocationScene.GetAllObjects<BotZone>();
                    var snipeZones = allZones != null ? allZones.Where(z => z != null && z.SnipeZone).ToList() : null;
                    if (snipeZones != null && snipeZones.Count > 0)
                    {
                        BotZone selectedSnipeZone = snipeZones[UnityEngine.Random.Range(0, snipeZones.Count)];
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Zryachiy Sniper Rule: Assigned SnipeZone '{selectedSnipeZone.NameZone}' on {mapName}.");
                        return selectedSnipeZone;
                    }
                }
                catch (Exception ex)
                {
                    Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error searching SnipeZone for Zryachiy: {ex.Message}");
                }
            }

            // Se o usuário NÃO configurou nenhuma zona (campo vazio no painel web), permite qualquer zona do mapa
            return TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController?.BotSpawner, false, mapName, role);
        }

        // =====================================================================================================
        // ref: 026 — quantidade mínima de bots comuns vivos (PMC/Scav), por mapa e perfil (MapSettings.MinAliveBots)
        // Orientada a evento: OnBotRemoved agenda uma verificação (debounce 5 s); a verificação faz UMA contagem real e
        // inicia uma reposição (ProcessWave em modo reposição) numa corrotina própria, sem tocar no cooldown das ondas.
        // =====================================================================================================

        // PA-01-02 / PA-01-04 — chamado uma vez por raid, no fim de FetchServerConfigAndStart (config já lida e perfil resolvido)
        private void ResolveMinAliveOncePerRaid()
        {
            string map = GetCurrentMapName();
            var ms = MapNameHelper.GetMapSettings(_serverConfig, map);   // perfil do F12 > servidor, apelidos de mapa (item 025)
            _playerCapCached = Settings.GetMapCap(map);
            int min = ms != null ? Mathf.Clamp(ms.MinAliveBots, 0, MaxMinAliveBots) : DefaultMinAliveBots;
            if (min > _playerCapCached)
            {
                if (!_minCappedWarned)
                {
                    _minCappedWarned = true;
                    Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Mínimo de bots ({min}) maior que o limite do mapa ({_playerCapCached}); usando {_playerCapCached}.");
                }
                min = Mathf.Max(0, _playerCapCached);
            }
            _minAlive = min;
            _commonAlive = CountCommonAlive();   // bots comuns que já existiam antes do componente assinar os eventos
            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Min-alive: mapa={map} perfil={_activePerformancePreset} minimo={_minAlive}{(_minAlive == 0 ? " (desligado)" : "")} vivos_iniciais={_commonAlive}");
        }

        private void OnCommonBotCreatedCount(BotOwner bot)
        {
            var p = bot?.Profile;
            if (p?.Info?.Settings == null) return;
            if (!SpawnPointHelper.IsNormalBotRole(p.Info.Settings.Role)) return;
            _commonAlive++;
            if (!string.IsNullOrEmpty(p.Id))
            {
                _pendingBots.Remove(p.Id);
                _pendingSince.Remove(p.Id);
            }
        }

        // ref: Assembly-CSharp/EFT/BotSpawner.cs:672 — disparado dentro de BotDied, uma vez por bot (IsDead, :659-661)
        private void OnCommonBotRemoved(BotOwner bot)
        {
            try
            {
                var p = bot?.Profile;
                if (p?.Info?.Settings == null) return;
                if (!SpawnPointHelper.IsNormalBotRole(p.Info.Settings.Role)) return;
                if (_commonAlive > 0) _commonAlive--;
                ScheduleMinCheckIfBelowMinimum(MinCheckDebounceSeconds);
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Min-alive OnBotRemoved error: {ex.Message}");
            }
        }

        private void ScheduleMinCheckIfBelowMinimum(float delay)
        {
            if (_minCheckScheduled) return;
            if (_minAlive <= 0) return;
            if (_commonAlive + _pendingBots.Count + PlannedCommon >= _minAlive) return;
            _minCheckScheduled = true;
            StartCoroutine(MinAliveCheck(delay));
        }

        private IEnumerator MinAliveCheck(float delay)
        {
            yield return new WaitForSeconds(delay);
            _minCheckScheduled = false;

            // Portas: espera inicial, primeira onda do mod, ninguém vivo, reposição em andamento
            if (IsWarmupActive || !_firstWaveDispatched || GetAliveHumanCount() == 0) yield break;
            if (_replenishCoroutine != null) yield break;
            if (IsJoinPauseActive)   // item 022: não repõe durante o join; tenta de novo depois
            {
                ScheduleMinCheckIfBelowMinimum(MinCheckRetrySeconds);
                yield break;
            }

            SweepExpiredPending();
            _commonAlive = CountCommonAlive();   // uma contagem real por verificação (reconcilia)
            int missing = _minAlive - (_commonAlive + _pendingBots.Count + PlannedCommon);
            if (missing <= 0) yield break;

            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Min-alive: mapa={GetCurrentMapName()} vivos={_commonAlive} a_caminho={_pendingBots.Count} reservados={PlannedCommon} minimo={_minAlive} repondo={missing}");
            _replenishCoroutine = StartCoroutine(ReplenishRoutine(missing));
        }

        private IEnumerator ReplenishRoutine(int missing)
        {
            yield return StartCoroutine(ProcessWave(false, missing, true));
            _replenishCoroutine = null;
            _plannedCommonReplenish = 0;
            ScheduleMinCheckIfBelowMinimum(MinCheckRetrySeconds);   // ainda abaixo? tenta de novo em ~10 s
        }

        // Rede de segurança: bots que somem sem BotDied (despawn, saída do mapa) não disparam OnBotRemoved.
        private IEnumerator MinAliveSafetyLoop()
        {
            int polls = 0;
            while (true)
            {
                yield return new WaitForSeconds(MinSafetyPollSeconds);
                if (_minAlive <= 0) continue;
                polls++;
                if (polls >= MinReconcileEveryPolls)
                {
                    polls = 0;
                    _commonAlive = CountCommonAlive();   // reconciliação de ~60 s
                }
                ScheduleMinCheckIfBelowMinimum(0f);      // O(1) quando não está abaixo
            }
        }

        private int CountCommonAlive()
        {
            var owners = _botsController?.Bots?.BotOwners;
            if (owners == null) return 0;
            int n = 0;
            foreach (var b in owners)
            {
                if (b == null || b.GetPlayer == null || b.HealthController == null || !b.HealthController.IsAlive) continue;
                var settings = b.Profile?.Info?.Settings;
                if (settings != null && SpawnPointHelper.IsNormalBotRole(settings.Role)) n++;
            }
            return n;
        }

        private void SweepExpiredPending()
        {
            if (_pendingSince.Count == 0) return;
            float now = Time.time;
            _pendingExpiredBuffer.Clear();
            foreach (var kv in _pendingSince)
                if (now - kv.Value >= PendingExpirySeconds) _pendingExpiredBuffer.Add(kv.Key);
            for (int i = 0; i < _pendingExpiredBuffer.Count; i++)
            {
                _pendingBots.Remove(_pendingExpiredBuffer[i]);
                _pendingSince.Remove(_pendingExpiredBuffer[i]);
            }
            _pendingExpiredBuffer.Clear();
        }

        /// <summary>ref: 026 — usado pelo item 030 quando um grupo é adiado sem nascer (os perfis saem de "a caminho").</summary>
        public void CancelPending(IList<Profile> profiles)
        {
            if (profiles == null) return;
            for (int i = 0; i < profiles.Count; i++)
            {
                var pr = profiles[i];
                if (pr == null || string.IsNullOrEmpty(pr.Id)) continue;
                _pendingBots.Remove(pr.Id);
                _pendingSince.Remove(pr.Id);
            }
        }

        private void ResetMinAliveState()
        {
            _commonAlive = 0;
            _pendingBots.Clear();
            _pendingSince.Clear();
            _pendingExpiredBuffer.Clear();
            _plannedCommonWave = 0;
            _plannedCommonReplenish = 0;
            _firstWaveDispatched = false;
            _minCheckScheduled = false;
            _replenishCoroutine = null;
            _minCappedWarned = false;
        }

        // ref: 024 / PA-01-03 — campo de instância (a corrotina morre com o GameObject no fim da raid; sem estático novo)
        private bool _capRefreshPending;

        private IEnumerator RefreshDynamicCapNextFrame()
        {
            yield return null;                       // um frame: cobre qualquer ordem entre OnBotCreated e RegisteredPlayers
            _capRefreshPending = false;              // antes de qualquer retorno, senão um erro travaria o próximo refresh
            if (_botsController == null || _gameWorld == null) yield break;
            string map = GetCurrentMapName();
            int cap = GetDynamicCap(map);            // playerCap + especiais vivos (DynamicSpawnManager.cs:593-598)
            ApplyDynamicMaxBot(cap);                 // DynamicSpawnManager.cs:604-610
            if (Settings.enableDebugLogs.Value)
                Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Bot cap refreshed after special spawn: cap={cap} specialBots={GetSpecialBotsCount()}");
        }

        // ref: 013-estabilizacao-spawn-e-visual-cadaver — snap seguro de spawn
        // Em geometrias de múltiplos andares e pontes de Customs, o raycast descendente amplo (3m)
        // causava falsos positivos ou penetração no subsolo, derrubando bots no limbo.
        private void OnBotCreatedSafetySnap(BotOwner bot)
        {
            if (bot == null || bot.GetPlayer == null || bot.Transform == null) return;

            try
            {
                OnCommonBotCreatedCount(bot);   // ref: 026 — contagem mantida + sai de "a caminho" (antes do early-return de sniper)

                // ref: 024 / PA-01-03 — o teto do motor (BotSpawner/ZonesLeaveController.SetMaxBots) só era recalculado no topo do
                // laço do SpawnHordeLoop (1 s no aquecimento, até secondsBetweenWaves no cooldown). Ao nascer um especial,
                // recalcular no frame seguinte, quando o bot já está em RegisteredPlayers (GameWorld.cs:2260-2262) e
                // GetSpecialBotsCount o conta. Roda ANTES do early-return de sniper abaixo.
                // ref: CR-01-02 — dentro do try (uma falha aqui não aborta os outros handlers de OnBotCreated) e o flag só
                // sobe se a corrotina realmente foi criada.
                if (bot.Profile?.Info?.Settings != null && SpawnPointHelper.IsSpecialRole(bot.Profile.Info.Settings.Role))
                {
                    if (Settings.enableDebugLogs.Value)
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Special bot created: {bot.Profile.Info.Settings.Role} zone='{bot.SpawnBotZone?.NameZone}' pos={bot.Transform.position}");   // ref: BotOwner.cs:343
                    if (!_capRefreshPending)
                    {
                        var routine = StartCoroutine(RefreshDynamicCapNextFrame());
                        _capRefreshPending = routine != null;
                    }
                }

                // Isentar Snipers de snap agressivo para não perturbar poleiros/torres estreitas (CR-PLAN-01)
                if (bot.Profile?.Info?.Settings != null && SpawnPointHelper.IsSniperRole(bot.Profile.Info.Settings.Role))
                    return;

                Vector3 currentPos = bot.Transform.position;
                Vector3 targetPos = currentPos;

                // 1. Raycast vertical estrito e curto (0.5m acima, 1.0m para baixo) no ponto de spawn original
                // Isso detecta a superfície sólida imediata sob os pés sem saltar para pisos inferiores/subsolos
                bool groundDetected = Physics.Raycast(
                    currentPos + Vector3.up * 0.5f,
                    Vector3.down,
                    out RaycastHit rayHit,
                    1.0f,
                    LayerMaskClass.HighPolyWithTerrainMask | LayerMaskClass.PlayerStaticCollisionsMask
                );

                if (groundDetected)
                {
                    float deltaY = rayHit.point.y - currentPos.y;

                    // Se a altura física divergir mais de 0.35m da altura do ISpawnPoint original,
                    // ABORTA: preserva a cota original da BSG para não atravessar pontes, passarelas ou caçambas.
                    if (Mathf.Abs(deltaY) > 0.35f)
                    {
                        return;
                    }

                    // Se houver leve discrepância (|deltaY| >= 0.05m e <= 0.35m), alinha com a superfície física
                    if (Mathf.Abs(deltaY) >= 0.05f)
                    {
                        targetPos.y = rayHit.point.y;

                        // Valida se o NavMesh existe na mesma cota antes de aplicar o teleporte
                        if (UnityEngine.AI.NavMesh.SamplePosition(targetPos, out UnityEngine.AI.NavMeshHit hit, 1.0f, UnityEngine.AI.NavMesh.AllAreas))
                        {
                            targetPos.y = hit.position.y;
                            bot.GetPlayer.Teleport(targetPos, true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] SafetySnap error: {ex.Message}");
            }
        }

        private int GetBossChanceForMap(ValidLocationInt chance, string mapName)
        {
            if (chance == null) return 0;
            string name = mapName.ToLower();
            if (name.Contains("factory4_day")) return chance.Factory4Day;
            if (name.Contains("factory4_night")) return chance.Factory4Night;
            if (name.Contains("bigmap") || name.Contains("customs")) return chance.Customs;
            if (name.Contains("woods")) return chance.Woods;
            if (name.Contains("shoreline")) return chance.Shoreline;
            if (name.Contains("interchange")) return chance.Interchange;
            if (name.Contains("rezerv")) return chance.Reserve;
            if (name.Contains("lighthouse")) return chance.Lighthouse;
            if (name.Contains("tarkovstreets")) return chance.TarkovStreets;
            if (name.Contains("sandbox_high")) return chance.GroundZeroHigh;
            if (name.Contains("sandbox")) return chance.GroundZero;
            if (name.Contains("laboratory")) return chance.Laboratory;
            return 0;
        }

        private int GetBossGroupSizeForMap(EliteLocationInfo info, string mapName)
        {
            if (info == null) return 3;
            if (info.MaxGroupSizeByMap != null)
            {
                int val = GetBossChanceForMap(info.MaxGroupSizeByMap, mapName);
                if (val > 0) return val;
            }
            return info.MaxGroupSize > 0 ? info.MaxGroupSize : 3;
        }

        private string GetBossZoneForMap(ValidLocationString zone, string mapName)
        {
            if (zone == null) return "";
            string name = mapName.ToLower();
            if (name.Contains("factory4_day")) return zone.Factory4Day;
            if (name.Contains("factory4_night")) return zone.Factory4Night;
            if (name.Contains("bigmap") || name.Contains("customs")) return zone.Customs;
            if (name.Contains("woods")) return zone.Woods;
            if (name.Contains("shoreline")) return zone.Shoreline;
            if (name.Contains("interchange")) return zone.Interchange;
            if (name.Contains("rezerv")) return zone.Reserve;
            if (name.Contains("lighthouse")) return zone.Lighthouse;
            if (name.Contains("tarkovstreets")) return zone.TarkovStreets;
            if (name.Contains("sandbox_high")) return zone.GroundZeroHigh;
            if (name.Contains("sandbox")) return zone.GroundZero;
            if (name.Contains("laboratory")) return zone.Laboratory;
            return "";
        }

        private void OnGUI()
        {
            if (!Settings.enableDebugHUD.Value || _gameWorld == null) return;
            
            // Info Setup
            Dictionary<string, int> factionCounts = new Dictionary<string, int>();
            var allAlive = _gameWorld.RegisteredPlayers.Where(p => p.IsAI && p.HealthController != null && p.HealthController.IsAlive).ToList();
            
            foreach (var bot in allAlive)
            {
                if (bot.Profile == null) continue;
                
                string roleName = "Outros";
                if (bot.Profile.Side == EPlayerSide.Bear)
                {
                    roleName = "BEAR";
                }
                else if (bot.Profile.Side == EPlayerSide.Usec)
                {
                    roleName = "USEC";
                }
                else if (bot.Profile.Info != null && bot.Profile.Info.Settings != null)
                {
                    var role = bot.Profile.Info.Settings.Role;
                    
                    switch (role)
                    {
                        case WildSpawnType.assault: roleName = "Scav"; break;
                        case WildSpawnType.marksman: roleName = "Sniper Scav"; break;
                        case WildSpawnType.exUsec: roleName = "Rogue"; break;
                        case WildSpawnType.pmcBot: roleName = "Raider"; break;
                        case WildSpawnType.arenaFighterEvent: 
                        case WildSpawnType.arenaFighter: roleName = "Bloodhound"; break;
                        case WildSpawnType.sectantPriest:
                        case WildSpawnType.sectantWarrior:
                        case WildSpawnType.sectantOni:
                        case WildSpawnType.sectantPredvestnik:
                        case WildSpawnType.sectantPrizrak: roleName = "Cultist"; break;
                        default:
                            string rawName = role.ToString();
                            if (rawName.StartsWith("boss", System.StringComparison.OrdinalIgnoreCase) || 
                                rawName.StartsWith("follower", System.StringComparison.OrdinalIgnoreCase))
                            {
                                roleName = "Bosses/Guards";
                            }
                            else if (int.TryParse(rawName, out int numericVal))
                            {
                                roleName = $"Outros (Mod {numericVal})";
                            }
                            else
                            {
                                roleName = rawName;
                            }
                            break;
                    }
                }

                if (!factionCounts.ContainsKey(roleName))
                {
                    factionCounts[roleName] = 0;
                }
                factionCounts[roleName]++;
            }

            // Layout dimensions
            float boxWidth = 360;
            float boxHeight = Mathf.Max(300, 200 + (factionCounts.Count * 22));
            float margin = 20;

            Rect rect = new Rect(margin, margin, boxWidth, boxHeight);
            GUI.Box(rect, "TRL-DynamicSpawn - Developer HUD");

            if (string.IsNullOrEmpty(_cachedFikaStatus))
            {
                _cachedFikaStatus = "Solo";
                try
                {
                    var type = System.Type.GetType("Fika.Core.Main.Utils.FikaBackendUtils, Fika.Core");
                    if (type != null)
                    {
                        var isServerProp = type.GetProperty("IsServer", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                        var isSingleProp = type.GetProperty("IsSinglePlayer", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                        
                        if (isServerProp != null && isSingleProp != null)
                        {
                            bool isServer = (bool)isServerProp.GetValue(null);
                            bool isSingle = (bool)isSingleProp.GetValue(null);

                            if (!isSingle)
                                _cachedFikaStatus = isServer ? "Fika Host" : "Fika Client";
                        }
                    }
                }
                catch { }
            }

            float nextSpawnDelay = Mathf.Max(0, _nextWaveTime - Time.time);
            bool isClient = _cachedFikaStatus == "Fika Client";

            // Draw Texts
            GUILayout.BeginArea(new Rect(margin + 10, margin + 25, boxWidth - 20, boxHeight - 30));
            
            GUILayout.Label($"<b>Status de Sessão:</b> {_cachedFikaStatus}");
            GUILayout.Label($"<b>Facção / Preset:</b> {_factionDistribution} ({_activePerformancePreset})");
            
            string hudMapName = GetCurrentMapName();
            int hudPlayerCap = Settings.GetMapCap(hudMapName);
            int hudSpecialBots = GetSpecialBotsCount();
            int hudMaxBotCap = hudPlayerCap + hudSpecialBots;
            GUILayout.Label($"<b>Máximo de Bots:</b> {hudPlayerCap} (Config) + {hudSpecialBots} (Especiais) = <color=yellow>{hudMaxBotCap}</color>");
            GUILayout.Space(10);
            
            if (isClient)
            {
                GUI.color = Color.cyan;
                GUILayout.Label($"<b>Próxima Wave em:</b> Controlado pelo Host");
            }
            else
            {
                GUI.color = nextSpawnDelay < 10f ? Color.red : Color.white;
                GUILayout.Label($"<b>Próxima Wave em:</b> {Mathf.CeilToInt(nextSpawnDelay)}s");
            }
            GUI.color = Color.white;
            
            GUILayout.Space(10);
            GUILayout.Label($"<b>População Ativa (Total {allAlive.Count}):</b>");
            
            foreach (var kvp in factionCounts.OrderByDescending(k => k.Value))
            {
                GUILayout.Label($"- {kvp.Key}: <color=yellow>{kvp.Value}</color>");
            }
            
            GUILayout.FlexibleSpace();
            GUILayout.EndArea();
        }

        private bool IsFikaClient()
        {
            // Se estiver em batchmode (Headless Host dedicado), ele DEVE atuar como servidor/host e rodar o loop de spawn
            if (UnityEngine.Application.isBatchMode)
            {
                return false;
            }

            try
            {
                var assembly = System.AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "Fika.Core");
                if (assembly != null)
                {
                    var type = assembly.GetType("Fika.Core.Main.Utils.FikaBackendUtils");
                    if (type != null)
                    {
                        var prop = type.GetProperty("IsClient", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                        if (prop != null)
                        {
                            return (bool)prop.GetValue(null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error checking Fika client status via reflection: {ex.Message}");
            }
            return false;
        }

        private static bool _fikaReflectionEvaluated = false;
        private static System.Reflection.PropertyInfo _fikaIsHeadlessProperty = null;

        public static string SanitizeMongoId(string input)
        {
            if (string.IsNullOrEmpty(input)) return MongoID.Generate();
            string trimmed = input.Trim().ToLowerInvariant();
            if (trimmed.Length == 24 && IsValidHex24(trimmed))
            {
                return trimmed;
            }
            if (trimmed.Length > 24) return trimmed.Substring(0, 24);
            return trimmed.PadRight(24, '0');
        }

        private static bool IsValidHex24(string s)
        {
            for (int i = 0; i < 24; i++)
            {
                char c = s[i];
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f')))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Checks if a player is the Headless Server host instance.
        /// References: fika-plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs (IsHeadless)
        /// and fika-headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs (headless_).
        /// </summary>
        public static bool IsHeadlessPlayer(Player p)
        {
            if (p == null) return false;

            if (p.IsYourPlayer)
            {
                if (UnityEngine.Application.isBatchMode) return true;

                if (!_fikaReflectionEvaluated)
                {
                    _fikaReflectionEvaluated = true;
                    try
                    {
                        var assembly = System.AppDomain.CurrentDomain.GetAssemblies()
                            .FirstOrDefault(a => a.GetName().Name == "Fika.Core");
                        if (assembly != null)
                        {
                            var type = assembly.GetType("Fika.Core.Main.Utils.FikaBackendUtils");
                            if (type != null)
                            {
                                _fikaIsHeadlessProperty = type.GetProperty("IsHeadless", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                            }
                        }
                    }
                    catch { }
                }

                if (_fikaIsHeadlessProperty != null)
                {
                    try
                    {
                        if ((bool)_fikaIsHeadlessProperty.GetValue(null)) return true;
                    }
                    catch { }
                }
            }

            if (p.Profile != null)
            {
                // ref: CR-01-05 — ordinal, allocation-free (called once per human per second by GetAliveHumanCount)
                string nickname = p.Profile.Nickname;
                string accountId = p.Profile.AccountId;
                if ((nickname != null && nickname.IndexOf("headless", StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (accountId != null && accountId.IndexOf("headless", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
