// © 2026 Lacyway All Rights Reserved

using BepInEx.Logging;
using Comfort.Common;
using Dissonance;
using Dissonance.Integrations.MirrorIgnorance;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using Fika.Core.Main.ClientClasses;
using Fika.Core.Main.Components;
using Fika.Core.Main.Patches.InventoryPatches;
using Fika.Core.Main.Patches.VOIP;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking.Packets;
using Fika.Core.Networking.Packets.Backend;
using Fika.Core.Networking.Packets.Communication;
#if DEBUG
using Fika.Core.Networking.Packets.Debug;
#endif
using Fika.Core.Networking.Packets.FirearmController;
using Fika.Core.Networking.Packets.Generic;
using Fika.Core.Networking.Packets.Generic.SubPackets;
using Fika.Core.Networking.Packets.Player;
using Fika.Core.Networking.Packets.Player.Common;
using Fika.Core.Networking.Packets.World;
using Fika.Core.Networking.Pooling;
using Fika.Core.Networking.Snapshotting;
using Fika.Core.Networking.VOIP;
using Fika.Core.UI.Custom;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using static Fika.Core.Networking.NetworkUtils;

namespace Fika.Core.Networking;

/// <summary>
/// Client used to communicate with the <see cref="FikaServer"/>
/// </summary>
public sealed partial class FikaClient : MonoBehaviour, INetEventListener, IFikaNetworkManager
{
    public FikaPlayer MyPlayer;
    public int Ping;
    public int ServerFPS;
    public int ReadyClients;
    public bool HostReady;
    public bool HostLoaded;
    public bool HostReceivedLocation;
    public bool ReconnectDone;
    public NetPeer ServerConnection { get; private set; }
    public NetManager NetClient
    {
        get
        {
            return _netClient;
        }
    }
    public NetDataWriter Writer
    {
        get
        {
            return _dataWriter;
        }
    }
    public bool Started
    {
        get
        {
            if (_netClient == null)
            {
                return false;
            }
            return _netClient.IsRunning;
        }
    }
    public int SendRate
    {
        get
        {
            return _sendRate;
        }
    }
    public CoopHandler CoopHandler
    {
        get
        {
            return _coopHandler;
        }
        set
        {
            _coopHandler = value;
        }
    }
    public bool StrictInventorySync { get; set; }
    public Queue<BaseInventoryOperationClass> InventoryOperations
    {
        get
        {
            return _inventoryOperations;
        }
    }

    internal FikaVOIPClient VOIPClient { get; set; }

    public int NetId { get; set; }
    public FikaClientWorld FikaClientWorld { get; set; }
    public ESideType RaidSide { get; set; }
    public bool AllowVOIP { get; set; }
    public List<ObservedPlayer> ObservedPlayers { get; set; }
    public int PlayerAmount { get; set; }

    private NetPacketProcessor _packetProcessor;
    private int _sendRate;
    private NetManager _netClient;
    private CoopHandler _coopHandler;
    private ManualLogSource _logger;
    private int _unknownPacketCount;
    private NetDataWriter _dataWriter;
    private FikaChatUIScript _fikaChat;
    private string _myProfileId;
    private Queue<BaseInventoryOperationClass> _inventoryOperations;
    // ref: item 029 — campo de instância: o FikaClient é recriado a cada raid
    // (NetManagerUtils.CreateNetManager), então não vaza confirmação entre raids.
    private int _confirmedRegistrationNetId = -1;
    private List<int> _missingIds;
    private GenericPacket _genericPacket;
    private DateTime _startTime;
    private Callback _handleInventoryOperationCallback;

    // ref: item 016 — fila de operações de inventário que chegaram ANTES do invasor terminar
    // de registrar o jogador referido em CoopHandler.Players (CoopHandler.cs:487, assíncrono
    // via SpawnObservedPlayer). Guarda só CallbackId+Descriptor, NUNCA o InventoryPacket em si
    // (é IPoolSubPacket -- Dispose() zera os campos assim que o handler ao vivo retorna).
    private readonly Dictionary<int, List<(ushort CallbackId, BaseDescriptorClass Descriptor)>> _pendingInventoryOperations = new();
    private const int MaxPendingInventoryOperationsPerPlayer = 64;
    private int _droppedPendingInventoryOperationsCount;

    public async Task Init()
    {
        _netClient = new(this)
        {
            UnconnectedMessagesEnabled = true,
            UpdateTime = 50,
            NatPunchEnabled = false,
            AutoRecycle = true,
            IPv6Enabled = true,
            DisconnectTimeout = FikaPlugin.Instance.Settings.ConnectionTimeout.Value * 1000,
            EnableStatistics = true,
            MaxConnectAttempts = 5,
            ReconnectDelay = 1 * 1000,
            ChannelsCount = 2,
            UseNativeSockets = NativeSocket.IsSupported
        };

        _packetProcessor = new();
        _dataWriter = new();
        _logger = Logger.CreateLogSource("Fika.Client");
        _inventoryOperations = new(8);
        _missingIds = [];
        _startTime = DateTime.Now;
        _handleInventoryOperationCallback = HandleResult;
        ObservedPlayers = [];
        PlayerAmount = 1;

        Ping = 0;
        ServerFPS = 0;
        ReadyClients = 0;

        NetworkGameSession.Rtt = 0;
        NetworkGameSession.LossPercent = 0;

        _myProfileId = FikaBackendUtils.Profile.ProfileId;
        _genericPacket = new();

        await RegisterPacketsAndTypes();

#if DEBUG
        AddDebugPackets();
#endif            

        await NetManagerUtils.CreateCoopHandler();

        if (FikaBackendUtils.IsHostNatPunch)
        {
            _netClient.Start(FikaBackendUtils.LocalPort); // NAT punching has to re-use the same local port
        }
        else
        {
            _netClient.Start();
        }

        var endPoint = FikaBackendUtils.RemoteEndPoint;
        var connectString = FikaBackendUtils.IsReconnect ? "fika.reconnect" : "fika.core";

        if (endPoint.Address == null)
        {
            Singleton<PreloaderUI>.Instance.ShowErrorScreen("Network Error",
                "Unable to connect to the raid server. IP and/or Port was empty when requesting data!");
        }
        else
        {
            ServerConnection = _netClient.Connect(FikaBackendUtils.RemoteEndPoint, connectString);
        }
    }

    public async Task InitializeVOIP()
    {
        var voipHandler = FikaGlobals.VOIPHandler;

        var controller = Singleton<SharedGameSettingsClass>.Instance.Sound.Controller;
        if (voipHandler.MicrophoneChecked)
        {
            controller.ResetVoipDisabledReason();
            DissonanceComms.ClientPlayerId = FikaGlobals.GetProfile(RaidSide == ESideType.Savage).ProfileId;
            await LoadSceneClass.LoadScene(AssetsManagerSingletonClass.Manager,
                SceneResourceKeyAbstractClass.DissonanceSetupScene, UnityEngine.SceneManagement.LoadSceneMode.Additive);

            MirrorIgnoranceCommsNetwork mirrorCommsNetwork;
            do
            {
                mirrorCommsNetwork = FindObjectOfType<MirrorIgnoranceCommsNetwork>();
                await Task.Yield();
            } while (mirrorCommsNetwork == null);

            var gameObj = mirrorCommsNetwork.gameObject;
            var commNet = gameObj.AddComponent<FikaCommsNetwork>();
            Destroy(mirrorCommsNetwork);

            DissonanceComms_Start_Patch.IsReady = true;
            gameObj.GetComponent<DissonanceComms>().Invoke("Start", 0);
        }
        else
        {
            controller.VoipDisabledByInitializationFail();
        }

        do
        {
            await Task.Yield();
        } while (VOIPClient == null);

        return;
    }

    private Task RegisterPacketsAndTypes()
    {
        PoolUtils.CreateAll();

        RegisterCustomType(FikaSerializationExtensions.PutRagdollStruct, FikaSerializationExtensions.GetRagdollStruct);
        RegisterCustomType(FikaSerializationExtensions.PutArtilleryStruct, FikaSerializationExtensions.GetArtilleryStruct);
        RegisterCustomType(FikaSerializationExtensions.PutGrenadeStruct, FikaSerializationExtensions.GetGrenadeStruct);
        RegisterCustomType(FikaSerializationExtensions.PutAirplaneDataPacketStruct, FikaSerializationExtensions.GetAirplaneDataPacketStruct);
        RegisterCustomType(FikaSerializationExtensions.PutLootSyncStruct, FikaSerializationExtensions.GetLootSyncStruct);

        RegisterPacket<InformationPacket>(OnInformationPacketReceived);
        RegisterPacket<PlayerRegistrationPacket>(OnPlayerRegistrationPacketReceived);
        RegisterPacket<TextMessagePacket>(OnTextMessagePacketReceived);
        RegisterPacket<QuestConditionPacket>(OnQuestConditionPacketReceived);
        RegisterPacket<QuestItemPacket>(OnQuestItemPacketReceived);
        RegisterPacket<QuestDropItemPacket>(OnQuestDropItemPacketReceived);
        RegisterPacket<HalloweenEventPacket>(OnHalloweenEventPacketReceived);
        RegisterPacket<InteractableInitPacket>(OnInteractableInitPacketReceived);
        RegisterPacket<StatisticsPacket>(OnStatisticsPacketReceived);
        RegisterPacket<WorldLootPacket>(OnWorldLootPacketReceived);
        RegisterPacket<ReconnectPacket>(OnReconnectPacketReceived);
        RegisterPacket<SpawnSyncObjectPacket>(OnSpawnSyncObjectPacketReceived);
        RegisterPacket<BTRInteractionPacket>(OnBTRInteractionPacketReceived);
        RegisterPacket<FlareSuccessPacket>(OnFlareSuccessPacketReceived);
        RegisterPacket<BufferZonePacket>(OnBufferZonePacketReceived);
        RegisterPacket<ResyncInventoryIdPacket>(OnResyncInventoryIdPacketReceived);
        RegisterPacket<NetworkSettingsPacket>(OnNetworkSettingsPacketReceived);
        RegisterPacket<SyncTransitControllersPacket>(OnSyncTransitControllersPacketReceived);
        RegisterPacket<TransitEventPacket>(OnTransitEventPacketReceived);
        RegisterPacket<BotStatePacket>(OnBotStatePacketReceived);
        RegisterPacket<LoadingProfilePacket>(OnLoadingProfilePacketReceived);
        RegisterPacket<SideEffectPacket>(OnSideEffectPacketReceived);
        RegisterPacket<RequestPacket>(OnRequestPacketReceived);
        RegisterPacket<InRaidQuestPacket>(OnInraidQuestPacketReceived);
        RegisterPacket<EventControllerEventPacket>(OnEventControllerEventPacketReceived);
        RegisterPacket<EventControllerInteractPacket>(OnEventControllerInteractPacketReceived);
        RegisterPacket<SyncTrapsPacket>(OnSyncTrapsPacketReceived);
        RegisterPacket<StashesPacket>(OnStashesPacketReceived);
        RegisterPacket<MessagePacket>(OnMessagePacketReceived);
        RegisterPacket<LoadingScreenPacket>(OnLoadingScreenPacketReceived);
        RegisterPacket<LoadingScreenPlayersPacket>(OnLoadingScreenPlayersPacketReceived);
        RegisterPacket<SyncEventPacket>(OnSyncEventPacketReceived);
        RegisterPacket<ClearSnapshotterPacket>(OnClearSnapshotterPacketReceived);
        RegisterPacket<ProceedResponsePacket>(OnProceedResponsePacketReceived);

        RegisterReusable<WorldPacket>(OnWorldPacketReceived);

        RegisterNetReusable<WeaponPacket>(OnWeaponPacketReceived);
        RegisterNetReusable<CommonPlayerPacket>(OnCommonPlayerPacketReceived);
        RegisterNetReusable<GenericPacket>(OnGenericPacketReceived);

        // ref: item 018 (teste, fork modded-V4-teste-018) — container órfão (dropado, sem
        // dono conectado) dessincroniza entre jogadores sem isso. Ver
        // mods/FIKA/backlog/018-container-orfao-dropado-sem-refresh/.
        RegisterPacket<OrphanedContainerSyncPacket>(OnOrphanedContainerSyncPacketReceived);

        return Task.CompletedTask;
    }

#if DEBUG
    private void AddDebugPackets()
    {
        RegisterPacket<SpawnItemPacket>(OnSpawnItemPacketReceived);
    }
#endif

    public void SetupGameVariables(FikaPlayer fikaPlayer)
    {
        MyPlayer = fikaPlayer;
    }

    public void CreateFikaChat()
    {
        if (FikaPlugin.Instance.Settings.EnableChat.Value)
        {
            _fikaChat = FikaChatUIScript.Create();
        }
    }

    private void Update()
    {
        _netClient?.PollEvents();

        var networkTime = NetworkTimeSync.NetworkTime;
        for (var i = 0; i < ObservedPlayers.Count; i++)
        {
            ObservedPlayers[i].ManualStateUpdate(networkTime);
        }

        HandleInventoryOperations();

        if (Input.GetKeyDown(FikaPlugin.Instance.Settings.ChatKey.Value.MainKey))
        {
            if (_fikaChat != null)
            {
                _fikaChat.ToggleChat();
            }
        }
    }

    /// <summary>
    /// Processes queued <see cref="BaseInventoryOperationClass"/>
    /// </summary>
    private void HandleInventoryOperations()
    {
        while (_inventoryOperations.Count > 0)
        {
            if (_inventoryOperations.Peek().WaitingForForeignEvents())
            {
                return;
            }

            _inventoryOperations.Dequeue()
                .method_1(_handleInventoryOperationCallback);
        }
    }

    private void OnDestroy()
    {
        _netClient?.Stop();
        _genericPacket.Clear();
        _inventoryOperations?.Clear();

        // ref: item 016 — rastro incondicional (sem #if DEBUG) de qualquer fila que nunca foi
        // drenada até o fim da raid: o jogador referido nunca terminou de ser registrado em
        // CoopHandler.Players (cenário residual, ex.: ele saiu/caiu durante o próprio spawn).
        if (_pendingInventoryOperations.Count > 0)
        {
            var totalPending = 0;
            foreach (var queue in _pendingInventoryOperations.Values)
            {
                totalPending += queue.Count;
            }
            _logger.LogWarning($"[CLIENT] {totalPending} pending inventory operation(s) across {_pendingInventoryOperations.Count} netId(s) never flushed before raid end.");
        }
        _pendingInventoryOperations.Clear();

        PoolUtils.ReleaseAll();

        if (_fikaChat != null)
        {
            Destroy(_fikaChat);
        }

        FikaEventDispatcher.DispatchEvent(new FikaNetworkManagerDestroyedEvent(this));
    }

    public void SendData<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false) where T : INetSerializable
    {
        var peer = ServerConnection;
        if (peer != null)
        {
            _dataWriter.Reset();
            _dataWriter.Put(broadcast);
            _dataWriter.PutEnum(EPacketType.Serializable);

            _packetProcessor.WriteNetSerializable(_dataWriter, ref packet);
            peer.Send(_dataWriter.AsReadOnlySpan(), deliveryMethod);
        }
    }

    public void SendPlayerState(ref PlayerStateData packet)
    {
        _dataWriter.Reset();
        _dataWriter.Put(true);
        _dataWriter.PutEnum(EPacketType.PlayerState);
        _dataWriter.Put(NetworkTimeSync.NetworkTime);
        _dataWriter.PutUnmanaged(packet);

        _netClient.SendToAll(_dataWriter.AsReadOnlySpan(), DeliveryMethod.Unreliable);
    }

    public void SendGenericPacket(EGenericSubPacketType type, IPoolSubPacket subpacket, bool broadcast = false, NetPeer peerToIgnore = null)
    {
        var packet = _genericPacket;
        packet.Type = type;
        packet.SubPacket = subpacket;
        SendNetReusable(ref packet, DeliveryMethod.ReliableOrdered, broadcast);
    }

    public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable
    {
        _dataWriter.Reset();
        _dataWriter.Put(broadcast);
        _dataWriter.PutEnum(EPacketType.Serializable);

        _packetProcessor.WriteNetReusable(_dataWriter, ref packet);
        _netClient.SendToAll(_dataWriter.AsReadOnlySpan(), deliveryMethod);

        packet.Clear();
    }

    public void SendDataToPeer<T>(ref T packet, DeliveryMethod deliveryMethod, NetPeer peer) where T : INetSerializable
    {
        _dataWriter.Reset();
        _dataWriter.Put(false);
        _dataWriter.PutEnum(EPacketType.Serializable);

        _packetProcessor.WriteNetSerializable(_dataWriter, ref packet);
        peer.Send(_dataWriter.AsReadOnlySpan(), deliveryMethod);
    }

    public void SendVOIPData(ArraySegment<byte> data, DeliveryMethod deliveryMethod, NetPeer peer = null)
    {
        var firstPeer = _netClient.FirstPeer;
        if (firstPeer != null)
        {
            _dataWriter.Reset();

            _dataWriter.Put(false);
            _dataWriter.PutEnum(EPacketType.VOIP);
            _dataWriter.Put(data.AsSpan());
            firstPeer.Send(_dataWriter.AsReadOnlySpan(), deliveryMethod);
        }
    }

    /// <summary>
    /// Sends a reusable packet
    /// </summary>
    /// <typeparam name="T">The <see cref="IReusable"/> to send</typeparam>
    /// <param name="packet">The <see cref="INetSerializable"/> to send</param>
    /// <param name="deliveryMethod">The deliverymethod</param>
    /// <remarks>
    /// Reusable will always be of type broadcast when sent from a client
    /// </remarks>
    public void SendReusable<T>(T packet, DeliveryMethod deliveryMethod) where T : class, IReusable, new()
    {
        var peer = _netClient.FirstPeer;
        if (peer != null)
        {
            _dataWriter.Reset();

            _dataWriter.Put(true);
            _dataWriter.PutEnum(EPacketType.Serializable);
            _packetProcessor.Write(_dataWriter, packet);
            peer.Send(_dataWriter.AsReadOnlySpan(), deliveryMethod);
        }

        packet.Flush();
    }

    public void OnPeerConnected(NetPeer peer)
    {
        NotificationManagerClass.DisplayMessageNotification(string.Format(LocaleUtils.CONNECTED_TO_SERVER.Localized(), FikaBackendUtils.RemoteEndPoint.Port),
            ENotificationDurationType.Default, ENotificationIconType.Friend);

        var ownProfile = FikaGlobals.GetLiteProfile(FikaBackendUtils.IsScav);
        if (ownProfile == null)
        {
            _logger.LogError("OnPeerConnected: Own profile was null!");
            return;
        }

        NetworkSettingsPacket settingsPacket = new()
        {
            ProfileId = ownProfile.ProfileId
        };
        SendData(ref settingsPacket, DeliveryMethod.ReliableOrdered);

        ownProfile.Info.SetProfileNickname(FikaBackendUtils.PMCName ?? ownProfile.Nickname);
        Dictionary<Profile, bool> profiles = [];
        profiles.Add(ownProfile, false);
        LoadingProfilePacket profilePacket = new()
        {
            Profiles = profiles
        };
        SendData(ref profilePacket, DeliveryMethod.ReliableOrdered);

        FikaEventDispatcher.DispatchEvent(new PeerConnectedEvent(peer, this));
    }

    public void OnNetworkError(IPEndPoint endPoint, SocketError socketErrorCode)
    {
        _logger.LogError("[CLIENT] We received error " + socketErrorCode);
    }

    // ref: AUD-01-02 (docs/relatorio-auditoria-codigo-01.md) + AP-11 (docs/technical/spt-antipatterns.md,
    // "causa raiz 4" em docs/technical/fika-packet-desync-prevention-plan.md §2) — GetCallbackFromData
    // (NetPacketProcessor.cs:83-91) lança ParseException sem barreira nenhuma até aqui quando o hash do
    // pacote não está registrado (mod ausente no peer, ou registrado com atraso/versão diferente). Sem
    // este catch, LiteNetManager.PollEvents (LiteNetManager.cs:1436-1441) descarta TODOS os eventos de
    // rede já enfileirados no mesmo frame, de todos os peers — não só o pacote ruim. catch (Exception),
    // não só ParseException: NetPacketProcessor.ReadAllPackets/ReadPacket não têm try/catch interno
    // nenhum, então também fecha a assimetria Serialize/Deserialize de um pacote de terceiro mal
    // implementado (Get* cru em vez de TryGet*, lança em payload truncado). Throttle de log segue o
    // padrão exigido pelo guia canônico (§4 regra 4): stack completo na 1ª ocorrência, resumo a cada
    // N depois, para não inundar o console num mod desatualizado enviando em alta frequência.
    private void TryReadAllPackets(NetDataReader reader, object userData)
    {
        try
        {
            _packetProcessor.ReadAllPackets(reader, userData);
        }
        catch (Exception ex)
        {
            _unknownPacketCount++;
            if (_unknownPacketCount == 1 || _unknownPacketCount % 50 == 0)
            {
                _logger.LogWarning($"[CLIENT] Dropping malformed/unknown packet (#{_unknownPacketCount} so far): {ex.Message}");
            }
        }
    }

    // ref: item 015 (portado do modded-V2-instavel) — mesmo padrão de TryReadAllPackets (AUD-01-02,
    // acima) generalizado pro case PlayerState. Confirmado em log real de invasão de raid: 479
    // NullReferenceException idênticas nesse case, contidas inteiramente na janela entre a conexão
    // do cliente e a sala local terminar de inicializar — causa exata não confirmável por leitura
    // estática (build Release sem linha no stack trace), então a correção não aposta num único
    // palpite: cada snapshot de jogador processa isoladamente, e uma falha não derruba as
    // snapshots válidas de outros jogadores no mesmo pacote.
    private int _playerStateFailureCount;
    private int _btrFailureCount;

    private void TryHandlePlayerState(NetPacketReader reader)
    {
        var remoteTime = reader.GetDouble();
        var localTime = NetworkTimeSync.NetworkTime;
        var remaining = reader.GetRemainingBytesSpan();
        var snapshots = MemoryMarshal.Cast<byte, PlayerStateData>(remaining);
        for (var i = 0; i < snapshots.Length; i++)
        {
            try
            {
                ref readonly var snapshot = ref snapshots[i];
                if (_coopHandler.Players.TryGetValue(snapshot.NetId, out var player))
                {
                    var header = new PlayerStateSnapshot(in snapshot, remoteTime, localTime);
                    player.Snapshotter.AddSnapshot(in header);
                }
            }
            catch (Exception ex)
            {
                _playerStateFailureCount++;
                if (_playerStateFailureCount == 1 || _playerStateFailureCount % 50 == 0)
                {
                    _logger.LogWarning($"[CLIENT] Dropping PlayerState snapshot (#{_playerStateFailureCount} so far): {ex.Message}");
                }
            }
        }
    }

    // ref: item 015 — mesmo raciocínio de TryHandlePlayerState acima, aplicado ao case BTR
    // (BTRControllerClass.Instance também não é garantido não-nulo durante a mesma janela).
    private void TryHandleBTR(NetPacketReader reader)
    {
        try
        {
            var data = reader.GetUnmanaged<BTRDataPacketStruct>();
            if (BTRControllerClass.Instance.BtrView != null)
            {
                BTRControllerClass.Instance.BtrView.SyncViewFromServer(ref data);
            }
        }
        catch (Exception ex)
        {
            _btrFailureCount++;
            if (_btrFailureCount == 1 || _btrFailureCount % 50 == 0)
            {
                _logger.LogWarning($"[CLIENT] Dropping BTR sync packet (#{_btrFailureCount} so far): {ex.Message}");
            }
        }
    }

    public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channelNumber, DeliveryMethod deliveryMethod)
    {
        switch (reader.GetEnum<EPacketType>())
        {
            case EPacketType.Serializable:
                TryReadAllPackets(reader, peer);
                break;
            case EPacketType.PlayerState:
                TryHandlePlayerState(reader);
                break;
            case EPacketType.BTR:
                TryHandleBTR(reader);
                break;
            case EPacketType.VOIP:
                if (VOIPClient != null)
                {
                    VOIPClient.NetworkReceivedPacket(reader.GetRemainingBytesSegment());
                }
                break;
        }
    }

    public void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType)
    {
        if (messageType == UnconnectedMessageType.BasicMessage && _netClient.ConnectedPeersCount == 0 && reader.GetInt() == 1)
        {
            _logger.LogInfo("[CLIENT] Received discovery response. Connecting to: " + remoteEndPoint);
            _netClient.Connect(remoteEndPoint, NetDataWriter.FromString("fika.core").AsReadOnlySpan());
        }
    }

    public void OnNetworkLatencyUpdate(NetPeer peer, int latency)
    {
        Ping = latency;
        NetworkGameSession.Rtt = peer.RoundTripTime;
        NetworkGameSession.LossPercent = (int)NetClient.Statistics.PacketLossPercent;
    }

    public void OnConnectionRequest(ConnectionRequest request)
    {

    }

    public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
    {
        _logger.LogInfo("[CLIENT] We disconnected because " + disconnectInfo.Reason);
        if (disconnectInfo.Reason is DisconnectReason.Timeout)
        {
            NotificationManagerClass.DisplayWarningNotification(LocaleUtils.LOST_CONNECTION.Localized());
            MyPlayer.PacketSender.DestroyThis();
            Destroy(this);
            Singleton<FikaClient>.Release(this);
        }

        if (disconnectInfo.Reason is DisconnectReason.ConnectionRejected)
        {
            var reason = disconnectInfo.AdditionalData.GetString();
            if (!string.IsNullOrEmpty(reason))
            {
                NotificationManagerClass.DisplayWarningNotification(reason);
                return;
            }

            _logger.LogError("OnPeerDisconnected: Rejected connection but no reason");
        }

        // ref: item 028 — peer.Disconnect(data) chamado DEPOIS do accept (ex.: rejeição de
        // reconexão pós-morte em FikaServer.OnNetworkSettingsPacketReceived) chega aqui como
        // RemoteConnectionClose, não ConnectionRejected (esse é só pra ConnectionRequest.Reject).
        // Só mostra mensagem quando há dados — extração normal/fim de raid chamam Disconnect()
        // sem payload, sem regressão nesses casos.
        if (disconnectInfo.Reason is DisconnectReason.RemoteConnectionClose
            && disconnectInfo.AdditionalData.AvailableBytes > 0)
        {
            var reason = disconnectInfo.AdditionalData.GetString();
            if (!string.IsNullOrEmpty(reason))
            {
                NotificationManagerClass.DisplayWarningNotification(reason);
                return;
            }
        }

        FikaEventDispatcher.DispatchEvent(new PeerDisconnectedEvent(peer, this));
    }

    public void RegisterPacket<T>(Action<T> handle) where T : INetSerializable, new()
    {
        _packetProcessor.SubscribeNetSerializable(handle);
    }

    public void RegisterPacket<T, TUserData>(Action<T, TUserData> handle) where T : INetSerializable, new()
    {
        _packetProcessor.SubscribeNetSerializable(handle);
    }

    public void RegisterReusable<T>(Action<T> handle) where T : class, IReusable, new()
    {
        _packetProcessor.SubscribeReusable(handle);
    }

    public void RegisterReusable<T, TUserData>(Action<T, TUserData> handle) where T : class, IReusable, new()
    {
        _packetProcessor.SubscribeReusable(handle);
    }

    public void RegisterNetReusable<T>(Action<T> handle) where T : class, INetReusable, new()
    {
        _packetProcessor.SubscribeNetReusable(handle);
    }

    public void RegisterNetReusable<T, TUserData>(Action<T, TUserData> handle) where T : class, INetReusable, new()
    {
        _packetProcessor.SubscribeNetReusable(handle);
    }

    public void RegisterCustomType<T>(Action<NetDataWriter, T> writeDelegate, Func<NetDataReader, T> readDelegate)
    {
        _packetProcessor.RegisterNestedType(writeDelegate, readDelegate);
    }

    public void UnregisterPacket<T>() where T : INetSerializable
    {
        if (!_packetProcessor.RemoveSubscription<T>())
        {
            _logger.LogError($"Failed to remove {typeof(T).Name} from the packet subscription list");
        }
    }

    public void UnregisterNetReusable<T>() where T : INetReusable
    {
        if (!_packetProcessor.RemoveSubscription<T>())
        {
            _logger.LogError($"Failed to remove {typeof(T).Name} from the packet subscription list");
        }
    }

    public void PrintStatistics()
    {
        _logger.LogInfo("..:: Fika Client Session Statistics ::..");
        _logger.LogInfo($"Sent packets: {_netClient.Statistics.PacketsSent}");
        _logger.LogInfo($"Sent data: {FikaGlobals.FormatFileSize(_netClient.Statistics.BytesSent)}");
        _logger.LogInfo($"Received packets: {_netClient.Statistics.PacketsReceived}");
        _logger.LogInfo($"Received data: {FikaGlobals.FormatFileSize(_netClient.Statistics.BytesReceived)}");
        _logger.LogInfo($"Packet loss: {_netClient.Statistics.PacketLossPercent}%");
        _logger.LogInfo($"Time in raid: {_startTime - DateTime.Now:hh\\h\\ mm\\m\\ ss\\s}");
    }

    public NetPeer GetPeerById(int id)
    {
        return (NetPeer)_netClient.GetPeerById(id);
    }

    // ref: item 016 — chamado pelo caminho ao vivo (via HandleInventoryPacket) e pela
    // drenagem (via FlushPendingInventoryOperations). Corpo idêntico ao que existia antes só
    // em HandleInventoryPacket, parametrizado por netId em vez de ler packet.NetId direto.
    private void ProcessInventoryDescriptor(BaseDescriptorClass descriptor, ushort callbackId, int netId, FikaPlayer player)
    {
        if (descriptor == null)
        {
            _logger.LogError("HandleInventoryPacket::Descriptor was null!");
            return;
        }

        var controller = player.InventoryController;
        if (controller != null)
        {
            try
            {
                if (controller is Interface18 networkController)
                {
                    var result = networkController.CreateOperationFromDescriptor(descriptor);
                    if (!result.Succeeded)
                    {
                        _logger.LogError($"HandleInventoryPacket::Unable to process descriptor from netId {netId}, error: {result.Error}");

                        // ref: item 018 (teste) — se a operação falhou sobre um endereço cujo
                        // container raiz é órfão (dropado, sem dono conectado), a cópia local pode
                        // ter divergido sem chance de nova tentativa — pede o estado real ao host
                        // em vez de só logar e desistir. Ver 018-container-orfao-dropado-sem-refresh.
                        TryRequestOrphanedContainerResync(descriptor);
                        return;
                    }

                    _inventoryOperations.Enqueue(result.Value);
                    HandleInventoryOperations();
                }
                else
                {
                    _logger.LogError($"Player {player.Profile.GetCorrectedNickname()} is not allowed to process inventory operations. Operation: {descriptor.GetType().Name}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError($"HandleInventoryPacket::Exception thrown: {exception}");
            }
        }
        else
        {
            _logger.LogError("HandleInventoryPacket: inventory was null!");
        }
    }

    private void HandleInventoryPacket(InventoryPacket packet, FikaPlayer player)
    {
        ProcessInventoryDescriptor(packet.Descriptor, packet.CallbackId, packet.NetId, player);
    }

    // ref: item 018 (teste) — gatilho reativo: quando uma operação falha sobre um endereço
    // (origem OU destino) cujo container raiz é órfão, pede o estado real ao host em vez de
    // só logar e desistir. Só cobre Move/Split — mesmo escopo do item 012/018 original. Corpo
    // (bot/jogador morto) nunca dispara pedido — representação física incompatível com o
    // destruir/recriar que OnOrphanedContainerSyncPacketReceived faria.
    private void TryRequestOrphanedContainerResync(BaseDescriptorClass descriptor)
    {
        ItemAddress fromAddress;
        ItemAddress toAddress;
        if (descriptor is MoveDescriptorClass moveDescriptor)
        {
            var fromResult = Player.ToItemAddress(moveDescriptor.From);
            var toResult = Player.ToItemAddress(moveDescriptor.To);
            if (fromResult.Failed || toResult.Failed)
            {
                return;
            }
            fromAddress = fromResult.Value;
            toAddress = toResult.Value;
        }
        else if (descriptor is SplitDescriptorClass splitDescriptor)
        {
            var fromResult = Player.ToItemAddress(splitDescriptor.From);
            var toResult = Player.ToItemAddress(splitDescriptor.To);
            if (fromResult.Failed || toResult.Failed)
            {
                return;
            }
            fromAddress = fromResult.Value;
            toAddress = toResult.Value;
        }
        else
        {
            return;
        }

        var fromResolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress);
        if (fromResolution.IsOrphaned && !fromResolution.IsCorpse)
        {
            RequestOrphanedContainerResync(fromResolution.RootItem.Id);
        }

        var toResolution = InventoryPatchDiagnostics.ResolveOwner(toAddress);
        if (toResolution.IsOrphaned && !toResolution.IsCorpse && (!fromResolution.IsOrphaned || fromResolution.RootItem.Id != toResolution.RootItem.Id))
        {
            RequestOrphanedContainerResync(toResolution.RootItem.Id);
        }
    }

    private void RequestOrphanedContainerResync(MongoID rootItemId)
    {
        OrphanedContainerSyncPacket request = new()
        {
            IsRequest = true,
            RootItemId = rootItemId
        };
        SendData(ref request, DeliveryMethod.ReliableOrdered);
    }

    // ref: item 016 — chamado por OnInventoryPacketReceived (FikaClient.Callbacks.cs) quando
    // _coopHandler.Players ainda não conhece netId. Extrai os dados ANTES do packet (pooled,
    // IPoolSubPacket) voltar pro pool -- nunca guarda o InventoryPacket em si.
    private void QueuePendingInventoryOperation(InventoryPacket packet)
    {
        if (!_pendingInventoryOperations.TryGetValue(packet.NetId, out var queue))
        {
            queue = [];
            _pendingInventoryOperations[packet.NetId] = queue;
        }

        // ref: CR-01-01 -- descarta a entrada CHEGANDO (mais nova), não uma das já enfileiradas.
        // Operações de inventário são sequenciais (ex.: "tirar item do bolso" precisa ter
        // acontecido antes de "colocar no carregador" fazer sentido); descartar a mais antiga
        // pra abrir espaço deixaria a base da sequência faltando e quebraria as operações mais
        // novas que dependem dela ao serem reaplicadas.
        if (queue.Count >= MaxPendingInventoryOperationsPerPlayer)
        {
            _droppedPendingInventoryOperationsCount++;
            if (_droppedPendingInventoryOperationsCount == 1 || _droppedPendingInventoryOperationsCount % 50 == 0)
            {
                _logger.LogWarning($"[CLIENT] Pending inventory queue for netId {packet.NetId} exceeded {MaxPendingInventoryOperationsPerPlayer} entries -- dropping incoming (#{_droppedPendingInventoryOperationsCount} so far). Jogador pode nunca ter terminado de spawnar.");
            }
            return;
        }

        queue.Add((packet.CallbackId, packet.Descriptor));
    }

    // ref: item 016 — chamado por CoopHandler.SpawnObservedPlayer logo após Players.Add(netId, ...).
    public void FlushPendingInventoryOperations(int netId, FikaPlayer player)
    {
        if (!_pendingInventoryOperations.TryGetValue(netId, out var queue))
        {
            return;
        }
        _pendingInventoryOperations.Remove(netId);

#if DEBUG
        _logger.LogInfo($"FlushPendingInventoryOperations: Replaying {queue.Count} queued inventory operation(s) for netId {netId} ({player.Profile.GetCorrectedNickname()}).");
#endif
        foreach (var (callbackId, descriptor) in queue)
        {
            ProcessInventoryDescriptor(descriptor, callbackId, netId, player);
        }
    }

    private void HandleResult(IResult result)
    {
        if (result.Failed)
        {
            _logger.LogError($"Error in operation: {result.Error}");
        }
    }
}
