# Inventário — FIKA F09

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **66** · Linhas: **3861**
- Tipos: **83**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs` | 57 | InformationPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs` | 78 | InRaidQuestPacket, InraidQuestType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingProfilePacket.cs` | 44 | LoadingProfilePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs` | 19 | LoadingScreenPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs` | 19 | LoadingScreenPlayersPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs` | 42 | NetworkSettingsPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs` | 65 | StashesPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StatisticsPacket.cs` | 16 | StatisticsPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs` | 27 | BotStatePacket, EStateType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ClearSnapshotterPacket.cs` | 16 | ClearSnapshotterPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs` | 77 | EventControllerEventPacket, EEventType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs` | 28 | EventControllerInteractPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs` | 19 | FlareSuccessPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs` | 27 | MessagePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs` | 24 | QuestConditionPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs` | 24 | QuestDropItemPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs` | 21 | QuestItemPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs` | 70 | QuestSyncPacket, EQuestSyncType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs` | 21 | ResyncInventoryIdPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs` | 19 | SyncEventPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs` | 19 | TextMessagePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs` | 197 | TransitEventPacket, ETransitEventType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs` | 29 | TransitInteractPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ERequestSubPacketType.cs` | 32 | ERequestSubPacketType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/EGenericSubPacketType.cs` | 107 | EGenericSubPacketType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs` | 52 | GenericPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs` | 79 | BorderZoneEvent | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs` | 57 | BtrSpawn | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs` | 72 | CharacterSyncPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs` | 46 | ClientConnected | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs` | 46 | ClientDisconnected | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs` | 86 | ClientExtract | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs` | 61 | DisarmTripwire | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs` | 101 | ExfilCountdown | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs` | 55 | InventoryPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs` | 58 | MineEvent | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs` | 64 | MuffledState | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs` | 67 | OperationCallbackPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs` | 68 | PingPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs` | 51 | SecretExfilFound | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs` | 86 | SendCharacterPacket, PlayerInfoPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs` | 75 | SpawnAI | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs` | 124 | SyncableItemPacket, ESyncType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs` | 44 | UpdateBackendData | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs` | 20 | INetReusable | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IPoolSubPacket.cs` | 33 | IPoolSubPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IRequestPacket.cs` | 31 | IRequestPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IReusable.cs` | 17 | IReusable | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ISubPacket.cs` | 25 | ISubPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/AirdropUpdatePacket.cs` | 69 | AirdropUpdatePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs` | 45 | BTRInteractionPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs` | 68 | BufferZonePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/CorpsePositionPacket.cs` | 46 | CorpsePositionPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs` | 69 | HalloweenEventPacket, EHalloweenPacketType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs` | 31 | InteractableInitPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs` | 27 | KnifeHitPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/LootSyncPacket.cs` | 35 | LootSyncPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs` | 117 | ReconnectPacket, EReconnectDataType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs` | 62 | RequestPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs` | 450 | RequestSubPackets, SpawnPointRequest, WeatherRequest, ExfiltrationRequest, TraderServicesRequest, RequestCharactersPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs` | 34 | SpawnSyncObjectPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs` | 203 | SpawnSyncObjectSubPackets, SpawnTripwire, SpawnAirplane, SpawnAirdrop | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs` | 28 | SyncTransitControllersPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTrapsPacket.cs` | 16 | SyncTrapsPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldLootPacket.cs` | 16 | WorldLootPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs` | 30 | WorldPacket | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:8` | struct | `InformationPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:7` | struct | `InRaidQuestPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:73` | enum | `InraidQuestType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingProfilePacket.cs:6` | class | `LoadingProfilePacket` | public sealed | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs:3` | struct | `LoadingScreenPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs:3` | struct | `LoadingScreenPlayersPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:3` | struct | `NetworkSettingsPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:5` | struct | `StashesPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StatisticsPacket.cs:3` | struct | `StatisticsPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:3` | struct | `BotStatePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:20` | enum | `EStateType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ClearSnapshotterPacket.cs:3` | struct | `ClearSnapshotterPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:6` | struct | `EventControllerEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:70` | enum | `EEventType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs:5` | struct | `EventControllerInteractPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs:3` | struct | `FlareSuccessPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:5` | struct | `MessagePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs:5` | struct | `QuestConditionPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs:5` | struct | `QuestDropItemPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs:5` | struct | `QuestItemPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:5` | struct | `QuestSyncPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:63` | enum | `EQuestSyncType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs:5` | struct | `ResyncInventoryIdPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs:3` | struct | `SyncEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs:3` | struct | `TextMessagePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:7` | class | `TransitEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:188` | enum | `ETransitEventType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs:5` | struct | `TransitInteractPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ERequestSubPacketType.cs:6` | enum | `ERequestSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/EGenericSubPacketType.cs:6` | enum | `EGenericSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:10` | class | `GenericPacket` | public sealed | INetReusable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:8` | class | `BorderZoneEvent` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:8` | class | `BtrSpawn` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:9` | class | `CharacterSyncPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:8` | class | `ClientConnected` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:8` | class | `ClientDisconnected` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:11` | class | `ClientExtract` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:10` | class | `DisarmTripwire` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:10` | class | `ExfilCountdown` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:7` | class | `InventoryPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:9` | class | `MineEvent` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:8` | class | `MuffledState` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:8` | class | `OperationCallbackPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:8` | class | `PingPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:7` | class | `SecretExfilFound` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:8` | class | `SendCharacterPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:73` | struct | `PlayerInfoPacket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:9` | class | `SpawnAI` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:11` | class | `SyncableItemPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:119` | enum | `ESyncType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:7` | class | `UpdateBackendData` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs:7` | interface | `INetReusable` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IPoolSubPacket.cs:9` | interface | `IPoolSubPacket` | public | IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IRequestPacket.cs:6` | interface | `IRequestPacket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IReusable.cs:7` | interface | `IReusable` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ISubPacket.cs:8` | interface | `ISubPacket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/AirdropUpdatePacket.cs:6` | struct | `AirdropUpdatePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:6` | struct | `BTRInteractionPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs:5` | struct | `BufferZonePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/CorpsePositionPacket.cs:3` | struct | `CorpsePositionPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:6` | struct | `HalloweenEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:64` | enum | `EHalloweenPacketType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs:6` | struct | `InteractableInitPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:5` | struct | `KnifeHitPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/LootSyncPacket.cs:3` | struct | `LootSyncPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:9` | class | `ReconnectPacket` | public sealed | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:107` | enum | `EReconnectDataType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:6` | class | `RequestPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:13` | class | `RequestSubPackets` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:15` | class | `SpawnPointRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:90` | class | `WeatherRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:166` | class | `ExfiltrationRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:271` | class | `TraderServicesRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:359` | class | `RequestCharactersPacket` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs:7` | class | `SpawnSyncObjectPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:13` | class | `SpawnSyncObjectSubPackets` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:15` | class | `SpawnTripwire` | public | ISubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:80` | class | `SpawnAirplane` | public | ISubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:120` | class | `SpawnAirdrop` | public | ISubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:3` | struct | `SyncTransitControllersPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTrapsPacket.cs:3` | struct | `SyncTrapsPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldLootPacket.cs:3` | class | `WorldLootPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs:5` | class | `WorldPacket` | public sealed | IReusable | |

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
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:10` | `InformationPacket` | campo | `RaidStarted` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:11` | `InformationPacket` | campo | `RequestStart` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:12` | `InformationPacket` | campo | `ReadyPlayers` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:13` | `InformationPacket` | campo | `AmountOfPeers` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:14` | `InformationPacket` | campo | `HostReady` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:15` | `InformationPacket` | campo | `HostLoaded` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:16` | `InformationPacket` | campo | `HostReceivedLocation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:17` | `InformationPacket` | campo | `GameTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:18` | `InformationPacket` | campo | `SessionTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:19` | `InformationPacket` | campo | `GameDateTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:20` | `InformationPacket` | campo | `RemoteNetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:22` | `InformationPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:40` | `InformationPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:9` | `InRaidQuestPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:10` | `InRaidQuestPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:11` | `InRaidQuestPacket` | campo | `Items` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:12` | `InRaidQuestPacket` | campo | `ItemIdsToRemove` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:14` | `InRaidQuestPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:46` | `InRaidQuestPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingProfilePacket.cs:8` | `LoadingProfilePacket` | campo | `Profiles` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingProfilePacket.cs:10` | `LoadingProfilePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingProfilePacket.cs:25` | `LoadingProfilePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs:5` | `LoadingScreenPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs:6` | `LoadingScreenPacket` | campo | `Progress` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs:8` | `LoadingScreenPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs:14` | `LoadingScreenPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs:5` | `LoadingScreenPlayersPacket` | campo | `NetIds` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs:6` | `LoadingScreenPlayersPacket` | campo | `Nicknames` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs:8` | `LoadingScreenPlayersPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs:14` | `LoadingScreenPlayersPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:5` | `NetworkSettingsPacket` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:7` | `NetworkSettingsPacket` | campo | `SendRate` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:8` | `NetworkSettingsPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:9` | `NetworkSettingsPacket` | campo | `AllowVOIP` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:10` | `NetworkSettingsPacket` | campo | `StrictSync` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:12` | `NetworkSettingsPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:26` | `NetworkSettingsPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:7` | `StashesPacket` | campo | `HasBTR` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:8` | `StashesPacket` | campo | `BTRStashes` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:10` | `StashesPacket` | campo | `HasTransit` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:11` | `StashesPacket` | campo | `TransitStashes` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:13` | `StashesPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:41` | `StashesPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StatisticsPacket.cs:5` | `StatisticsPacket` | campo | `ServerFPS` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StatisticsPacket.cs:7` | `StatisticsPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StatisticsPacket.cs:12` | `StatisticsPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:5` | `BotStatePacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:6` | `BotStatePacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:8` | `BotStatePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:14` | `BotStatePacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ClearSnapshotterPacket.cs:5` | `ClearSnapshotterPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ClearSnapshotterPacket.cs:7` | `ClearSnapshotterPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ClearSnapshotterPacket.cs:12` | `ClearSnapshotterPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:8` | `EventControllerEventPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:9` | `EventControllerEventPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:10` | `EventControllerEventPacket` | campo | `Event` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:12` | `EventControllerEventPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:44` | `EventControllerEventPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs:7` | `EventControllerInteractPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs:8` | `EventControllerInteractPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs:10` | `EventControllerInteractPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs:21` | `EventControllerInteractPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs:5` | `FlareSuccessPacket` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs:6` | `FlareSuccessPacket` | campo | `Success` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs:8` | `FlareSuccessPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs:14` | `FlareSuccessPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:7` | `MessagePacket` | campo | `Message` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:8` | `MessagePacket` | campo | `NotificationDurationType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:9` | `MessagePacket` | campo | `NotificationIconType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:10` | `MessagePacket` | campo | `Color` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:12` | `MessagePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:20` | `MessagePacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs:7` | `QuestConditionPacket` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs:8` | `QuestConditionPacket` | campo | `Id` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs:9` | `QuestConditionPacket` | campo | `SourceId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs:11` | `QuestConditionPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs:18` | `QuestConditionPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs:7` | `QuestDropItemPacket` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs:8` | `QuestDropItemPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs:9` | `QuestDropItemPacket` | campo | `ZoneId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs:11` | `QuestDropItemPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs:18` | `QuestDropItemPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs:7` | `QuestItemPacket` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs:8` | `QuestItemPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs:10` | `QuestItemPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs:16` | `QuestItemPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:7` | `QuestSyncPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:8` | `QuestSyncPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:9` | `QuestSyncPacket` | campo | `QuestId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:10` | `QuestSyncPacket` | campo | `ConditionId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:11` | `QuestSyncPacket` | campo | `Value` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:12` | `QuestSyncPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:13` | `QuestSyncPacket` | campo | `ZoneId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:15` | `QuestSyncPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:39` | `QuestSyncPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs:7` | `ResyncInventoryIdPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs:8` | `ResyncInventoryIdPacket` | campo | `MongoId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs:10` | `ResyncInventoryIdPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs:16` | `ResyncInventoryIdPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs:5` | `SyncEventPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs:6` | `SyncEventPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs:8` | `SyncEventPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs:14` | `SyncEventPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs:5` | `TextMessagePacket` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs:6` | `TextMessagePacket` | campo | `Message` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs:8` | `TextMessagePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs:14` | `TextMessagePacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:9` | `TransitEventPacket` | campo | `EventType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:10` | `TransitEventPacket` | campo | `TransitEvent` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:11` | `TransitEventPacket` | campo | `TransitId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:12` | `TransitEventPacket` | campo | `PlayerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:14` | `TransitEventPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:110` | `TransitEventPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs:7` | `TransitInteractPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs:8` | `TransitInteractPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs:10` | `TransitInteractPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs:22` | `TransitInteractPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:12` | `GenericPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:13` | `GenericPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:14` | `GenericPacket` | campo | `SubPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:16` | `GenericPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:21` | `GenericPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:29` | `GenericPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:36` | `GenericPacket` | método | `Clear` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:46` | `GenericPacket` | método | `Flush` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:10` | `BorderZoneEvent` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:11` | `BorderZoneEvent` | campo | `ZoneId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:13` | `BorderZoneEvent` | construtor | `BorderZoneEvent` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:15` | `BorderZoneEvent` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:20` | `BorderZoneEvent` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:28` | `BorderZoneEvent` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:62` | `BorderZoneEvent` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:68` | `BorderZoneEvent` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:74` | `BorderZoneEvent` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:10` | `BtrSpawn` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:11` | `BtrSpawn` | campo | `Rotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:12` | `BtrSpawn` | campo | `PlayerProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:14` | `BtrSpawn` | construtor | `BtrSpawn` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:16` | `BtrSpawn` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:21` | `BtrSpawn` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:30` | `BtrSpawn` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:37` | `BtrSpawn` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:44` | `BtrSpawn` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:51` | `BtrSpawn` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:11` | `CharacterSyncPacket` | construtor | `CharacterSyncPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:16` | `CharacterSyncPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:21` | `CharacterSyncPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:31` | `CharacterSyncPacket` | campo | `PlayerIds` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:33` | `CharacterSyncPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:45` | `CharacterSyncPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:54` | `CharacterSyncPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:68` | `CharacterSyncPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:10` | `ClientConnected` | campo | `Name` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:12` | `ClientConnected` | construtor | `ClientConnected` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:14` | `ClientConnected` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:19` | `ClientConnected` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:26` | `ClientConnected` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:32` | `ClientConnected` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:37` | `ClientConnected` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:42` | `ClientConnected` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:10` | `ClientDisconnected` | campo | `Name` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:12` | `ClientDisconnected` | construtor | `ClientDisconnected` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:14` | `ClientDisconnected` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:19` | `ClientDisconnected` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:26` | `ClientDisconnected` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:32` | `ClientDisconnected` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:37` | `ClientDisconnected` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:42` | `ClientDisconnected` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:13` | `ClientExtract` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:15` | `ClientExtract` | construtor | `ClientExtract` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:17` | `ClientExtract` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:22` | `ClientExtract` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:29` | `ClientExtract` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:72` | `ClientExtract` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:77` | `ClientExtract` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:82` | `ClientExtract` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:12` | `DisarmTripwire` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:14` | `DisarmTripwire` | construtor | `DisarmTripwire` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:16` | `DisarmTripwire` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:21` | `DisarmTripwire` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:28` | `DisarmTripwire` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:47` | `DisarmTripwire` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:52` | `DisarmTripwire` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:57` | `DisarmTripwire` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:12` | `ExfilCountdown` | campo | `ExfilName` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:13` | `ExfilCountdown` | campo | `ExfilStartTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:15` | `ExfilCountdown` | construtor | `ExfilCountdown` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:17` | `ExfilCountdown` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:22` | `ExfilCountdown` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:30` | `ExfilCountdown` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:84` | `ExfilCountdown` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:90` | `ExfilCountdown` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:96` | `ExfilCountdown` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:9` | `InventoryPacket` | construtor | `InventoryPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:11` | `InventoryPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:16` | `InventoryPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:25` | `InventoryPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:26` | `InventoryPacket` | campo | `CallbackId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:27` | `InventoryPacket` | campo | `Descriptor` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:30` | `InventoryPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:35` | `InventoryPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:42` | `InventoryPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:49` | `InventoryPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:11` | `MineEvent` | campo | `MinePosition` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:13` | `MineEvent` | construtor | `MineEvent` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:15` | `MineEvent` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:20` | `MineEvent` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:27` | `MineEvent` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:44` | `MineEvent` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:49` | `MineEvent` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:54` | `MineEvent` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:10` | `MuffledState` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:11` | `MuffledState` | campo | `Muffled` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:13` | `MuffledState` | construtor | `MuffledState` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:15` | `MuffledState` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:20` | `MuffledState` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:28` | `MuffledState` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:47` | `MuffledState` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:53` | `MuffledState` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:59` | `MuffledState` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:10` | `OperationCallbackPacket` | construtor | `OperationCallbackPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:12` | `OperationCallbackPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:17` | `OperationCallbackPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:27` | `OperationCallbackPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:28` | `OperationCallbackPacket` | campo | `CallbackId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:29` | `OperationCallbackPacket` | campo | `Status` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:30` | `OperationCallbackPacket` | campo | `Error` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:33` | `OperationCallbackPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:38` | `OperationCallbackPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:49` | `OperationCallbackPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:60` | `OperationCallbackPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:10` | `PingPacket` | construtor | `PingPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:12` | `PingPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:17` | `PingPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:28` | `PingPacket` | campo | `PingLocation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:29` | `PingPacket` | campo | `PingType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:30` | `PingPacket` | campo | `PingColor` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:31` | `PingPacket` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:32` | `PingPacket` | campo | `LocaleId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:34` | `PingPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:42` | `PingPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:51` | `PingPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:60` | `PingPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:9` | `SecretExfilFound` | campo | `GroupId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:10` | `SecretExfilFound` | campo | `ExitName` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:12` | `SecretExfilFound` | construtor | `SecretExfilFound` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:14` | `SecretExfilFound` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:19` | `SecretExfilFound` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:27` | `SecretExfilFound` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:34` | `SecretExfilFound` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:40` | `SecretExfilFound` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:46` | `SecretExfilFound` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:10` | `SendCharacterPacket` | construtor | `SendCharacterPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:12` | `SendCharacterPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:17` | `SendCharacterPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:28` | `SendCharacterPacket` | campo | `PlayerInfoPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:29` | `SendCharacterPacket` | campo | `IsAlive` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:30` | `SendCharacterPacket` | campo | `IsAI` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:31` | `SendCharacterPacket` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:32` | `SendCharacterPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:34` | `SendCharacterPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:45` | `SendCharacterPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:54` | `SendCharacterPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:63` | `SendCharacterPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:75` | `PlayerInfoPacket` | campo | `Profile` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:76` | `PlayerInfoPacket` | campo | `ControllerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:77` | `PlayerInfoPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:79` | `PlayerInfoPacket` | campo | `HealthByteArray` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:81` | `PlayerInfoPacket` | campo | `FirstOperationId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:82` | `PlayerInfoPacket` | campo | `ControllerType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:84` | `PlayerInfoPacket` | campo | `IsStationary` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:85` | `PlayerInfoPacket` | campo | `IsZombie` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:11` | `SpawnAI` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:12` | `SpawnAI` | campo | `Location` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:14` | `SpawnAI` | construtor | `SpawnAI` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:16` | `SpawnAI` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:21` | `SpawnAI` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:29` | `SpawnAI` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:58` | `SpawnAI` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:64` | `SpawnAI` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:70` | `SpawnAI` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:13` | `SyncableItemPacket` | construtor | `SyncableItemPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:15` | `SyncableItemPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:20` | `SyncableItemPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:29` | `SyncableItemPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:38` | `SyncableItemPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:39` | `SyncableItemPacket` | campo | `SyncType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:40` | `SyncableItemPacket` | campo | `LampStates` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:41` | `SyncableItemPacket` | campo | `HitPoint` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:43` | `SyncableItemPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:78` | `SyncableItemPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:92` | `SyncableItemPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:106` | `SyncableItemPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:9` | `UpdateBackendData` | campo | `PlayerAmount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:11` | `UpdateBackendData` | construtor | `UpdateBackendData` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:13` | `UpdateBackendData` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:18` | `UpdateBackendData` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:25` | `UpdateBackendData` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:30` | `UpdateBackendData` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:35` | `UpdateBackendData` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:40` | `UpdateBackendData` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs:12` | `INetReusable` | método | `Clear` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs:16` | `INetReusable` | método | `Flush` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs:18` | `INetReusable` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs:19` | `INetReusable` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IPoolSubPacket.cs:17` | `IPoolSubPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IPoolSubPacket.cs:25` | `IPoolSubPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IPoolSubPacket.cs:32` | `IPoolSubPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IRequestPacket.cs:17` | `IRequestPacket` | método | `HandleRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IRequestPacket.cs:22` | `IRequestPacket` | método | `HandleResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IRequestPacket.cs:30` | `IRequestPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IReusable.cs:12` | `IReusable` | propriedade | `HasData` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IReusable.cs:16` | `IReusable` | método | `Flush` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ISubPacket.cs:16` | `ISubPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ISubPacket.cs:24` | `ISubPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/AirdropUpdatePacket.cs:8` | `AirdropUpdatePacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/AirdropUpdatePacket.cs:10` | `AirdropUpdatePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/AirdropUpdatePacket.cs:36` | `AirdropUpdatePacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:8` | `BTRInteractionPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:9` | `BTRInteractionPacket` | campo | `IsResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:10` | `BTRInteractionPacket` | campo | `Status` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:11` | `BTRInteractionPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:13` | `BTRInteractionPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:31` | `BTRInteractionPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs:7` | `BufferZonePacket` | campo | `Status` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs:8` | `BufferZonePacket` | campo | `Available` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs:9` | `BufferZonePacket` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs:11` | `BufferZonePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs:40` | `BufferZonePacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/CorpsePositionPacket.cs:5` | `CorpsePositionPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/CorpsePositionPacket.cs:7` | `CorpsePositionPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/CorpsePositionPacket.cs:30` | `CorpsePositionPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:8` | `HalloweenEventPacket` | campo | `PacketType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:9` | `HalloweenEventPacket` | campo | `SyncEvent` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:11` | `HalloweenEventPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:37` | `HalloweenEventPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs:8` | `InteractableInitPacket` | campo | `IsRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs:9` | `InteractableInitPacket` | campo | `RawData` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs:10` | `InteractableInitPacket` | campo | `Interactables` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs:12` | `InteractableInitPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs:22` | `InteractableInitPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:7` | `KnifeHitPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:8` | `KnifeHitPacket` | campo | `HitType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:9` | `KnifeHitPacket` | campo | `HitId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:10` | `KnifeHitPacket` | campo | `HitPoint` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:12` | `KnifeHitPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:20` | `KnifeHitPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/LootSyncPacket.cs:5` | `LootSyncPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/LootSyncPacket.cs:7` | `LootSyncPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/LootSyncPacket.cs:23` | `LootSyncPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:11` | `ReconnectPacket` | campo | `IsRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:12` | `ReconnectPacket` | campo | `InitialRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:13` | `ReconnectPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:15` | `ReconnectPacket` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:16` | `ReconnectPacket` | campo | `Profile` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:17` | `ReconnectPacket` | campo | `ProfileHealthClass` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:18` | `ReconnectPacket` | campo | `PlayerPosition` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:19` | `ReconnectPacket` | campo | `PlayerRotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:21` | `ReconnectPacket` | campo | `ThrowableData` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:22` | `ReconnectPacket` | campo | `InteractivesData` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:23` | `ReconnectPacket` | campo | `LampStates` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:24` | `ReconnectPacket` | campo | `WindowBreakerStates` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:25` | `ReconnectPacket` | campo | `QuestSyncPackets` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:27` | `ReconnectPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:67` | `ReconnectPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:8` | `RequestPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:12` | `RequestPacket` | campo | `_hasSubPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:13` | `RequestPacket` | campo | `RequestSubPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:15` | `RequestPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:28` | `RequestPacket` | método | `GenerateDefaultSubPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:52` | `RequestPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:17` | `SpawnPointRequest` | campo | `Infiltration` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:18` | `SpawnPointRequest` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:19` | `SpawnPointRequest` | campo | `Rotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:21` | `SpawnPointRequest` | construtor | `SpawnPointRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:28` | `SpawnPointRequest` | construtor | `SpawnPointRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:33` | `SpawnPointRequest` | construtor | `SpawnPointRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:40` | `SpawnPointRequest` | método | `HandleRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:62` | `SpawnPointRequest` | método | `HandleResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:82` | `SpawnPointRequest` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:92` | `WeatherRequest` | campo | `Season` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:93` | `WeatherRequest` | campo | `SpringSnowFactor` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:94` | `WeatherRequest` | campo | `WeatherClasses` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:96` | `WeatherRequest` | construtor | `WeatherRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:101` | `WeatherRequest` | construtor | `WeatherRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:113` | `WeatherRequest` | método | `HandleRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:133` | `WeatherRequest` | método | `HandleResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:153` | `WeatherRequest` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:168` | `ExfiltrationRequest` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:170` | `ExfiltrationRequest` | construtor | `ExfiltrationRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:175` | `ExfiltrationRequest` | construtor | `ExfiltrationRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:180` | `ExfiltrationRequest` | método | `HandleRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:215` | `ExfiltrationRequest` | método | `HandleResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:265` | `ExfiltrationRequest` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:273` | `TraderServicesRequest` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:274` | `TraderServicesRequest` | campo | `TraderId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:275` | `TraderServicesRequest` | campo | `Services` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:277` | `TraderServicesRequest` | construtor | `TraderServicesRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:282` | `TraderServicesRequest` | construtor | `TraderServicesRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:303` | `TraderServicesRequest` | método | `HandleRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:322` | `TraderServicesRequest` | método | `HandleResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:336` | `TraderServicesRequest` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:361` | `RequestCharactersPacket` | campo | `MissingIds` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:363` | `RequestCharactersPacket` | construtor | `RequestCharactersPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:371` | `RequestCharactersPacket` | construtor | `RequestCharactersPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:387` | `RequestCharactersPacket` | método | `HandleRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:433` | `RequestCharactersPacket` | método | `HandleResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:438` | `RequestCharactersPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs:9` | `SpawnSyncObjectPacket` | campo | `ObjectType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs:10` | `SpawnSyncObjectPacket` | campo | `SubPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs:12` | `SpawnSyncObjectPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs:18` | `SpawnSyncObjectPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs:24` | `SpawnSyncObjectPacket` | método | `GetSpawnSyncObjectSubPacket` | private | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:17` | `SpawnTripwire` | campo | `ObjectId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:18` | `SpawnTripwire` | campo | `IsStatic` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:19` | `SpawnTripwire` | campo | `GrenadeTemplate` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:20` | `SpawnTripwire` | campo | `GrenadeId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:21` | `SpawnTripwire` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:22` | `SpawnTripwire` | campo | `ToPosition` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:23` | `SpawnTripwire` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:24` | `SpawnTripwire` | campo | `Rotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:26` | `SpawnTripwire` | construtor | `SpawnTripwire` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:31` | `SpawnTripwire` | construtor | `SpawnTripwire` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:43` | `SpawnTripwire` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:66` | `SpawnTripwire` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:82` | `SpawnAirplane` | campo | `ObjectId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:83` | `SpawnAirplane` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:84` | `SpawnAirplane` | campo | `Rotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:86` | `SpawnAirplane` | construtor | `SpawnAirplane` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:91` | `SpawnAirplane` | construtor | `SpawnAirplane` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:98` | `SpawnAirplane` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:112` | `SpawnAirplane` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:122` | `SpawnAirdrop` | campo | `ObjectId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:123` | `SpawnAirdrop` | campo | `IsStatic` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:124` | `SpawnAirdrop` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:125` | `SpawnAirdrop` | campo | `Rotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:126` | `SpawnAirdrop` | campo | `AirdropType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:127` | `SpawnAirdrop` | campo | `AirdropItem` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:128` | `SpawnAirdrop` | campo | `ContainerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:129` | `SpawnAirdrop` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:131` | `SpawnAirdrop` | construtor | `SpawnAirdrop` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:136` | `SpawnAirdrop` | construtor | `SpawnAirdrop` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:148` | `SpawnAirdrop` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:191` | `SpawnAirdrop` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:5` | `SyncTransitControllersPacket` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:6` | `SyncTransitControllersPacket` | campo | `RaidId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:7` | `SyncTransitControllersPacket` | campo | `Count` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:8` | `SyncTransitControllersPacket` | campo | `Maps` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:9` | `SyncTransitControllersPacket` | campo | `Events` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:11` | `SyncTransitControllersPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:20` | `SyncTransitControllersPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTrapsPacket.cs:5` | `SyncTrapsPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTrapsPacket.cs:7` | `SyncTrapsPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTrapsPacket.cs:12` | `SyncTrapsPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldLootPacket.cs:5` | `WorldLootPacket` | campo | `Data` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldLootPacket.cs:7` | `WorldLootPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldLootPacket.cs:12` | `WorldLootPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs:7` | `WorldPacket` | propriedade | `ArtilleryPackets` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs:8` | `WorldPacket` | propriedade | `GrenadePackets` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs:9` | `WorldPacket` | propriedade | `SyncObjectPackets` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs:10` | `WorldPacket` | propriedade | `LootSyncStructs` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs:23` | `WorldPacket` | método | `Flush` | public | |
