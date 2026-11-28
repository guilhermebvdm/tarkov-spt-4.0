using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.Game.Spawning;
using SPT.Common.Http;
using Newtonsoft.Json;
using TRLDynamicSpawn.Models;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Components
{
    public class BotDespawnManager : MonoBehaviour
    {
        private static BotDespawnManager _instance;
        private Coroutine _despawnRoutine;
        private TRLConfig _serverConfig;
        
        private string _currentLocation;
        private static readonly Dictionary<string, float> _teleportCooldowns = new Dictionary<string, float>();

        // Histórico de pontos de teleporte e alternância de BotZone
        private static Queue<Vector3> _lastTeleportPositions = new Queue<Vector3>();
        private static int _maxHistoryTeleportPoint = 6;
        private static BotZone _lastTeleportZone;

        // Cache estático de reflexão para CR-01-01 (BotsGroup.Members)
        private static PropertyInfo _botsGroupMembersProp;
        private static FieldInfo _botsGroupMembersField;
        private static bool _botsGroupMembersReflectionDone = false;

        public static BotDespawnManager EnsureInstance()
        {
            if (_instance != null) return _instance;
            if (Plugin.Instance != null)
            {
                _instance = Plugin.Instance.GetComponent<BotDespawnManager>() ?? Plugin.Instance.gameObject.AddComponent<BotDespawnManager>();
                return _instance;
            }
            var go = new GameObject("TRL_BotDespawnManager");
            go.hideFlags = HideFlags.HideAndDontSave;
            _instance = go.AddComponent<BotDespawnManager>();
            DontDestroyOnLoad(go);
            return _instance;
        }

        public static void Enable()
        {
            EnsureInstance();
        }

        private void Start()
        {
            // ref: AUD-01-02 — the loop is no longer born with the process; it is born with the raid
            // (RaidLifecycle.OnRaidStart → StartLoop) and stopped by the raid-end hooks (StopLoop).
        }

        /// <summary>Idempotent: one DespawnLoop per raid, never two. ref: AUD-01-02</summary>
        public static void StartLoop()
        {
            var inst = EnsureInstance();
            if (inst == null) return;
            if (inst._despawnRoutine != null) return;
            _teleportCooldowns.Clear();                 // NR-4: previously done in Start() once per process
            _lastTeleportPositions.Clear();
            _lastTeleportZone = null;
            _warnedWipeFailed = false;                  // ref: 027 — aviso único por raid
            _warnedPatrolFailed = false;
            inst._currentLocation = null;
            inst._despawnRoutine = inst.StartCoroutine(inst.DespawnLoop());
            Plugin.LogSource?.LogInfo("[TRL-DynamicSpawn] BotDespawnManager loop started on Host.");
        }

        public static void ClearStaticState()
        {
            _teleportCooldowns.Clear();
            _lastTeleportPositions.Clear();
            _lastTeleportZone = null;
            _warnedWipeFailed = false;                  // ref: 027
            _warnedPatrolFailed = false;
            // ref: CR-01-01 — o componente vive o processo inteiro (DontDestroyOnLoad); não deixar Player de raid presos nele
            if (_instance != null)
            {
                _instance._humansBuffer.Clear();
                _instance._lastBubbleDist = 300f;
            }
        }

        /// <summary>Stops the raid loop. No-op when not running. ref: AUD-01-02</summary>
        public static void StopLoop()
        {
            if (_instance == null) return;
            _instance._humansBuffer.Clear();   // ref: CR-01-01 — antes da guarda: limpa mesmo sem loop ativo
            if (_instance._despawnRoutine == null) return;
            _instance.StopCoroutine(_instance._despawnRoutine);
            _instance._despawnRoutine = null;
        }

        private IEnumerator DespawnLoop()
        {
            while (true)
            {
                // Safety net: if the raid ended without the hook (should not happen), exit without touching HTTP.
                if (!Singleton<GameWorld>.Instantiated)
                {
                    _despawnRoutine = null;
                    yield break;
                }

                _serverConfig = ServerConfigProvider.Config;   // raid-scoped cache hit (no HTTP) — ref: AUD-01-01

                // Config can be null if not loaded yet
                if (_serverConfig == null || !TRLDynamicSpawn.Helpers.Settings.masterDespawnToggle.Value)
                {
                    yield return new WaitForSeconds(5f);
                    continue;
                }

                // Resolve a localização atual do jogador no início do ciclo
                string loc = null;
                if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance != null)
                {
                    var gw = Singleton<GameWorld>.Instance;
                    loc = (gw.LocationId ?? gw.MainPlayer?.Location)?.ToLower();
                }

                if (!string.IsNullOrEmpty(loc) && _currentLocation != loc)
                {
                    _currentLocation = loc;
                    _teleportCooldowns.Clear();
                }

                // Obter intervalo do mapa (Check Interval em segundos) configurado no servidor
                float interval = 30f;
                var currentMapSettings = MapNameHelper.GetMapSettings(_serverConfig, _currentLocation);
                if (currentMapSettings != null && currentMapSettings.EnableDespawn && currentMapSettings.DespawnInterval > 0)
                {
                    interval = currentMapSettings.DespawnInterval;
                }

                if (interval < 5f) interval = 5f;

                yield return new WaitForSeconds(interval);

                // ref: CR-019-02 — item 019 (otimizacao-teleporte-bot-despawn). Fila preenchida
                // dentro do try abaixo (inalterado) e drenada depois dele (yield não é permitido
                // dentro de try/catch).
                var teleportQueue = new List<BotOwner>();

                try
                {
                    // Ensure GameWorld exists
                    if (!Singleton<GameWorld>.Instantiated)
                        continue;

                    var gameWorld = Singleton<GameWorld>.Instance;
                    if (gameWorld == null)
                        continue;

                    // Ensure BotsController exists
                    if (!Singleton<IBotGame>.Instantiated)
                        continue;

                    var botGame = Singleton<IBotGame>.Instance;
                    var botsController = botGame?.BotsController;
                    if (botsController == null)
                        continue;

                    var mapSettings = MapNameHelper.GetMapSettings(_serverConfig, _currentLocation);
                    if (mapSettings == null || !mapSettings.EnableDespawn)
                    {
                        continue;
                    }

                    // For Fika compatibility, we only run this on the Host or Solo
                    if (!FikaHelper.IsHostOrSolo())
                        continue;


                    // Se a otimização de bolha de spawn estiver desativada no cliente (F12), não fazemos o teletransporte/despawn
                    if (!TRLDynamicSpawn.Helpers.Settings.enableSpawnBubble.Value)
                        continue;

                    // Get all alive human players to check distance against
                    // ref: PA-02-03 (024) — uma só cópia da coleta, compartilhada com a reconferência de AttemptToTeleportGroup
                    CollectAliveHumans(gameWorld, _humansBuffer);
                    var alivePlayers = _humansBuffer;

                    if (alivePlayers.Count == 0)
                        continue;

                    // Distância da Bolha de Spawn para teletransporte:
                    // Bots com distância < despawnDist (dentro da bolha/zona segura) NUNCA são teleportados.
                    // Apenas bots com distância >= despawnDist (fora da bolha) são teleportados.
                    float despawnDist = (float)mapSettings.SpawnBubbleDistance;
                    if (despawnDist <= 0) despawnDist = 300f;
                    bool despawnPmcs = mapSettings.DespawnPMCs;
                    _lastBubbleDist = despawnDist;   // ref: PA-02-02 (024) — a reconferência na vez do grupo usa a mesma bolha da varredura

                    if (TRLDynamicSpawn.Helpers.Settings.enableDebugLogs.Value)
                    {
                        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Teleport Scan for '{_currentLocation}': Interval={interval}s, Bubble Radius={despawnDist}m, PMC Despawn={despawnPmcs}.");
                    }

                    // Iterate backwards or use array to avoid collection modified
                    var allBots = botsController.Bots.BotOwners.ToArray();
                    var processedInLoop = new HashSet<string>();
                    _skippedCombat = 0; _skippedForming = 0; _skippedLeaving = 0;   // ref: 027 — resumo por varredura

                    foreach (var bot in allBots)
                    {
                        if (bot == null || bot.GetPlayer == null || bot.HealthController == null || !bot.HealthController.IsAlive)
                            continue;

                        string botId = DynamicSpawnManager.SanitizeMongoId(bot.Profile.Id);
                        if (processedInLoop.Contains(botId))
                            continue;

                        // Don't despawn special bots (bosses, followers, snipers, etc)
                        if (IsSpecialBot(bot))
                            continue;

                        // If it's a PMC and PMC despawn is disabled, skip
                        bool isPmc = bot.Profile.Side == EPlayerSide.Bear || bot.Profile.Side == EPlayerSide.Usec;
                        if (isPmc && !despawnPmcs)
                            continue;

                        // ref: CR-019-02 — não teleporta mais aqui. GetGroupMembers já usa o cache de reflection de
                        // BotsGroup.Members (linhas 32-34, não tocado); só enfileira o representante pra teleportar
                        // depois, escalonado.
                        // ref: 024 — o grupo inteiro decide: antes só o representante tinha distância e visão conferidas
                        // e o grupo todo era enfileirado. O grupo é avaliado UMA vez, elegível ou não.
                        var groupMembers = GetGroupMembers(bot);
                        foreach (var member in groupMembers)
                        {
                            if (member != null && member.Profile != null)
                            {
                                processedInLoop.Add(DynamicSpawnManager.SanitizeMongoId(member.Profile.Id));
                            }
                        }

                        if (!IsGroupEligibleForTeleport(groupMembers, alivePlayers, despawnDist, count: true))
                            continue;

                        teleportQueue.Add(bot);
                    }

                    // ref: 027 — um resumo por varredura, sem linha por bot
                    if (TRLDynamicSpawn.Helpers.Settings.enableDebugLogs.Value && (_skippedCombat + _skippedForming + _skippedLeaving) > 0)
                        Plugin.LogSource.LogInfo($"[TRL] Teleport scan: skipped combat={_skippedCombat} forming={_skippedForming} leaving={_skippedLeaving}");
                }
                catch (System.Exception ex)
                {
                    Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error in DespawnLoop: {ex.Message}");
                }

                // ref: CR-019-02 — dreno fora do try/catch de varredura (yield não é permitido lá
                // dentro). Um grupo por iteração; bot elegível já está fora de vista de todo jogador
                // (é o próprio critério de elegibilidade), então 1 frame de espaço já evita empilhar
                // raycast+NavMesh+reflection de vários grupos no mesmo quadro, sem atraso perceptível.
                for (int qIdx = 0; qIdx < teleportQueue.Count; qIdx++)
                {
                    var queuedBot = teleportQueue[qIdx];
                    try
                    {
                        // Corner case (spec funcional): bot pode ter morrido entre ser enfileirado e
                        // sua vez chegar na fila.
                        if (queuedBot != null && queuedBot.HealthController != null && queuedBot.HealthController.IsAlive)
                        {
                            AttemptToTeleportGroup(queuedBot);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error in DespawnLoop (teleport): {ex.Message}");
                    }

                    if (qIdx < teleportQueue.Count - 1)
                    {
                        yield return null;
                    }
                }
            }
        }

        private bool IsBotVisibleToPlayer(Player player, BotOwner bot)
        {
            if (player == null || bot == null || bot.GetPlayer == null) return false;
            
            Vector3 botPos = bot.Position;
            Vector3 playerPos = player.Position;
            
            if (!TRLDynamicSpawn.Helpers.Settings.enableLoSCulling.Value)
                return false;

            Vector3 directionToBot = (botPos - playerPos).normalized;
            float dot = Vector3.Dot(player.LookDirection, directionToBot);
            
            if (dot > 0.5f)
            {
                Vector3 headPos = player.MainParts.ContainsKey(BodyPartType.head) ? player.MainParts[BodyPartType.head].Position : playerPos + Vector3.up * 1.5f;
                Vector3 botTargetPos = bot.MainParts.ContainsKey(BodyPartType.head) ? bot.MainParts[BodyPartType.head].Position : botPos + Vector3.up * 1f;
                
                if (!Physics.Linecast(headPos, botTargetPos, LayerMaskClass.HighPolyWithTerrainMask))
                {
                    return true;
                }
            }
            
            return false;
        }

        private bool IsHostOrSolo()
        {
            try
            {
                // Verifica dinamicamente usando reflexão o estado da Fika sem forçar dependência dura de carregamento
                var type = System.Type.GetType("Fika.Core.Main.Utils.FikaBackendUtils, Fika.Core");
                if (type != null)
                {
                    var prop = type.GetProperty("IsServer", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    if (prop != null)
                    {
                        return (bool)prop.GetValue(null);
                    }
                }
            }
            catch (System.Exception ex)
            {
                Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Failed to query Fika status: {ex.Message}");
            }
            return true; // Fallback para Solo clássico
        }

        // ref: 024 — só Scav e PMC comuns são elegíveis ao teleporte; todo o resto (Raider, Rogue, Bloodhound, boss, guarda,
        // cultista, sniper...) é especial. A lista anterior usava números soltos ((WildSpawnType)41/42 = followerBoarClose1/2,
        // NÃO arenaFighter; pmcBot = 9, NÃO 39) e tratava Raider e guardas do Kaban como bots comuns.
        // ref: Assembly-CSharp/EFT/WildSpawnType.cs:14 (pmcBot), :45-46 (followerBoarClose1/2)
        private bool IsSpecialBot(BotOwner bot)
        {
            var role = bot?.Profile?.Info?.Settings?.Role;
            if (role == null) return true;   // sem perfil legível: não mexe
            return SpawnPointHelper.IsSpecialRole(role.Value);
        }

        // ref: PA-02-03 (024) — uma só cópia da coleta de humanos vivos (headless fora; cai para MainPlayer se a lista ficar vazia)
        private readonly List<Player> _humansBuffer = new List<Player>(8);
        private float _lastBubbleDist = 300f;   // ref: PA-02-02 — bolha da varredura, reusada na reconferência

        private void CollectAliveHumans(GameWorld gw, List<Player> into)
        {
            into.Clear();
            var list = gw.AllAlivePlayersList;
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var p = list[i];
                    if (p != null && (p.IsYourPlayer || !p.IsAI) && !DynamicSpawnManager.IsHeadlessPlayer(p)) into.Add(p);
                }
            }
            if (into.Count == 0 && gw.MainPlayer != null && !DynamicSpawnManager.IsHeadlessPlayer(gw.MainPlayer)) into.Add(gw.MainPlayer);
        }

        // ref: 024 / PA-02-05 — ÚNICO ponto de decisão de elegibilidade ao teleporte (varredura e reconferência chamam esta
        // função). O grupo só é elegível se NENHUM membro vivo é especial, todos estão além da bolha e fora de vista de todo
        // humano vivo. Antes só o representante era conferido. Ordem das condições (mais barata primeiro): especial →
        // (itens 029/027: formação, saída do mapa, combate) → bolha → visão.
        // ref: 027 / PA-01-03 — count=true só na varredura (resumo de pulados); a reconferência na vez do grupo passa false.
        private bool IsGroupEligibleForTeleport(List<BotOwner> members, List<Player> humans, float bubbleDist, bool count)
        {
            // ref: CR-01-03 — passada 1 (barata): qualquer especial vivo segura o grupo, antes de qualquer linecast
            for (int i = 0; i < members.Count; i++)
            {
                var m = members[i];
                if (m == null || m.GetPlayer == null || m.HealthController == null || !m.HealthController.IsAlive) continue;
                if (IsSpecialBot(m)) return false;   // grupo com especial fica de fora
                if (DynamicSpawnManager.IsGroupForming(m)) { if (count) _skippedForming++; return false; }   // ref: 029 — grupo ainda nascendo
                // ref: 027 — ordem de saída do mapa já dada: não teleportar (ref: Assembly-CSharp/BotLeaveData.cs:31, ZoneLeaveControllerClass.cs:265)
                if (m.LeaveData != null && m.LeaveData.WannaLeave) { if (count) _skippedLeaving++; return false; }
                // ref: 027 — grupo em combate fica de fora até o combate acabar (decisão do usuário em 2026-11-09)
                if (IsBotInCombat(m)) { if (count) _skippedCombat++; return false; }
            }

            // passada 2: bolha e visão
            float bubbleSq = bubbleDist * bubbleDist;
            for (int i = 0; i < members.Count; i++)
            {
                var m = members[i];
                if (m == null || m.GetPlayer == null || m.HealthController == null || !m.HealthController.IsAlive) continue;
                for (int h = 0; h < humans.Count; h++)
                {
                    var human = humans[h];
                    if (human == null) continue;
                    if ((m.Position - human.Position).sqrMagnitude < bubbleSq) return false;   // dentro da bolha
                    if (IsBotVisibleToPlayer(human, m)) return false;                          // à vista
                }
            }
            return true;
        }

        // ==== ref: 027 — combate, resumo por varredura e limpezas reais ====
        private const float CombatWindowSeconds = 15f;                 // dano recebido / inimigo visto há menos de 15 s (decisão do usuário)
        private int _skippedCombat, _skippedForming, _skippedLeaving;  // instância; zerados a cada varredura
        private static bool _warnedWipeFailed, _warnedPatrolFailed;    // aviso único por raid; limpos em StartLoop/ClearStaticState

        // Combate = tem alvo, está sob fogo (janela do próprio jogo, UNDER_FIRE_PERIOD = 2,5 s), levou dano ou viu inimigo
        // há menos de 15 s, ou o SAIN tem um alvo. O alvo recém-morto não conta: HaveEnemy já vira falso.
        // ref: Assembly-CSharp/BotMemoryClass.cs:428 (IsUnderFire), :430 (HaveEnemy), :209 (LastTimeHit), :372 (LastEnemyTimeSeen)
        private static bool IsBotInCombat(BotOwner bot)
        {
            var mem = bot?.Memory;
            if (mem == null) return false;
            if (mem.HaveEnemy || mem.IsUnderFire) return true;
            float now = Time.time;
            if (now - mem.LastTimeHit < CombatWindowSeconds) return true;
            if (now - mem.LastEnemyTimeSeen < CombatWindowSeconds) return true;   // TODO confirmar em raid a semântica (Float_9)
            return IsSainEnemyActive(bot);
        }

        // ref: 027 / PA-01-01 — o SAIN tem o próprio alvo. A spec citava "ActiveEnemy" (a confirmar); no SAIN instalado o nome é
        // GoalEnemy, propriedade pública do BotComponent (mods/SAIN/modded/SAIN/Components/BotComponent.cs:111).
        private static PropertyInfo _sainGoalEnemyProp;
        private static bool _sainGoalEnemyResolved;

        private static bool IsSainEnemyActive(BotOwner bot)
        {
            if (bot == null || bot.gameObject == null) return false;
            try
            {
                var sain = bot.gameObject.GetComponent("SAIN.Components.BotComponent");
                if (sain == null) return false;
                if (!_sainGoalEnemyResolved)
                {
                    _sainGoalEnemyResolved = true;
                    _sainGoalEnemyProp = sain.GetType().GetProperty("GoalEnemy", BindingFlags.Public | BindingFlags.Instance);
                }
                return _sainGoalEnemyProp?.GetValue(sain) != null;
            }
            catch
            {
                return false;
            }
        }

        private static void WipeMemoryResidue(BotMemoryClass memory)
        {
            if (memory == null) return;
            try
            {
                memory.LastEnemy = null;   // ref: Assembly-CSharp/BotMemoryClass.cs:267 — propriedade (antes: GetField, sempre nulo)
            }
            catch (System.Exception ex)
            {
                if (!_warnedWipeFailed)
                {
                    _warnedWipeFailed = true;
                    Plugin.LogSource.LogWarning($"[TRL] LastEnemy não pôde ser limpo após o teleporte: {ex.Message}");
                }
            }
        }

        // ref: 027 — o método ComeToPatrol procurado por reflection não existe no jogo (código morto, removido).
        private static void ForceBackToPatrol(BotOwner bot)
        {
            if (bot == null || bot.PatrollingData == null) return;
            if (bot.LeaveData != null && bot.LeaveData.WannaLeave) return;   // não cancelar a saída do mapa
            try
            {
                var before = bot.PatrollingData.Status;
                bot.DecisionQueue?.Clear();
                bot.PatrollingData.Unpause();         // ref: Assembly-CSharp/PatrollingData.cs:166
                bot.PatrollingData.RefreshStatus();   // ref: Assembly-CSharp/PatrollingData.cs:419 — TODO confirmar efeito em raid
                if (TRLDynamicSpawn.Helpers.Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL] Patrol after teleport: bot={bot.Id} status {before} -> {bot.PatrollingData.Status}");
            }
            catch (System.Exception ex)
            {
                if (!_warnedPatrolFailed)
                {
                    _warnedPatrolFailed = true;
                    Plugin.LogSource.LogWarning($"[TRL] Volta à patrulha falhou após o teleporte: {ex.Message}");
                }
            }
        }

        // ref: CR-019-01 — item 019 (otimizacao-teleporte-bot-despawn). Mesma lógica: GetComponent
        // continua por instância (não dá pra cachear, cada bot tem seu próprio componente), só a
        // reflection de tipo (PropertyInfo/MethodInfo) é resolvida 1x.
        private static PropertyInfo _enemyControllerProp;
        private static MethodInfo _clearEnemyMethod;
        private static bool _sainPropResolved = false;

        private static void ResetExternalAI(BotOwner bot)
        {
            if (bot == null || bot.gameObject == null) return;
            try
            {
                var sainComponent = bot.gameObject.GetComponent("SAIN.Components.BotComponent");
                if (sainComponent != null)
                {
                    if (!_sainPropResolved)
                    {
                        _sainPropResolved = true;
                        _enemyControllerProp = sainComponent.GetType().GetProperty("EnemyController", BindingFlags.Public | BindingFlags.Instance);
                    }

                    var enemyController = _enemyControllerProp?.GetValue(sainComponent);
                    if (enemyController != null)
                    {
                        if (_clearEnemyMethod == null)
                        {
                            _clearEnemyMethod = enemyController.GetType().GetMethod("ClearEnemy", BindingFlags.Public | BindingFlags.Instance);
                        }
                        _clearEnemyMethod?.Invoke(enemyController, null);
                    }
                }
            }
            catch { }
        }

        private readonly List<ISpawnPoint> _teleportCandidates = new List<ISpawnPoint>(64);   // ref: 028 — reaproveitado (main thread)

        private ISpawnPoint GetValidTeleportPoint(BotOwner bot, string mapName, double minTeleportDist, double maxTeleportDist, out BotZone targetZone)
        {
            targetZone = null;
            WildSpawnType botRole = bot.Profile?.Info?.Settings?.Role ?? WildSpawnType.assault;
            bool isSniperBot = SpawnPointHelper.IsSniperRole(botRole);

            var availableZones = isSniperBot ? ZoneCache.GetSniperZones() : ZoneCache.GetRegularZones();
            if (availableZones == null || availableZones.Count == 0) return null;

            var gameWorld = Singleton<GameWorld>.Instance;
            var playersList = gameWorld.AllAlivePlayersList;
            var players = new List<Player>();

            if (playersList != null)
            {
                for (int pIdx = 0; pIdx < playersList.Count; pIdx++)
                {
                    var p = playersList[pIdx];
                    if (p == null || p.Profile == null) continue;
                    if (p.IsAI && !p.IsYourPlayer) continue;
                    if (DynamicSpawnManager.IsHeadlessPlayer(p)) continue;
                    players.Add(p);
                }
            }

            bool enableLos = TRLDynamicSpawn.Helpers.Settings.enableLoSCulling.Value;
            float losDist = TRLDynamicSpawn.Helpers.Settings.losCullingDistance.Value;
            float losDistSq = losDist * losDist;
            float maxTeleportDistSq = (float)(maxTeleportDist * maxTeleportDist);
            float heightLimit = (mapName == "factory4_day" || mapName == "factory4_night" || mapName == "sandbox" || mapName == "sandbox_high") ? 5.0f : 15.0f;

            List<ISpawnPoint> strictPoints = new List<ISpawnPoint>();
            List<ISpawnPoint> fallbackStrictPoints = new List<ISpawnPoint>();
            List<ISpawnPoint> noBubblePoints = new List<ISpawnPoint>();
            List<ISpawnPoint> fallbackNoBubblePoints = new List<ISpawnPoint>();

            Dictionary<ISpawnPoint, BotZone> pointToZoneMap = new Dictionary<ISpawnPoint, BotZone>();

            var nonRecentZones = new List<BotZone>();
            for (int zIdx = 0; zIdx < availableZones.Count; zIdx++)
            {
                var z = availableZones[zIdx];
                if (z != null && z.SpawnPoints != null && z.SpawnPoints.Length > 0 && z != _lastTeleportZone)
                {
                    nonRecentZones.Add(z);
                }
            }

            var zonesToScan = nonRecentZones.Count > 0 ? nonRecentZones : availableZones;

            for (int zIdx = 0; zIdx < zonesToScan.Count; zIdx++)
            {
                var z = zonesToScan[zIdx];
                if (z == null) continue;

                // ref: 028 — candidatos do teleporte = pontos do jogo + próprios do tipo do representante
                SpawnPointHelper.AppendCandidates(z, botRole, _teleportCandidates);
                for (int spIdx = 0; spIdx < _teleportCandidates.Count; spIdx++)
                {
                    var sp = _teleportCandidates[spIdx];
                    if (sp == null) continue;

                    bool isSniperPoint = SpawnPointHelper.IsSniperSpawnPoint(sp, z);
                    if (!isSniperBot && isSniperPoint) continue;
                    if (isSniperBot && !isSniperPoint) continue;

                    bool tooCloseToRecent = false;
                    foreach (var recentPos in _lastTeleportPositions)
                    {
                        Vector3 diffRecent = sp.Position - recentPos;
                        if (diffRecent.sqrMagnitude < 2500f) // 50m * 50m
                        {
                            tooCloseToRecent = true;
                            break;
                        }
                    }

                    bool insideBubble = false;
                    bool outsideSafe = true;
                    bool hasLoS = false;

                    if (players.Count > 0)
                    {
                        // 1. Check Bubble (Max dist com sqrMagnitude)
                        for (int pIdx = 0; pIdx < players.Count; pIdx++)
                        {
                            var p = players[pIdx];
                            Vector3 diff = p.Position - sp.Position;
                            if (diff.sqrMagnitude <= maxTeleportDistSq)
                            {
                                insideBubble = true;
                                break;
                            }
                        }

                        // 2. Check Safe dist (Min dist) - INVIOLÁVEL
                        for (int pIdx = 0; pIdx < players.Count; pIdx++)
                        {
                            var p = players[pIdx];
                            float dx = p.Position.x - sp.Position.x;
                            float dz = p.Position.z - sp.Position.z;
                            float dh = (float)System.Math.Sqrt(dx * dx + dz * dz);
                            float dv = System.Math.Abs(p.Position.y - sp.Position.y);
                            float limitW = System.Math.Max((float)minTeleportDist, 5f);
                            float limitH = System.Math.Max(heightLimit, 3f);

                            if ((dh / limitW) + (dv / limitH) <= 1.0f)
                            {
                                outsideSafe = false;
                                break;
                            }
                        }

                        // Se o ponto estiver dentro da SafeZone, descarta sumariamente!
                        if (!outsideSafe) continue;

                        // 3. Check LoS - INVIOLÁVEL
                        if (enableLos)
                        {
                            for (int pIdx = 0; pIdx < players.Count; pIdx++)
                            {
                                var p = players[pIdx];
                                Vector3 diff = sp.Position - p.Position;
                                if (diff.sqrMagnitude <= losDistSq)
                                {
                                    bool isVis = false;
                                    if (p.IsYourPlayer && Camera.main != null)
                                    {
                                        Vector3 screenPoint = Camera.main.WorldToViewportPoint(sp.Position + Vector3.up * 1f);
                                        if (screenPoint.z > 0 && screenPoint.x >= 0 && screenPoint.x <= 1 && screenPoint.y >= 0 && screenPoint.y <= 1) isVis = true;
                                    }
                                    else
                                    {
                                        Vector3 dir = diff.normalized;
                                        if (Vector3.Dot(p.LookDirection, dir) > 0.5f) isVis = true;
                                    }

                                    if (isVis)
                                    {
                                        Vector3 headPos = p.MainParts.ContainsKey(BodyPartType.head) ? p.MainParts[BodyPartType.head].Position : p.Position + Vector3.up * 1.5f;
                                        if (!Physics.Linecast(headPos, sp.Position + Vector3.up * 1f, LayerMaskClass.HighPolyWithTerrainMask))
                                        {
                                            hasLoS = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }

                        // Se tiver linha de visão direta (LoS), descarta sumariamente!
                        if (hasLoS) continue;
                    }

                    // Categorizar pontos aprovados
                    if (insideBubble)
                    {
                        if (tooCloseToRecent) fallbackStrictPoints.Add(sp);
                        else strictPoints.Add(sp);
                    }
                    else
                    {
                        if (tooCloseToRecent) fallbackNoBubblePoints.Add(sp);
                        else noBubblePoints.Add(sp);
                    }

                    pointToZoneMap[sp] = z;
                }
            }

            // SELEÇÃO EM CASCATA COM MASTER FALLBACK
            List<ISpawnPoint> chosenList = null;
            if (strictPoints.Count > 0) chosenList = strictPoints;
            else if (fallbackStrictPoints.Count > 0) chosenList = fallbackStrictPoints;
            else if (noBubblePoints.Count > 0)
            {
                Plugin.LogSource.LogWarning("[TRL-DynamicSpawn] MASTER FALLBACK LEVEL 1 (Teleport): Selecting point outside bubble.");
                chosenList = noBubblePoints;
            }
            else if (fallbackNoBubblePoints.Count > 0)
            {
                Plugin.LogSource.LogWarning("[TRL-DynamicSpawn] MASTER FALLBACK LEVEL 2 (Teleport): Selecting point outside bubble with history.");
                chosenList = fallbackNoBubblePoints;
            }

            if (chosenList != null && chosenList.Count > 0)
            {
                ISpawnPoint selectedPoint = null;
                if (players.Count > 0 && players[0] != null)
                {
                    var mainPlayer = players[0];
                    Vector3 playerMoveDir = (mainPlayer.MovementContext != null && mainPlayer.MovementContext.Velocity.sqrMagnitude > 0.1f)
                                           ? mainPlayer.MovementContext.Velocity.normalized
                                           : mainPlayer.LookDirection;

                    var forwardPoints = new List<ISpawnPoint>();
                    for (int chIdx = 0; chIdx < chosenList.Count; chIdx++)
                    {
                        var sp = chosenList[chIdx];
                        Vector3 dirToPoint = (sp.Position - mainPlayer.Position).normalized;
                        if (Vector3.Dot(playerMoveDir, dirToPoint) > 0f)
                        {
                            forwardPoints.Add(sp);
                        }
                    }

                    if (forwardPoints.Count > 0)
                    {
                        selectedPoint = forwardPoints[UnityEngine.Random.Range(0, forwardPoints.Count)];
                    }
                }

                if (selectedPoint == null)
                {
                    selectedPoint = chosenList[UnityEngine.Random.Range(0, chosenList.Count)];
                }

                targetZone = pointToZoneMap[selectedPoint];
                _lastTeleportZone = targetZone;

                _lastTeleportPositions.Enqueue(selectedPoint.Position);
                if (_lastTeleportPositions.Count > _maxHistoryTeleportPoint)
                {
                    _lastTeleportPositions.Dequeue();
                }

                return selectedPoint;
            }

            return null;
        }

        private static void SafeResetBotForTeleport(BotOwner bot)
        {
            if (bot == null || bot.GetPlayer == null || bot.HealthController == null || !bot.HealthController.IsAlive)
                return;

            // 1. Limpeza do alvo ativo de combate e fila de decisões
            try
            {
                if (bot.Memory != null)
                {
                    bot.Memory.GoalEnemy = null;
                    WipeMemoryResidue(bot.Memory);
                    bot.Memory.LastTimeHit = -1000f;
                }
                bot.ShootData?.EndShoot();
                if (bot.AimingManager?.CurrentAiming != null)
                {
                    bot.AimingManager.CurrentAiming.LoseTarget();
                }
                bot.DecisionQueue?.Clear();
                ResetExternalAI(bot);
            }
            catch { }

            // 2. Forçar a reconvocação de patrulha nativa na nova BotZone
            try
            {
                ForceBackToPatrol(bot);
            }
            catch { }
        }

        private List<BotOwner> GetGroupMembers(BotOwner bot)
        {
            var members = new List<BotOwner>();
            if (bot == null || bot.GetPlayer == null || bot.HealthController == null || !bot.HealthController.IsAlive)
                return members;

            members.Add(bot);

            // 1. Tentar obter membros através do BotsGroup (com cache estático de reflexão CR-01-01)
            if (bot.BotsGroup != null)
            {
                try
                {
                    if (!_botsGroupMembersReflectionDone)
                    {
                        var bgType = bot.BotsGroup.GetType();
                        _botsGroupMembersProp = bgType.GetProperty("Members", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        _botsGroupMembersField = bgType.GetField("Members", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        _botsGroupMembersReflectionDone = true;
                    }

                    System.Collections.IEnumerable groupList = null;
                    if (_botsGroupMembersProp != null) groupList = _botsGroupMembersProp.GetValue(bot.BotsGroup) as System.Collections.IEnumerable;
                    else if (_botsGroupMembersField != null) groupList = _botsGroupMembersField.GetValue(bot.BotsGroup) as System.Collections.IEnumerable;

                    if (groupList != null)
                    {
                        foreach (var item in groupList)
                        {
                            if (item is BotOwner memberOwner && memberOwner != null && memberOwner.GetPlayer != null)
                            {
                                if (memberOwner.HealthController != null && memberOwner.HealthController.IsAlive && !members.Contains(memberOwner))
                                {
                                    members.Add(memberOwner);
                                }
                            }
                        }
                    }
                }
                catch { }
            }

            // 2. Tentar obter seguidores se este bot for um Boss/Líder
            if (bot.Boss != null && bot.Boss.Followers != null)
            {
                foreach (var follower in bot.Boss.Followers)
                {
                    if (follower != null && follower.GetPlayer != null && follower.HealthController != null && follower.HealthController.IsAlive && !members.Contains(follower))
                    {
                        members.Add(follower);
                    }
                }
            }

            // 3. Tentar obter o líder e seus outros seguidores se este bot for um seguidor
            if (bot.BotFollower != null && bot.BotFollower.HaveBoss && bot.BotFollower.BossToFollow != null)
            {
                var bossOwner = bot.BotFollower.BossToFollow as BotOwner;
                if (bossOwner != null && bossOwner.GetPlayer != null && bossOwner.HealthController != null && bossOwner.HealthController.IsAlive && !members.Contains(bossOwner))
                {
                    members.Add(bossOwner);
                    if (bossOwner.Boss != null && bossOwner.Boss.Followers != null)
                    {
                        foreach (var f in bossOwner.Boss.Followers)
                        {
                            if (f != null && f.GetPlayer != null && f.HealthController != null && f.HealthController.IsAlive && !members.Contains(f))
                            {
                                members.Add(f);
                            }
                        }
                    }
                }
            }

            return members;
        }

        private List<BotOwner> AttemptToTeleportGroup(BotOwner bot)
        {
            var teleportedList = new List<BotOwner>();
            if (bot == null || bot.Profile == null || bot.GetPlayer == null) return teleportedList;

            try
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                if (gameWorld == null || DynamicSpawnManager.Instance == null) return teleportedList;

                var groupMembers = GetGroupMembers(bot);
                if (groupMembers.Count == 0) return teleportedList;

                // Checa se algum membro do grupo ainda está em cooldown de 30s
                foreach (var member in groupMembers)
                {
                    string memberId = DynamicSpawnManager.SanitizeMongoId(member.Profile.Id);
                    if (_teleportCooldowns.TryGetValue(memberId, out float lastTime))
                    {
                        if (Time.time - lastTime < 30f)
                        {
                            return teleportedList;
                        }
                    }
                }

                // ref: 024 / PA-02-02..04 — reconferência na vez do grupo: as posições e a composição mudam entre o enfileiramento
                // e a vez do grupo. Usa a bolha da varredura (_lastBubbleDist), não uma releitura via MainPlayer.Location; sem
                // humano vivo não é elegível. Cancelamento aqui não grava cooldown: tenta de novo na próxima varredura.
                CollectAliveHumans(gameWorld, _humansBuffer);
                if (_humansBuffer.Count == 0 || !IsGroupEligibleForTeleport(groupMembers, _humansBuffer, _lastBubbleDist, count: false))
                {
                    if (TRLDynamicSpawn.Helpers.Settings.enableDebugLogs.Value)
                        Plugin.LogSource.LogInfo($"[TRL] Group teleport skipped at its turn: special, forming, leaving, in combat, in bubble/line of sight or no human alive (size {groupMembers.Count}).");
                    return teleportedList;
                }

                string mapName = gameWorld.MainPlayer?.Location?.ToLower() ?? "";
                var role = bot.Profile.Info.Settings.Role;

                double minTeleportDist = 100.0;
                double maxTeleportDist = 300.0;

                var mapSettings = MapNameHelper.GetMapSettings(DynamicSpawnManager.Instance?.ServerConfig, mapName);
                if (mapSettings != null)
                {
                    minTeleportDist = mapSettings.TeleportMinDistance;
                    maxTeleportDist = mapSettings.SpawnBubbleDistance;
                }

                BotZone selectedZone = null;
                ISpawnPoint spawnPoint = GetValidTeleportPoint(bot, mapName, minTeleportDist, maxTeleportDist, out selectedZone);

                if (spawnPoint == null || selectedZone == null)
                {
                    Plugin.LogSource.LogWarning($"[TRL] Group teleport failed: could not find a valid target spawn point for group {bot.GetPlayer.Profile.Nickname} ({groupMembers.Count} bots) within Bubble({maxTeleportDist}m) / Safe({minTeleportDist}m).");
                    return teleportedList;
                }

                Plugin.LogSource.LogInfo($"[TRL] Teleporting GROUP (Size: {groupMembers.Count}, Role: {role}) from {bot.Position} to {selectedZone.NameZone} ({spawnPoint.Position})...");

                for (int i = 0; i < groupMembers.Count; i++)
                {
                    var m = groupMembers[i];
                    if (m == null || m.GetPlayer == null || m.HealthController == null || !m.HealthController.IsAlive)
                        continue;

                    // Aplica pequenos desvios radiais de 1.5m para os seguidores não nascerem colados/clipando
                    // ref: PA-02-01 (024) — desvio em DISCO de 1,5 m (antes: ±1,5 m por eixo = até 2,1 m na diagonal);
                    // com o ajuste de NavMesh de 1 m o pior caso é 2,5 m do ponto do grupo. Membro 0 fica exato.
                    Vector2 disc = (i == 0) ? Vector2.zero : UnityEngine.Random.insideUnitCircle * 1.5f;
                    Vector3 targetPos = spawnPoint.Position + new Vector3(disc.x, 0f, disc.y);

                    // ref: 013-estabilizacao-spawn-e-visual-cadaver — snap seguro de teleporte
                    // Evita soterramento em declives sem arriscar puxar o bot para o subsolo em pontes e armazéns
                    if (Physics.Raycast(targetPos + Vector3.up * 0.5f, Vector3.down, out RaycastHit rayHit, 1.0f, LayerMaskClass.HighPolyWithTerrainMask | LayerMaskClass.PlayerStaticCollisionsMask))
                    {
                        float deltaY = rayHit.point.y - targetPos.y;
                        if (Mathf.Abs(deltaY) <= 0.35f)
                        {
                            targetPos.y = rayHit.point.y;
                        }
                    }
                    if (UnityEngine.AI.NavMesh.SamplePosition(targetPos, out UnityEngine.AI.NavMeshHit navHit, 1.0f, UnityEngine.AI.NavMesh.AllAreas))
                    {
                        targetPos = navHit.position;
                    }
                    else if (i > 0)
                    {
                        // ref: 024 — seguidor sem malha caminhável a 1 m do desvio: usa o ponto do jogo (sabidamente válido)
                        // em vez de uma posição bruta fora do mapa; pior caso 2,5 m do ponto do grupo.
                        targetPos = spawnPoint.Position;
                    }

                    // 1. Interrompe navegação de NavMesh no ponto de origem ANTES de teleportar
                    try { m.Mover?.Stop(); } catch { }

                    // 2. Zera velocidade e inércia do movimento
                    try
                    {
                        if (m.GetPlayer.MovementContext != null)
                        {
                            m.GetPlayer.MovementContext.ResetFlying();
                            m.GetPlayer.MovementContext.SetCharacterMovementSpeed(0f);
                        }
                    }
                    catch { }

                    // 3. Teleporta fisicamente sincronizando a malha
                    m.GetPlayer.Teleport(targetPos, true);

                    // ref: 027 / PA-01-04 — ponto de origem do caminho (ConnectionGroupId, BotPathFinderClass.cs:415) passa a ser
                    // o do destino, ANTES do reset da mente/patrulha. Isolado e reversível; null (ex.: ponto próprio com
                    // CorePointId inválido) não escreve. ref: BotOwner.cs:254, BotCreatorClass.cs:156, AICorePointHolder.cs:112
                    try
                    {
                        var holder = Singleton<IBotGame>.Instance?.BotsController?.CoversData?.AICorePointsHolder;
                        var core = holder?.GetCorePoint(spawnPoint.CorePointId);
                        if (core != null)
                        {
                            int beforeGroup = m.StartCorePoint != null ? m.StartCorePoint.ConnectionGroupId : -1;
                            m.StartCorePoint = core;
                            if (TRLDynamicSpawn.Helpers.Settings.enableDebugLogs.Value)
                                Plugin.LogSource.LogInfo($"[TRL] StartCorePoint updated: bot={m.Id} connectionGroup {beforeGroup} -> {core.ConnectionGroupId}");
                        }
                    }
                    catch (System.Exception ex)
                    {
                        if (TRLDynamicSpawn.Helpers.Settings.enableDebugLogs.Value)
                            Plugin.LogSource.LogWarning($"[TRL] StartCorePoint update failed: {ex.Message}");
                    }

                    // 4. Executa o reset de mente, IA externa e reconvocação de patrulha
                    SafeResetBotForTeleport(m);

                    string mId = DynamicSpawnManager.SanitizeMongoId(m.Profile.Id);
                    _teleportCooldowns[mId] = Time.time;

                    teleportedList.Add(m);
                }
            }
            catch (System.Exception ex)
            {
                Plugin.LogSource.LogError($"[TRL] Error during group teleport: {ex.Message}\n{ex.StackTrace}");
            }
            finally
            {
                // ref: CR-01-01 — a varredura já terminou quando a fila é drenada e cada chamada repreenche a lista
                _humansBuffer.Clear();
            }
            return teleportedList;
        }
    }
}
