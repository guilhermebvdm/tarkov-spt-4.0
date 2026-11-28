# Inventário — FIKA F06

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **25** · Linhas: **3408**
- Tipos: **33**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs` | 208 | ClientHealthController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs` | 211 | ClientInventoryController, ServerOperationStatus | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs` | 115 | ClientInventoryOperationHandler | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs` | 43 | ClientMovementContext | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs` | 292 | ClientQuestController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientRunddansController.cs` | 64 | ClientRunddansController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs` | 400 | — | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientStatisticsManager.cs` | 14 | ClientStatisticsManager | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs` | 170 | ClientTransitController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientViewFilter.cs` | 16 | ClientViewFilter | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs` | 193 | FikaClientGameWorld | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs` | 60 | FikaClientGrenade | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenadeFactory.cs` | 21 | FikaClientGrenadeFactory | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientPhysical.cs` | 26 | FikaClientPhysical | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientSmokeGrenade.cs` | 35 | FikaClientSmokeGrenade | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientStunGrenade.cs` | 35 | FikaClientStunGrenade | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs` | 103 | FikaClientWorld | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs` | 772 | FikaClientFirearmController, CylinderReloadOperation, AmmoPackReloadInternalOneChamberOperation, AmmoPackReloadInternalBoltOpenOperation, DefaultFireOperation, ReloadMagHandler, ReloadCylinderMagazineHandler, ReloadBarrelsHandler, ReloadWithAmmoHandler | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs` | 246 | FikaClientGrenadeController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs` | 125 | FikaClientKnifeController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs` | 52 | FikaClientPortableRangeFinderController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs` | 52 | FikaClientQuickGrenadeController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickKnifeController.cs` | 50 | FikaClientQuickKnifeController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs` | 51 | FikaClientUsableItemController | | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/NoInertiaMovementContext.cs` | 54 | NoInertiaMovementContext | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:14` | class | `ClientHealthController` | public sealed | GClass3010(healthInfo, player, inventoryController, skillManager, aiHealth) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:22` | class | `ClientInventoryController` | public sealed | BaseInventoryController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:201` | struct | `ServerOperationStatus` | public readonly |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:9` | class | `ClientInventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs:7` | class | `ClientMovementContext` | public | MovementContext | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:16` | class | `ClientQuestController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientRunddansController.cs:11` | class | `ClientRunddansController` | public | GClass2286 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientStatisticsManager.cs:5` | class | `ClientStatisticsManager` | public sealed | LocationStatisticsCollectorAbstractClass | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:14` | class | `ClientTransitController` | public | GClass1906 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientViewFilter.cs:7` | class | `ClientViewFilter` | public sealed | ViewFilter | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:20` | class | `FikaClientGameWorld` | public | ClientLocalGameWorld | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:5` | class | `FikaClientGrenade` | public | ObservedGrenade | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenadeFactory.cs:5` | class | `FikaClientGrenadeFactory` | public | GrenadeFactoryClass | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientPhysical.cs:6` | class | `FikaClientPhysical` | public | PlayerPhysicalClass | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientSmokeGrenade.cs:3` | class | `FikaClientSmokeGrenade` | public | ObservedSmokeGrenade | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientStunGrenade.cs:3` | class | `FikaClientStunGrenade` | public | ObservedStunGrenade | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:13` | class | `FikaClientWorld` | public | World | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:17` | class | `FikaClientFirearmController` | public | Player.FirearmController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:571` | class | `CylinderReloadOperation` | private | CylinderReloadOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:593` | class | `AmmoPackReloadInternalOneChamberOperation` | private | AmmoPackReloadInternalOneChamberOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:614` | class | `AmmoPackReloadInternalBoltOpenOperation` | private | AmmoPackReloadInternalBoltOpenOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:635` | class | `DefaultFireOperation` | private | DefaultWeaponOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:698` | class | `ReloadMagHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:716` | class | `ReloadCylinderMagazineHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:738` | class | `ReloadBarrelsHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:756` | class | `ReloadWithAmmoHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:14` | class | `FikaClientGrenadeController` | public | Player.GrenadeHandsController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:17` | class | `FikaClientKnifeController` | public | Player.KnifeController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs:9` | class | `FikaClientPortableRangeFinderController` | public | PortableRangeFinderController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs:12` | class | `FikaClientQuickGrenadeController` | public | EFT.Player.QuickGrenadeThrowHandsController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickKnifeController.cs:15` | class | `FikaClientQuickKnifeController` | public | Player.QuickKnifeKickController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs:9` | class | `FikaClientUsableItemController` | public | UsableItemController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/NoInertiaMovementContext.cs:10` | class | `NoInertiaMovementContext` | public | ClientMovementContext | |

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
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:16` | `ClientHealthController` | propriedade | `ReviveEnabled` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:17` | `ClientHealthController` | propriedade | `Downed` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:26` | `ClientHealthController` | propriedade | `BleedoutTime` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:27` | `ClientHealthController` | propriedade | `ShouldBleedOut` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:29` | `ClientHealthController` | campo | `_maxRevives` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:30` | `ClientHealthController` | campo | `_headshotKills` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:31` | `ClientHealthController` | campo | `_grenadesKills` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:32` | `ClientHealthController` | campo | `_revives` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:33` | `ClientHealthController` | campo | `_bledOut` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:35` | `ClientHealthController` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:45` | `ClientHealthController` | método | `EnableMetabolism` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:54` | `ClientHealthController` | método | `CanBeRevivedByOtherPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:68` | `ClientHealthController` | método | `CheckIfDamageShouldInstantKill` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:83` | `ClientHealthController` | método | `SendNetworkSyncPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:104` | `ClientHealthController` | método | `Revive` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:125` | `ClientHealthController` | método | `BleedOut` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:132` | `ClientHealthController` | método | `TryProcessDownedState` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:179` | `ClientHealthController` | método | `RemoveAllBleedEffects` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:196` | `ClientHealthController` | método | `RestoreBodyPartNoEvents` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:24` | `ClientInventoryController` | propriedade | `FikaPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:33` | `ClientInventoryController` | campo | `_player` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:34` | `ClientInventoryController` | campo | `_clientInventoryOperationHandlerPool` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:36` | `ClientInventoryController` | construtor | `ClientInventoryController` |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:45` | `ClientInventoryController` | propriedade | `PlayerSearchController` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:47` | `ClientInventoryController` | método | `GetTraderServicesDataFromServer` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:68` | `ClientInventoryController` | método | `CallMalfunctionRepaired` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:76` | `ClientInventoryController` | método | `ExecuteStationaryOperation` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:82` | `ClientInventoryController` | método | `vmethod_1` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:87` | `ClientInventoryController` | método | `HandleOperation` | private async | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:100` | `ClientInventoryController` | método | `GetHandler` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:109` | `ClientInventoryController` | método | `ReturnHandler` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:114` | `ClientInventoryController` | método | `RunClientOperation` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:172` | `ClientInventoryController` | método | `HasCultistAmulet` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:189` | `ClientInventoryController` | método | `AddOperationCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:196` | `ClientInventoryController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:203` | `ServerOperationStatus` | campo | `Status` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:204` | `ServerOperationStatus` | campo | `Error` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:207` | `ClientInventoryController` | método | `ClearPool` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:11` | `ClientInventoryOperationHandler` | campo | `InventoryController` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:12` | `ClientInventoryOperationHandler` | campo | `Operation` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:13` | `ClientInventoryOperationHandler` | campo | `Callback` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:15` | `ClientInventoryOperationHandler` | campo | `OperationResult` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:16` | `ClientInventoryOperationHandler` | campo | `ServerStatus` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:18` | `ClientInventoryOperationHandler` | campo | `ExecuteResultDelegate` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:19` | `ClientInventoryOperationHandler` | campo | `HandleResultDelegate` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:20` | `ClientInventoryOperationHandler` | campo | `ServerStatusDelegate` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:22` | `ClientInventoryOperationHandler` | método | `Set` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:29` | `ClientInventoryOperationHandler` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:34` | `ClientInventoryOperationHandler` | construtor | `ClientInventoryOperationHandler` |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:41` | `ClientInventoryOperationHandler` | método | `ReceiveStatusFromServer` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:62` | `ClientInventoryOperationHandler` | método | `ExecuteResult` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:71` | `ClientInventoryOperationHandler` | método | `HandleResult` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:107` | `ClientInventoryOperationHandler` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs:9` | `ClientMovementContext` | campo | `_doGravity` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs:11` | `ClientMovementContext` | método | `Create` | public new static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs:17` | `ClientMovementContext` | método | `Init` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs:29` | `ClientMovementContext` | método | `ApplyGravity` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs:39` | `ClientMovementContext` | método | `SetGravity` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:19` | `ClientQuestController` | campo | `_player` | protected readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:20` | `ClientQuestController` | campo | `_canSendAndReceive` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:21` | `ClientQuestController` | campo | `_isClient` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:22` | `ClientQuestController` | campo | `_sendQuestSync` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:27` | `ClientQuestController` | método | `LateInit` | public virtual | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:34` | `ClientQuestController` | método | `ToggleSend` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:39` | `ClientQuestController` | método | `InventoryController_AddItemEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:59` | `ClientQuestController` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:67` | `ClientQuestController` | método | `Player_OnSpecialPlaceVisited` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:83` | `ClientQuestController` | método | `Profile_OnItemZoneDropped` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:100` | `ClientQuestController` | método | `OnConditionValueChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:126` | `ClientQuestController` | método | `FinishQuest` | public override async | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:158` | `ClientQuestController` | método | `HandoverItem` | public override async | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:202` | `ClientQuestController` | método | `ReceiveReconnectQuestSync` | internal | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:232` | `ClientQuestController` | método | `LootReconnectQuestItem` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:275` | `ClientQuestController` | método | `QuestConditionValueChanged` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientRunddansController.cs:13` | `ClientRunddansController` | construtor | `ClientRunddansController` |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientRunddansController.cs:19` | `ClientRunddansController` | método | `HandleWeather` | public async | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientRunddansController.cs:52` | `ClientRunddansController` | método | `DestroyItem` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:14` | `None` | método | `ClientSharedQuestController` | public sealed | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:17` | `None` | campo | `_lastFromNetwork` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:18` | `None` | campo | `_acceptedTypes` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:19` | `None` | campo | `_lootedTemplateIds` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:21` | `None` | campo | `_isItemBeingDropped` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:23` | `None` | método | `Init` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:62` | `None` | método | `LateInit` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:71` | `None` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:77` | `None` | método | `Shared_Profile_OnItemZoneDropped` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:96` | `None` | método | `OnConditionValueChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:112` | `None` | método | `ContainsAcceptedType` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:117` | `None` | método | `AddNetworkId` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:125` | `None` | método | `AddLootedTemplateId` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:133` | `None` | método | `CheckForTemplateId` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:138` | `None` | método | `ToggleQuestSharing` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:143` | `None` | método | `SendQuestPacket` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:174` | `None` | método | `ReceiveQuestPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:219` | `None` | método | `ReceiveQuestItemPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:251` | `None` | método | `ReceiveQuestDropItemPacket` | internal | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:305` | `None` | método | `IsQuestActive` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:310` | `None` | método | `HasQuestForItem` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs:375` | `None` | método | `ValidateQuestType` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientStatisticsManager.cs:7` | `ClientStatisticsManager` | método | `ShowStatNotification` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:16` | `ClientTransitController` | construtor | `ClientTransitController` |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:36` | `ClientTransitController` | método | `ReEnablePoints` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:44` | `ClientTransitController` | método | `OnInitEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:62` | `ClientTransitController` | propriedade | `InteractPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:64` | `ClientTransitController` | campo | `_localRaidSettings` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:66` | `ClientTransitController` | método | `OnClientPlayerEnter` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:79` | `ClientTransitController` | método | `OnClientPlayerExit` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:84` | `ClientTransitController` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:90` | `ClientTransitController` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:97` | `ClientTransitController` | método | `HandleClientExtract` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:154` | `ClientTransitController` | método | `UpdateTimers` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:22` | `FikaClientGameWorld` | propriedade | `FikaClientWorld` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:23` | `FikaClientGameWorld` | propriedade | `TurnableDict` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:25` | `FikaClientGameWorld` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:41` | `FikaClientGameWorld` | método | `ShotDelegate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:76` | `FikaClientGameWorld` | método | `CreateGrenadeFactory` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:81` | `FikaClientGameWorld` | método | `PlayerTick` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:97` | `FikaClientGameWorld` | método | `AfterPlayerTick` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:102` | `FikaClientGameWorld` | método | `vmethod_1` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:107` | `FikaClientGameWorld` | método | `InitAirdrop` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:112` | `FikaClientGameWorld` | método | `SyncObjectProcessorFactory` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:121` | `FikaClientGameWorld` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:136` | `FikaClientGameWorld` | método | `PlantTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:141` | `FikaClientGameWorld` | método | `TriggerTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:146` | `FikaClientGameWorld` | método | `DeActivateTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:151` | `FikaClientGameWorld` | método | `CreateReconnectQuestItem` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:7` | `FikaClientGrenade` | campo | `_smoothSpeed` | private const | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:9` | `FikaClientGrenade` | campo | `_packet` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:10` | `FikaClientGrenade` | campo | `_hasPacket` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:12` | `FikaClientGrenade` | campo | `_interpolationRoutine` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:14` | `FikaClientGrenade` | método | `ApplyNetPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:33` | `FikaClientGrenade` | método | `SmoothingCoroutine` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenadeFactory.cs:7` | `FikaClientGrenadeFactory` | método | `AddGrenade` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenadeFactory.cs:12` | `FikaClientGrenadeFactory` | método | `AddSmokeGrenade` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenadeFactory.cs:17` | `FikaClientGrenadeFactory` | método | `AddStunGrenade` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientPhysical.cs:8` | `FikaClientPhysical` | método | `Init` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientSmokeGrenade.cs:5` | `FikaClientSmokeGrenade` | campo | `_smoothSpeed` | private const | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientSmokeGrenade.cs:7` | `FikaClientSmokeGrenade` | método | `ApplyNetPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientStunGrenade.cs:5` | `FikaClientStunGrenade` | campo | `_smoothSpeed` | private const | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientStunGrenade.cs:7` | `FikaClientStunGrenade` | método | `ApplyNetPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:15` | `FikaClientWorld` | campo | `LootSyncPackets` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:16` | `FikaClientWorld` | campo | `SyncObjectPackets` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:17` | `FikaClientWorld` | campo | `WorldPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:19` | `FikaClientWorld` | campo | `_clientGameWorld` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:20` | `FikaClientWorld` | campo | `_client` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:21` | `FikaClientWorld` | campo | `_hasCriticalData` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:23` | `FikaClientWorld` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:41` | `FikaClientWorld` | método | `Update` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:47` | `FikaClientWorld` | método | `AddLootSyncStruct` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:63` | `FikaClientWorld` | método | `SetCritical` | internal | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:68` | `FikaClientWorld` | método | `LateUpdate` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:79` | `FikaClientWorld` | método | `UpdateLootItems` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:95` | `FikaClientWorld` | método | `SubscribeToBorderZones` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:19` | `FikaClientFirearmController` | campo | `_fikaPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:20` | `FikaClientFirearmController` | campo | `_packet` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:21` | `FikaClientFirearmController` | campo | `_isClient` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:22` | `FikaClientFirearmController` | campo | `_isGrenadeLauncher` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:24` | `FikaClientFirearmController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:37` | `FikaClientFirearmController` | método | `SendLightStates` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:44` | `FikaClientFirearmController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:50` | `FikaClientFirearmController` | método | `SendCompassState` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:60` | `FikaClientFirearmController` | método | `Destroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:66` | `FikaClientFirearmController` | método | `SetWeaponOverlapValue` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:72` | `FikaClientFirearmController` | método | `WeaponOverlapping` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:78` | `FikaClientFirearmController` | método | `GetOperationFactoryDelegates` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:87` | `FikaClientFirearmController` | método | `OnPlayerDead` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:96` | `FikaClientFirearmController` | método | `CanStartReload` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:106` | `FikaClientFirearmController` | método | `CanPressTrigger` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:116` | `FikaClientFirearmController` | método | `Weapon1` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:129` | `FikaClientFirearmController` | método | `Weapon2` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:134` | `FikaClientFirearmController` | método | `Weapon3` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:163` | `FikaClientFirearmController` | método | `ToggleBipod` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:174` | `FikaClientFirearmController` | método | `CheckChamber` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:185` | `FikaClientFirearmController` | método | `CheckAmmo` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:196` | `FikaClientFirearmController` | método | `ChangeFireMode` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:208` | `FikaClientFirearmController` | método | `ChangeAimingMode` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:216` | `FikaClientFirearmController` | método | `SetAim` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:229` | `FikaClientFirearmController` | método | `AimingChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:240` | `FikaClientFirearmController` | método | `CheckFireMode` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:252` | `FikaClientFirearmController` | método | `DryShot` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:260` | `FikaClientFirearmController` | método | `ExamineWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:271` | `FikaClientFirearmController` | método | `InitiateShot` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:308` | `FikaClientFirearmController` | método | `QuickReloadMag` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:322` | `FikaClientFirearmController` | método | `ReloadBarrels` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:334` | `FikaClientFirearmController` | método | `ReloadCylinderMagazine` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:356` | `FikaClientFirearmController` | método | `ReloadGrenadeLauncher` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:372` | `FikaClientFirearmController` | método | `ReloadMag` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:390` | `FikaClientFirearmController` | método | `ReloadWithAmmo` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:406` | `FikaClientFirearmController` | método | `SetLightsState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:418` | `FikaClientFirearmController` | método | `SetScopeMode` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:423` | `FikaClientFirearmController` | método | `OpticCalibrationSwitchUp` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:429` | `FikaClientFirearmController` | método | `OpticCalibrationSwitchDown` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:435` | `FikaClientFirearmController` | método | `SendScopeStates` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:447` | `FikaClientFirearmController` | método | `ShotMisfired` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:477` | `FikaClientFirearmController` | método | `ToggleLauncher` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:488` | `FikaClientFirearmController` | método | `Loot` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:495` | `FikaClientFirearmController` | método | `SetInventoryOpened` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:503` | `FikaClientFirearmController` | método | `ChangeLeftStance` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:511` | `FikaClientFirearmController` | método | `SendStartOneShotFire` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:518` | `FikaClientFirearmController` | método | `CreateFlareShot` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:526` | `FikaClientFirearmController` | método | `CreateRocketShot` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:534` | `FikaClientFirearmController` | método | `SendAbortReloadPacket` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:541` | `FikaClientFirearmController` | método | `RollCylinder` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:555` | `FikaClientFirearmController` | método | `SendEndReloadPacket` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:565` | `FikaClientFirearmController` | método | `SendBoltActionReloadPacket` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:573` | `CylinderReloadOperation` | método | `SetTriggerPressed` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:583` | `CylinderReloadOperation` | método | `SwitchToIdle` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:590` | `CylinderReloadOperation` | campo | `coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:595` | `AmmoPackReloadInternalOneChamberOperation` | método | `SetTriggerPressed` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:605` | `AmmoPackReloadInternalOneChamberOperation` | método | `SwitchToIdle` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:611` | `AmmoPackReloadInternalOneChamberOperation` | campo | `_coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:616` | `AmmoPackReloadInternalBoltOpenOperation` | método | `SetTriggerPressed` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:626` | `AmmoPackReloadInternalBoltOpenOperation` | método | `SwitchToIdle` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:632` | `AmmoPackReloadInternalBoltOpenOperation` | campo | `_coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:637` | `DefaultFireOperation` | método | `Start` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:643` | `DefaultFireOperation` | método | `SetTriggerPressed` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:649` | `DefaultFireOperation` | método | `SetInventoryOpened` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:655` | `DefaultFireOperation` | método | `ReloadMag` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:661` | `DefaultFireOperation` | método | `QuickReloadMag` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:667` | `DefaultFireOperation` | método | `ReloadWithAmmo` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:673` | `DefaultFireOperation` | método | `ReloadCylinderMagazine` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:679` | `DefaultFireOperation` | método | `SendBoltActionReloadPacket` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:688` | `DefaultFireOperation` | método | `Reset` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:694` | `DefaultFireOperation` | campo | `_coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:695` | `DefaultFireOperation` | campo | `_hasSent` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:700` | `ReloadMagHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:701` | `ReloadMagHandler` | campo | `_coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:702` | `ReloadMagHandler` | campo | `_gridItemAddress` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:703` | `ReloadMagHandler` | campo | `_magazine` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:705` | `ReloadMagHandler` | método | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:718` | `ReloadCylinderMagazineHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:719` | `ReloadCylinderMagazineHandler` | campo | `_coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:720` | `ReloadCylinderMagazineHandler` | campo | `QuickReload` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:721` | `ReloadCylinderMagazineHandler` | campo | `_ammoIds` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:722` | `ReloadCylinderMagazineHandler` | campo | `ShellsIndexes` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:723` | `ReloadCylinderMagazineHandler` | campo | `_cylinderMagazine` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:725` | `ReloadCylinderMagazineHandler` | método | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:740` | `ReloadBarrelsHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:741` | `ReloadBarrelsHandler` | campo | `_coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:742` | `ReloadBarrelsHandler` | campo | `_placeToPutContainedAmmoMagazine` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:743` | `ReloadBarrelsHandler` | campo | `_ammoPack` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:745` | `ReloadBarrelsHandler` | método | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:758` | `ReloadWithAmmoHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:759` | `ReloadWithAmmoHandler` | campo | `_coopClientFirearmController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:760` | `ReloadWithAmmoHandler` | campo | `_ammoIds` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:762` | `ReloadWithAmmoHandler` | método | `Process` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:16` | `FikaClientGrenadeController` | campo | `_fikaPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:17` | `FikaClientGrenadeController` | campo | `_isClient` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:18` | `FikaClientGrenadeController` | campo | `_packet` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:20` | `FikaClientGrenadeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:32` | `FikaClientGrenadeController` | método | `Destroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:38` | `FikaClientGrenadeController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:44` | `FikaClientGrenadeController` | método | `SendCompassState` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:54` | `FikaClientGrenadeController` | método | `CanThrow` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:64` | `FikaClientGrenadeController` | método | `ExamineWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:82` | `FikaClientGrenadeController` | método | `HighThrow` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:100` | `FikaClientGrenadeController` | método | `LowThrow` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:118` | `FikaClientGrenadeController` | método | `PullRingForHighThrow` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:136` | `FikaClientGrenadeController` | método | `PullRingForLowThrow` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:154` | `FikaClientGrenadeController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:172` | `FikaClientGrenadeController` | método | `PlantTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:190` | `FikaClientGrenadeController` | método | `ChangeFireMode` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:240` | `FikaClientGrenadeController` | método | `ActualDrop` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:19` | `FikaClientKnifeController` | campo | `_fikaPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:20` | `FikaClientKnifeController` | campo | `_packet` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:22` | `FikaClientKnifeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:33` | `FikaClientKnifeController` | método | `Destroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:39` | `FikaClientKnifeController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:45` | `FikaClientKnifeController` | método | `SendCompassState` | public | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:55` | `FikaClientKnifeController` | método | `ExamineWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:64` | `FikaClientKnifeController` | método | `MakeKnifeKick` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:78` | `FikaClientKnifeController` | método | `MakeAlternativeKick` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:92` | `FikaClientKnifeController` | método | `BrakeCombo` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:101` | `FikaClientKnifeController` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs:11` | `FikaClientPortableRangeFinderController` | campo | `_fikaPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs:13` | `FikaClientPortableRangeFinderController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs:20` | `FikaClientPortableRangeFinderController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs:28` | `FikaClientPortableRangeFinderController` | método | `ExamineWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs:40` | `FikaClientPortableRangeFinderController` | método | `SetAim` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs:14` | `FikaClientQuickGrenadeController` | campo | `_fikaPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs:15` | `FikaClientQuickGrenadeController` | campo | `_packet` | private | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs:17` | `FikaClientQuickGrenadeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs:28` | `FikaClientQuickGrenadeController` | método | `Destroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs:34` | `FikaClientQuickGrenadeController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickKnifeController.cs:17` | `FikaClientQuickKnifeController` | campo | `_fikaPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickKnifeController.cs:19` | `FikaClientQuickKnifeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickKnifeController.cs:26` | `FikaClientQuickKnifeController` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs:11` | `FikaClientUsableItemController` | campo | `_fikaPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs:13` | `FikaClientUsableItemController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs:20` | `FikaClientUsableItemController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs:28` | `FikaClientUsableItemController` | método | `ExamineWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs:40` | `FikaClientUsableItemController` | método | `SetAim` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/NoInertiaMovementContext.cs:12` | `NoInertiaMovementContext` | método | `Create` | public new static | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/NoInertiaMovementContext.cs:18` | `NoInertiaMovementContext` | método | `Init` | public override | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/NoInertiaMovementContext.cs:26` | `NoInertiaMovementContext` | método | `WeightRelatedValuesUpdated` | public override | |
