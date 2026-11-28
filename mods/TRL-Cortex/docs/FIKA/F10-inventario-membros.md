# Inventário — FIKA F10

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **44** · Linhas: **2230**
- Tipos: **52**
- Ocorrências de patch (atributos + alvos): **80**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/BTRViewSynchronizer.cs` | 36 | BTRViewSynchronizer | | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs` | 65 | CorpsePositionSyncer | | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs` | 228 | FikaExfilManager, ExtractionPlayerHandler | | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs` | 93 | FikaHalloweenEventManager | | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs` | 31 | FikaTimeManager | | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs` | 126 | ItemPositionSyncer | | |
| `Fika-Plugin/Fika.Core/Main/Components/LocalFikaTriggersModule.cs` | 47 | LocalFikaTriggersModule | | |
| `Fika-Plugin/Fika.Core/Main/Components/ViewFilter.cs` | 23 | ViewFilter | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs` | 26 | OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs` | 26 | OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs` | 35 | SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs` | 28 | ArtilleryServerProjectileClass_Constructor_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs` | 76 | ServerShellingControllerClass_method_0_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs` | 18 | ServerShellingControllerClass_method_28_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs` | 66 | BTRControllerClass_Init_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs` | 111 | BTRSide_Patches, BTRSide_AddPassenger_Patch, BTRSide_RemovePassenger_Patch, BTRSide_method_9_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs` | 37 | BTRTurretView_AttachBot_Postfix | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs` | 48 | BTRVehicle_method_38_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs` | 101 | BTRView_GoIn_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs` | 84 | BTRView_GoOut_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs` | 29 | BTRView_Start_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs` | 27 | Player_UpdateBtrTraderServiceData_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs` | 71 | BotCacher_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs` | 24 | GClass2287_method_0_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs` | 29 | GClass3585_ExceptAI_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs` | 28 | GrenadeClass_Init_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs` | 35 | BufferInnerZone_ChangePlayerAccessStatus_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs` | 34 | BufferInnerZone_ChangeZoneInteractionAvailability_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs` | 35 | BufferZoneControllerClass_SetPlayerInZoneStatus_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs` | 42 | BufferZoneControllerClass_method_1_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs` | 141 | LighthouseTraderZone_Patches, LighthouseTraderZone_AddPlayer_Patch, LighthouseTraderZone_RemovePlayer_Patch, LighthouseTraderZone_Awake_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs` | 35 | Zyriachy_Patches, ZyriachyBossLogicClass_Activate_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs` | 26 | LocaleClass_ReloadBackendLocale_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs` | 23 | MineDirectional_OnTriggerEnter_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs` | 100 | Minefield_method_2_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs` | 23 | RocketLauncherConeBlastClass_Initialize_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs` | 34 | RocketProjectile_Launch_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs` | 24 | RocketProjectile_method_6_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs` | 25 | CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs` | 25 | CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs` | 25 | CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler | | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs` | 25 | TransitInteractionControllerAbstractClass_method_11_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs` | 43 | TripwireSynchronizableObject_method_11_Patch | | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs` | 22 | TripwireSynchronizableObject_method_6_Patch | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/BTRViewSynchronizer.cs:11` | class | `BTRViewSynchronizer` | internal | ThrottledMono | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:9` | class | `CorpsePositionSyncer` | internal | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:15` | class | `FikaExfilManager` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:222` | class | `ExtractionPlayerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:10` | class | `FikaHalloweenEventManager` | internal | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs:8` | class | `FikaTimeManager` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:8` | class | `ItemPositionSyncer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/LocalFikaTriggersModule.cs:9` | class | `LocalFikaTriggersModule` | internal | LocalClientTriggersModule | |
| `Fika-Plugin/Fika.Core/Main/Components/ViewFilter.cs:6` | class | `ViewFilter` | public abstract | IViewFilter | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:8` | class | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:8` | class | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:8` | class | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:9` | class | `ArtilleryServerProjectileClass_Constructor_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:13` | class | `ServerShellingControllerClass_method_0_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:6` | class | `ServerShellingControllerClass_method_28_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:11` | class | `BTRControllerClass_Init_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:11` | class | `BTRSide_Patches` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:15` | class | `BTRSide_AddPassenger_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:38` | class | `BTRSide_RemovePassenger_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:67` | class | `BTRSide_method_9_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:15` | class | `BTRTurretView_AttachBot_Postfix` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:13` | class | `BTRVehicle_method_38_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:17` | class | `BTRView_GoIn_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:17` | class | `BTRView_GoOut_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:9` | class | `BTRView_Start_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:9` | class | `Player_UpdateBtrTraderServiceData_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:8` | class | `BotCacher_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:7` | class | `GClass2287_method_0_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:10` | class | `GClass3585_ExceptAI_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:11` | class | `GrenadeClass_Init_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:11` | class | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:11` | class | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:11` | class | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:10` | class | `BufferZoneControllerClass_method_1_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:13` | class | `LighthouseTraderZone_Patches` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:15` | class | `LighthouseTraderZone_AddPlayer_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:79` | class | `LighthouseTraderZone_RemovePlayer_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:123` | class | `LighthouseTraderZone_Awake_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:9` | class | `Zyriachy_Patches` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:14` | class | `ZyriachyBossLogicClass_Activate_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:7` | class | `LocaleClass_ReloadBackendLocale_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:7` | class | `MineDirectional_OnTriggerEnter_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:19` | class | `Minefield_method_2_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:10` | class | `RocketLauncherConeBlastClass_Initialize_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:13` | class | `RocketProjectile_Launch_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:11` | class | `RocketProjectile_method_6_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:13` | class | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:13` | class | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:13` | class | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:9` | class | `TransitInteractionControllerAbstractClass_method_11_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:10` | class | `TripwireSynchronizableObject_method_11_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:9` | class | `TripwireSynchronizableObject_method_6_Patch` | public | ModulePatch | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:13` | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | alvo | `.GetMethod(nameof(OfflineAirdropServerLogicClass.UpdateOfflineClientLogic))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:16` | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:13` | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | alvo | `.GetMethod(nameof(OfflineAirplaneServerLogicClass.UpdateOfflineClientLogic))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:16` | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:12` | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | alvo | `typeof(SyncObjectProcessorClass).GetMethod(nameof(SyncObjectProcessorClass.GetSyncObjectStrategyByType), BindingFlags.Static \| BindingFlags.Public)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:15` | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:13` | `ArtilleryServerProjectileClass_Constructor_Patch` | alvo | `typeof(ArtilleryServerProjectileClass).GetConstructors().Single()` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:16` | `ArtilleryServerProjectileClass_Constructor_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:18` | `ServerShellingControllerClass_method_0_Patch` | alvo | `.GetMethod(nameof(ServerShellingControllerClass.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:21` | `ServerShellingControllerClass_method_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:10` | `ServerShellingControllerClass_method_28_Patch` | alvo | `typeof(ServerShellingControllerClass).GetMethod(nameof(ServerShellingControllerClass.method_28))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:13` | `ServerShellingControllerClass_method_28_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:16` | `BTRControllerClass_Init_Patch` | alvo | `.GetMethod(nameof(BTRControllerClass.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:19` | `BTRControllerClass_Init_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:19` | `BTRSide_AddPassenger_Patch` | alvo | `AccessTools.Method(typeof(BTRSide), nameof(BTRSide.AddPassenger), [typeof(Player), typeof(int)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:22` | `BTRSide_AddPassenger_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:42` | `BTRSide_RemovePassenger_Patch` | alvo | `AccessTools.Method(typeof(BTRSide), nameof(BTRSide.RemovePassenger), [typeof(Player)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:45` | `BTRSide_RemovePassenger_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:71` | `BTRSide_method_9_Patch` | alvo | `typeof(BTRSide).GetMethod(nameof(BTRSide.method_9))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:74` | `BTRSide_method_9_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:20` | `BTRTurretView_AttachBot_Postfix` | alvo | `.GetMethod(nameof(BTRTurretView.AttachBot))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:23` | `BTRTurretView_AttachBot_Postfix` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:17` | `BTRVehicle_method_38_Patch` | alvo | `typeof(BTRVehicle).GetMethod(nameof(BTRVehicle.method_38))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:20` | `BTRVehicle_method_38_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:21` | `BTRView_GoIn_Patch` | alvo | `typeof(BTRView).GetMethod(nameof(BTRView.GoIn))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:24` | `BTRView_GoIn_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:21` | `BTRView_GoOut_Patch` | alvo | `typeof(BTRView).GetMethod(nameof(BTRView.GoOut))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:24` | `BTRView_GoOut_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:14` | `BTRView_Start_Patch` | alvo | `.GetMethod(nameof(BTRView.Start))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:17` | `BTRView_Start_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:13` | `Player_UpdateBtrTraderServiceData_Patch` | alvo | `typeof(LocalPlayer).GetMethod(nameof(LocalPlayer.UpdateBtrTraderServiceData))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:16` | `Player_UpdateBtrTraderServiceData_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:13` | `BotCacher_Patch` | alvo | `.GetMethod(nameof(LocalBotSettingsProviderClass.LoadInternal),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:17` | `BotCacher_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:12` | `GClass2287_method_0_Patch` | alvo | `.GetMethod(nameof(GClass2287.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:15` | `GClass2287_method_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:15` | `GClass3585_ExceptAI_Patch` | alvo | `.GetMethod(nameof(GClass3585.ExceptAI))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:18` | `GClass3585_ExceptAI_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:16` | `GrenadeClass_Init_Patch` | alvo | `.GetMethod(nameof(GrenadeFactoryClass.Create))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:19` | `GrenadeClass_Init_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:16` | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | alvo | `.GetMethod(nameof(BufferInnerZone.ChangePlayerAccessStatus))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:19` | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:16` | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | alvo | `.GetMethod(nameof(BufferInnerZone.ChangeZoneInteractionAvailability))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:19` | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:16` | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | alvo | `.GetMethod(nameof(BufferZoneControllerClass.SetPlayerInZoneStatus))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:19` | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:15` | `BufferZoneControllerClass_method_1_Patch` | alvo | `.GetMethod(nameof(BufferZoneControllerClass.method_1))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:18` | `BufferZoneControllerClass_method_1_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:19` | `LighthouseTraderZone_AddPlayer_Patch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.AddPlayer))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:22` | `LighthouseTraderZone_AddPlayer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:83` | `LighthouseTraderZone_RemovePlayer_Patch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.RemovePlayer))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:86` | `LighthouseTraderZone_RemovePlayer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:127` | `LighthouseTraderZone_Awake_Patch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.Awake))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:130` | `LighthouseTraderZone_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:19` | `ZyriachyBossLogicClass_Activate_Patch` | alvo | `.GetMethod(nameof(ZyriachyBossLogicClass.Activate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:22` | `ZyriachyBossLogicClass_Activate_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:14` | `LocaleClass_ReloadBackendLocale_Patch` | alvo | `.GetMethod(nameof(LocaleClass.ReloadBackendLocale))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:17` | `LocaleClass_ReloadBackendLocale_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:11` | `MineDirectional_OnTriggerEnter_Patch` | alvo | `typeof(MineDirectional).GetMethod(nameof(MineDirectional.OnTriggerEnter))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:14` | `MineDirectional_OnTriggerEnter_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:23` | `Minefield_method_2_Patch` | alvo | `typeof(Minefield).GetMethod(nameof(Minefield.method_2))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:26` | `Minefield_method_2_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:15` | `RocketLauncherConeBlastClass_Initialize_Patch` | alvo | `.GetMethod(nameof(RocketLauncherConeBlastClass.Initialize))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:18` | `RocketLauncherConeBlastClass_Initialize_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:18` | `RocketProjectile_Launch_Patch` | alvo | `.GetMethod(nameof(RocketProjectile.Launch))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:21` | `RocketProjectile_Launch_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:16` | `RocketProjectile_method_6_Patch` | alvo | `.GetMethod(nameof(RocketProjectile.method_6))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:19` | `RocketProjectile_method_6_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:17` | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | alvo | `typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.InjectDataProviderSyncUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:20` | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:17` | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | alvo | `typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.InjectPostUNetUpdateSystem))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:20` | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:17` | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | alvo | `typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.MoveUNetUpdateSystemOnPreUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:20` | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:14` | `TransitInteractionControllerAbstractClass_method_11_Patch` | alvo | `.GetMethod(nameof(TransitInteractionControllerAbstractClass.method_11))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:17` | `TransitInteractionControllerAbstractClass_method_11_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:14` | `TripwireSynchronizableObject_method_11_Patch` | alvo | `typeof(TripwireSynchronizableObject).GetMethod(nameof(TripwireSynchronizableObject.method_11))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:17` | `TripwireSynchronizableObject_method_11_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:14` | `TripwireSynchronizableObject_method_6_Patch` | alvo | `.GetMethod(nameof(TripwireSynchronizableObject.method_6))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:17` | `TripwireSynchronizableObject_method_6_Patch` | atributo | `[PatchPostfix]` | |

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
| `Fika-Plugin/Fika.Core/Main/Components/BTRViewSynchronizer.cs:13` | `BTRViewSynchronizer` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/BTRViewSynchronizer.cs:23` | `BTRViewSynchronizer` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/BTRViewSynchronizer.cs:29` | `BTRViewSynchronizer` | método | `Tick` | public override | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:11` | `CorpsePositionSyncer` | campo | `_corpse` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:12` | `CorpsePositionSyncer` | campo | `_data` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:13` | `CorpsePositionSyncer` | campo | `_world` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:14` | `CorpsePositionSyncer` | campo | `_counter` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:16` | `CorpsePositionSyncer` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:28` | `CorpsePositionSyncer` | método | `Start` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:45` | `CorpsePositionSyncer` | método | `FixedUpdate` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:17` | `FikaExfilManager` | campo | `_game` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:18` | `FikaExfilManager` | campo | `_playerHandlers` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:19` | `FikaExfilManager` | campo | `_countdownPoints` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:20` | `FikaExfilManager` | campo | `_exfiltrationPoints` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:21` | `FikaExfilManager` | campo | `_secretExfiltrationPoints` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:23` | `FikaExfilManager` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:32` | `FikaExfilManager` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:85` | `FikaExfilManager` | método | `Run` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:117` | `FikaExfilManager` | método | `SecretExfiltrationPoint_OnPointFoundEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:124` | `FikaExfilManager` | método | `Stop` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:158` | `FikaExfilManager` | método | `UpdateExfilPointFromServer` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:174` | `FikaExfilManager` | método | `ExfiltrationPoint_OnCancelExtraction` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:188` | `FikaExfilManager` | método | `ExfiltrationPoint_OnStartExtraction` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:201` | `FikaExfilManager` | método | `ExfiltrationPoint_OnStatusChanged` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:224` | `ExtractionPlayerHandler` | campo | `Player` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:225` | `ExtractionPlayerHandler` | campo | `ExfilPoint` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:226` | `ExtractionPlayerHandler` | campo | `StartTime` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:12` | `FikaHalloweenEventManager` | campo | `_logger` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:14` | `FikaHalloweenEventManager` | campo | `_summonStartedAction` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:15` | `FikaHalloweenEventManager` | campo | `_syncStateEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:16` | `FikaHalloweenEventManager` | campo | `_syncExitsEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:18` | `FikaHalloweenEventManager` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:20` | `FikaHalloweenEventManager` | método | `Awake` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:25` | `FikaHalloweenEventManager` | método | `Start` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:36` | `FikaHalloweenEventManager` | método | `OnDestroy` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:49` | `FikaHalloweenEventManager` | método | `OnHalloweenSummonStarted` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:64` | `FikaHalloweenEventManager` | método | `OnHalloweenSyncStateEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:79` | `FikaHalloweenEventManager` | método | `OnHalloweenSyncExitsEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs:10` | `FikaTimeManager` | campo | `CoopGame` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs:11` | `FikaTimeManager` | campo | `GameTimer` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs:13` | `FikaTimeManager` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs:21` | `FikaTimeManager` | método | `Update` | protected | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:10` | `ItemPositionSyncer` | campo | `_server` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:11` | `ItemPositionSyncer` | campo | `_client` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:12` | `ItemPositionSyncer` | campo | `_isServer` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:13` | `ItemPositionSyncer` | campo | `_lootItem` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:14` | `ItemPositionSyncer` | campo | `_data` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:24` | `ItemPositionSyncer` | método | `Create` | public static | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:43` | `ItemPositionSyncer` | método | `Start` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:73` | `ItemPositionSyncer` | método | `ItemOwner_RemoveItemEvent` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:78` | `ItemPositionSyncer` | método | `FixedUpdate` | public | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:100` | `ItemPositionSyncer` | método | `NotifyDone` | private | |
| `Fika-Plugin/Fika.Core/Main/Components/LocalFikaTriggersModule.cs:11` | `LocalFikaTriggersModule` | método | `ApplyDamage` | public override | |
| `Fika-Plugin/Fika.Core/Main/Components/ViewFilter.cs:8` | `ViewFilter` | propriedade | `AllowedParts` | public abstract | |
| `Fika-Plugin/Fika.Core/Main/Components/ViewFilter.cs:10` | `ViewFilter` | método | `FilterCustomization` | public | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:10` | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:17` | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:10` | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:17` | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:10` | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:16` | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:11` | `ArtilleryServerProjectileClass_Constructor_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:17` | `ArtilleryServerProjectileClass_Constructor_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:15` | `ServerShellingControllerClass_method_0_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:22` | `ServerShellingControllerClass_method_0_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:28` | `ServerShellingControllerClass_method_0_Patch` | método | `SetupServerArtilleryController` | private static async | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:8` | `ServerShellingControllerClass_method_28_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:14` | `ServerShellingControllerClass_method_28_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:13` | `BTRControllerClass_Init_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:20` | `BTRControllerClass_Init_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:13` | `BTRSide_Patches` | campo | `Passengers` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:17` | `BTRSide_AddPassenger_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:23` | `BTRSide_AddPassenger_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:40` | `BTRSide_RemovePassenger_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:46` | `BTRSide_RemovePassenger_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:69` | `BTRSide_method_9_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:75` | `BTRSide_method_9_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:17` | `BTRTurretView_AttachBot_Postfix` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:24` | `BTRTurretView_AttachBot_Postfix` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:15` | `BTRVehicle_method_38_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:21` | `BTRVehicle_method_38_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:19` | `BTRView_GoIn_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:25` | `BTRView_GoIn_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:61` | `BTRView_GoIn_Patch` | método | `ObservedGoIn` | private static async | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:19` | `BTRView_GoOut_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:25` | `BTRView_GoOut_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:59` | `BTRView_GoOut_Patch` | método | `ObservedGoOut` | private static async | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:11` | `BTRView_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:18` | `BTRView_Start_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:11` | `Player_UpdateBtrTraderServiceData_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:17` | `Player_UpdateBtrTraderServiceData_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:10` | `BotCacher_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:18` | `BotCacher_Patch` | método | `PatchPrefix` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:9` | `GClass2287_method_0_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:16` | `GClass2287_method_0_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:12` | `GClass3585_ExceptAI_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:19` | `GClass3585_ExceptAI_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:13` | `GrenadeClass_Init_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:20` | `GrenadeClass_Init_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:13` | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:20` | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:13` | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:20` | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:13` | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:20` | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:12` | `BufferZoneControllerClass_method_1_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:19` | `BufferZoneControllerClass_method_1_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:17` | `LighthouseTraderZone_AddPlayer_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:23` | `LighthouseTraderZone_AddPlayer_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:81` | `LighthouseTraderZone_RemovePlayer_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:87` | `LighthouseTraderZone_RemovePlayer_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:125` | `LighthouseTraderZone_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:131` | `LighthouseTraderZone_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:16` | `ZyriachyBossLogicClass_Activate_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:23` | `ZyriachyBossLogicClass_Activate_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:28` | `ZyriachyBossLogicClass_Activate_Patch` | método | `OnZryachiyDead` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:9` | `LocaleClass_ReloadBackendLocale_Patch` | campo | `_hasBeenSet` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:11` | `LocaleClass_ReloadBackendLocale_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:18` | `LocaleClass_ReloadBackendLocale_Patch` | método | `Postfix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:9` | `MineDirectional_OnTriggerEnter_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:15` | `MineDirectional_OnTriggerEnter_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:21` | `Minefield_method_2_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:27` | `Minefield_method_2_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:48` | `Minefield_method_2_Patch` | método | `DoReplicatedMineDamage` | private static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:12` | `RocketLauncherConeBlastClass_Initialize_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:19` | `RocketLauncherConeBlastClass_Initialize_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:15` | `RocketProjectile_Launch_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:22` | `RocketProjectile_Launch_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:13` | `RocketProjectile_method_6_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:20` | `RocketProjectile_method_6_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:15` | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:21` | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:15` | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:21` | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:15` | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:21` | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | método | `Transpile` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:11` | `TransitInteractionControllerAbstractClass_method_11_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:18` | `TransitInteractionControllerAbstractClass_method_11_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:12` | `TripwireSynchronizableObject_method_11_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:18` | `TripwireSynchronizableObject_method_11_Patch` | método | `Prefix` | public static | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:11` | `TripwireSynchronizableObject_method_6_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:18` | `TripwireSynchronizableObject_method_6_Patch` | método | `Prefix` | public static | |
