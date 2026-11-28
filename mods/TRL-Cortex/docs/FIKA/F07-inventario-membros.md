# Inventário — FIKA F07

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **25** · Linhas: **5607**
- Tipos: **27**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs` | 929 | FikaClient | | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | 694 | FikaClient | | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs` | 401 | FikaPingingClient | | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs` | 890 | FikaServer | | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs` | 1100 | FikaServer | | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs` | 227 | IFikaNetworkManager, ESendRate | | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs` | 287 | NetManagerUtils | | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs` | 183 | NetworkUtils, EPacketType | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs` | 96 | ArraySegmentPooling | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs` | 132 | BasePacketPoolManager<TEnum, TType> | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ClientInventoryOperationHandlerPool.cs` | 14 | ClientInventoryOperationHandlerPool | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/CommonSubPacketPoolManager.cs` | 40 | CommonSubPacketPoolManager | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/FirearmSubPacketPoolManager.cs` | 52 | FirearmSubPacketPoolManager | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs` | 40 | GenericSubPacketPoolManager | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/HostInventoryOperationHandlerPool.cs` | 14 | HostInventoryOperationHandlerPool | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/InventoryOperationHandlerPool.cs` | 13 | InventoryOperationHandlerPool | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs` | 78 | PacketPool<T> | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PoolUtils.cs` | 27 | PoolUtils | | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs` | 55 | WriterPoolManager | | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs` | 56 | AdaptiveJitterBuffer | | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/Bufferstate.cs` | 11 | EBufferState | | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/ISnapshot.cs` | 12 | ISnapshot | | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/NetworkTimeSync.cs` | 21 | NetworkTimeSync | | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs` | 176 | PlayerSnapshotter<T> | | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs` | 59 | TimeSyncEMA | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:32` | class | `FikaClient` | public sealed partial |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:46` | class | `FikaClient` | public sealed partial | MonoBehaviour, INetEventListener, IFikaNetworkManager | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:20` | class | `FikaPingingClient` | public | INetEventListener, INatPunchListener, IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:35` | class | `FikaServer` | public sealed partial |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:54` | class | `FikaServer` | public sealed partial | MonoBehaviour, INetEventListener, INatPunchListener, GInterface279, IFikaNetworkManager | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs:17` | interface | `IFikaNetworkManager` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs:212` | enum | `ESendRate` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:19` | class | `NetManagerUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:8` | class | `NetworkUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:164` | enum | `EPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:11` | class | `ArraySegmentPooling` | internal static |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:15` | class | `BasePacketPoolManager<TEnum, TType>` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ClientInventoryOperationHandlerPool.cs:6` | class | `ClientInventoryOperationHandlerPool` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/CommonSubPacketPoolManager.cs:7` | class | `CommonSubPacketPoolManager` | internal sealed | BasePacketPoolManager<ECommonSubPacketType, IPoolSubPacket> | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/FirearmSubPacketPoolManager.cs:7` | class | `FirearmSubPacketPoolManager` | internal sealed | BasePacketPoolManager<EFirearmSubPacketType, IPoolSubPacket> | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs:7` | class | `GenericSubPacketPoolManager` | internal sealed | BasePacketPoolManager<EGenericSubPacketType, IPoolSubPacket> | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/HostInventoryOperationHandlerPool.cs:6` | class | `HostInventoryOperationHandlerPool` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/InventoryOperationHandlerPool.cs:5` | class | `InventoryOperationHandlerPool` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:14` | class | `PacketPool<T>` | public | IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PoolUtils.cs:6` | class | `PoolUtils` | internal static |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs:11` | class | `WriterPoolManager` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs:13` | struct | `AdaptiveJitterBuffer` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/Bufferstate.cs:3` | enum | `EBufferState` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/ISnapshot.cs:6` | interface | `ISnapshot` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/NetworkTimeSync.cs:8` | class | `NetworkTimeSync` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:17` | class | `PlayerSnapshotter<T>` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs:7` | struct | `TimeSyncEMA` | public |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:34` | `FikaClient` | método | `OnProceedResponsePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:39` | `FikaClient` | método | `OnClearSnapshotterPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:51` | `FikaClient` | método | `OnSyncEventPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:72` | `FikaClient` | método | `OnLoadingScreenPlayersPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:83` | `FikaClient` | método | `OnLoadingScreenPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:91` | `FikaClient` | método | `OnStashesPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:148` | `FikaClient` | método | `OnSyncTrapsPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:162` | `FikaClient` | método | `OnEventControllerInteractPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:174` | `FikaClient` | método | `OnEventControllerEventPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:217` | `FikaClient` | método | `OnInraidQuestPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:228` | `FikaClient` | método | `OnCharacterSyncPacketReceived` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:255` | `FikaClient` | método | `OnRequestPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:260` | `FikaClient` | método | `OnWorldPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:307` | `FikaClient` | método | `OnSideEffectPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:335` | `FikaClient` | método | `OnLoadingProfilePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:349` | `FikaClient` | método | `OnPingPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:357` | `FikaClient` | método | `OnBotStatePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:423` | `FikaClient` | método | `OnTransitEventPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:452` | `FikaClient` | método | `OnSyncTransitControllersPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:464` | `FikaClient` | método | `OnSpawnItemPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:472` | `FikaClient` | método | `OnNetworkSettingsPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:491` | `FikaClient` | método | `OnResyncInventoryIdPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:515` | `FikaClient` | método | `OnBufferZonePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:541` | `FikaClient` | método | `OnFlareSuccessPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:553` | `FikaClient` | método | `OnBTRInteractionPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:576` | `FikaClient` | método | `OnSpawnSyncObjectPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:581` | `FikaClient` | método | `OnReconnectPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:730` | `FikaClient` | método | `OnWorldLootPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:749` | `FikaClient` | método | `OnStatisticsPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:754` | `FikaClient` | método | `OnInteractableInitPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:771` | `FikaClient` | método | `OnQuestDropItemPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:787` | `FikaClient` | método | `OnQuestItemPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:803` | `FikaClient` | método | `OnQuestConditionPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:819` | `FikaClient` | método | `OnTextMessagePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:830` | `FikaClient` | método | `OnOperationCallbackPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:838` | `FikaClient` | método | `OnGenericPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:853` | `FikaClient` | método | `OnInformationPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:877` | `FikaClient` | método | `OnCommonPlayerPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:885` | `FikaClient` | método | `OnInventoryPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:893` | `FikaClient` | método | `OnWeaponPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:901` | `FikaClient` | método | `OnHalloweenEventPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:924` | `FikaClient` | método | `OnMessagePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:48` | `FikaClient` | campo | `MyPlayer` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:49` | `FikaClient` | campo | `Ping` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:50` | `FikaClient` | campo | `ServerFPS` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:51` | `FikaClient` | campo | `ReadyClients` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:52` | `FikaClient` | campo | `HostReady` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:53` | `FikaClient` | campo | `HostLoaded` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:54` | `FikaClient` | campo | `HostReceivedLocation` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:55` | `FikaClient` | campo | `ReconnectDone` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:56` | `FikaClient` | propriedade | `ServerConnection` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:100` | `FikaClient` | propriedade | `StrictInventorySync` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:109` | `FikaClient` | propriedade | `VOIPClient` | internal | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:111` | `FikaClient` | propriedade | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:112` | `FikaClient` | propriedade | `FikaClientWorld` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:113` | `FikaClient` | propriedade | `RaidSide` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:114` | `FikaClient` | propriedade | `AllowVOIP` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:115` | `FikaClient` | propriedade | `ObservedPlayers` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:116` | `FikaClient` | propriedade | `PlayerAmount` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:118` | `FikaClient` | campo | `_packetProcessor` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:119` | `FikaClient` | campo | `_sendRate` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:120` | `FikaClient` | campo | `_netClient` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:121` | `FikaClient` | campo | `_coopHandler` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:122` | `FikaClient` | campo | `_logger` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:123` | `FikaClient` | campo | `_dataWriter` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:124` | `FikaClient` | campo | `_fikaChat` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:125` | `FikaClient` | campo | `_myProfileId` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:126` | `FikaClient` | campo | `_inventoryOperations` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:127` | `FikaClient` | campo | `_missingIds` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:128` | `FikaClient` | campo | `_genericPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:129` | `FikaClient` | campo | `_startTime` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:130` | `FikaClient` | campo | `_handleInventoryOperationCallback` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:132` | `FikaClient` | método | `Init` | public async | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:200` | `FikaClient` | método | `InitializeVOIP` | public async | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:239` | `FikaClient` | método | `RegisterPacketsAndTypes` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:293` | `FikaClient` | método | `AddDebugPackets` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:299` | `FikaClient` | método | `SetupGameVariables` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:304` | `FikaClient` | método | `CreateFikaChat` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:312` | `FikaClient` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:336` | `FikaClient` | método | `HandleInventoryOperations` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:350` | `FikaClient` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:365` | `FikaClient` | método | `SendData` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:379` | `FikaClient` | método | `SendPlayerState` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:390` | `FikaClient` | método | `SendGenericPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:398` | `FikaClient` | método | `SendNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:410` | `FikaClient` | método | `SendDataToPeer` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:420` | `FikaClient` | método | `SendVOIPData` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:443` | `FikaClient` | método | `SendReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:459` | `FikaClient` | método | `OnPeerConnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:489` | `FikaClient` | método | `OnNetworkError` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:494` | `FikaClient` | método | `OnNetworkReceive` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:532` | `FikaClient` | método | `OnNetworkReceiveUnconnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:541` | `FikaClient` | método | `OnNetworkLatencyUpdate` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:548` | `FikaClient` | método | `OnConnectionRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:553` | `FikaClient` | método | `OnPeerDisconnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:579` | `FikaClient` | método | `RegisterPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:584` | `FikaClient` | método | `RegisterPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:589` | `FikaClient` | método | `RegisterReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:594` | `FikaClient` | método | `RegisterReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:599` | `FikaClient` | método | `RegisterNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:604` | `FikaClient` | método | `RegisterNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:609` | `FikaClient` | método | `RegisterCustomType` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:614` | `FikaClient` | método | `UnregisterPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:622` | `FikaClient` | método | `UnregisterNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:630` | `FikaClient` | método | `PrintStatistics` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:641` | `FikaClient` | método | `GetPeerById` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:646` | `FikaClient` | método | `HandleInventoryPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:687` | `FikaClient` | método | `HandleResult` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:25` | `FikaPingingClient` | campo | `NetClient` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:30` | `FikaPingingClient` | campo | `Received` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:35` | `FikaPingingClient` | campo | `Rejected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:40` | `FikaPingingClient` | campo | `InProgress` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:42` | `FikaPingingClient` | campo | `_logger` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:43` | `FikaPingingClient` | campo | `_endPoints` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:44` | `FikaPingingClient` | campo | `_writer` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:45` | `FikaPingingClient` | campo | `_candidates` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:46` | `FikaPingingClient` | campo | `_firstResponseTime` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:47` | `FikaPingingClient` | campo | `_hasResponse` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:48` | `FikaPingingClient` | campo | `_cts` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:49` | `FikaPingingClient` | campo | `_receivedNatPunchIntroduction` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:50` | `FikaPingingClient` | campo | `_responseWaitSeconds` | private const | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:52` | `FikaPingingClient` | construtor | `FikaPingingClient` |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:63` | `FikaPingingClient` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:132` | `FikaPingingClient` | método | `NatIntroduceTask` | private async | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:146` | `FikaPingingClient` | método | `AttemptToPingHost` | public async | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:182` | `FikaPingingClient` | método | `RemoveEndpointIfExists` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:201` | `FikaPingingClient` | método | `PingEndPoint` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:229` | `FikaPingingClient` | método | `CommitEndpoint` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:237` | `FikaPingingClient` | método | `SelectBestCandidate` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:256` | `FikaPingingClient` | método | `OnConnectionRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:262` | `FikaPingingClient` | método | `OnNetworkError` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:268` | `FikaPingingClient` | método | `OnNetworkLatencyUpdate` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:274` | `FikaPingingClient` | método | `OnNetworkReceive` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:285` | `FikaPingingClient` | método | `OnNetworkReceiveUnconnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:326` | `FikaPingingClient` | método | `IsPrivate` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:353` | `FikaPingingClient` | método | `OnPeerConnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:359` | `FikaPingingClient` | método | `OnPeerDisconnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:365` | `FikaPingingClient` | método | `OnNatIntroductionRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:371` | `FikaPingingClient` | método | `OnNatIntroductionSuccess` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:384` | `FikaPingingClient` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:37` | `FikaServer` | método | `OnQuestSyncPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:54` | `FikaServer` | método | `OnKnifeHitPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:121` | `FikaServer` | método | `OnProceedRequestPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:162` | `FikaServer` | método | `TryFindItemForProceedPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:184` | `FikaServer` | método | `OnClearSnapshotterPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:196` | `FikaServer` | método | `OnLoadingScreenPlayersPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:210` | `FikaServer` | método | `OnLoadingScreenPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:221` | `FikaServer` | método | `OnCommandPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:242` | `FikaServer` | método | `OnSpawnItemPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:253` | `FikaServer` | método | `OnEventControllerInteractPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:268` | `FikaServer` | método | `OnInraidQuestPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:279` | `FikaServer` | método | `OnNetworkSettingsPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:300` | `FikaServer` | método | `OnWorldPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:314` | `FikaServer` | método | `OnRequestPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:325` | `FikaServer` | método | `OnSideEffectPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:357` | `FikaServer` | método | `OnLoadingProfilePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:386` | `FikaServer` | método | `OnPingPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:394` | `FikaServer` | método | `OnBotStatePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:415` | `FikaServer` | método | `OnTransitInteractPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:427` | `FikaServer` | método | `OnSyncTransitControllersPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:439` | `FikaServer` | método | `OnBTRInteractionPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:459` | `FikaServer` | método | `OnResyncInventoryIdPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:473` | `FikaServer` | método | `OnReconnectPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:682` | `FikaServer` | método | `OnWorldLootPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:696` | `FikaServer` | método | `OnInteractableInitPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:716` | `FikaServer` | método | `OnQuestDropItemPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:732` | `FikaServer` | método | `OnQuestItemPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:748` | `FikaServer` | método | `OnQuestConditionPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:764` | `FikaServer` | método | `OnTextMessagePacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:775` | `FikaServer` | método | `OnGenericPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:785` | `FikaServer` | método | `OnInformationPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:822` | `FikaServer` | método | `OnCommonPlayerPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:830` | `FikaServer` | método | `OnInventoryPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:883` | `FikaServer` | método | `OnWeaponPacketReceived` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:56` | `FikaServer` | campo | `ReadyClients` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:57` | `FikaServer` | campo | `TimeSinceLastPeerDisconnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:58` | `FikaServer` | campo | `HasHadPeer` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:59` | `FikaServer` | campo | `RaidInitialized` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:60` | `FikaServer` | campo | `HostReady` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:61` | `FikaServer` | campo | `LocationReceived` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:62` | `FikaServer` | propriedade | `FikaHostWorld` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:111` | `FikaServer` | propriedade | `StrictInventorySync` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:115` | `FikaServer` | propriedade | `MaxMTU` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:117` | `FikaServer` | propriedade | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:118` | `FikaServer` | propriedade | `RaidSide` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:119` | `FikaServer` | propriedade | `AllowVOIP` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:120` | `FikaServer` | propriedade | `ObservedPlayers` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:121` | `FikaServer` | propriedade | `PlayerAmount` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:123` | `FikaServer` | campo | `_sendRate` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:124` | `FikaServer` | campo | `_packetProcessor` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:125` | `FikaServer` | campo | `_hostPlayer` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:126` | `FikaServer` | campo | `_externalIp` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:127` | `FikaServer` | campo | `_netServer` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:128` | `FikaServer` | campo | `_gameStartTime` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:129` | `FikaServer` | campo | `_dataWriter` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:130` | `FikaServer` | campo | `_port` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:131` | `FikaServer` | campo | `_coopHandler` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:132` | `FikaServer` | campo | `_logger` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:133` | `FikaServer` | campo | `_currentNetId` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:134` | `FikaServer` | campo | `_fikaChat` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:135` | `FikaServer` | campo | `_raidAdminUIScript` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:136` | `FikaServer` | campo | `_cts` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:137` | `FikaServer` | campo | `_statisticsCounter` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:138` | `FikaServer` | campo | `_sendThreshold` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:139` | `FikaServer` | campo | `_visualProfiles` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:140` | `FikaServer` | campo | `_cachedConnections` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:141` | `FikaServer` | campo | `_genericPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:142` | `FikaServer` | campo | `_startTime` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:143` | `FikaServer` | campo | `_inventoryOperationHandlerPool` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:145` | `FikaServer` | propriedade | `VOIPServer` | internal | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:146` | `FikaServer` | propriedade | `VOIPClient` | internal | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:148` | `FikaServer` | método | `Init` | public async | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:351` | `FikaServer` | método | `InitializeVOIP` | public async | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:420` | `FikaServer` | método | `RegisterPacketsAndTypes` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:466` | `FikaServer` | método | `AddDebugPackets` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:473` | `FikaServer` | método | `SendAirdropContainerData` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:519` | `FikaServer` | método | `SendFlareSuccessEvent` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:525` | `FikaServer` | método | `PopNetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:533` | `FikaServer` | método | `SetupGameVariables` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:538` | `FikaServer` | método | `CreateFikaChat` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:546` | `FikaServer` | método | `Update` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:572` | `FikaServer` | método | `SendStatisticsPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:585` | `FikaServer` | método | `OnDestroy` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:606` | `FikaServer` | método | `SendData` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:615` | `FikaServer` | método | `SendGenericPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:623` | `FikaServer` | método | `SendGenericPacketToPeer` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:631` | `FikaServer` | método | `SendNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:642` | `FikaServer` | método | `SendNetReusableToPeer` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:653` | `FikaServer` | método | `SendData` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:662` | `FikaServer` | método | `SendPlayerState` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:672` | `FikaServer` | método | `BatchSendStates` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:677` | `FikaServer` | método | `SendDataToPeer` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:686` | `FikaServer` | método | `SendReusableToAll` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:704` | `FikaServer` | método | `SendVOIPData` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:718` | `FikaServer` | método | `SendBTRPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:727` | `FikaServer` | método | `SendStashes` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:760` | `FikaServer` | método | `OnPeerConnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:786` | `FikaServer` | método | `OnNetworkError` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:791` | `FikaServer` | método | `OnNetworkReceiveUnconnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:832` | `FikaServer` | método | `OnNetworkLatencyUpdate` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:837` | `FikaServer` | método | `OnConnectionRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:856` | `FikaServer` | método | `OnPeerDisconnected` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:900` | `FikaServer` | método | `WaitBeforeStopping` | private async | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:917` | `FikaServer` | método | `DisconnectHeadless` | private | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:929` | `FikaServer` | método | `OnNetworkReceive` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:963` | `FikaServer` | método | `RegisterPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:968` | `FikaServer` | método | `RegisterPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:973` | `FikaServer` | método | `RegisterReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:978` | `FikaServer` | método | `RegisterReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:983` | `FikaServer` | método | `RegisterNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:988` | `FikaServer` | método | `RegisterNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:993` | `FikaServer` | método | `RegisterCustomType` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:998` | `FikaServer` | método | `UnregisterPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1006` | `FikaServer` | método | `UnregisterNetReusable` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1014` | `FikaServer` | método | `PrintStatistics` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1025` | `FikaServer` | método | `ToggleAdminUI` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1034` | `FikaServer` | método | `OnNatIntroductionRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1039` | `FikaServer` | método | `OnNatIntroductionSuccess` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1059` | `FikaServer` | método | `GetPeerById` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1064` | `FikaServer` | método | `StopNatIntroduceRoutine` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1069` | `FikaServer` | método | `NatIntroduceTask` | private async | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1087` | `FikaServer` | método | `GetHandler` | public | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:1096` | `FikaServer` | método | `ReturnHandler` | public | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs:200` | `IFikaNetworkManager` | método | `PrintStatistics` | internal | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs:207` | `IFikaNetworkManager` | método | `GetPeerById` | public | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:21` | `NetManagerUtils` | campo | `FikaGameObject` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:23` | `NetManagerUtils` | campo | `_logger` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:24` | `NetManagerUtils` | campo | `_pingTokenSource` | private static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:26` | `NetManagerUtils` | método | `CreateFikaGameObject` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:33` | `NetManagerUtils` | método | `CreateNetManager` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:61` | `NetManagerUtils` | método | `CreateLoadingScreenUI` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:77` | `NetManagerUtils` | método | `DisableLoadingScreenUI` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:89` | `NetManagerUtils` | método | `DestroyLoadingScreenUI` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:98` | `NetManagerUtils` | método | `CreatePingingClient` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:111` | `NetManagerUtils` | método | `DestroyNetManager` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:187` | `NetManagerUtils` | método | `InitNetManager` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:215` | `NetManagerUtils` | método | `SetupGameVariables` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:222` | `NetManagerUtils` | método | `StartPinger` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:231` | `NetManagerUtils` | método | `StopPinger` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:239` | `NetManagerUtils` | método | `PingBackend` | private static async | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:257` | `NetManagerUtils` | método | `CreateCoopHandler` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:10` | `NetworkUtils` | propriedade | `EventDataReader` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:11` | `NetworkUtils` | propriedade | `EventDataWriter` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:13` | `NetworkUtils` | método | `ResetReaderAndWriter` | internal static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:24` | `NetworkUtils` | método | `CompressBytes` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:38` | `NetworkUtils` | método | `DecompressBytes` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:50` | `NetworkUtils` | método | `FormatMongoId` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:79` | `NetworkUtils` | método | `ValidateIP` | public static | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:155` | `NetworkUtils` | método | `ResolveRemoteAddress` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:22` | `ArraySegmentPooling` | método | `Get` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:35` | `ArraySegmentPooling` | método | `Get` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:49` | `ArraySegmentPooling` | método | `Get` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:63` | `ArraySegmentPooling` | método | `Get` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:80` | `ArraySegmentPooling` | método | `Get` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:92` | `ArraySegmentPooling` | método | `Return` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:22` | `BasePacketPoolManager` | campo | `_subPacketFactories` | protected | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:24` | `BasePacketPoolManager` | campo | `_poolExists` | private | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:26` | `BasePacketPoolManager` | campo | `_pool` | private | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:32` | `BasePacketPoolManager` | método | `CreatePool` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:49` | `BasePacketPoolManager` | método | `ClearPool` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:71` | `BasePacketPoolManager` | método | `GetPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:90` | `BasePacketPoolManager` | método | `ReturnPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:110` | `BasePacketPoolManager` | método | `WithdrawPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:122` | `BasePacketPoolManager` | método | `ToInt` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ClientInventoryOperationHandlerPool.cs:9` | `ClientInventoryOperationHandlerPool` | método | `ReturnHandler` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/CommonSubPacketPoolManager.cs:9` | `CommonSubPacketPoolManager` | propriedade | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/CommonSubPacketPoolManager.cs:11` | `CommonSubPacketPoolManager` | método | `Release` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/CommonSubPacketPoolManager.cs:16` | `CommonSubPacketPoolManager` | construtor | `CommonSubPacketPoolManager` |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/FirearmSubPacketPoolManager.cs:9` | `FirearmSubPacketPoolManager` | propriedade | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/FirearmSubPacketPoolManager.cs:11` | `FirearmSubPacketPoolManager` | método | `Release` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/FirearmSubPacketPoolManager.cs:16` | `FirearmSubPacketPoolManager` | construtor | `FirearmSubPacketPoolManager` |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs:9` | `GenericSubPacketPoolManager` | propriedade | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs:11` | `GenericSubPacketPoolManager` | método | `Release` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs:16` | `GenericSubPacketPoolManager` | construtor | `GenericSubPacketPoolManager` |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/HostInventoryOperationHandlerPool.cs:9` | `HostInventoryOperationHandlerPool` | método | `ReturnHandler` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/InventoryOperationHandlerPool.cs:8` | `InventoryOperationHandlerPool` | método | `ReturnHandler` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:20` | `PacketPool` | campo | `_pool` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:25` | `PacketPool` | campo | `_constructor` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:33` | `PacketPool` | construtor | `PacketPool` |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:48` | `PacketPool` | método | `Get` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:66` | `PacketPool` | método | `Return` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:74` | `PacketPool` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PoolUtils.cs:11` | `PoolUtils` | método | `CreateAll` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PoolUtils.cs:21` | `PoolUtils` | método | `ReleaseAll` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs:16` | `WriterPoolManager` | construtor | `WriterPoolManager` |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs:24` | `WriterPoolManager` | campo | `_writers` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs:32` | `WriterPoolManager` | método | `ReturnWriter` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs:44` | `WriterPoolManager` | método | `GetWriter` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs:16` | `AdaptiveJitterBuffer` | campo | `_baseDelay` | private const | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs:19` | `AdaptiveJitterBuffer` | campo | `_maxDelay` | private const | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs:22` | `AdaptiveJitterBuffer` | campo | `_currentJitter` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs:43` | `AdaptiveJitterBuffer` | método | `Update` | public | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:20` | `PlayerSnapshotter` | campo | `_capacity` | private const | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:21` | `PlayerSnapshotter` | campo | `_mask` | private const | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:24` | `PlayerSnapshotter` | campo | `_buffer` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:27` | `PlayerSnapshotter` | campo | `_timeSync` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:30` | `PlayerSnapshotter` | campo | `_adaptiveJitterBuffer` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:33` | `PlayerSnapshotter` | campo | `_totalAdded` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:34` | `PlayerSnapshotter` | campo | `_lastLocalTime` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:35` | `PlayerSnapshotter` | campo | `_lastRemoteTime` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:42` | `PlayerSnapshotter` | método | `AddSnapshot` | public | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:83` | `PlayerSnapshotter` | método | `GetInterpolationIndices` | public | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:155` | `PlayerSnapshotter` | método | `GetSnapshot` | public | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:163` | `PlayerSnapshotter` | método | `Clear` | public | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs:15` | `TimeSyncEMA` | campo | `_alpha` | private const | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs:18` | `TimeSyncEMA` | campo | `_emaOffset` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs:21` | `TimeSyncEMA` | campo | `_initialized` | private | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs:42` | `TimeSyncEMA` | método | `Update` | public | |
