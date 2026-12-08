using BepInEx.Logging;
using Comfort.Common;
using Fika.Core.Networking;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using EFT;
using System.Linq;
using TRL_SpeakFromTarkov.Audio;
using TRL_SpeakFromTarkov.Radio;

namespace TRL_SpeakFromTarkov.Network
{
    [Serializable]
    public class SftChannelPostDto
    {
        public int channelId;
        public string channelName = string.Empty;
        public string hostProfileId = string.Empty;
        public string hostNickname = string.Empty;
        public string targetProfileId = string.Empty;
        public int action;
    }

    public class SftNetwork : MonoBehaviour
    {
        private static ManualLogSource Log => VoIPPlugin.Log;
        private Dictionary<string, RemoteSpeaker> remoteSpeakers = new Dictionary<string, RemoteSpeaker>();
        // Rastreamento de rajadas de rádio (Canal 3) por ProfileId para disparar squelch de abertura/fechamento
        private readonly Dictionary<string, float> _activeRadioSenders = new Dictionary<string, float>();
        private readonly List<string> _expiredRadioSenders = new List<string>(8);
        private const float RadioSquelchCloseTimeout = 0.35f;

        public bool IsSessionActive { get; private set; } = false;
        public string LocalSessionId { get; private set; } = System.Guid.NewGuid().ToString();
        private int sampleRate;
        private int frameSize;

        /// <summary>
        /// Instância viva do componente. O callback de rede é ESTÁTICO (ver EnsurePacketsRegistered):
        /// o delegate registrado no NetPacketProcessor do FIKA sobrevive à destruição do MonoBehaviour,
        /// então capturar `this` deixaria um callback apontando para um objeto Unity destruído.
        /// </summary>
        private static SftNetwork _instance = null!;
        public static SftNetwork Instance => _instance;

        /// <summary>
        /// Rastreamento por REFERÊNCIA de instância (não por flag bool): o FIKA destrói e recria o
        /// IFikaNetworkManager em cada transição menu → lobby → raid, e a nova instância tem o
        /// NetPacketProcessor vazio. Comparar a referência é o que detecta essa troca.
        /// </summary>
        private static IFikaNetworkManager _lastRegisteredManager = null!;

        /// <summary>
        /// ProfileId → NetPeer real de quem enviou o último pacote de voz. Populado só no host,
        /// dentro de OnReceiveVoipDataV2 (o FIKA entrega o NetPeer de quem mandou o pacote de graça
        /// via RegisterPacket&lt;T, NetPeer&gt;). NUNCA usar FikaPlayer.NetId com GetPeerById(int) —
        /// NetId é um id de JOGO (host=1, convidados 2,3,... — ver FikaServer.cs:207-208), e
        /// GetPeerById(int) indexa o array interno de PEERS DE TRANSPORTE do LiteNetLib
        /// (LiteNetManager.HashSet.cs:119-122, numerado pela ordem de conexão do socket) — os dois
        /// espaços de números não têm relação nenhuma, e usar um no lugar do outro resolve peers
        /// errados ou nulos por coincidência (causa real do bug de retransmissão assimétrica).
        /// </summary>
        private static readonly Dictionary<string, Fika.Core.Networking.LiteNetLib.NetPeer> _profileIdToPeer = new Dictionary<string, Fika.Core.Networking.LiteNetLib.NetPeer>();

        /// <summary>Frame de áudio aguardando envio na main thread.</summary>
        private struct PendingAudio
        {
            public byte[] Data;
            public byte Channel;
            public float VoiceLevel;
        }

        /// <summary>
        /// Fila de saída. O encoder Opus roda numa thread de captura em background, mas
        /// FikaClient/FikaServer serializam TODOS os envios num único NetDataWriter de instância
        /// (`FikaClient._dataWriter`) sem qualquer lock. Chamar SendData da thread de captura
        /// enquanto a main thread envia PlayerState corrompe esse buffer compartilhado e coloca
        /// um datagrama malformado na rede — origem real do
        /// `ParseException: Undefined packet in NetDataReader` e do desync de posição.
        /// Por isso a thread de captura apenas ENFILEIRA; quem transmite é o Update (main thread).
        /// </summary>
        private readonly ConcurrentQueue<PendingAudio> sendQueue = new ConcurrentQueue<PendingAudio>();

        /// <summary>~500 ms de áudio a 20 ms/frame. Dimensionado para atravessar um hitch típico do
        /// Tarkov (entrada de jogador, carregamento) sem cortar a fala: só o backlog além disso é
        /// descartado, frame mais antigo primeiro. Em regime estacionário a fila só satura abaixo
        /// de ~2 FPS.</summary>
        private const int MaxQueuedFrames = 25;

        // Throttle de log: os catch de rede ficam em caminhos de ~50 Hz. Sem limite, uma falha
        // sistemática (peer com formato divergente) despejaria dezenas de stack traces por segundo
        // no console do BepInEx, causando hitching e escondendo o erro real.
        private const int ErrorLogIntervalMs = 5000;
        private static int _lastErrorLogTick;
        private static int _suppressedErrors;

        /// <summary>
        /// Tipos de exceção que já renderam stack trace completo. A chave é o TIPO (e não um
        /// booleano global): uma falha diferente que apareça raids depois ainda precisa do trace,
        /// caso contrário o throttle esconderia justamente o problema novo.
        /// </summary>
        private static readonly HashSet<Type> _tracedExceptionTypes = new HashSet<Type>();

        /// <summary>
        /// Loga a exceção completa na primeira ocorrência de cada TIPO e, depois, no máximo uma vez
        /// a cada 5 s com a contagem do que foi suprimido. Usa Environment.TickCount (e não
        /// Time.time) porque também é chamado da thread de captura, onde a API da Unity não pode
        /// ser tocada.
        /// </summary>
        internal static void LogErrorThrottled(string context, Exception ex)
        {
            var now = Environment.TickCount;

            bool firstOfType;
            lock (_tracedExceptionTypes)
            {
                firstOfType = ex != null && _tracedExceptionTypes.Add(ex.GetType());
            }

            if (firstOfType)
            {
                _lastErrorLogTick = now;
                Log?.LogError($"[SFT] {context}: {ex}");
                return;
            }

            // Subtração de ints trata o wrap-around de TickCount corretamente.
            if (now - _lastErrorLogTick < ErrorLogIntervalMs)
            {
                Interlocked.Increment(ref _suppressedErrors);
                return;
            }

            _lastErrorLogTick = now;
            var suppressed = Interlocked.Exchange(ref _suppressedErrors, 0);
            Log?.LogError($"[SFT] {context}: {ex?.Message}"
                + (suppressed > 0 ? $" (+{suppressed} falhas suprimidas nos últimos {ErrorLogIntervalMs / 1000}s)" : string.Empty));
        }

        public void Initialize(int sampleRate, int frameSize)
        {
            this.sampleRate = sampleRate;
            this.frameSize = frameSize;
        }

        void Awake()
        {
            _instance = this;
        }

        void Update()
        {
            EnsurePacketsRegistered();
            DrainSendQueue();
            UpdateRemoteRadioSquelchTimeouts();
        }

        private void UpdateRemoteRadioSquelchTimeouts()
        {
            if (_activeRadioSenders.Count == 0) return;
            float now = Time.unscaledTime;
            _expiredRadioSenders.Clear();
            foreach (var kvp in _activeRadioSenders)
            {
                if (now - kvp.Value >= RadioSquelchCloseTimeout)
                {
                    _expiredRadioSenders.Add(kvp.Key);
                }
            }

            if (_expiredRadioSenders.Count > 0)
            {
                for (int i = 0; i < _expiredRadioSenders.Count; i++)
                {
                    string expiredId = _expiredRadioSenders[i];
                    _activeRadioSenders.Remove(expiredId);
                    if (remoteSpeakers.TryGetValue($"{expiredId}_radio", out var radioSpeaker) && radioSpeaker != null)
                    {
                        radioSpeaker.SetRemoteRadioKeyed(false);
                    }
                }
                if (_activeRadioSenders.Count == 0)
                {
                    Core.VoipController.Instance?.radioSquelch?.SetRemoteCarrierActive(false);
                }
                Core.VoipController.Instance?.radioSquelch?.PlayClose();
            }
        }

        /// <summary>
        /// Garante que o pacote esteja registrado na instância ATIVA do IFikaNetworkManager.
        /// Chamado no Update do plugin, no Update deste componente e antes de cada envio.
        /// </summary>
        public static void EnsurePacketsRegistered()
        {
            if (!Singleton<IFikaNetworkManager>.Instantiated)
            {
                _lastRegisteredManager = null!;
                return;
            }

            var currentManager = Singleton<IFikaNetworkManager>.Instance;
            if (currentManager == null) return;
            if (_lastRegisteredManager == currentManager) return;

            try
            {
                currentManager.RegisterPacket<SftAudioPacketV2, Fika.Core.Networking.LiteNetLib.NetPeer>(OnReceiveVoipDataV2);
                currentManager.RegisterPacket<SftAudioPacket>(OnReceiveVoipDataLegacy);
                currentManager.RegisterPacket<SftChannelAnnouncementPacket>(OnReceiveChannelAnnouncement);
                currentManager.RegisterPacket<SftBotVoicePowerPacket>(OnReceiveBotVoicePower);
                currentManager.RegisterPacket<SftRadioStatePacket>(OnReceiveRadioState);

                _lastRegisteredManager = currentManager;
                Log?.LogInfo($"[SFT] Pacotes VOIP (+Canais +Radio3P) registrados no NetPacketProcessor do FIKA ({currentManager.GetType().Name}).");
            }
            catch (Exception ex)
            {
                Log?.LogError($"[SFT] Falha ao registrar pacotes no FIKA: {ex}");
            }
        }

        public void InitFikaSession()
        {
            EnsurePacketsRegistered();
            IsSessionActive = true;
            Log?.LogInfo("[SFT] SftNetwork sessão ativada no FIKA.");
        }

        /// <summary>
        /// Chamado da THREAD DE CAPTURA. Faz só o mínimo thread-safe: valida e enfileira.
        /// Nada aqui pode tocar API da Unity, do EFT ou do FIKA — ver comentário de sendQueue.
        /// </summary>
        public void Broadcast(byte[] opusData, byte channel, float voiceLevel = 0f)
        {
            try
            {
                if (!IsSessionActive) return;
                if (VoIPPlugin.EnableMod != null && !VoIPPlugin.EnableMod.Value) return;
                if (opusData == null || opusData.Length == 0) return;

                // Descarta o frame mais antigo se a main thread não estiver drenando.
                while (sendQueue.Count >= MaxQueuedFrames && sendQueue.TryDequeue(out _)) { }

                sendQueue.Enqueue(new PendingAudio
                {
                    Data = opusData,
                    Channel = channel,
                    VoiceLevel = voiceLevel
                });
            }
            catch (Exception ex)
            {
                LogErrorThrottled("Erro ao enfileirar áudio para envio", ex);
            }
        }

        /// <summary>Transmite os frames enfileirados. SEMPRE na main thread (chamado do Update).</summary>
        private void DrainSendQueue()
        {
            if (sendQueue.IsEmpty) return;

            if (!IsSessionActive || !Singleton<IFikaNetworkManager>.Instantiated)
            {
                while (sendQueue.TryDequeue(out _)) { }
                return;
            }

            string myProfileId = LocalSessionId;
            Player? myPlayer = null;
            if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.MainPlayer != null)
            {
                myPlayer = Singleton<GameWorld>.Instance.MainPlayer;
                string pId = myPlayer.ProfileId;
                if (!string.IsNullOrEmpty(pId)) myProfileId = pId;
            }

            // Fora do laço: o registro depende só da instância do manager, não do frame de áudio.
            EnsurePacketsRegistered();

            while (sendQueue.TryDequeue(out var pending))
            {
                try
                {
                    var packet = new SftAudioPacketV2
                    {
                        ProfileId = myProfileId,
                        Channel = pending.Channel,
                        AudioData = pending.Data,
                        VoiceLevel = pending.VoiceLevel
                    };

                    // AUD-014: só o Canal 0 (raid 3D) participa do culling por distância — Canais
                    // 1 (menu) / 2 (espectador) continuam broadcast:true, sem noção de distância.
                    if (pending.Channel == 0 && Fika.Core.Main.Utils.FikaBackendUtils.IsServer)
                    {
                        // Host falando: FikaServer.SendData ignora o parâmetro broadcast e sempre
                        // faz SendToAll (ver docs/investigacao-canal-litenetlib-voip.md) — o host
                        // decide aqui mesmo, localmente, pra quem retransmitir.
                        if (myPlayer != null) RelayVoiceToNearbyPeers(packet, myPlayer, excludePeer: null);
                    }
                    else if (pending.Channel == 0 && Fika.Core.Main.Utils.FikaBackendUtils.IsClient)
                    {
                        // Convidado: broadcast:false — vai só pro host, que decide o relay em
                        // OnReceiveVoipDataV2 (o FIKA nunca relaya automaticamente pacotes com
                        // broadcast:false pros outros convidados).
                        Singleton<IFikaNetworkManager>.Instance.SendData(
                            ref packet, Fika.Core.Networking.LiteNetLib.DeliveryMethod.Unreliable, broadcast: false);
                    }
                    else
                    {
                        // Canal 1 (menu) / Canal 2 (espectador) — comportamento inalterado.
                        Singleton<IFikaNetworkManager>.Instance.SendData(
                            ref packet, Fika.Core.Networking.LiteNetLib.DeliveryMethod.Unreliable, broadcast: true);
                    }
                }
                catch (Exception ex)
                {
                    LogErrorThrottled("Erro ao transmitir frame de áudio", ex);
                }
            }
        }

        /// <summary>
        /// Retransmite o pacote de voz só pra jogadores dentro do alcance de audição, em vez do
        /// broadcast automático do FIKA pra todos. Chamado tanto quando o HOST fala (direto de
        /// DrainSendQueue) quanto quando um CONVIDADO fala (via OnReceiveVoipDataV2, depois de o
        /// pacote ter chegado só no host por broadcast:false). Só tem efeito real no host — a
        /// checagem IsServer é defensiva, nunca deveria ser chamada num convidado.
        /// </summary>
        private static void RelayVoiceToNearbyPeers(SftAudioPacketV2 packet, Player senderPlayer, Fika.Core.Networking.LiteNetLib.NetPeer? excludePeer)
        {
            if (!Fika.Core.Main.Utils.FikaBackendUtils.IsServer) return;
            if (!Singleton<IFikaNetworkManager>.Instantiated) return;
            if (!Singleton<GameWorld>.Instantiated) return;
            if (_profileIdToPeer.Count == 0) return; // ninguém falou ainda nesta raid — nada a retransmitir

            var manager = Singleton<IFikaNetworkManager>.Instance;
            float maxHearing = VoIPPlugin.MaxHearingDistance != null ? VoIPPlugin.MaxHearingDistance.Value : 60f;
            float maxCullDistance = maxHearing * 1.10f; // mesma margem de HandleVoipPacket (ver HandleVoipPacket abaixo)
            float sqrMaxCull = maxCullDistance * maxCullDistance;

            // RegisteredPlayers (não AllAlivePlayersList): inclui jogadores mortos/espectadores,
            // que têm "escuta dupla" (Canal 0 3D dos vivos + Canal 2 2D) — usar só a lista de
            // vivos quebraria essa feature já existente.
            var allPlayers = Singleton<GameWorld>.Instance.RegisteredPlayers;
            if (allPlayers == null) return;

            for (int i = 0; i < allPlayers.Count; i++)
            {
                var candidate = allPlayers[i];
                if (candidate == null || ReferenceEquals(candidate, senderPlayer)) continue;
                if (candidate.ProfileId == packet.ProfileId) continue; // nunca retransmite pro próprio remetente

                float sqrDist = (candidate.Position - senderPlayer.Position).sqrMagnitude;
                if (sqrDist > sqrMaxCull) continue; // fora de alcance — nem gasta banda de upload do host com esse peer

                // NetPeer real cacheado por ProfileId (ver _profileIdToPeer) — nunca GetPeerById(NetId).
                if (!_profileIdToPeer.TryGetValue(candidate.ProfileId, out var peer) || peer == null) continue;
                if (peer == excludePeer) continue;

                try
                {
                    var outgoing = packet; // struct — cópia local por peer, SendDataToPeer pede ref
                    manager.SendDataToPeer(ref outgoing, Fika.Core.Networking.LiteNetLib.DeliveryMethod.Unreliable, peer);
                }
                catch (Exception ex)
                {
                    // Falha isolada por peer não deve abortar o relay pros demais.
                    LogErrorThrottled("Erro ao retransmitir voz por distância (host)", ex);
                }
            }
        }

        /// <summary>
        /// Airbag de recepção: o corpo inteiro é protegido. Uma exceção que escape daqui sobe pelo
        /// ReadAllPackets do LiteNetLib e descarta o restante do lote de pacotes daquele frame —
        /// inclusive os dos outros mods e os de movimento do FIKA.
        /// </summary>
        private static void OnReceiveVoipDataV2(SftAudioPacketV2 packet, Fika.Core.Networking.LiteNetLib.NetPeer peer)
        {
            if (packet.AudioData == null) return;

            // Cacheia o NetPeer real de quem mandou este pacote, por ProfileId — é o único jeito
            // confiável de endereçar esse jogador depois em RelayVoiceToNearbyPeers (ver comentário
            // de _profileIdToPeer). Só faz sentido manter no host; no convidado, `peer` é sempre o
            // peer do host, guardá-lo não tem utilidade e nunca é lido.
            if (Fika.Core.Main.Utils.FikaBackendUtils.IsServer && !string.IsNullOrEmpty(packet.ProfileId))
            {
                _profileIdToPeer[packet.ProfileId] = peer;
            }

            // AUD-014: Canal 0 vindo de um convidado (broadcast:false, então chegou só no host)
            // — o host retransmite pelos peers dentro do alcance antes de processar a própria
            // audição local. Independente do resultado do relay, o host continua ouvindo
            // normalmente via DispatchVoipPacket abaixo.
            if (packet.Channel == 0 && Fika.Core.Main.Utils.FikaBackendUtils.IsServer
                && Singleton<GameWorld>.Instantiated)
            {
                var senderPlayer = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(packet.ProfileId);
                if (senderPlayer != null)
                {
                    RelayVoiceToNearbyPeers(packet, senderPlayer, excludePeer: peer);
                }
            }

            DispatchVoipPacket(packet.ProfileId, packet.Channel, packet.AudioData, packet.VoiceLevel,
                nameof(OnReceiveVoipDataV2));
        }

        /// <summary>
        /// Só tem efeito real no HOST — um convidado nunca recebe este pacote (é enviado com
        /// broadcast:false, então o FIKA nunca o retransmite a outros convidados). Item 010:
        /// convidado avisa o host que atingiu o volume de fala necessário; o host resolve o
        /// Player/posição pela própria referência autoritativa, nunca por dado vindo da rede.
        /// </summary>
        private static void OnReceiveBotVoicePower(SftBotVoicePowerPacket packet)
        {
            try
            {
                if (VoIPPlugin.EnableBotInteraction != null && !VoIPPlugin.EnableBotInteraction.Value) return;
                if (string.IsNullOrEmpty(packet.ProfileId)) return;
                if (!Singleton<GameWorld>.Instantiated) return;

                // ref: Assembly-CSharp/EFT/GameWorld.cs:1238 — referência autoritativa do host, não
                // a posição enviada pelo convidado (este pacote nem transporta posição).
                var player = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(packet.ProfileId);
                if (player == null) return;

                // Janela curta em que VoipController.Instance/botVoiceBridge ainda não estão prontos
                // (ex.: convidado fala nos primeiros frames da raid) é descartada silenciosamente de
                // propósito pelo `?.` — perde-se só uma frase isolada, não a interação como um todo.
                Core.VoipController.Instance?.botVoiceBridge?.NotifyBotsOfVoice(player, packet.Power, (EPhraseTrigger)packet.Trigger);
            }
            catch (Exception ex)
            {
                LogErrorThrottled("Erro no callback OnReceiveBotVoicePower", ex);
            }
        }

        private static void OnReceiveVoipDataLegacy(SftAudioPacket packet)
        {
            DispatchVoipPacket(packet.ProfileId, packet.Channel, packet.AudioData, packet.VoiceLevel,
                nameof(OnReceiveVoipDataLegacy));
        }

        /// <summary>
        /// Envia o estado visual do Walkie-Talkie R-12 (0=Guardado, 1=Na Mão, 2=Transmitindo) para os
        /// demais jogadores na raid via FIKA (mesmo padrão de FikaSyncManager.SendStance).
        /// </summary>
        public static void BroadcastRadioState(string profileId, byte state)
        {
            try
            {
                if (string.IsNullOrEmpty(profileId)) return;
                EnsurePacketsRegistered();
                if (_lastRegisteredManager == null) return;

                var packet = new SftRadioStatePacket
                {
                    ProfileId = profileId,
                    State = state
                };
                _lastRegisteredManager.SendData(ref packet, Fika.Core.Networking.LiteNetLib.DeliveryMethod.ReliableUnordered, broadcast: true);
            }
            catch (Exception ex)
            {
                LogErrorThrottled("Erro ao enviar SftRadioStatePacket", ex);
            }
        }

        private static void OnReceiveRadioState(SftRadioStatePacket packet)
        {
            try
            {
                if (!Singleton<GameWorld>.Instantiated) return;
                if (_lastRegisteredManager == null) return;
                if (string.IsNullOrEmpty(packet.ProfileId)) return;

                var observedPlayer = _lastRegisteredManager.ObservedPlayers?
                    .FirstOrDefault(p => p != null && p.ProfileId == packet.ProfileId);
                if (observedPlayer == null) return;

                var controller = observedPlayer.gameObject.GetComponent<ObservedRadioHandController>();
                if (controller == null)
                {
                    controller = observedPlayer.gameObject.AddComponent<ObservedRadioHandController>();
                    controller.Init(observedPlayer);
                }

                controller.SetRadioState(packet.State);
            }
            catch (Exception ex)
            {
                LogErrorThrottled("Erro no callback OnReceiveRadioState", ex);
            }
        }

        private static void OnReceiveChannelAnnouncement(SftChannelAnnouncementPacket packet)
        {
            try
            {
                if (UI.MenuVoipHUD.Instance != null)
                {
                    UI.MenuVoipHUD.Instance.HandleChannelAnnouncement(packet);
                }
            }
            catch (Exception ex)
            {
                LogErrorThrottled("Erro no callback OnReceiveChannelAnnouncement", ex);
            }
        }

        private static float _lastAnnounceTime = 0f;

        public static void BroadcastChannelAnnouncement(byte channelId, string channelName, string hostProfileId, string hostNickname, byte action, string targetProfileId = "")
        {
            try
            {
                // Debounce Anti-Spam: ignora chamadas repetidas em curto intervalo (< 0.8s) para qualquer ação
                if (Time.time - _lastAnnounceTime < 0.8f)
                {
                    return;
                }
                _lastAnnounceTime = Time.time;

                var packet = new SftChannelAnnouncementPacket
                {
                    ChannelId = channelId,
                    ChannelName = channelName,
                    HostProfileId = hostProfileId,
                    HostNickname = hostNickname,
                    TargetProfileId = targetProfileId ?? string.Empty,
                    Action = action
                };

                // 1. Envia via LiteNetLib se a sessão do FIKA estiver ativa
                if (Singleton<IFikaNetworkManager>.Instantiated)
                {
                    EnsurePacketsRegistered();
                    Singleton<IFikaNetworkManager>.Instance.SendData(ref packet, Fika.Core.Networking.LiteNetLib.DeliveryMethod.ReliableOrdered, broadcast: true);
                }

                // 2. Transmite via HTTP para o Servidor SPT (Visível para TODOS no Menu Principal)
                Task.Run(() =>
                {
                    try
                    {
                        var dto = new SftChannelPostDto
                        {
                            channelId = (int)channelId,
                            channelName = channelName ?? "",
                            hostProfileId = hostProfileId ?? "",
                            hostNickname = hostNickname ?? "",
                            targetProfileId = targetProfileId ?? "",
                            action = (int)action
                        };
                        string json = UnityEngine.JsonUtility.ToJson(dto);
                        string serverUrl = SPT.Common.Http.RequestHandler.Host;
                        if (!serverUrl.EndsWith("/")) serverUrl += "/";
                        
                        using var client = new System.Net.Http.HttpClient();
                        client.Timeout = TimeSpan.FromSeconds(3);
                        var content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json");
                        var response = client.PostAsync(serverUrl + "sft/channels/announce", content).Result;
                    }
                    catch (Exception ex)
                    {
                        // AUD-03-14: era catch{} silencioso — falha de rede aqui ficava invisível.
                        LogErrorThrottled("Erro ao notificar servidor SPT sobre anúncio de canal (sft/channels/announce)", ex);
                    }
                });
            }
            catch (Exception ex)
            {
                LogErrorThrottled("Erro ao transmitir anúncio de canal de menu", ex);
            }
        }

        private static void DispatchVoipPacket(string profileId, byte channel, byte[] audioData, float voiceLevel, string context)
        {
            try
            {
                if (VoIPPlugin.EnableMod != null && !VoIPPlugin.EnableMod.Value) return;

                bool inRaid = Singleton<GameWorld>.Instantiated;
                bool inMenuChannel = (UI.MenuVoipHUD.Instance != null && UI.MenuVoipHUD.Instance.ConnectedChannelId.HasValue);

                if (!inRaid && !inMenuChannel) return;

                if (Fika.Core.Main.Utils.FikaBackendUtils.IsHeadless) return;

                var self = _instance;
                if (self == null) return;

                self.HandleVoipPacket(profileId, channel, audioData, voiceLevel);
            }
            catch (Exception ex)
            {
                LogErrorThrottled($"Erro no callback {context}", ex);
            }
        }

        private void HandleVoipPacket(string profileId, byte channel, byte[] audioData, float voiceLevel)
        {
            if (audioData == null || audioData.Length == 0) return;
            if (string.IsNullOrEmpty(profileId)) return;

            if (audioData.Length > SftAudioPacketV2.MaxAudioBytes) return;

            if (profileId == LocalSessionId) return;

            bool inRaid = Singleton<GameWorld>.Instantiated;
            var gameWorld = inRaid ? Singleton<GameWorld>.Instance : null;

            if (inRaid && gameWorld != null && gameWorld.MainPlayer != null)
            {
                var mainPlayer = gameWorld.MainPlayer;
                if (profileId == mainPlayer.ProfileId || (mainPlayer.Profile != null && profileId == mainPlayer.Profile.Id))
                    return;

                // ── 1. FILTRO VIVO / MORTO (ISOLAÇÃO DE FANTASMAS) ──
                bool isLocalAlive = mainPlayer.HealthController != null && mainPlayer.HealthController.IsAlive;
                Player senderPlayer = gameWorld.GetAlivePlayerByProfileID(profileId);
                if (senderPlayer == null && gameWorld.AllAlivePlayersList != null)
                {
                    var allAlive = gameWorld.AllAlivePlayersList;
                    for (int i = 0; i < allAlive.Count; i++)
                    {
                        var p = allAlive[i];
                        if (p != null && (p.ProfileId == profileId || (p.Profile != null && p.Profile.Id == profileId)))
                        {
                            senderPlayer = p;
                            break;
                        }
                    }
                }

                bool isSenderAlive = senderPlayer != null && senderPlayer.HealthController != null && senderPlayer.HealthController.IsAlive;

                // No Canal 0 (Proximidade 3D) ou Canal 3 (Rádio), jogadores vivos NUNCA escutam fantasmas/jogadores mortos
                if ((channel == 0 || channel == RadioEquipmentManager.RadioChannelId) && isLocalAlive && !isSenderAlive)
                {
                    return;
                }

                // Canal 3 (Walkie-Talkie): ouvinte vivo precisa ter o R-12 equipado; espectador pode acompanhar
                if (channel == RadioEquipmentManager.RadioChannelId)
                {
                    if (VoIPPlugin.EnableWalkieTalkie != null && !VoIPPlugin.EnableWalkieTalkie.Value)
                        return;
                    if (isLocalAlive && (!RadioEquipmentManager.RefreshLocalRadioState() || !RadioEquipmentManager.IsRadioPoweredOn))
                        return;
                }

                // ── 2. SPATIAL CULLING ZERO-ALLOC (sqrMagnitude) — apenas para ouvinte VIVO ──
                // Espectador morto tem mainPlayer.Position parado no cadáver; não aplicar culling
                // pela posição do cadáver para que ele ouça os vivos que está espectando.
                if (channel == 0 && isLocalAlive && senderPlayer != null)
                {
                    float maxHearing = VoIPPlugin.MaxHearingDistance != null ? VoIPPlugin.MaxHearingDistance.Value : 60f;
                    float maxCullDistance = maxHearing * 1.10f; // Margem de 10% de tolerância
                    float sqrDist = (mainPlayer.Position - senderPlayer.Position).sqrMagnitude;
                    if (sqrDist > maxCullDistance * maxCullDistance)
                    {
                        return; // Descarta antes de alocar/acessar RemoteSpeaker ou decodificar Opus!
                    }
                }
            }

            // ── 3. FILTRO DE CANAL (ESPECTADOR OUVE CANAL 2 EM 2D + CANAL 0 EM 3D; RÁDIO = CANAL 3) ──
            byte myChannel = Core.VoipController.Instance != null ? Core.VoipController.Instance.CurrentChannel : (byte)1;
            bool isRadioPacket = inRaid && channel == RadioEquipmentManager.RadioChannelId;
            bool isChannelAllowed = (channel == myChannel)
                || (myChannel == 2 && channel == 0)
                || (isRadioPacket && (myChannel == 0 || myChannel == 2));
            if (!isChannelAllowed)
                return;

            // Chave separada para rádio permite Dupla Transmissão (Canal 3 2D + Canal 0 3D) sem colidir buffers
            string speakerKey = isRadioPacket ? $"{profileId}_radio" : profileId;

            RemoteSpeaker speaker;
            if (!remoteSpeakers.TryGetValue(speakerKey, out speaker) || speaker == null)
            {
                speaker = CreateRemoteSpeaker(profileId);
                if (speaker == null) return;
                remoteSpeakers[speakerKey] = speaker;
            }

            if (inRaid && gameWorld != null)
            {
                if (isRadioPacket)
                {
                    // Canal 3 (Walkie-Talkie R-12): 2D Global com filtro Bandpass + estática + squelch
                    speaker.SetEmergency2DMode(true);
                    speaker.SetRadioProfile(true);
                    float radioVol = VoIPPlugin.RadioVolume != null ? VoIPPlugin.RadioVolume.Value : 1.0f;
                    float playerVol = UI.PlayerVolumeMixerHUD.GetPlayerEffectiveVolume(profileId);
                    speaker.SetVolume(playerVol * radioVol);

                    if (speaker.transform.parent != null)
                    {
                        speaker.transform.SetParent(null, false);
                        speaker.transform.position = Vector3.zero;
                    }

                    if (!_activeRadioSenders.ContainsKey(profileId))
                    {
                        Core.VoipController.Instance?.radioSquelch?.PlayOpen();
                    }
                    speaker.SetRemoteRadioKeyed(true);
                    _activeRadioSenders[profileId] = Time.unscaledTime;
                }
                else if (channel == 2)
                {
                    // Canal 2 (Espectador / Chat de mortos): 100% 2D Estéreo Global sem ancoragem a cadáveres
                    speaker.SetRadioProfile(false);
                    speaker.SetEmergency2DMode(true);
                    if (speaker.transform.parent != null)
                    {
                        speaker.transform.SetParent(null, false);
                        speaker.transform.position = Vector3.zero;
                    }
                }
                else
                {
                    // Canal 0 (Proximidade 3D): Ancorado ao avatar do jogador
                    speaker.SetRadioProfile(false);
                    speaker.SetEmergency2DMode(false);
                    Player player = gameWorld.GetAlivePlayerByProfileID(profileId);
                    if (player == null && gameWorld.AllAlivePlayersList != null)
                    {
                        var allPlayers = gameWorld.AllAlivePlayersList;
                        for (int i = 0; i < allPlayers.Count; i++)
                        {
                            var p = allPlayers[i];
                            if (p != null && (p.ProfileId == profileId || (p.Profile != null && p.Profile.Id == profileId)))
                            {
                                player = p;
                                break;
                            }
                        }
                    }

                    if (player != null)
                    {
                        Transform targetBone = player.PlayerBones != null && player.PlayerBones.Head != null
                            ? player.PlayerBones.Head.Original
                            : player.Transform.Original;
                        if (speaker.transform.parent != targetBone)
                        {
                            speaker.transform.SetParent(targetBone, false);
                            speaker.transform.localPosition = targetBone == player.Transform.Original ? Vector3.up * 1.6f : Vector3.zero;
                        }
                    }
                }
            }
            else
            {
                // Modo 2D Estéreo para o Menu Principal
                speaker.SetEmergency2DMode(true);
            }

            speaker.EnqueuePacket(audioData, voiceLevel);
        }

        public RemoteSpeaker? GetRemoteSpeaker(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) return null;
            if (remoteSpeakers.TryGetValue(profileId, out var speaker))
                return speaker;
            return null;
        }

        private RemoteSpeaker CreateRemoteSpeaker(string profileId)
        {
            var go = new GameObject($"SftRemoteSpeaker_{profileId}");
            var speaker = go.AddComponent<RemoteSpeaker>();
            speaker.TargetProfileId = profileId;
            speaker.Initialize(sampleRate, frameSize);
            
            // Aplica volume individual salvo para este jogador (Mixer)
            float savedVol = UI.PlayerVolumeMixerHUD.GetPlayerEffectiveVolume(profileId);
            speaker.SetVolume(savedVol);

            return speaker;
        }

        public void StopSession()
        {
            IsSessionActive = false;

            // NUNCA chamamos UnregisterPacket<SftAudioPacket>() aqui!
            // Remover a subscrição do NetPacketProcessor compartilhado do FIKA faz com que pacotes
            // ainda em voo (ou retidos em buffer) cheguem sem handler, lançando
            // 'ParseException: Undefined packet in NetDataReader' e interrompendo a leitura de rede
            // do FIKA — o que causa desync total de movimento/posição dos jogadores.
            // O gate de "fora de raid" é feito por guard clause no callback, não por desregistro.

            while (sendQueue.TryDequeue(out _)) { }
            _profileIdToPeer.Clear(); // evita reter NetPeer/ProfileId de uma raid anterior
            _activeRadioSenders.Clear();
            Core.VoipController.Instance?.radioSquelch?.SetRemoteCarrierActive(false);

            foreach (var kvp in remoteSpeakers)
            {
                if (kvp.Value != null)
                    Destroy(kvp.Value.gameObject);
            }
            remoteSpeakers.Clear();
        }

        void OnDestroy()
        {
            if (_instance == this) _instance = null!;
            StopSession();
        }
    }
}
