# Inventário — FIKA F11

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **45** · Linhas: **7933**
- Tipos: **46**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs` | 4852 | EFTSerializationExtensions | | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs` | 1328 | FikaSerializationExtensions, EFloatCompression | | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs` | 259 | FikaRequestHandler | | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs` | 23 | AddPlayerRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs` | 31 | CurrentSettingsResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs` | 31 | SetSettingsRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsResponse.cs` | 10 | SetSettingsResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/CheckVersionResponse.cs` | 10 | CheckVersionResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs` | 150 | ClientConfigModel, ClientReviveConfig | | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs` | 48 | — | | |
| `Fika-Plugin/Fika.Core/Networking/Models/DownloadProfileResponse.cs` | 18 | DownloadProfileResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs` | 15 | GetHostRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs` | 32 | GetHostResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs` | 31 | GetHostStunRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs` | 25 | GetHostStunResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/AvailableHeadlessClientsRequest.cs` | 18 | AvailableHeadlessClientsRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs` | 44 | StartHeadlessRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessResponse.cs` | 13 | StartHeadlessResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinRequest.cs` | 19 | MatchJoinRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinResponse.cs` | 19 | MatchJoinResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/ModValidationResponse.cs` | 16 | ModValidationResponse | | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs` | 46 | NatPunchServerConfigModel | | |
| `Fika-Plugin/Fika.Core/Networking/Models/PingRequest.cs` | 16 | PingRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerLeftRequest.cs` | 20 | PlayerLeftRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs` | 24 | PlayerSpawnRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs` | 62 | FikaPlayerPresence, RaidInformation | | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs` | 27 | FikaSetPresence | | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsRequest.cs` | 16 | RaidSettingsRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs` | 28 | — | | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs` | 23 | RegisterPlayerRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/RestartAfterRaidAmountModel.cs` | 15 | RestartAfterRaidAmountModel | | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs` | 36 | SetHostRequest | | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetStatusModel.cs` | 20 | SetStatusModel | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaHeadlessWSMessageType.cs` | 10 | EFikaHeadlessWSMessageType | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaNotification.cs` | 13 | EFikaNotification | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs` | 237 | FikaNotificationManager | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/RequesterJoinRaid.cs` | 7 | RequesterJoinRaid | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/StartRaid.cs` | 10 | StartRaid | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs` | 129 | HeadlessRequesterWebSocket | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/HeadlessConnectedNotification.cs` | 29 | HeadlessConnectedNotification | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/OpenAdminMenuNotification.cs` | 26 | OpenAdminMenuNotification | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/PushNotification.cs` | 30 | PushNotification | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs` | 57 | ReceivedSentItemNotification | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ShutdownClientNotification.cs` | 12 | ShutdownClientNotification | | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/StartRaidNotification.cs` | 48 | StartRaidNotification | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:13` | class | `EFTSerializationExtensions` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:24` | class | `FikaSerializationExtensions` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1315` | enum | `EFloatCompression` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:21` | class | `FikaRequestHandler` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs:6` | struct | `AddPlayerRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:6` | struct | `CurrentSettingsResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:6` | struct | `SetSettingsRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsResponse.cs:6` | struct | `SetSettingsResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/CheckVersionResponse.cs:6` | struct | `CheckVersionResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:8` | struct | `ClientConfigModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:103` | struct | `ClientReviveConfig` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/DownloadProfileResponse.cs:8` | record | `DownloadProfileResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs:6` | struct | `GetHostRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:7` | struct | `GetHostResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:6` | struct | `GetHostStunRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs:4` | struct | `GetHostStunResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/AvailableHeadlessClientsRequest.cs:6` | struct | `AvailableHeadlessClientsRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:10` | struct | `StartHeadlessRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessResponse.cs:6` | struct | `StartHeadlessResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinRequest.cs:6` | struct | `MatchJoinRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinResponse.cs:6` | struct | `MatchJoinResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/ModValidationResponse.cs:6` | struct | `ModValidationResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs:8` | struct | `NatPunchServerConfigModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PingRequest.cs:7` | struct | `PingRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerLeftRequest.cs:7` | struct | `PlayerLeftRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs:7` | struct | `PlayerSpawnRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:9` | struct | `FikaPlayerPresence` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:37` | struct | `RaidInformation` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs:8` | struct | `FikaSetPresence` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsRequest.cs:7` | struct | `RaidSettingsRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs:6` | struct | `RegisterPlayerRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RestartAfterRaidAmountModel.cs:6` | struct | `RestartAfterRaidAmountModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:7` | struct | `SetHostRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetStatusModel.cs:7` | struct | `SetStatusModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaHeadlessWSMessageType.cs:4` | enum | `EFikaHeadlessWSMessageType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaNotification.cs:4` | enum | `EFikaNotification` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:18` | class | `FikaNotificationManager` | internal |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/RequesterJoinRaid.cs:3` | class | `RequesterJoinRaid` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/StartRaid.cs:5` | class | `StartRaid` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:17` | class | `HeadlessRequesterWebSocket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/HeadlessConnectedNotification.cs:8` | class | `HeadlessConnectedNotification` | public | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/OpenAdminMenuNotification.cs:6` | class | `OpenAdminMenuNotification` | internal | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/PushNotification.cs:6` | class | `PushNotification` | public | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs:9` | class | `ReceivedSentItemNotification` | public sealed | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ShutdownClientNotification.cs:3` | class | `ShutdownClientNotification` | public | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/StartRaidNotification.cs:9` | class | `StartRaidNotification` | public | NotificationAbstractClass | |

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
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:15` | `EFTSerializationExtensions` | campo | `_indexToType` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:16` | `EFTSerializationExtensions` | campo | `_typeToByte` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:17` | `EFTSerializationExtensions` | campo | `_serializers` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:18` | `EFTSerializationExtensions` | campo | `_deserializers` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:20` | `EFTSerializationExtensions` | construtor | `EFTSerializationExtensions` |  | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:289` | `EFTSerializationExtensions` | método | `RegisterSerializer` | private static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:294` | `EFTSerializationExtensions` | método | `RegisterDeserializer` | private static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:303` | `EFTSerializationExtensions` | método | `PutPolymorph` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:331` | `EFTSerializationExtensions` | método | `GetPolymorph` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:353` | `EFTSerializationExtensions` | método | `PutAggressorStats` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:371` | `EFTSerializationExtensions` | método | `GetAggressorStats` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:392` | `EFTSerializationExtensions` | método | `PutEFTAddNoteOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:403` | `EFTSerializationExtensions` | método | `GetEFTAddNoteOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:417` | `EFTSerializationExtensions` | método | `PutEFTNotesNote` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:428` | `EFTSerializationExtensions` | método | `GetEFTNotesNote` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:441` | `EFTSerializationExtensions` | método | `PutEFTApplyKeyOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:453` | `EFTSerializationExtensions` | método | `GetEFTApplyKeyOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:468` | `EFTSerializationExtensions` | método | `PutEFTBindItemOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:480` | `EFTSerializationExtensions` | método | `GetEFTBindItemOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:495` | `EFTSerializationExtensions` | método | `PutEFTBodyPartDamageHistoryDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:508` | `EFTSerializationExtensions` | método | `GetEFTBodyPartDamageHistoryDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:524` | `EFTSerializationExtensions` | método | `PutEFTDamageStatsDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:546` | `EFTSerializationExtensions` | método | `GetEFTDamageStatsDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:567` | `EFTSerializationExtensions` | método | `PutEFTBonusDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:620` | `EFTSerializationExtensions` | método | `GetEFTBonusDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:660` | `EFTSerializationExtensions` | método | `PutEFTCheckMagazineOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:673` | `EFTSerializationExtensions` | método | `GetEFTCheckMagazineOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:689` | `EFTSerializationExtensions` | método | `PutEFTContainerDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:707` | `EFTSerializationExtensions` | método | `GetEFTContainerDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:722` | `EFTSerializationExtensions` | método | `PutEFTCounterCollectionDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:735` | `EFTSerializationExtensions` | método | `GetEFTCounterCollectionDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:751` | `EFTSerializationExtensions` | método | `PutEFTCounterCollectionItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:765` | `EFTSerializationExtensions` | método | `GetEFTCounterCollectionItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:782` | `EFTSerializationExtensions` | método | `PutEFTCreateMapMarkerOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:794` | `EFTSerializationExtensions` | método | `GetEFTCreateMapMarkerOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:809` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicMapMarker` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:821` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicMapMarker` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:836` | `EFTSerializationExtensions` | método | `PutEFTCultistAmuletComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:845` | `EFTSerializationExtensions` | método | `GetEFTCultistAmuletComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:857` | `EFTSerializationExtensions` | método | `PutEFTDamageHistoryDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:881` | `EFTSerializationExtensions` | método | `GetEFTDamageHistoryDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:903` | `EFTSerializationExtensions` | método | `PutEFTDeathCause` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:914` | `EFTSerializationExtensions` | método | `GetEFTDeathCause` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:929` | `EFTSerializationExtensions` | método | `PutEFTDeleteMapMarkerOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:942` | `EFTSerializationExtensions` | método | `GetEFTDeleteMapMarkerOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:958` | `EFTSerializationExtensions` | método | `PutEFTDeleteNoteOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:969` | `EFTSerializationExtensions` | método | `GetEFTDeleteNoteOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:983` | `EFTSerializationExtensions` | método | `PutEFTDestroyedItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:994` | `EFTSerializationExtensions` | método | `GetEFTDestroyedItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1008` | `EFTSerializationExtensions` | método | `PutEFTDogTagComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1028` | `EFTSerializationExtensions` | método | `GetEFTDogTagComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1051` | `EFTSerializationExtensions` | método | `PutEFTDroppedItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1062` | `EFTSerializationExtensions` | método | `GetEFTDroppedItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1076` | `EFTSerializationExtensions` | método | `PutEFTEditMapMarkerOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1090` | `EFTSerializationExtensions` | método | `GetEFTEditMapMarkerOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1107` | `EFTSerializationExtensions` | método | `PutEFTEditNoteOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1119` | `EFTSerializationExtensions` | método | `GetEFTEditNoteOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1134` | `EFTSerializationExtensions` | método | `PutEFTExamineMalfTypeOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1145` | `EFTSerializationExtensions` | método | `GetEFTExamineMalfTypeOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1159` | `EFTSerializationExtensions` | método | `PutEFTExamineMalfunctionOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1170` | `EFTSerializationExtensions` | método | `GetEFTExamineMalfunctionOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1184` | `EFTSerializationExtensions` | método | `PutEFTExamineOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1195` | `EFTSerializationExtensions` | método | `GetEFTExamineOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1209` | `EFTSerializationExtensions` | método | `PutEFTFaceShieldComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1219` | `EFTSerializationExtensions` | método | `GetEFTFaceShieldComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1232` | `EFTSerializationExtensions` | método | `PutEFTFaceshieldMarkOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1243` | `EFTSerializationExtensions` | método | `GetEFTFaceshieldMarkOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1257` | `EFTSerializationExtensions` | método | `PutEFTFireModeComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1266` | `EFTSerializationExtensions` | método | `GetEFTFireModeComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1278` | `EFTSerializationExtensions` | método | `PutEFTFoldableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1287` | `EFTSerializationExtensions` | método | `GetEFTFoldableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1299` | `EFTSerializationExtensions` | método | `PutEFTFoldOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1311` | `EFTSerializationExtensions` | método | `GetEFTFoldOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1326` | `EFTSerializationExtensions` | método | `PutEFTFoodDrinkComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1335` | `EFTSerializationExtensions` | método | `GetEFTFoodDrinkComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1347` | `EFTSerializationExtensions` | método | `PutEFTFoundInRaidItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1357` | `EFTSerializationExtensions` | método | `GetEFTFoundInRaidItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1369` | `EFTSerializationExtensions` | método | `PutEFTGridDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1382` | `EFTSerializationExtensions` | método | `GetEFTGridDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1400` | `EFTSerializationExtensions` | método | `PutEFTGridItemAddressDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1411` | `EFTSerializationExtensions` | método | `GetEFTGridItemAddressDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1425` | `EFTSerializationExtensions` | método | `PutEFTInventoryDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1510` | `EFTSerializationExtensions` | método | `GetEFTInventoryDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1570` | `EFTSerializationExtensions` | método | `PutEFTInventoryEquipmentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1578` | `EFTSerializationExtensions` | método | `GetEFTInventoryEquipmentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1589` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsAddToWishlistOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1600` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsAddToWishlistOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1614` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsChangeItemsOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1683` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsChangeItemsOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1736` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1747` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1761` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1778` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1796` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1807` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1821` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsSearchContentOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1831` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsSearchContentOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1844` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsSearchSuboperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1868` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsSearchSuboperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1892` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsSplitToNowhereDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1903` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsSplitToNowhereDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1917` | `EFTSerializationExtensions` | método | `PutEFTInventoryLogicOperationsTransferFromNowhereDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1929` | `EFTSerializationExtensions` | método | `GetEFTInventoryLogicOperationsTransferFromNowhereDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:1944` | `EFTSerializationExtensions` | método | `PutEFTItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2038` | `EFTSerializationExtensions` | método | `GetEFTItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2108` | `EFTSerializationExtensions` | método | `PutEFTItemInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2120` | `EFTSerializationExtensions` | método | `GetEFTItemInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2135` | `EFTSerializationExtensions` | método | `PutEFTItemInGridDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2146` | `EFTSerializationExtensions` | método | `GetEFTItemInGridDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2160` | `EFTSerializationExtensions` | método | `PutEFTJsonCorpseDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2203` | `EFTSerializationExtensions` | método | `GetEFTJsonCorpseDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2245` | `EFTSerializationExtensions` | método | `PutEFTJsonLootItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2274` | `EFTSerializationExtensions` | método | `GetEFTJsonLootItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2303` | `EFTSerializationExtensions` | método | `PutEFTKeyComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2311` | `EFTSerializationExtensions` | método | `GetEFTKeyComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2322` | `EFTSerializationExtensions` | método | `PutEFTLightComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2331` | `EFTSerializationExtensions` | método | `GetEFTLightComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2343` | `EFTSerializationExtensions` | método | `PutEFTLoadMagOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2353` | `EFTSerializationExtensions` | método | `GetEFTLoadMagOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2366` | `EFTSerializationExtensions` | método | `PutEFTLockableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2374` | `EFTSerializationExtensions` | método | `GetEFTLockableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2385` | `EFTSerializationExtensions` | método | `PutEFTLootDataDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2397` | `EFTSerializationExtensions` | método | `GetEFTLootDataDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2412` | `EFTSerializationExtensions` | método | `PutEFTMalfunctionDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2464` | `EFTSerializationExtensions` | método | `GetEFTMalfunctionDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2509` | `EFTSerializationExtensions` | método | `PutEFTMapComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2521` | `EFTSerializationExtensions` | método | `GetEFTMapComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2536` | `EFTSerializationExtensions` | método | `PutEFTMedKitComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2544` | `EFTSerializationExtensions` | método | `GetEFTMedKitComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2555` | `EFTSerializationExtensions` | método | `PutEFTMergeOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2566` | `EFTSerializationExtensions` | método | `GetEFTMergeOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2580` | `EFTSerializationExtensions` | método | `PutEFTMoveOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2603` | `EFTSerializationExtensions` | método | `GetEFTMoveOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2628` | `EFTSerializationExtensions` | método | `PutEFTNestedItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2637` | `EFTSerializationExtensions` | método | `GetEFTNestedItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2649` | `EFTSerializationExtensions` | método | `PutEFTNotesNotesManagerNotesDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2661` | `EFTSerializationExtensions` | método | `GetEFTNotesNotesManagerNotesDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2676` | `EFTSerializationExtensions` | método | `PutEFTOperateStationaryWeaponOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2686` | `EFTSerializationExtensions` | método | `GetEFTOperateStationaryWeaponOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2699` | `EFTSerializationExtensions` | método | `PutEFTOwnerItselfDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2707` | `EFTSerializationExtensions` | método | `GetEFTOwnerItselfDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2718` | `EFTSerializationExtensions` | método | `PutEFTPlantTripwireOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2739` | `EFTSerializationExtensions` | método | `GetEFTPlantTripwireOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2759` | `EFTSerializationExtensions` | método | `PutEFTPlayerVisualRepresentationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2788` | `EFTSerializationExtensions` | método | `GetEFTPlayerVisualRepresentationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2813` | `EFTSerializationExtensions` | método | `PutEFTPoisonComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2821` | `EFTSerializationExtensions` | método | `GetEFTPoisonComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2832` | `EFTSerializationExtensions` | método | `PutEFTPrestigePrestigeStatusData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2841` | `EFTSerializationExtensions` | método | `GetEFTPrestigePrestigeStatusData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2853` | `EFTSerializationExtensions` | método | `PutEFTProfileHealthInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2877` | `EFTSerializationExtensions` | método | `GetEFTProfileHealthInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2900` | `EFTSerializationExtensions` | método | `PutEFTProfileHealthInfoBodyPartInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2914` | `EFTSerializationExtensions` | método | `GetEFTProfileHealthInfoBodyPartInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2932` | `EFTSerializationExtensions` | método | `PutEFTProfileHealthInfoEffectInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2940` | `EFTSerializationExtensions` | método | `GetEFTProfileHealthInfoEffectInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2951` | `EFTSerializationExtensions` | método | `PutEFTProfileHealthInfoValueInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2963` | `EFTSerializationExtensions` | método | `GetEFTProfileHealthInfoValueInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2978` | `EFTSerializationExtensions` | método | `PutEFTProfileMoneyTransferLimitData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:2989` | `EFTSerializationExtensions` | método | `GetEFTProfileMoneyTransferLimitData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3003` | `EFTSerializationExtensions` | método | `PutEFTProfileUnlockedInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3015` | `EFTSerializationExtensions` | método | `GetEFTProfileUnlockedInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3030` | `EFTSerializationExtensions` | método | `PutEFTProfileBanDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3039` | `EFTSerializationExtensions` | método | `GetEFTProfileBanDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3051` | `EFTSerializationExtensions` | método | `PutEFTProfileDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3168` | `EFTSerializationExtensions` | método | `GetEFTProfileDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3278` | `EFTSerializationExtensions` | método | `PutEFTProfileInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3312` | `EFTSerializationExtensions` | método | `GetEFTProfileInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3351` | `EFTSerializationExtensions` | método | `PutEFTProfileSettings` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3364` | `EFTSerializationExtensions` | método | `GetEFTProfileSettings` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3380` | `EFTSerializationExtensions` | método | `PutEFTProfileStatsDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3451` | `EFTSerializationExtensions` | método | `GetEFTProfileStatsDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3510` | `EFTSerializationExtensions` | método | `PutEFTProfileStatsSeparatorDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3533` | `EFTSerializationExtensions` | método | `GetEFTProfileStatsSeparatorDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3550` | `EFTSerializationExtensions` | método | `PutEFTQuestAcceptDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3560` | `EFTSerializationExtensions` | método | `GetEFTQuestAcceptDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3573` | `EFTSerializationExtensions` | método | `PutEFTQuestFinishDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3583` | `EFTSerializationExtensions` | método | `GetEFTQuestFinishDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3596` | `EFTSerializationExtensions` | método | `PutEFTQuestHandoverDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3612` | `EFTSerializationExtensions` | método | `GetEFTQuestHandoverDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3633` | `EFTSerializationExtensions` | método | `PutEFTQuestsQuestStatusData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3655` | `EFTSerializationExtensions` | método | `GetEFTQuestsQuestStatusData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3682` | `EFTSerializationExtensions` | método | `PutEFTRecodableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3690` | `EFTSerializationExtensions` | método | `GetEFTRecodableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3701` | `EFTSerializationExtensions` | método | `PutEFTRemoveOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3711` | `EFTSerializationExtensions` | método | `GetEFTRemoveOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3724` | `EFTSerializationExtensions` | método | `PutEFTRepairableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3733` | `EFTSerializationExtensions` | método | `GetEFTRepairableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3745` | `EFTSerializationExtensions` | método | `PutEFTRepairEnhancementComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3772` | `EFTSerializationExtensions` | método | `GetEFTRepairEnhancementComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3791` | `EFTSerializationExtensions` | método | `PutEFTRepairKitComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3799` | `EFTSerializationExtensions` | método | `GetEFTRepairKitComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3810` | `EFTSerializationExtensions` | método | `PutEFTResourceItemComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3818` | `EFTSerializationExtensions` | método | `GetEFTResourceItemComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3829` | `EFTSerializationExtensions` | método | `PutEFTSceneResourceKey` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3852` | `EFTSerializationExtensions` | método | `GetEFTSceneResourceKey` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3869` | `EFTSerializationExtensions` | método | `PutEFTResourceKey` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3892` | `EFTSerializationExtensions` | método | `GetEFTResourceKey` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3909` | `EFTSerializationExtensions` | método | `PutEFTSetDialogProgressOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3921` | `EFTSerializationExtensions` | método | `GetEFTSetDialogProgressOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3936` | `EFTSerializationExtensions` | método | `PutEFTSetupItemOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3950` | `EFTSerializationExtensions` | método | `GetEFTSetupItemOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3967` | `EFTSerializationExtensions` | método | `PutEFTSetVariableOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3978` | `EFTSerializationExtensions` | método | `GetEFTSetVariableOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:3992` | `EFTSerializationExtensions` | método | `PutEFTShellTemplateDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4000` | `EFTSerializationExtensions` | método | `GetEFTShellTemplateDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4011` | `EFTSerializationExtensions` | método | `PutEFTSightComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4030` | `EFTSerializationExtensions` | método | `GetEFTSightComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4055` | `EFTSerializationExtensions` | método | `PutEFTSkillsDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4072` | `EFTSerializationExtensions` | método | `GetEFTSkillsDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4093` | `EFTSerializationExtensions` | método | `PutEFTSkillsDescriptorMasteringInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4102` | `EFTSerializationExtensions` | método | `GetEFTSkillsDescriptorMasteringInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4114` | `EFTSerializationExtensions` | método | `PutEFTSkillsDescriptorSkillInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4125` | `EFTSerializationExtensions` | método | `GetEFTSkillsDescriptorSkillInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4139` | `EFTSerializationExtensions` | método | `PutEFTSlotDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4148` | `EFTSerializationExtensions` | método | `GetEFTSlotDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4160` | `EFTSerializationExtensions` | método | `PutEFTSlotItemAddressDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4168` | `EFTSerializationExtensions` | método | `GetEFTSlotItemAddressDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4179` | `EFTSerializationExtensions` | método | `PutEFTSplitOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4193` | `EFTSerializationExtensions` | método | `GetEFTSplitOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4210` | `EFTSerializationExtensions` | método | `PutEFTStackSlotDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4223` | `EFTSerializationExtensions` | método | `GetEFTStackSlotDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4241` | `EFTSerializationExtensions` | método | `PutEFTStackSlotItemAddressDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4249` | `EFTSerializationExtensions` | método | `GetEFTStackSlotItemAddressDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4260` | `EFTSerializationExtensions` | método | `PutEFTSwapOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4284` | `EFTSerializationExtensions` | método | `GetEFTSwapOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4310` | `EFTSerializationExtensions` | método | `PutEFTTagComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4319` | `EFTSerializationExtensions` | método | `GetEFTTagComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4331` | `EFTSerializationExtensions` | método | `PutEFTTagOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4343` | `EFTSerializationExtensions` | método | `GetEFTTagOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4358` | `EFTSerializationExtensions` | método | `PutEFTTaskConditionCounterDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4369` | `EFTSerializationExtensions` | método | `GetEFTTaskConditionCounterDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4383` | `EFTSerializationExtensions` | método | `PutEFTThrowOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4405` | `EFTSerializationExtensions` | método | `GetEFTThrowOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4429` | `EFTSerializationExtensions` | método | `PutEFTTogglableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4437` | `EFTSerializationExtensions` | método | `GetEFTTogglableComponentDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4448` | `EFTSerializationExtensions` | método | `PutEFTToggleOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4459` | `EFTSerializationExtensions` | método | `GetEFTToggleOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4473` | `EFTSerializationExtensions` | método | `PutEFTTraderInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4486` | `EFTSerializationExtensions` | método | `GetEFTTraderInfoDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4502` | `EFTSerializationExtensions` | método | `PutEFTTraderServiceAvailabilityData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4530` | `EFTSerializationExtensions` | método | `GetEFTTraderServiceAvailabilityData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4563` | `EFTSerializationExtensions` | método | `PutEFTTransferOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4575` | `EFTSerializationExtensions` | método | `GetEFTTransferOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4590` | `EFTSerializationExtensions` | método | `PutEFTUnbindItemOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4601` | `EFTSerializationExtensions` | método | `GetEFTUnbindItemOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4615` | `EFTSerializationExtensions` | método | `PutEFTUnloadMagOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4625` | `EFTSerializationExtensions` | método | `GetEFTUnloadMagOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4638` | `EFTSerializationExtensions` | método | `PutEFTVictimStats` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4657` | `EFTSerializationExtensions` | método | `GetEFTVictimStats` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4679` | `EFTSerializationExtensions` | método | `PutEFTWeaponRechamberOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4689` | `EFTSerializationExtensions` | método | `GetEFTWeaponRechamberOperationDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4702` | `EFTSerializationExtensions` | método | `PutJsonTypeInsuredProfileItems` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4711` | `EFTSerializationExtensions` | método | `GetJsonTypeInsuredProfileItems` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4723` | `EFTSerializationExtensions` | método | `PutJsonTypePlayerInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4741` | `EFTSerializationExtensions` | método | `GetJsonTypePlayerInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4762` | `EFTSerializationExtensions` | método | `PutWeightedLootPointSpawnPosition` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4773` | `EFTSerializationExtensions` | método | `GetWeightedLootPointSpawnPosition` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4787` | `EFTSerializationExtensions` | método | `PutClassQuaternion` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4798` | `EFTSerializationExtensions` | método | `GetClassQuaternion` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4812` | `EFTSerializationExtensions` | método | `PutClassTransformSync` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4821` | `EFTSerializationExtensions` | método | `GetClassTransformSync` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4833` | `EFTSerializationExtensions` | método | `PutClassVector3` | public static | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:4843` | `EFTSerializationExtensions` | método | `GetClassVector3` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:26` | `FikaSerializationExtensions` | campo | `_bufferWriter` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:27` | `FikaSerializationExtensions` | campo | `_bufferReader` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:34` | `FikaSerializationExtensions` | método | `PutPhysical` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:61` | `FikaSerializationExtensions` | método | `GetPhysical` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:77` | `FikaSerializationExtensions` | método | `PutByteArray` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:92` | `FikaSerializationExtensions` | método | `PutByteArray` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:107` | `FikaSerializationExtensions` | método | `GetByteArray` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:125` | `FikaSerializationExtensions` | método | `CompressAndPutByteArray` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:140` | `FikaSerializationExtensions` | método | `DecompressAndGetByteArray` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:156` | `FikaSerializationExtensions` | método | `PutItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:168` | `FikaSerializationExtensions` | método | `GetItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:178` | `FikaSerializationExtensions` | método | `GetInventoryFromEquipment` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:191` | `FikaSerializationExtensions` | método | `PutItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:203` | `FikaSerializationExtensions` | método | `GetItemDescriptor` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:214` | `FikaSerializationExtensions` | método | `GetAirdropItem` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:235` | `FikaSerializationExtensions` | método | `PutThrowableData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:254` | `FikaSerializationExtensions` | método | `GetThrowableData` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:280` | `FikaSerializationExtensions` | método | `PutProfile` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:292` | `FikaSerializationExtensions` | método | `GetProfile` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:302` | `FikaSerializationExtensions` | método | `PutInteractivesStates` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:317` | `FikaSerializationExtensions` | método | `GetInteractivesStates` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:339` | `FikaSerializationExtensions` | método | `PutLampStates` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:354` | `FikaSerializationExtensions` | método | `GetLampStates` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:370` | `FikaSerializationExtensions` | método | `PutWindowBreakerStates` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:385` | `FikaSerializationExtensions` | método | `GetWindowBreakerStates` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:401` | `FikaSerializationExtensions` | método | `PutMongoID` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:411` | `FikaSerializationExtensions` | método | `GetMongoID` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:429` | `FikaSerializationExtensions` | método | `PutNullableMongoID` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:442` | `FikaSerializationExtensions` | método | `GetNullableMongoID` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:463` | `FikaSerializationExtensions` | método | `TryGetNullableMongoId` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:479` | `FikaSerializationExtensions` | método | `PutTraderService` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:509` | `FikaSerializationExtensions` | método | `GetTraderService` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:544` | `FikaSerializationExtensions` | método | `SerializeHealthInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:553` | `FikaSerializationExtensions` | campo | `standard` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:580` | `FikaSerializationExtensions` | campo | `effectAmount` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:582` | `FikaSerializationExtensions` | campo | `end` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:593` | `FikaSerializationExtensions` | método | `WriteValueInfo` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:605` | `FikaSerializationExtensions` | método | `PutArtilleryStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:617` | `FikaSerializationExtensions` | método | `GetArtilleryStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:632` | `FikaSerializationExtensions` | método | `PutGrenadeStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:651` | `FikaSerializationExtensions` | método | `GetGrenadeStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:677` | `FikaSerializationExtensions` | método | `PutAirplaneDataPacketStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:715` | `FikaSerializationExtensions` | método | `GetAirplaneDataPacketStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:768` | `FikaSerializationExtensions` | método | `PutPlayerInfoPacket` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:797` | `FikaSerializationExtensions` | método | `GetPlayerInfoPacket` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:822` | `FikaSerializationExtensions` | método | `PutWeatherClass` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:852` | `FikaSerializationExtensions` | método | `GetWeatherClass` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:885` | `FikaSerializationExtensions` | método | `PutCorpseSyncPacket` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:902` | `FikaSerializationExtensions` | método | `GetCorpseSyncPacket` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:922` | `FikaSerializationExtensions` | método | `PutRagdollStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:944` | `FikaSerializationExtensions` | método | `GetRagdollStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:974` | `FikaSerializationExtensions` | método | `PutLootSyncStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:993` | `FikaSerializationExtensions` | método | `GetLootSyncStruct` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1021` | `FikaSerializationExtensions` | método | `PutPackedFloat` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1051` | `FikaSerializationExtensions` | método | `GetPackedFloat` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1076` | `FikaSerializationExtensions` | método | `PutPackedInt` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1078` | `FikaSerializationExtensions` | campo | `minTarget` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1079` | `FikaSerializationExtensions` | campo | `maxTarget` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1083` | `FikaSerializationExtensions` | campo | `rangeTarget` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1099` | `FikaSerializationExtensions` | método | `GetPackedInt` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1101` | `FikaSerializationExtensions` | campo | `minValue` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1102` | `FikaSerializationExtensions` | campo | `maxValue` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1106` | `FikaSerializationExtensions` | campo | `rangeInput` | const | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1119` | `FikaSerializationExtensions` | método | `PutHeadRotation` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1130` | `FikaSerializationExtensions` | método | `GetHeadRotation` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1144` | `FikaSerializationExtensions` | método | `PutMovementDirection` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1155` | `FikaSerializationExtensions` | método | `GetMovementDirection` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1175` | `FikaSerializationExtensions` | método | `PutRotation` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1186` | `FikaSerializationExtensions` | método | `PutGameDateTime` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1199` | `FikaSerializationExtensions` | método | `GetGameDateTime` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1218` | `FikaSerializationExtensions` | método | `GetRotation` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1230` | `FikaSerializationExtensions` | método | `PutTimeSpan` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1238` | `FikaSerializationExtensions` | método | `GetTimeSpan` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1244` | `FikaSerializationExtensions` | método | `PutFirearmSubPacket` | public static | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1287` | `FikaSerializationExtensions` | método | `GetRequestSubPacket` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:23` | `FikaRequestHandler` | campo | `_httpClient` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:25` | `FikaRequestHandler` | construtor | `FikaRequestHandler` |  | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:30` | `FikaRequestHandler` | método | `GetPublicIP` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:73` | `FikaRequestHandler` | método | `EncodeBody` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:79` | `FikaRequestHandler` | método | `DecodeBody` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:85` | `FikaRequestHandler` | método | `GetJsonAsync` | private static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:91` | `FikaRequestHandler` | método | `GetJson` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:98` | `FikaRequestHandler` | método | `PostJsonAsync` | private static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:105` | `FikaRequestHandler` | método | `PostJson` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:112` | `FikaRequestHandler` | método | `PutJsonAsync` | private static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:118` | `FikaRequestHandler` | método | `PutJson` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:125` | `FikaRequestHandler` | método | `GetBotDifficulties` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:130` | `FikaRequestHandler` | método | `GetClientConfig` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:135` | `FikaRequestHandler` | método | `GetNatPunchServerConfig` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:140` | `FikaRequestHandler` | método | `GetHeadlessRestartAfterRaidAmount` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:145` | `FikaRequestHandler` | método | `UpdatePing` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:150` | `FikaRequestHandler` | método | `UpdateSetStatus` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:155` | `FikaRequestHandler` | método | `UpdatePlayerSpawn` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:160` | `FikaRequestHandler` | método | `UpdateSetHost` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:165` | `FikaRequestHandler` | método | `RaidLeave` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:170` | `FikaRequestHandler` | método | `RaidJoin` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:175` | `FikaRequestHandler` | método | `UpdateAddPlayer` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:180` | `FikaRequestHandler` | método | `RaidCreate` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:185` | `FikaRequestHandler` | método | `GetHost` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:190` | `FikaRequestHandler` | método | `LocationRaids` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:195` | `FikaRequestHandler` | método | `AvailableReceivers` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:200` | `FikaRequestHandler` | método | `GetRaidSettings` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:205` | `FikaRequestHandler` | método | `GetProfile` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:210` | `FikaRequestHandler` | método | `StartHeadless` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:215` | `FikaRequestHandler` | método | `GetAvailableHeadlesses` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:220` | `FikaRequestHandler` | método | `RegisterPlayer` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:225` | `FikaRequestHandler` | método | `PlayerDied` | public static async | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:230` | `FikaRequestHandler` | método | `CheckServerVersion` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:235` | `FikaRequestHandler` | método | `GetPlayerPresences` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:240` | `FikaRequestHandler` | método | `SetPresence` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:245` | `FikaRequestHandler` | método | `SetAndGetPresence` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:250` | `FikaRequestHandler` | método | `GetServerSettings` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:255` | `FikaRequestHandler` | método | `SaveServerSettings` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs:9` | `AddPlayerRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs:12` | `AddPlayerRequest` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs:15` | `AddPlayerRequest` | campo | `IsSpectator` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs:17` | `AddPlayerRequest` | construtor | `AddPlayerRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:9` | `CurrentSettingsResponse` | campo | `FriendlyFire` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:12` | `CurrentSettingsResponse` | campo | `FreeCam` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:15` | `CurrentSettingsResponse` | campo | `SpectateFreeCam` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:18` | `CurrentSettingsResponse` | campo | `SharedQuestProgression` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:21` | `CurrentSettingsResponse` | campo | `AverageLevel` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:23` | `CurrentSettingsResponse` | construtor | `CurrentSettingsResponse` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:9` | `SetSettingsRequest` | campo | `FriendlyFire` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:12` | `SetSettingsRequest` | campo | `FreeCam` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:15` | `SetSettingsRequest` | campo | `SpectateFreeCam` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:18` | `SetSettingsRequest` | campo | `SharedQuestProgression` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:21` | `SetSettingsRequest` | campo | `AverageLevel` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:23` | `SetSettingsRequest` | construtor | `SetSettingsRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsResponse.cs:9` | `SetSettingsResponse` | campo | `Success` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CheckVersionResponse.cs:9` | `CheckVersionResponse` | campo | `Version` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:11` | `ClientConfigModel` | propriedade | `UseBTR` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:14` | `ClientConfigModel` | propriedade | `FriendlyFire` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:17` | `ClientConfigModel` | propriedade | `DynamicVExfils` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:20` | `ClientConfigModel` | propriedade | `AllowFreeCam` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:23` | `ClientConfigModel` | propriedade | `AllowSpectateFreeCam` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:26` | `ClientConfigModel` | propriedade | `AllowItemSending` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:29` | `ClientConfigModel` | propriedade | `BlacklistedItems` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:32` | `ClientConfigModel` | propriedade | `ForceSaveOnDeath` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:35` | `ClientConfigModel` | propriedade | `UseInertia` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:38` | `ClientConfigModel` | propriedade | `SharedQuestProgression` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:41` | `ClientConfigModel` | propriedade | `CanEditRaidSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:44` | `ClientConfigModel` | propriedade | `EnableTransits` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:47` | `ClientConfigModel` | propriedade | `AnyoneCanStartRaid` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:50` | `ClientConfigModel` | propriedade | `AllowNamePlates` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:53` | `ClientConfigModel` | propriedade | `RandomLabyrinthSpawns` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:56` | `ClientConfigModel` | propriedade | `PMCFoundInRaid` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:59` | `ClientConfigModel` | propriedade | `AllowSpectateBots` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:62` | `ClientConfigModel` | propriedade | `InstantLoad` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:65` | `ClientConfigModel` | propriedade | `FastLoad` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:68` | `ClientConfigModel` | propriedade | `ReviveConfig` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:70` | `ClientConfigModel` | método | `LogValues` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:106` | `ClientReviveConfig` | propriedade | `Enabled` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:109` | `ClientReviveConfig` | propriedade | `HeadshotKills` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:112` | `ClientReviveConfig` | propriedade | `GrenadesKills` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:115` | `ClientReviveConfig` | propriedade | `AllowLooting` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:118` | `ClientReviveConfig` | propriedade | `MaxRevives` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:121` | `ClientReviveConfig` | propriedade | `BleedoutTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:124` | `ClientReviveConfig` | propriedade | `ReviveTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:126` | `ClientReviveConfig` | método | `LogValues` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:10` | `None` | método | `CreateMatch` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:14` | `None` | campo | `RaidCode` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:17` | `None` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:20` | `None` | campo | `ServerGuid` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:23` | `None` | campo | `HostUsername` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:26` | `None` | campo | `Timestamp` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:29` | `None` | campo | `Settings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:32` | `None` | campo | `GameVersion` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:35` | `None` | campo | `Crc32` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:38` | `None` | campo | `Side` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:41` | `None` | campo | `Time` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:44` | `None` | campo | `IsSpectator` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs:47` | `None` | campo | `CustomRaidSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/DownloadProfileResponse.cs:11` | `DownloadProfileResponse` | propriedade | `Profile` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/DownloadProfileResponse.cs:14` | `DownloadProfileResponse` | propriedade | `ModData` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/DownloadProfileResponse.cs:17` | `DownloadProfileResponse` | propriedade | `ErrorMessage` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs:9` | `GetHostRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs:11` | `GetHostRequest` | construtor | `GetHostRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:10` | `GetHostResponse` | campo | `IPs` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:13` | `GetHostResponse` | campo | `ServerGuid` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:16` | `GetHostResponse` | campo | `Port` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:19` | `GetHostResponse` | campo | `NatPunch` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:22` | `GetHostResponse` | campo | `UseFikaNatPunchServer` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:25` | `GetHostResponse` | campo | `IsHeadless` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:27` | `GetHostResponse` | método | `ToString` | public override readonly | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:9` | `GetHostStunRequest` | campo | `RequestType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:12` | `GetHostStunRequest` | campo | `SessionId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:15` | `GetHostStunRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:18` | `GetHostStunRequest` | campo | `StunIp` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:21` | `GetHostStunRequest` | campo | `StunPort` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:23` | `GetHostStunRequest` | construtor | `GetHostStunRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs:7` | `GetHostStunResponse` | campo | `RequestType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs:10` | `GetHostStunResponse` | campo | `SessionId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs:13` | `GetHostStunResponse` | campo | `StunIp` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs:16` | `GetHostStunResponse` | campo | `StunPort` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs:18` | `GetHostStunResponse` | construtor | `GetHostStunResponse` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/AvailableHeadlessClientsRequest.cs:9` | `AvailableHeadlessClientsRequest` | propriedade | `HeadlessSessionID` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/AvailableHeadlessClientsRequest.cs:11` | `AvailableHeadlessClientsRequest` | propriedade | `Alias` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/AvailableHeadlessClientsRequest.cs:13` | `AvailableHeadlessClientsRequest` | construtor | `AvailableHeadlessClientsRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:13` | `StartHeadlessRequest` | propriedade | `HeadlessSessionID` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:16` | `StartHeadlessRequest` | propriedade | `Time` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:19` | `StartHeadlessRequest` | propriedade | `LocationId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:22` | `StartHeadlessRequest` | propriedade | `SpawnPlace` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:25` | `StartHeadlessRequest` | propriedade | `MetabolismDisabled` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:28` | `StartHeadlessRequest` | propriedade | `TimeAndWeatherSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:31` | `StartHeadlessRequest` | propriedade | `BotSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:34` | `StartHeadlessRequest` | propriedade | `WavesSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:37` | `StartHeadlessRequest` | propriedade | `Side` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:40` | `StartHeadlessRequest` | propriedade | `CustomRaidSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:43` | `StartHeadlessRequest` | propriedade | `UseEvent` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessResponse.cs:9` | `StartHeadlessResponse` | propriedade | `MatchId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessResponse.cs:12` | `StartHeadlessResponse` | propriedade | `Error` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinRequest.cs:9` | `MatchJoinRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinRequest.cs:12` | `MatchJoinRequest` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinRequest.cs:14` | `MatchJoinRequest` | construtor | `MatchJoinRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinResponse.cs:9` | `MatchJoinResponse` | campo | `GameVersion` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinResponse.cs:12` | `MatchJoinResponse` | campo | `Crc32` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinResponse.cs:14` | `MatchJoinResponse` | construtor | `MatchJoinResponse` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/ModValidationResponse.cs:9` | `ModValidationResponse` | campo | `Forbidden` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ModValidationResponse.cs:12` | `ModValidationResponse` | campo | `MissingRequired` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/ModValidationResponse.cs:15` | `ModValidationResponse` | campo | `HashMismatch` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs:11` | `NatPunchServerConfigModel` | campo | `Enable` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs:14` | `NatPunchServerConfigModel` | campo | `Port` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs:16` | `NatPunchServerConfigModel` | construtor | `NatPunchServerConfigModel` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs:22` | `NatPunchServerConfigModel` | método | `LogValues` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Models/PingRequest.cs:10` | `PingRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/PingRequest.cs:12` | `PingRequest` | construtor | `PingRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerLeftRequest.cs:10` | `PlayerLeftRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerLeftRequest.cs:13` | `PlayerLeftRequest` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerLeftRequest.cs:15` | `PlayerLeftRequest` | construtor | `PlayerLeftRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs:10` | `PlayerSpawnRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs:13` | `PlayerSpawnRequest` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs:16` | `PlayerSpawnRequest` | campo | `GroupId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs:18` | `PlayerSpawnRequest` | construtor | `PlayerSpawnRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:12` | `FikaPlayerPresence` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:15` | `FikaPlayerPresence` | campo | `Level` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:18` | `FikaPlayerPresence` | campo | `Activity` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:21` | `FikaPlayerPresence` | campo | `ActivityStartedTimestamp` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:24` | `FikaPlayerPresence` | campo | `RaidInformation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:26` | `FikaPlayerPresence` | construtor | `FikaPlayerPresence` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:40` | `RaidInformation` | campo | `Location` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:43` | `RaidInformation` | campo | `Side` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:46` | `RaidInformation` | campo | `Time` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:49` | `RaidInformation` | campo | `Started` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:52` | `RaidInformation` | campo | `MatchId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:54` | `RaidInformation` | construtor | `RaidInformation` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs:11` | `FikaSetPresence` | campo | `Presence` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs:14` | `FikaSetPresence` | campo | `RaidInformation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs:16` | `FikaSetPresence` | construtor | `FikaSetPresence` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs:22` | `FikaSetPresence` | construtor | `FikaSetPresence` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsRequest.cs:10` | `RaidSettingsRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsRequest.cs:12` | `RaidSettingsRequest` | construtor | `RaidSettingsRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs:8` | `None` | método | `RaidSettingsResponse` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs:12` | `None` | campo | `Received` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs:15` | `None` | campo | `MetabolismDisabled` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs:18` | `None` | campo | `CustomRaidSettings` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs:21` | `None` | campo | `PlayersSpawnPlace` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs:24` | `None` | campo | `HourOfDay` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs:27` | `None` | campo | `TimeFlowType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs:9` | `RegisterPlayerRequest` | campo | `Crc` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs:12` | `RegisterPlayerRequest` | campo | `LocationId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs:15` | `RegisterPlayerRequest` | campo | `VariantId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs:17` | `RegisterPlayerRequest` | construtor | `RegisterPlayerRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RestartAfterRaidAmountModel.cs:9` | `RestartAfterRaidAmountModel` | campo | `Amount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/RestartAfterRaidAmountModel.cs:11` | `RestartAfterRaidAmountModel` | construtor | `RestartAfterRaidAmountModel` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:10` | `SetHostRequest` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:13` | `SetHostRequest` | campo | `Ips` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:16` | `SetHostRequest` | campo | `Port` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:19` | `SetHostRequest` | campo | `NatPunch` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:22` | `SetHostRequest` | campo | `UseFikaNatPunchServer` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:25` | `SetHostRequest` | campo | `IsHeadless` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:27` | `SetHostRequest` | construtor | `SetHostRequest` |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetStatusModel.cs:10` | `SetStatusModel` | campo | `ServerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetStatusModel.cs:13` | `SetStatusModel` | campo | `Status` | public | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetStatusModel.cs:15` | `SetStatusModel` | construtor | `SetStatusModel` |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:20` | `FikaNotificationManager` | campo | `_logger` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:21` | `FikaNotificationManager` | campo | `Instance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:29` | `FikaNotificationManager` | propriedade | `Host` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:30` | `FikaNotificationManager` | propriedade | `Url` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:31` | `FikaNotificationManager` | propriedade | `SessionId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:40` | `FikaNotificationManager` | campo | `reconnecting` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:42` | `FikaNotificationManager` | campo | `_webSocket` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:44` | `FikaNotificationManager` | construtor | `FikaNotificationManager` |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:74` | `FikaNotificationManager` | método | `WebSocket_OnError` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:79` | `FikaNotificationManager` | método | `Connect` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:84` | `FikaNotificationManager` | método | `Close` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:89` | `FikaNotificationManager` | método | `WebSocket_OnMessage` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:150` | `FikaNotificationManager` | método | `HandleShutdown` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:158` | `FikaNotificationManager` | método | `HandleAdminMenu` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:166` | `FikaNotificationManager` | método | `HandleNotification` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:171` | `FikaNotificationManager` | método | `ReconnectWebSocket` | private async | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:200` | `FikaNotificationManager` | método | `TestNotification` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/RequesterJoinRaid.cs:5` | `RequesterJoinRaid` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/RequesterJoinRaid.cs:6` | `RequesterJoinRaid` | campo | `MatchId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/StartRaid.cs:7` | `StartRaid` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/StartRaid.cs:9` | `StartRaid` | campo | `StartHeadlessRequest` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:19` | `HeadlessRequesterWebSocket` | campo | `_logger` | private static readonly | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:21` | `HeadlessRequesterWebSocket` | propriedade | `Host` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:22` | `HeadlessRequesterWebSocket` | propriedade | `Url` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:23` | `HeadlessRequesterWebSocket` | propriedade | `SessionId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:32` | `HeadlessRequesterWebSocket` | campo | `_webSocket` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:34` | `HeadlessRequesterWebSocket` | construtor | `HeadlessRequesterWebSocket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:57` | `HeadlessRequesterWebSocket` | método | `WebSocket_OnError` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:62` | `HeadlessRequesterWebSocket` | método | `Connect` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:67` | `HeadlessRequesterWebSocket` | método | `Close` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:72` | `HeadlessRequesterWebSocket` | método | `WebSocket_OnOpen` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:77` | `HeadlessRequesterWebSocket` | método | `WebSocket_OnMessage` | private | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:104` | `HeadlessRequesterWebSocket` | método | `HandleRequesterJoinRaidAsync` | private async | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/HeadlessConnectedNotification.cs:28` | `HeadlessConnectedNotification` | propriedade | `Name` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/OpenAdminMenuNotification.cs:25` | `OpenAdminMenuNotification` | propriedade | `Success` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/PushNotification.cs:26` | `PushNotification` | campo | `NotificationIcon` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/PushNotification.cs:29` | `PushNotification` | campo | `Notification` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs:44` | `ReceivedSentItemNotification` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs:47` | `ReceivedSentItemNotification` | campo | `TargetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs:50` | `ReceivedSentItemNotification` | campo | `ItemName` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs:53` | `ReceivedSentItemNotification` | campo | `StackCount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs:56` | `ReceivedSentItemNotification` | campo | `Multiple` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/StartRaidNotification.cs:41` | `StartRaidNotification` | campo | `Nickname` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/StartRaidNotification.cs:44` | `StartRaidNotification` | campo | `Location` | public | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/StartRaidNotification.cs:47` | `StartRaidNotification` | campo | `RaidTime` | public | |
