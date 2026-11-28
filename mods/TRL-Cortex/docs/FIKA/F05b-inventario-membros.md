# Inventário — FIKA F05b

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **17** · Linhas: **2807**
- Tipos: **30**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/FikaObservedGrenade.cs` | 5 | FikaObservedGrenade | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs` | 40 | ObservedEmptyHandsController | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs` | 876 | ObservedFirearmController, ObservedIdleOperation, ObservedThrowPatronOperation1, ObservedThrowPatronOperation2, ObservedThrowPatronOperation3, ObservedThrowPatronOperation4 | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs` | 132 | ObservedGrenadeController, ObservedTripwireState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs` | 53 | ObservedKnifeController | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs` | 223 | ObservedMedsController, ObservedMedsOperation | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs` | 63 | ObservedQuickGrenadeController | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs` | 73 | ObservedQuickKnifeController, ObservedQuickKnifeOperation | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs` | 53 | ObservedQuickUseItemController, ObservedQuickUseItemControllerOperation | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs` | 81 | ObservedCorpseCulling | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs` | 146 | ObservedHealthController, EffectHandler | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs` | 322 | ObservedInventoryController | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs` | 357 | ObservedMovementContext, StationaryHandler | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs` | 257 | ObservedQuestController, QuestInformation, ZoneDropInformation | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs` | 32 | ObservedState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs` | 76 | ObservedStatisticsManager | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedViewFilter.cs` | 18 | ObservedViewFilter | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/FikaObservedGrenade.cs:5` | class | `FikaObservedGrenade` | public sealed | Grenade; | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:8` | class | `ObservedEmptyHandsController` | internal sealed | Player.EmptyHandsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:17` | class | `ObservedFirearmController` | public sealed | FirearmController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:825` | class | `ObservedIdleOperation` | private | GClass2037(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:833` | class | `ObservedThrowPatronOperation1` | private | MutliBarrelReloadOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:844` | class | `ObservedThrowPatronOperation2` | private | SingleBarrelReloadOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:855` | class | `ObservedThrowPatronOperation3` | private | FixMalfunctionOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:866` | class | `ObservedThrowPatronOperation4` | private | RechamberOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:12` | class | `ObservedGrenadeController` | internal sealed | Player.GrenadeHandsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:89` | class | `ObservedTripwireState` | public sealed | Player.GrenadeHandsController.TripwireStateManagerClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs:13` | class | `ObservedKnifeController` | internal | Player.KnifeController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:14` | class | `ObservedMedsController` | internal sealed | Player.MedsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:127` | class | `ObservedMedsOperation` | private sealed | ObservedMedsControllerClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:11` | class | `ObservedQuickGrenadeController` | internal sealed | Player.QuickGrenadeThrowHandsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:15` | class | `ObservedQuickKnifeController` | internal sealed | Player.QuickKnifeKickController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:60` | class | `ObservedQuickKnifeOperation` | public sealed | Class1290(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:9` | class | `ObservedQuickUseItemController` | public sealed | Player.QuickUseItemController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:32` | class | `ObservedQuickUseItemControllerOperation` | public sealed | GClass2058(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:8` | class | `ObservedCorpseCulling` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:12` | class | `ObservedHealthController` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:126` | class | `EffectHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:15` | class | `ObservedInventoryController` | public sealed | Player.PlayerInventoryController, Interface18 | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:11` | class | `ObservedMovementContext` | public | MovementContext | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:338` | class | `StationaryHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:12` | class | `ObservedQuestController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:245` | class | `QuestInformation` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:252` | class | `ZoneDropInformation` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:3` | class | `ObservedState` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:13` | class | `ObservedStatisticsManager` | public sealed | IStatisticsManager | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedViewFilter.cs:7` | class | `ObservedViewFilter` | public sealed | ViewFilter | |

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
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:10` | `ObservedEmptyHandsController` | campo | `_observedPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:12` | `ObservedEmptyHandsController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:19` | `ObservedEmptyHandsController` | método | `CanChangeCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:24` | `ObservedEmptyHandsController` | método | `OnCanUsePropChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:29` | `ObservedEmptyHandsController` | método | `SetCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:34` | `ObservedEmptyHandsController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:34` | `ObservedFirearmController` | propriedade | `IsRevolver` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:36` | `ObservedFirearmController` | campo | `_observedPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:37` | `ObservedFirearmController` | campo | `_triggerPressed` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:38` | `ObservedFirearmController` | campo | `_needsReset` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:39` | `ObservedFirearmController` | campo | `_lastFireTime` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:40` | `ObservedFirearmController` | campo | `_overlapCounter` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:41` | `ObservedFirearmController` | campo | `_hasFired` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:42` | `ObservedFirearmController` | campo | `_weaponPrefab` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:43` | `ObservedFirearmController` | campo | `_weaponManager` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:44` | `ObservedFirearmController` | campo | `_underBarrelManager` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:45` | `ObservedFirearmController` | campo | `_boltActionReload` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:46` | `ObservedFirearmController` | campo | `_isThrowingPatron` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:47` | `ObservedFirearmController` | campo | `_stationaryWeapon` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:79` | `ObservedFirearmController` | método | `GetOperationFactoryDelegates` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:92` | `ObservedFirearmController` | método | `ThrowPatron1` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:97` | `ObservedFirearmController` | método | `ThrowPatron2` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:102` | `ObservedFirearmController` | método | `ThrowPatron3` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:107` | `ObservedFirearmController` | método | `ThrowPatron4` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:112` | `ObservedFirearmController` | método | `Idle1` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:117` | `ObservedFirearmController` | método | `Start` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:131` | `ObservedFirearmController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:138` | `ObservedFirearmController` | método | `CanStartReload` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:143` | `ObservedFirearmController` | método | `IsInInteractionStrictCheck` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:148` | `ObservedFirearmController` | método | `SetAim` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:154` | `ObservedFirearmController` | método | `SetObservedAim` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:164` | `ObservedFirearmController` | método | `ManualUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:183` | `ObservedFirearmController` | método | `ReloadMag` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:189` | `ObservedFirearmController` | método | `QuickReloadMag` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:194` | `ObservedFirearmController` | método | `ReloadGrenadeLauncher` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:199` | `ObservedFirearmController` | método | `ReloadCylinderMagazine` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:209` | `ObservedFirearmController` | método | `ReloadWithAmmo` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:220` | `ObservedFirearmController` | método | `ReloadBarrels` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:228` | `ObservedFirearmController` | método | `WeaponOverlapping` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:255` | `ObservedFirearmController` | método | `ObservedOverlapView` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:271` | `ObservedFirearmController` | método | `OnPlayerDead` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:297` | `ObservedFirearmController` | método | `IEventsConsumerOnShellEject` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:323` | `ObservedFirearmController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:330` | `ObservedFirearmController` | método | `BreakFiringLoop` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:344` | `ObservedFirearmController` | método | `SetScopeMode` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:350` | `ObservedFirearmController` | método | `AdjustShotVectors` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:355` | `ObservedFirearmController` | método | `CanChangeCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:360` | `ObservedFirearmController` | método | `CanRemove` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:365` | `ObservedFirearmController` | método | `OnCanUsePropChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:370` | `ObservedFirearmController` | método | `SetCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:375` | `ObservedFirearmController` | método | `ToggleBipod` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:386` | `ObservedFirearmController` | método | `HandleRocketShot` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:400` | `ObservedFirearmController` | método | `HandleShotInfoPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:515` | `ObservedFirearmController` | método | `HandleObservedDryShot` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:544` | `ObservedFirearmController` | método | `HandleRevolverShot` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:607` | `ObservedFirearmController` | método | `HandleObservedShot` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:743` | `ObservedFirearmController` | método | `SetMalfAndDurability` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:757` | `ObservedFirearmController` | método | `HandleBarrelOnlyShot` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:775` | `ObservedFirearmController` | método | `HandleObservedBoltAction` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:783` | `ObservedFirearmController` | método | `FindAmmoByIds` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:798` | `ObservedFirearmController` | método | `HandleShellEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:827` | `ObservedIdleOperation` | método | `ProcessRemoveOneOffWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:835` | `ObservedThrowPatronOperation1` | campo | `_observedController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:837` | `ObservedThrowPatronOperation1` | método | `Start` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:846` | `ObservedThrowPatronOperation2` | campo | `_observedController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:848` | `ObservedThrowPatronOperation2` | método | `Start` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:857` | `ObservedThrowPatronOperation3` | campo | `_observedController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:859` | `ObservedThrowPatronOperation3` | método | `Start` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:868` | `ObservedThrowPatronOperation4` | campo | `_observedController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:870` | `ObservedThrowPatronOperation4` | método | `Start` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:14` | `ObservedGrenadeController` | campo | `_observedPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:16` | `ObservedGrenadeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:23` | `ObservedGrenadeController` | método | `GetOperationFactoryDelegates` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:30` | `ObservedGrenadeController` | método | `Grenade1` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:35` | `ObservedGrenadeController` | método | `CanChangeCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:40` | `ObservedGrenadeController` | método | `CanRemove` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:45` | `ObservedGrenadeController` | método | `OnCanUsePropChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:50` | `ObservedGrenadeController` | método | `SetCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:55` | `ObservedGrenadeController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:70` | `ObservedGrenadeController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:83` | `ObservedGrenadeController` | método | `SpawnGrenade` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:91` | `ObservedTripwireState` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:93` | `ObservedTripwireState` | método | `Start` | public new | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:101` | `ObservedTripwireState` | método | `OnIdleStartAction` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:106` | `ObservedTripwireState` | método | `OnEnd` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:111` | `ObservedTripwireState` | método | `HandleFireInput` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:116` | `ObservedTripwireState` | método | `HandleAltFireInput` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:122` | `ObservedTripwireState` | método | `Execute` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:127` | `ObservedTripwireState` | método | `PlantTripwire` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs:15` | `ObservedKnifeController` | campo | `_observedPlayer` | protected | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs:17` | `ObservedKnifeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs:24` | `ObservedKnifeController` | método | `CompassStateHandler` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs:31` | `ObservedKnifeController` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:16` | `ObservedMedsController` | campo | `_fikaPlayer` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:17` | `ObservedMedsController` | campo | `_animation` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:19` | `ObservedMedsController` | campo | `_onOutUseAction` | private readonly static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:30` | `ObservedMedsController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:40` | `ObservedMedsController` | método | `GetOperationFactoryDelegates` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:54` | `ObservedMedsController` | método | `Spawn` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:61` | `ObservedMedsController` | método | `Destroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:71` | `ObservedMedsController` | método | `OnPlayerDead` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:81` | `ObservedMedsController` | método | `Drop` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:86` | `ObservedMedsController` | método | `DropController` | private async | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:97` | `ObservedMedsController` | método | `GetObservedMedsOperation` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:102` | `ObservedMedsController` | método | `CanChangeCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:107` | `ObservedMedsController` | método | `OnCanUsePropChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:112` | `ObservedMedsController` | método | `SetCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:117` | `ObservedMedsController` | método | `FastForwardCurrentState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:122` | `ObservedMedsController` | método | `IEventsConsumerOnWeapOut` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:129` | `ObservedMedsOperation` | campo | `_observedMedsController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:130` | `ObservedMedsOperation` | campo | `_animation` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:131` | `ObservedMedsOperation` | campo | `_destroyRequested` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:133` | `ObservedMedsOperation` | método | `ObservedStart` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:145` | `ObservedMedsOperation` | método | `ObservedMedsController_OnOutUseEvent` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:154` | `ObservedMedsOperation` | método | `HealthController_EffectRemovedEvent` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:196` | `ObservedMedsOperation` | método | `HideObservedWeapon` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:205` | `ObservedMedsOperation` | método | `HideObservedWeaponComplete` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:210` | `ObservedMedsOperation` | método | `FastForwardObserved` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:218` | `ObservedMedsOperation` | método | `RequestDestroy` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:13` | `ObservedQuickGrenadeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:18` | `ObservedQuickGrenadeController` | método | `CanChangeCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:23` | `ObservedQuickGrenadeController` | método | `CanRemove` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:28` | `ObservedQuickGrenadeController` | método | `OnCanUsePropChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:33` | `ObservedQuickGrenadeController` | método | `SetCompassState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:46` | `ObservedQuickGrenadeController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:59` | `ObservedQuickGrenadeController` | método | `SpawnGrenade` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:17` | `ObservedQuickKnifeController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:22` | `ObservedQuickKnifeController` | método | `GetOperationFactoryDelegates` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:32` | `ObservedQuickKnifeController` | método | `CreateObservedQuickKnifeOperation` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:37` | `ObservedQuickKnifeController` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:62` | `ObservedQuickKnifeOperation` | método | `HideWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:11` | `ObservedQuickUseItemController` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:16` | `ObservedQuickUseItemController` | método | `GetOperationFactoryDelegates` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:27` | `ObservedQuickUseItemController` | método | `CreateObservedQuickUseItemControllerOperation` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:37` | `ObservedQuickUseItemControllerOperation` | método | `OnUseAction` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:10` | `ObservedCorpseCulling` | campo | `IsVisible` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:12` | `ObservedCorpseCulling` | campo | `_observedPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:13` | `ObservedCorpseCulling` | campo | `_observedCorpse` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:14` | `ObservedCorpseCulling` | campo | `_renderers` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:15` | `ObservedCorpseCulling` | campo | `_gClass999` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:16` | `ObservedCorpseCulling` | campo | `_ragdollDone` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:17` | `ObservedCorpseCulling` | campo | `_localVisible` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:19` | `ObservedCorpseCulling` | construtor | `ObservedCorpseCulling` |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:30` | `ObservedCorpseCulling` | método | `ManualUpdate` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:47` | `ObservedCorpseCulling` | método | `ChangeVisibility` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:52` | `ObservedCorpseCulling` | método | `ChangeRendererState` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:73` | `ObservedCorpseCulling` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:23` | `ObservedHealthController` | método | `ApplyItem` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:28` | `ObservedHealthController` | método | `ApplyItem` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:33` | `ObservedHealthController` | método | `CancelApplyingItem` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:38` | `ObservedHealthController` | método | `PauseAllEffects` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:56` | `ObservedHealthController` | método | `Store` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:128` | `EffectHandler` | campo | `_healthController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:129` | `EffectHandler` | campo | `PausedEffects` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:130` | `EffectHandler` | campo | `PausedEffectsInfo` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:132` | `EffectHandler` | método | `UnpauseEffects` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:17` | `ObservedInventoryController` | campo | `_setInHandsCallbackField` | private readonly static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:20` | `ObservedInventoryController` | campo | `_searchController` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:21` | `ObservedInventoryController` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:39` | `ObservedInventoryController` | construtor | `ObservedInventoryController` |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:47` | `ObservedInventoryController` | método | `AddDiscardLimits` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:52` | `ObservedInventoryController` | método | `GetItemsOverDiscardLimit` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:57` | `ObservedInventoryController` | método | `HasDiscardLimit` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:63` | `ObservedInventoryController` | método | `TryThrowItem` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:69` | `ObservedInventoryController` | método | `CheckItemAction` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:208` | `ObservedInventoryController` | método | `CheckOverLimit` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:214` | `ObservedInventoryController` | método | `IsLimitedAtAddress` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:219` | `ObservedInventoryController` | método | `IsLimitedAtAddress` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:225` | `ObservedInventoryController` | método | `StrictCheckMagazine` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:230` | `ObservedInventoryController` | método | `OnAmmoLoadedCall` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:235` | `ObservedInventoryController` | método | `OnAmmoUnloadedCall` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:240` | `ObservedInventoryController` | método | `OnMagazineCheckCall` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:245` | `ObservedInventoryController` | método | `IsInventoryBlocked` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:250` | `ObservedInventoryController` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:255` | `ObservedInventoryController` | método | `vmethod_2` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:260` | `ObservedInventoryController` | método | `InProcess` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:276` | `ObservedInventoryController` | método | `HandleInProcess` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:307` | `ObservedInventoryController` | método | `GetTraderServicesDataFromServer` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:312` | `ObservedInventoryController` | método | `SetNewID` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:56` | `ObservedMovementContext` | propriedade | `StateLocksInventory` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:58` | `ObservedMovementContext` | método | `ApplyApproachMotion` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:63` | `ObservedMovementContext` | método | `DirectApplyMotion` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:84` | `ObservedMovementContext` | método | `Flash` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:89` | `ObservedMovementContext` | método | `LimitMotionXZ` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:94` | `ObservedMovementContext` | método | `LimitProneMotion` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:99` | `ObservedMovementContext` | método | `ApplyGravity` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:104` | `ObservedMovementContext` | método | `CanRoll` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:109` | `ObservedMovementContext` | método | `CanStandAt` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:114` | `ObservedMovementContext` | método | `HasGround` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:119` | `ObservedMovementContext` | método | `HeadBump` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:124` | `ObservedMovementContext` | método | `OnControllerColliderHit` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:129` | `ObservedMovementContext` | método | `OverlapOrHasNoGround` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:134` | `ObservedMovementContext` | método | `ProjectMotionToSurface` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:139` | `ObservedMovementContext` | método | `IsAbleToRotateProne` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:145` | `ObservedMovementContext` | método | `SetCharacterMovementSpeed` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:152` | `ObservedMovementContext` | método | `SmoothPitchLimitations` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:157` | `ObservedMovementContext` | método | `ProcessSpeedLimits` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:162` | `ObservedMovementContext` | método | `ManualUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:175` | `ObservedMovementContext` | método | `UpdateGroundCollision` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:196` | `ObservedMovementContext` | método | `CheckFlying` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:228` | `ObservedMovementContext` | método | `WeightRelatedValuesUpdated` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:237` | `ObservedMovementContext` | método | `GetNewState` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:256` | `ObservedMovementContext` | método | `Create` | public new static | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:261` | `ObservedMovementContext` | método | `SmoothPoseLevel` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:276` | `ObservedMovementContext` | método | `SetStationaryWeapon` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:287` | `ObservedMovementContext` | método | `DropStationary` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:296` | `ObservedMovementContext` | método | `Init` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:306` | `ObservedMovementContext` | método | `Rotate` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:316` | `ObservedMovementContext` | método | `SimpleRotate` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:321` | `ObservedMovementContext` | método | `ObservedStartExitingMountedState` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:340` | `StationaryHandler` | campo | `_context` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:341` | `StationaryHandler` | campo | `callback` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:343` | `StationaryHandler` | método | `HandleSwap` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:15` | `ObservedQuestController` | campo | `_quests` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:16` | `ObservedQuestController` | campo | `_zoneDrops` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:17` | `ObservedQuestController` | campo | `_visitedPlaces` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:18` | `ObservedQuestController` | campo | `_lootedQuestItems` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:20` | `ObservedQuestController` | método | `Run` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:31` | `ObservedQuestController` | método | `UpdateQuestStatusForClient` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:88` | `ObservedQuestController` | método | `UpdateClientZoneDrop` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:93` | `ObservedQuestController` | método | `TryGetReconnectQuestSyncPackets` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:148` | `ObservedQuestController` | método | `ManageConditional` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:153` | `ObservedQuestController` | método | `Dispose` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:163` | `ObservedQuestController` | método | `HandleInraidQuestPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:247` | `QuestInformation` | propriedade | `ConditionId` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:249` | `QuestInformation` | propriedade | `Value` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:254` | `ZoneDropInformation` | propriedade | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:256` | `ZoneDropInformation` | propriedade | `ZoneId` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:5` | `ObservedState` | construtor | `ObservedState` |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:13` | `ObservedState` | campo | `Position` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:14` | `ObservedState` | campo | `Rotation` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:15` | `ObservedState` | campo | `HeadRotation` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:16` | `ObservedState` | campo | `MovementDirection` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:17` | `ObservedState` | campo | `State` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:18` | `ObservedState` | campo | `Tilt` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:19` | `ObservedState` | campo | `Step` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:20` | `ObservedState` | campo | `MovementSpeed` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:21` | `ObservedState` | campo | `SprintSpeed` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:22` | `ObservedState` | campo | `IsProne` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:23` | `ObservedState` | campo | `PoseLevel` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:24` | `ObservedState` | campo | `IsSprinting` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:25` | `ObservedState` | campo | `Stamina` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:26` | `ObservedState` | campo | `Blindfire` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:27` | `ObservedState` | campo | `WeaponOverlap` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:28` | `ObservedState` | campo | `LeftStanceDisabled` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:29` | `ObservedState` | campo | `IsGrounded` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:30` | `ObservedState` | campo | `IsMoving` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:31` | `ObservedState` | campo | `Velocity` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:24` | `ObservedStatisticsManager` | campo | `OnUniqueLoot` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:27` | `ObservedStatisticsManager` | método | `AddDoorExperience` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:32` | `ObservedStatisticsManager` | método | `BeginStatisticsSession` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:37` | `ObservedStatisticsManager` | método | `EndStatisticsSession` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:42` | `ObservedStatisticsManager` | método | `Init` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:47` | `ObservedStatisticsManager` | método | `OnEnemyDamage` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:52` | `ObservedStatisticsManager` | método | `OnEnemyKill` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:57` | `ObservedStatisticsManager` | método | `OnGrabLoot` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:62` | `ObservedStatisticsManager` | método | `OnGroupMemberConnected` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:67` | `ObservedStatisticsManager` | método | `OnInteractWithLootContainer` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:72` | `ObservedStatisticsManager` | método | `OnShot` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedViewFilter.cs:9` | `ObservedViewFilter` | campo | `Default` | public static readonly | |
