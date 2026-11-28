// © 2026 Lacyway All Rights Reserved

using BepInEx.Logging;
using Comfort.Common;
using Dissonance;
using Dissonance.Integrations.MirrorIgnorance;
using Diz.Utils;
using EFT;
using EFT.Airdrop;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using Fika.Core.Main.Components;
using Fika.Core.Main.GameMode;
using Fika.Core.Main.HostClasses;
using Fika.Core.Main.Patches.VOIP;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking.Http;
using Fika.Core.Networking.Packets;
using Fika.Core.Networking.Packets.Backend;
using Fika.Core.Networking.VOIP;
using Fika.Core.UI.Custom;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
#if DEBUG
using Fika.Core.Networking.Packets.Debug;
# endif
using static Fika.Core.Networking.NetworkUtils;
using Fika.Core.Networking.Packets.Player;
using Fika.Core.Networking.Packets.World;
using Fika.Core.Networking.Packets.FirearmController;
using Fika.Core.Networking.Packets.Communication;
using Fika.Core.Networking.Pooling;
using Fika.Core.Networking.Open.Nat;
using Fika.Core.Networking.Open.Nat.Enums;
using Fika.Core.Networking.Models;
using Fika.Core.Networking.Packets.Generic;
using Fika.Core.Networking.Packets.Player.Common;
using Fika.Core.Networking.Packets.Generic.SubPackets;
using Fika.Core.Networking.Snapshotting;

namespace Fika.Core.Networking;

/// <summary>
/// Server used to synchronize all <see cref="FikaClient"/>s
/// </summary>
public sealed partial class FikaServer : MonoBehaviour, INetEventListener, INatPunchListener, GInterface279, IFikaNetworkManager
{
    public int ReadyClients;
    public DateTime TimeSinceLastPeerDisconnected;
    public bool HasHadPeer;
    public bool RaidInitialized;
    public bool HostReady;
    public bool LocationReceived;
    public FikaHostWorld FikaHostWorld { get; set; }
    public bool Started
    {
        get
        {
            return _netServer?.IsRunning == true;
        }
    }
    public DateTime? GameStartTime
    {
        get
        {
            if (_gameStartTime == null)
            {
                _gameStartTime = EFTDateTimeClass.UtcNow;
            }
            return _gameStartTime;
        }
        set
        {
            _gameStartTime = value;
        }
    }
    public NetManager NetServer
    {
        get
        {
            return _netServer;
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
    /// <summary>
    /// Max MTU used for <see cref="DeliveryMethod.Unreliable"/> batching
    /// </summary>
    public int MaxMTU { get; private set; }

    public int NetId { get; set; }
    public ESideType RaidSide { get; set; }
    public bool AllowVOIP { get; set; }
    public List<ObservedPlayer> ObservedPlayers { get; set; }
    public int PlayerAmount { get; set; }

    private int _sendRate;
    private NetPacketProcessor _packetProcessor;
    private FikaPlayer _hostPlayer;
    private string _externalIp;
    private NetManager _netServer;
    private DateTime? _gameStartTime;
    private NetDataWriter _dataWriter;
    private ushort _port;
    private CoopHandler _coopHandler;
    private ManualLogSource _logger;
    private int _unknownPacketCount;
    private int _currentNetId;
    private FikaChatUIScript _fikaChat;
    private RaidAdminUIScript _raidAdminUIScript;
    private CancellationTokenSource _cts;
    private float _statisticsCounter;
    private float _sendThreshold;
    private Dictionary<Profile, bool> _visualProfiles;
    private Dictionary<string, int> _cachedConnections;
    private GenericPacket _genericPacket;
    private DateTime _startTime;
    private InventoryOperationHandlerPool _inventoryOperationHandlerPool;

    // ref: item 016 (PA-01-01) — mesmo mecanismo do lado cliente (FikaClient.cs), espelhado
    // pro host: peers recém-conectados também passam por CoopHandler.SpawnObservedPlayer
    // (assíncrono) antes de aparecer em _coopHandler.Players, e o host precisa do NetPeer
    // original pra reenviar OperationCallbackPacket/broadcast quando a fila for drenada.
    private readonly Dictionary<int, List<(ushort CallbackId, BaseDescriptorClass Descriptor, NetPeer Peer)>> _pendingInventoryOperations = new();
    private const int MaxPendingInventoryOperationsPerPlayer = 64;
    private int _droppedPendingInventoryOperationsCount;

    internal FikaVOIPServer VOIPServer { get; set; }
    internal FikaVOIPClient VOIPClient { get; set; }

    public async Task Init()
    {
        _netServer = new(this)
        {
            BroadcastReceiveEnabled = true,
            UnconnectedMessagesEnabled = true,
            UpdateTime = 50,
            AutoRecycle = true,
            IPv6Enabled = true,
            DisconnectTimeout = FikaPlugin.Instance.Settings.ConnectionTimeout.Value * 1000,
            EnableStatistics = true,
            NatPunchEnabled = true,
            ChannelsCount = 2,
            UseNativeSockets = NativeSocket.IsSupported
        };

        AllowVOIP = FikaPlugin.Instance.Settings.AllowVOIP.Value;

        _packetProcessor = new();
        _dataWriter = new();
        _externalIp = NetUtils.GetLocalIp(LocalAddrType.IPv4);
        _statisticsCounter = 0f;
        _sendThreshold = 2f;
        _cachedConnections = [];
        _logger = Logger.CreateLogSource("Fika.Server");
        _startTime = DateTime.Now;
        _inventoryOperationHandlerPool = new InventoryOperationHandlerPool(8, InventoryOperationHandler.CreateInstance);
        BotInventoryOperationHandlerPool.Create();
        ObservedPlayers = [];
        PlayerAmount = 1;
        StrictInventorySync = FikaPlugin.Instance.Settings.StrictInventorySync.Value;

        ReadyClients = 0;

        MaxMTU = NetConstants.PossibleMtu[0] - NetConstants.HeaderSize; // we assume minimum MTU + unreliable header size

        TimeSinceLastPeerDisconnected = DateTime.Now.AddDays(1);

        _visualProfiles = [];
        if (!FikaBackendUtils.IsHeadless)
        {
            var ownProfile = FikaGlobals.GetLiteProfile(FikaBackendUtils.IsScav);
            if (ownProfile != null)
            {
                _visualProfiles.Add(ownProfile, true);
            }
            else
            {
                _logger.LogError("Init: Own profile was null!");
            }
        }

        _sendRate = FikaPlugin.Instance.Settings.SendRate.Value.ToNumber();
        _logger.LogInfo($"Starting server with SendRate: {_sendRate}");
        _port = FikaPlugin.Instance.Settings.UDPPort.Value;

        NetworkGameSession.Rtt = 0;
        NetworkGameSession.LossPercent = 0;

        _currentNetId = 2;
        NetId = 1;
        _genericPacket = new()
        {
            NetId = NetId
        };

        await RegisterPacketsAndTypes();
        var pmcName = FikaBackendUtils.IsHeadless ? "Headless" : FikaBackendUtils.PMCName;
        LoadingScreenUI.Instance.AddPlayer(NetId, pmcName);

#if DEBUG
        AddDebugPackets();
#endif            
        await NetManagerUtils.CreateCoopHandler();

        var portMapped = false;

        if (FikaPlugin.Instance.Settings.UseUPnP.Value)
        {
            try
            {
                NatDiscoverer discoverer = new();
                CancellationTokenSource cts = new(10000);
                var device = await discoverer.DiscoverDeviceAsync(PortMapper.Upnp | PortMapper.Pmp, cts);
                var extIp = await device.GetExternalIPAsync();
                _externalIp = extIp.MapToIPv4().ToString();

                await device.CreatePortMapAsync(new Mapping(Protocol.Udp, _port, _port, 300, "Fika UDP"));

                _logger.LogInfo("Port Mapping Succeeded");
                portMapped = true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Port Mapping Failed: {ex.Message}");
            }
        }
        else if (FikaPlugin.Instance.Settings.ForceIP.Value != "")
        {
            _externalIp = FikaPlugin.Instance.Settings.ForceIP.Value;
        }
        else
        {
            if (FikaPlugin.Instance.WanIP == null)
            {
                NotificationManagerClass.DisplayMessageNotification("No WAN IP could be found, external players will not be able to join",
                    iconType: EFT.Communications.ENotificationIconType.Alert, textColor: Color.red);
            }

            _externalIp = FikaPlugin.Instance.WanIP.ToString();
        }

        var useNATPunching = !portMapped && FikaPlugin.Instance.Settings.UseNATPunching.Value &&
            (FikaPlugin.Instance.NatPunchServerEnable || FikaPlugin.Instance.Settings.UseFikaNATPunchServer.Value);

        if (useNATPunching)
        {
            _logger.LogInfo("NAT Punching Enabled");

            _netServer.NatPunchModule.UnsyncedEvents = true;
            _netServer.NatPunchModule.Init(this);
            _netServer.Start();

            _cts = new CancellationTokenSource();

            var natPunchServerIP = FikaPlugin.Instance.NatPunchServerIP;
            var natPunchServerPort = FikaPlugin.Instance.NatPunchServerPort;

            if (FikaPlugin.Instance.Settings.UseFikaNATPunchServer.Value)
            {
                natPunchServerIP = FikaPlugin.FikaNATPunchMasterServer;
                natPunchServerPort = FikaPlugin.FikaNATPunchMasterPort;
            }

            var token = $"Server:{FikaBackendUtils.ServerGuid}";
            var natIntroduceTask = Task.Run(() => NatIntroduceTask(natPunchServerIP, natPunchServerPort, token, _cts.Token));
        }
        else
        {
            if (FikaPlugin.Instance.Settings.ForceBindIP.Value != "Disabled")
            {
                if (!IPAddress.TryParse(FikaPlugin.Instance.Settings.ForceBindIP.Value, out var bindAddress))
                {
                    var error = $"{FikaPlugin.Instance.Settings.ForceBindIP.Value} could not be parsed into a valid IP, raid will not start";
                    NotificationManagerClass.DisplayWarningNotification(
                        error,
                        EFT.Communications.ENotificationDurationType.Long);

                    throw new ParseException(error);
                }

                switch (bindAddress.AddressFamily)
                {
                    case AddressFamily.InterNetwork: // IPv4
                        _logger.LogInfo("Hosting on IPv4");
                        _netServer.Start(bindAddress, IPAddress.IPv6Any, _port);
                        break;
                    case AddressFamily.InterNetworkV6: // IPv6
                        _logger.LogInfo("Hosting on IPv4");
                        _netServer.Start(IPAddress.Any, bindAddress, _port);
                        break;
                    default:
                        throw new NotSupportedException($"Unsupported address family: {bindAddress.AddressFamily}");
                }
            }
            else
            {
                _netServer.Start(_port);
            }
        }

        _logger.LogInfo("Started Fika Server");

        NotificationManagerClass.DisplayMessageNotification(string.Format(LocaleUtils.SERVER_STARTED.Localized(), _port),
            EFT.Communications.ENotificationDurationType.Default, EFT.Communications.ENotificationIconType.EntryPoint);

        List<string> ipAddresses = [_externalIp];
        for (var i = 0; i < FikaPlugin.Instance.LocalIPs.Length; i++)
        {
            var ip = FikaPlugin.Instance.LocalIPs[i];
            if (ValidateIP(ip) && !ipAddresses.Contains(ip))
            {
                ipAddresses.Add(ip);
            }
        }

        if (ipAddresses.Count < 1)
        {
            ipAddresses = [_externalIp, ""];
            NotificationManagerClass.DisplayMessageNotification(LocaleUtils.NO_VALID_IP.Localized(),
                iconType: EFT.Communications.ENotificationIconType.Alert);
        }

        SetHostRequest body = new([.. ipAddresses], _port, useNATPunching,
            FikaPlugin.Instance.Settings.UseFikaNATPunchServer.Value, FikaBackendUtils.IsHeadless);
        FikaRequestHandler.UpdateSetHost(body);

        if (!FikaBackendUtils.IsHeadless)
        {
            _raidAdminUIScript = RaidAdminUIScript.Create(this, _netServer);
        }
    }

    public async Task InitializeVOIP()
    {
        var voipHandler = FikaGlobals.VOIPHandler;
        var controller = Singleton<SharedGameSettingsClass>.Instance.Sound.Controller;
        if (voipHandler.MicrophoneChecked && !FikaBackendUtils.IsHeadless)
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
            gameObj.AddComponent<FikaCommsNetwork>();
            Destroy(mirrorCommsNetwork);

            DissonanceComms_Start_Patch.IsReady = true;
            var dissonance = gameObj.GetComponent<DissonanceComms>();
            dissonance.Invoke("Start", 0);
        }
        else if (FikaBackendUtils.IsHeadless)
        {
            await LoadSceneClass.LoadScene(AssetsManagerSingletonClass.Manager,
                SceneResourceKeyAbstractClass.DissonanceSetupScene, UnityEngine.SceneManagement.LoadSceneMode.Additive);

            MirrorIgnoranceCommsNetwork mirrorCommsNetwork;
            do
            {
                mirrorCommsNetwork = FindObjectOfType<MirrorIgnoranceCommsNetwork>();
                await Task.Yield();
            } while (mirrorCommsNetwork == null);

            var gameObj = mirrorCommsNetwork.gameObject;
            gameObj.AddComponent<FikaCommsNetwork>();
            Destroy(mirrorCommsNetwork);

            DissonanceComms_Start_Patch.IsReady = true;
            var dissonance = gameObj.GetComponent<DissonanceComms>();
            dissonance.Invoke("Start", 0);
        }
        else
        {
            controller.VoipDisabledByInitializationFail();
        }

        if (!FikaBackendUtils.IsHeadless)
        {
            do
            {
                await Task.Yield();
            } while (VOIPServer == null && VOIPClient == null);
        }
        else
        {
            do
            {
                await Task.Yield();
            } while (VOIPServer == null);
        }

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

        RegisterPacket<InformationPacket, NetPeer>(OnInformationPacketReceived);
        RegisterPacket<PlayerRegistrationPacket, NetPeer>(OnPlayerRegistrationPacketReceived);
        RegisterPacket<TextMessagePacket, NetPeer>(OnTextMessagePacketReceived);
        RegisterPacket<QuestConditionPacket, NetPeer>(OnQuestConditionPacketReceived);
        RegisterPacket<QuestItemPacket, NetPeer>(OnQuestItemPacketReceived);
        RegisterPacket<QuestDropItemPacket, NetPeer>(OnQuestDropItemPacketReceived);
        RegisterPacket<InteractableInitPacket, NetPeer>(OnInteractableInitPacketReceived);
        // ref: item 018 (teste, fork modded-V4-teste-018) — ver mods/FIKA/backlog/018-container-orfao-dropado-sem-refresh/.
        RegisterPacket<OrphanedContainerSyncPacket, NetPeer>(OnOrphanedContainerSyncPacketReceived);
        RegisterPacket<WorldLootPacket, NetPeer>(OnWorldLootPacketReceived);
        RegisterPacket<ReconnectPacket, NetPeer>(OnReconnectPacketReceived);
        RegisterPacket<BTRInteractionPacket, NetPeer>(OnBTRInteractionPacketReceived);
        RegisterPacket<ResyncInventoryIdPacket, NetPeer>(OnResyncInventoryIdPacketReceived);
        RegisterPacket<SyncTransitControllersPacket, NetPeer>(OnSyncTransitControllersPacketReceived);
        RegisterPacket<TransitInteractPacket, NetPeer>(OnTransitInteractPacketReceived);
        RegisterPacket<BotStatePacket, NetPeer>(OnBotStatePacketReceived);
        RegisterPacket<LoadingProfilePacket, NetPeer>(OnLoadingProfilePacketReceived);
        RegisterPacket<SideEffectPacket, NetPeer>(OnSideEffectPacketReceived);
        RegisterPacket<RequestPacket, NetPeer>(OnRequestPacketReceived);
        RegisterPacket<NetworkSettingsPacket, NetPeer>(OnNetworkSettingsPacketReceived);
        RegisterPacket<InRaidQuestPacket, NetPeer>(OnInraidQuestPacketReceived);
        RegisterPacket<EventControllerInteractPacket, NetPeer>(OnEventControllerInteractPacketReceived);
        RegisterPacket<LoadingScreenPacket, NetPeer>(OnLoadingScreenPacketReceived);
        RegisterPacket<LoadingScreenPlayersPacket, NetPeer>(OnLoadingScreenPlayersPacketReceived);
        RegisterPacket<ClearSnapshotterPacket, NetPeer>(OnClearSnapshotterPacketReceived);
        RegisterPacket<ProceedRequestPacket, NetPeer>(OnProceedRequestPacketReceived);
        RegisterPacket<KnifeHitPacket, NetPeer>(OnKnifeHitPacketReceived);
        RegisterPacket<QuestSyncPacket, NetPeer>(OnQuestSyncPacketReceived);

        RegisterReusable<WorldPacket, NetPeer>(OnWorldPacketReceived);

        RegisterNetReusable<WeaponPacket, NetPeer>(OnWeaponPacketReceived);
        RegisterNetReusable<CommonPlayerPacket, NetPeer>(OnCommonPlayerPacketReceived);
        RegisterNetReusable<GenericPacket, NetPeer>(OnGenericPacketReceived);

        return Task.CompletedTask;
    }

#if DEBUG
    private void AddDebugPackets()
    {
        RegisterPacket<SpawnItemPacket, NetPeer>(OnSpawnItemPacketReceived);
        RegisterPacket<CommandPacket, NetPeer>(OnCommandPacketReceived);
    }
#endif

    public void SendAirdropContainerData(EAirdropType containerType, Item item, int ObjectId)
    {
        _logger.LogInfo($"Sending airdrop details, type: {containerType}, id: {ObjectId}");
        var netId = 0;
        SynchronizableObject containerObject = null;
        var gameWorld = Singleton<GameWorld>.Instance;
        var syncObjects = gameWorld.SynchronizableObjectLogicProcessor.GetSynchronizableObjects();
        foreach (var syncObject in syncObjects)
        {
            if (syncObject.ObjectId == ObjectId)
            {
                var container = syncObject.GetComponentInChildren<LootableContainer>().gameObject.GetComponentInChildren<LootableContainer>();
                if (container != null)
                {
                    netId = container.NetId;
                    containerObject = syncObject;
                    gameWorld.RegisterWorldInteractionObject(container);
                    break;
                }
            }
        }

        if (netId == 0)
        {
            _logger.LogError("SendAirdropContainerData: Could not find NetId!");
        }

        SpawnSyncObjectPacket packet = new()
        {
            ObjectType = SynchronizableObjectType.AirDrop,
            SubPacket = new SpawnSyncObjectSubPackets.SpawnAirdrop()
            {
                ObjectId = ObjectId,
                IsStatic = false,
                Position = new(1000, 1000, 1000),
                Rotation = containerObject != null ? containerObject.transform.rotation : Quaternion.identity,
                AirdropType = containerType,
                AirdropItem = item,
                ContainerId = item.Id,
                NetId = netId
            }
        };

        SendData(ref packet, DeliveryMethod.ReliableOrdered);
    }

    public void SendFlareSuccessEvent(string profileId, bool canSendAirdrop)
    {
        FlareSuccessPacket packet = new(profileId, canSendAirdrop);
        SendData(ref packet, DeliveryMethod.ReliableOrdered);
    }

    public int PopNetId()
    {
        var netId = _currentNetId;
        _currentNetId++;

        return netId;
    }

    public void SetupGameVariables(FikaPlayer fikaPlayer)
    {
        _hostPlayer = fikaPlayer;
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
        _netServer?.PollEvents();

        var networkTime = NetworkTimeSync.NetworkTime;
        for (var i = 0; i < ObservedPlayers.Count; i++)
        {
            ObservedPlayers[i].ManualStateUpdate(networkTime);
        }

        _statisticsCounter += Time.unscaledDeltaTime;
        if (_statisticsCounter > _sendThreshold)
        {
            _statisticsCounter -= _sendThreshold;
            SendStatisticsPacket();
        }

        if (!FikaBackendUtils.IsHeadless && Input.GetKeyDown(FikaPlugin.Instance.Settings.ChatKey.Value.MainKey))
        {
            if (_fikaChat != null)
            {
                _fikaChat.ToggleChat();
            }
        }
    }

    private void SendStatisticsPacket()
    {
        if (_netServer == null)
        {
            return;
        }

        var fps = Mathf.CeilToInt(1f / Time.unscaledDeltaTime);
        StatisticsPacket packet = new(fps);

        SendData(ref packet, DeliveryMethod.Unreliable);
    }

    private void OnDestroy()
    {
        StopNatIntroduceRoutine();
        _cts?.Dispose();
        _cts = null;

        _netServer?.Stop();
        _genericPacket.Clear();

        // ref: item 016 (PA-01-01) — mesmo rastro incondicional do lado cliente.
        if (_pendingInventoryOperations.Count > 0)
        {
            var totalPending = 0;
            foreach (var queue in _pendingInventoryOperations.Values)
            {
                totalPending += queue.Count;
            }
            _logger.LogWarning($"[SERVER] {totalPending} pending inventory operation(s) across {_pendingInventoryOperations.Count} netId(s) never flushed before raid end.");
        }
        _pendingInventoryOperations.Clear();

        PoolUtils.ReleaseAll();
        _inventoryOperationHandlerPool?.Dispose();

        if (_fikaChat != null)
        {
            Destroy(_fikaChat);
        }
        if (_raidAdminUIScript != null)
        {
            Destroy(_raidAdminUIScript);
        }

        BotInventoryOperationHandlerPool.Clear();

        FikaEventDispatcher.DispatchEvent(new FikaNetworkManagerDestroyedEvent(this));
    }

    // ref: item 016 (PA-01-01) — corpo compartilhado entre o caminho ao vivo (OnInventoryPacketReceived,
    // FikaServer.Callbacks.cs) e a drenagem da fila (FlushPendingInventoryOperations). Mesma lógica
    // que existia só em OnInventoryPacketReceived, parametrizada em vez de ler direto do packet.
    private void ProcessInventoryDescriptor(BaseDescriptorClass descriptor, ushort callbackId, int netId, FikaPlayer player, NetPeer peer)
    {
        try
        {
            if (player.InventoryController is Interface18 inventoryController)
            {
                var result = inventoryController.CreateOperationFromDescriptor(descriptor);
#if DEBUG
                if (result.Succeeded)
                {
                    ConsoleScreen.Log($"Received InvOperation: {result.Value.GetType().Name}, Id: {result.Value.Id}");
                }
#endif
                if (result.Failed)
                {
                    _logger.LogError($"ItemControllerExecutePacket::Operation conversion failed: {result.Error}");
                    SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
                        OperationCallbackPacket.FromValue(netId, callbackId, EOperationStatus.Failed, result.Error.ToString()), peer);

                    ResyncInventoryIdPacket resyncPacket = new(player.NetId);
                    SendDataToPeer(ref resyncPacket, DeliveryMethod.ReliableOrdered, peer);
                    return;
                }

                var handler = _inventoryOperationHandlerPool.Get();
                handler.Set(result, callbackId, netId, peer, this);
                SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
                        OperationCallbackPacket.FromValue(netId, callbackId, EOperationStatus.Started), peer);

                // ref: item 016 — não é o InventoryPacket original (já descartado pelo pool se
                // viemos do caminho de replay); recriado a partir da operação já construída,
                // mesmo padrão de InventoryPacket.FromValue usado em outros pontos do mod pra
                // originar um broadcast a partir de uma BaseInventoryOperationClass já criada.
                var replayPacket = InventoryPacket.FromValue(netId, result.Value);
                SendGenericPacket(EGenericSubPacketType.InventoryOperation, replayPacket, true, peer);
                handler.OperationResult.Value.method_1(handler.HandleResultDelegate);
            }
            else
            {
                throw new InvalidTypeException($"Inventory controller was not of type {nameof(Interface18)}!");
            }
        }
        catch (Exception exception)
        {
            _logger.LogError($"ItemControllerExecutePacket::Exception thrown: {exception}");
            SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
                        OperationCallbackPacket.FromValue(netId, callbackId, EOperationStatus.Failed, exception.Message), peer);

            ResyncInventoryIdPacket resyncPacket = new(player.NetId);
            SendDataToPeer(ref resyncPacket, DeliveryMethod.ReliableOrdered, peer);
        }
    }

    // ref: item 016 (PA-01-01) — chamado por OnInventoryPacketReceived (FikaServer.Callbacks.cs)
    // quando _coopHandler.Players ainda não conhece netId. Extrai os dados ANTES do packet
    // (pooled, IPoolSubPacket) voltar pro pool -- nunca guarda o InventoryPacket em si.
    private void QueuePendingInventoryOperation(InventoryPacket packet, NetPeer peer)
    {
        if (!_pendingInventoryOperations.TryGetValue(packet.NetId, out var queue))
        {
            queue = [];
            _pendingInventoryOperations[packet.NetId] = queue;
        }

        // ref: CR-01-01 -- descarta a entrada CHEGANDO (mais nova), não uma das já enfileiradas
        // (mesmo raciocínio do lado cliente: descartar a mais antiga quebraria a sequência
        // causal das operações mais novas que dependem dela).
        if (queue.Count >= MaxPendingInventoryOperationsPerPlayer)
        {
            _droppedPendingInventoryOperationsCount++;
            if (_droppedPendingInventoryOperationsCount == 1 || _droppedPendingInventoryOperationsCount % 50 == 0)
            {
                _logger.LogWarning($"[SERVER] Pending inventory queue for netId {packet.NetId} exceeded {MaxPendingInventoryOperationsPerPlayer} entries -- dropping incoming (#{_droppedPendingInventoryOperationsCount} so far).");
            }

            // ref: item 030 — responder em vez de silêncio: o cliente espera passivamente e, sem
            // isto, ficaria aguardando esta operação para sempre (mesmo padrão de ProcessInventoryDescriptor).
            SendGenericPacketToPeer(EGenericSubPacketType.OperationCallback,
                OperationCallbackPacket.FromValue(packet.NetId, packet.CallbackId, EOperationStatus.Failed,
                    "Host: fila de operações pendentes cheia para este jogador"), peer);
            return;
        }

        queue.Add((packet.CallbackId, packet.Descriptor, peer));
    }

    // ref: item 030 — entradas de um peer que saiu nunca devem ser reaplicadas (não há a quem
    // responder). Antes a fila só era limpa no fim da raid.
    private void DropPendingInventoryOperationsOf(NetPeer peer)
    {
        if (_pendingInventoryOperations.Count == 0)
        {
            return;
        }

        var dropped = 0;
        List<int> emptyNetIds = null;
        foreach (var kvp in _pendingInventoryOperations)
        {
            dropped += kvp.Value.RemoveAll(entry => entry.Peer == peer);
            if (kvp.Value.Count == 0)
            {
                (emptyNetIds ??= []).Add(kvp.Key);
            }
        }

        if (emptyNetIds != null)
        {
            foreach (var netId in emptyNetIds)
            {
                _pendingInventoryOperations.Remove(netId);
            }
        }

        if (dropped > 0)
        {
            _logger.LogWarning($"[SERVER] Descartadas {dropped} operação(ões) pendente(s) do peer desconectado {peer.Port}.");
        }
    }

    // ref: item 016 (PA-01-01) — chamado por CoopHandler.SpawnObservedPlayer logo após
    // Players.Add(netId, ...).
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
        foreach (var (callbackId, descriptor, peer) in queue)
        {
            ProcessInventoryDescriptor(descriptor, callbackId, netId, player, peer);
        }
    }

    public void SendData<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false) where T : INetSerializable
    {
        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.Serializable);

        _packetProcessor.WriteNetSerializable(_dataWriter, ref packet);
        _netServer.SendToAll(_dataWriter.AsReadOnlySpan(), deliveryMethod);
    }

    public void SendGenericPacket(EGenericSubPacketType type, IPoolSubPacket subpacket, bool broadcast = false, NetPeer peerToIgnore = null)
    {
        var packet = _genericPacket;
        packet.Type = type;
        packet.SubPacket = subpacket;
        SendNetReusable(ref packet, DeliveryMethod.ReliableOrdered, broadcast, peerToIgnore);
    }

    public void SendGenericPacketToPeer(EGenericSubPacketType type, IPoolSubPacket subpacket, NetPeer peer)
    {
        var packet = _genericPacket;
        packet.Type = type;
        packet.SubPacket = subpacket;
        SendNetReusableToPeer(ref packet, DeliveryMethod.ReliableOrdered, peer);
    }

    public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable
    {
        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.Serializable);

        _packetProcessor.WriteNetReusable(_dataWriter, ref packet);
        _netServer.SendToAll(_dataWriter.AsReadOnlySpan(), deliveryMethod, peerToIgnore);

        packet.Clear();
    }

    public void SendNetReusableToPeer<T>(ref T packet, DeliveryMethod deliveryMethod, NetPeer peer) where T : INetReusable
    {
        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.Serializable);

        _packetProcessor.WriteNetReusable(_dataWriter, ref packet);
        peer.Send(_dataWriter.AsReadOnlySpan(), deliveryMethod);

        packet.Clear();
    }

    public void SendData<T>(ref T packet, DeliveryMethod deliveryMethod, NetPeer peerToIgnore) where T : INetSerializable
    {
        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.Serializable);

        _packetProcessor.WriteNetSerializable(_dataWriter, ref packet);
        _netServer.SendToAll(_dataWriter.AsReadOnlySpan(), deliveryMethod, peerToIgnore);
    }

    // ref: item 018 (teste) — transmite o estado atual e completo de um container órfão
    // (dropado, sem dono ativo) pra todos os peers exceto quem originou a operação que motivou
    // o envio. Reusa PutItemDescriptor (item 019, exception-safe) e o mesmo serializador de
    // FikaPlayer.cs (EFTItemSerializerClass.SerializeItem + FikaGlobals.SearchControllerSerializer).
    public void BroadcastOrphanedContainerSync(Item rootContainerItem, NetPeer excludePeer)
    {
        var writer = new NetDataWriter();
        var descriptor = EFTItemSerializerClass.SerializeItem(rootContainerItem, FikaGlobals.SearchControllerSerializer);
        writer.PutItemDescriptor(descriptor);
        OrphanedContainerSyncPacket packet = new()
        {
            IsRequest = false,
            RootItemId = rootContainerItem.Id,
            Data = writer.Data
        };
        SendData(ref packet, DeliveryMethod.ReliableOrdered, excludePeer);
    }

    public void SendPlayerState(ref PlayerStateData packet)
    {
        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.PlayerState);
        _dataWriter.Put(NetworkTimeSync.NetworkTime);
        _dataWriter.PutUnmanaged(packet);

        _netServer.SendToAll(_dataWriter.AsReadOnlySpan(), DeliveryMethod.Unreliable);
    }

    public void BatchSendStates(NetDataWriter writer)
    {
        _netServer.SendToAll(writer.AsReadOnlySpan(), DeliveryMethod.Unreliable);
    }

    public void SendDataToPeer<T>(ref T packet, DeliveryMethod deliveryMethod, NetPeer peer) where T : INetSerializable
    {
        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.Serializable);

        _packetProcessor.WriteNetSerializable(_dataWriter, ref packet);
        peer.Send(_dataWriter.AsReadOnlySpan(), deliveryMethod);
    }

    public void SendReusableToAll<T>(T packet, DeliveryMethod deliveryMethod, NetPeer peerToExlude = null) where T : class, IReusable, new()
    {
        _dataWriter.Reset();

        _dataWriter.PutEnum(EPacketType.Serializable);
        _packetProcessor.Write(_dataWriter, packet);
        if (peerToExlude != null)
        {
            _netServer.SendToAll(_dataWriter.AsReadOnlySpan(), deliveryMethod, peerToExlude);
        }
        else
        {
            _netServer.SendToAll(_dataWriter.AsReadOnlySpan(), deliveryMethod);
        }

        packet.Flush();
    }

    public void SendVOIPData(ArraySegment<byte> data, DeliveryMethod deliveryMethod, NetPeer peer = null)
    {
        if (peer == null)
        {
            _logger.LogError("SendVOIPData: peer was null!");
            return;
        }

        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.VOIP);
        _dataWriter.Put(data.AsSpan());
        peer.Send(_dataWriter.AsReadOnlySpan(), deliveryMethod);
    }

    public void SendBTRPacket(ref BTRDataPacketStruct data)
    {
        _dataWriter.Reset();
        _dataWriter.PutEnum(EPacketType.BTR);
        _dataWriter.PutUnmanaged(data);

        _netServer.SendToAll(_dataWriter.AsReadOnlySpan(), DeliveryMethod.Unreliable);
    }

    public void SendStashes()
    {
        if (Singleton<GameWorld>.Instantiated)
        {
            StashesPacket stashesPacket = new();
            var gameWorld = Singleton<GameWorld>.Instance;

            if (gameWorld.BtrController != null)
            {
                stashesPacket.HasBTR = true;
                var length = gameWorld.BtrController.TransferItemsController.List_0.Count;
                stashesPacket.BTRStashes = new StashItemClass[length];
                for (var i = 0; i < length; i++)
                {
                    stashesPacket.BTRStashes[i] = gameWorld.BtrController.TransferItemsController.List_0[i];
                }
            }

            if (gameWorld.TransitController != null)
            {
                stashesPacket.HasTransit = true;
                var length = gameWorld.TransitController.TransferItemsController.List_0.Count;
                stashesPacket.TransitStashes = new StashItemClass[length];
                for (var i = 0; i < length; i++)
                {
                    stashesPacket.TransitStashes[i] = gameWorld.TransitController.TransferItemsController.List_0[i];
                }
            }

            SendData(ref stashesPacket, DeliveryMethod.ReliableOrdered, true);
        }
    }

    public void OnPeerConnected(NetPeer peer)
    {
        NotificationManagerClass.DisplayMessageNotification(string.Format(LocaleUtils.PEER_CONNECTED.Localized(), peer.Port),
            iconType: EFT.Communications.ENotificationIconType.Friend);
        _logger.LogInfo($"Connection established with {peer.Address}:{peer.Port}, id: {peer.Id}");

        HasHadPeer = true;
        PlayerAmount++;

        FikaEventDispatcher.DispatchEvent(new PeerConnectedEvent(peer, this));

        SendGenericPacket(EGenericSubPacketType.UpdateBackendData,
            UpdateBackendData.FromValue(PlayerAmount), true);

        var loadingPacket = LoadingScreenUI.Instance.GetPlayersPacket();
        SendDataToPeer(ref loadingPacket, DeliveryMethod.ReliableUnordered, peer);

        // force update
        var updatePackets = LoadingScreenUI.Instance.GetLatestStates();
        for (var i = 0; i < updatePackets.Length; i++)
        {
            var updatePacket = updatePackets[i];
            SendDataToPeer(ref updatePacket, DeliveryMethod.ReliableUnordered, peer);
        }
    }

    public void OnNetworkError(IPEndPoint endPoint, SocketError socketErrorCode)
    {
        _logger.LogError("[SERVER] error " + socketErrorCode);
    }

    public void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType)
    {
        if (messageType == UnconnectedMessageType.Broadcast)
        {
            _logger.LogInfo("[SERVER] Received discovery request. Send discovery response");
            NetDataWriter resp = new();
            resp.Put(1);
            _netServer.SendUnconnectedMessage(resp.AsReadOnlySpan(), remoteEndPoint);

            return;
        }

        if (reader.TryGetString(out var data))
        {
            NetDataWriter resp = new();
            var guid = FikaBackendUtils.ServerGuid.ToString();
            if (data == guid)
            {
                // ref: item 010 (portado do modded-V2-instavel) — antes, uma raid já iniciada
                // respondia "fika.inprogress" pra qualquer ping que não fosse reconexão, e
                // FikaPingingClient (:309) nunca adiciona esse peer a `_candidates` nesse caso —
                // ou seja, o pinger do invasor nunca chegava nem a TENTAR conectar, bem antes de
                // OnConnectionRequest entrar em jogo. Confirmado que `InProgress` (o único efeito
                // desse branch) não é lido em nenhum outro lugar do mod — responder sempre
                // "fika.hello" não regride nada, só libera o pinger do invasor pra seguir adiante.
                _ = reader.GetBool(); // consome o flag `reconnect` do payload (mantém o protocolo)
                resp.Put("fika.hello");
                _netServer.SendUnconnectedMessage(resp.AsReadOnlySpan(), remoteEndPoint);
            }
            else
            {
                _logger.LogError($"PingingRequest::Data was not as expected: {data}");
                resp.Put("fika.reject");
                _netServer.SendUnconnectedMessage(resp.AsReadOnlySpan(), remoteEndPoint);
            }
        }
        else
        {
            _logger.LogError("PingingRequest: Could not parse string");
        }
    }

    public void OnNetworkLatencyUpdate(NetPeer peer, int latency)
    {

    }

    public void OnConnectionRequest(ConnectionRequest request)
    {
        if (_coopHandler != null && _coopHandler.LocalGameInstance != null && Singleton<IFikaGame>.Instance.GameController.RaidStarted)
        {
            // ref: item 010 (portado do modded-V2-instavel) — antes, só "fika.reconnect"
            // (jogador que já estava na raid, caindo e voltando) era aceito aqui; qualquer
            // conexão nova era rejeitada com "Raid already started". Pra permitir invasão de
            // raids em andamento, "fika.core" (a mesma chave usada no caminho normal, abaixo,
            // quando a raid ainda não começou) também passa a ser aceito aqui.
            var key = request.Data.GetString();
            if (key == "fika.reconnect" || key == "fika.core")
            {
                request.Accept();
                return;
            }
            _dataWriter.Reset();
            _dataWriter.Put("Raid already started");
            request.Reject(_dataWriter);

            return;
        }

        request.AcceptIfKey("fika.core");
    }

    public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
    {
        _logger.LogInfo($"Peer disconnected {peer.Port}, info: {disconnectInfo.Reason}");
        DropPendingInventoryOperationsOf(peer);
        if (disconnectInfo.Reason != DisconnectReason.RemoteConnectionClose)
        {
            NotificationManagerClass.DisplayMessageNotification(string.Format(LocaleUtils.PEER_DISCONNECTED.Localized(), [peer.Port, disconnectInfo.Reason]),
                    iconType: EFT.Communications.ENotificationIconType.Alert);
        }

        if (peer.Tag is string nickname)
        {
            var disconnectPacket = ClientDisconnected.FromValue(nickname);
            disconnectPacket.Execute();
            SendGenericPacket(EGenericSubPacketType.ClientDisconnected,
                disconnectPacket, true, peer);
        }

        PlayerAmount--;
        SendGenericPacket(EGenericSubPacketType.UpdateBackendData,
            UpdateBackendData.FromValue(PlayerAmount), true);

        if (_netServer.ConnectedPeersCount == 0)
        {
            TimeSinceLastPeerDisconnected = DateTime.Now;
        }

        if (FikaBackendUtils.IsHeadless)
        {
            if (_netServer.ConnectedPeersCount == 0)
            {
                // ref: item 027 do backlog — antes, esta decisão usava disconnectInfo.Reason
                // (RemoteConnectionClose = encerra na hora, qualquer outro motivo = espera 5min).
                // Problema: fechar o jogo sem extrair TAMBÉM produz RemoteConnectionClose (a Unity
                // roda OnDestroy -> FikaClient._netClient.Stop() -> manda um pacote educado de
                // desconexão antes do processo morrer), então caía sempre no caminho imediato — a
                // janela de espera só protegia o caso raro (queda de energia/crash real).
                //
                // Agora usa um sinal de aplicação que só fica "limpo" quando alguém extrai de
                // verdade: ClientExtract.Execute remove o jogador de _coopHandler.HumanPlayers e
                // adiciona em _coopHandler.ExtractedPlayers, ANTES do peer desconectar de fato.
                // Fechar sem extrair nunca passa por esse caminho — o jogador fica "fantasma" em
                // HumanPlayers até algo mais encerrar a raid.
                //
                // ref: PA-01-01 (review técnica 01) — checar só HumanPlayers.Count == 0 não bastava:
                // essa lista também fica vazia ANTES de qualquer jogador terminar de carregar na
                // raid (janela assíncrona entre conectar e ser registrado, mesmo padrão do item
                // 016). Por isso também exigimos ExtractedPlayers.Count > 0 — prova positiva de que
                // pelo menos uma extração real já aconteceu, não só "a lista está vazia por
                // qualquer motivo". Direção segura: qualquer ambiguidade concede a janela de espera
                // (pior caso: espera 5min à toa); só pula a janela quando temos prova de que todo
                // mundo que chegou a entrar na raid já extraiu de verdade.
                var everyoneExtracted = _coopHandler != null
                    && _coopHandler.ExtractedPlayers.Count > 0
                    && _coopHandler.HumanPlayers.Count == 0;
                if (!everyoneExtracted)
                {
                    _ = Task.Run(WaitBeforeStopping);
                }
                else
                {
                    DisconnectHeadless();
                }
            }
        }

        FikaEventDispatcher.DispatchEvent(new PeerDisconnectedEvent(peer, this));
    }

    private async Task WaitBeforeStopping()
    {
        var minutes = 0;
        while (minutes < 5)
        {
            await Task.Delay(TimeSpan.FromMinutes(1));
            minutes++;
            _logger.LogInfo($"Waited {minutes} minutes for reconnect...");
        }

        if (_netServer.ConnectedPeersCount == 0)
        {
            _logger.LogInfo("No reconnect was made, stopping session");
            AsyncWorker.RunInMainTread(DisconnectHeadless);
        }
    }

    private void DisconnectHeadless()
    {
        if (!Singleton<IFikaGame>.Instantiated)
        {
            _logger.LogError("Headless is trying to disconnect when there is no FikaGame started, stopping client...");
            Application.Quit();
            return;
        }

        Singleton<IFikaGame>.Instance.Stop(null, ExitStatus.Survived, "");
    }

    // ref: AUD-01-02 (docs/relatorio-auditoria-codigo-01.md) + AP-11 (docs/technical/spt-antipatterns.md) —
    // espelho de FikaClient.TryReadAllPackets (ver comentário lá). catch (Exception), não só
    // ParseException: fecha tanto hash desconhecido quanto Deserialize malformado de terceiro.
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
                _logger.LogWarning($"[SERVER] Dropping malformed/unknown packet (#{_unknownPacketCount} so far): {ex.Message}");
            }
        }
    }

    public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channelNumber, DeliveryMethod deliveryMethod)
    {
        // check for broadcast
        if (reader.GetByte() == 1)
        {
            // we're skipping the broadcast byte as clients do not care about it
            _netServer.SendToAll(reader.GetRemainingBytesSpan(), deliveryMethod, peer);
        }

        switch (reader.GetEnum<EPacketType>())
        {
            case EPacketType.Serializable:
                TryReadAllPackets(reader, peer);
                break;
            case EPacketType.PlayerState:
                var remoteTime = reader.GetDouble();
                var localTime = NetworkTimeSync.NetworkTime;
                var snapshot = reader.GetUnmanaged<PlayerStateData>();
                if (_coopHandler.Players.TryGetValue(snapshot.NetId, out var player))
                {
                    var header = new PlayerStateSnapshot(in snapshot, remoteTime, localTime);
                    player.Snapshotter.AddSnapshot(in header);
                }
                break;
            case EPacketType.VOIP:
                if (VOIPServer != null)
                {
                    VOIPServer.NetworkReceivedPacket(new(new RemotePeer(peer)),
                        reader.GetRemainingBytesSegment());
                }
                break;
        }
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
        _logger.LogInfo("..:: Fika Server Session Statistics ::..");
        _logger.LogInfo($"Sent packets: {_netServer.Statistics.PacketsSent}");
        _logger.LogInfo($"Sent data: {FikaGlobals.FormatFileSize(_netServer.Statistics.BytesSent)}");
        _logger.LogInfo($"Received packets: {_netServer.Statistics.PacketsReceived}");
        _logger.LogInfo($"Received data: {FikaGlobals.FormatFileSize(_netServer.Statistics.BytesReceived)}");
        _logger.LogInfo($"Packet loss: {_netServer.Statistics.PacketLossPercent}%");
        _logger.LogInfo($"Time in raid: {_startTime - DateTime.Now:hh\\h\\ mm\\m\\ ss\\s}");
    }

    public void ToggleAdminUI()
    {
        if (_raidAdminUIScript != null)
        {
            _raidAdminUIScript.Toggle();
        }
    }

    // NAT Punching
    public void OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token)
    {
        // Do nothing
    }

    public void OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token)
    {
        /*_logger.LogInfo($"Received NAT introduction from master server for [{targetEndPoint}]: {token}");
        var message = token.Split(":")[1];
        if (!Guid.TryParse(message, out var id))
        {
            Console.WriteLine($"Could not parse token: {message}");
        }

        if (id != FikaBackendUtils.ServerGuid)
        {
            Console.WriteLine($"Incorrect GUID: {id}");
        }

        _logger.LogInfo($"Received endpoint {targetEndPoint} from the NAT punching server.");*/

        // todo: proper connect
        //_netServer.Connect(targetEndPoint, id.ToString());
    }

    public NetPeer GetPeerById(int id)
    {
        return (NetPeer)_netServer.GetPeerById(id);
    }

    public void StopNatIntroduceRoutine()
    {
        _cts?.Cancel();
    }

    private async Task NatIntroduceTask(string natPunchServerIP, int natPunchServerPort, string token, CancellationToken ct = default)
    {
        _logger.LogInfo("Send NAT Introduce Request task started.");

        while (!ct.IsCancellationRequested)
        {
            _netServer.NatPunchModule.SendNatIntroduceRequest(natPunchServerIP, natPunchServerPort, token);

            await Task.Delay(TimeSpan.FromSeconds(15));
        }

        _logger.LogInfo("Send NAT Introduce Request task stopped.");
    }

    /// <summary>
    /// Gets a pooled handler
    /// </summary>
    /// <returns>A pooled handler</returns>
    public InventoryOperationHandler GetHandler()
    {
        return _inventoryOperationHandlerPool.Get();
    }

    /// <summary>
    /// Returns a pooled handler
    /// </summary>
    /// <param name="handler">The handler to return</param>
    public void ReturnHandler(InventoryOperationHandler handler)
    {
        _inventoryOperationHandlerPool.ReturnHandler(handler);
    }
}
