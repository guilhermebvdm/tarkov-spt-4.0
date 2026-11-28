# Inventário — QuestingBots 0.11.0

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **283** · Linhas: **28217**
- Tipos: **308**
- Ocorrências de patch (atributos + alvos): **141**
- Chamadas BigBrain: **5** · Entradas de configuração (`.Bind`): **45**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs` | 125 | BotActionType, CustomLayerDelayedUpdate | | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs` | 44 | CustomLayerForQuesting | | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs` | 322 | CustomLogicDelayedUpdate | | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs` | 333 | GoToPositionAbstractAction | | |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs` | 28 | MonoBehaviourDelayedUpdate | | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs` | 97 | BotMonitorController | | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs` | 41 | AbstractBotMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs` | 93 | BotCombatMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs` | 142 | BotExtractMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs` | 226 | BotHealthMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs` | 249 | BotHearingMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs` | 149 | BotLootingMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs` | 39 | BotMountedGunMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs` | 294 | BotQuestingDecision, BotQuestingDecisionMonitor | | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs` | 143 | BotQuestingMonitor | | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs` | 69 | ExternalModHandler | | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs` | 19 | AbstractBaseExternalFunction | | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs` | 44 | AbstractBaseExternalFunctionWithMonitor | | |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs` | 19 | AbstractExtractFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs` | 51 | InternalExtractFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs` | 64 | SAINExtractFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs` | 19 | AbstractHearingFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs` | 22 | InternalHearingFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs` | 34 | SAINHearingFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs` | 21 | AbstractLootFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs` | 39 | InternalLootFunction | | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs` | 64 | LootingBotsLootFunction | | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs` | 89 | LootingBotsInterop | | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs` | 228 | SAINInterop, ExtractionInfo | | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs` | 96 | AbstractExternalModInfo | | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs` | 38 | FikaModInfo | | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs` | 71 | HeadlessModInfo | | |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs` | 41 | LootingBotsModInfo | | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs` | 113 | SAINModInfo | | |
| `Client/BotLogic/Follow/BossRegroupAction.cs` | 86 | BossRegroupAction | | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs` | 55 | BotFollowerLayer | | |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs` | 51 | BotFollowerRegroupLayer | | |
| `Client/BotLogic/Follow/FollowBossAction.cs` | 73 | FollowBossAction | | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs` | 101 | FollowerRegroupAction | | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs` | 163 | BotHiveMindAbstractSensor | | |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs` | 36 | BotHiveMindCanQuestSensor | | |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs` | 36 | BotHiveMindCanSprintToObjectiveSensor | | |
| `Client/BotLogic/HiveMind/BotHiveMindIsInCombatSensor.cs` | 16 | BotHiveMindIsInCombatSensor | | |
| `Client/BotLogic/HiveMind/BotHiveMindIsSuspiciousSensor.cs` | 16 | BotHiveMindIsSuspiciousSensor | | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs` | 474 | BotHiveMindSensorType, BotHiveMindMonitor | | |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs` | 49 | BotHiveMindWantsToLootSensor | | |
| `Client/BotLogic/LogicLayerMonitor.cs` | 270 | LogicLayerMonitor | | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs` | 207 | AbstractInteractWithNearbyDoorsAction | | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs` | 315 | AbstractWorldInteractiveObjectInteractionAction | | |
| `Client/BotLogic/Objective/AmbushAction.cs` | 109 | AmbushAction | | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs` | 176 | BotObjectiveLayer | | |
| `Client/BotLogic/Objective/CloseNearbyDoorsAction.cs` | 15 | CloseNearbyDoorsAction | | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs` | 292 | GoToObjectiveAction | | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs` | 94 | HoldAtObjectiveAction | | |
| `Client/BotLogic/Objective/OpenNearbyDoorsAction.cs` | 15 | OpenNearbyDoorsAction | | |
| `Client/BotLogic/Objective/PlantItemAction.cs` | 74 | PlantItemAction | | |
| `Client/BotLogic/Objective/SnipeAction.cs` | 17 | SnipeAction | | |
| `Client/BotLogic/Objective/TeleportAction.cs` | 140 | TeleportAction | | |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs` | 122 | ToggleSwitchAction | | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs` | 171 | UnlockDoorAction | | |
| `Client/BotLogic/Sleep/SleepingAction.cs` | 49 | SleepingAction | | |
| `Client/BotLogic/Sleep/SleepingLayer.cs` | 193 | SleepingLayer | | |
| `Client/Components/BotObjectiveManager.cs` | 507 | BotObjectiveManager | | |
| `Client/Components/BotQuestBuilder.cs` | 626 | BotQuestBuilder | | |
| `Client/Components/DebugData.cs` | 174 | DebugData | | |
| `Client/Components/LightkeeperIslandMonitor.cs` | 330 | LightkeeperIslandMonitor | | |
| `Client/Components/LocationData.cs` | 1290 | LocationData | | |
| `Client/Components/PathRenderer.cs` | 143 | PathRenderer | | |
| `Client/Components/QuestMinLevelFinder.cs` | 149 | QuestMinLevelFinder | | |
| `Client/Components/QuestPathFinder.cs` | 212 | QuestPathFinder | | |
| `Client/Components/QuestValidationComponent.cs` | 71 | QuestValidationComponent | | |
| `Client/Components/Spawning/BotGenerator.cs` | 787 | BotGenerator, ActivateBotMethodsWrapper | | |
| `Client/Components/Spawning/PMCGenerator.cs` | 156 | PMCGenerator | | |
| `Client/Components/Spawning/PScavGenerator.cs` | 218 | PScavGenerator | | |
| `Client/ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttributes | | |
| `Client/Controllers/BotJobAssignmentFactory.cs` | 977 | BotJobAssignmentFactory | | |
| `Client/Controllers/BotObjectiveManagerFactory.cs` | 45 | BotObjectiveManagerFactory | | |
| `Client/Controllers/BotRegistrationManager.cs` | 261 | BotType, BotRegistrationManager | | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs` | 211 | EnumeratorWithTimeLimit | | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs` | 97 | MethodWithTimeLimit | | |
| `Client/Helpers/BotBrainHelpers.cs` | 392 | BotBrainHelpers | | |
| `Client/Helpers/BotGroupHelpers.cs` | 116 | BotGroupHelpers | | |
| `Client/Helpers/BotPathingHelpers.cs` | 168 | BotPathingHelpers | | |
| `Client/Helpers/DebugHelpers.cs` | 211 | DebugHelpers | | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs` | 93 | GameCompatibilityCheckHelper | | |
| `Client/Helpers/InteractiveObjectHelpers.cs` | 251 | InteractiveObjectHelpers | | |
| `Client/Helpers/ItemHelpers.cs` | 325 | WeaponClass, ItemHelpers | | |
| `Client/Helpers/LoggingHelpers.cs` | 77 | LoggingHelpers | | |
| `Client/Helpers/NavMeshHelpers.cs` | 94 | NavMeshHelpers | | |
| `Client/Helpers/QuestHelpers.cs` | 398 | QuestHelpers | | |
| `Client/Helpers/RaidHelpers.cs` | 58 | RaidHelpers | | |
| `Client/Helpers/RecodableComponentHelpers.cs` | 66 | RecodableComponentHelpers | | |
| `Client/Helpers/SemanticVersionHelpers.cs` | 88 | SemanticVersionHelpers | | |
| `Client/Helpers/TarkovTypeHelpers.cs` | 140 | TarkovTypeHelpers | | |
| `Client/Helpers/UnityHelpers.cs` | 21 | UnityHelpers | | |
| `Client/Models/AccessToolsLazyLoadField.cs` | 47 | AccessToolsLazyLoadField<Tin, Tout> | | |
| `Client/Models/BotBrainType.cs` | 27 | BotBrainType | | |
| `Client/Models/BotSpawnInfo.cs` | 182 | BotSpawnInfo | | |
| `Client/Models/BotSprintingController.cs` | 82 | BotSprintingController | | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs` | 129 | AbstractBotPathMarkerGizmo | | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs` | 46 | AbstractDebugGizmo | | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs` | 162 | BotInfoGizmo | | |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs` | 25 | BotObjectivePositionMarkerGizmo | | |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs` | 43 | BotPathCurrentCornerMarkerGizmo | | |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs` | 57 | BotPathTargetMarkerGizmo | | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs` | 74 | BotPathVisualizationGizmo | | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs` | 59 | DebugMarkerWithOverlay | | |
| `Client/Models/DebugGizmos/DebugOverlay.cs` | 104 | DebugOverlay, GizmoPositionRequestParams | | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs` | 104 | JobAssignmentGizmo | | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs` | 62 | PlayerCoordinatesGizmo | | |
| `Client/Models/EnumeratorCollection.cs` | 52 | EnumeratorCollection | | |
| `Client/Models/JSONObject.cs` | 105 | JSONObject<T> | | |
| `Client/Models/Pathing/BotPathData.cs` | 197 | BotPathUpdateNeededReason, BotPathData | | |
| `Client/Models/Pathing/PathVisualizationData.cs` | 115 | PathVisualizationData | | |
| `Client/Models/Pathing/StaticPathData.cs` | 176 | StaticPathData | | |
| `Client/Models/Questing/BotJobAssignment.cs` | 276 | JobAssignmentStatus, BotJobAssignment | | |
| `Client/Models/Questing/JobAssignment.cs` | 42 | JobAssignment | | |
| `Client/Models/Questing/Quest.cs` | 301 | Quest | | |
| `Client/Models/Questing/QuestItemObjective.cs` | 44 | QuestItemObjective | | |
| `Client/Models/Questing/QuestObjective.cs` | 251 | LootAfterCompleting, QuestObjective | | |
| `Client/Models/Questing/QuestObjectiveStep.cs` | 182 | QuestAction, QuestObjectiveStep | | |
| `Client/Models/Questing/QuestSpawnPointObjective.cs` | 41 | QuestSpawnPointObjective | | |
| `Client/Models/Questing/QuestZoneObjective.cs` | 45 | QuestZoneObjective | | |
| `Client/Models/Questing/SptRawQuestClass.cs` | 23 | SptRawQuestClass | | |
| `Client/Models/Questing/StoredQuestLocation.cs` | 25 | StoredQuestLocation | | |
| `Client/Models/SemanticVersionRange.cs` | 23 | SemanticVersionRange | | |
| `Client/Patches/AirdropLandPatch.cs` | 47 | AirdropLandPatch | | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs` | 148 | BotOwnerBrainActivatePatch | | |
| `Client/Patches/BotOwnerSprintPatch.cs` | 33 | BotOwnerSprintPatch | | |
| `Client/Patches/BotsControllerInitPatch.cs` | 41 | BotsControllerInitPatch | | |
| `Client/Patches/BotsControllerStopPatch.cs` | 63 | BotsControllerStopPatch | | |
| `Client/Patches/CanDeactivateMinePatch.cs` | 103 | CanDeactivateMinePatch, LastUpdateInfo | | |
| `Client/Patches/CheckLookEnemyPatch.cs` | 48 | CheckLookEnemyPatch | | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs` | 56 | HandleFinishedTaskPatch, HandleFinishedTaskPatch2, AbstractHandleFinishedTaskPatch | | |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs` | 41 | ProcessSourceOcclusionPatch | | |
| `Client/Patches/DisableLocalAvoidancePatch.cs` | 40 | DisableLocalAvoidancePatch | | |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs` | 71 | IsFollowerSuitableForBossPatch | | |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs` | 28 | LighthouseTraderZoneAwakePatch | | |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs` | 75 | LighthouseTraderZonePlayerAttackPatch | | |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs` | 63 | MineDirectionalShouldExplodePatch | | |
| `Client/Patches/MenuShowPatch.cs` | 65 | MenuShowPatch | | |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs` | 46 | OnBeenKilledByAggressorPatch | | |
| `Client/Patches/PScavProfilePatch.cs` | 40 | PScavProfilePatch | | |
| `Client/Patches/ReturnToPoolPatch.cs` | 29 | ReturnToPoolPatch | | |
| `Client/Patches/ServerRequestPatch.cs` | 67 | ServerRequestPatch, WaveInfoWithPScavFlag | | |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs` | 105 | ActivateBossesByWavePatch | | |
| `Client/Patches/Spawning/AddEnemyPatch.cs` | 80 | AddEnemyPatch | | |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs` | 40 | BotDiedPatch | | |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs` | 35 | ExceptAIPatch | | |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs` | 30 | GetListByZonePatch | | |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs` | 34 | TryToSpawnInZoneAndDelayPatch | | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs` | 126 | BotsGroupIsPlayerEnemyPatch | | |
| `Client/Patches/Spawning/GameStartPatch.cs` | 144 | GameStartPatch | | |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs` | 29 | GetAllBossPlayersPatch | | |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs` | 63 | HeadlessGameStartPatch | | |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs` | 70 | InitBossSpawnLocationPatch | | |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs` | 25 | BotsControllerStopPatch | | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs` | 76 | NonWavesSpawnScenarioCreatePatch | | |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs` | 69 | SpawnPointIsValidPatch | | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs` | 137 | TrySpawnFreeAndDelayPatch, ScavSpawnBlockReason | | |
| `Client/Patches/Spawning/SetNewBossPatch.cs` | 56 | SetNewBossPatch | | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs` | 64 | TimeHasComeScreenClassChangeStatusPatch | | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs` | 53 | TryLoadBotsProfilesOnStartPatch | | |
| `Client/Patches/TarkovInitPatch.cs` | 74 | TarkovInitPatch | | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs` | 84 | TriggerZoneBotPoliticPatch | | |
| `Client/QuestingBotsExternal.cs` | 157 | QuestingBotsExternal | | |
| `Client/QuestingBotsInterop.cs` | 314 | QuestingBotsBotGeneratorStatus, QuestingBotsBotQuestInfo, QuestingBotsBotJobAssignmentHistoryEntry, QuestingBotsInterop | | |
| `Client/QuestingBotsPlugin.cs` | 207 | QuestingBotsPlugin | | |
| `Client/QuestingBotsPluginConfig.cs` | 271 | TarkovMaps, BotTypeException, QuestingBotType, BotPathOverlayType, QuestingBotsPluginConfig | | |
| `Client/Utils/Benchmarking/Benchmark.cs` | 96 | BenchmarkStatus, Benchmark | | |
| `Client/Utils/Benchmarking/BenchmarkAttribute.cs` | 12 | BenchmarkAttribute | | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs` | 42 | BenchmarkResult | | |
| `Client/Utils/Benchmarking/BenchmarkService.cs` | 128 | BenchmarkService | | |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs` | 33 | BenchmarkingPatchGenerator | | |
| `Client/Utils/ConfigUtil.cs` | 281 | ConfigUtil | | |
| `Client/Utils/EftAccessToolsUtil.cs` | 57 | EftAccessToolsUtil | | |
| `Client/Utils/LoggingUtil.cs` | 156 | LoggingUtil | | |
| `Interop/Client-CustomBotGenExample/LoggingController.cs` | 28 | LoggingController | | |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs` | 37 | ParalyzeAction | | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs` | 37 | ParalyzeLayer | | |
| `Interop/Client-CustomBotGenExample/Properties/AssemblyInfo.cs` | 33 | — | | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs` | 54 | QuestingBotsCustomBotGenExamplePlugin | | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs` | 112 | TestBotGenerator | | |
| `Interop/Client-InteropTest/BotDisposedPatch.cs` | 43 | BotDisposedPatch | | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs` | 153 | BotInformationLoggingComponent | | |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs` | 41 | BotsControllerInitPatch | | |
| `Interop/Client-InteropTest/GameStartPatch.cs` | 60 | GameStartPatch | | |
| `Interop/Client-InteropTest/LoggingController.cs` | 28 | LoggingController | | |
| `Interop/Client-InteropTest/Properties/AssemblyInfo.cs` | 36 | — | | |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs` | 47 | QuestingBotsExternal | | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs` | 313 | QuestingBotsBotGeneratorStatus, QuestingBotsBotQuestInfo, QuestingBotsBotJobAssignmentHistoryEntry, QuestingBotsInterop | | |
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs` | 24 | QuestingBotsInteropTestPlugin | | |
| `Server/Helpers/CloningHelpers.cs` | 30 | CloningHelpers | | |
| `Server/Helpers/ConfigHelpers.cs` | 136 | ConfigHelpers | | |
| `Server/Helpers/DatabaseHelpers.cs` | 58 | DatabaseHelpers | | |
| `Server/Helpers/DebugHelpers.cs` | 18 | DebugHelpers | | |
| `Server/Helpers/RouterHelpers.cs` | 13 | RouterHelpers | | |
| `Server/Helpers/TypeHelpers.cs` | 28 | TypeHelpers | | |
| `Server/ModMetadata.cs` | 21 | ModMetadata | | |
| `Server/Patches/Internal/ServiceRepository.cs` | 30 | ServiceRepository | | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs` | 132 | GenerateBotWavePatch | | |
| `Server/QuestingBots_Server.cs` | 53 | QuestingBots_Server | | |
| `Server/Routers/ConfigRouter.cs` | 27 | ConfigRouter | | |
| `Server/Routers/EFTQuestSettingsRouter.cs` | 25 | EFTQuestSettingsRouter | | |
| `Server/Routers/Internal/AbstractDynamicRouter.cs` | 15 | AbstractDynamicRouter | | |
| `Server/Routers/Internal/AbstractStaticRouter.cs` | 15 | AbstractStaticRouter | | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs` | 33 | AbstractTypedDynamicRouter<T> | | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs` | 33 | AbstractTypedStaticRouter<T> | | |
| `Server/Routers/Internal/HTTPResponseRepository.cs` | 28 | HTTPResponseRepository | | |
| `Server/Routers/Internal/IRouteHandler.cs` | 9 | IRouteHandler | | |
| `Server/Routers/Internal/IRouteInfo.cs` | 12 | IRouteInfo | | |
| `Server/Routers/Internal/RequestData.cs` | 21 | RequestData | | |
| `Server/Routers/Internal/RouteInfo.cs` | 12 | RouteInfo | | |
| `Server/Routers/Internal/RouteManager.cs` | 53 | RouteManager | | |
| `Server/Routers/Internal/TypedRouteInfo.cs` | 85 | TypedRouteInfo<T> | | |
| `Server/Routers/QuestTemplatesRouter.cs` | 36 | QuestTemplatesRouter | | |
| `Server/Routers/ScavRaidSettingsRouter.cs` | 29 | ScavRaidSettingsRouter | | |
| `Server/Routers/USECChanceRouter.cs` | 30 | USECChanceRouter | | |
| `Server/Routers/ZoneAndItemPositionsRouter.cs` | 25 | ZoneAndItemPositionsRouter | | |
| `Server/Services/AutoDisableSpawningSystemService.cs` | 55 | AutoDisableSpawningSystemService | | |
| `Server/Services/Internal/AbstractService.cs` | 47 | AbstractService | | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs` | 207 | BotHostilityAdjustmentService | | |
| `Server/Services/Spawning/InitSpawningSystemService.cs` | 186 | InitSpawningSystemService | | |
| `Server/Services/TranslationService.cs` | 43 | TranslationService | | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs` | 90 | UpdatePMCAndPScavBrainTypesService | | |
| `Server/Utils/ConfigUtil.cs` | 98 | ConfigUtil | | |
| `Server/Utils/Internal/ObjectCache.cs` | 50 | ObjectCache<T> | | |
| `Server/Utils/LoggingUtil.cs` | 40 | LoggingUtil | | |
| `Server/Utils/ModIntegrityTestingUtil.cs` | 94 | ModIntegrityTestingUtil | | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs` | 33 | ArrayIsValidTest | | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs` | 43 | ClientLibraryExistsTest | | |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs` | 9 | IModIntegrityTest | | |
| `Server/Utils/ProfileUtil.cs` | 67 | ProfileUtil | | |
| `Shared/Configuration/AdjustPScavChanceConfig.cs` | 25 | AdjustPScavChanceConfig | | |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs` | 27 | BotCapAdjustmentsConfig | | |
| `Shared/Configuration/BotPathingConfig.cs` | 27 | BotPathingConfig | | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs` | 60 | BotQuestingRequirementsConfig | | |
| `Shared/Configuration/BotQuestsConfig.cs` | 78 | BotQuestsConfig | | |
| `Shared/Configuration/BotSearchDistanceConfig.cs` | 27 | BotSearchDistanceConfig | | |
| `Shared/Configuration/BotSpawnTypeConfig.cs` | 57 | BotSpawnTypeConfig | | |
| `Shared/Configuration/BotSpawnsConfig.cs` | 57 | BotSpawnsConfig | | |
| `Shared/Configuration/BotTypeConfig.cs` | 30 | BotTypeConfig | | |
| `Shared/Configuration/BotTypeValueConfig.cs` | 30 | BotTypeValueConfig | | |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs` | 30 | BrainLayerPrioritiesConfig | | |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs` | 24 | BrainLayerPrioritiesOptionsConfig | | |
| `Shared/Configuration/BreakForLootingConfig.cs` | 39 | BreakForLootingConfig | | |
| `Shared/Configuration/DebugConfig.cs` | 39 | DebugConfig | | |
| `Shared/Configuration/DistanceAngleConfig.cs` | 24 | DistanceAngleConfig | | |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs` | 24 | EftNewSpawnSystemAdjustmentsConfig | | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs` | 33 | ExtractionRequirementsConfig | | |
| `Shared/Configuration/HearingSensorConfig.cs` | 54 | HearingSensorConfig | | |
| `Shared/Configuration/LabyrinthQuestsConfig.cs` | 28 | LabyrinthQuestsConfig | | |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs` | 21 | LightkeeperIslandQuestsConfig | | |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs` | 30 | LimitInitialBossSpawnsConfig | | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs` | 42 | MaxFollowerDistanceConfig | | |
| `Shared/Configuration/MinMaxConfig.cs` | 70 | MinMaxConfig | | |
| `Shared/Configuration/ModConfig.cs` | 39 | ModConfig | | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs` | 33 | PMCHostilityAdjustmentsConfig | | |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs` | 22 | PlayerScavBrainConversionChancesOverridesConfig | | |
| `Shared/Configuration/QuestGenerationConfig.cs` | 30 | QuestGenerationConfig | | |
| `Shared/Configuration/QuestSettingsConfig.cs` | 51 | QuestSettingsConfig | | |
| `Shared/Configuration/QuestingConfig.cs` | 75 | QuestingConfig | | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs` | 36 | ScavRaidSettingsConfig | | |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs` | 24 | SearchTimeAfterCombatConfig | | |
| `Shared/Configuration/ServerResponses/ServerErrorResponse.cs` | 15 | ServerErrorResponse | | |
| `Shared/Configuration/ServerResponses/ServerResponse.cs` | 33 | ServerResponse | | |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs` | 26 | TypedServerResponse<T> | | |
| `Shared/Configuration/SprintingLimitationsConfig.cs` | 30 | SprintingLimitationsConfig | | |
| `Shared/Configuration/StuckBotDetectionConfig.cs` | 36 | StuckBotDetectionConfig | | |
| `Shared/Configuration/StuckBotRemediesConfig.cs` | 33 | StuckBotRemediesConfig | | |
| `Shared/Configuration/UnlockingDoorsConfig.cs` | 42 | UnlockingDoorsConfig | | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs` | 39 | ZoneAndItemPositionInfoConfig | | |
| `Shared/Helpers/SharedConfigHelpers.cs` | 95 | SharedConfigHelpers | | |
| `Shared/Helpers/SharedMathHelpers.cs` | 12 | SharedMathHelpers | | |
| `Shared/Helpers/SharedRouterHelpers.cs` | 19 | SharedRouterHelpers | | |
| `Shared/ModInfo.cs` | 29 | — | | |
| `Shared/Models/SerializableVector3.cs` | 41 | SerializableVector3 | | |
| `Tests/Common/FileLocationTests.cs` | 22 | FileLocationTests | | |
| `Tests/Server/BuildPropertyTests.cs` | 36 | BuildPropertyTests | | |
| `Tests/Server/Internal/DI.cs` | 66 | DI | | |
| `Tests/Server/Internal/MockConfigUtil.cs` | 54 | MockConfigUtil | | |
| `Tests/Server/Internal/MockLogger.cs` | 84 | MockLogger<T> | | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs` | 69 | RunFromSptInstallDirectoryService | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:12` | enum | `BotActionType` | public |  | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:31` | class | `CustomLayerDelayedUpdate` | internal abstract | CustomLayer | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:12` | class | `CustomLayerForQuesting` | internal abstract | CustomLayerDelayedUpdate | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:20` | class | `CustomLogicDelayedUpdate` | public abstract | CustomLogic | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:20` | class | `GoToPositionAbstractAction` | public abstract | CustomLogicDelayedUpdate | |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:11` | class | `MonoBehaviourDelayedUpdate` | public abstract | MonoBehaviour | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:14` | class | `BotMonitorController` | public | MonoBehaviourDelayedUpdate | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:12` | class | `AbstractBotMonitor` | public abstract |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:18` | class | `BotCombatMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:19` | class | `BotExtractMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:17` | class | `BotHealthMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:18` | class | `BotHearingMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:17` | class | `BotLootingMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:10` | class | `BotMountedGunMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:16` | enum | `BotQuestingDecision` | public |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:37` | class | `BotQuestingDecisionMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:20` | class | `BotQuestingMonitor` | public | AbstractBotMonitor | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:18` | class | `ExternalModHandler` | public static |  | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs:10` | class | `AbstractBaseExternalFunction` | public |  | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:11` | class | `AbstractBaseExternalFunctionWithMonitor` | public abstract | AbstractBaseExternalFunction | |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:10` | class | `AbstractExtractFunction` | public abstract | AbstractBaseExternalFunctionWithMonitor | |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:13` | class | `InternalExtractFunction` | public | AbstractExtractFunction | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:13` | class | `SAINExtractFunction` | public | AbstractExtractFunction | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs:10` | class | `AbstractHearingFunction` | public abstract | AbstractBaseExternalFunction | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs:10` | class | `InternalHearingFunction` | public | AbstractHearingFunction | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs:13` | class | `SAINHearingFunction` | public | AbstractHearingFunction | |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:10` | class | `AbstractLootFunction` | public abstract | AbstractBaseExternalFunctionWithMonitor | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:10` | class | `InternalLootFunction` | public | AbstractLootFunction | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:13` | class | `LootingBotsLootFunction` | public | AbstractLootFunction | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:16` | class | `LootingBotsInterop` | internal static |  | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:17` | class | `SAINInterop` | internal static |  | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:211` | class | `ExtractionInfo` | public |  | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:18` | class | `AbstractExternalModInfo` | public abstract |  | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:7` | class | `FikaModInfo` | public | AbstractExternalModInfo | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:11` | class | `HeadlessModInfo` | public | AbstractExternalModInfo | |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:13` | class | `LootingBotsModInfo` | public | AbstractExternalModInfo | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:16` | class | `SAINModInfo` | public | AbstractExternalModInfo | |
| `Client/BotLogic/Follow/BossRegroupAction.cs:15` | class | `BossRegroupAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:14` | class | `BotFollowerLayer` | internal | CustomLayerForQuesting | |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:12` | class | `BotFollowerRegroupLayer` | internal | CustomLayerForQuesting | |
| `Client/BotLogic/Follow/FollowBossAction.cs:13` | class | `FollowBossAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:15` | class | `FollowerRegroupAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:10` | class | `BotHiveMindAbstractSensor` | public abstract |  | |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs:11` | class | `BotHiveMindCanQuestSensor` | public | BotHiveMindAbstractSensor | |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs:11` | class | `BotHiveMindCanSprintToObjectiveSensor` | public | BotHiveMindAbstractSensor | |
| `Client/BotLogic/HiveMind/BotHiveMindIsInCombatSensor.cs:9` | class | `BotHiveMindIsInCombatSensor` | public | BotHiveMindAbstractSensor | |
| `Client/BotLogic/HiveMind/BotHiveMindIsSuspiciousSensor.cs:9` | class | `BotHiveMindIsSuspiciousSensor` | public | BotHiveMindAbstractSensor | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:22` | enum | `BotHiveMindSensorType` | public |  | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:32` | class | `BotHiveMindMonitor` | public | MonoBehaviourDelayedUpdate | |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:10` | class | `BotHiveMindWantsToLootSensor` | public | BotHiveMindAbstractSensor | |
| `Client/BotLogic/LogicLayerMonitor.cs:19` | class | `LogicLayerMonitor` | public | MonoBehaviour | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:16` | class | `AbstractInteractWithNearbyDoorsAction` | public abstract | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:15` | class | `AbstractWorldInteractiveObjectInteractionAction` | public abstract | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Objective/AmbushAction.cs:11` | class | `AmbushAction` | public | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:16` | class | `BotObjectiveLayer` | internal | CustomLayerForQuesting | |
| `Client/BotLogic/Objective/CloseNearbyDoorsAction.cs:8` | class | `CloseNearbyDoorsAction` | internal | AbstractInteractWithNearbyDoorsAction | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:17` | class | `GoToObjectiveAction` | internal | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:13` | class | `HoldAtObjectiveAction` | public | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Objective/OpenNearbyDoorsAction.cs:8` | class | `OpenNearbyDoorsAction` | public | AbstractInteractWithNearbyDoorsAction | |
| `Client/BotLogic/Objective/PlantItemAction.cs:10` | class | `PlantItemAction` | public | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Objective/SnipeAction.cs:10` | class | `SnipeAction` | public | AmbushAction | |
| `Client/BotLogic/Objective/TeleportAction.cs:13` | class | `TeleportAction` | public | BehaviorExtensions.GoToPositionAbstractAction | |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:13` | class | `ToggleSwitchAction` | public | AbstractWorldInteractiveObjectInteractionAction | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:14` | class | `UnlockDoorAction` | public | AbstractWorldInteractiveObjectInteractionAction | |
| `Client/BotLogic/Sleep/SleepingAction.cs:12` | class | `SleepingAction` | internal | CustomLogic | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:15` | class | `SleepingLayer` | internal | BehaviorExtensions.CustomLayerDelayedUpdate | |
| `Client/Components/BotObjectiveManager.cs:22` | class | `BotObjectiveManager` | public | BehaviorExtensions.MonoBehaviourDelayedUpdate | |
| `Client/Components/BotQuestBuilder.cs:22` | class | `BotQuestBuilder` | public | MonoBehaviour | |
| `Client/Components/DebugData.cs:17` | class | `DebugData` | public | MonoBehaviour | |
| `Client/Components/LightkeeperIslandMonitor.cs:17` | class | `LightkeeperIslandMonitor` | public | BehaviorExtensions.MonoBehaviourDelayedUpdate | |
| `Client/Components/LocationData.cs:23` | class | `LocationData` | public | MonoBehaviour | |
| `Client/Components/PathRenderer.cs:13` | class | `PathRenderer` | public | MonoBehaviour | |
| `Client/Components/QuestMinLevelFinder.cs:15` | class | `QuestMinLevelFinder` | public |  | |
| `Client/Components/QuestPathFinder.cs:15` | class | `QuestPathFinder` | public |  | |
| `Client/Components/QuestValidationComponent.cs:15` | class | `QuestValidationComponent` | public | MonoBehaviour | |
| `Client/Components/Spawning/BotGenerator.cs:20` | class | `BotGenerator` | public abstract | MonoBehaviour | |
| `Client/Components/Spawning/BotGenerator.cs:715` | class | `ActivateBotMethodsWrapper` | internal |  | |
| `Client/Components/Spawning/PMCGenerator.cs:15` | class | `PMCGenerator` | public | BotGenerator | |
| `Client/Components/Spawning/PScavGenerator.cs:15` | class | `PScavGenerator` | public | BotGenerator | |
| `Client/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `Client/Controllers/BotJobAssignmentFactory.cs:20` | class | `BotJobAssignmentFactory` | public static |  | |
| `Client/Controllers/BotObjectiveManagerFactory.cs:10` | class | `BotObjectiveManagerFactory` | public static |  | |
| `Client/Controllers/BotRegistrationManager.cs:16` | enum | `BotType` | public |  | |
| `Client/Controllers/BotRegistrationManager.cs:25` | class | `BotRegistrationManager` | public static |  | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:12` | class | `EnumeratorWithTimeLimit` | internal | MethodWithTimeLimit | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:13` | class | `MethodWithTimeLimit` | internal abstract |  | |
| `Client/Helpers/BotBrainHelpers.cs:13` | class | `BotBrainHelpers` | public static |  | |
| `Client/Helpers/BotGroupHelpers.cs:14` | class | `BotGroupHelpers` | public static |  | |
| `Client/Helpers/BotPathingHelpers.cs:14` | class | `BotPathingHelpers` | public static |  | |
| `Client/Helpers/DebugHelpers.cs:16` | class | `DebugHelpers` | public static |  | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:12` | class | `GameCompatibilityCheckHelper` | public static |  | |
| `Client/Helpers/InteractiveObjectHelpers.cs:15` | class | `InteractiveObjectHelpers` | public static |  | |
| `Client/Helpers/ItemHelpers.cs:16` | enum | `WeaponClass` | public |  | |
| `Client/Helpers/ItemHelpers.cs:31` | class | `ItemHelpers` | public static |  | |
| `Client/Helpers/LoggingHelpers.cs:9` | class | `LoggingHelpers` | internal static |  | |
| `Client/Helpers/NavMeshHelpers.cs:14` | class | `NavMeshHelpers` | public static |  | |
| `Client/Helpers/QuestHelpers.cs:18` | class | `QuestHelpers` | public static |  | |
| `Client/Helpers/RaidHelpers.cs:11` | class | `RaidHelpers` | public static |  | |
| `Client/Helpers/RecodableComponentHelpers.cs:11` | class | `RecodableComponentHelpers` | public static |  | |
| `Client/Helpers/SemanticVersionHelpers.cs:9` | class | `SemanticVersionHelpers` | public static |  | |
| `Client/Helpers/TarkovTypeHelpers.cs:10` | class | `TarkovTypeHelpers` | public static |  | |
| `Client/Helpers/UnityHelpers.cs:9` | class | `UnityHelpers` | public static |  | |
| `Client/Models/AccessToolsLazyLoadField.cs:9` | class | `AccessToolsLazyLoadField<Tin, Tout>` | public |  | |
| `Client/Models/BotBrainType.cs:10` | class | `BotBrainType` | public |  | |
| `Client/Models/BotSpawnInfo.cs:16` | class | `BotSpawnInfo` | public |  | |
| `Client/Models/BotSprintingController.cs:13` | class | `BotSprintingController` | public |  | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:15` | class | `AbstractBotPathMarkerGizmo` | public abstract | AbstractDebugGizmo | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:11` | class | `AbstractDebugGizmo` | public abstract | IDisposable | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:18` | class | `BotInfoGizmo` | public | AbstractDebugGizmo | |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:13` | class | `BotObjectivePositionMarkerGizmo` | public | AbstractBotPathMarkerGizmo | |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:12` | class | `BotPathCurrentCornerMarkerGizmo` | public | AbstractBotPathMarkerGizmo | |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:12` | class | `BotPathTargetMarkerGizmo` | public | AbstractBotPathMarkerGizmo | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:14` | class | `BotPathVisualizationGizmo` | public | AbstractDebugGizmo | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:10` | class | `DebugMarkerWithOverlay` | public | IDisposable | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:11` | class | `DebugOverlay` | public | IDisposable | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:13` | struct | `GizmoPositionRequestParams` | public |  | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:15` | class | `JobAssignmentGizmo` | public | AbstractDebugGizmo | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:13` | class | `PlayerCoordinatesGizmo` | public | AbstractDebugGizmo | |
| `Client/Models/EnumeratorCollection.cs:10` | class | `EnumeratorCollection` | public | IEnumerator, IDisposable, IEnumerator<object> | |
| `Client/Models/JSONObject.cs:14` | class | `JSONObject<T>` | public abstract |  | |
| `Client/Models/Pathing/BotPathData.cs:15` | enum | `BotPathUpdateNeededReason` | public |  | |
| `Client/Models/Pathing/BotPathData.cs:25` | class | `BotPathData` | public | StaticPathData | |
| `Client/Models/Pathing/PathVisualizationData.cs:11` | class | `PathVisualizationData` | public |  | |
| `Client/Models/Pathing/StaticPathData.cs:13` | class | `StaticPathData` | public | ICloneable | |
| `Client/Models/Questing/BotJobAssignment.cs:17` | enum | `JobAssignmentStatus` | public |  | |
| `Client/Models/Questing/BotJobAssignment.cs:27` | class | `BotJobAssignment` | public | JobAssignment | |
| `Client/Models/Questing/JobAssignment.cs:10` | class | `JobAssignment` | public | ICloneable | |
| `Client/Models/Questing/Quest.cs:19` | class | `Quest` | public | JSONObject<Quest> | |
| `Client/Models/Questing/QuestItemObjective.cs:11` | class | `QuestItemObjective` | public | QuestObjective | |
| `Client/Models/Questing/QuestObjective.cs:16` | enum | `LootAfterCompleting` | public |  | |
| `Client/Models/Questing/QuestObjective.cs:23` | class | `QuestObjective` | public |  | |
| `Client/Models/Questing/QuestObjectiveStep.cs:17` | enum | `QuestAction` | public |  | |
| `Client/Models/Questing/QuestObjectiveStep.cs:32` | class | `QuestObjectiveStep` | public |  | |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:11` | class | `QuestSpawnPointObjective` | public | QuestObjective | |
| `Client/Models/Questing/QuestZoneObjective.cs:10` | class | `QuestZoneObjective` | public | QuestObjective | |
| `Client/Models/Questing/SptRawQuestClass.cs:8` | class | `SptRawQuestClass` | public | RawQuestClass | |
| `Client/Models/Questing/StoredQuestLocation.cs:11` | class | `StoredQuestLocation` | public |  | |
| `Client/Models/SemanticVersionRange.cs:8` | class | `SemanticVersionRange` | public |  | |
| `Client/Patches/AirdropLandPatch.cs:16` | class | `AirdropLandPatch` | internal | ModulePatch | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:18` | class | `BotOwnerBrainActivatePatch` | public | ModulePatch | |
| `Client/Patches/BotOwnerSprintPatch.cs:13` | class | `BotOwnerSprintPatch` | public | ModulePatch | |
| `Client/Patches/BotsControllerInitPatch.cs:14` | class | `BotsControllerInitPatch` | public | ModulePatch | |
| `Client/Patches/BotsControllerStopPatch.cs:15` | class | `BotsControllerStopPatch` | public | ModulePatch | |
| `Client/Patches/CanDeactivateMinePatch.cs:15` | class | `CanDeactivateMinePatch` | public | ModulePatch | |
| `Client/Patches/CanDeactivateMinePatch.cs:17` | struct | `LastUpdateInfo` | private |  | |
| `Client/Patches/CheckLookEnemyPatch.cs:13` | class | `CheckLookEnemyPatch` | public | ModulePatch | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:13` | class | `HandleFinishedTaskPatch` | public | AbstractHandleFinishedTaskPatch | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:29` | class | `HandleFinishedTaskPatch2` | public | AbstractHandleFinishedTaskPatch | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:45` | class | `AbstractHandleFinishedTaskPatch` | public abstract | ModulePatch | |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:16` | class | `ProcessSourceOcclusionPatch` | public | ModulePatch | |
| `Client/Patches/DisableLocalAvoidancePatch.cs:15` | class | `DisableLocalAvoidancePatch` | public | ModulePatch | |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:15` | class | `IsFollowerSuitableForBossPatch` | public | ModulePatch | |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:14` | class | `LighthouseTraderZoneAwakePatch` | public | ModulePatch | |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:16` | class | `LighthouseTraderZonePlayerAttackPatch` | public | ModulePatch | |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:17` | class | `MineDirectionalShouldExplodePatch` | public | ModulePatch | |
| `Client/Patches/MenuShowPatch.cs:15` | class | `MenuShowPatch` | public | ModulePatch | |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:15` | class | `OnBeenKilledByAggressorPatch` | public | ModulePatch | |
| `Client/Patches/PScavProfilePatch.cs:13` | class | `PScavProfilePatch` | internal | ModulePatch | |
| `Client/Patches/ReturnToPoolPatch.cs:9` | class | `ReturnToPoolPatch` | internal | ModulePatch | |
| `Client/Patches/ServerRequestPatch.cs:17` | class | `ServerRequestPatch` | internal | ModulePatch | |
| `Client/Patches/ServerRequestPatch.cs:55` | class | `WaveInfoWithPScavFlag` | internal | WaveInfoClass | |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:15` | class | `ActivateBossesByWavePatch` | public | ModulePatch | |
| `Client/Patches/Spawning/AddEnemyPatch.cs:16` | class | `AddEnemyPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:13` | class | `BotDiedPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:15` | class | `ExceptAIPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:13` | class | `GetListByZonePatch` | public | ModulePatch | |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:15` | class | `TryToSpawnInZoneAndDelayPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:18` | class | `BotsGroupIsPlayerEnemyPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/GameStartPatch.cs:18` | class | `GameStartPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:12` | class | `GetAllBossPlayersPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:20` | class | `HeadlessGameStartPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:14` | class | `InitBossSpawnLocationPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:12` | class | `BotsControllerStopPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:15` | class | `NonWavesSpawnScenarioCreatePatch` | public | ModulePatch | |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:17` | class | `SpawnPointIsValidPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:16` | class | `TrySpawnFreeAndDelayPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:20` | enum | `ScavSpawnBlockReason` | private |  | |
| `Client/Patches/Spawning/SetNewBossPatch.cs:15` | class | `SetNewBossPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:11` | class | `TimeHasComeScreenClassChangeStatusPatch` | public | ModulePatch | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:15` | class | `TryLoadBotsProfilesOnStartPatch` | public | ModulePatch | |
| `Client/Patches/TarkovInitPatch.cs:20` | class | `TarkovInitPatch` | public | ModulePatch | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:19` | class | `TriggerZoneBotPoliticPatch` | public | ModulePatch | |
| `Client/QuestingBotsExternal.cs:17` | class | `QuestingBotsExternal` | internal static |  | |
| `Client/QuestingBotsInterop.cs:14` | class | `QuestingBotsBotGeneratorStatus` | internal |  | |
| `Client/QuestingBotsInterop.cs:32` | class | `QuestingBotsBotQuestInfo` | internal |  | |
| `Client/QuestingBotsInterop.cs:60` | class | `QuestingBotsBotJobAssignmentHistoryEntry` | internal |  | |
| `Client/QuestingBotsInterop.cs:87` | class | `QuestingBotsInterop` | internal static |  | |
| `Client/QuestingBotsPlugin.cs:24` | class | `QuestingBotsPlugin` | public | BaseUnityPlugin | |
| `Client/QuestingBotsPluginConfig.cs:17` | enum | `TarkovMaps` | public |  | |
| `Client/QuestingBotsPluginConfig.cs:35` | enum | `BotTypeException` | public |  | |
| `Client/QuestingBotsPluginConfig.cs:47` | enum | `QuestingBotType` | public |  | |
| `Client/QuestingBotsPluginConfig.cs:57` | enum | `BotPathOverlayType` | public |  | |
| `Client/QuestingBotsPluginConfig.cs:66` | class | `QuestingBotsPluginConfig` | public static |  | |
| `Client/Utils/Benchmarking/Benchmark.cs:11` | enum | `BenchmarkStatus` | public |  | |
| `Client/Utils/Benchmarking/Benchmark.cs:19` | class | `Benchmark` | public |  | |
| `Client/Utils/Benchmarking/BenchmarkAttribute.cs:8` | class | `BenchmarkAttribute` | internal | Attribute | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:9` | class | `BenchmarkResult` | public |  | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:12` | class | `BenchmarkService` | internal static |  | |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:10` | class | `BenchmarkingPatchGenerator` | internal |  | |
| `Client/Utils/ConfigUtil.cs:18` | class | `ConfigUtil` | internal |  | |
| `Client/Utils/EftAccessToolsUtil.cs:11` | class | `EftAccessToolsUtil` | public |  | |
| `Client/Utils/LoggingUtil.cs:9` | class | `LoggingUtil` | internal |  | |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:9` | class | `LoggingController` | public static |  | |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:11` | class | `ParalyzeAction` | public | CustomLogic | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:13` | class | `ParalyzeLayer` | public | CustomLayer | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:17` | class | `QuestingBotsCustomBotGenExamplePlugin` | public | BaseUnityPlugin | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:12` | class | `TestBotGenerator` | public | QuestingBots.Components.Spawning.BotGenerator | |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:14` | class | `BotDisposedPatch` | public | ModulePatch | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:15` | class | `BotInformationLoggingComponent` | public | MonoBehaviour | |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:14` | class | `BotsControllerInitPatch` | public | ModulePatch | |
| `Interop/Client-InteropTest/GameStartPatch.cs:13` | class | `GameStartPatch` | public | ModulePatch | |
| `Interop/Client-InteropTest/LoggingController.cs:9` | class | `LoggingController` | public static |  | |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:12` | class | `QuestingBotsExternal` | internal static |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:13` | class | `QuestingBotsBotGeneratorStatus` | internal |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:31` | class | `QuestingBotsBotQuestInfo` | internal |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:59` | class | `QuestingBotsBotJobAssignmentHistoryEntry` | internal |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:86` | class | `QuestingBotsInterop` | internal static |  | |
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs:12` | class | `QuestingBotsInteropTestPlugin` | public | BaseUnityPlugin | |
| `Server/Helpers/CloningHelpers.cs:5` | class | `CloningHelpers` | public static |  | |
| `Server/Helpers/ConfigHelpers.cs:9` | class | `ConfigHelpers` | public static |  | |
| `Server/Helpers/DatabaseHelpers.cs:9` | class | `DatabaseHelpers` | public static |  | |
| `Server/Helpers/DebugHelpers.cs:5` | class | `DebugHelpers` | public static |  | |
| `Server/Helpers/RouterHelpers.cs:5` | class | `RouterHelpers` | public static |  | |
| `Server/Helpers/TypeHelpers.cs:5` | class | `TypeHelpers` | public static |  | |
| `Server/ModMetadata.cs:5` | record | `ModMetadata` | public | AbstractModMetadata | |
| `Server/Patches/Internal/ServiceRepository.cs:5` | class | `ServiceRepository` | internal static |  | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:15` | class | `GenerateBotWavePatch` | public | AbstractPatch | |
| `Server/QuestingBots_Server.cs:10` | class | `QuestingBots_Server` | public | IOnLoad | |
| `Server/Routers/ConfigRouter.cs:10` | class | `ConfigRouter` | internal | AbstractStaticRouter | |
| `Server/Routers/EFTQuestSettingsRouter.cs:10` | class | `EFTQuestSettingsRouter` | internal | AbstractStaticRouter | |
| `Server/Routers/Internal/AbstractDynamicRouter.cs:7` | class | `AbstractDynamicRouter` | internal abstract | AbstractTypedDynamicRouter<EmptyRequestData> | |
| `Server/Routers/Internal/AbstractStaticRouter.cs:7` | class | `AbstractStaticRouter` | internal abstract | AbstractTypedStaticRouter<EmptyRequestData> | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:9` | class | `AbstractTypedDynamicRouter<T>` | internal abstract | DynamicRouter, IRouteHandler | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:9` | class | `AbstractTypedStaticRouter<T>` | internal abstract | StaticRouter, IRouteHandler | |
| `Server/Routers/Internal/HTTPResponseRepository.cs:8` | class | `HTTPResponseRepository` | public |  | |
| `Server/Routers/Internal/IRouteHandler.cs:3` | interface | `IRouteHandler` | public |  | |
| `Server/Routers/Internal/IRouteInfo.cs:5` | interface | `IRouteInfo` | public |  | |
| `Server/Routers/Internal/RequestData.cs:6` | struct | `RequestData` | public |  | |
| `Server/Routers/Internal/RouteInfo.cs:5` | class | `RouteInfo` | internal | TypedRouteInfo<EmptyRequestData> | |
| `Server/Routers/Internal/RouteManager.cs:6` | class | `RouteManager` | internal static |  | |
| `Server/Routers/Internal/TypedRouteInfo.cs:9` | class | `TypedRouteInfo<T>` | internal | IRouteInfo | |
| `Server/Routers/QuestTemplatesRouter.cs:11` | class | `QuestTemplatesRouter` | internal | AbstractStaticRouter | |
| `Server/Routers/ScavRaidSettingsRouter.cs:12` | class | `ScavRaidSettingsRouter` | internal | AbstractStaticRouter | |
| `Server/Routers/USECChanceRouter.cs:12` | class | `USECChanceRouter` | internal | AbstractStaticRouter | |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:10` | class | `ZoneAndItemPositionsRouter` | internal | AbstractStaticRouter | |
| `Server/Services/AutoDisableSpawningSystemService.cs:11` | class | `AutoDisableSpawningSystemService` | public | AbstractService | |
| `Server/Services/Internal/AbstractService.cs:7` | class | `AbstractService` | public abstract | IOnLoad | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:15` | class | `BotHostilityAdjustmentService` | public | AbstractService | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:17` | class | `InitSpawningSystemService` | public | AbstractService | |
| `Server/Services/TranslationService.cs:11` | class | `TranslationService` | public | AbstractService | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:11` | class | `UpdatePMCAndPScavBrainTypesService` | public | AbstractService | |
| `Server/Utils/ConfigUtil.cs:10` | class | `ConfigUtil` | public |  | |
| `Server/Utils/Internal/ObjectCache.cs:3` | class | `ObjectCache<T>` | public |  | |
| `Server/Utils/LoggingUtil.cs:8` | class | `LoggingUtil` | public |  | |
| `Server/Utils/ModIntegrityTestingUtil.cs:8` | class | `ModIntegrityTestingUtil` | public |  | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:5` | class | `ArrayIsValidTest` | internal | Internal.IModIntegrityTest | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:5` | class | `ClientLibraryExistsTest` | internal | Internal.IModIntegrityTest | |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:3` | interface | `IModIntegrityTest` | public |  | |
| `Server/Utils/ProfileUtil.cs:12` | class | `ProfileUtil` | public |  | |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:12` | class | `AdjustPScavChanceConfig` | public |  | |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:11` | class | `BotCapAdjustmentsConfig` | public |  | |
| `Shared/Configuration/BotPathingConfig.cs:11` | class | `BotPathingConfig` | public |  | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:11` | class | `BotQuestingRequirementsConfig` | public |  | |
| `Shared/Configuration/BotQuestsConfig.cs:11` | class | `BotQuestsConfig` | public |  | |
| `Shared/Configuration/BotSearchDistanceConfig.cs:11` | class | `BotSearchDistanceConfig` | public |  | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:11` | class | `BotSpawnTypeConfig` | public |  | |
| `Shared/Configuration/BotSpawnsConfig.cs:11` | class | `BotSpawnsConfig` | public |  | |
| `Shared/Configuration/BotTypeConfig.cs:11` | class | `BotTypeConfig` | public |  | |
| `Shared/Configuration/BotTypeValueConfig.cs:11` | class | `BotTypeValueConfig` | public |  | |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:11` | class | `BrainLayerPrioritiesConfig` | public |  | |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:11` | class | `BrainLayerPrioritiesOptionsConfig` | public |  | |
| `Shared/Configuration/BreakForLootingConfig.cs:11` | class | `BreakForLootingConfig` | public |  | |
| `Shared/Configuration/DebugConfig.cs:11` | class | `DebugConfig` | public |  | |
| `Shared/Configuration/DistanceAngleConfig.cs:11` | class | `DistanceAngleConfig` | public |  | |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:11` | class | `EftNewSpawnSystemAdjustmentsConfig` | public |  | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:11` | class | `ExtractionRequirementsConfig` | public |  | |
| `Shared/Configuration/HearingSensorConfig.cs:11` | class | `HearingSensorConfig` | public |  | |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:9` | class | `LabyrinthQuestsConfig` | public |  | |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs:11` | class | `LightkeeperIslandQuestsConfig` | public |  | |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:11` | class | `LimitInitialBossSpawnsConfig` | public |  | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:11` | class | `MaxFollowerDistanceConfig` | public |  | |
| `Shared/Configuration/MinMaxConfig.cs:11` | class | `MinMaxConfig` | public |  | |
| `Shared/Configuration/ModConfig.cs:11` | class | `ModConfig` | public |  | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:11` | class | `PMCHostilityAdjustmentsConfig` | public |  | |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:9` | class | `PlayerScavBrainConversionChancesOverridesConfig` | public |  | |
| `Shared/Configuration/QuestGenerationConfig.cs:11` | class | `QuestGenerationConfig` | public |  | |
| `Shared/Configuration/QuestSettingsConfig.cs:11` | class | `QuestSettingsConfig` | public |  | |
| `Shared/Configuration/QuestingConfig.cs:11` | class | `QuestingConfig` | public |  | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:11` | class | `ScavRaidSettingsConfig` | public |  | |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:11` | class | `SearchTimeAfterCombatConfig` | public |  | |
| `Shared/Configuration/ServerResponses/ServerErrorResponse.cs:7` | class | `ServerErrorResponse` | public | ServerResponse | |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:12` | class | `ServerResponse` | public |  | |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:7` | class | `TypedServerResponse<T>` | public | ServerResponse | |
| `Shared/Configuration/SprintingLimitationsConfig.cs:11` | class | `SprintingLimitationsConfig` | public |  | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:11` | class | `StuckBotDetectionConfig` | public |  | |
| `Shared/Configuration/StuckBotRemediesConfig.cs:11` | class | `StuckBotRemediesConfig` | public |  | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:11` | class | `UnlockingDoorsConfig` | public |  | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:12` | class | `ZoneAndItemPositionInfoConfig` | public |  | |
| `Shared/Helpers/SharedConfigHelpers.cs:11` | class | `SharedConfigHelpers` | public static |  | |
| `Shared/Helpers/SharedMathHelpers.cs:7` | class | `SharedMathHelpers` | public static |  | |
| `Shared/Helpers/SharedRouterHelpers.cs:7` | class | `SharedRouterHelpers` | public static |  | |
| `Shared/Models/SerializableVector3.cs:9` | class | `SerializableVector3` | public |  | |
| `Tests/Common/FileLocationTests.cs:3` | class | `FileLocationTests` | internal |  | |
| `Tests/Server/BuildPropertyTests.cs:5` | class | `BuildPropertyTests` | public |  | |
| `Tests/Server/Internal/DI.cs:13` | class | `DI` | public |  | |
| `Tests/Server/Internal/MockConfigUtil.cs:11` | class | `MockConfigUtil` | internal | ConfigUtil | |
| `Tests/Server/Internal/MockLogger.cs:12` | class | `MockLogger<T>` | public | ISptLogger<T> | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:9` | class | `RunFromSptInstallDirectoryService` | internal static |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:44` | `GoToPositionAbstractAction` | alvo | `AccessTools.Field(typeof(BotsGroup), "<BotZone>k__BackingField")` | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:58` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")` | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:59` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:67` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "ExtractBot")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:68` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TrySetExfilForBot")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:69` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IsPathTowardEnemy")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:70` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TimeSinceSenseEnemy")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:71` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "CanBotQuest")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:72` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractedBots")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:73` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractionInfos")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:75` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IgnoreHearing")` | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:76` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetPersonality")` | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:28` | `HeadlessModInfo` | alvo | `AccessTools.TypeByName("Fika.Headless.Classes.GameMode.HeadlessGame")` | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:31` | `HeadlessModInfo` | alvo | `AccessTools.Method(headlessGameType, "RunMemoryCleanup")` | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:53` | `HeadlessModInfo` | alvo | `AccessTools.TypeByName("Fika.Core.Main.GameMode.IFikaGame")` | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:57` | `HeadlessModInfo` | alvo | `AccessTools.Property(fikaGameSingletonType, "Instance")` | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:61` | `HeadlessModInfo` | alvo | `AccessTools.Property(fikaGameType, "GameController")` | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:64` | `HeadlessModInfo` | alvo | `AccessTools.TypeByName("Fika.Core.Main.GameMode.BaseGameController")` | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:65` | `HeadlessModInfo` | alvo | `AccessTools.Property(baseGameControllerType, "SpawnPoint")` | |
| `Client/BotLogic/LogicLayerMonitor.cs:173` | `LogicLayerMonitor` | alvo | `AccessTools.Field(aICoreStrategyClassType, "List_0")` | |
| `Client/BotLogic/LogicLayerMonitor.cs:253` | `LogicLayerMonitor` | alvo | `AccessTools.Field(customLayerWrapperType, "customLayer")` | |
| `Client/Helpers/BotPathingHelpers.cs:16` | `BotPathingHelpers` | alvo | `AccessTools.Field(typeof(BotCurrentPathAbstractClass), "Vector3_0")` | |
| `Client/Helpers/BotPathingHelpers.cs:17` | `BotPathingHelpers` | alvo | `AccessTools.Field(typeof(BotCurrentPathAbstractClass), "Int_0")` | |
| `Client/Models/AccessToolsLazyLoadField.cs:25` | `AccessToolsLazyLoadField` | alvo | `AccessTools.Field(typeof(Tin), _fieldName) ?? throw new MissingFieldException(typeof(Tin).FullName, _fieldName)` | |
| `Client/Patches/AirdropLandPatch.cs:21` | `AirdropLandPatch` | alvo | `typeof(AirdropLogicClass).GetMethod("method_15", BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/AirdropLandPatch.cs:24` | `AirdropLandPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:22` | `BotOwnerBrainActivatePatch` | alvo | `typeof(BotOwner).GetMethod("method_10", BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:26` | `BotOwnerBrainActivatePatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/BotOwnerSprintPatch.cs:17` | `BotOwnerSprintPatch` | alvo | `typeof(BotOwner).GetMethod(nameof(BotOwner.Sprint), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/BotOwnerSprintPatch.cs:20` | `BotOwnerSprintPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/BotsControllerInitPatch.cs:18` | `BotsControllerInitPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.Init), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/BotsControllerInitPatch.cs:21` | `BotsControllerInitPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/BotsControllerStopPatch.cs:19` | `BotsControllerStopPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.StopGettingInfo), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/BotsControllerStopPatch.cs:22` | `BotsControllerStopPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/CanDeactivateMinePatch.cs:35` | `CanDeactivateMinePatch` | alvo | `typeof(BotBewarePlantedMine).GetMethod(nameof(BotBewarePlantedMine.CanDeactivate), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/CanDeactivateMinePatch.cs:38` | `CanDeactivateMinePatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/CheckLookEnemyPatch.cs:17` | `CheckLookEnemyPatch` | alvo | `typeof(EnemyInfo).GetMethod(nameof(EnemyInfo.CheckLookEnemy), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/CheckLookEnemyPatch.cs:20` | `CheckLookEnemyPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:17` | `HandleFinishedTaskPatch` | alvo | `typeof(TasksExtensions).GetMethod(` | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:25` | `HandleFinishedTaskPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:33` | `HandleFinishedTaskPatch2` | alvo | `typeof(TasksExtensions).GetMethod(` | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:41` | `HandleFinishedTaskPatch2` | atributo | `[PatchPrefix]` | |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:20` | `ProcessSourceOcclusionPatch` | alvo | `typeof(SpatialAudioSystem).GetMethod(` | |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:28` | `ProcessSourceOcclusionPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/DisableLocalAvoidancePatch.cs:19` | `DisableLocalAvoidancePatch` | alvo | `AccessTools.Field(typeof(BotMover), nameof(BotMover.LocalAvoidance)).FieldType` | |
| `Client/Patches/DisableLocalAvoidancePatch.cs:20` | `DisableLocalAvoidancePatch` | alvo | `.GetMethod("ManualUpdate", BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/DisableLocalAvoidancePatch.cs:23` | `DisableLocalAvoidancePatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:21` | `IsFollowerSuitableForBossPatch` | alvo | `typeof(BotBoss).GetMethod(nameof(BotBoss.OfferSelf), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:24` | `IsFollowerSuitableForBossPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:18` | `LighthouseTraderZoneAwakePatch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.Awake), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:21` | `LighthouseTraderZoneAwakePatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:29` | `LighthouseTraderZonePlayerAttackPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:32` | `MineDirectionalShouldExplodePatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/MenuShowPatch.cs:22` | `MenuShowPatch` | alvo | `typeof(MenuScreen).GetMethods().First(m => m.Name == nameof(MenuScreen.Show))` | |
| `Client/Patches/MenuShowPatch.cs:25` | `MenuShowPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:19` | `OnBeenKilledByAggressorPatch` | alvo | `typeof(Player).GetMethod(nameof(Player.OnBeenKilledByAggressor), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:22` | `OnBeenKilledByAggressorPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/PScavProfilePatch.cs:21` | `PScavProfilePatch` | alvo | `AccessTools.Field(targetType, "List_0")` | |
| `Client/Patches/PScavProfilePatch.cs:25` | `PScavProfilePatch` | alvo | `.GetMethod("GetNewProfile", new Type[] { typeof(BotCreationDataClass), typeof(bool) })` | |
| `Client/Patches/PScavProfilePatch.cs:28` | `PScavProfilePatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/ReturnToPoolPatch.cs:13` | `ReturnToPoolPatch` | alvo | `typeof(AssetPoolObject).GetMethod(nameof(AssetPoolObject.ReturnToPool), new Type[] { typeof(GameObject), typeof(bool) })` | |
| `Client/Patches/ReturnToPoolPatch.cs:16` | `ReturnToPoolPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/ServerRequestPatch.cs:28` | `ServerRequestPatch` | alvo | `.GetMethod(methodName, BindingFlags.Public \| BindingFlags.Static)` | |
| `Client/Patches/ServerRequestPatch.cs:31` | `ServerRequestPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:19` | `ActivateBossesByWavePatch` | alvo | `typeof(BotsController).GetMethod(` | |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:27` | `ActivateBossesByWavePatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/AddEnemyPatch.cs:20` | `AddEnemyPatch` | alvo | `typeof(BotsGroup).GetMethod(nameof(BotsGroup.AddEnemy), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/AddEnemyPatch.cs:23` | `AddEnemyPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:17` | `BotDiedPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.BotDied), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:20` | `BotDiedPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:24` | `ExceptAIPatch` | alvo | `.GetMethod(methodName, BindingFlags.Public \| BindingFlags.Static)` | |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:27` | `ExceptAIPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:17` | `GetListByZonePatch` | alvo | `typeof(BotsClass).GetMethod(nameof(BotsClass.GetListByZone), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:20` | `GetListByZonePatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:19` | `TryToSpawnInZoneAndDelayPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.TryToSpawnInZoneAndDelay), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:22` | `TryToSpawnInZoneAndDelayPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:22` | `BotsGroupIsPlayerEnemyPatch` | alvo | `typeof(BotsGroup).GetMethod(nameof(BotsGroup.IsPlayerEnemy), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:25` | `BotsGroupIsPlayerEnemyPatch` | atributo | `[PatchTranspiler]` | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:28` | `BotsGroupIsPlayerEnemyPatch` | alvo | `typeof(BotsGroup).GetMethod(nameof(BotsGroup.IsSuitable), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:29` | `BotsGroupIsPlayerEnemyPatch` | alvo | `typeof(BotsGroupIsPlayerEnemyPatch).GetMethod(nameof(ShouldAlwaysBeAllies), BindingFlags.NonPublic \| BindingFlags.Static)` | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:65` | `BotsGroupIsPlayerEnemyPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:87` | `BotsGroupIsPlayerEnemyPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/GameStartPatch.cs:27` | `GameStartPatch` | alvo | `AccessTools.Field(typeof(LocalGame), "wavesSpawnScenario_0")` | |
| `Client/Patches/Spawning/GameStartPatch.cs:29` | `GameStartPatch` | alvo | `typeof(BaseLocalGame<EftGamePlayerOwner>).GetMethod("vmethod_5", BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/GameStartPatch.cs:32` | `GameStartPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:16` | `GetAllBossPlayersPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.GetAllBossPLayers), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:19` | `GetAllBossPlayersPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:27` | `HeadlessGameStartPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:27` | `InitBossSpawnLocationPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:16` | `BotsControllerStopPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.StopGettingInfo), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:19` | `BotsControllerStopPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:34` | `NonWavesSpawnScenarioCreatePatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:27` | `SpawnPointIsValidPatch` | alvo | `.GetMethod(` | |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:35` | `SpawnPointIsValidPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:36` | `TrySpawnFreeAndDelayPatch` | alvo | `AccessTools.Field(typeof(NonWavesSpawnScenario), "float_2")` | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:38` | `TrySpawnFreeAndDelayPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.TrySpawnFreeAndDelay), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:41` | `TrySpawnFreeAndDelayPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/SetNewBossPatch.cs:28` | `SetNewBossPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/SetNewBossPatch.cs:37` | `SetNewBossPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:21` | `TimeHasComeScreenClassChangeStatusPatch` | alvo | `.GetMethod(nameof(MatchmakerPlayerControllerClass.UpdateMatchingStatus), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:24` | `TimeHasComeScreenClassChangeStatusPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:38` | `TryLoadBotsProfilesOnStartPatch` | atributo | `[PatchPrefix]` | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:47` | `TryLoadBotsProfilesOnStartPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/TarkovInitPatch.cs:24` | `TarkovInitPatch` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.Init), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/TarkovInitPatch.cs:27` | `TarkovInitPatch` | atributo | `[PatchPostfix]` | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:23` | `TriggerZoneBotPoliticPatch` | alvo | `typeof(TriggerZone).GetMethod(nameof(TriggerZone.method_1), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:26` | `TriggerZoneBotPoliticPatch` | atributo | `[PatchTranspiler]` | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:29` | `TriggerZoneBotPoliticPatch` | alvo | `AccessTools.PropertyGetter(typeof(Player), nameof(Player.IsAI))` | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:30` | `TriggerZoneBotPoliticPatch` | alvo | `AccessTools.Method(typeof(TriggerZoneBotPoliticPatch), nameof(ShouldIgnorePlayer))` | |
| `Client/QuestingBotsInterop.cs:139` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetRemainingBotGenerators")` | |
| `Client/QuestingBotsInterop.cs:140` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorProgress")` | |
| `Client/QuestingBotsInterop.cs:141` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorType")` | |
| `Client/QuestingBotsInterop.cs:142` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentDecision")` | |
| `Client/QuestingBotsInterop.cs:143` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestActionType")` | |
| `Client/QuestingBotsInterop.cs:144` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestName")` | |
| `Client/QuestingBotsInterop.cs:145` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestLocation")` | |
| `Client/QuestingBotsInterop.cs:146` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "IsCurrentJobAssignmentAnEftQuest")` | |
| `Client/QuestingBotsInterop.cs:147` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasActiveJobAssignment")` | |
| `Client/QuestingBotsInterop.cs:148` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasAQuestingBoss")` | |
| `Client/QuestingBotsInterop.cs:149` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetJobAssignmentHistoryCsvData")` | |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:17` | `BenchmarkingPatchGenerator` | alvo | `AccessTools.GetDeclaredMethods(type)` | |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:18` | `BotDisposedPatch` | alvo | `typeof(BotOwner).GetMethod(nameof(BotOwner.Dispose), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:21` | `BotDisposedPatch` | atributo | `[PatchPostfix]` | |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:20` | `BotsControllerInitPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.Init), BindingFlags.Public \| BindingFlags.Instance)` | |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:23` | `BotsControllerInitPatch` | atributo | `[PatchPostfix]` | |
| `Interop/Client-InteropTest/GameStartPatch.cs:17` | `GameStartPatch` | alvo | `typeof(BaseLocalGame<EftGamePlayerOwner>).GetMethod("vmethod_5", BindingFlags.Public \| BindingFlags.Instance)` | |
| `Interop/Client-InteropTest/GameStartPatch.cs:20` | `GameStartPatch` | atributo | `[PatchPostfix]` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:138` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetRemainingBotGenerators")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:139` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorProgress")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:140` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorType")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:141` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentDecision")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:142` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestActionType")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:143` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestName")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:144` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestLocation")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:145` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "IsCurrentJobAssignmentAnEftQuest")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:146` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasActiveJobAssignment")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:147` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasAQuestingBoss")` | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:148` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetJobAssignmentHistoryCsvData")` | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:34` | `GenerateBotWavePatch` | alvo | `typeof(BotGenerator).GetMethod(methodName, BindingFlags.Instance \| BindingFlags.NonPublic)` | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:45` | `GenerateBotWavePatch` | alvo | `typeof(BotController).GetMethod("GenerateBotWave", BindingFlags.Instance \| BindingFlags.NonPublic)!` | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:48` | `GenerateBotWavePatch` | atributo | `[PatchPostfix]` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Client/Helpers/BotBrainHelpers.cs:23` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Sleep.SleepingLayer), allBrains.ToStringList(), brainLayerPriorities.Sleeping);` | |
| `Client/Helpers/BotBrainHelpers.cs:31` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Objective.BotObjectiveLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Questing);` | |
| `Client/Helpers/BotBrainHelpers.cs:34` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Follow.BotFollowerLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Following);` | |
| `Client/Helpers/BotBrainHelpers.cs:35` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Follow.BotFollowerRegroupLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Regrouping);` | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:51` | `QuestingBotsCustomBotGenExamplePlugin` | `BrainManager.AddCustomLayer(typeof(ParalyzeLayer), allBrains.ToStringList(), 999);` | |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Client/QuestingBotsPluginConfig.cs:123` | `QuestingBotsPluginConfig` | `QuestingEnabled = Config.Bind("Main", "Enable Questing",` | |
| `Client/QuestingBotsPluginConfig.cs:125` | `QuestingBotsPluginConfig` | `ShowSpawnDebugMessages = Config.Bind("Main", "Show Debug Messages for Spawning",` | |
| `Client/QuestingBotsPluginConfig.cs:127` | `QuestingBotsPluginConfig` | `ShowHostilityDebugMessages = Config.Bind("Main", "Show Debug Messages for Bot Hostilities",` | |
| `Client/QuestingBotsPluginConfig.cs:129` | `QuestingBotsPluginConfig` | `SprintingEnabled = Config.Bind("Main", "Allow Bots to Sprint while Questing",` | |
| `Client/QuestingBotsPluginConfig.cs:131` | `QuestingBotsPluginConfig` | `MinSprintingDistance = Config.Bind("Main", "Sprinting Distance Limit from Objectives (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:136` | `QuestingBotsPluginConfig` | `ScavLimitsEnabled = Config.Bind("Scav Spawn Restrictions", "Enable Scav Spawn Restrictions",` | |
| `Client/QuestingBotsPluginConfig.cs:138` | `QuestingBotsPluginConfig` | `ScavSpawningExclusionRadiusMapFraction = Config.Bind("Scav Spawn Restrictions", "Map Fraction for Scav Spawning Exclusion Radius",` | |
| `Client/QuestingBotsPluginConfig.cs:140` | `QuestingBotsPluginConfig` | `ScavSpawnRateLimit = Config.Bind("Scav Spawn Restrictions", "Permitted Scav Spawn Rate",` | |
| `Client/QuestingBotsPluginConfig.cs:142` | `QuestingBotsPluginConfig` | `ScavSpawnLimitThreshold = Config.Bind("Scav Spawn Restrictions", "Threshold for Scav Spawn Rate Limit",` | |
| `Client/QuestingBotsPluginConfig.cs:144` | `QuestingBotsPluginConfig` | `ScavMaxAliveLimit = Config.Bind("Scav Spawn Restrictions", "Max Alive Scavs",` | |
| `Client/QuestingBotsPluginConfig.cs:151` | `QuestingBotsPluginConfig` | `SleepingEnabled = Config.Bind("AI Limiter", "Enable AI Limiting",` | |
| `Client/QuestingBotsPluginConfig.cs:153` | `QuestingBotsPluginConfig` | `SleepingEnabledForQuestingBots = Config.Bind("AI Limiter", "Enable AI Limiting for Bots That Are Questing",` | |
| `Client/QuestingBotsPluginConfig.cs:155` | `QuestingBotsPluginConfig` | `MapsToAllowSleepingForQuestingBots = Config.Bind("AI Limiter", "Maps to Allow AI Limiting for Bots That Are Questing",` | |
| `Client/QuestingBotsPluginConfig.cs:157` | `QuestingBotsPluginConfig` | `SleeplessBotTypes = Config.Bind("AI Limiter", "Bot Types that Cannot be Disabled",` | |
| `Client/QuestingBotsPluginConfig.cs:159` | `QuestingBotsPluginConfig` | `MinBotsToEnableSleeping = Config.Bind("AI Limiter", "Min Bots to Enable AI Limiting",` | |
| `Client/QuestingBotsPluginConfig.cs:161` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToQuestingBots = Config.Bind("AI Limiter", "Distance from Bots That Are Questing (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:164` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansGlobal = Config.Bind("AI Limiter", "Distance from Human Players (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:166` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansCustoms = Config.Bind("AI Limiter", "Distance from Human Players on Customs (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:168` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansFactory = Config.Bind("AI Limiter", "Distance from Human Players on Factory (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:170` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansInterchange = Config.Bind("AI Limiter", "Distance from Human Players on Interchange (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:172` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansLabs = Config.Bind("AI Limiter", "Distance from Human Players on Labs (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:174` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansLighthouse = Config.Bind("AI Limiter", "Distance from Human Players on Lighthouse (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:176` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansReserve = Config.Bind("AI Limiter", "Distance from Human Players on Reserve (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:178` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansShoreline = Config.Bind("AI Limiter", "Distance from Human Players on Shoreline (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:180` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansStreets = Config.Bind("AI Limiter", "Distance from Human Players on Streets (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:182` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansWoods = Config.Bind("AI Limiter", "Distance from Human Players on Woods (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:184` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansGroundZero = Config.Bind("AI Limiter", "Distance from Human Players on GroundZero (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:186` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansLabyrinth = Config.Bind("AI Limiter", "Distance from Human Players on Labyrinth (m)",` | |
| `Client/QuestingBotsPluginConfig.cs:189` | `QuestingBotsPluginConfig` | `ShowBotInfoOverlays = Config.Bind("Debug", "Show Bot Info Overlays",` | |
| `Client/QuestingBotsPluginConfig.cs:191` | `QuestingBotsPluginConfig` | `ShowBotPathOverlays = Config.Bind("Debug", "Show Bot Path Overlays",` | |
| `Client/QuestingBotsPluginConfig.cs:193` | `QuestingBotsPluginConfig` | `ShowBotPathVisualizations = Config.Bind("Debug", "Show Bot Path Visualizations",` | |
| `Client/QuestingBotsPluginConfig.cs:195` | `QuestingBotsPluginConfig` | `BotPathOverlayTypes = Config.Bind("Debug", "Bot Path Overlay Types",` | |
| `Client/QuestingBotsPluginConfig.cs:197` | `QuestingBotsPluginConfig` | `ShowQuestInfoOverlays = Config.Bind("Debug", "Show Quest Info Overlays",` | |
| `Client/QuestingBotsPluginConfig.cs:199` | `QuestingBotsPluginConfig` | `ShowQuestInfoForSpawnSearchQuests = Config.Bind("Debug", "Show Quest Info for Spawn-Search Quests",` | |
| `Client/QuestingBotsPluginConfig.cs:201` | `QuestingBotsPluginConfig` | `QuestOverlayMaxDistance = Config.Bind("Debug", "Max Distance (m) to Show Quest Info",` | |
| `Client/QuestingBotsPluginConfig.cs:203` | `QuestingBotsPluginConfig` | `QuestOverlayFontSize = Config.Bind("Debug", "Font Size for Quest Info",` | |
| `Client/QuestingBotsPluginConfig.cs:205` | `QuestingBotsPluginConfig` | `BotFilter = Config.Bind("Debug", "Bot Filter",` | |
| `Client/QuestingBotsPluginConfig.cs:209` | `QuestingBotsPluginConfig` | `EnableBenchmarking = Config.Bind("Debug", "Enable Performance Benchmarking",` | |
| `Client/QuestingBotsPluginConfig.cs:213` | `QuestingBotsPluginConfig` | `CreateQuestLocations = Config.Bind("Custom Quest Locations", "Enable Quest Location Saving",` | |
| `Client/QuestingBotsPluginConfig.cs:215` | `QuestingBotsPluginConfig` | `ShowCurrentLocation = Config.Bind("Custom Quest Locations", "Display Current Location",` | |
| `Client/QuestingBotsPluginConfig.cs:217` | `QuestingBotsPluginConfig` | `QuestLocationName = Config.Bind("Custom Quest Locations", "Quest Location Name",` | |
| `Client/QuestingBotsPluginConfig.cs:219` | `QuestingBotsPluginConfig` | `StoreQuestLocationKey = Config.Bind("Custom Quest Locations", "Store New Quest Location",` | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:39` | `QuestingBotsCustomBotGenExamplePlugin` | `Enabled = Config.Bind("Main", "Enabled", true, "Allow test bots to spawn");` | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:41` | `QuestingBotsCustomBotGenExamplePlugin` | `SpawnBotKey = Config.Bind("Main", "Key for Spawning Test Bots", new KeyboardShortcut(KeyCode.F5),` | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:44` | `QuestingBotsCustomBotGenExamplePlugin` | `MaxAliveBots = Config.Bind("Main", "Max Alive Test Bots", 1,` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Client/QuestingBotsPlugin.cs:17` | `[BepInIncompatibility("com.pandahhcorp.aidisabler")]` | |
| `Client/QuestingBotsPlugin.cs:18` | `[BepInIncompatibility("com.dvize.AILimit")]` | |
| `Client/QuestingBotsPlugin.cs:19` | `[BepInIncompatibility("com.janky.phobos")]` | |
| `Client/QuestingBotsPlugin.cs:20` | `[BepInIncompatibility("com.chazut.orbit")]` | |
| `Client/QuestingBotsPlugin.cs:21` | `[BepInDependency("xyz.drakia.waypoints", "1.8.2")]` | |
| `Client/QuestingBotsPlugin.cs:22` | `[BepInDependency("xyz.drakia.bigbrain", "1.4.0")]` | |
| `Client/QuestingBotsPlugin.cs:23` | `[BepInPlugin(ModInfo.GUID, ModInfo.MODNAME, ModInfo.MOD_VERSION)]` | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:15` | `[BepInDependency("com.danw.questingbots", "0.11.0")]` | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:16` | `[BepInPlugin("com.danw.questingbotscustombotgenexample", "QuestingBots-CustomBotGenExample", "1.4.0")]` | |
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs:11` | `[BepInPlugin("com.danw.questingbotsinteroptest", "QuestingBots-InteropTest", "1.3.0")]` | |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:33` | `CustomLayerDelayedUpdate` | propriedade | `updateInterval` | protected static | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:34` | `CustomLayerDelayedUpdate` | propriedade | `previousState` | protected | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:36` | `CustomLayerDelayedUpdate` | campo | `nextAction` | private | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:37` | `CustomLayerDelayedUpdate` | campo | `previousAction` | private | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:38` | `CustomLayerDelayedUpdate` | campo | `actionReason` | private | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:39` | `CustomLayerDelayedUpdate` | campo | `updateTimer` | private | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:40` | `CustomLayerDelayedUpdate` | campo | `pauseLayerTimer` | private | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:41` | `CustomLayerDelayedUpdate` | campo | `pauseLayerTime` | private | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:43` | `CustomLayerDelayedUpdate` | construtor | `CustomLayerDelayedUpdate` |  | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:48` | `CustomLayerDelayedUpdate` | construtor | `CustomLayerDelayedUpdate` |  | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:53` | `CustomLayerDelayedUpdate` | método | `IsCurrentActionEnding` | public override | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:58` | `CustomLayerDelayedUpdate` | método | `GetNextAction` | public override | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:83` | `CustomLayerDelayedUpdate` | método | `setNextAction` | protected | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:89` | `CustomLayerDelayedUpdate` | método | `canUpdate` | protected | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:105` | `CustomLayerDelayedUpdate` | método | `updatePreviousState` | protected | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:111` | `CustomLayerDelayedUpdate` | método | `pauseLayer` | protected | |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:116` | `CustomLayerDelayedUpdate` | método | `pauseLayer` | protected | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:14` | `CustomLayerForQuesting` | propriedade | `objectiveManager` | protected | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:16` | `CustomLayerForQuesting` | construtor | `CustomLayerForQuesting` |  | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:21` | `CustomLayerForQuesting` | construtor | `CustomLayerForQuesting` |  | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:26` | `CustomLayerForQuesting` | método | `GetNextAction` | public override | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:31` | `CustomLayerForQuesting` | método | `IsCurrentActionEnding` | public override | |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:36` | `CustomLayerForQuesting` | método | `getPauseRequestTime` | protected | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:22` | `CustomLogicDelayedUpdate` | propriedade | `ObjectiveManager` | protected | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:23` | `CustomLogicDelayedUpdate` | propriedade | `baseAction` | protected | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:24` | `CustomLogicDelayedUpdate` | propriedade | `updateInterval` | protected static | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:26` | `CustomLogicDelayedUpdate` | campo | `updateTimer` | private | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:27` | `CustomLogicDelayedUpdate` | campo | `actionElapsedTime` | private | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:28` | `CustomLogicDelayedUpdate` | campo | `sprintDelayTimer` | private | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:29` | `CustomLogicDelayedUpdate` | campo | `sprintDelayTime` | private | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:32` | `CustomLogicDelayedUpdate` | campo | `baseSteeringLogic` | private | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:34` | `CustomLogicDelayedUpdate` | propriedade | `ActionElpasedTime` | protected | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:35` | `CustomLogicDelayedUpdate` | propriedade | `ActionElapsedTimeRemaining` | protected | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:36` | `CustomLogicDelayedUpdate` | propriedade | `IsSprintDelayed` | protected | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:38` | `CustomLogicDelayedUpdate` | construtor | `CustomLogicDelayedUpdate` |  | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:43` | `CustomLogicDelayedUpdate` | construtor | `CustomLogicDelayedUpdate` |  | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:48` | `CustomLogicDelayedUpdate` | método | `Start` | public override | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:58` | `CustomLogicDelayedUpdate` | método | `Stop` | public override | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:72` | `CustomLogicDelayedUpdate` | método | `StartActionElapsedTime` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:77` | `CustomLogicDelayedUpdate` | método | `PauseActionElapsedTime` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:82` | `CustomLogicDelayedUpdate` | método | `RestartActionElapsedTime` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:87` | `CustomLogicDelayedUpdate` | método | `SetBaseAction` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:92` | `CustomLogicDelayedUpdate` | método | `UpdateBaseAction` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:97` | `CustomLogicDelayedUpdate` | método | `CheckMinElapsedActionTime` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:105` | `CustomLogicDelayedUpdate` | método | `UpdateBotMovement` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:122` | `CustomLogicDelayedUpdate` | método | `UpdateBotSteering` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:128` | `CustomLogicDelayedUpdate` | método | `UpdateBotSteering` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:134` | `CustomLogicDelayedUpdate` | método | `UpdateBotMiscActions` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:139` | `CustomLogicDelayedUpdate` | método | `DelaySprint` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:146` | `CustomLogicDelayedUpdate` | método | `IsAllowedToSprint` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:178` | `CustomLogicDelayedUpdate` | método | `IsNearPathCorner` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:220` | `CustomLogicDelayedUpdate` | método | `IsNearAndMovingTowardClosedDoor` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:247` | `CustomLogicDelayedUpdate` | método | `FindNearbyDoors` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:252` | `CustomLogicDelayedUpdate` | método | `TryLookToLastCorner` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:264` | `CustomLogicDelayedUpdate` | método | `FindDangerPoint` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:292` | `CustomLogicDelayedUpdate` | método | `FindNearestDangerPoint` | public | |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:311` | `CustomLogicDelayedUpdate` | método | `canUpdate` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:22` | `GoToPositionAbstractAction` | campo | `BRAIN_LAYER_ERROR_MESSAGE_INTERVAL` | private const | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:24` | `GoToPositionAbstractAction` | propriedade | `CanSprint` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:26` | `GoToPositionAbstractAction` | campo | `botZoneField` | private static | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:28` | `GoToPositionAbstractAction` | campo | `botIsStuckTimer` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:29` | `GoToPositionAbstractAction` | campo | `timeSinceLastJumpTimer` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:30` | `GoToPositionAbstractAction` | campo | `timeSinceLastVaultTimer` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:31` | `GoToPositionAbstractAction` | campo | `timeSinceLastBrainLayerMessageTimer` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:32` | `GoToPositionAbstractAction` | campo | `lastBotPosition` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:33` | `GoToPositionAbstractAction` | campo | `loggedBrainLayerError` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:35` | `GoToPositionAbstractAction` | propriedade | `StuckTime` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:36` | `GoToPositionAbstractAction` | propriedade | `TimeSinceLastJump` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:37` | `GoToPositionAbstractAction` | propriedade | `TimeSinceLastVault` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:38` | `GoToPositionAbstractAction` | propriedade | `TimeSinceLastBrainLayerMessage` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:40` | `GoToPositionAbstractAction` | construtor | `GoToPositionAbstractAction` |  | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:48` | `GoToPositionAbstractAction` | construtor | `GoToPositionAbstractAction` |  | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:53` | `GoToPositionAbstractAction` | método | `Start` | public override | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:63` | `GoToPositionAbstractAction` | método | `Stop` | public override | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:74` | `GoToPositionAbstractAction` | método | `RecalculatePath` | public | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:79` | `GoToPositionAbstractAction` | método | `RecalculatePath` | public | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:115` | `GoToPositionAbstractAction` | método | `isAQuestingBotsBrainLayerActive` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:135` | `GoToPositionAbstractAction` | método | `tryJump` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:152` | `GoToPositionAbstractAction` | método | `restartStuckTimer` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:157` | `GoToPositionAbstractAction` | método | `pauseStuckTimer` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:162` | `GoToPositionAbstractAction` | método | `resumeStuckTimer` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:167` | `GoToPositionAbstractAction` | método | `checkIfBotIsStuck` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:172` | `GoToPositionAbstractAction` | método | `checkIfBotIsStuck` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:193` | `GoToPositionAbstractAction` | método | `drawBotPath` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:217` | `GoToPositionAbstractAction` | método | `outlineTargetPosition` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:228` | `GoToPositionAbstractAction` | método | `updateBotZoneForGroup` | protected | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:255` | `GoToPositionAbstractAction` | método | `updateBotStuckDetection` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:271` | `GoToPositionAbstractAction` | método | `tryToGetUnstuck` | private | |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:320` | `GoToPositionAbstractAction` | método | `canUseStuckRemedies` | private | |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:13` | `MonoBehaviourDelayedUpdate` | propriedade | `UpdateInterval` | public | |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:15` | `MonoBehaviourDelayedUpdate` | campo | `updateTimer` | private | |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:17` | `MonoBehaviourDelayedUpdate` | método | `canUpdate` | protected | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:16` | `BotMonitorController` | campo | `botOwner` | private | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:17` | `BotMonitorController` | campo | `objectiveManager` | private | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:18` | `BotMonitorController` | campo | `monitors` | private | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:19` | `BotMonitorController` | campo | `questingDecisionMonitor` | private | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:21` | `BotMonitorController` | propriedade | `CurrentDecision` | public | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:22` | `BotMonitorController` | propriedade | `HasAQuestingBoss` | public | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:24` | `BotMonitorController` | método | `Init` | public | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:32` | `BotMonitorController` | método | `addSensors` | private | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:46` | `BotMonitorController` | método | `Start` | protected | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:51` | `BotMonitorController` | método | `Update` | protected | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:79` | `BotMonitorController` | método | `OnDestroy` | protected | |
| `Client/BotLogic/BotMonitor/BotMonitorController.cs:84` | `BotMonitorController` | método | `GetMonitor` | public | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:14` | `AbstractBotMonitor` | propriedade | `BotOwner` | protected | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:15` | `AbstractBotMonitor` | propriedade | `ObjectiveManager` | protected | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:16` | `AbstractBotMonitor` | propriedade | `BotMonitor` | protected | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:18` | `AbstractBotMonitor` | construtor | `AbstractBotMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:34` | `AbstractBotMonitor` | método | `Start` | public virtual | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:36` | `AbstractBotMonitor` | método | `UpdateAlways` | public virtual | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:37` | `AbstractBotMonitor` | método | `UpdateIfQuesting` | public virtual | |
| `Client/BotLogic/BotMonitor/Monitors/AbstractBotMonitor.cs:39` | `AbstractBotMonitor` | método | `OnDestroy` | public virtual | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:20` | `BotCombatMonitor` | propriedade | `IsInCombat` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:22` | `BotCombatMonitor` | campo | `minMaxSearchTimeAfterCombat` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:23` | `BotCombatMonitor` | campo | `searchTimeAfterCombat` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:24` | `BotCombatMonitor` | campo | `random` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:26` | `BotCombatMonitor` | construtor | `BotCombatMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:28` | `BotCombatMonitor` | método | `Start` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:34` | `BotCombatMonitor` | método | `UpdateIfQuesting` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:39` | `BotCombatMonitor` | método | `IsSAINLayerActive` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:41` | `BotCombatMonitor` | método | `isInCombat` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:57` | `BotCombatMonitor` | método | `shouldSearchForEnemy` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:69` | `BotCombatMonitor` | método | `updateSearchTimeAfterCombat` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotCombatMonitor.cs:77` | `BotCombatMonitor` | método | `updateCombatState` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:21` | `BotExtractMonitor` | propriedade | `IsTryingToExtract` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:23` | `BotExtractMonitor` | campo | `_isBotReadyToExtract` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:38` | `BotExtractMonitor` | campo | `extractFunction` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:40` | `BotExtractMonitor` | campo | `minTotalQuestsForExtract` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:41` | `BotExtractMonitor` | campo | `minEFTQuestsForExtract` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:42` | `BotExtractMonitor` | campo | `random` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:44` | `BotExtractMonitor` | construtor | `BotExtractMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:46` | `BotExtractMonitor` | método | `Start` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:58` | `BotExtractMonitor` | método | `UpdateAlways` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:63` | `BotExtractMonitor` | método | `TryInstructBotToExtract` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:65` | `BotExtractMonitor` | método | `isBotReadyToExtract` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:100` | `BotExtractMonitor` | método | `hasCompletedEnoughTotalQuests` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotExtractMonitor.cs:121` | `BotExtractMonitor` | método | `hasCompletedEnoughEFTQuests` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:19` | `BotHealthMonitor` | propriedade | `IsMonitoringPaused` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:20` | `BotHealthMonitor` | propriedade | `NeedsToHeal` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:21` | `BotHealthMonitor` | propriedade | `NeedsToEatOrDrink` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:22` | `BotHealthMonitor` | propriedade | `HasLowHealth` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:23` | `BotHealthMonitor` | propriedade | `IsOverweight` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:24` | `BotHealthMonitor` | propriedade | `IsAbleBodied` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:26` | `BotHealthMonitor` | campo | `notAbleBodiedTimer` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:27` | `BotHealthMonitor` | campo | `mustHealTimer` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:29` | `BotHealthMonitor` | propriedade | `NotAbleBodiedTime` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:30` | `BotHealthMonitor` | propriedade | `NeedsToHealTime` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:32` | `BotHealthMonitor` | construtor | `BotHealthMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:34` | `BotHealthMonitor` | método | `UpdateIfQuesting` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:53` | `BotHealthMonitor` | método | `checkIfBotShouldSeparateFromGroup` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:88` | `BotHealthMonitor` | método | `PauseHealthMonitoring` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:95` | `BotHealthMonitor` | método | `ResumeHealthMonitoring` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:100` | `BotHealthMonitor` | método | `isAbleBodied` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:122` | `BotHealthMonitor` | método | `needsToHeal` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:145` | `BotHealthMonitor` | método | `needsToEatOrDrink` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:174` | `BotHealthMonitor` | método | `hasLowHealth` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHealthMonitor.cs:207` | `BotHealthMonitor` | método | `isOverweight` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:20` | `BotHearingMonitor` | propriedade | `IsSuspicious` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:22` | `BotHearingMonitor` | campo | `soundPlayedEventAdded` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:23` | `BotHearingMonitor` | campo | `lastEnemySoundHeardTime` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:24` | `BotHearingMonitor` | campo | `hearingFunction` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:25` | `BotHearingMonitor` | campo | `suspiciousTime` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:26` | `BotHearingMonitor` | campo | `maxSuspiciousTime` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:27` | `BotHearingMonitor` | campo | `nextTimeSuspicionAllowed` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:28` | `BotHearingMonitor` | campo | `totalSuspiciousTimer` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:29` | `BotHearingMonitor` | campo | `notSuspiciousTimer` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:31` | `BotHearingMonitor` | propriedade | `SuspicionAllowedByTime` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:33` | `BotHearingMonitor` | construtor | `BotHearingMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:35` | `BotHearingMonitor` | método | `Start` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:52` | `BotHearingMonitor` | método | `UpdateIfQuesting` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:57` | `BotHearingMonitor` | método | `OnDestroy` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:62` | `BotHearingMonitor` | método | `removeSoundPlayedEvent` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:73` | `BotHearingMonitor` | método | `TrySetIgnoreHearing` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:88` | `BotHearingMonitor` | método | `isSuspicious` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:137` | `BotHearingMonitor` | método | `shouldBeSuspicious` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:143` | `BotHearingMonitor` | método | `updateSuspiciousTime` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:152` | `BotHearingMonitor` | método | `updateMaxSuspiciousTime` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:170` | `BotHearingMonitor` | método | `enemySoundHeard` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotHearingMonitor.cs:217` | `BotHearingMonitor` | método | `shouldIgnoreSound` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:19` | `BotLootingMonitor` | propriedade | `IsLooting` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:20` | `BotLootingMonitor` | propriedade | `IsSearchingForLoot` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:21` | `BotLootingMonitor` | propriedade | `NextLootCheckDelay` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:23` | `BotLootingMonitor` | campo | `lootFunction` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:24` | `BotLootingMonitor` | campo | `lootSearchTimer` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:25` | `BotLootingMonitor` | campo | `forcedLootSearchTimer` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:26` | `BotLootingMonitor` | campo | `wasLooting` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:27` | `BotLootingMonitor` | campo | `hasFoundLoot` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:29` | `BotLootingMonitor` | propriedade | `TimeSinceBossLastLooted` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:30` | `BotLootingMonitor` | propriedade | `BossWillAllowLootingByTime` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:31` | `BotLootingMonitor` | propriedade | `BossWillAllowLootingByDistance` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:32` | `BotLootingMonitor` | propriedade | `BossWillAllowLooting` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:33` | `BotLootingMonitor` | propriedade | `IsForcedToSearchForLoot` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:35` | `BotLootingMonitor` | construtor | `BotLootingMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:37` | `BotLootingMonitor` | método | `Start` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:42` | `BotLootingMonitor` | método | `UpdateIfQuesting` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:48` | `BotLootingMonitor` | método | `TryPreventBotFromLooting` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:50` | `BotLootingMonitor` | método | `TryForceBotToScanLoot` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:57` | `BotLootingMonitor` | método | `ShouldCheckForLoot` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:58` | `BotLootingMonitor` | método | `ShouldCheckForLoot` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotLootingMonitor.cs:118` | `BotLootingMonitor` | método | `allowedToCheckForLoot` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:12` | `BotMountedGunMonitor` | propriedade | `WantsToUseStationaryWeapon` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:14` | `BotMountedGunMonitor` | campo | `stationaryWSLayerMonitor` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:16` | `BotMountedGunMonitor` | construtor | `BotMountedGunMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:18` | `BotMountedGunMonitor` | método | `Start` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:24` | `BotMountedGunMonitor` | método | `UpdateIfQuesting` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotMountedGunMonitor.cs:29` | `BotMountedGunMonitor` | método | `wantsToUseStationaryWeapon` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:39` | `BotQuestingDecisionMonitor` | propriedade | `CurrentDecision` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:40` | `BotQuestingDecisionMonitor` | propriedade | `HasAQuestingBoss` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:42` | `BotQuestingDecisionMonitor` | campo | `botQuestBuilder` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:44` | `BotQuestingDecisionMonitor` | propriedade | `MustQuestBeforeFollowing` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:46` | `BotQuestingDecisionMonitor` | método | `allowedToTakeABreak` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:47` | `BotQuestingDecisionMonitor` | método | `allowedToInvestigate` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:49` | `BotQuestingDecisionMonitor` | construtor | `BotQuestingDecisionMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:51` | `BotQuestingDecisionMonitor` | método | `IsAllowedToQuest` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:66` | `BotQuestingDecisionMonitor` | método | `Start` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:71` | `BotQuestingDecisionMonitor` | método | `ForceDecision` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:76` | `BotQuestingDecisionMonitor` | método | `UpdateIfQuesting` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:82` | `BotQuestingDecisionMonitor` | método | `getDecision` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:102` | `BotQuestingDecisionMonitor` | método | `getFollowerDecision` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:168` | `BotQuestingDecisionMonitor` | método | `getSoloDecision` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:266` | `BotQuestingDecisionMonitor` | método | `setLootingHiveMindState` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:268` | `BotQuestingDecisionMonitor` | método | `isFollowerTooFarFromBossForQuesting` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:269` | `BotQuestingDecisionMonitor` | método | `getFollowerTargetDistanceQuesting` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:281` | `BotQuestingDecisionMonitor` | método | `isFollowerTooFarFromBossForCombat` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingDecisionMonitor.cs:282` | `BotQuestingDecisionMonitor` | método | `getFollowerTargetDistanceCombat` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:22` | `BotQuestingMonitor` | propriedade | `HasABoss` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:23` | `BotQuestingMonitor` | propriedade | `HasAQuestingBoss` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:24` | `BotQuestingMonitor` | propriedade | `DoesBossNeedHelp` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:26` | `BotQuestingMonitor` | propriedade | `IsQuesting` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:27` | `BotQuestingMonitor` | propriedade | `IsFollowing` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:28` | `BotQuestingMonitor` | propriedade | `IsRegrouping` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:29` | `BotQuestingMonitor` | propriedade | `ShouldWaitForFollowers` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:30` | `BotQuestingMonitor` | propriedade | `FollowersNeedToTeleport` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:32` | `BotQuestingMonitor` | campo | `followersTooFarTimer` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:34` | `BotQuestingMonitor` | propriedade | `DistanceToBoss` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:35` | `BotQuestingMonitor` | propriedade | `NeedToRegroupWithFollowers` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:36` | `BotQuestingMonitor` | propriedade | `StuckTooManyTimes` | public | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:38` | `BotQuestingMonitor` | construtor | `BotQuestingMonitor` |  | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:40` | `BotQuestingMonitor` | método | `UpdateIfQuesting` | public override | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:70` | `BotQuestingMonitor` | método | `isQuesting` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:71` | `BotQuestingMonitor` | método | `isFollowing` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:72` | `BotQuestingMonitor` | método | `isRegrouping` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:74` | `BotQuestingMonitor` | método | `shouldWaitForFollowers` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:102` | `BotQuestingMonitor` | método | `doesBossNeedHelp` | private | |
| `Client/BotLogic/BotMonitor/Monitors/BotQuestingMonitor.cs:122` | `BotQuestingMonitor` | método | `followersNeedToTeleport` | private | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:20` | `ExternalModHandler` | propriedade | `SAINModInfo` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:21` | `ExternalModHandler` | propriedade | `LootingBotsModInfo` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:22` | `ExternalModHandler` | propriedade | `FikaModInfo` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:23` | `ExternalModHandler` | propriedade | `HeadlessModInfo` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:25` | `ExternalModHandler` | campo | `externalMods` | private static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:33` | `ExternalModHandler` | método | `CreateExtractFunction` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:34` | `ExternalModHandler` | método | `CreateHearingFunction` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:35` | `ExternalModHandler` | método | `CreateLootFunction` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:37` | `ExternalModHandler` | método | `GetMinimumCombatLayerPriority` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:38` | `ExternalModHandler` | método | `GetSearchTimeAfterCombat` | public static | |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:40` | `ExternalModHandler` | método | `CheckForExternalMods` | public static | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs:12` | `AbstractBaseExternalFunction` | propriedade | `BotOwner` | protected | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs:14` | `AbstractBaseExternalFunction` | construtor | `AbstractBaseExternalFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:13` | `AbstractBaseExternalFunctionWithMonitor` | propriedade | `MonitoredLayerName` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:15` | `AbstractBaseExternalFunctionWithMonitor` | campo | `layerMonitor` | private | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:17` | `AbstractBaseExternalFunctionWithMonitor` | propriedade | `CanMonitoredLayerBeUsed` | public | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:19` | `AbstractBaseExternalFunctionWithMonitor` | construtor | `AbstractBaseExternalFunctionWithMonitor` |  | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:25` | `AbstractBaseExternalFunctionWithMonitor` | método | `CanUseMonitoredLayer` | public | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:26` | `AbstractBaseExternalFunctionWithMonitor` | método | `ResetMonitoredLayerCanUseTimer` | public | |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:28` | `AbstractBaseExternalFunctionWithMonitor` | método | `IsMonitoredLayerActive` | public | |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:12` | `AbstractExtractFunction` | construtor | `AbstractExtractFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:16` | `AbstractExtractFunction` | método | `IsTryingToExtract` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:17` | `AbstractExtractFunction` | método | `TryInstructBotToExtract` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:15` | `InternalExtractFunction` | propriedade | `MonitoredLayerName` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:17` | `InternalExtractFunction` | construtor | `InternalExtractFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:22` | `InternalExtractFunction` | método | `IsTryingToExtract` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:24` | `InternalExtractFunction` | método | `TryInstructBotToExtract` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:43` | `InternalExtractFunction` | método | `tryExtractSingleBot` | private | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:15` | `SAINExtractFunction` | propriedade | `MonitoredLayerName` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:17` | `SAINExtractFunction` | construtor | `SAINExtractFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:22` | `SAINExtractFunction` | método | `IsTryingToExtract` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:24` | `SAINExtractFunction` | método | `tryExtractSingleBot` | private | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:25` | `SAINExtractFunction` | método | `trySetExfilForBot` | private | |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:27` | `SAINExtractFunction` | método | `TryInstructBotToExtract` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs:12` | `AbstractHearingFunction` | construtor | `AbstractHearingFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs:17` | `AbstractHearingFunction` | método | `TryIgnoreHearing` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs:12` | `InternalHearingFunction` | construtor | `InternalHearingFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs:17` | `InternalHearingFunction` | método | `TryIgnoreHearing` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs:15` | `SAINHearingFunction` | construtor | `SAINHearingFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs:20` | `SAINHearingFunction` | método | `TryIgnoreHearing` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:12` | `AbstractLootFunction` | construtor | `AbstractLootFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:16` | `AbstractLootFunction` | método | `IsSearchingForLoot` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:17` | `AbstractLootFunction` | método | `IsLooting` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:18` | `AbstractLootFunction` | método | `TryPreventBotFromLooting` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:19` | `AbstractLootFunction` | método | `TryForceBotToScanLoot` | public abstract | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:12` | `InternalLootFunction` | propriedade | `MonitoredLayerName` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:14` | `InternalLootFunction` | construtor | `InternalLootFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:19` | `InternalLootFunction` | método | `IsSearchingForLoot` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:24` | `InternalLootFunction` | método | `IsLooting` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:29` | `InternalLootFunction` | método | `TryPreventBotFromLooting` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:34` | `InternalLootFunction` | método | `TryForceBotToScanLoot` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:15` | `LootingBotsLootFunction` | propriedade | `MonitoredLayerName` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:17` | `LootingBotsLootFunction` | propriedade | `_lootingLogicName` | private static | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:19` | `LootingBotsLootFunction` | construtor | `LootingBotsLootFunction` |  | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:24` | `LootingBotsLootFunction` | método | `IsSearchingForLoot` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:26` | `LootingBotsLootFunction` | método | `IsLooting` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:32` | `LootingBotsLootFunction` | método | `TryPreventBotFromLooting` | public override | |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:48` | `LootingBotsLootFunction` | método | `TryForceBotToScanLoot` | public override | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:18` | `LootingBotsInterop` | campo | `_LootingBotsLoadedChecked` | private static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:19` | `LootingBotsInterop` | campo | `_LootingBotsInteropInited` | private static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:21` | `LootingBotsInterop` | campo | `_IsLootingBotsLoaded` | private static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:22` | `LootingBotsInterop` | campo | `_LootingBotsExternalType` | private static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:23` | `LootingBotsInterop` | campo | `_ForceBotToScanLootMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:24` | `LootingBotsInterop` | campo | `_PreventBotFromLootingMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:29` | `LootingBotsInterop` | método | `IsLootingBotsLoaded` | public static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:44` | `LootingBotsInterop` | método | `Init` | public static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:70` | `LootingBotsInterop` | método | `TryForceBotToScanLoot` | public static | |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:81` | `LootingBotsInterop` | método | `TryPreventBotFromLooting` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:19` | `SAINInterop` | campo | `_SAINLoadedChecked` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:20` | `SAINInterop` | campo | `_SAINInteropInited` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:22` | `SAINInterop` | campo | `_IsSAINLoaded` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:23` | `SAINInterop` | campo | `_SAINExternalType` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:25` | `SAINInterop` | campo | `_ExtractBotMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:26` | `SAINInterop` | campo | `_SetExfilForBotMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:27` | `SAINInterop` | campo | `_IsPathTowardEnemyMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:28` | `SAINInterop` | campo | `_TimeSinceSenseEnemyMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:29` | `SAINInterop` | campo | `_CanBotQuestMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:30` | `SAINInterop` | campo | `_GetExtractedBotsMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:31` | `SAINInterop` | campo | `_GetExtractionInfosMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:32` | `SAINInterop` | campo | `_IgnoreHearingMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:33` | `SAINInterop` | campo | `_GetPersonalityMethod` | private static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:38` | `SAINInterop` | método | `IsSAINLoaded` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:53` | `SAINInterop` | método | `Init` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:91` | `SAINInterop` | método | `IgnoreHearing` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:105` | `SAINInterop` | método | `GetPersonality` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:121` | `SAINInterop` | método | `GetExtractedBots` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:136` | `SAINInterop` | método | `GetExtractedBots` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:149` | `SAINInterop` | método | `TryExtractBot` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:160` | `SAINInterop` | método | `TrySetExfilForBot` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:176` | `SAINInterop` | método | `IsPathTowardEnemy` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:193` | `SAINInterop` | método | `CanBotQuest` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:201` | `SAINInterop` | método | `TimeSinceSenseEnemy` | public static | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:213` | `ExtractionInfo` | construtor | `ExtractionInfo` |  | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:222` | `ExtractionInfo` | campo | `BotNickname` | public readonly | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:223` | `ExtractionInfo` | campo | `ProfileID` | public readonly | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:224` | `ExtractionInfo` | campo | `Reason` | public readonly | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:225` | `ExtractionInfo` | campo | `ExtractionPoint` | public readonly | |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:226` | `ExtractionInfo` | campo | `TimeExtracted` | public readonly | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:20` | `AbstractExternalModInfo` | propriedade | `GUID` | public abstract | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:22` | `AbstractExternalModInfo` | propriedade | `MinCompatibleVersion` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:23` | `AbstractExternalModInfo` | propriedade | `MaxCompatibleVersion` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:25` | `AbstractExternalModInfo` | propriedade | `IsInstalled` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:26` | `AbstractExternalModInfo` | propriedade | `PluginInfo` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:28` | `AbstractExternalModInfo` | propriedade | `IncompatibilityMessage` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:29` | `AbstractExternalModInfo` | método | `IsCompatible` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:31` | `AbstractExternalModInfo` | propriedade | `CanUseInterop` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:32` | `AbstractExternalModInfo` | método | `CheckInteropAvailability` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:34` | `AbstractExternalModInfo` | campo | `checkedIfInstalled` | private | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:36` | `AbstractExternalModInfo` | método | `CreateExtractFunction` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:37` | `AbstractExternalModInfo` | método | `CreateHearingFunction` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:38` | `AbstractExternalModInfo` | método | `CreateLootFunction` | public virtual | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:40` | `AbstractExternalModInfo` | método | `CheckIfInstalled` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:65` | `AbstractExternalModInfo` | método | `IsVersionCompatible` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:76` | `AbstractExternalModInfo` | método | `GetVersion` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:86` | `AbstractExternalModInfo` | método | `GetName` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:9` | `FikaModInfo` | propriedade | `GUID` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:11` | `FikaModInfo` | propriedade | `MinCompatibleVersion` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:12` | `FikaModInfo` | propriedade | `MaxCompatibleVersion` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:14` | `FikaModInfo` | propriedade | `IncompatibilityMessage` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:16` | `FikaModInfo` | método | `IsCompatible` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:36` | `FikaModInfo` | método | `CheckInteropAvailability` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:13` | `HeadlessModInfo` | propriedade | `GUID` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:15` | `HeadlessModInfo` | propriedade | `MinCompatibleVersion` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:16` | `HeadlessModInfo` | propriedade | `MaxCompatibleVersion` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:18` | `HeadlessModInfo` | propriedade | `IncompatibilityMessage` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:20` | `HeadlessModInfo` | campo | `RunMemoryCleanupMethod` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:22` | `HeadlessModInfo` | método | `IsCompatible` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:49` | `HeadlessModInfo` | método | `CheckInteropAvailability` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:51` | `HeadlessModInfo` | método | `TryGetHeadlessSpawnPoint` | public static | |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:15` | `LootingBotsModInfo` | propriedade | `GUID` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:17` | `LootingBotsModInfo` | método | `CheckInteropAvailability` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:31` | `LootingBotsModInfo` | método | `CreateLootFunction` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:18` | `SAINModInfo` | propriedade | `GUID` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:20` | `SAINModInfo` | campo | `minimumBrainLayerPrioritiesForBrains` | private | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:21` | `SAINModInfo` | campo | `searchTimeAfterCombatForBrains` | private | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:23` | `SAINModInfo` | método | `IsSAINLayer` | public static | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:25` | `SAINModInfo` | método | `CheckInteropAvailability` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:39` | `SAINModInfo` | método | `CreateExtractFunction` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:49` | `SAINModInfo` | método | `CreateHearingFunction` | public override | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:59` | `SAINModInfo` | método | `GetSearchTimeAfterCombat` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:76` | `SAINModInfo` | método | `GetMinimumLayerPriority` | public | |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:89` | `SAINModInfo` | método | `findMinimumLayerPriority` | private | |
| `Client/BotLogic/Follow/BossRegroupAction.cs:17` | `BossRegroupAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Follow/BossRegroupAction.cs:19` | `BossRegroupAction` | construtor | `BossRegroupAction` |  | |
| `Client/BotLogic/Follow/BossRegroupAction.cs:24` | `BossRegroupAction` | método | `Start` | public override | |
| `Client/BotLogic/Follow/BossRegroupAction.cs:29` | `BossRegroupAction` | método | `Stop` | public override | |
| `Client/BotLogic/Follow/BossRegroupAction.cs:34` | `BossRegroupAction` | método | `Update` | public override | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:16` | `BotFollowerLayer` | campo | `maxDistanceFromBoss` | private | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:18` | `BotFollowerLayer` | construtor | `BotFollowerLayer` |  | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:23` | `BotFollowerLayer` | método | `GetName` | public override | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:28` | `BotFollowerLayer` | método | `GetNextAction` | public override | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:33` | `BotFollowerLayer` | método | `IsCurrentActionEnding` | public override | |
| `Client/BotLogic/Follow/BotFollowerLayer.cs:38` | `BotFollowerLayer` | método | `IsActive` | public override | |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:14` | `BotFollowerRegroupLayer` | construtor | `BotFollowerRegroupLayer` |  | |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:19` | `BotFollowerRegroupLayer` | método | `GetName` | public override | |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:24` | `BotFollowerRegroupLayer` | método | `GetNextAction` | public override | |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:29` | `BotFollowerRegroupLayer` | método | `IsCurrentActionEnding` | public override | |
| `Client/BotLogic/Follow/BotFollowerRegroupLayer.cs:34` | `BotFollowerRegroupLayer` | método | `IsActive` | public override | |
| `Client/BotLogic/Follow/FollowBossAction.cs:15` | `FollowBossAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Follow/FollowBossAction.cs:17` | `FollowBossAction` | construtor | `FollowBossAction` |  | |
| `Client/BotLogic/Follow/FollowBossAction.cs:22` | `FollowBossAction` | método | `Start` | public override | |
| `Client/BotLogic/Follow/FollowBossAction.cs:27` | `FollowBossAction` | método | `Stop` | public override | |
| `Client/BotLogic/Follow/FollowBossAction.cs:32` | `FollowBossAction` | método | `Update` | public override | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:17` | `FollowerRegroupAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:19` | `FollowerRegroupAction` | construtor | `FollowerRegroupAction` |  | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:24` | `FollowerRegroupAction` | método | `Start` | public override | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:29` | `FollowerRegroupAction` | método | `Stop` | public override | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:34` | `FollowerRegroupAction` | método | `Update` | public override | |
| `Client/BotLogic/Follow/FollowerRegroupAction.cs:90` | `FollowerRegroupAction` | método | `getTargetPosition` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:12` | `BotHiveMindAbstractSensor` | campo | `botState` | protected | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:13` | `BotHiveMindAbstractSensor` | campo | `defaultValue` | protected | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:15` | `BotHiveMindAbstractSensor` | construtor | `BotHiveMindAbstractSensor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:20` | `BotHiveMindAbstractSensor` | construtor | `BotHiveMindAbstractSensor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:25` | `BotHiveMindAbstractSensor` | método | `RegisterBot` | public virtual | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:38` | `BotHiveMindAbstractSensor` | método | `IsBotRegistered` | public | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:48` | `BotHiveMindAbstractSensor` | método | `Update` | public virtual | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:70` | `BotHiveMindAbstractSensor` | método | `UpdateForBot` | public virtual | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:75` | `BotHiveMindAbstractSensor` | método | `CheckForBot` | public virtual | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:80` | `BotHiveMindAbstractSensor` | método | `CheckForBossOfBot` | public virtual | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:85` | `BotHiveMindAbstractSensor` | método | `CheckForFollowers` | public virtual | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:90` | `BotHiveMindAbstractSensor` | método | `CheckForGroup` | public virtual | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:96` | `BotHiveMindAbstractSensor` | método | `updateDictionaryValue` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:113` | `BotHiveMindAbstractSensor` | método | `checkBotState` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:123` | `BotHiveMindAbstractSensor` | método | `checkStateForAnyFollowers` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindAbstractSensor.cs:146` | `BotHiveMindAbstractSensor` | método | `checkStateForAnyGroupMembers` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs:13` | `BotHiveMindCanQuestSensor` | construtor | `BotHiveMindCanQuestSensor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindCanQuestSensor.cs:18` | `BotHiveMindCanQuestSensor` | método | `Update` | public override | |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs:13` | `BotHiveMindCanSprintToObjectiveSensor` | construtor | `BotHiveMindCanSprintToObjectiveSensor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindCanSprintToObjectiveSensor.cs:18` | `BotHiveMindCanSprintToObjectiveSensor` | método | `Update` | public override | |
| `Client/BotLogic/HiveMind/BotHiveMindIsInCombatSensor.cs:11` | `BotHiveMindIsInCombatSensor` | construtor | `BotHiveMindIsInCombatSensor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindIsSuspiciousSensor.cs:11` | `BotHiveMindIsSuspiciousSensor` | construtor | `BotHiveMindIsSuspiciousSensor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:34` | `BotHiveMindMonitor` | campo | `deadBots` | internal static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:35` | `BotHiveMindMonitor` | campo | `botBosses` | internal static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:36` | `BotHiveMindMonitor` | campo | `botFollowers` | internal static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:38` | `BotHiveMindMonitor` | campo | `sensors` | private static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:40` | `BotHiveMindMonitor` | construtor | `BotHiveMindMonitor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:51` | `BotHiveMindMonitor` | método | `Clear` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:60` | `BotHiveMindMonitor` | método | `Update` | protected | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:82` | `BotHiveMindMonitor` | método | `UpdateValueForBot` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:88` | `BotHiveMindMonitor` | método | `GetValueForBot` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:94` | `BotHiveMindMonitor` | método | `GetValueForBossOfBot` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:100` | `BotHiveMindMonitor` | método | `GetValueForFollowers` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:106` | `BotHiveMindMonitor` | método | `GetValueForGroup` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:112` | `BotHiveMindMonitor` | método | `GetLastLootingTimeForBoss` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:121` | `BotHiveMindMonitor` | método | `RegisterBot` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:144` | `BotHiveMindMonitor` | método | `IsRegistered` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:154` | `BotHiveMindMonitor` | método | `HasBoss` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:159` | `BotHiveMindMonitor` | método | `HasFollowers` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:164` | `BotHiveMindMonitor` | método | `GetBoss` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:169` | `BotHiveMindMonitor` | método | `GetFollowers` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:174` | `BotHiveMindMonitor` | método | `GetAllGroupMembers` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:186` | `BotHiveMindMonitor` | método | `GetActiveBrainLayerOfBoss` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:196` | `BotHiveMindMonitor` | método | `GetDistanceToBoss` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:206` | `BotHiveMindMonitor` | método | `GetLocationOfBoss` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:216` | `BotHiveMindMonitor` | método | `GetLocationOfNearestGroupMember` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:244` | `BotHiveMindMonitor` | método | `SeparateBotFromGroup` | public static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:348` | `BotHiveMindMonitor` | método | `throwIfSensorNotRegistred` | private static | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:356` | `BotHiveMindMonitor` | método | `updateBosses` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:398` | `BotHiveMindMonitor` | método | `addBossFollower` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindMonitor.cs:425` | `BotHiveMindMonitor` | método | `updateBossFollowers` | private | |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:12` | `BotHiveMindWantsToLootSensor` | campo | `botLastLootingTime` | private static | |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:14` | `BotHiveMindWantsToLootSensor` | construtor | `BotHiveMindWantsToLootSensor` |  | |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:19` | `BotHiveMindWantsToLootSensor` | método | `RegisterBot` | public override | |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:29` | `BotHiveMindWantsToLootSensor` | método | `UpdateForBot` | public override | |
| `Client/BotLogic/HiveMind/BotHiveMindWantsToLootSensor.cs:39` | `BotHiveMindWantsToLootSensor` | método | `GetLastLootingTimeForBoss` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:21` | `LogicLayerMonitor` | propriedade | `LayerName` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:23` | `LogicLayerMonitor` | campo | `botOwner` | private | |
| `Client/BotLogic/LogicLayerMonitor.cs:24` | `LogicLayerMonitor` | campo | `layer` | private | |
| `Client/BotLogic/LogicLayerMonitor.cs:25` | `LogicLayerMonitor` | campo | `maxLayerSearchTimer` | private | |
| `Client/BotLogic/LogicLayerMonitor.cs:26` | `LogicLayerMonitor` | campo | `canUseTimer` | private | |
| `Client/BotLogic/LogicLayerMonitor.cs:27` | `LogicLayerMonitor` | campo | `lastRequestedTimer` | private | |
| `Client/BotLogic/LogicLayerMonitor.cs:28` | `LogicLayerMonitor` | campo | `maxLayerSearchTime` | private | |
| `Client/BotLogic/LogicLayerMonitor.cs:30` | `LogicLayerMonitor` | propriedade | `CanLayerBeUsed` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:31` | `LogicLayerMonitor` | propriedade | `TimeSinceLastRequested` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:33` | `LogicLayerMonitor` | campo | `_QuestingBotsBrainLayers` | private static | |
| `Client/BotLogic/LogicLayerMonitor.cs:50` | `LogicLayerMonitor` | campo | `_QuestingBotsBrainLayerNames` | private static | |
| `Client/BotLogic/LogicLayerMonitor.cs:64` | `LogicLayerMonitor` | método | `Init` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:72` | `LogicLayerMonitor` | método | `Init` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:79` | `LogicLayerMonitor` | método | `Update` | protected | |
| `Client/BotLogic/LogicLayerMonitor.cs:92` | `LogicLayerMonitor` | método | `IsLayerRequested` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:121` | `LogicLayerMonitor` | método | `CanUseLayer` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:138` | `LogicLayerMonitor` | método | `RestartCanUseTimer` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:143` | `LogicLayerMonitor` | método | `GetActiveLogicReason` | public | |
| `Client/BotLogic/LogicLayerMonitor.cs:159` | `LogicLayerMonitor` | método | `GetBrainLayersForBot` | public static | |
| `Client/BotLogic/LogicLayerMonitor.cs:191` | `LogicLayerMonitor` | método | `GetBrainLayerNamesForBot` | public static | |
| `Client/BotLogic/LogicLayerMonitor.cs:197` | `LogicLayerMonitor` | método | `GetBrainLayerForBot` | public static | |
| `Client/BotLogic/LogicLayerMonitor.cs:219` | `LogicLayerMonitor` | método | `IsBrainLayerActiveForBot` | public static | |
| `Client/BotLogic/LogicLayerMonitor.cs:231` | `LogicLayerMonitor` | campo | `bigBrainCustomLayerWrapperTypeName` | private static | |
| `Client/BotLogic/LogicLayerMonitor.cs:232` | `LogicLayerMonitor` | método | `GetExternalCustomLayer` | public static | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:18` | `AbstractInteractWithNearbyDoorsAction` | campo | `desiredInteractionType` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:19` | `AbstractInteractWithNearbyDoorsAction` | campo | `interactIfLocked` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:21` | `AbstractInteractWithNearbyDoorsAction` | campo | `nearbyDoors` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:22` | `AbstractInteractWithNearbyDoorsAction` | campo | `targetDoor` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:23` | `AbstractInteractWithNearbyDoorsAction` | campo | `interactionPosition` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:24` | `AbstractInteractWithNearbyDoorsAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:26` | `AbstractInteractWithNearbyDoorsAction` | construtor | `AbstractInteractWithNearbyDoorsAction` |  | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:32` | `AbstractInteractWithNearbyDoorsAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:43` | `AbstractInteractWithNearbyDoorsAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:50` | `AbstractInteractWithNearbyDoorsAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:132` | `AbstractInteractWithNearbyDoorsAction` | método | `tryGoToPosition` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:159` | `AbstractInteractWithNearbyDoorsAction` | método | `tryUpdateTargetDoor` | private | |
| `Client/BotLogic/Objective/AbstractInteractWithNearbyDoorsAction.cs:181` | `AbstractInteractWithNearbyDoorsAction` | método | `tryFindNextOpenDoor` | private | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:17` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `FAKE_STASH_NAME` | private const | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:19` | `AbstractWorldInteractiveObjectInteractionAction` | propriedade | `DesiredInteractionType` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:20` | `AbstractWorldInteractiveObjectInteractionAction` | propriedade | `DesiredWorldInteractiveObject` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:22` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `interactIfLocked` | private | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:23` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `random` | private | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:24` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `keyComponent` | private | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:25` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `bundleLoader` | private | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:26` | `AbstractWorldInteractiveObjectInteractionAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:39` | `AbstractWorldInteractiveObjectInteractionAction` | construtor | `AbstractWorldInteractiveObjectInteractionAction` |  | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:45` | `AbstractWorldInteractiveObjectInteractionAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:52` | `AbstractWorldInteractiveObjectInteractionAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:59` | `AbstractWorldInteractiveObjectInteractionAction` | método | `WorldInteractiveObjectExistsForQuestStep` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:71` | `AbstractWorldInteractiveObjectInteractionAction` | método | `DoesWorldInteractiveObjectNeedToBeUnlocked` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:110` | `AbstractWorldInteractiveObjectInteractionAction` | método | `DoesWorldInteractiveObjectNeedToBeBreached` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:131` | `AbstractWorldInteractiveObjectInteractionAction` | método | `IsWorldInteractiveObjectAllowedToBeUnlocked` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:160` | `AbstractWorldInteractiveObjectInteractionAction` | método | `DoesBotHaveCorrectKey` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:172` | `AbstractWorldInteractiveObjectInteractionAction` | método | `TryGiveKeyToBot` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:197` | `AbstractWorldInteractiveObjectInteractionAction` | método | `MustWaitForKeyBundleToLoad` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:242` | `AbstractWorldInteractiveObjectInteractionAction` | método | `TryGoToWorldInteractiveObject` | protected | |
| `Client/BotLogic/Objective/AbstractWorldInteractiveObjectInteractionAction.cs:284` | `AbstractWorldInteractiveObjectInteractionAction` | método | `TryExecuteInteraction` | protected | |
| `Client/BotLogic/Objective/AmbushAction.cs:13` | `AmbushAction` | campo | `allowedToIgnoreHearing` | private | |
| `Client/BotLogic/Objective/AmbushAction.cs:14` | `AmbushAction` | campo | `isIgnoringHearing` | private | |
| `Client/BotLogic/Objective/AmbushAction.cs:16` | `AmbushAction` | construtor | `AmbushAction` |  | |
| `Client/BotLogic/Objective/AmbushAction.cs:21` | `AmbushAction` | construtor | `AmbushAction` |  | |
| `Client/BotLogic/Objective/AmbushAction.cs:26` | `AmbushAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/AmbushAction.cs:35` | `AmbushAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/AmbushAction.cs:51` | `AmbushAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:18` | `BotObjectiveLayer` | construtor | `BotObjectiveLayer` |  | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:23` | `BotObjectiveLayer` | método | `GetName` | public override | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:28` | `BotObjectiveLayer` | método | `GetNextAction` | public override | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:33` | `BotObjectiveLayer` | método | `IsCurrentActionEnding` | public override | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:38` | `BotObjectiveLayer` | método | `IsActive` | public override | |
| `Client/BotLogic/Objective/BotObjectiveLayer.cs:80` | `BotObjectiveLayer` | método | `trySetNextAction` | private | |
| `Client/BotLogic/Objective/CloseNearbyDoorsAction.cs:10` | `CloseNearbyDoorsAction` | construtor | `CloseNearbyDoorsAction` |  | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:19` | `GoToObjectiveAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:20` | `GoToObjectiveAction` | campo | `unlockDebounceTimer` | private | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:22` | `GoToObjectiveAction` | propriedade | `unlockDebounceTime` | private | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:24` | `GoToObjectiveAction` | construtor | `GoToObjectiveAction` |  | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:29` | `GoToObjectiveAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:34` | `GoToObjectiveAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:39` | `GoToObjectiveAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:113` | `GoToObjectiveAction` | método | `tryMoveToObjective` | private | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:218` | `GoToObjectiveAction` | método | `isAllowedToUnlockDoors` | private | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:251` | `GoToObjectiveAction` | método | `tryFindLockedDoorToOpen` | private | |
| `Client/BotLogic/Objective/GoToObjectiveAction.cs:274` | `GoToObjectiveAction` | método | `ensureRequiredDoorIsOpen` | private | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:15` | `HoldAtObjectiveAction` | campo | `maxWanderDistance` | private | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:16` | `HoldAtObjectiveAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:18` | `HoldAtObjectiveAction` | construtor | `HoldAtObjectiveAction` |  | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:23` | `HoldAtObjectiveAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:35` | `HoldAtObjectiveAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/HoldAtObjectiveAction.cs:44` | `HoldAtObjectiveAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/OpenNearbyDoorsAction.cs:10` | `OpenNearbyDoorsAction` | construtor | `OpenNearbyDoorsAction` |  | |
| `Client/BotLogic/Objective/PlantItemAction.cs:12` | `PlantItemAction` | construtor | `PlantItemAction` |  | |
| `Client/BotLogic/Objective/PlantItemAction.cs:17` | `PlantItemAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/PlantItemAction.cs:24` | `PlantItemAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/PlantItemAction.cs:31` | `PlantItemAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/SnipeAction.cs:12` | `SnipeAction` | construtor | `SnipeAction` |  | |
| `Client/BotLogic/Objective/TeleportAction.cs:15` | `TeleportAction` | campo | `teleportTargetPosition` | private | |
| `Client/BotLogic/Objective/TeleportAction.cs:16` | `TeleportAction` | campo | `wasStuck` | private | |
| `Client/BotLogic/Objective/TeleportAction.cs:18` | `TeleportAction` | construtor | `TeleportAction` |  | |
| `Client/BotLogic/Objective/TeleportAction.cs:23` | `TeleportAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/TeleportAction.cs:45` | `TeleportAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/TeleportAction.cs:52` | `TeleportAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/TeleportAction.cs:113` | `TeleportAction` | método | `tryGoToPosition` | private | |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:15` | `ToggleSwitchAction` | construtor | `ToggleSwitchAction` |  | |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:20` | `ToggleSwitchAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:54` | `ToggleSwitchAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/ToggleSwitchAction.cs:59` | `ToggleSwitchAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:16` | `UnlockDoorAction` | campo | `interactionPosition` | private | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:18` | `UnlockDoorAction` | construtor | `UnlockDoorAction` |  | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:23` | `UnlockDoorAction` | método | `Start` | public override | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:65` | `UnlockDoorAction` | método | `Stop` | public override | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:70` | `UnlockDoorAction` | método | `Update` | public override | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:138` | `UnlockDoorAction` | método | `InteractionComplete` | private | |
| `Client/BotLogic/Objective/UnlockDoorAction.cs:154` | `UnlockDoorAction` | método | `GetDoorInteractionPosition` | private | |
| `Client/BotLogic/Sleep/SleepingAction.cs:14` | `SleepingAction` | construtor | `SleepingAction` |  | |
| `Client/BotLogic/Sleep/SleepingAction.cs:19` | `SleepingAction` | método | `Start` | public override | |
| `Client/BotLogic/Sleep/SleepingAction.cs:31` | `SleepingAction` | método | `Stop` | public override | |
| `Client/BotLogic/Sleep/SleepingAction.cs:44` | `SleepingAction` | método | `Update` | public override | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:17` | `SleepingLayer` | campo | `objectiveManager` | private | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:19` | `SleepingLayer` | construtor | `SleepingLayer` |  | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:24` | `SleepingLayer` | método | `GetName` | public override | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:29` | `SleepingLayer` | método | `GetNextAction` | public override | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:34` | `SleepingLayer` | método | `IsCurrentActionEnding` | public override | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:39` | `SleepingLayer` | método | `IsActive` | public override | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:133` | `SleepingLayer` | método | `isQuestingOrExtracting` | private | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:154` | `SleepingLayer` | método | `isSleeplessBot` | private | |
| `Client/BotLogic/Sleep/SleepingLayer.cs:173` | `SleepingLayer` | método | `getMapSpecificHumanDistance` | private | |
| `Client/Components/BotObjectiveManager.cs:24` | `BotObjectiveManager` | propriedade | `IsInitialized` | public | |
| `Client/Components/BotObjectiveManager.cs:25` | `BotObjectiveManager` | propriedade | `IsQuestingAllowed` | public | |
| `Client/Components/BotObjectiveManager.cs:26` | `BotObjectiveManager` | propriedade | `StuckCount` | public | |
| `Client/Components/BotObjectiveManager.cs:27` | `BotObjectiveManager` | propriedade | `PauseRequest` | public | |
| `Client/Components/BotObjectiveManager.cs:28` | `BotObjectiveManager` | propriedade | `BotSprintingController` | public | |
| `Client/Components/BotObjectiveManager.cs:29` | `BotObjectiveManager` | propriedade | `BotMonitor` | public | |
| `Client/Components/BotObjectiveManager.cs:30` | `BotObjectiveManager` | propriedade | `BotPath` | public | |
| `Client/Components/BotObjectiveManager.cs:31` | `BotObjectiveManager` | propriedade | `DoorToOpen` | public | |
| `Client/Components/BotObjectiveManager.cs:32` | `BotObjectiveManager` | propriedade | `LastCorner` | public | |
| `Client/Components/BotObjectiveManager.cs:34` | `BotObjectiveManager` | campo | `botOwner` | private | |
| `Client/Components/BotObjectiveManager.cs:35` | `BotObjectiveManager` | campo | `assignment` | private | |
| `Client/Components/BotObjectiveManager.cs:36` | `BotObjectiveManager` | campo | `lastAssignment` | private | |
| `Client/Components/BotObjectiveManager.cs:37` | `BotObjectiveManager` | campo | `exfiltrationPoint` | private | |
| `Client/Components/BotObjectiveManager.cs:38` | `BotObjectiveManager` | campo | `timeSpentAtObjectiveTimer` | private | |
| `Client/Components/BotObjectiveManager.cs:39` | `BotObjectiveManager` | campo | `botQuestBuilder` | private | |
| `Client/Components/BotObjectiveManager.cs:41` | `BotObjectiveManager` | propriedade | `Position` | public | |
| `Client/Components/BotObjectiveManager.cs:42` | `BotObjectiveManager` | propriedade | `LookToPosition` | public | |
| `Client/Components/BotObjectiveManager.cs:43` | `BotObjectiveManager` | propriedade | `TargetPosition` | public | |
| `Client/Components/BotObjectiveManager.cs:44` | `BotObjectiveManager` | propriedade | `IsJobAssignmentActive` | public | |
| `Client/Components/BotObjectiveManager.cs:45` | `BotObjectiveManager` | propriedade | `HasTeleportingAssignment` | public | |
| `Client/Components/BotObjectiveManager.cs:46` | `BotObjectiveManager` | propriedade | `HasCompletePath` | public | |
| `Client/Components/BotObjectiveManager.cs:47` | `BotObjectiveManager` | propriedade | `DoorIDToUnlockForObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:48` | `BotObjectiveManager` | propriedade | `InteractionPositionForDoorToUnlockForObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:49` | `BotObjectiveManager` | propriedade | `MustUnlockDoor` | public | |
| `Client/Components/BotObjectiveManager.cs:50` | `BotObjectiveManager` | propriedade | `CurrentQuestAction` | public | |
| `Client/Components/BotObjectiveManager.cs:51` | `BotObjectiveManager` | propriedade | `MinElapsedActionTime` | public | |
| `Client/Components/BotObjectiveManager.cs:52` | `BotObjectiveManager` | propriedade | `ChanceOfHavingKey` | public | |
| `Client/Components/BotObjectiveManager.cs:53` | `BotObjectiveManager` | propriedade | `MaxDistanceForCurrentStep` | public | |
| `Client/Components/BotObjectiveManager.cs:54` | `BotObjectiveManager` | propriedade | `IgnoreHearing` | public | |
| `Client/Components/BotObjectiveManager.cs:55` | `BotObjectiveManager` | propriedade | `ForceUnlock` | public | |
| `Client/Components/BotObjectiveManager.cs:56` | `BotObjectiveManager` | propriedade | `PrioritizeQuestingOverFollowing` | public | |
| `Client/Components/BotObjectiveManager.cs:57` | `BotObjectiveManager` | propriedade | `WaitTimeAfterCompleting` | public | |
| `Client/Components/BotObjectiveManager.cs:59` | `BotObjectiveManager` | propriedade | `TimeSpentAtObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:60` | `BotObjectiveManager` | propriedade | `DistanceToObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:61` | `BotObjectiveManager` | propriedade | `DistanceFromLastObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:63` | `BotObjectiveManager` | método | `IsCloseToObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:64` | `BotObjectiveManager` | método | `IsCloseToObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:66` | `BotObjectiveManager` | método | `StartJobAssigment` | public | |
| `Client/Components/BotObjectiveManager.cs:67` | `BotObjectiveManager` | método | `ReportIncompletePath` | public | |
| `Client/Components/BotObjectiveManager.cs:68` | `BotObjectiveManager` | método | `RetryPath` | public | |
| `Client/Components/BotObjectiveManager.cs:70` | `BotObjectiveManager` | método | `TimeSinceJobAssigmentStarted` | public | |
| `Client/Components/BotObjectiveManager.cs:72` | `BotObjectiveManager` | método | `ToString` | public override | |
| `Client/Components/BotObjectiveManager.cs:83` | `BotObjectiveManager` | método | `Init` | public | |
| `Client/Components/BotObjectiveManager.cs:118` | `BotObjectiveManager` | método | `updateBotType` | private | |
| `Client/Components/BotObjectiveManager.cs:152` | `BotObjectiveManager` | método | `Update` | protected | |
| `Client/Components/BotObjectiveManager.cs:233` | `BotObjectiveManager` | método | `CloneCurrentJobAssignment` | public | |
| `Client/Components/BotObjectiveManager.cs:241` | `BotObjectiveManager` | método | `SetObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:264` | `BotObjectiveManager` | método | `CompleteObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:288` | `BotObjectiveManager` | método | `FailObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:293` | `BotObjectiveManager` | método | `TryChangeObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:314` | `BotObjectiveManager` | método | `UnlockDoor` | public | |
| `Client/Components/BotObjectiveManager.cs:319` | `BotObjectiveManager` | método | `DoorIsUnlocked` | public | |
| `Client/Components/BotObjectiveManager.cs:324` | `BotObjectiveManager` | método | `StopQuesting` | public | |
| `Client/Components/BotObjectiveManager.cs:330` | `BotObjectiveManager` | método | `CanSprintToObjective` | public | |
| `Client/Components/BotObjectiveManager.cs:365` | `BotObjectiveManager` | método | `IsAllowedToTakeABreak` | public | |
| `Client/Components/BotObjectiveManager.cs:384` | `BotObjectiveManager` | método | `IsAllowedToInvestigate` | public | |
| `Client/Components/BotObjectiveManager.cs:401` | `BotObjectiveManager` | método | `GetCurrentQuestInteractiveObject` | public | |
| `Client/Components/BotObjectiveManager.cs:411` | `BotObjectiveManager` | método | `DoesBotWantToExtract` | public | |
| `Client/Components/BotObjectiveManager.cs:433` | `BotObjectiveManager` | método | `UpdateLootingBehavior` | public | |
| `Client/Components/BotObjectiveManager.cs:446` | `BotObjectiveManager` | método | `SetExfiliationPointForQuesting` | public | |
| `Client/Components/BotObjectiveManager.cs:463` | `BotObjectiveManager` | método | `DistanceToExfiltrationPointForQuesting` | public | |
| `Client/Components/BotObjectiveManager.cs:473` | `BotObjectiveManager` | método | `VectorToExfiltrationPointForQuesting` | public | |
| `Client/Components/BotObjectiveManager.cs:484` | `BotObjectiveManager` | método | `setInitialObjective` | private | |
| `Client/Components/BotQuestBuilder.cs:24` | `BotQuestBuilder` | propriedade | `IsBuildingQuests` | public | |
| `Client/Components/BotQuestBuilder.cs:25` | `BotQuestBuilder` | propriedade | `HaveQuestsBeenBuilt` | public | |
| `Client/Components/BotQuestBuilder.cs:27` | `BotQuestBuilder` | campo | `enumeratorWithTimeLimit` | private | |
| `Client/Components/BotQuestBuilder.cs:28` | `BotQuestBuilder` | campo | `zoneAndItemQuestPositions` | private | |
| `Client/Components/BotQuestBuilder.cs:29` | `BotQuestBuilder` | campo | `questPathFinder` | private | |
| `Client/Components/BotQuestBuilder.cs:30` | `BotQuestBuilder` | campo | `zoneIDsInLocation` | private | |
| `Client/Components/BotQuestBuilder.cs:32` | `BotQuestBuilder` | método | `Awake` | protected | |
| `Client/Components/BotQuestBuilder.cs:38` | `BotQuestBuilder` | método | `Update` | protected | |
| `Client/Components/BotQuestBuilder.cs:43` | `BotQuestBuilder` | método | `GetStaticPaths` | public | |
| `Client/Components/BotQuestBuilder.cs:48` | `BotQuestBuilder` | método | `StartAddAirdropChaserQuest` | public | |
| `Client/Components/BotQuestBuilder.cs:64` | `BotQuestBuilder` | método | `AddAirdropChaserQuest` | private | |
| `Client/Components/BotQuestBuilder.cs:88` | `BotQuestBuilder` | método | `LoadAllQuests` | private | |
| `Client/Components/BotQuestBuilder.cs:227` | `BotQuestBuilder` | método | `LoadCustomQuests` | private | |
| `Client/Components/BotQuestBuilder.cs:278` | `BotQuestBuilder` | método | `LoadQuest` | private | |
| `Client/Components/BotQuestBuilder.cs:321` | `BotQuestBuilder` | método | `ProcessTrigger` | private | |
| `Client/Components/BotQuestBuilder.cs:402` | `BotQuestBuilder` | método | `findNavMeshPointForCollider` | private | |
| `Client/Components/BotQuestBuilder.cs:453` | `BotQuestBuilder` | método | `getPointCostForCollider` | private static | |
| `Client/Components/BotQuestBuilder.cs:474` | `BotQuestBuilder` | método | `updateEFTQuestObjectives` | private | |
| `Client/Components/BotQuestBuilder.cs:513` | `BotQuestBuilder` | método | `createGoToPositionQuest` | private | |
| `Client/Components/BotQuestBuilder.cs:549` | `BotQuestBuilder` | método | `createSpawnPointQuest` | private | |
| `Client/Components/BotQuestBuilder.cs:598` | `BotQuestBuilder` | método | `getBossSpawnZones` | private | |
| `Client/Components/DebugData.cs:19` | `DebugData` | campo | `BotFilter` | public static | |
| `Client/Components/DebugData.cs:20` | `DebugData` | campo | `markerRadius` | private readonly static | |
| `Client/Components/DebugData.cs:22` | `DebugData` | campo | `gizmos` | private | |
| `Client/Components/DebugData.cs:24` | `DebugData` | propriedade | `jobAssignmentGizmoCount` | private | |
| `Client/Components/DebugData.cs:27` | `DebugData` | método | `RegisterBot` | public | |
| `Client/Components/DebugData.cs:41` | `DebugData` | método | `Awake` | protected | |
| `Client/Components/DebugData.cs:55` | `DebugData` | método | `updateGuiStyles` | private | |
| `Client/Components/DebugData.cs:57` | `DebugData` | método | `Update` | protected | |
| `Client/Components/DebugData.cs:77` | `DebugData` | método | `OnGUI` | protected | |
| `Client/Components/DebugData.cs:90` | `DebugData` | método | `removeUnneededGizmos` | private | |
| `Client/Components/DebugData.cs:100` | `DebugData` | método | `loadAllPossibleJobAssignments` | private | |
| `Client/Components/DebugData.cs:135` | `DebugData` | método | `addGizmosForQuestStep` | private | |
| `Client/Components/DebugData.cs:145` | `DebugData` | método | `addGizmosForQuestWaypoint` | private | |
| `Client/Components/DebugData.cs:154` | `DebugData` | método | `ValidateBotFilter` | private static | |
| `Client/Components/LightkeeperIslandMonitor.cs:19` | `LightkeeperIslandMonitor` | propriedade | `LightkeeperTraderZoneColliderHandler` | public static | |
| `Client/Components/LightkeeperIslandMonitor.cs:21` | `LightkeeperIslandMonitor` | campo | `locationData` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:22` | `LightkeeperIslandMonitor` | campo | `playersOnIsland` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:23` | `LightkeeperIslandMonitor` | campo | `botsWithQuestsOnIsland` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:24` | `LightkeeperIslandMonitor` | campo | `originalAllies` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:25` | `LightkeeperIslandMonitor` | campo | `originalEnemies` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:27` | `LightkeeperIslandMonitor` | propriedade | `PlayersOnLightkeeperIsland` | public | |
| `Client/Components/LightkeeperIslandMonitor.cs:28` | `LightkeeperIslandMonitor` | propriedade | `BotsWithQuestsOnLightkeeperIsland` | public | |
| `Client/Components/LightkeeperIslandMonitor.cs:30` | `LightkeeperIslandMonitor` | método | `Awake` | protected | |
| `Client/Components/LightkeeperIslandMonitor.cs:50` | `LightkeeperIslandMonitor` | método | `OnDestroy` | protected | |
| `Client/Components/LightkeeperIslandMonitor.cs:55` | `LightkeeperIslandMonitor` | método | `Update` | protected | |
| `Client/Components/LightkeeperIslandMonitor.cs:68` | `LightkeeperIslandMonitor` | método | `playerAllowStatusChanged` | private static | |
| `Client/Components/LightkeeperIslandMonitor.cs:95` | `LightkeeperIslandMonitor` | método | `ShouldPlayerBeFriendlyWithZryachiyAndFollowers` | public | |
| `Client/Components/LightkeeperIslandMonitor.cs:101` | `LightkeeperIslandMonitor` | método | `ShouldGroupBeFriendlyWithZryachiyAndFollowers` | public | |
| `Client/Components/LightkeeperIslandMonitor.cs:106` | `LightkeeperIslandMonitor` | método | `IsPointOnLightkeeperIsland` | public | |
| `Client/Components/LightkeeperIslandMonitor.cs:117` | `LightkeeperIslandMonitor` | método | `IsPlayerOnLightkeeperIsland` | public | |
| `Client/Components/LightkeeperIslandMonitor.cs:143` | `LightkeeperIslandMonitor` | método | `IsBotObjectiveOnLightkeeperIsland` | public | |
| `Client/Components/LightkeeperIslandMonitor.cs:170` | `LightkeeperIslandMonitor` | método | `formAlliancesWithZryachiyAndFollowers` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:179` | `LightkeeperIslandMonitor` | método | `toggleHostility` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:206` | `LightkeeperIslandMonitor` | método | `setTemporaryAlliances` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:229` | `LightkeeperIslandMonitor` | método | `canSetAlliance` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:246` | `LightkeeperIslandMonitor` | método | `revertAlliances` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:290` | `LightkeeperIslandMonitor` | método | `setOriginalAllies` | private | |
| `Client/Components/LightkeeperIslandMonitor.cs:310` | `LightkeeperIslandMonitor` | método | `setOriginalEnemies` | private | |
| `Client/Components/LocationData.cs:25` | `LocationData` | campo | `BOT_EVENT_ID_ALARM_ON` | public const | |
| `Client/Components/LocationData.cs:26` | `LocationData` | campo | `BOT_EVENT_ID_ALARM_OFF` | public const | |
| `Client/Components/LocationData.cs:28` | `LocationData` | propriedade | `MaxTotalBots` | public | |
| `Client/Components/LocationData.cs:29` | `LocationData` | propriedade | `MaxDistanceBetweenSpawnPoints` | public | |
| `Client/Components/LocationData.cs:30` | `LocationData` | propriedade | `CurrentLocation` | public | |
| `Client/Components/LocationData.cs:31` | `LocationData` | propriedade | `CurrentRaidSettings` | public | |
| `Client/Components/LocationData.cs:32` | `LocationData` | propriedade | `AlarmState` | public | |
| `Client/Components/LocationData.cs:34` | `LocationData` | campo | `awakeTime` | private readonly | |
| `Client/Components/LocationData.cs:35` | `LocationData` | campo | `lightkeeperIslandMonitor` | private | |
| `Client/Components/LocationData.cs:36` | `LocationData` | campo | `nearestNavMeshPoint` | private | |
| `Client/Components/LocationData.cs:37` | `LocationData` | campo | `alarmTriggerZones` | private | |
| `Client/Components/LocationData.cs:38` | `LocationData` | campo | `triggerZonesForGameObjects` | private | |
| `Client/Components/LocationData.cs:39` | `LocationData` | campo | `handlerTriggerStatesForGameObjects` | private | |
| `Client/Components/LocationData.cs:40` | `LocationData` | campo | `navMeshObstaclesControlledBySwitches` | private | |
| `Client/Components/LocationData.cs:41` | `LocationData` | campo | `IdsForSwitches` | private | |
| `Client/Components/LocationData.cs:42` | `LocationData` | campo | `IDsForWorldInteractiveObjects` | private | |
| `Client/Components/LocationData.cs:43` | `LocationData` | campo | `areLockedDoorsUnlocked` | private | |
| `Client/Components/LocationData.cs:44` | `LocationData` | campo | `doorInteractionPositions` | private | |
| `Client/Components/LocationData.cs:45` | `LocationData` | campo | `noPowerTipsForDoors` | private | |
| `Client/Components/LocationData.cs:46` | `LocationData` | campo | `maxExfilPointDistance` | private | |
| `Client/Components/LocationData.cs:48` | `LocationData` | método | `IsTriggerZoneForAlarm` | public | |
| `Client/Components/LocationData.cs:50` | `LocationData` | método | `CreateNavMeshObstacleOutlinePathName` | private | |
| `Client/Components/LocationData.cs:52` | `LocationData` | método | `Awake` | protected | |
| `Client/Components/LocationData.cs:97` | `LocationData` | método | `OnDestroy` | protected | |
| `Client/Components/LocationData.cs:102` | `LocationData` | método | `Update` | protected | |
| `Client/Components/LocationData.cs:107` | `LocationData` | método | `HandleBotEvent` | private | |
| `Client/Components/LocationData.cs:128` | `LocationData` | método | `OutlinePartisanZones` | private | |
| `Client/Components/LocationData.cs:153` | `LocationData` | método | `UpdateMaxTotalBots` | public | |
| `Client/Components/LocationData.cs:165` | `LocationData` | método | `IsPointOnLightkeeperIsland` | public | |
| `Client/Components/LocationData.cs:180` | `LocationData` | método | `FindAllInteractiveObjects` | public | |
| `Client/Components/LocationData.cs:193` | `LocationData` | método | `FindAllAlarms` | private | |
| `Client/Components/LocationData.cs:212` | `LocationData` | método | `FindAllHandlerTriggerStates` | private | |
| `Client/Components/LocationData.cs:223` | `LocationData` | método | `FindAllTraps` | private | |
| `Client/Components/LocationData.cs:248` | `LocationData` | método | `AddLinkedTriggerZone` | private | |
| `Client/Components/LocationData.cs:259` | `LocationData` | método | `GetAllLinkedTriggerZones` | private | |
| `Client/Components/LocationData.cs:270` | `LocationData` | método | `TryAddNavMeshObstacleToIntoxicationTrap` | private | |
| `Client/Components/LocationData.cs:291` | `LocationData` | método | `FindAllSwitches` | private | |
| `Client/Components/LocationData.cs:311` | `LocationData` | método | `FindTrapsForSwitch` | private | |
| `Client/Components/LocationData.cs:342` | `LocationData` | método | `AddNavMeshObstacleForSwitch` | private | |
| `Client/Components/LocationData.cs:373` | `LocationData` | método | `ToggleNavMeshObstacle` | private | |
| `Client/Components/LocationData.cs:397` | `LocationData` | método | `GetTriggerIdsForSwitch` | private | |
| `Client/Components/LocationData.cs:411` | `LocationData` | método | `GetControlledTriggerIdsForSwitch` | private | |
| `Client/Components/LocationData.cs:448` | `LocationData` | método | `reportSwitchChange` | private | |
| `Client/Components/LocationData.cs:462` | `LocationData` | método | `DisableAllNavMeshObstaclesForSwitch` | private | |
| `Client/Components/LocationData.cs:475` | `LocationData` | método | `FindSwitch` | public | |
| `Client/Components/LocationData.cs:485` | `LocationData` | método | `FindAllLockedDoors` | private | |
| `Client/Components/LocationData.cs:546` | `LocationData` | método | `doorHasNoPowerTip` | private | |
| `Client/Components/LocationData.cs:593` | `LocationData` | método | `FindWorldInteractiveObjectsByID` | public | |
| `Client/Components/LocationData.cs:603` | `LocationData` | método | `FindAllWorldInteractiveObjectsNearPosition` | public | |
| `Client/Components/LocationData.cs:610` | `LocationData` | método | `FindAllWorldInteractiveObjectsNearPosition` | public | |
| `Client/Components/LocationData.cs:618` | `LocationData` | método | `FindAllDoorsNearPosition` | public | |
| `Client/Components/LocationData.cs:626` | `LocationData` | método | `FindLockedDoorsNearPosition` | public | |
| `Client/Components/LocationData.cs:670` | `LocationData` | método | `ReportUnlockedDoor` | public | |
| `Client/Components/LocationData.cs:678` | `LocationData` | método | `GetAllValidSpawnPointParams` | public | |
| `Client/Components/LocationData.cs:717` | `LocationData` | método | `isOutsideNearTransitOnFactory` | private static | |
| `Client/Components/LocationData.cs:722` | `LocationData` | método | `isInsideBrokenSiloOnFactory` | private static | |
| `Client/Components/LocationData.cs:728` | `LocationData` | método | `TryGetObjectNearPosition` | public | |
| `Client/Components/LocationData.cs:777` | `LocationData` | método | `GetMainPlayerPosition` | public static | |
| `Client/Components/LocationData.cs:793` | `LocationData` | método | `GetMainPlayerSpawnPoint` | public | |
| `Client/Components/LocationData.cs:804` | `LocationData` | método | `FindNearestNavMeshPosition` | public | |
| `Client/Components/LocationData.cs:823` | `LocationData` | método | `AreAnyPositionsCloseToOtherPlayers` | public | |
| `Client/Components/LocationData.cs:837` | `LocationData` | método | `IsPositionCloseToOtherPlayers` | public | |
| `Client/Components/LocationData.cs:866` | `LocationData` | método | `TryGetFurthestSpawnPointFromAllPlayers` | public | |
| `Client/Components/LocationData.cs:871` | `LocationData` | método | `TryGetFurthestSpawnPointFromAllPlayers` | public | |
| `Client/Components/LocationData.cs:876` | `LocationData` | método | `TryGetFurthestSpawnPointFromPlayers` | public | |
| `Client/Components/LocationData.cs:881` | `LocationData` | método | `TryGetFurthestSpawnPointFromPlayers` | public | |
| `Client/Components/LocationData.cs:887` | `LocationData` | método | `TryGetFurthestSpawnPointFromPositions` | public | |
| `Client/Components/LocationData.cs:892` | `LocationData` | método | `TryGetFurthestSpawnPointFromPositions` | public | |
| `Client/Components/LocationData.cs:938` | `LocationData` | método | `GetFurthestSpawnPointFromPositions` | public | |
| `Client/Components/LocationData.cs:978` | `LocationData` | método | `GetFurthestSpawnPointFromReferenceSpawnPoints` | public | |
| `Client/Components/LocationData.cs:983` | `LocationData` | método | `GetNearestSpawnPoints` | public | |
| `Client/Components/LocationData.cs:988` | `LocationData` | método | `GetNearestSpawnPoints` | public | |
| `Client/Components/LocationData.cs:1018` | `LocationData` | método | `GetNearbySpawnPoints` | public | |
| `Client/Components/LocationData.cs:1023` | `LocationData` | método | `GetNearbySpawnPoints` | public | |
| `Client/Components/LocationData.cs:1028` | `LocationData` | método | `GetNearestSpawnPoint` | public | |
| `Client/Components/LocationData.cs:1066` | `LocationData` | método | `GetNearestSpawnPoint` | public | |
| `Client/Components/LocationData.cs:1071` | `LocationData` | método | `GetNearestSpawnPoint` | public | |
| `Client/Components/LocationData.cs:1076` | `LocationData` | método | `GetDoorInteractionPosition` | public | |
| `Client/Components/LocationData.cs:1161` | `LocationData` | método | `FindFirstAccessibleDoor` | public | |
| `Client/Components/LocationData.cs:1208` | `LocationData` | método | `GetMaxDistanceBetweenExfils` | public | |
| `Client/Components/LocationData.cs:1232` | `LocationData` | método | `calculateMaxDistanceBetweenSpawnPoints` | private | |
| `Client/Components/LocationData.cs:1250` | `LocationData` | método | `handleCustomQuestKeypress` | private | |
| `Client/Components/PathRenderer.cs:15` | `PathRenderer` | campo | `paths` | private | |
| `Client/Components/PathRenderer.cs:16` | `PathRenderer` | campo | `pathDictLock` | private | |
| `Client/Components/PathRenderer.cs:18` | `PathRenderer` | método | `LateUpdate` | protected | |
| `Client/Components/PathRenderer.cs:35` | `PathRenderer` | método | `Clear` | public | |
| `Client/Components/PathRenderer.cs:49` | `PathRenderer` | método | `FindPath` | public | |
| `Client/Components/PathRenderer.cs:62` | `PathRenderer` | método | `FindPaths` | public | |
| `Client/Components/PathRenderer.cs:76` | `PathRenderer` | método | `AddOrUpdatePath` | public | |
| `Client/Components/PathRenderer.cs:108` | `PathRenderer` | método | `RemovePath` | public | |
| `Client/Components/PathRenderer.cs:125` | `PathRenderer` | método | `RemovePath` | public | |
| `Client/Components/QuestMinLevelFinder.cs:17` | `QuestMinLevelFinder` | campo | `cachedMinLevelsForQuestIds` | private static | |
| `Client/Components/QuestMinLevelFinder.cs:19` | `QuestMinLevelFinder` | campo | `minLevelsForQuests` | private | |
| `Client/Components/QuestMinLevelFinder.cs:21` | `QuestMinLevelFinder` | campo | `targetQuest` | private | |
| `Client/Components/QuestMinLevelFinder.cs:23` | `QuestMinLevelFinder` | construtor | `QuestMinLevelFinder` |  | |
| `Client/Components/QuestMinLevelFinder.cs:28` | `QuestMinLevelFinder` | método | `ClearCache` | public static | |
| `Client/Components/QuestMinLevelFinder.cs:33` | `QuestMinLevelFinder` | método | `FindMinLevel` | public | |
| `Client/Components/QuestMinLevelFinder.cs:35` | `QuestMinLevelFinder` | método | `FindMinLevel` | private | |
| `Client/Components/QuestMinLevelFinder.cs:56` | `QuestMinLevelFinder` | método | `UpdateCache` | private | |
| `Client/Components/QuestMinLevelFinder.cs:69` | `QuestMinLevelFinder` | método | `UpdateMinLevelFromQuestRequirements` | private | |
| `Client/Components/QuestMinLevelFinder.cs:98` | `QuestMinLevelFinder` | método | `GetLevelFromConditionLevel` | private | |
| `Client/Components/QuestMinLevelFinder.cs:109` | `QuestMinLevelFinder` | método | `GetLevelFromConditionQuest` | private | |
| `Client/Components/QuestMinLevelFinder.cs:122` | `QuestMinLevelFinder` | método | `UpdateMinLevel` | private | |
| `Client/Components/QuestMinLevelFinder.cs:135` | `QuestMinLevelFinder` | método | `UpdateCachedMinLevel` | private | |
| `Client/Components/QuestPathFinder.cs:19` | `QuestPathFinder` | construtor | `QuestPathFinder` |  | |
| `Client/Components/QuestPathFinder.cs:24` | `QuestPathFinder` | método | `Clear` | public | |
| `Client/Components/QuestPathFinder.cs:29` | `QuestPathFinder` | método | `GetStaticPaths` | public | |
| `Client/Components/QuestPathFinder.cs:60` | `QuestPathFinder` | método | `FindStaticPathsForAllQuests` | public | |
| `Client/Components/QuestPathFinder.cs:69` | `QuestPathFinder` | método | `findStaticPaths` | private | |
| `Client/Components/QuestPathFinder.cs:158` | `QuestPathFinder` | método | `addCombinedPaths` | private static | |
| `Client/Components/QuestValidationComponent.cs:17` | `QuestValidationComponent` | campo | `ignoredLocations` | private static | |
| `Client/Components/QuestValidationComponent.cs:19` | `QuestValidationComponent` | campo | `questsValidated` | private | |
| `Client/Components/QuestValidationComponent.cs:21` | `QuestValidationComponent` | método | `Update` | protected | |
| `Client/Components/QuestValidationComponent.cs:51` | `QuestValidationComponent` | método | `validateAllQuestFiles` | private | |
| `Client/Components/Spawning/BotGenerator.cs:22` | `BotGenerator` | propriedade | `IsSpawningBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:23` | `BotGenerator` | propriedade | `BotTypeName` | public | |
| `Client/Components/Spawning/BotGenerator.cs:24` | `BotGenerator` | propriedade | `HasGeneratedBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:25` | `BotGenerator` | propriedade | `MaxGeneratedBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:26` | `BotGenerator` | propriedade | `GeneratedBotCount` | public | |
| `Client/Components/Spawning/BotGenerator.cs:28` | `BotGenerator` | propriedade | `WaitForInitialBossesToSpawn` | public | |
| `Client/Components/Spawning/BotGenerator.cs:29` | `BotGenerator` | propriedade | `MaxAliveBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:30` | `BotGenerator` | propriedade | `RetryTimeSeconds` | public | |
| `Client/Components/Spawning/BotGenerator.cs:32` | `BotGenerator` | campo | `PendingSpawnPoints` | protected | |
| `Client/Components/Spawning/BotGenerator.cs:34` | `BotGenerator` | campo | `BotGroups` | protected readonly | |
| `Client/Components/Spawning/BotGenerator.cs:35` | `BotGenerator` | campo | `retrySpawnTimer` | private readonly | |
| `Client/Components/Spawning/BotGenerator.cs:36` | `BotGenerator` | campo | `updateTimer` | private readonly | |
| `Client/Components/Spawning/BotGenerator.cs:37` | `BotGenerator` | campo | `random` | private readonly | |
| `Client/Components/Spawning/BotGenerator.cs:39` | `BotGenerator` | propriedade | `RemainingBotGenerators` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:40` | `BotGenerator` | propriedade | `CurrentBotGeneratorProgress` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:41` | `BotGenerator` | propriedade | `CurrentBotGeneratorType` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:43` | `BotGenerator` | campo | `botGenerationTask` | private static | |
| `Client/Components/Spawning/BotGenerator.cs:44` | `BotGenerator` | campo | `botGeneratorList` | private static readonly | |
| `Client/Components/Spawning/BotGenerator.cs:45` | `BotGenerator` | campo | `registeredBotGenerators` | private static readonly | |
| `Client/Components/Spawning/BotGenerator.cs:46` | `BotGenerator` | campo | `botSpawnInfoCache` | private static readonly | |
| `Client/Components/Spawning/BotGenerator.cs:48` | `BotGenerator` | propriedade | `SpawnedGroupCount` | public | |
| `Client/Components/Spawning/BotGenerator.cs:49` | `BotGenerator` | propriedade | `RemainingGroupsToSpawnCount` | public | |
| `Client/Components/Spawning/BotGenerator.cs:50` | `BotGenerator` | propriedade | `HasRemainingSpawns` | public | |
| `Client/Components/Spawning/BotGenerator.cs:51` | `BotGenerator` | método | `GetBotGroups` | public | |
| `Client/Components/Spawning/BotGenerator.cs:52` | `BotGenerator` | propriedade | `MaxBotsToGenerate` | public | |
| `Client/Components/Spawning/BotGenerator.cs:53` | `BotGenerator` | propriedade | `GeneratorProgress` | public | |
| `Client/Components/Spawning/BotGenerator.cs:55` | `BotGenerator` | construtor | `BotGenerator` |  | |
| `Client/Components/Spawning/BotGenerator.cs:60` | `BotGenerator` | método | `GetMaxGeneratedBots` | protected abstract | |
| `Client/Components/Spawning/BotGenerator.cs:61` | `BotGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected abstract | |
| `Client/Components/Spawning/BotGenerator.cs:62` | `BotGenerator` | método | `CanSpawnBots` | protected abstract | |
| `Client/Components/Spawning/BotGenerator.cs:63` | `BotGenerator` | método | `GenerateBotGroupTask` | protected abstract | |
| `Client/Components/Spawning/BotGenerator.cs:64` | `BotGenerator` | método | `GetSpawnPositionsForBotGroup` | protected abstract | |
| `Client/Components/Spawning/BotGenerator.cs:69` | `BotGenerator` | método | `Init` | protected abstract | |
| `Client/Components/Spawning/BotGenerator.cs:70` | `BotGenerator` | método | `Awake` | private | |
| `Client/Components/Spawning/BotGenerator.cs:76` | `BotGenerator` | método | `awake_Internal` | private | |
| `Client/Components/Spawning/BotGenerator.cs:85` | `BotGenerator` | método | `Refresh` | protected abstract | |
| `Client/Components/Spawning/BotGenerator.cs:86` | `BotGenerator` | método | `Update` | private | |
| `Client/Components/Spawning/BotGenerator.cs:92` | `BotGenerator` | método | `update_Internal` | private | |
| `Client/Components/Spawning/BotGenerator.cs:120` | `BotGenerator` | método | `Clear` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:125` | `BotGenerator` | método | `RegisterBotGenerator` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:130` | `BotGenerator` | método | `PlayerWantsBotsInRaid` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:141` | `BotGenerator` | método | `IsPositionCloseToAnyGeneratedBots` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:160` | `BotGenerator` | método | `AreAnyPositionsCloseToAnyGeneratedBots` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:179` | `BotGenerator` | método | `GetAllGeneratedBotProfileIDs` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:184` | `BotGenerator` | método | `GetAllGeneratedBotProfiles` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:200` | `BotGenerator` | método | `AreAnyPositionsCloseToGeneratedBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:214` | `BotGenerator` | método | `IsPositionCloseToGeneratedBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:233` | `BotGenerator` | método | `GetGeneratedBotProfileIDs` | public | |
| `Client/Components/Spawning/BotGenerator.cs:238` | `BotGenerator` | método | `GetGeneratedBotProfiles` | public | |
| `Client/Components/Spawning/BotGenerator.cs:250` | `BotGenerator` | método | `TryGetBotGroup` | public | |
| `Client/Components/Spawning/BotGenerator.cs:271` | `BotGenerator` | método | `AddNewBotGroup` | public | |
| `Client/Components/Spawning/BotGenerator.cs:276` | `BotGenerator` | método | `TryGetBotGroupFromAnyGenerator` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:297` | `BotGenerator` | método | `GetSpawnGroupMembers` | public | |
| `Client/Components/Spawning/BotGenerator.cs:313` | `BotGenerator` | método | `AllowedToSpawnBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:340` | `BotGenerator` | método | `HaveInitialBossWavesSpawned` | public | |
| `Client/Components/Spawning/BotGenerator.cs:361` | `BotGenerator` | método | `AliveBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:372` | `BotGenerator` | método | `CanSpawnAdditionalBots` | public | |
| `Client/Components/Spawning/BotGenerator.cs:374` | `BotGenerator` | método | `BotsAllowedToSpawnForGeneratorType` | public | |
| `Client/Components/Spawning/BotGenerator.cs:379` | `BotGenerator` | método | `RemainingBotsToSpawn` | public | |
| `Client/Components/Spawning/BotGenerator.cs:390` | `BotGenerator` | método | `RunBotGenerationTasks` | public static | |
| `Client/Components/Spawning/BotGenerator.cs:408` | `BotGenerator` | método | `runBotGenerationTasks` | private static async | |
| `Client/Components/Spawning/BotGenerator.cs:426` | `BotGenerator` | método | `waitForEFTBotPresetGenerator` | private static async | |
| `Client/Components/Spawning/BotGenerator.cs:435` | `BotGenerator` | método | `generateAllBotsTask` | private | |
| `Client/Components/Spawning/BotGenerator.cs:475` | `BotGenerator` | método | `GenerateBotGroup` | protected async | |
| `Client/Components/Spawning/BotGenerator.cs:525` | `BotGenerator` | método | `GetBotDifficulty` | protected | |
| `Client/Components/Spawning/BotGenerator.cs:535` | `BotGenerator` | método | `BotsAllowedToSpawnInCurrentLocation` | protected | |
| `Client/Components/Spawning/BotGenerator.cs:543` | `BotGenerator` | método | `SetMaxAliveBots` | protected | |
| `Client/Components/Spawning/BotGenerator.cs:557` | `BotGenerator` | método | `GetMinSpawnDistanceFromOtherPlayers` | protected | |
| `Client/Components/Spawning/BotGenerator.cs:584` | `BotGenerator` | método | `spawnBotGroups` | private | |
| `Client/Components/Spawning/BotGenerator.cs:648` | `BotGenerator` | método | `spawnBotGroup` | private | |
| `Client/Components/Spawning/BotGenerator.cs:688` | `BotGenerator` | método | `SpawnBots` | private | |
| `Client/Components/Spawning/BotGenerator.cs:709` | `BotGenerator` | método | `GetClosestCorePoint` | private static | |
| `Client/Components/Spawning/BotGenerator.cs:717` | `ActivateBotMethodsWrapper` | campo | `group` | private | |
| `Client/Components/Spawning/BotGenerator.cs:718` | `ActivateBotMethodsWrapper` | campo | `botSpawnInfo` | private | |
| `Client/Components/Spawning/BotGenerator.cs:719` | `ActivateBotMethodsWrapper` | campo | `setBossAction` | private | |
| `Client/Components/Spawning/BotGenerator.cs:720` | `ActivateBotMethodsWrapper` | campo | `stopWatch` | private | |
| `Client/Components/Spawning/BotGenerator.cs:722` | `ActivateBotMethodsWrapper` | construtor | `ActivateBotMethodsWrapper` |  | |
| `Client/Components/Spawning/BotGenerator.cs:728` | `ActivateBotMethodsWrapper` | método | `GetGroupAndSetEnemies` | public | |
| `Client/Components/Spawning/BotGenerator.cs:760` | `ActivateBotMethodsWrapper` | método | `CreateBotCallback` | public | |
| `Client/Components/Spawning/PMCGenerator.cs:17` | `PMCGenerator` | campo | `random` | private static | |
| `Client/Components/Spawning/PMCGenerator.cs:19` | `PMCGenerator` | construtor | `PMCGenerator` |  | |
| `Client/Components/Spawning/PMCGenerator.cs:21` | `PMCGenerator` | método | `Init` | protected override | |
| `Client/Components/Spawning/PMCGenerator.cs:29` | `PMCGenerator` | método | `Refresh` | protected override | |
| `Client/Components/Spawning/PMCGenerator.cs:31` | `PMCGenerator` | método | `CanSpawnBots` | protected override | |
| `Client/Components/Spawning/PMCGenerator.cs:32` | `PMCGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected override | |
| `Client/Components/Spawning/PMCGenerator.cs:34` | `PMCGenerator` | método | `GetMaxGeneratedBots` | protected override | |
| `Client/Components/Spawning/PMCGenerator.cs:59` | `PMCGenerator` | método | `GenerateBotGroupTask` | protected override async | |
| `Client/Components/Spawning/PMCGenerator.cs:90` | `PMCGenerator` | método | `GetSpawnPositionsForBotGroup` | protected override | |
| `Client/Components/Spawning/PMCGenerator.cs:140` | `PMCGenerator` | método | `getPMCCount` | private | |
| `Client/Components/Spawning/PScavGenerator.cs:17` | `PScavGenerator` | campo | `random` | private static | |
| `Client/Components/Spawning/PScavGenerator.cs:19` | `PScavGenerator` | campo | `botSpawnSchedule` | private | |
| `Client/Components/Spawning/PScavGenerator.cs:21` | `PScavGenerator` | construtor | `PScavGenerator` |  | |
| `Client/Components/Spawning/PScavGenerator.cs:23` | `PScavGenerator` | método | `Init` | protected override | |
| `Client/Components/Spawning/PScavGenerator.cs:31` | `PScavGenerator` | método | `Refresh` | protected override | |
| `Client/Components/Spawning/PScavGenerator.cs:33` | `PScavGenerator` | método | `GetMaxGeneratedBots` | protected override | |
| `Client/Components/Spawning/PScavGenerator.cs:51` | `PScavGenerator` | método | `CanSpawnBots` | protected override | |
| `Client/Components/Spawning/PScavGenerator.cs:72` | `PScavGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected override | |
| `Client/Components/Spawning/PScavGenerator.cs:87` | `PScavGenerator` | método | `GenerateBotGroupTask` | protected override async | |
| `Client/Components/Spawning/PScavGenerator.cs:111` | `PScavGenerator` | método | `GetSpawnPositionsForBotGroup` | protected override | |
| `Client/Components/Spawning/PScavGenerator.cs:160` | `PScavGenerator` | método | `createBotSpawnSchedule` | private | |
| `Client/ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `Client/ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `Client/ConfigurationManagerAttributes.cs:45` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | |
| `Client/ConfigurationManagerAttributes.cs:85` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | |
| `Client/ConfigurationManagerAttributes.cs:90` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `Client/ConfigurationManagerAttributes.cs:95` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `Client/ConfigurationManagerAttributes.cs:100` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `Client/ConfigurationManagerAttributes.cs:105` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `Client/ConfigurationManagerAttributes.cs:111` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `Client/ConfigurationManagerAttributes.cs:117` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `Client/ConfigurationManagerAttributes.cs:122` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `Client/ConfigurationManagerAttributes.cs:128` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `Client/ConfigurationManagerAttributes.cs:133` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `Client/ConfigurationManagerAttributes.cs:138` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `Client/ConfigurationManagerAttributes.cs:143` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `Client/ConfigurationManagerAttributes.cs:148` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
| `Client/Controllers/BotJobAssignmentFactory.cs:22` | `BotJobAssignmentFactory` | campo | `enumeratorWithTimeLimit` | private static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:23` | `BotJobAssignmentFactory` | campo | `allQuests` | private static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:24` | `BotJobAssignmentFactory` | campo | `botJobAssignments` | private static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:26` | `BotJobAssignmentFactory` | propriedade | `QuestCount` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:28` | `BotJobAssignmentFactory` | método | `FindQuestsWithZone` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:29` | `BotJobAssignmentFactory` | método | `CanMoreBotsDoQuest` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:31` | `BotJobAssignmentFactory` | método | `Clear` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:45` | `BotJobAssignmentFactory` | método | `ProcessAllQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:51` | `BotJobAssignmentFactory` | método | `ProcessAllQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:57` | `BotJobAssignmentFactory` | método | `ProcessAllQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:63` | `BotJobAssignmentFactory` | método | `AddQuest` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:91` | `BotJobAssignmentFactory` | método | `FindQuest` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:102` | `BotJobAssignmentFactory` | método | `RemoveBlacklistedQuestObjectives` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:159` | `BotJobAssignmentFactory` | método | `FailAllJobAssignmentsForBot` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:172` | `BotJobAssignmentFactory` | método | `InactivateAllJobAssignmentsForBot` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:185` | `BotJobAssignmentFactory` | método | `NumberOfConsecutiveFailedAssignments` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:199` | `BotJobAssignmentFactory` | método | `NumberOfActiveBots` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:218` | `BotJobAssignmentFactory` | método | `RemainingObjectivesForBot` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:242` | `BotJobAssignmentFactory` | método | `NearestToBot` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:264` | `BotJobAssignmentFactory` | método | `TimeWhenLastEndedForBot` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:286` | `BotJobAssignmentFactory` | método | `ElapsedTimeWhenLastEndedForBot` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:297` | `BotJobAssignmentFactory` | método | `TimeWhenBotStarted` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:317` | `BotJobAssignmentFactory` | método | `ElapsedTimeSinceBotStarted` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:328` | `BotJobAssignmentFactory` | método | `CanAssignToBot` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:381` | `BotJobAssignmentFactory` | método | `TryArchiveIfBotCanRepeat` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:407` | `BotJobAssignmentFactory` | método | `TryArchiveRepeatableAssignments` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:419` | `BotJobAssignmentFactory` | método | `CanBotRepeatQuestObjective` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:438` | `BotJobAssignmentFactory` | método | `HasBotBeingDoingQuestTooLong` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:449` | `BotJobAssignmentFactory` | método | `GetCurrentJobAssignment` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:486` | `BotJobAssignmentFactory` | método | `DoesBotHaveNewJobAssignment` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:521` | `BotJobAssignmentFactory` | método | `GetNewBotJobAssignment` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:627` | `BotJobAssignmentFactory` | método | `RegisterBotJobAssignment` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:639` | `BotJobAssignmentFactory` | método | `GetAllPossibleQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:652` | `BotJobAssignmentFactory` | método | `GetRandomQuest` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:751` | `BotJobAssignmentFactory` | método | `GetAllQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:761` | `BotJobAssignmentFactory` | método | `GetCompletedOrAchivedQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:766` | `BotJobAssignmentFactory` | método | `NumberOfCompletedOrAchivedQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:775` | `BotJobAssignmentFactory` | método | `NumberOfCompletedOrAchivedEFTQuests` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:785` | `BotJobAssignmentFactory` | método | `WriteQuestLogFile` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:835` | `BotJobAssignmentFactory` | método | `WriteBotJobAssignmentLogFile` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:897` | `BotJobAssignmentFactory` | método | `CreateAllPossibleJobAssignments` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:916` | `BotJobAssignmentFactory` | método | `GetQuestObjectivesNearPosition` | public static | |
| `Client/Controllers/BotJobAssignmentFactory.cs:948` | `BotJobAssignmentFactory` | método | `CheckBotJobAssignmentValidity` | public static | |
| `Client/Controllers/BotObjectiveManagerFactory.cs:12` | `BotObjectiveManagerFactory` | campo | `botObjectiveManagers` | private static | |
| `Client/Controllers/BotObjectiveManagerFactory.cs:14` | `BotObjectiveManagerFactory` | método | `Clear` | public static | |
| `Client/Controllers/BotObjectiveManagerFactory.cs:19` | `BotObjectiveManagerFactory` | método | `GetObjectiveManager` | public static | |
| `Client/Controllers/BotObjectiveManagerFactory.cs:29` | `BotObjectiveManagerFactory` | método | `GetOrAddObjectiveManager` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:27` | `BotRegistrationManager` | propriedade | `SpawnedBotCount` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:28` | `BotRegistrationManager` | propriedade | `SpawnedBossCount` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:29` | `BotRegistrationManager` | propriedade | `SpawnedRogueCount` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:30` | `BotRegistrationManager` | propriedade | `SpawnedBossWaves` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:31` | `BotRegistrationManager` | propriedade | `ZeroWaveCount` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:32` | `BotRegistrationManager` | propriedade | `ZeroWaveTotalBotCount` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:33` | `BotRegistrationManager` | propriedade | `ZeroWaveTotalRogueCount` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:35` | `BotRegistrationManager` | campo | `registeredPMCs` | private static | |
| `Client/Controllers/BotRegistrationManager.cs:36` | `BotRegistrationManager` | campo | `registeredBosses` | private static | |
| `Client/Controllers/BotRegistrationManager.cs:37` | `BotRegistrationManager` | campo | `hostileGroups` | private static | |
| `Client/Controllers/BotRegistrationManager.cs:38` | `BotRegistrationManager` | campo | `sleepingBotIds` | private static | |
| `Client/Controllers/BotRegistrationManager.cs:40` | `BotRegistrationManager` | campo | `neverForceHostilityRoles` | private static | |
| `Client/Controllers/BotRegistrationManager.cs:48` | `BotRegistrationManager` | propriedade | `PMCs` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:49` | `BotRegistrationManager` | propriedade | `Bosses` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:50` | `BotRegistrationManager` | método | `IsARegisteredPMC` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:51` | `BotRegistrationManager` | método | `IsARegisteredBoss` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:53` | `BotRegistrationManager` | método | `Clear` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:69` | `BotRegistrationManager` | método | `GetBotType` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:97` | `BotRegistrationManager` | método | `GetValue` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:111` | `BotRegistrationManager` | método | `WriteMessageForNewBotSpawn` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:132` | `BotRegistrationManager` | método | `RegisterPMC` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:140` | `BotRegistrationManager` | método | `IsBotAPMC` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:145` | `BotRegistrationManager` | método | `RegisterBoss` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:155` | `BotRegistrationManager` | método | `IsBotABoss` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:160` | `BotRegistrationManager` | método | `RegisterSleepingBot` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:174` | `BotRegistrationManager` | método | `UnregisterSleepingBot` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:188` | `BotRegistrationManager` | método | `IsBotSleeping` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:193` | `BotRegistrationManager` | método | `MakeBotGroupHostileTowardAllBosses` | public static | |
| `Client/Controllers/BotRegistrationManager.cs:204` | `BotRegistrationManager` | método | `updateAllHostileGroupEnemies` | private static | |
| `Client/Controllers/BotRegistrationManager.cs:212` | `BotRegistrationManager` | método | `updateHostileGroupEnemies` | private static | |
| `Client/Controllers/BotRegistrationManager.cs:243` | `BotRegistrationManager` | método | `getAliveGroupMembers` | private static | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:14` | `EnumeratorWithTimeLimit` | construtor | `EnumeratorWithTimeLimit` |  | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:19` | `EnumeratorWithTimeLimit` | método | `Reset` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:33` | `EnumeratorWithTimeLimit` | método | `Run` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:40` | `EnumeratorWithTimeLimit` | método | `Run` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:47` | `EnumeratorWithTimeLimit` | método | `Run` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:54` | `EnumeratorWithTimeLimit` | método | `Repeat` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:60` | `EnumeratorWithTimeLimit` | método | `Repeat` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:67` | `EnumeratorWithTimeLimit` | método | `Repeat` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:74` | `EnumeratorWithTimeLimit` | método | `WaitForCondition` | public | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:112` | `EnumeratorWithTimeLimit` | método | `Run_Internal` | private | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:151` | `EnumeratorWithTimeLimit` | método | `Repeat_Internal` | private | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:182` | `EnumeratorWithTimeLimit` | método | `Run_Internal_Init` | private | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:197` | `EnumeratorWithTimeLimit` | método | `Run_Internal_End` | private | |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:205` | `EnumeratorWithTimeLimit` | método | `Abort` | public | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:15` | `MethodWithTimeLimit` | propriedade | `MethodName` | public | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:16` | `MethodWithTimeLimit` | propriedade | `IsRunning` | public | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:17` | `MethodWithTimeLimit` | propriedade | `IsCompleted` | public | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:19` | `MethodWithTimeLimit` | campo | `cycleTimes` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:20` | `MethodWithTimeLimit` | campo | `cycleTimer` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:21` | `MethodWithTimeLimit` | campo | `jobTimer` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:22` | `MethodWithTimeLimit` | campo | `maxTimePerIteration` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:23` | `MethodWithTimeLimit` | campo | `stopRequested` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:24` | `MethodWithTimeLimit` | campo | `hadToWait` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:26` | `MethodWithTimeLimit` | construtor | `MethodWithTimeLimit` |  | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:31` | `MethodWithTimeLimit` | método | `SetMethodName` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:44` | `MethodWithTimeLimit` | método | `WaitForNextFrame` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:57` | `MethodWithTimeLimit` | método | `FinishedWaitingForFrames` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:66` | `MethodWithTimeLimit` | método | `AbortWaitingForFrames` | protected | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:75` | `MethodWithTimeLimit` | método | `messageTextPrefix` | private | |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:92` | `MethodWithTimeLimit` | método | `messageTextSuffix` | private | |
| `Client/Helpers/BotBrainHelpers.cs:15` | `BotBrainHelpers` | campo | `MAX_VANILLA_EFT_WILDSPAWNTYPE_VALUE` | public const | |
| `Client/Helpers/BotBrainHelpers.cs:17` | `BotBrainHelpers` | método | `AddQuestingBotsBrainLayers` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:38` | `BotBrainHelpers` | método | `AddTestBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:48` | `BotBrainHelpers` | método | `AddBTRBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:53` | `BotBrainHelpers` | método | `AddNormalScavBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:66` | `BotBrainHelpers` | método | `AddSniperScavBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:71` | `BotBrainHelpers` | método | `AddBloodhoundBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:76` | `BotBrainHelpers` | método | `AddCrazyScavBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:81` | `BotBrainHelpers` | método | `AddSantaBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:86` | `BotBrainHelpers` | método | `AddRogueBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:91` | `BotBrainHelpers` | método | `AddRaiderBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:96` | `BotBrainHelpers` | método | `AddPMCBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:105` | `BotBrainHelpers` | método | `AddKnightBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:110` | `BotBrainHelpers` | método | `AddGoonFollowerBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:119` | `BotBrainHelpers` | método | `AddPartisanBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:124` | `BotBrainHelpers` | método | `AddCultistBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:129` | `BotBrainHelpers` | método | `AddCultistBossBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:141` | `BotBrainHelpers` | método | `AddZryachiyBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:151` | `BotBrainHelpers` | método | `AddZryachiyFollowerBrain` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:156` | `BotBrainHelpers` | método | `AddTagillaBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:166` | `BotBrainHelpers` | método | `AddKillaBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:175` | `BotBrainHelpers` | método | `AddNormalBossBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:188` | `BotBrainHelpers` | método | `AddNormalBossFollowerBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:209` | `BotBrainHelpers` | método | `AddInfectedBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:220` | `BotBrainHelpers` | método | `AddAllNormalBossBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:232` | `BotBrainHelpers` | método | `AddAllNormalBossFollowerBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:239` | `BotBrainHelpers` | método | `AddAllNormalBossAndFollowerBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:246` | `BotBrainHelpers` | método | `AddAllCultistBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:253` | `BotBrainHelpers` | método | `AddZryachiyAndFollowerBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:260` | `BotBrainHelpers` | método | `AddAllSniperBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:268` | `BotBrainHelpers` | método | `GetAllNonSniperBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:280` | `BotBrainHelpers` | método | `GetAllBrains` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:286` | `BotBrainHelpers` | método | `ToStringArray` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:291` | `BotBrainHelpers` | método | `ToStringList` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:296` | `BotBrainHelpers` | campo | `PMCSpawnTypes` | public static readonly | |
| `Client/Helpers/BotBrainHelpers.cs:302` | `BotBrainHelpers` | método | `WillBeAPMC` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:304` | `BotBrainHelpers` | método | `WillBeAPMC` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:311` | `BotBrainHelpers` | método | `WillBeABoss` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:321` | `BotBrainHelpers` | método | `WillBeAPlayerScav` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:323` | `BotBrainHelpers` | método | `WillBeAPlayerScav` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:335` | `BotBrainHelpers` | método | `GetPlayerSide` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:349` | `BotBrainHelpers` | método | `GetAllHumanAndSimulatedPlayers` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:354` | `BotBrainHelpers` | método | `HumanAndSimulatedPlayers` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:356` | `BotBrainHelpers` | método | `HumanAndSimulatedPlayers` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:361` | `BotBrainHelpers` | método | `ShouldPlayerBeTreatedAsHuman` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:366` | `BotBrainHelpers` | método | `ShouldPlayerBeTreatedAsHuman` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:371` | `BotBrainHelpers` | método | `IsZryachiyOrFollower` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:376` | `BotBrainHelpers` | método | `IsZryachiyOrFollower` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:381` | `BotBrainHelpers` | método | `IsAlive` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:383` | `BotBrainHelpers` | método | `GetActiveLayerName` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:384` | `BotBrainHelpers` | método | `GetActiveLogicName` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:386` | `BotBrainHelpers` | método | `GetActiveLayerTypeName` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:387` | `BotBrainHelpers` | método | `GetActiveLogicTypeName` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:389` | `BotBrainHelpers` | método | `IsLayerActive` | public static | |
| `Client/Helpers/BotBrainHelpers.cs:390` | `BotBrainHelpers` | método | `IsLogicActive` | public static | |
| `Client/Helpers/BotGroupHelpers.cs:16` | `BotGroupHelpers` | método | `CreateGroup` | public static | |
| `Client/Helpers/BotGroupHelpers.cs:39` | `BotGroupHelpers` | método | `FindZryachiyAndFollowers` | public static | |
| `Client/Helpers/BotGroupHelpers.cs:51` | `BotGroupHelpers` | método | `GetPlayer` | public static | |
| `Client/Helpers/BotGroupHelpers.cs:64` | `BotGroupHelpers` | método | `GetBotOwner` | public static | |
| `Client/Helpers/BotGroupHelpers.cs:77` | `BotGroupHelpers` | método | `FormAlliance` | public static | |
| `Client/Helpers/BotGroupHelpers.cs:87` | `BotGroupHelpers` | método | `FormAlliance` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:16` | `BotPathingHelpers` | campo | `pathPointsField` | private static | |
| `Client/Helpers/BotPathingHelpers.cs:17` | `BotPathingHelpers` | campo | `pathIndexField` | private static | |
| `Client/Helpers/BotPathingHelpers.cs:19` | `BotPathingHelpers` | método | `GetOrAddNavMeshObstacle` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:30` | `BotPathingHelpers` | método | `CreatePathSegment` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:39` | `BotPathingHelpers` | método | `FollowPath` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:63` | `BotPathingHelpers` | método | `GetCurrentPath` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:75` | `BotPathingHelpers` | método | `HasSamePathTargetPosition` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:85` | `BotPathingHelpers` | método | `TrySetSlowAtTheEnd` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:96` | `BotPathingHelpers` | método | `GetCurrentPathCornerPosition` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:106` | `BotPathingHelpers` | método | `GetCurrentPathCornerIndex` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:118` | `BotPathingHelpers` | método | `GetCurrentPathLastPoint` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:130` | `BotPathingHelpers` | método | `GetCurrentPathTargetPoint` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:140` | `BotPathingHelpers` | método | `IsPathComplete` | public static | |
| `Client/Helpers/BotPathingHelpers.cs:156` | `BotPathingHelpers` | método | `IsSamePath` | public static | |
| `Client/Helpers/DebugHelpers.cs:18` | `DebugHelpers` | método | `ApplyOffset` | public static | |
| `Client/Helpers/DebugHelpers.cs:20` | `DebugHelpers` | método | `IncreaseVector3ToMinSize` | public static | |
| `Client/Helpers/DebugHelpers.cs:25` | `DebugHelpers` | método | `GetSpherePoints` | public static | |
| `Client/Helpers/DebugHelpers.cs:30` | `DebugHelpers` | método | `GetEllipsoidPoints` | public static | |
| `Client/Helpers/DebugHelpers.cs:58` | `DebugHelpers` | método | `GetBoundingBoxPoints` | public static | |
| `Client/Helpers/DebugHelpers.cs:86` | `DebugHelpers` | método | `DrawPositionOutline` | public static | |
| `Client/Helpers/DebugHelpers.cs:91` | `DebugHelpers` | método | `DrawPositionOutline` | public static | |
| `Client/Helpers/DebugHelpers.cs:100` | `DebugHelpers` | método | `CreateGuiStyleBotOverlays` | public static | |
| `Client/Helpers/DebugHelpers.cs:111` | `DebugHelpers` | método | `CreateGuiStylePlayerCoordinates` | public static | |
| `Client/Helpers/DebugHelpers.cs:122` | `DebugHelpers` | método | `CreateSphere` | public static | |
| `Client/Helpers/DebugHelpers.cs:133` | `DebugHelpers` | método | `GetDebugColor` | public static | |
| `Client/Helpers/DebugHelpers.cs:143` | `DebugHelpers` | método | `GetDebugColor` | public static | |
| `Client/Helpers/DebugHelpers.cs:154` | `DebugHelpers` | método | `GetDebugColor` | public static | |
| `Client/Helpers/DebugHelpers.cs:179` | `DebugHelpers` | método | `CanDisplayDebugData` | public static | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:14` | `GameCompatibilityCheckHelper` | campo | `sptCommonAssemblyName` | private static readonly | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:16` | `GameCompatibilityCheckHelper` | método | `GetSPTVersionString` | public static | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:35` | `GameCompatibilityCheckHelper` | método | `IsSPTWithinVersionRange` | public static | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:50` | `GameCompatibilityCheckHelper` | método | `IsSPTWithinVersionRange` | public static | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:67` | `GameCompatibilityCheckHelper` | método | `IsCompatible` | public static | |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:81` | `GameCompatibilityCheckHelper` | método | `IsNvidiaReflexEnabled` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:17` | `InteractiveObjectHelpers` | método | `DesiredDoorState` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:32` | `InteractiveObjectHelpers` | método | `OppositeDoorState` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:48` | `InteractiveObjectHelpers` | método | `OppositeDoorState` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:63` | `InteractiveObjectHelpers` | método | `GenerateKey` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:76` | `InteractiveObjectHelpers` | método | `GetDoorInteractionPosition` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:115` | `InteractiveObjectHelpers` | método | `GetInteractionResult` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:152` | `InteractiveObjectHelpers` | método | `InteractWithWorldInteractiveObject` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:197` | `InteractiveObjectHelpers` | método | `ExecuteInteractionResult` | public static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:221` | `InteractiveObjectHelpers` | método | `RaiseUnlockEvent` | private static | |
| `Client/Helpers/InteractiveObjectHelpers.cs:232` | `InteractiveObjectHelpers` | método | `EnsureDoorStateChanged` | private static | |
| `Client/Helpers/ItemHelpers.cs:33` | `ItemHelpers` | método | `GetInventoryController` | public static | |
| `Client/Helpers/ItemHelpers.cs:41` | `ItemHelpers` | método | `ToWeaponClasses` | public static | |
| `Client/Helpers/ItemHelpers.cs:46` | `ItemHelpers` | método | `HasAnyRequiredWeapon` | public static | |
| `Client/Helpers/ItemHelpers.cs:59` | `ItemHelpers` | método | `HasAnyAllowedWeapon` | public static | |
| `Client/Helpers/ItemHelpers.cs:72` | `ItemHelpers` | método | `GetEquippedWeaponClasses` | public static | |
| `Client/Helpers/ItemHelpers.cs:77` | `ItemHelpers` | método | `GetEquippedWeaponClassNames` | public static | |
| `Client/Helpers/ItemHelpers.cs:82` | `ItemHelpers` | método | `GetMaxWeaponSightingRange` | public static | |
| `Client/Helpers/ItemHelpers.cs:87` | `ItemHelpers` | método | `GetEquippedWeapons` | public static | |
| `Client/Helpers/ItemHelpers.cs:103` | `ItemHelpers` | método | `HearingMultiplier` | public static | |
| `Client/Helpers/ItemHelpers.cs:134` | `ItemHelpers` | método | `CreateFakeStash` | public static | |
| `Client/Helpers/ItemHelpers.cs:144` | `ItemHelpers` | método | `TryAddToFakeStash` | public static | |
| `Client/Helpers/ItemHelpers.cs:157` | `ItemHelpers` | método | `TryAddToFakeStash` | public static | |
| `Client/Helpers/ItemHelpers.cs:164` | `ItemHelpers` | método | `TryTransferItem` | public static | |
| `Client/Helpers/ItemHelpers.cs:222` | `ItemHelpers` | método | `FindLocationForItem` | public static | |
| `Client/Helpers/ItemHelpers.cs:248` | `ItemHelpers` | método | `IsBundleLoaded` | public static | |
| `Client/Helpers/ItemHelpers.cs:269` | `ItemHelpers` | método | `LoadBundle` | public static | |
| `Client/Helpers/ItemHelpers.cs:294` | `ItemHelpers` | método | `FindKeyComponent` | public static | |
| `Client/Helpers/LoggingHelpers.cs:11` | `LoggingHelpers` | método | `GetText` | public static | |
| `Client/Helpers/LoggingHelpers.cs:12` | `LoggingHelpers` | método | `GetText` | public static | |
| `Client/Helpers/LoggingHelpers.cs:13` | `LoggingHelpers` | método | `GetText` | public static | |
| `Client/Helpers/LoggingHelpers.cs:15` | `LoggingHelpers` | método | `GetFullName` | public static | |
| `Client/Helpers/LoggingHelpers.cs:16` | `LoggingHelpers` | método | `GetFullName` | public static | |
| `Client/Helpers/LoggingHelpers.cs:18` | `LoggingHelpers` | método | `GetText` | public static | |
| `Client/Helpers/LoggingHelpers.cs:28` | `LoggingHelpers` | método | `GetText` | public static | |
| `Client/Helpers/LoggingHelpers.cs:38` | `LoggingHelpers` | método | `GetText` | public static | |
| `Client/Helpers/LoggingHelpers.cs:48` | `LoggingHelpers` | método | `GetFullName` | public static | |
| `Client/Helpers/LoggingHelpers.cs:50` | `LoggingHelpers` | método | `GetFullName` | public static | |
| `Client/Helpers/LoggingHelpers.cs:67` | `LoggingHelpers` | método | `Abbreviate` | public static | |
| `Client/Helpers/NavMeshHelpers.cs:16` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | |
| `Client/Helpers/NavMeshHelpers.cs:25` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | |
| `Client/Helpers/NavMeshHelpers.cs:62` | `NavMeshHelpers` | método | `FindPointsOnNavMesh` | public static | |
| `Client/Helpers/QuestHelpers.cs:20` | `QuestHelpers` | campo | `zoneAndItemQuestPositions` | private static | |
| `Client/Helpers/QuestHelpers.cs:21` | `QuestHelpers` | campo | `allZoneIDsForCondition` | private static | |
| `Client/Helpers/QuestHelpers.cs:22` | `QuestHelpers` | campo | `plantTimeForCondition` | private static | |
| `Client/Helpers/QuestHelpers.cs:23` | `QuestHelpers` | campo | `beaconTimeForCondition` | private static | |
| `Client/Helpers/QuestHelpers.cs:25` | `QuestHelpers` | método | `ClearCache` | public static | |
| `Client/Helpers/QuestHelpers.cs:34` | `QuestHelpers` | método | `ApplyQuestSettingsFromConfig` | public static | |
| `Client/Helpers/QuestHelpers.cs:44` | `QuestHelpers` | método | `ApplyQuestSettingsFromConfig` | public static | |
| `Client/Helpers/QuestHelpers.cs:50` | `QuestHelpers` | método | `ValidateQuestFiles` | public static | |
| `Client/Helpers/QuestHelpers.cs:64` | `QuestHelpers` | método | `LoadZoneAndItemQuestPositions` | public static | |
| `Client/Helpers/QuestHelpers.cs:77` | `QuestHelpers` | método | `GetAllZoneIDs` | public static | |
| `Client/Helpers/QuestHelpers.cs:92` | `QuestHelpers` | método | `FindPlantTime` | public static | |
| `Client/Helpers/QuestHelpers.cs:103` | `QuestHelpers` | método | `FindBeaconTime` | public static | |
| `Client/Helpers/QuestHelpers.cs:114` | `QuestHelpers` | método | `LocateQuestItems` | public static | |
| `Client/Helpers/QuestHelpers.cs:231` | `QuestHelpers` | método | `getAllZoneIDs` | private static | |
| `Client/Helpers/QuestHelpers.cs:297` | `QuestHelpers` | método | `FindPlantTime` | private static | |
| `Client/Helpers/QuestHelpers.cs:325` | `QuestHelpers` | método | `FindBeaconTime` | private static | |
| `Client/Helpers/QuestHelpers.cs:353` | `QuestHelpers` | método | `findQuestValue` | private static | |
| `Client/Helpers/QuestHelpers.cs:371` | `QuestHelpers` | método | `recursiveConditionSearch` | private static | |
| `Client/Helpers/RaidHelpers.cs:13` | `RaidHelpers` | propriedade | `ForcePScavs` | public static | |
| `Client/Helpers/RaidHelpers.cs:15` | `RaidHelpers` | propriedade | `IsScavRun` | public static | |
| `Client/Helpers/RaidHelpers.cs:16` | `RaidHelpers` | propriedade | `OriginalEscapeTimeSeconds` | public static | |
| `Client/Helpers/RaidHelpers.cs:17` | `RaidHelpers` | propriedade | `InitialRaidTimeFraction` | public static | |
| `Client/Helpers/RaidHelpers.cs:18` | `RaidHelpers` | propriedade | `MinimumSurvivalTime` | public static | |
| `Client/Helpers/RaidHelpers.cs:20` | `RaidHelpers` | método | `IsHostRaid` | public static | |
| `Client/Helpers/RaidHelpers.cs:22` | `RaidHelpers` | método | `HasRaidStarted` | public static | |
| `Client/Helpers/RaidHelpers.cs:23` | `RaidHelpers` | método | `GetRemainingRaidTimeSeconds` | public static | |
| `Client/Helpers/RaidHelpers.cs:24` | `RaidHelpers` | método | `GetRaidTimeRemainingFraction` | public static | |
| `Client/Helpers/RaidHelpers.cs:25` | `RaidHelpers` | método | `GetRaidElapsedSeconds` | public static | |
| `Client/Helpers/RaidHelpers.cs:26` | `RaidHelpers` | método | `GetSecondsSinceSpawning` | public static | |
| `Client/Helpers/RaidHelpers.cs:28` | `RaidHelpers` | método | `IsBeginningOfRaid` | public static | |
| `Client/Helpers/RaidHelpers.cs:29` | `RaidHelpers` | método | `MinimumSurvivalTimeExceeded` | public static | |
| `Client/Helpers/RaidHelpers.cs:30` | `RaidHelpers` | método | `HumanPlayersRecentlySpawned` | public static | |
| `Client/Helpers/RaidHelpers.cs:32` | `RaidHelpers` | método | `ShouldSpawnPScavByChance` | public static | |
| `Client/Helpers/RecodableComponentHelpers.cs:13` | `RecodableComponentHelpers` | campo | `lightkeeperTraderId` | private static | |
| `Client/Helpers/RecodableComponentHelpers.cs:15` | `RecodableComponentHelpers` | método | `HasAGreenOrYellowDSP` | public static | |
| `Client/Helpers/RecodableComponentHelpers.cs:32` | `RecodableComponentHelpers` | método | `TryReduceLightkeeperStanding` | public static | |
| `Client/Helpers/SemanticVersionHelpers.cs:11` | `SemanticVersionHelpers` | método | `ParseRange` | public static | |
| `Client/Helpers/SemanticVersionHelpers.cs:64` | `SemanticVersionHelpers` | método | `TokenizeRange` | private static | |
| `Client/Helpers/SemanticVersionHelpers.cs:80` | `SemanticVersionHelpers` | método | `NextRevision` | private static | |
| `Client/Helpers/SemanticVersionHelpers.cs:81` | `SemanticVersionHelpers` | método | `NextBuild` | private static | |
| `Client/Helpers/SemanticVersionHelpers.cs:82` | `SemanticVersionHelpers` | método | `NextMinor` | private static | |
| `Client/Helpers/SemanticVersionHelpers.cs:83` | `SemanticVersionHelpers` | método | `NextMajor` | private static | |
| `Client/Helpers/SemanticVersionHelpers.cs:85` | `SemanticVersionHelpers` | método | `Min` | private static | |
| `Client/Helpers/SemanticVersionHelpers.cs:86` | `SemanticVersionHelpers` | método | `Max` | private static | |
| `Client/Helpers/TarkovTypeHelpers.cs:12` | `TarkovTypeHelpers` | método | `FindTargetTypeByMethod` | public static | |
| `Client/Helpers/TarkovTypeHelpers.cs:26` | `TarkovTypeHelpers` | método | `FindTargetTypeByMethod` | public static | |
| `Client/Helpers/TarkovTypeHelpers.cs:40` | `TarkovTypeHelpers` | método | `FindTargetTypeByField` | public static | |
| `Client/Helpers/TarkovTypeHelpers.cs:54` | `TarkovTypeHelpers` | método | `IsUnmapped` | public static | |
| `Client/Helpers/TarkovTypeHelpers.cs:66` | `TarkovTypeHelpers` | método | `HasAllParameterTypes` | public static | |
| `Client/Helpers/TarkovTypeHelpers.cs:81` | `TarkovTypeHelpers` | método | `HasAllParameterTypesInOrder` | public static | |
| `Client/Helpers/TarkovTypeHelpers.cs:101` | `TarkovTypeHelpers` | método | `findTargetType_Internal` | private static | |
| `Client/Helpers/TarkovTypeHelpers.cs:115` | `TarkovTypeHelpers` | método | `getTypeObjects` | private static | |
| `Client/Helpers/UnityHelpers.cs:11` | `UnityHelpers` | método | `ToUnityVector3` | public static | |
| `Client/Helpers/UnityHelpers.cs:16` | `UnityHelpers` | método | `ToSerializableVector3` | public static | |
| `Client/Models/AccessToolsLazyLoadField.cs:11` | `AccessToolsLazyLoadField` | campo | `_fieldName` | private | |
| `Client/Models/AccessToolsLazyLoadField.cs:12` | `AccessToolsLazyLoadField` | campo | `_defaultValue` | private | |
| `Client/Models/AccessToolsLazyLoadField.cs:13` | `AccessToolsLazyLoadField` | campo | `_fieldInfo` | private | |
| `Client/Models/AccessToolsLazyLoadField.cs:15` | `AccessToolsLazyLoadField` | construtor | `AccessToolsLazyLoadField` |  | |
| `Client/Models/AccessToolsLazyLoadField.cs:21` | `AccessToolsLazyLoadField` | método | `GetFieldInfo` | private | |
| `Client/Models/AccessToolsLazyLoadField.cs:31` | `AccessToolsLazyLoadField` | método | `GetValue` | public | |
| `Client/Models/BotBrainType.cs:12` | `BotBrainType` | propriedade | `SpawnType` | public | |
| `Client/Models/BotBrainType.cs:13` | `BotBrainType` | propriedade | `Name` | public | |
| `Client/Models/BotBrainType.cs:15` | `BotBrainType` | construtor | `BotBrainType` |  | |
| `Client/Models/BotBrainType.cs:20` | `BotBrainType` | construtor | `BotBrainType` |  | |
| `Client/Models/BotBrainType.cs:25` | `BotBrainType` | método | `ToString` | public override | |
| `Client/Models/BotSpawnInfo.cs:18` | `BotSpawnInfo` | propriedade | `Data` | public | |
| `Client/Models/BotSpawnInfo.cs:19` | `BotSpawnInfo` | propriedade | `BotGenerator` | public | |
| `Client/Models/BotSpawnInfo.cs:20` | `BotSpawnInfo` | propriedade | `HasSpawnStarted` | public | |
| `Client/Models/BotSpawnInfo.cs:21` | `BotSpawnInfo` | propriedade | `IsInitialSpawn` | public | |
| `Client/Models/BotSpawnInfo.cs:22` | `BotSpawnInfo` | propriedade | `RaidETRangeToSpawn` | public | |
| `Client/Models/BotSpawnInfo.cs:24` | `BotSpawnInfo` | campo | `bots` | private | |
| `Client/Models/BotSpawnInfo.cs:26` | `BotSpawnInfo` | propriedade | `GeneratedBotCount` | public | |
| `Client/Models/BotSpawnInfo.cs:27` | `BotSpawnInfo` | propriedade | `RemainingBotsToSpawn` | public | |
| `Client/Models/BotSpawnInfo.cs:28` | `BotSpawnInfo` | propriedade | `HaveAllBotsSpawned` | public | |
| `Client/Models/BotSpawnInfo.cs:29` | `BotSpawnInfo` | propriedade | `AreAllAliveBotsActive` | public | |
| `Client/Models/BotSpawnInfo.cs:30` | `BotSpawnInfo` | propriedade | `SpawnedBots` | public | |
| `Client/Models/BotSpawnInfo.cs:32` | `BotSpawnInfo` | construtor | `BotSpawnInfo` |  | |
| `Client/Models/BotSpawnInfo.cs:38` | `BotSpawnInfo` | construtor | `BotSpawnInfo` |  | |
| `Client/Models/BotSpawnInfo.cs:43` | `BotSpawnInfo` | método | `StartSpawn` | public | |
| `Client/Models/BotSpawnInfo.cs:54` | `BotSpawnInfo` | método | `GetGeneratedProfiles` | public | |
| `Client/Models/BotSpawnInfo.cs:69` | `BotSpawnInfo` | método | `ContainsProfile` | public | |
| `Client/Models/BotSpawnInfo.cs:79` | `BotSpawnInfo` | método | `ShouldBotBeBoss` | public | |
| `Client/Models/BotSpawnInfo.cs:94` | `BotSpawnInfo` | método | `WaitForFollowersAndSetBoss` | public | |
| `Client/Models/BotSpawnInfo.cs:113` | `BotSpawnInfo` | método | `AddBotOwner` | public | |
| `Client/Models/BotSpawnInfo.cs:123` | `BotSpawnInfo` | método | `SeparateBotOwner` | public | |
| `Client/Models/BotSpawnInfo.cs:161` | `BotSpawnInfo` | método | `SetNewBoss` | public | |
| `Client/Models/BotSprintingController.cs:15` | `BotSprintingController` | propriedade | `IsSprinting` | public | |
| `Client/Models/BotSprintingController.cs:17` | `BotSprintingController` | propriedade | `BotOwner` | protected | |
| `Client/Models/BotSprintingController.cs:19` | `BotSprintingController` | campo | `staminaLimits` | private static | |
| `Client/Models/BotSprintingController.cs:20` | `BotSprintingController` | campo | `debounceTime` | private static | |
| `Client/Models/BotSprintingController.cs:22` | `BotSprintingController` | campo | `nextAllowedSprintTime` | private | |
| `Client/Models/BotSprintingController.cs:24` | `BotSprintingController` | construtor | `BotSprintingController` |  | |
| `Client/Models/BotSprintingController.cs:32` | `BotSprintingController` | método | `ExternalUpdate` | public | |
| `Client/Models/BotSprintingController.cs:40` | `BotSprintingController` | método | `ManualUpdate` | public | |
| `Client/Models/BotSprintingController.cs:52` | `BotSprintingController` | método | `trySprint` | private | |
| `Client/Models/BotSprintingController.cs:70` | `BotSprintingController` | método | `sprint` | private | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:17` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerAndOverlay` | public | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:18` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerName` | public | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:19` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerColor` | public | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:21` | `AbstractBotPathMarkerGizmo` | campo | `BotOwner` | protected | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:22` | `AbstractBotPathMarkerGizmo` | campo | `BotObjectiveManager` | protected | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:24` | `AbstractBotPathMarkerGizmo` | propriedade | `IsActive` | public | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:25` | `AbstractBotPathMarkerGizmo` | propriedade | `MarkerRadius` | public | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:27` | `AbstractBotPathMarkerGizmo` | construtor | `AbstractBotPathMarkerGizmo` |  | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:46` | `AbstractBotPathMarkerGizmo` | método | `IsEnabled` | protected abstract | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:47` | `AbstractBotPathMarkerGizmo` | método | `HasValidPath` | protected abstract | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:48` | `AbstractBotPathMarkerGizmo` | método | `GetPosition` | protected abstract | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:49` | `AbstractBotPathMarkerGizmo` | método | `GetPathStatus` | protected abstract | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:51` | `AbstractBotPathMarkerGizmo` | método | `ReadyToDispose` | public override | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:53` | `AbstractBotPathMarkerGizmo` | método | `UpdateGUIStyle` | public override | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:59` | `AbstractBotPathMarkerGizmo` | método | `OnDispose` | protected override | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:64` | `AbstractBotPathMarkerGizmo` | método | `SetActive` | public | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:69` | `AbstractBotPathMarkerGizmo` | método | `Destroy` | public | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:74` | `AbstractBotPathMarkerGizmo` | método | `OnUpdate` | protected override | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:95` | `AbstractBotPathMarkerGizmo` | método | `shouldShow` | private | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:105` | `AbstractBotPathMarkerGizmo` | método | `createOverlayText` | private | |
| `Client/Models/DebugGizmos/AbstractBotPathMarkerGizmo.cs:119` | `AbstractBotPathMarkerGizmo` | método | `Draw` | public override | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:13` | `AbstractDebugGizmo` | propriedade | `UpdateInterval` | public | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:15` | `AbstractDebugGizmo` | campo | `updateTimer` | private | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:17` | `AbstractDebugGizmo` | propriedade | `LastUpdateElapsedTime` | public | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:19` | `AbstractDebugGizmo` | construtor | `AbstractDebugGizmo` |  | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:20` | `AbstractDebugGizmo` | construtor | `AbstractDebugGizmo` |  | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:22` | `AbstractDebugGizmo` | método | `UpdateGUIStyle` | public abstract | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:23` | `AbstractDebugGizmo` | método | `ReadyToDispose` | public abstract | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:24` | `AbstractDebugGizmo` | método | `Draw` | public abstract | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:25` | `AbstractDebugGizmo` | método | `OnUpdate` | protected abstract | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:26` | `AbstractDebugGizmo` | método | `OnDispose` | protected abstract | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:28` | `AbstractDebugGizmo` | método | `Dispose` | public | |
| `Client/Models/DebugGizmos/AbstractDebugGizmo.cs:33` | `AbstractDebugGizmo` | método | `Update` | public | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:20` | `BotInfoGizmo` | propriedade | `Overlay` | public | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:22` | `BotInfoGizmo` | campo | `bot` | private | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:23` | `BotInfoGizmo` | campo | `botObjectiveManager` | private | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:24` | `BotInfoGizmo` | campo | `botQuestingDecisionMonitor` | private | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:26` | `BotInfoGizmo` | construtor | `BotInfoGizmo` |  | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:32` | `BotInfoGizmo` | método | `ReadyToDispose` | public override | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:34` | `BotInfoGizmo` | método | `UpdateGUIStyle` | public override | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:40` | `BotInfoGizmo` | método | `OnDispose` | protected override | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:45` | `BotInfoGizmo` | método | `OnUpdate` | protected override | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:66` | `BotInfoGizmo` | método | `updateOverlayText` | private | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:120` | `BotInfoGizmo` | método | `shouldShowPathStatus` | private | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:134` | `BotInfoGizmo` | método | `Draw` | public override | |
| `Client/Models/DebugGizmos/BotInfoGizmo.cs:151` | `BotInfoGizmo` | método | `addDistanceToStaticText` | private | |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:15` | `BotObjectivePositionMarkerGizmo` | construtor | `BotObjectivePositionMarkerGizmo` |  | |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:20` | `BotObjectivePositionMarkerGizmo` | método | `IsEnabled` | protected override | |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:21` | `BotObjectivePositionMarkerGizmo` | método | `HasValidPath` | protected override | |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:22` | `BotObjectivePositionMarkerGizmo` | método | `GetPosition` | protected override | |
| `Client/Models/DebugGizmos/BotObjectivePositionMarkerGizmo.cs:23` | `BotObjectivePositionMarkerGizmo` | método | `GetPathStatus` | protected override | |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:14` | `BotPathCurrentCornerMarkerGizmo` | construtor | `BotPathCurrentCornerMarkerGizmo` |  | |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:19` | `BotPathCurrentCornerMarkerGizmo` | método | `IsEnabled` | protected override | |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:21` | `BotPathCurrentCornerMarkerGizmo` | método | `HasValidPath` | protected override | |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:40` | `BotPathCurrentCornerMarkerGizmo` | método | `GetPosition` | protected override | |
| `Client/Models/DebugGizmos/BotPathCurrentCornerMarkerGizmo.cs:41` | `BotPathCurrentCornerMarkerGizmo` | método | `GetPathStatus` | protected override | |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:14` | `BotPathTargetMarkerGizmo` | construtor | `BotPathTargetMarkerGizmo` |  | |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:19` | `BotPathTargetMarkerGizmo` | método | `IsEnabled` | protected override | |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:21` | `BotPathTargetMarkerGizmo` | método | `HasValidPath` | protected override | |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:54` | `BotPathTargetMarkerGizmo` | método | `GetPosition` | protected override | |
| `Client/Models/DebugGizmos/BotPathTargetMarkerGizmo.cs:55` | `BotPathTargetMarkerGizmo` | método | `GetPathStatus` | protected override | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:16` | `BotPathVisualizationGizmo` | campo | `pathOffset` | private static readonly | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:18` | `BotPathVisualizationGizmo` | propriedade | `PathColor` | public | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:20` | `BotPathVisualizationGizmo` | campo | `BotOwner` | protected | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:22` | `BotPathVisualizationGizmo` | campo | `pathName` | private | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:23` | `BotPathVisualizationGizmo` | campo | `botPathRendering` | private | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:24` | `BotPathVisualizationGizmo` | campo | `pathRenderer` | private | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:26` | `BotPathVisualizationGizmo` | construtor | `BotPathVisualizationGizmo` |  | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:35` | `BotPathVisualizationGizmo` | método | `init` | private | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:44` | `BotPathVisualizationGizmo` | método | `Draw` | public override | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:46` | `BotPathVisualizationGizmo` | método | `ReadyToDispose` | public override | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:48` | `BotPathVisualizationGizmo` | método | `UpdateGUIStyle` | public override | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:50` | `BotPathVisualizationGizmo` | método | `OnDispose` | protected override | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:52` | `BotPathVisualizationGizmo` | método | `OnUpdate` | protected override | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:65` | `BotPathVisualizationGizmo` | método | `Disable` | public | |
| `Client/Models/DebugGizmos/BotPathVisualizationGizmo.cs:70` | `BotPathVisualizationGizmo` | método | `getBotPath` | private | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:12` | `DebugMarkerWithOverlay` | propriedade | `Marker` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:13` | `DebugMarkerWithOverlay` | propriedade | `Overlay` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:14` | `DebugMarkerWithOverlay` | propriedade | `Position` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:15` | `DebugMarkerWithOverlay` | propriedade | `MarkerRadius` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:17` | `DebugMarkerWithOverlay` | propriedade | `HasMarker` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:18` | `DebugMarkerWithOverlay` | propriedade | `IsActive` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:20` | `DebugMarkerWithOverlay` | construtor | `DebugMarkerWithOverlay` |  | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:26` | `DebugMarkerWithOverlay` | construtor | `DebugMarkerWithOverlay` |  | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:32` | `DebugMarkerWithOverlay` | método | `Dispose` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:37` | `DebugMarkerWithOverlay` | método | `SetActive` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:45` | `DebugMarkerWithOverlay` | método | `Destroy` | public | |
| `Client/Models/DebugGizmos/DebugMarkerWithOverlay.cs:54` | `DebugMarkerWithOverlay` | método | `DrawOverlay` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:15` | `GizmoPositionRequestParams` | campo | `ScreenPosition` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:16` | `GizmoPositionRequestParams` | campo | `CorrectedScreenPosition` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:17` | `GizmoPositionRequestParams` | campo | `GuiSize` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:19` | `GizmoPositionRequestParams` | construtor | `GizmoPositionRequestParams` |  | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:27` | `DebugOverlay` | propriedade | `GuiContent` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:28` | `DebugOverlay` | propriedade | `GuiStyle` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:29` | `DebugOverlay` | propriedade | `StaticText` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:31` | `DebugOverlay` | campo | `_screenScale` | private static | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:32` | `DebugOverlay` | campo | `_nextCheckScreenTime` | private static | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:34` | `DebugOverlay` | campo | `getGuiStyle` | private | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:36` | `DebugOverlay` | construtor | `DebugOverlay` |  | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:42` | `DebugOverlay` | construtor | `DebugOverlay` |  | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:47` | `DebugOverlay` | método | `Dispose` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:49` | `DebugOverlay` | método | `Draw` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:54` | `DebugOverlay` | método | `Draw` | public | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:65` | `DebugOverlay` | método | `draw_Internal` | private | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:85` | `DebugOverlay` | método | `getScreenScale` | private static | |
| `Client/Models/DebugGizmos/DebugOverlay.cs:96` | `DebugOverlay` | método | `getStandardGizmoPosition` | private | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:17` | `JobAssignmentGizmo` | campo | `overlayHeightOffset` | private static readonly | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:19` | `JobAssignmentGizmo` | propriedade | `MarkerAndOverlay` | public | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:20` | `JobAssignmentGizmo` | propriedade | `Distance` | public | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:21` | `JobAssignmentGizmo` | propriedade | `MarkerColor` | public | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:23` | `JobAssignmentGizmo` | campo | `jobAssignment` | private | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:25` | `JobAssignmentGizmo` | propriedade | `IsActive` | public | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:27` | `JobAssignmentGizmo` | construtor | `JobAssignmentGizmo` |  | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:42` | `JobAssignmentGizmo` | método | `ReadyToDispose` | public override | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:44` | `JobAssignmentGizmo` | método | `UpdateGUIStyle` | public override | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:50` | `JobAssignmentGizmo` | método | `OnDispose` | protected override | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:55` | `JobAssignmentGizmo` | método | `SetActive` | public | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:60` | `JobAssignmentGizmo` | método | `Destroy` | public | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:65` | `JobAssignmentGizmo` | método | `OnUpdate` | protected override | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:71` | `JobAssignmentGizmo` | método | `updateVisibility` | private | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:80` | `JobAssignmentGizmo` | método | `updateDistance` | private | |
| `Client/Models/DebugGizmos/JobAssignmentGizmo.cs:93` | `JobAssignmentGizmo` | método | `Draw` | public override | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:15` | `PlayerCoordinatesGizmo` | propriedade | `Overlay` | public | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:17` | `PlayerCoordinatesGizmo` | construtor | `PlayerCoordinatesGizmo` |  | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:22` | `PlayerCoordinatesGizmo` | método | `ReadyToDispose` | public override | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:24` | `PlayerCoordinatesGizmo` | método | `OnDispose` | protected override | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:29` | `PlayerCoordinatesGizmo` | método | `OnUpdate` | protected override | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:31` | `PlayerCoordinatesGizmo` | método | `UpdateGUIStyle` | public override | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:37` | `PlayerCoordinatesGizmo` | método | `Draw` | public override | |
| `Client/Models/DebugGizmos/PlayerCoordinatesGizmo.cs:54` | `PlayerCoordinatesGizmo` | método | `getGizmoPosition` | private | |
| `Client/Models/EnumeratorCollection.cs:12` | `EnumeratorCollection` | campo | `modifiedEnumerator` | private | |
| `Client/Models/EnumeratorCollection.cs:13` | `EnumeratorCollection` | campo | `originalEnumerator` | private | |
| `Client/Models/EnumeratorCollection.cs:14` | `EnumeratorCollection` | campo | `prefixEnumerator` | private | |
| `Client/Models/EnumeratorCollection.cs:15` | `EnumeratorCollection` | campo | `suffixEnumerator` | private | |
| `Client/Models/EnumeratorCollection.cs:17` | `EnumeratorCollection` | construtor | `EnumeratorCollection` |  | |
| `Client/Models/EnumeratorCollection.cs:28` | `EnumeratorCollection` | método | `MoveNext` | public | |
| `Client/Models/EnumeratorCollection.cs:39` | `EnumeratorCollection` | método | `combineEnumerators` | private | |
| `Client/Models/EnumeratorCollection.cs:47` | `EnumeratorCollection` | método | `Dispose` | public | |
| `Client/Models/EnumeratorCollection.cs:50` | `EnumeratorCollection` | método | `Reset` | public | |
| `Client/Models/JSONObject.cs:16` | `JSONObject` | propriedade | `DefaultPropertySearchBindingFlags` | public static | |
| `Client/Models/JSONObject.cs:18` | `JSONObject` | método | `UpdateJSONProperties` | public | |
| `Client/Models/JSONObject.cs:23` | `JSONObject` | método | `UpdateJSONProperties` | public | |
| `Client/Models/JSONObject.cs:31` | `JSONObject` | método | `UpdateJSONProperty` | public | |
| `Client/Models/JSONObject.cs:36` | `JSONObject` | método | `UpdateJSONProperty` | public | |
| `Client/Models/Pathing/BotPathData.cs:27` | `BotPathData` | propriedade | `DistanceToTarget` | public | |
| `Client/Models/Pathing/BotPathData.cs:29` | `BotPathData` | campo | `bot` | private | |
| `Client/Models/Pathing/BotPathData.cs:31` | `BotPathData` | construtor | `BotPathData` |  | |
| `Client/Models/Pathing/BotPathData.cs:36` | `BotPathData` | método | `ClearPath` | public | |
| `Client/Models/Pathing/BotPathData.cs:41` | `BotPathData` | método | `ForcePathRecalculation` | public | |
| `Client/Models/Pathing/BotPathData.cs:46` | `BotPathData` | método | `CheckIfUpdateIsNeeded` | public | |
| `Client/Models/Pathing/BotPathData.cs:143` | `BotPathData` | método | `GetDistanceToFinalPoint` | public | |
| `Client/Models/Pathing/BotPathData.cs:153` | `BotPathData` | método | `updateCorners` | private | |
| `Client/Models/Pathing/PathVisualizationData.cs:13` | `PathVisualizationData` | propriedade | `PathName` | public | |
| `Client/Models/Pathing/PathVisualizationData.cs:14` | `PathVisualizationData` | propriedade | `LineColor` | public | |
| `Client/Models/Pathing/PathVisualizationData.cs:15` | `PathVisualizationData` | propriedade | `LineThickness` | public | |
| `Client/Models/Pathing/PathVisualizationData.cs:17` | `PathVisualizationData` | campo | `pathData` | private | |
| `Client/Models/Pathing/PathVisualizationData.cs:18` | `PathVisualizationData` | campo | `lineRenderer` | private | |
| `Client/Models/Pathing/PathVisualizationData.cs:19` | `PathVisualizationData` | campo | `lineRendererLockObj` | private static | |
| `Client/Models/Pathing/PathVisualizationData.cs:36` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | |
| `Client/Models/Pathing/PathVisualizationData.cs:41` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | |
| `Client/Models/Pathing/PathVisualizationData.cs:46` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | |
| `Client/Models/Pathing/PathVisualizationData.cs:51` | `PathVisualizationData` | construtor | `PathVisualizationData` |  | |
| `Client/Models/Pathing/PathVisualizationData.cs:56` | `PathVisualizationData` | método | `Update` | public | |
| `Client/Models/Pathing/PathVisualizationData.cs:83` | `PathVisualizationData` | método | `Erase` | public | |
| `Client/Models/Pathing/PathVisualizationData.cs:94` | `PathVisualizationData` | método | `Clear` | public | |
| `Client/Models/Pathing/PathVisualizationData.cs:103` | `PathVisualizationData` | método | `Replace` | public | |
| `Client/Models/Pathing/PathVisualizationData.cs:110` | `PathVisualizationData` | método | `ChangeName` | public | |
| `Client/Models/Pathing/StaticPathData.cs:15` | `StaticPathData` | propriedade | `StartPosition` | public | |
| `Client/Models/Pathing/StaticPathData.cs:16` | `StaticPathData` | propriedade | `TargetPosition` | public | |
| `Client/Models/Pathing/StaticPathData.cs:17` | `StaticPathData` | propriedade | `Status` | public | |
| `Client/Models/Pathing/StaticPathData.cs:18` | `StaticPathData` | propriedade | `ReachDistance` | public | |
| `Client/Models/Pathing/StaticPathData.cs:19` | `StaticPathData` | propriedade | `Corners` | public | |
| `Client/Models/Pathing/StaticPathData.cs:20` | `StaticPathData` | propriedade | `PathLength` | public | |
| `Client/Models/Pathing/StaticPathData.cs:21` | `StaticPathData` | propriedade | `LastSetTime` | public | |
| `Client/Models/Pathing/StaticPathData.cs:23` | `StaticPathData` | propriedade | `IsInitialized` | public | |
| `Client/Models/Pathing/StaticPathData.cs:24` | `StaticPathData` | propriedade | `HasPath` | public | |
| `Client/Models/Pathing/StaticPathData.cs:25` | `StaticPathData` | propriedade | `TimeSinceLastSet` | public | |
| `Client/Models/Pathing/StaticPathData.cs:27` | `StaticPathData` | construtor | `StaticPathData` |  | |
| `Client/Models/Pathing/StaticPathData.cs:32` | `StaticPathData` | construtor | `StaticPathData` |  | |
| `Client/Models/Pathing/StaticPathData.cs:41` | `StaticPathData` | método | `RecalculatePath` | public | |
| `Client/Models/Pathing/StaticPathData.cs:47` | `StaticPathData` | método | `Clone` | public | |
| `Client/Models/Pathing/StaticPathData.cs:61` | `StaticPathData` | método | `GetReverse` | public | |
| `Client/Models/Pathing/StaticPathData.cs:75` | `StaticPathData` | método | `Append` | public | |
| `Client/Models/Pathing/StaticPathData.cs:100` | `StaticPathData` | método | `Prepend` | public | |
| `Client/Models/Pathing/StaticPathData.cs:125` | `StaticPathData` | método | `IsComplete` | public | |
| `Client/Models/Pathing/StaticPathData.cs:140` | `StaticPathData` | método | `GetMissingDistanceToTarget` | public | |
| `Client/Models/Pathing/StaticPathData.cs:150` | `StaticPathData` | método | `CombineWithPath` | protected | |
| `Client/Models/Pathing/StaticPathData.cs:169` | `StaticPathData` | método | `SetCorners` | protected | |
| `Client/Models/Questing/BotJobAssignment.cs:29` | `BotJobAssignment` | propriedade | `Status` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:30` | `BotJobAssignment` | propriedade | `BotOwner` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:31` | `BotJobAssignment` | propriedade | `BotName` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:32` | `BotJobAssignment` | propriedade | `BotNickname` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:33` | `BotJobAssignment` | propriedade | `BotLevel` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:34` | `BotJobAssignment` | propriedade | `DoorToUnlock` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:35` | `BotJobAssignment` | propriedade | `StartTime` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:36` | `BotJobAssignment` | propriedade | `EndTime` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:37` | `BotJobAssignment` | propriedade | `HasCompletePath` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:38` | `BotJobAssignment` | propriedade | `MinElapsedTime` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:40` | `BotJobAssignment` | propriedade | `IsActive` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:41` | `BotJobAssignment` | propriedade | `IsCompletedOrArchived` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:42` | `BotJobAssignment` | propriedade | `LookToPosition` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:43` | `BotJobAssignment` | propriedade | `TargetPosition` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:44` | `BotJobAssignment` | propriedade | `IgnoreHearing` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:45` | `BotJobAssignment` | propriedade | `ForceUnlock` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:46` | `BotJobAssignment` | propriedade | `RequireForFollowers` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:47` | `BotJobAssignment` | propriedade | `PrioritizeOverFollowing` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:48` | `BotJobAssignment` | propriedade | `MustTeleport` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:50` | `BotJobAssignment` | campo | `_objectiveManager` | private | |
| `Client/Models/Questing/BotJobAssignment.cs:64` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | |
| `Client/Models/Questing/BotJobAssignment.cs:70` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | |
| `Client/Models/Questing/BotJobAssignment.cs:81` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | |
| `Client/Models/Questing/BotJobAssignment.cs:90` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | |
| `Client/Models/Questing/BotJobAssignment.cs:95` | `BotJobAssignment` | método | `TimeSinceStarted` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:105` | `BotJobAssignment` | método | `TimeSinceEnded` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:115` | `BotJobAssignment` | método | `HasWaitedLongEnoughAfterEnding` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:120` | `BotJobAssignment` | método | `TrySetNextObjectiveStep` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:139` | `BotJobAssignment` | método | `InitializeObjectiveStep` | private | |
| `Client/Models/Questing/BotJobAssignment.cs:148` | `BotJobAssignment` | método | `Complete` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:165` | `BotJobAssignment` | método | `InstructFollowersToComplete` | private | |
| `Client/Models/Questing/BotJobAssignment.cs:194` | `BotJobAssignment` | método | `Fail` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:206` | `BotJobAssignment` | método | `Start` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:211` | `BotJobAssignment` | método | `Inactivate` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:221` | `BotJobAssignment` | método | `Archive` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:226` | `BotJobAssignment` | método | `SetDoorToUnlock` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:232` | `BotJobAssignment` | método | `DoorIsUnlocked` | public | |
| `Client/Models/Questing/BotJobAssignment.cs:243` | `BotJobAssignment` | método | `startInternal` | private | |
| `Client/Models/Questing/BotJobAssignment.cs:254` | `BotJobAssignment` | método | `endInternal` | private | |
| `Client/Models/Questing/BotJobAssignment.cs:264` | `BotJobAssignment` | método | `updateBotInfo` | private | |
| `Client/Models/Questing/JobAssignment.cs:12` | `JobAssignment` | propriedade | `QuestAssignment` | public | |
| `Client/Models/Questing/JobAssignment.cs:13` | `JobAssignment` | propriedade | `QuestObjectiveAssignment` | public | |
| `Client/Models/Questing/JobAssignment.cs:14` | `JobAssignment` | propriedade | `QuestObjectiveStepAssignment` | public | |
| `Client/Models/Questing/JobAssignment.cs:16` | `JobAssignment` | propriedade | `Position` | public | |
| `Client/Models/Questing/JobAssignment.cs:17` | `JobAssignment` | propriedade | `IsSpawnSearchQuest` | public | |
| `Client/Models/Questing/JobAssignment.cs:19` | `JobAssignment` | construtor | `JobAssignment` |  | |
| `Client/Models/Questing/JobAssignment.cs:24` | `JobAssignment` | construtor | `JobAssignment` |  | |
| `Client/Models/Questing/JobAssignment.cs:31` | `JobAssignment` | método | `ToString` | public override | |
| `Client/Models/Questing/JobAssignment.cs:37` | `JobAssignment` | método | `Clone` | public | |
| `Client/Models/Questing/Quest.cs:22` | `Quest` | propriedade | `IsRepeatable` | public | |
| `Client/Models/Questing/Quest.cs:25` | `Quest` | propriedade | `PMCsOnly` | public | |
| `Client/Models/Questing/Quest.cs:28` | `Quest` | propriedade | `IsCamping` | public | |
| `Client/Models/Questing/Quest.cs:31` | `Quest` | propriedade | `IsSniping` | public | |
| `Client/Models/Questing/Quest.cs:34` | `Quest` | propriedade | `MinLevel` | public | |
| `Client/Models/Questing/Quest.cs:37` | `Quest` | propriedade | `MaxLevel` | public | |
| `Client/Models/Questing/Quest.cs:40` | `Quest` | propriedade | `MaxBots` | public | |
| `Client/Models/Questing/Quest.cs:43` | `Quest` | propriedade | `MaxBotsInGroup` | public | |
| `Client/Models/Questing/Quest.cs:46` | `Quest` | propriedade | `Desirability` | public | |
| `Client/Models/Questing/Quest.cs:49` | `Quest` | propriedade | `MinRaidET` | public | |
| `Client/Models/Questing/Quest.cs:52` | `Quest` | propriedade | `MaxRaidET` | public | |
| `Client/Models/Questing/Quest.cs:55` | `Quest` | propriedade | `MaxTimeOnQuest` | public | |
| `Client/Models/Questing/Quest.cs:58` | `Quest` | propriedade | `AlarmQuest` | public | |
| `Client/Models/Questing/Quest.cs:61` | `Quest` | propriedade | `CanRunBetweenObjectives` | public | |
| `Client/Models/Questing/Quest.cs:64` | `Quest` | propriedade | `RequiredSwitches` | public | |
| `Client/Models/Questing/Quest.cs:67` | `Quest` | propriedade | `ForbiddenWeapons` | private | |
| `Client/Models/Questing/Quest.cs:70` | `Quest` | propriedade | `BotRoleFilter` | public | |
| `Client/Models/Questing/Quest.cs:73` | `Quest` | propriedade | `Template` | public | |
| `Client/Models/Questing/Quest.cs:76` | `Quest` | propriedade | `IsActiveForPlayer` | public | |
| `Client/Models/Questing/Quest.cs:79` | `Quest` | propriedade | `name` | private | |
| `Client/Models/Questing/Quest.cs:82` | `Quest` | propriedade | `serializableWaypointPositions` | private | |
| `Client/Models/Questing/Quest.cs:85` | `Quest` | propriedade | `objectives` | private | |
| `Client/Models/Questing/Quest.cs:88` | `Quest` | campo | `waypointPositions` | private | |
| `Client/Models/Questing/Quest.cs:90` | `Quest` | propriedade | `IsEFTQuest` | public | |
| `Client/Models/Questing/Quest.cs:93` | `Quest` | propriedade | `AllObjectives` | public | |
| `Client/Models/Questing/Quest.cs:94` | `Quest` | propriedade | `NumberOfObjectives` | public | |
| `Client/Models/Questing/Quest.cs:97` | `Quest` | propriedade | `ValidObjectives` | public | |
| `Client/Models/Questing/Quest.cs:98` | `Quest` | propriedade | `NumberOfValidObjectives` | public | |
| `Client/Models/Questing/Quest.cs:100` | `Quest` | construtor | `Quest` |  | |
| `Client/Models/Questing/Quest.cs:105` | `Quest` | construtor | `Quest` |  | |
| `Client/Models/Questing/Quest.cs:110` | `Quest` | construtor | `Quest` |  | |
| `Client/Models/Questing/Quest.cs:115` | `Quest` | método | `ToString` | public override | |
| `Client/Models/Questing/Quest.cs:120` | `Quest` | método | `GetName` | public | |
| `Client/Models/Questing/Quest.cs:135` | `Quest` | método | `Clear` | public | |
| `Client/Models/Questing/Quest.cs:140` | `Quest` | método | `GetWaypointPositions` | public | |
| `Client/Models/Questing/Quest.cs:174` | `Quest` | método | `CanAssignBot` | public | |
| `Client/Models/Questing/Quest.cs:207` | `Quest` | método | `AddObjective` | public | |
| `Client/Models/Questing/Quest.cs:214` | `Quest` | método | `TryRemoveObjective` | public | |
| `Client/Models/Questing/Quest.cs:227` | `Quest` | método | `GetObjectiveForZoneID` | public | |
| `Client/Models/Questing/Quest.cs:233` | `Quest` | método | `GetObjectiveForLootItem` | public | |
| `Client/Models/Questing/Quest.cs:239` | `Quest` | método | `GetObjectiveForLootItem` | public | |
| `Client/Models/Questing/Quest.cs:245` | `Quest` | método | `GetObjectiveForSpawnPoint` | public | |
| `Client/Models/Questing/Quest.cs:251` | `Quest` | método | `GetObjective` | private | |
| `Client/Models/Questing/Quest.cs:270` | `Quest` | método | `isSwitchInCorrectPosition` | private | |
| `Client/Models/Questing/Quest.cs:286` | `Quest` | método | `canAssignForBotType` | private | |
| `Client/Models/Questing/QuestItemObjective.cs:13` | `QuestItemObjective` | propriedade | `Item` | public | |
| `Client/Models/Questing/QuestItemObjective.cs:15` | `QuestItemObjective` | campo | `ItemName` | private | |
| `Client/Models/Questing/QuestItemObjective.cs:17` | `QuestItemObjective` | construtor | `QuestItemObjective` |  | |
| `Client/Models/Questing/QuestItemObjective.cs:22` | `QuestItemObjective` | construtor | `QuestItemObjective` |  | |
| `Client/Models/Questing/QuestItemObjective.cs:28` | `QuestItemObjective` | método | `Clear` | public override | |
| `Client/Models/Questing/QuestItemObjective.cs:34` | `QuestItemObjective` | método | `ToString` | public override | |
| `Client/Models/Questing/QuestObjective.cs:26` | `QuestObjective` | propriedade | `IsRepeatable` | public | |
| `Client/Models/Questing/QuestObjective.cs:29` | `QuestObjective` | propriedade | `MinDistanceFromBot` | public | |
| `Client/Models/Questing/QuestObjective.cs:32` | `QuestObjective` | propriedade | `MaxDistanceFromBot` | public | |
| `Client/Models/Questing/QuestObjective.cs:35` | `QuestObjective` | propriedade | `MaxRunDistance` | public | |
| `Client/Models/Questing/QuestObjective.cs:39` | `QuestObjective` | propriedade | `LootAfterCompletingSetting` | public | |
| `Client/Models/Questing/QuestObjective.cs:42` | `QuestObjective` | campo | `DoorIDToUnlock` | public | |
| `Client/Models/Questing/QuestObjective.cs:45` | `QuestObjective` | campo | `InteractionPositionToUnlockDoor` | public | |
| `Client/Models/Questing/QuestObjective.cs:48` | `QuestObjective` | propriedade | `IgnoreHearing` | public | |
| `Client/Models/Questing/QuestObjective.cs:51` | `QuestObjective` | propriedade | `PrioritizeOverFollowing` | public | |
| `Client/Models/Questing/QuestObjective.cs:54` | `QuestObjective` | campo | `name` | private | |
| `Client/Models/Questing/QuestObjective.cs:57` | `QuestObjective` | campo | `questObjectiveSteps` | private | |
| `Client/Models/Questing/QuestObjective.cs:59` | `QuestObjective` | propriedade | `Name` | public | |
| `Client/Models/Questing/QuestObjective.cs:60` | `QuestObjective` | propriedade | `AllSteps` | public | |
| `Client/Models/Questing/QuestObjective.cs:61` | `QuestObjective` | propriedade | `StepCount` | public | |
| `Client/Models/Questing/QuestObjective.cs:63` | `QuestObjective` | construtor | `QuestObjective` |  | |
| `Client/Models/Questing/QuestObjective.cs:68` | `QuestObjective` | construtor | `QuestObjective` |  | |
| `Client/Models/Questing/QuestObjective.cs:73` | `QuestObjective` | construtor | `QuestObjective` |  | |
| `Client/Models/Questing/QuestObjective.cs:78` | `QuestObjective` | construtor | `QuestObjective` |  | |
| `Client/Models/Questing/QuestObjective.cs:83` | `QuestObjective` | método | `ToString` | public override | |
| `Client/Models/Questing/QuestObjective.cs:88` | `QuestObjective` | método | `Clear` | public virtual | |
| `Client/Models/Questing/QuestObjective.cs:97` | `QuestObjective` | método | `DeleteAllSteps` | public | |
| `Client/Models/Questing/QuestObjective.cs:102` | `QuestObjective` | método | `AddStep` | public | |
| `Client/Models/Questing/QuestObjective.cs:115` | `QuestObjective` | método | `SetName` | public | |
| `Client/Models/Questing/QuestObjective.cs:120` | `QuestObjective` | método | `GetFirstStepPosition` | public | |
| `Client/Models/Questing/QuestObjective.cs:130` | `QuestObjective` | método | `SetFirstPosition` | public | |
| `Client/Models/Questing/QuestObjective.cs:140` | `QuestObjective` | método | `SetAllPositions` | public | |
| `Client/Models/Questing/QuestObjective.cs:148` | `QuestObjective` | método | `SetFirstWaitTimeAfterCompleting` | public | |
| `Client/Models/Questing/QuestObjective.cs:158` | `QuestObjective` | método | `GetAllPositions` | public | |
| `Client/Models/Questing/QuestObjective.cs:163` | `QuestObjective` | método | `TrySnapAllStepPositionsToNavMesh` | public | |
| `Client/Models/Questing/QuestObjective.cs:180` | `QuestObjective` | método | `TryFindAllInteractiveObjects` | public | |
| `Client/Models/Questing/QuestObjective.cs:196` | `QuestObjective` | método | `CanAssignBot` | public | |
| `Client/Models/Questing/QuestObjective.cs:225` | `QuestObjective` | método | `GetNextObjectiveStep` | public | |
| `Client/Models/Questing/QuestObjective.cs:243` | `QuestObjective` | método | `UpdateQuestObjectiveStepNumbers` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:35` | `QuestObjectiveStep` | propriedade | `WaitTimeAfterCompleting` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:38` | `QuestObjectiveStep` | propriedade | `SerializablePosition` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:41` | `QuestObjectiveStep` | propriedade | `SerializableLookToPosition` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:44` | `QuestObjectiveStep` | propriedade | `SerializableTargetPosition` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:48` | `QuestObjectiveStep` | propriedade | `ActionType` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:51` | `QuestObjectiveStep` | propriedade | `MinElapsedTime` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:54` | `QuestObjectiveStep` | propriedade | `SwitchID` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:57` | `QuestObjectiveStep` | propriedade | `MaxDistance` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:60` | `QuestObjectiveStep` | propriedade | `ChanceOfHavingKey` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:63` | `QuestObjectiveStep` | propriedade | `ForceUnlock` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:66` | `QuestObjectiveStep` | propriedade | `RequireForFollowers` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:69` | `QuestObjectiveStep` | propriedade | `StepNumber` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:72` | `QuestObjectiveStep` | propriedade | `InteractiveObject` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:74` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | |
| `Client/Models/Questing/QuestObjectiveStep.cs:79` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | |
| `Client/Models/Questing/QuestObjectiveStep.cs:84` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | |
| `Client/Models/Questing/QuestObjectiveStep.cs:89` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | |
| `Client/Models/Questing/QuestObjectiveStep.cs:94` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | |
| `Client/Models/Questing/QuestObjectiveStep.cs:99` | `QuestObjectiveStep` | método | `ToString` | public override | |
| `Client/Models/Questing/QuestObjectiveStep.cs:104` | `QuestObjectiveStep` | método | `GetPosition` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:114` | `QuestObjectiveStep` | método | `GetLookToPosition` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:124` | `QuestObjectiveStep` | método | `GetTargetPosition` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:134` | `QuestObjectiveStep` | método | `SetPosition` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:145` | `QuestObjectiveStep` | método | `TrySnapToNavMesh` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:164` | `QuestObjectiveStep` | método | `TryFindSwitch` | public | |
| `Client/Models/Questing/QuestObjectiveStep.cs:175` | `QuestObjectiveStep` | método | `GetRandomMinElapsedTime` | public | |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:13` | `QuestSpawnPointObjective` | propriedade | `SpawnPoint` | public | |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:15` | `QuestSpawnPointObjective` | construtor | `QuestSpawnPointObjective` |  | |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:20` | `QuestSpawnPointObjective` | construtor | `QuestSpawnPointObjective` |  | |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:25` | `QuestSpawnPointObjective` | método | `Clear` | public override | |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:31` | `QuestSpawnPointObjective` | método | `ToString` | public override | |
| `Client/Models/Questing/QuestZoneObjective.cs:12` | `QuestZoneObjective` | propriedade | `ZoneID` | public | |
| `Client/Models/Questing/QuestZoneObjective.cs:14` | `QuestZoneObjective` | construtor | `QuestZoneObjective` |  | |
| `Client/Models/Questing/QuestZoneObjective.cs:19` | `QuestZoneObjective` | construtor | `QuestZoneObjective` |  | |
| `Client/Models/Questing/QuestZoneObjective.cs:24` | `QuestZoneObjective` | construtor | `QuestZoneObjective` |  | |
| `Client/Models/Questing/QuestZoneObjective.cs:29` | `QuestZoneObjective` | método | `Clear` | public override | |
| `Client/Models/Questing/QuestZoneObjective.cs:35` | `QuestZoneObjective` | método | `ToString` | public override | |
| `Client/Models/Questing/SptRawQuestClass.cs:11` | `SptRawQuestClass` | campo | `SptQuestName` | public | |
| `Client/Models/Questing/SptRawQuestClass.cs:13` | `SptRawQuestClass` | construtor | `SptRawQuestClass` |  | |
| `Client/Models/Questing/SptRawQuestClass.cs:18` | `SptRawQuestClass` | construtor | `SptRawQuestClass` |  | |
| `Client/Models/Questing/StoredQuestLocation.cs:14` | `StoredQuestLocation` | propriedade | `Name` | public | |
| `Client/Models/Questing/StoredQuestLocation.cs:17` | `StoredQuestLocation` | propriedade | `Position` | public | |
| `Client/Models/Questing/StoredQuestLocation.cs:19` | `StoredQuestLocation` | construtor | `StoredQuestLocation` |  | |
| `Client/Models/SemanticVersionRange.cs:10` | `SemanticVersionRange` | propriedade | `MinVersion` | public | |
| `Client/Models/SemanticVersionRange.cs:11` | `SemanticVersionRange` | propriedade | `MaxVersion` | public | |
| `Client/Models/SemanticVersionRange.cs:13` | `SemanticVersionRange` | construtor | `SemanticVersionRange` |  | |
| `Client/Models/SemanticVersionRange.cs:19` | `SemanticVersionRange` | método | `Parse` | public static | |
| `Client/Models/SemanticVersionRange.cs:21` | `SemanticVersionRange` | método | `ToString` | public override | |
| `Client/Patches/AirdropLandPatch.cs:18` | `AirdropLandPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/AirdropLandPatch.cs:25` | `AirdropLandPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/AirdropLandPatch.cs:40` | `AirdropLandPatch` | método | `AddNavMeshObstacle` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:20` | `BotOwnerBrainActivatePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:27` | `BotOwnerBrainActivatePatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:39` | `BotOwnerBrainActivatePatch` | método | `registerBot` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:62` | `BotOwnerBrainActivatePatch` | método | `registerBotComponents` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:69` | `BotOwnerBrainActivatePatch` | método | `adjustEftBotCounts` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:78` | `BotOwnerBrainActivatePatch` | método | `updateBotHostilities` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:87` | `BotOwnerBrainActivatePatch` | método | `registerBotAsHumanPlayer` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:100` | `BotOwnerBrainActivatePatch` | método | `deletePlayer` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:115` | `BotOwnerBrainActivatePatch` | método | `shouldMakeBotGroupHostileTowardAllBosses` | private static | |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:130` | `BotOwnerBrainActivatePatch` | método | `reduceBotCounts` | private static | |
| `Client/Patches/BotOwnerSprintPatch.cs:15` | `BotOwnerSprintPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/BotOwnerSprintPatch.cs:21` | `BotOwnerSprintPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/BotsControllerInitPatch.cs:16` | `BotsControllerInitPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/BotsControllerInitPatch.cs:22` | `BotsControllerInitPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/BotsControllerStopPatch.cs:17` | `BotsControllerStopPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/BotsControllerStopPatch.cs:23` | `BotsControllerStopPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/CanDeactivateMinePatch.cs:19` | `LastUpdateInfo` | campo | `Time` | public | |
| `Client/Patches/CanDeactivateMinePatch.cs:20` | `LastUpdateInfo` | campo | `State` | public | |
| `Client/Patches/CanDeactivateMinePatch.cs:22` | `LastUpdateInfo` | construtor | `LastUpdateInfo` |  | |
| `Client/Patches/CanDeactivateMinePatch.cs:29` | `CanDeactivateMinePatch` | campo | `UPDATE_DELAY` | private const | |
| `Client/Patches/CanDeactivateMinePatch.cs:31` | `CanDeactivateMinePatch` | campo | `lastUpdateInfoForBotOwners` | private static | |
| `Client/Patches/CanDeactivateMinePatch.cs:33` | `CanDeactivateMinePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/CanDeactivateMinePatch.cs:39` | `CanDeactivateMinePatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/CanDeactivateMinePatch.cs:61` | `CanDeactivateMinePatch` | método | `CanUpdate` | private static | |
| `Client/Patches/CanDeactivateMinePatch.cs:73` | `CanDeactivateMinePatch` | método | `GetLastValue` | private static | |
| `Client/Patches/CanDeactivateMinePatch.cs:84` | `CanDeactivateMinePatch` | método | `HasCompletePath` | private static | |
| `Client/Patches/CanDeactivateMinePatch.cs:90` | `CanDeactivateMinePatch` | método | `UpdateLastValue` | private static | |
| `Client/Patches/CheckLookEnemyPatch.cs:15` | `CheckLookEnemyPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/CheckLookEnemyPatch.cs:21` | `CheckLookEnemyPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:15` | `HandleFinishedTaskPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:26` | `HandleFinishedTaskPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:31` | `HandleFinishedTaskPatch2` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:42` | `HandleFinishedTaskPatch2` | método | `PatchPrefix` | protected static | |
| `Client/Patches/DebugPatches/HandleFinishedTaskPatch.cs:47` | `AbstractHandleFinishedTaskPatch` | método | `LogException` | protected static | |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:18` | `ProcessSourceOcclusionPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/DebugPatches/ProcessSourceOcclusionPatch.cs:29` | `ProcessSourceOcclusionPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/DisableLocalAvoidancePatch.cs:17` | `DisableLocalAvoidancePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/DisableLocalAvoidancePatch.cs:24` | `DisableLocalAvoidancePatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:17` | `IsFollowerSuitableForBossPatch` | campo | `emptyProfileCollection` | private static readonly | |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:19` | `IsFollowerSuitableForBossPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/IsFollowerSuitableForBossPatch.cs:25` | `IsFollowerSuitableForBossPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:16` | `LighthouseTraderZoneAwakePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:22` | `LighthouseTraderZoneAwakePatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:18` | `LighthouseTraderZonePlayerAttackPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:30` | `LighthouseTraderZonePlayerAttackPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:19` | `MineDirectionalShouldExplodePatch` | campo | `lighthouseMinesGameObjectName` | private static readonly | |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:21` | `MineDirectionalShouldExplodePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:33` | `MineDirectionalShouldExplodePatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/MenuShowPatch.cs:17` | `MenuShowPatch` | campo | `_displayedReflexWarning` | private static | |
| `Client/Patches/MenuShowPatch.cs:19` | `MenuShowPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/MenuShowPatch.cs:26` | `MenuShowPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/MenuShowPatch.cs:34` | `MenuShowPatch` | método | `shouldShowNvidiaReflexWarning` | private static | |
| `Client/Patches/MenuShowPatch.cs:56` | `MenuShowPatch` | método | `showNvidiaReflexWarning` | private static | |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:17` | `OnBeenKilledByAggressorPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:23` | `OnBeenKilledByAggressorPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/PScavProfilePatch.cs:15` | `PScavProfilePatch` | campo | `targetType` | private static | |
| `Client/Patches/PScavProfilePatch.cs:16` | `PScavProfilePatch` | campo | `profileListField` | private static | |
| `Client/Patches/PScavProfilePatch.cs:18` | `PScavProfilePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/PScavProfilePatch.cs:29` | `PScavProfilePatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/ReturnToPoolPatch.cs:11` | `ReturnToPoolPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/ReturnToPoolPatch.cs:17` | `ReturnToPoolPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/ServerRequestPatch.cs:19` | `ServerRequestPatch` | campo | `botGenerationEndpoint` | private static readonly | |
| `Client/Patches/ServerRequestPatch.cs:21` | `ServerRequestPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/ServerRequestPatch.cs:32` | `ServerRequestPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/ServerRequestPatch.cs:43` | `ServerRequestPatch` | método | `AddPScavFlagsToWaves` | private static | |
| `Client/Patches/ServerRequestPatch.cs:59` | `WaveInfoWithPScavFlag` | campo | `GeneratePScav` | public | |
| `Client/Patches/ServerRequestPatch.cs:61` | `WaveInfoWithPScavFlag` | construtor | `WaveInfoWithPScavFlag` |  | |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:17` | `ActivateBossesByWavePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:28` | `ActivateBossesByWavePatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:50` | `ActivateBossesByWavePatch` | método | `shouldSuppressBossWave` | private static | |
| `Client/Patches/Spawning/AddEnemyPatch.cs:18` | `AddEnemyPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/AddEnemyPatch.cs:24` | `AddEnemyPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:15` | `BotDiedPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:21` | `BotDiedPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:17` | `ExceptAIPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:28` | `ExceptAIPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:15` | `GetListByZonePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:21` | `GetListByZonePatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:17` | `TryToSpawnInZoneAndDelayPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:23` | `TryToSpawnInZoneAndDelayPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:20` | `BotsGroupIsPlayerEnemyPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:26` | `BotsGroupIsPlayerEnemyPatch` | método | `PatchTranspiler` | protected static | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:49` | `BotsGroupIsPlayerEnemyPatch` | método | `ShouldAlwaysBeAllies` | private static | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:66` | `BotsGroupIsPlayerEnemyPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:88` | `BotsGroupIsPlayerEnemyPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/GameStartPatch.cs:20` | `GameStartPatch` | propriedade | `IsDelayingGameStart` | public static | |
| `Client/Patches/Spawning/GameStartPatch.cs:22` | `GameStartPatch` | campo | `missedBossWaves` | private static readonly | |
| `Client/Patches/Spawning/GameStartPatch.cs:23` | `GameStartPatch` | campo | `wavesSpawnScenarioField` | private static | |
| `Client/Patches/Spawning/GameStartPatch.cs:25` | `GameStartPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/GameStartPatch.cs:33` | `GameStartPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/GameStartPatch.cs:52` | `GameStartPatch` | método | `ClearMissedWaves` | public static | |
| `Client/Patches/Spawning/GameStartPatch.cs:57` | `GameStartPatch` | método | `AddMissedBossWave` | public static | |
| `Client/Patches/Spawning/GameStartPatch.cs:62` | `GameStartPatch` | método | `addDebugMessageAfterEnumerator` | private static | |
| `Client/Patches/Spawning/GameStartPatch.cs:68` | `GameStartPatch` | método | `spawnMissedWavesCoroutine` | private static | |
| `Client/Patches/Spawning/GameStartPatch.cs:75` | `GameStartPatch` | método | `SpawnMissedWaves` | public static | |
| `Client/Patches/Spawning/GameStartPatch.cs:92` | `GameStartPatch` | método | `WaitForBotGenerators` | public static | |
| `Client/Patches/Spawning/GameStartPatch.cs:94` | `GameStartPatch` | campo | `waitIterationDuration` | const | |
| `Client/Patches/Spawning/GameStartPatch.cs:121` | `GameStartPatch` | método | `WriteSpawnMessages` | public static | |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:14` | `GetAllBossPlayersPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:20` | `GetAllBossPlayersPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:22` | `HeadlessGameStartPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:28` | `HeadlessGameStartPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:45` | `HeadlessGameStartPatch` | método | `WaitForBotGenerators` | private static async | |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:16` | `InitBossSpawnLocationPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:28` | `InitBossSpawnLocationPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:14` | `BotsControllerStopPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:20` | `BotsControllerStopPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:17` | `NonWavesSpawnScenarioCreatePatch` | propriedade | `MostRecentNonWavesSpawnScenario` | public static | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:19` | `NonWavesSpawnScenarioCreatePatch` | campo | `spawnedScavTimes` | private static | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:21` | `NonWavesSpawnScenarioCreatePatch` | propriedade | `TotalSpawnedScavs` | public static | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:23` | `NonWavesSpawnScenarioCreatePatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:35` | `NonWavesSpawnScenarioCreatePatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:40` | `NonWavesSpawnScenarioCreatePatch` | método | `Clear` | public static | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:46` | `NonWavesSpawnScenarioCreatePatch` | método | `AddSpawnedScavs` | public static | |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:59` | `NonWavesSpawnScenarioCreatePatch` | método | `GetSpawnedScavCount` | public static | |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:19` | `SpawnPointIsValidPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:36` | `SpawnPointIsValidPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:18` | `TrySpawnFreeAndDelayPatch` | campo | `nextRetryTimeDelayField` | private static | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:26` | `TrySpawnFreeAndDelayPatch` | campo | `scavRoles` | private static readonly | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:34` | `TrySpawnFreeAndDelayPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:42` | `TrySpawnFreeAndDelayPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:100` | `TrySpawnFreeAndDelayPatch` | método | `isNormalScavProfile` | private static | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:105` | `TrySpawnFreeAndDelayPatch` | método | `allowSpawn` | private static | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:117` | `TrySpawnFreeAndDelayPatch` | método | `blockSpawn` | private static | |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:128` | `TrySpawnFreeAndDelayPatch` | método | `logScavSpawnRate` | private static | |
| `Client/Patches/Spawning/SetNewBossPatch.cs:17` | `SetNewBossPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/SetNewBossPatch.cs:29` | `SetNewBossPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/SetNewBossPatch.cs:38` | `SetNewBossPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:13` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `instance` | private static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:14` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `previousText` | private static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:15` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `previousProgress` | private static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:16` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `isOverridingText` | private static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:18` | `TimeHasComeScreenClassChangeStatusPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:25` | `TimeHasComeScreenClassChangeStatusPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:37` | `TimeHasComeScreenClassChangeStatusPatch` | método | `ChangeStatus` | public static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:43` | `TimeHasComeScreenClassChangeStatusPatch` | método | `RestorePreviousStatus` | public static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:49` | `TimeHasComeScreenClassChangeStatusPatch` | método | `checkForInstances` | private static | |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:57` | `TimeHasComeScreenClassChangeStatusPatch` | método | `changeStatus` | private static | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:17` | `TryLoadBotsProfilesOnStartPatch` | propriedade | `GenerateBotsTasks` | public static | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:19` | `TryLoadBotsProfilesOnStartPatch` | propriedade | `RemainingBotGenerationTasks` | public static | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:21` | `TryLoadBotsProfilesOnStartPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:39` | `TryLoadBotsProfilesOnStartPatch` | método | `PatchPrefix` | protected static | |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:48` | `TryLoadBotsProfilesOnStartPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/TarkovInitPatch.cs:22` | `TarkovInitPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/TarkovInitPatch.cs:28` | `TarkovInitPatch` | método | `PatchPostfix` | protected static | |
| `Client/Patches/TarkovInitPatch.cs:39` | `TarkovInitPatch` | método | `checkSPTVersion` | private static | |
| `Client/Patches/TarkovInitPatch.cs:56` | `TarkovInitPatch` | método | `addQuestingBotsBrainLayers` | private static | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:21` | `TriggerZoneBotPoliticPatch` | método | `GetTargetMethod` | protected override | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:27` | `TriggerZoneBotPoliticPatch` | método | `PatchTranspiler` | protected static | |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:55` | `TriggerZoneBotPoliticPatch` | método | `ShouldIgnorePlayer` | private static | |
| `Client/QuestingBotsExternal.cs:19` | `QuestingBotsExternal` | método | `GetRemainingBotGenerators` | public static | |
| `Client/QuestingBotsExternal.cs:20` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorProgress` | public static | |
| `Client/QuestingBotsExternal.cs:21` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorType` | public static | |
| `Client/QuestingBotsExternal.cs:23` | `QuestingBotsExternal` | método | `GetJobAssignmentHistoryCsvData` | public static | |
| `Client/QuestingBotsExternal.cs:40` | `QuestingBotsExternal` | método | `GetCurrentDecision` | public static | |
| `Client/QuestingBotsExternal.cs:53` | `QuestingBotsExternal` | método | `GetCurrentQuestActionType` | public static | |
| `Client/QuestingBotsExternal.cs:66` | `QuestingBotsExternal` | método | `GetCurrentQuestName` | public static | |
| `Client/QuestingBotsExternal.cs:77` | `QuestingBotsExternal` | método | `IsCurrentJobAssignmentAnEftQuest` | public static | |
| `Client/QuestingBotsExternal.cs:88` | `QuestingBotsExternal` | método | `GetCurrentQuestLocation` | public static | |
| `Client/QuestingBotsExternal.cs:104` | `QuestingBotsExternal` | método | `HasActiveJobAssignment` | public static | |
| `Client/QuestingBotsExternal.cs:115` | `QuestingBotsExternal` | método | `HasAQuestingBoss` | public static | |
| `Client/QuestingBotsExternal.cs:126` | `QuestingBotsExternal` | método | `GetBotObjectiveManagerForActiveBot` | private static | |
| `Client/QuestingBotsExternal.cs:136` | `QuestingBotsExternal` | método | `GetCurrentJobAssignmentForActiveBot` | private static | |
| `Client/QuestingBotsExternal.cs:147` | `QuestingBotsExternal` | método | `IsActive` | private static | |
| `Client/QuestingBotsExternal.cs:152` | `QuestingBotsExternal` | método | `IsActive` | private static | |
| `Client/QuestingBotsInterop.cs:16` | `QuestingBotsBotGeneratorStatus` | propriedade | `IsValid` | public | |
| `Client/QuestingBotsInterop.cs:17` | `QuestingBotsBotGeneratorStatus` | propriedade | `RemainingBotGenerators` | public | |
| `Client/QuestingBotsInterop.cs:18` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorProgress` | public | |
| `Client/QuestingBotsInterop.cs:19` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorType` | public | |
| `Client/QuestingBotsInterop.cs:21` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | |
| `Client/QuestingBotsInterop.cs:23` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | |
| `Client/QuestingBotsInterop.cs:34` | `QuestingBotsBotQuestInfo` | propriedade | `IsValid` | public | |
| `Client/QuestingBotsInterop.cs:35` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentDecision` | public | |
| `Client/QuestingBotsInterop.cs:36` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentActionType` | public | |
| `Client/QuestingBotsInterop.cs:37` | `QuestingBotsBotQuestInfo` | propriedade | `QuestName` | public | |
| `Client/QuestingBotsInterop.cs:38` | `QuestingBotsBotQuestInfo` | propriedade | `QuestLocation` | public | |
| `Client/QuestingBotsInterop.cs:39` | `QuestingBotsBotQuestInfo` | propriedade | `IsEftQuest` | public | |
| `Client/QuestingBotsInterop.cs:41` | `QuestingBotsBotQuestInfo` | propriedade | `HasAQuest` | public | |
| `Client/QuestingBotsInterop.cs:43` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | |
| `Client/QuestingBotsInterop.cs:45` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | |
| `Client/QuestingBotsInterop.cs:52` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | |
| `Client/QuestingBotsInterop.cs:62` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `IsValid` | public | |
| `Client/QuestingBotsInterop.cs:63` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestampText` | public | |
| `Client/QuestingBotsInterop.cs:64` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestampText` | public | |
| `Client/QuestingBotsInterop.cs:65` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestName` | public | |
| `Client/QuestingBotsInterop.cs:66` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestObjectiveName` | public | |
| `Client/QuestingBotsInterop.cs:67` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestStep` | public | |
| `Client/QuestingBotsInterop.cs:68` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `Status` | public | |
| `Client/QuestingBotsInterop.cs:70` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestamp` | public | |
| `Client/QuestingBotsInterop.cs:71` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestamp` | public | |
| `Client/QuestingBotsInterop.cs:73` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | |
| `Client/QuestingBotsInterop.cs:75` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | |
| `Client/QuestingBotsInterop.cs:89` | `QuestingBotsInterop` | campo | `_QuestingBotsLoadedChecked` | private static | |
| `Client/QuestingBotsInterop.cs:90` | `QuestingBotsInterop` | campo | `_QuestingBotsInteropInited` | private static | |
| `Client/QuestingBotsInterop.cs:92` | `QuestingBotsInterop` | campo | `_IsQuestingBotsLoaded` | private static | |
| `Client/QuestingBotsInterop.cs:93` | `QuestingBotsInterop` | campo | `_QuestingBotsExternalType` | private static | |
| `Client/QuestingBotsInterop.cs:95` | `QuestingBotsInterop` | campo | `_GetRemainingBotGeneratorsMethod` | private static | |
| `Client/QuestingBotsInterop.cs:96` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorProgressMethod` | private static | |
| `Client/QuestingBotsInterop.cs:97` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorTypeMethod` | private static | |
| `Client/QuestingBotsInterop.cs:98` | `QuestingBotsInterop` | campo | `_GetCurrentDecisionMethod` | private static | |
| `Client/QuestingBotsInterop.cs:99` | `QuestingBotsInterop` | campo | `_GetCurrentQuestActionTypeMethod` | private static | |
| `Client/QuestingBotsInterop.cs:100` | `QuestingBotsInterop` | campo | `_GetCurrentQuestNameMethod` | private static | |
| `Client/QuestingBotsInterop.cs:101` | `QuestingBotsInterop` | campo | `_GetCurrentQuestLocationMethod` | private static | |
| `Client/QuestingBotsInterop.cs:102` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentAnEftQuestMethod` | private static | |
| `Client/QuestingBotsInterop.cs:103` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentActiveMethod` | private static | |
| `Client/QuestingBotsInterop.cs:104` | `QuestingBotsInterop` | campo | `_HasAQuestingBossMethod` | private static | |
| `Client/QuestingBotsInterop.cs:105` | `QuestingBotsInterop` | campo | `_GetJobAssignmentHistoryCsvDataMethod` | private static | |
| `Client/QuestingBotsInterop.cs:110` | `QuestingBotsInterop` | método | `IsQuestingBotsLoaded` | public static | |
| `Client/QuestingBotsInterop.cs:125` | `QuestingBotsInterop` | método | `Init` | public static | |
| `Client/QuestingBotsInterop.cs:160` | `QuestingBotsInterop` | método | `GetBotGeneratorStatus` | public static | |
| `Client/QuestingBotsInterop.cs:177` | `QuestingBotsInterop` | método | `GetBotQuestInfo` | public static | |
| `Client/QuestingBotsInterop.cs:208` | `QuestingBotsInterop` | método | `GetCurrentDecision` | public static | |
| `Client/QuestingBotsInterop.cs:220` | `QuestingBotsInterop` | método | `GetCurrentQuestActionType` | public static | |
| `Client/QuestingBotsInterop.cs:232` | `QuestingBotsInterop` | método | `GetCurrentQuestName` | public static | |
| `Client/QuestingBotsInterop.cs:244` | `QuestingBotsInterop` | método | `GetCurrentQuestLocation` | public static | |
| `Client/QuestingBotsInterop.cs:256` | `QuestingBotsInterop` | método | `IsCurrentJobAssignmentAnEftQuest` | public static | |
| `Client/QuestingBotsInterop.cs:268` | `QuestingBotsInterop` | método | `HasAnActiveJobAssignment` | public static | |
| `Client/QuestingBotsInterop.cs:280` | `QuestingBotsInterop` | método | `HasAQuestingBoss` | public static | |
| `Client/QuestingBotsInterop.cs:292` | `QuestingBotsInterop` | método | `GetJobAssignmentHistory` | public static | |
| `Client/QuestingBotsPlugin.cs:26` | `QuestingBotsPlugin` | método | `Awake` | protected | |
| `Client/QuestingBotsPlugin.cs:47` | `QuestingBotsPlugin` | método | `EnableMod` | private | |
| `Client/QuestingBotsPlugin.cs:70` | `QuestingBotsPlugin` | método | `EnableCommonPatches` | private | |
| `Client/QuestingBotsPlugin.cs:86` | `QuestingBotsPlugin` | método | `EnableLighthousePatches` | private | |
| `Client/QuestingBotsPlugin.cs:93` | `QuestingBotsPlugin` | método | `EnableLabyrinthPatches` | private | |
| `Client/QuestingBotsPlugin.cs:103` | `QuestingBotsPlugin` | método | `EnableDebugPatches` | private | |
| `Client/QuestingBotsPlugin.cs:119` | `QuestingBotsPlugin` | método | `AddBenchmarkingPatches` | private | |
| `Client/QuestingBotsPlugin.cs:125` | `QuestingBotsPlugin` | método | `EnableSpawningPatches` | private | |
| `Client/QuestingBotsPlugin.cs:163` | `QuestingBotsPlugin` | método | `RegisterBotGenerators` | private | |
| `Client/QuestingBotsPlugin.cs:182` | `QuestingBotsPlugin` | método | `EnablePlayerScavGenerationPatches` | private | |
| `Client/QuestingBotsPlugin.cs:192` | `QuestingBotsPlugin` | método | `ShouldEnablePlayerScavGenerationPatches` | private | |
| `Client/QuestingBotsPluginConfig.cs:68` | `QuestingBotsPluginConfig` | campo | `TarkovMapIDToEnum` | public static | |
| `Client/QuestingBotsPluginConfig.cs:69` | `QuestingBotsPluginConfig` | campo | `ExceptionFlagForWildSpawnType` | public static | |
| `Client/QuestingBotsPluginConfig.cs:71` | `QuestingBotsPluginConfig` | campo | `QuestingEnabled` | public static | |
| `Client/QuestingBotsPluginConfig.cs:72` | `QuestingBotsPluginConfig` | campo | `ShowSpawnDebugMessages` | public static | |
| `Client/QuestingBotsPluginConfig.cs:73` | `QuestingBotsPluginConfig` | campo | `ShowHostilityDebugMessages` | public static | |
| `Client/QuestingBotsPluginConfig.cs:74` | `QuestingBotsPluginConfig` | campo | `SprintingEnabled` | public static | |
| `Client/QuestingBotsPluginConfig.cs:75` | `QuestingBotsPluginConfig` | campo | `MinSprintingDistance` | public static | |
| `Client/QuestingBotsPluginConfig.cs:77` | `QuestingBotsPluginConfig` | campo | `ScavLimitsEnabled` | public static | |
| `Client/QuestingBotsPluginConfig.cs:78` | `QuestingBotsPluginConfig` | campo | `ScavSpawningExclusionRadiusMapFraction` | public static | |
| `Client/QuestingBotsPluginConfig.cs:79` | `QuestingBotsPluginConfig` | campo | `ScavSpawnRateLimit` | public static | |
| `Client/QuestingBotsPluginConfig.cs:80` | `QuestingBotsPluginConfig` | campo | `ScavSpawnLimitThreshold` | public static | |
| `Client/QuestingBotsPluginConfig.cs:81` | `QuestingBotsPluginConfig` | campo | `ScavMaxAliveLimit` | public static | |
| `Client/QuestingBotsPluginConfig.cs:83` | `QuestingBotsPluginConfig` | campo | `SleepingEnabled` | public static | |
| `Client/QuestingBotsPluginConfig.cs:84` | `QuestingBotsPluginConfig` | campo | `SleepingEnabledForQuestingBots` | public static | |
| `Client/QuestingBotsPluginConfig.cs:85` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansGlobal` | public static | |
| `Client/QuestingBotsPluginConfig.cs:86` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansCustoms` | public static | |
| `Client/QuestingBotsPluginConfig.cs:87` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansFactory` | public static | |
| `Client/QuestingBotsPluginConfig.cs:88` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansInterchange` | public static | |
| `Client/QuestingBotsPluginConfig.cs:89` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansLabs` | public static | |
| `Client/QuestingBotsPluginConfig.cs:90` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansLighthouse` | public static | |
| `Client/QuestingBotsPluginConfig.cs:91` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansReserve` | public static | |
| `Client/QuestingBotsPluginConfig.cs:92` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansShoreline` | public static | |
| `Client/QuestingBotsPluginConfig.cs:93` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansStreets` | public static | |
| `Client/QuestingBotsPluginConfig.cs:94` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansWoods` | public static | |
| `Client/QuestingBotsPluginConfig.cs:95` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansGroundZero` | public static | |
| `Client/QuestingBotsPluginConfig.cs:96` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansLabyrinth` | public static | |
| `Client/QuestingBotsPluginConfig.cs:97` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToQuestingBots` | public static | |
| `Client/QuestingBotsPluginConfig.cs:98` | `QuestingBotsPluginConfig` | campo | `MapsToAllowSleepingForQuestingBots` | public static | |
| `Client/QuestingBotsPluginConfig.cs:99` | `QuestingBotsPluginConfig` | campo | `SleeplessBotTypes` | public static | |
| `Client/QuestingBotsPluginConfig.cs:100` | `QuestingBotsPluginConfig` | campo | `MinBotsToEnableSleeping` | public static | |
| `Client/QuestingBotsPluginConfig.cs:102` | `QuestingBotsPluginConfig` | campo | `ShowBotInfoOverlays` | public static | |
| `Client/QuestingBotsPluginConfig.cs:103` | `QuestingBotsPluginConfig` | campo | `ShowBotPathOverlays` | public static | |
| `Client/QuestingBotsPluginConfig.cs:104` | `QuestingBotsPluginConfig` | campo | `ShowBotPathVisualizations` | public static | |
| `Client/QuestingBotsPluginConfig.cs:105` | `QuestingBotsPluginConfig` | campo | `BotPathOverlayTypes` | public static | |
| `Client/QuestingBotsPluginConfig.cs:106` | `QuestingBotsPluginConfig` | campo | `ShowQuestInfoOverlays` | public static | |
| `Client/QuestingBotsPluginConfig.cs:107` | `QuestingBotsPluginConfig` | campo | `ShowQuestInfoForSpawnSearchQuests` | public static | |
| `Client/QuestingBotsPluginConfig.cs:108` | `QuestingBotsPluginConfig` | campo | `QuestOverlayFontSize` | public static | |
| `Client/QuestingBotsPluginConfig.cs:109` | `QuestingBotsPluginConfig` | campo | `QuestOverlayMaxDistance` | public static | |
| `Client/QuestingBotsPluginConfig.cs:110` | `QuestingBotsPluginConfig` | campo | `BotFilter` | public static | |
| `Client/QuestingBotsPluginConfig.cs:111` | `QuestingBotsPluginConfig` | campo | `EnableBenchmarking` | public static | |
| `Client/QuestingBotsPluginConfig.cs:113` | `QuestingBotsPluginConfig` | campo | `CreateQuestLocations` | public static | |
| `Client/QuestingBotsPluginConfig.cs:114` | `QuestingBotsPluginConfig` | campo | `ShowCurrentLocation` | public static | |
| `Client/QuestingBotsPluginConfig.cs:115` | `QuestingBotsPluginConfig` | campo | `QuestLocationName` | public static | |
| `Client/QuestingBotsPluginConfig.cs:116` | `QuestingBotsPluginConfig` | campo | `StoreQuestLocationKey` | public static | |
| `Client/QuestingBotsPluginConfig.cs:118` | `QuestingBotsPluginConfig` | método | `BuildConfigOptions` | public static | |
| `Client/QuestingBotsPluginConfig.cs:223` | `QuestingBotsPluginConfig` | método | `indexMapIDs` | private static | |
| `Client/QuestingBotsPluginConfig.cs:240` | `QuestingBotsPluginConfig` | método | `indexWildSpawnTypeExceptions` | private static | |
| `Client/QuestingBotsPluginConfig.cs:256` | `QuestingBotsPluginConfig` | método | `addBrainsToExceptions` | private static | |
| `Client/Utils/Benchmarking/Benchmark.cs:21` | `Benchmark` | propriedade | `Status` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:22` | `Benchmark` | propriedade | `Method` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:23` | `Benchmark` | propriedade | `StartingMemory` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:24` | `Benchmark` | propriedade | `EndingMemory` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:26` | `Benchmark` | campo | `_benchmarkStopwatch` | private | |
| `Client/Utils/Benchmarking/Benchmark.cs:28` | `Benchmark` | propriedade | `IsRunning` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:30` | `Benchmark` | construtor | `Benchmark` |  | |
| `Client/Utils/Benchmarking/Benchmark.cs:35` | `Benchmark` | método | `Start` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:48` | `Benchmark` | método | `Stop` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:59` | `Benchmark` | método | `Stop_Internal` | private | |
| `Client/Utils/Benchmarking/Benchmark.cs:65` | `Benchmark` | método | `Abort` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:76` | `Benchmark` | método | `AbortIfRunning` | public | |
| `Client/Utils/Benchmarking/Benchmark.cs:84` | `Benchmark` | método | `GetResult` | public | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:11` | `BenchmarkResult` | propriedade | `OverallTime` | public | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:12` | `BenchmarkResult` | propriedade | `Method` | public | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:13` | `BenchmarkResult` | propriedade | `StartingMemory` | public | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:14` | `BenchmarkResult` | propriedade | `EndingMemory` | public | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:16` | `BenchmarkResult` | campo | `_benchmarkTimer` | private | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:17` | `BenchmarkResult` | campo | `_elapsedMilliseconds` | private | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:19` | `BenchmarkResult` | propriedade | `MemoryAllocated` | public | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:21` | `BenchmarkResult` | construtor | `BenchmarkResult` |  | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:30` | `BenchmarkResult` | método | `GetElapsedMilliseconds` | public | |
| `Client/Utils/Benchmarking/BenchmarkResult.cs:40` | `BenchmarkResult` | método | `GetMethodName` | public | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:14` | `BenchmarkService` | propriedade | `ShowDebugMessages` | public static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:16` | `BenchmarkService` | campo | `_overallStopwatch` | private static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:17` | `BenchmarkService` | campo | `_activeBenchmarks` | private static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:18` | `BenchmarkService` | campo | `_results` | private static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:20` | `BenchmarkService` | método | `GetOverallElapsedTime` | public static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:21` | `BenchmarkService` | método | `GetCurrentlyAllocatedMemory` | public static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:23` | `BenchmarkService` | método | `IsBenchmarkRunning` | public static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:28` | `BenchmarkService` | método | `Start` | public static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:44` | `BenchmarkService` | método | `Stop` | public static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:63` | `BenchmarkService` | método | `AddNewBenchmark` | private static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:78` | `BenchmarkService` | método | `AbortAllRunningBenchmarks` | private static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:86` | `BenchmarkService` | método | `LogAllBenchmarksAndReset` | public static | |
| `Client/Utils/Benchmarking/BenchmarkService.cs:111` | `BenchmarkService` | método | `CreateBenchmarkingLogText` | private static | |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:12` | `BenchmarkingPatchGenerator` | método | `TargetMethods` | protected static | |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:28` | `BenchmarkingPatchGenerator` | método | `Prefix` | protected static | |
| `Client/Utils/Benchmarking/BenchmarkingPatchGenerator.cs:31` | `BenchmarkingPatchGenerator` | método | `Postfix` | protected static | |
| `Client/Utils/ConfigUtil.cs:20` | `ConfigUtil` | campo | `_currentConfig` | private | |
| `Client/Utils/ConfigUtil.cs:34` | `ConfigUtil` | campo | `_currentUsecChance` | private | |
| `Client/Utils/ConfigUtil.cs:48` | `ConfigUtil` | campo | `_scavRaidSettings` | private | |
| `Client/Utils/ConfigUtil.cs:62` | `ConfigUtil` | campo | `_serializerSettings` | private | |
| `Client/Utils/ConfigUtil.cs:76` | `ConfigUtil` | construtor | `ConfigUtil` |  | |
| `Client/Utils/ConfigUtil.cs:78` | `ConfigUtil` | método | `findSerializerSettings` | private | |
| `Client/Utils/ConfigUtil.cs:93` | `ConfigUtil` | método | `GetConfig` | private | |
| `Client/Utils/ConfigUtil.cs:107` | `ConfigUtil` | método | `GetUSECChance` | private | |
| `Client/Utils/ConfigUtil.cs:119` | `ConfigUtil` | método | `GetScavRaidSettings` | private | |
| `Client/Utils/ConfigUtil.cs:129` | `ConfigUtil` | método | `GetAllQuestTemplates` | public | |
| `Client/Utils/ConfigUtil.cs:139` | `ConfigUtil` | método | `GetEFTQuestSettings` | public | |
| `Client/Utils/ConfigUtil.cs:149` | `ConfigUtil` | método | `GetZoneAndItemPositions` | public | |
| `Client/Utils/ConfigUtil.cs:159` | `ConfigUtil` | método | `GetCustomQuests` | public | |
| `Client/Utils/ConfigUtil.cs:200` | `ConfigUtil` | método | `GetJson` | private | |
| `Client/Utils/ConfigUtil.cs:237` | `ConfigUtil` | método | `TryDeserializeObject` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:13` | `EftAccessToolsUtil` | campo | `triggerZoneTriggerId` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:14` | `EftAccessToolsUtil` | campo | `handlerTriggerStateTriggerId` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:15` | `EftAccessToolsUtil` | campo | `handlerEffectTriggerId` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:17` | `EftAccessToolsUtil` | campo | `handlerPlaySoundAdvancedPlayTrigger` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:19` | `EftAccessToolsUtil` | campo | `handlerTriggerStateControlledTriggerId` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:21` | `EftAccessToolsUtil` | campo | `handlerEffectEffects` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:23` | `EftAccessToolsUtil` | campo | `botsEventId` | private | |
| `Client/Utils/EftAccessToolsUtil.cs:25` | `EftAccessToolsUtil` | construtor | `EftAccessToolsUtil` |  | |
| `Client/Utils/EftAccessToolsUtil.cs:40` | `EftAccessToolsUtil` | método | `GetTriggerId` | public | |
| `Client/Utils/EftAccessToolsUtil.cs:41` | `EftAccessToolsUtil` | método | `GetTriggerId` | public | |
| `Client/Utils/EftAccessToolsUtil.cs:42` | `EftAccessToolsUtil` | método | `GetTriggerId` | public | |
| `Client/Utils/EftAccessToolsUtil.cs:44` | `EftAccessToolsUtil` | método | `GetPlayTriggerId` | public | |
| `Client/Utils/EftAccessToolsUtil.cs:46` | `EftAccessToolsUtil` | método | `GetControlledTriggerId` | public | |
| `Client/Utils/EftAccessToolsUtil.cs:48` | `EftAccessToolsUtil` | método | `GetEffects` | public | |
| `Client/Utils/EftAccessToolsUtil.cs:50` | `EftAccessToolsUtil` | método | `GetBotsEventId` | public | |
| `Client/Utils/EftAccessToolsUtil.cs:51` | `EftAccessToolsUtil` | método | `GetBotsEventId` | public | |
| `Client/Utils/LoggingUtil.cs:11` | `LoggingUtil` | campo | `MOD_RELATIVE_PATH` | public const | |
| `Client/Utils/LoggingUtil.cs:13` | `LoggingUtil` | campo | `_logger` | private | |
| `Client/Utils/LoggingUtil.cs:15` | `LoggingUtil` | campo | `_loggingPath` | private | |
| `Client/Utils/LoggingUtil.cs:29` | `LoggingUtil` | método | `GetLoggingPath` | private | |
| `Client/Utils/LoggingUtil.cs:37` | `LoggingUtil` | construtor | `LoggingUtil` |  | |
| `Client/Utils/LoggingUtil.cs:42` | `LoggingUtil` | método | `LogDebug` | public | |
| `Client/Utils/LoggingUtil.cs:52` | `LoggingUtil` | método | `LogInfo` | public | |
| `Client/Utils/LoggingUtil.cs:62` | `LoggingUtil` | método | `LogWarning` | public | |
| `Client/Utils/LoggingUtil.cs:72` | `LoggingUtil` | método | `LogError` | public | |
| `Client/Utils/LoggingUtil.cs:82` | `LoggingUtil` | método | `LogDebugToServerConsole` | public | |
| `Client/Utils/LoggingUtil.cs:88` | `LoggingUtil` | método | `LogInfoToServerConsole` | public | |
| `Client/Utils/LoggingUtil.cs:94` | `LoggingUtil` | método | `LogWarningToServerConsole` | public | |
| `Client/Utils/LoggingUtil.cs:100` | `LoggingUtil` | método | `LogErrorToServerConsole` | public | |
| `Client/Utils/LoggingUtil.cs:106` | `LoggingUtil` | método | `CreateLogFile` | public | |
| `Client/Utils/LoggingUtil.cs:127` | `LoggingUtil` | método | `AppendQuestLocationToCurrentLogFile` | public | |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:11` | `LoggingController` | propriedade | `Logger` | public static | |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:13` | `LoggingController` | método | `LogInfo` | public static | |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:18` | `LoggingController` | método | `LogWarning` | public static | |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:23` | `LoggingController` | método | `LogError` | public static | |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:13` | `ParalyzeAction` | propriedade | `baseAction` | protected | |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:15` | `ParalyzeAction` | construtor | `ParalyzeAction` |  | |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:21` | `ParalyzeAction` | método | `Start` | public override | |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:27` | `ParalyzeAction` | método | `Stop` | public override | |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:32` | `ParalyzeAction` | método | `Update` | public override | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:15` | `ParalyzeLayer` | campo | `isEnabled` | private | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:17` | `ParalyzeLayer` | construtor | `ParalyzeLayer` |  | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:25` | `ParalyzeLayer` | método | `WasBotSpawnedByGenerator` | public static | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:30` | `ParalyzeLayer` | método | `GetName` | public override | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:32` | `ParalyzeLayer` | método | `GetNextAction` | public override | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:33` | `ParalyzeLayer` | método | `IsCurrentActionEnding` | public override | |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:35` | `ParalyzeLayer` | método | `IsActive` | public override | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:19` | `QuestingBotsCustomBotGenExamplePlugin` | campo | `Enabled` | public static | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:20` | `QuestingBotsCustomBotGenExamplePlugin` | campo | `SpawnBotKey` | public static | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:21` | `QuestingBotsCustomBotGenExamplePlugin` | campo | `MaxAliveBots` | public static | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:23` | `QuestingBotsCustomBotGenExamplePlugin` | método | `Awake` | protected | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:37` | `QuestingBotsCustomBotGenExamplePlugin` | método | `addConfigOptions` | private | |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:48` | `QuestingBotsCustomBotGenExamplePlugin` | método | `enableParalysis` | private | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:14` | `TestBotGenerator` | propriedade | `DistanceToSpawnFromMainPlayer` | public static | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:15` | `TestBotGenerator` | propriedade | `BotsToCache` | public static | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:17` | `TestBotGenerator` | campo | `locationData` | private | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:18` | `TestBotGenerator` | campo | `botSpawnKeyPressed` | private | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:20` | `TestBotGenerator` | construtor | `TestBotGenerator` |  | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:22` | `TestBotGenerator` | método | `Init` | protected override | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:36` | `TestBotGenerator` | método | `setMaxAliveBots` | private | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:38` | `TestBotGenerator` | método | `Refresh` | protected override | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:51` | `TestBotGenerator` | método | `GetMaxGeneratedBots` | protected override | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:52` | `TestBotGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected override | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:54` | `TestBotGenerator` | método | `CanSpawnBots` | protected override | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:74` | `TestBotGenerator` | método | `didUserRequestABotSpawn` | private | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:84` | `TestBotGenerator` | método | `GenerateBotGroupTask` | protected override async | |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:89` | `TestBotGenerator` | método | `GetSpawnPositionsForBotGroup` | protected override | |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:16` | `BotDisposedPatch` | método | `GetTargetMethod` | protected override | |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:22` | `BotDisposedPatch` | método | `PatchPostfix` | protected static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:17` | `BotInformationLoggingComponent` | campo | `UPDATE_DELAY` | private const | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:18` | `BotInformationLoggingComponent` | campo | `NO_DECISION_TEXT` | private const | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:19` | `BotInformationLoggingComponent` | campo | `NO_ACTION_TEXT` | private const | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:21` | `BotInformationLoggingComponent` | campo | `updateTimer` | private | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:23` | `BotInformationLoggingComponent` | método | `Update` | protected | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:53` | `BotInformationLoggingComponent` | método | `logBotDecision` | private static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:64` | `BotInformationLoggingComponent` | método | `logBotQuestingActionType` | private static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:75` | `BotInformationLoggingComponent` | método | `logBotQuestName` | private static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:86` | `BotInformationLoggingComponent` | método | `logBotQuestLocation` | private static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:99` | `BotInformationLoggingComponent` | método | `logBotQuestIsEftQuest` | private static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:112` | `BotInformationLoggingComponent` | método | `logBotHasActiveJobAssignment` | private static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:119` | `BotInformationLoggingComponent` | método | `logBotHasAQuestingBoss` | private static | |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:126` | `BotInformationLoggingComponent` | método | `logBotQuestInfo` | private static | |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:16` | `BotsControllerInitPatch` | campo | `UPDATE_DELAY` | private const | |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:18` | `BotsControllerInitPatch` | método | `GetTargetMethod` | protected override | |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:24` | `BotsControllerInitPatch` | método | `PatchPostfix` | protected static | |
| `Interop/Client-InteropTest/GameStartPatch.cs:15` | `GameStartPatch` | método | `GetTargetMethod` | protected override | |
| `Interop/Client-InteropTest/GameStartPatch.cs:21` | `GameStartPatch` | método | `PatchPostfix` | protected static | |
| `Interop/Client-InteropTest/GameStartPatch.cs:38` | `GameStartPatch` | método | `checkBotGenerators` | private static async | |
| `Interop/Client-InteropTest/LoggingController.cs:11` | `LoggingController` | propriedade | `Logger` | public static | |
| `Interop/Client-InteropTest/LoggingController.cs:13` | `LoggingController` | método | `LogInfo` | public static | |
| `Interop/Client-InteropTest/LoggingController.cs:18` | `LoggingController` | método | `LogWarning` | public static | |
| `Interop/Client-InteropTest/LoggingController.cs:23` | `LoggingController` | método | `LogError` | public static | |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:14` | `QuestingBotsExternal` | método | `GetRemainingBotGenerators` | public static | |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:19` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorProgress` | public static | |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:24` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorType` | public static | |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:29` | `QuestingBotsExternal` | método | `GetCurrentDecision` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:15` | `QuestingBotsBotGeneratorStatus` | propriedade | `IsValid` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:16` | `QuestingBotsBotGeneratorStatus` | propriedade | `RemainingBotGenerators` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:17` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorProgress` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:18` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorType` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:20` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:22` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:33` | `QuestingBotsBotQuestInfo` | propriedade | `IsValid` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:34` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentDecision` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:35` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentActionType` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:36` | `QuestingBotsBotQuestInfo` | propriedade | `QuestName` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:37` | `QuestingBotsBotQuestInfo` | propriedade | `QuestLocation` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:38` | `QuestingBotsBotQuestInfo` | propriedade | `IsEftQuest` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:40` | `QuestingBotsBotQuestInfo` | propriedade | `HasAQuest` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:42` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:44` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:51` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:61` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `IsValid` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:62` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestampText` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:63` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestampText` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:64` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestName` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:65` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestObjectiveName` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:66` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestStep` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:67` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `Status` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:69` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestamp` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:70` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestamp` | public | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:72` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:74` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:88` | `QuestingBotsInterop` | campo | `_QuestingBotsLoadedChecked` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:89` | `QuestingBotsInterop` | campo | `_QuestingBotsInteropInited` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:91` | `QuestingBotsInterop` | campo | `_IsQuestingBotsLoaded` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:92` | `QuestingBotsInterop` | campo | `_QuestingBotsExternalType` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:94` | `QuestingBotsInterop` | campo | `_GetRemainingBotGeneratorsMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:95` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorProgressMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:96` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorTypeMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:97` | `QuestingBotsInterop` | campo | `_GetCurrentDecisionMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:98` | `QuestingBotsInterop` | campo | `_GetCurrentQuestActionTypeMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:99` | `QuestingBotsInterop` | campo | `_GetCurrentQuestNameMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:100` | `QuestingBotsInterop` | campo | `_GetCurrentQuestLocationMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:101` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentAnEftQuestMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:102` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentActiveMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:103` | `QuestingBotsInterop` | campo | `_HasAQuestingBossMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:104` | `QuestingBotsInterop` | campo | `_GetJobAssignmentHistoryCsvDataMethod` | private static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:109` | `QuestingBotsInterop` | método | `IsQuestingBotsLoaded` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:124` | `QuestingBotsInterop` | método | `Init` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:159` | `QuestingBotsInterop` | método | `GetBotGeneratorStatus` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:176` | `QuestingBotsInterop` | método | `GetBotQuestInfo` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:207` | `QuestingBotsInterop` | método | `GetCurrentDecision` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:219` | `QuestingBotsInterop` | método | `GetCurrentQuestActionType` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:231` | `QuestingBotsInterop` | método | `GetCurrentQuestName` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:243` | `QuestingBotsInterop` | método | `GetCurrentQuestLocation` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:255` | `QuestingBotsInterop` | método | `IsCurrentJobAssignmentAnEftQuest` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:267` | `QuestingBotsInterop` | método | `HasAnActiveJobAssignment` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:279` | `QuestingBotsInterop` | método | `HasAQuestingBoss` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:291` | `QuestingBotsInterop` | método | `GetJobAssignmentHistory` | public static | |
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs:14` | `QuestingBotsInteropTestPlugin` | método | `Awake` | protected | |
| `Server/Helpers/CloningHelpers.cs:7` | `CloningHelpers` | método | `Clone` | public static | |
| `Server/Helpers/CloningHelpers.cs:17` | `CloningHelpers` | método | `Clone` | public static | |
| `Server/Helpers/ConfigHelpers.cs:11` | `ConfigHelpers` | método | `IsDataContractType` | public static | |
| `Server/Helpers/ConfigHelpers.cs:16` | `ConfigHelpers` | campo | `_serializerSettings` | private static | |
| `Server/Helpers/ConfigHelpers.cs:31` | `ConfigHelpers` | método | `Serialize` | public static | |
| `Server/Helpers/ConfigHelpers.cs:43` | `ConfigHelpers` | método | `Deserialize` | public static | |
| `Server/Helpers/ConfigHelpers.cs:55` | `ConfigHelpers` | método | `DeserializeAndInitializeMissingFields` | public static | |
| `Server/Helpers/ConfigHelpers.cs:69` | `ConfigHelpers` | método | `BuildMapOfPresentJsonFields` | private static | |
| `Server/Helpers/ConfigHelpers.cs:92` | `ConfigHelpers` | método | `SetDefaultValuesForMissingFields` | private static | |
| `Server/Helpers/ConfigHelpers.cs:130` | `ConfigHelpers` | método | `GetDefaultValue` | private static | |
| `Server/Helpers/DatabaseHelpers.cs:11` | `DatabaseHelpers` | propriedade | `PMCRoles` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:12` | `DatabaseHelpers` | propriedade | `PMCRoleNames` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:14` | `DatabaseHelpers` | propriedade | `NormalScavRoles` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:15` | `DatabaseHelpers` | propriedade | `NormalScavRoleNames` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:17` | `DatabaseHelpers` | método | `GetAndVerifyLocation` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:28` | `DatabaseHelpers` | método | `EnumerateLocations` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:33` | `DatabaseHelpers` | método | `EnumerateLocationIDs` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:38` | `DatabaseHelpers` | método | `IsFence` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:40` | `DatabaseHelpers` | método | `NotIncludingFence` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:42` | `DatabaseHelpers` | método | `NotIncludingFence` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:47` | `DatabaseHelpers` | método | `HasOffers` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:49` | `DatabaseHelpers` | método | `WithOffers` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:51` | `DatabaseHelpers` | método | `WithOffers` | public static | |
| `Server/Helpers/DatabaseHelpers.cs:56` | `DatabaseHelpers` | método | `Contains` | public static | |
| `Server/Helpers/DebugHelpers.cs:7` | `DebugHelpers` | método | `IsReleaseBuild` | public static | |
| `Server/Helpers/DebugHelpers.cs:9` | `DebugHelpers` | método | `IsDebugConfiguration` | public static | |
| `Server/Helpers/RouterHelpers.cs:7` | `RouterHelpers` | método | `SerializeToValueTask` | public static | |
| `Server/Helpers/TypeHelpers.cs:7` | `TypeHelpers` | método | `CanArgumentsCanBeUsedToCreateType` | public static | |
| `Server/Helpers/TypeHelpers.cs:9` | `TypeHelpers` | método | `CanArgumentsCanBeUsedToCreate` | public static | |
| `Server/Helpers/TypeHelpers.cs:22` | `TypeHelpers` | método | `CanArgumentTypesCanBeUsed` | public static | |
| `Server/ModMetadata.cs:7` | `ModMetadata` | propriedade | `ModGuid` | public override | |
| `Server/ModMetadata.cs:8` | `ModMetadata` | propriedade | `Name` | public override | |
| `Server/ModMetadata.cs:9` | `ModMetadata` | propriedade | `Author` | public override | |
| `Server/ModMetadata.cs:10` | `ModMetadata` | propriedade | `Contributors` | public override | |
| `Server/ModMetadata.cs:11` | `ModMetadata` | propriedade | `Version` | public override | |
| `Server/ModMetadata.cs:12` | `ModMetadata` | propriedade | `SptVersion` | public override | |
| `Server/ModMetadata.cs:13` | `ModMetadata` | propriedade | `Incompatibilities` | public override | |
| `Server/ModMetadata.cs:14` | `ModMetadata` | propriedade | `ModDependencies` | public override | |
| `Server/ModMetadata.cs:15` | `ModMetadata` | propriedade | `Url` | public override | |
| `Server/ModMetadata.cs:16` | `ModMetadata` | propriedade | `IsBundleMod` | public override | |
| `Server/ModMetadata.cs:17` | `ModMetadata` | propriedade | `License` | public override | |
| `Server/ModMetadata.cs:19` | `ModMetadata` | campo | `RelativePathToSptInstall` | public | |
| `Server/Patches/Internal/ServiceRepository.cs:7` | `ServiceRepository` | campo | `serviceRepository` | private static | |
| `Server/Patches/Internal/ServiceRepository.cs:8` | `ServiceRepository` | campo | `serviceRepositoryLock` | private static | |
| `Server/Patches/Internal/ServiceRepository.cs:10` | `ServiceRepository` | método | `GetService` | public static | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:17` | `GenerateBotWavePatch` | campo | `_setRandomisedGameVersionAndCategoryMethod` | private static | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:31` | `GenerateBotWavePatch` | método | `GetSetRandomisedGameVersionAndCategoryMethod` | private static | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:43` | `GenerateBotWavePatch` | método | `GetTargetMethod` | protected override | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:49` | `GenerateBotWavePatch` | método | `PatchPostfix` | public static | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:65` | `GenerateBotWavePatch` | método | `ConvertAllToPScav` | private static | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:97` | `GenerateBotWavePatch` | método | `CanConvertToPScav` | private static | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:118` | `GenerateBotWavePatch` | método | `ConvertToPScav` | private static | |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:126` | `GenerateBotWavePatch` | método | `SetRandomisedGameVersionAndCategory` | private static | |
| `Server/QuestingBots_Server.cs:12` | `QuestingBots_Server` | campo | `LOAD_ORDER_OFFSET` | public const | |
| `Server/QuestingBots_Server.cs:14` | `QuestingBots_Server` | campo | `_loggingUtil` | private | |
| `Server/QuestingBots_Server.cs:15` | `QuestingBots_Server` | campo | `_configUtil` | private | |
| `Server/QuestingBots_Server.cs:16` | `QuestingBots_Server` | campo | `_modIntegrityTestingUtil` | private | |
| `Server/QuestingBots_Server.cs:18` | `QuestingBots_Server` | construtor | `QuestingBots_Server` |  | |
| `Server/QuestingBots_Server.cs:25` | `QuestingBots_Server` | método | `OnLoad` | public | |
| `Server/QuestingBots_Server.cs:32` | `QuestingBots_Server` | método | `RunModIntegrityCheck` | private | |
| `Server/Routers/ConfigRouter.cs:12` | `ConfigRouter` | campo | `_routeNames` | private static readonly | |
| `Server/Routers/ConfigRouter.cs:14` | `ConfigRouter` | construtor | `ConfigRouter` |  | |
| `Server/Routers/ConfigRouter.cs:19` | `ConfigRouter` | método | `ShouldCreateRoutes` | public override | |
| `Server/Routers/ConfigRouter.cs:21` | `ConfigRouter` | método | `HandleRoute` | public override | |
| `Server/Routers/EFTQuestSettingsRouter.cs:12` | `EFTQuestSettingsRouter` | campo | `_routeNames` | private static readonly | |
| `Server/Routers/EFTQuestSettingsRouter.cs:14` | `EFTQuestSettingsRouter` | construtor | `EFTQuestSettingsRouter` |  | |
| `Server/Routers/EFTQuestSettingsRouter.cs:19` | `EFTQuestSettingsRouter` | método | `HandleRoute` | public override | |
| `Server/Routers/Internal/AbstractDynamicRouter.cs:9` | `AbstractDynamicRouter` | construtor | `AbstractDynamicRouter` |  | |
| `Server/Routers/Internal/AbstractStaticRouter.cs:9` | `AbstractStaticRouter` | construtor | `AbstractStaticRouter` |  | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:11` | `AbstractTypedDynamicRouter` | propriedade | `Config` | protected static | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:13` | `AbstractTypedDynamicRouter` | propriedade | `Logger` | protected | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:14` | `AbstractTypedDynamicRouter` | propriedade | `JsonUtil` | protected | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:16` | `AbstractTypedDynamicRouter` | construtor | `AbstractTypedDynamicRouter` |  | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:29` | `AbstractTypedDynamicRouter` | método | `ShouldCreateRoutes` | public virtual | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:30` | `AbstractTypedDynamicRouter` | método | `ShouldHandleRoutes` | public virtual | |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:32` | `AbstractTypedDynamicRouter` | método | `HandleRoute` | public abstract | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:11` | `AbstractTypedStaticRouter` | propriedade | `Config` | protected static | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:13` | `AbstractTypedStaticRouter` | propriedade | `Logger` | protected | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:14` | `AbstractTypedStaticRouter` | propriedade | `JsonUtil` | protected | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:16` | `AbstractTypedStaticRouter` | construtor | `AbstractTypedStaticRouter` |  | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:29` | `AbstractTypedStaticRouter` | método | `ShouldCreateRoutes` | public virtual | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:30` | `AbstractTypedStaticRouter` | método | `ShouldHandleRoutes` | public virtual | |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:32` | `AbstractTypedStaticRouter` | método | `HandleRoute` | public abstract | |
| `Server/Routers/Internal/HTTPResponseRepository.cs:10` | `HTTPResponseRepository` | propriedade | `NullResponseText` | public static | |
| `Server/Routers/Internal/HTTPResponseRepository.cs:12` | `HTTPResponseRepository` | campo | `_httpResponseUtil` | private | |
| `Server/Routers/Internal/HTTPResponseRepository.cs:14` | `HTTPResponseRepository` | propriedade | `NullResponse` | public static | |
| `Server/Routers/Internal/HTTPResponseRepository.cs:16` | `HTTPResponseRepository` | construtor | `HTTPResponseRepository` |  | |
| `Server/Routers/Internal/HTTPResponseRepository.cs:23` | `HTTPResponseRepository` | método | `CreateReponses` | private | |
| `Server/Routers/Internal/IRouteHandler.cs:5` | `IRouteHandler` | método | `ShouldCreateRoutes` | public | |
| `Server/Routers/Internal/IRouteHandler.cs:6` | `IRouteHandler` | método | `ShouldHandleRoutes` | public | |
| `Server/Routers/Internal/IRouteHandler.cs:7` | `IRouteHandler` | método | `HandleRoute` | public | |
| `Server/Routers/Internal/IRouteInfo.cs:7` | `IRouteInfo` | propriedade | `Name` | public | |
| `Server/Routers/Internal/IRouteInfo.cs:8` | `IRouteInfo` | propriedade | `Handler` | public | |
| `Server/Routers/Internal/IRouteInfo.cs:9` | `IRouteInfo` | propriedade | `Path` | public | |
| `Server/Routers/Internal/IRouteInfo.cs:10` | `IRouteInfo` | propriedade | `Action` | public | |
| `Server/Routers/Internal/RequestData.cs:8` | `RequestData` | construtor | `RequestData` |  | |
| `Server/Routers/Internal/RequestData.cs:16` | `RequestData` | propriedade | `Url` | public | |
| `Server/Routers/Internal/RequestData.cs:17` | `RequestData` | propriedade | `Info` | public | |
| `Server/Routers/Internal/RequestData.cs:18` | `RequestData` | propriedade | `SessionId` | public | |
| `Server/Routers/Internal/RequestData.cs:19` | `RequestData` | propriedade | `Output` | public | |
| `Server/Routers/Internal/RouteInfo.cs:7` | `RouteInfo` | construtor | `RouteInfo` |  | |
| `Server/Routers/Internal/RouteManager.cs:8` | `RouteManager` | campo | `_allRegisteredRoutes` | private static readonly | |
| `Server/Routers/Internal/RouteManager.cs:10` | `RouteManager` | método | `RegisterRoutes` | public static | |
| `Server/Routers/Internal/RouteManager.cs:18` | `RouteManager` | método | `RegisterRoute` | public static | |
| `Server/Routers/Internal/RouteManager.cs:29` | `RouteManager` | método | `GetRoutes` | public static | |
| `Server/Routers/Internal/RouteManager.cs:43` | `RouteManager` | método | `GetRoute` | public static | |
| `Server/Routers/Internal/TypedRouteInfo.cs:11` | `TypedRouteInfo` | propriedade | `Name` | public | |
| `Server/Routers/Internal/TypedRouteInfo.cs:12` | `TypedRouteInfo` | propriedade | `Handler` | public | |
| `Server/Routers/Internal/TypedRouteInfo.cs:14` | `TypedRouteInfo` | construtor | `TypedRouteInfo` |  | |
| `Server/Routers/Internal/TypedRouteInfo.cs:20` | `TypedRouteInfo` | campo | `_path` | private | |
| `Server/Routers/Internal/TypedRouteInfo.cs:33` | `TypedRouteInfo` | campo | `_action` | private | |
| `Server/Routers/Internal/TypedRouteInfo.cs:47` | `TypedRouteInfo` | método | `CreateRouteAction` | private | |
| `Server/Routers/Internal/TypedRouteInfo.cs:69` | `TypedRouteInfo` | método | `HandleRoute` | private async | |
| `Server/Routers/Internal/TypedRouteInfo.cs:75` | `TypedRouteInfo` | método | `HandleRoute` | private | |
| `Server/Routers/QuestTemplatesRouter.cs:13` | `QuestTemplatesRouter` | campo | `_routeNames` | private static readonly | |
| `Server/Routers/QuestTemplatesRouter.cs:15` | `QuestTemplatesRouter` | campo | `_jsonUtil` | private | |
| `Server/Routers/QuestTemplatesRouter.cs:16` | `QuestTemplatesRouter` | campo | `_questHelper` | private | |
| `Server/Routers/QuestTemplatesRouter.cs:18` | `QuestTemplatesRouter` | construtor | `QuestTemplatesRouter` |  | |
| `Server/Routers/QuestTemplatesRouter.cs:24` | `QuestTemplatesRouter` | método | `HandleRoute` | public override | |
| `Server/Routers/ScavRaidSettingsRouter.cs:14` | `ScavRaidSettingsRouter` | campo | `_routeNames` | private static readonly | |
| `Server/Routers/ScavRaidSettingsRouter.cs:16` | `ScavRaidSettingsRouter` | campo | `_locationConfig` | private | |
| `Server/Routers/ScavRaidSettingsRouter.cs:18` | `ScavRaidSettingsRouter` | construtor | `ScavRaidSettingsRouter` |  | |
| `Server/Routers/ScavRaidSettingsRouter.cs:23` | `ScavRaidSettingsRouter` | método | `HandleRoute` | public override | |
| `Server/Routers/USECChanceRouter.cs:14` | `USECChanceRouter` | campo | `_routeNames` | private static readonly | |
| `Server/Routers/USECChanceRouter.cs:16` | `USECChanceRouter` | campo | `_pmcConfig` | private | |
| `Server/Routers/USECChanceRouter.cs:18` | `USECChanceRouter` | construtor | `USECChanceRouter` |  | |
| `Server/Routers/USECChanceRouter.cs:23` | `USECChanceRouter` | método | `HandleRoute` | public override | |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:12` | `ZoneAndItemPositionsRouter` | campo | `_routeNames` | private static readonly | |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:14` | `ZoneAndItemPositionsRouter` | construtor | `ZoneAndItemPositionsRouter` |  | |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:19` | `ZoneAndItemPositionsRouter` | método | `HandleRoute` | public override | |
| `Server/Services/AutoDisableSpawningSystemService.cs:13` | `AutoDisableSpawningSystemService` | campo | `SPAWNING_MOD_GUIDS` | private readonly | |
| `Server/Services/AutoDisableSpawningSystemService.cs:15` | `AutoDisableSpawningSystemService` | campo | `_logger` | private | |
| `Server/Services/AutoDisableSpawningSystemService.cs:16` | `AutoDisableSpawningSystemService` | campo | `_config` | private | |
| `Server/Services/AutoDisableSpawningSystemService.cs:17` | `AutoDisableSpawningSystemService` | campo | `_loadedMods` | private | |
| `Server/Services/AutoDisableSpawningSystemService.cs:19` | `AutoDisableSpawningSystemService` | construtor | `AutoDisableSpawningSystemService` |  | |
| `Server/Services/AutoDisableSpawningSystemService.cs:26` | `AutoDisableSpawningSystemService` | método | `OnLoadIfModIsEnabled` | protected override | |
| `Server/Services/AutoDisableSpawningSystemService.cs:36` | `AutoDisableSpawningSystemService` | método | `DisableSpawningSystemIfAnotherSpawningModIsLoaded` | private | |
| `Server/Services/Internal/AbstractService.cs:9` | `AbstractService` | propriedade | `Logger` | protected | |
| `Server/Services/Internal/AbstractService.cs:10` | `AbstractService` | propriedade | `Config` | protected | |
| `Server/Services/Internal/AbstractService.cs:12` | `AbstractService` | campo | `_modDisabledMessageLogged` | private static | |
| `Server/Services/Internal/AbstractService.cs:14` | `AbstractService` | construtor | `AbstractService` |  | |
| `Server/Services/Internal/AbstractService.cs:20` | `AbstractService` | método | `OnLoad` | public | |
| `Server/Services/Internal/AbstractService.cs:34` | `AbstractService` | método | `OnLoadIfModIsEnabled` | protected abstract | |
| `Server/Services/Internal/AbstractService.cs:36` | `AbstractService` | método | `LogModDisabledMessage` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:17` | `BotHostilityAdjustmentService` | campo | `_logger` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:18` | `BotHostilityAdjustmentService` | campo | `_config` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:19` | `BotHostilityAdjustmentService` | campo | `_databaseService` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:20` | `BotHostilityAdjustmentService` | campo | `_pmcConfig` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:22` | `BotHostilityAdjustmentService` | construtor | `BotHostilityAdjustmentService` |  | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:30` | `BotHostilityAdjustmentService` | método | `OnLoadIfModIsEnabled` | protected override | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:45` | `BotHostilityAdjustmentService` | método | `AdjustAllBotHostilityChances` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:62` | `BotHostilityAdjustmentService` | método | `AdjustAllBotHostilityChancesForLocation` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:75` | `BotHostilityAdjustmentService` | método | `AdjustPMCBotHostilityChances` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:118` | `BotHostilityAdjustmentService` | método | `AddMissingPMCRolesToChancedEnemies` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:145` | `BotHostilityAdjustmentService` | método | `AdjustSptPmcHostilityChances` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:175` | `BotHostilityAdjustmentService` | método | `AdjustScavEnemyBotTypes` | private | |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:188` | `BotHostilityAdjustmentService` | método | `AdjustScavEnemyBotType` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:19` | `InitSpawningSystemService` | campo | `_logger` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:20` | `InitSpawningSystemService` | campo | `_config` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:21` | `InitSpawningSystemService` | campo | `_pmcConfig` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:22` | `InitSpawningSystemService` | campo | `_botConfig` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:23` | `InitSpawningSystemService` | campo | `_locationConfig` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:24` | `InitSpawningSystemService` | campo | `_databaseService` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:26` | `InitSpawningSystemService` | construtor | `InitSpawningSystemService` |  | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:36` | `InitSpawningSystemService` | método | `OnLoadIfModIsEnabled` | protected override | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:53` | `InitSpawningSystemService` | método | `EnablePlayerScavGeneration` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:67` | `InitSpawningSystemService` | método | `ShouldDisablePlayerScavConversionChance` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:82` | `InitSpawningSystemService` | método | `DisableRogueSpawningDelayOnLighthouse` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:96` | `InitSpawningSystemService` | método | `RemovePvEPMCWaves` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:110` | `InitSpawningSystemService` | método | `RemovePvEPMCWavesFromLocation` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:129` | `InitSpawningSystemService` | método | `RemoveCustomBotWaves` | private | |
| `Server/Services/Spawning/InitSpawningSystemService.cs:149` | `InitSpawningSystemService` | método | `UseEFTBotCaps` | private | |
| `Server/Services/TranslationService.cs:13` | `TranslationService` | campo | `_serverLocalisationService` | private | |
| `Server/Services/TranslationService.cs:15` | `TranslationService` | campo | `_cachedTranslations` | private | |
| `Server/Services/TranslationService.cs:17` | `TranslationService` | construtor | `TranslationService` |  | |
| `Server/Services/TranslationService.cs:22` | `TranslationService` | método | `OnLoadIfModIsEnabled` | protected override | |
| `Server/Services/TranslationService.cs:27` | `TranslationService` | método | `GetLocalisedValue` | public virtual | |
| `Server/Services/TranslationService.cs:40` | `TranslationService` | método | `GetLocalisedTraderName` | public | |
| `Server/Services/TranslationService.cs:41` | `TranslationService` | método | `GetLocalisedItemName` | public | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:13` | `UpdatePMCAndPScavBrainTypesService` | campo | `_pmcConfig` | private | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:14` | `UpdatePMCAndPScavBrainTypesService` | campo | `_botConfig` | private | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:16` | `UpdatePMCAndPScavBrainTypesService` | construtor | `UpdatePMCAndPScavBrainTypesService` |  | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:22` | `UpdatePMCAndPScavBrainTypesService` | método | `OnLoadIfModIsEnabled` | protected override | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:30` | `UpdatePMCAndPScavBrainTypesService` | método | `UpdatePlayerScavBrainConversionChances` | private | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:59` | `UpdatePMCAndPScavBrainTypesService` | método | `RemoveBlacklistedPMCBrains` | private | |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:76` | `UpdatePMCAndPScavBrainTypesService` | método | `RemoveBlacklistedPlayerScavBrains` | private | |
| `Server/Utils/ConfigUtil.cs:12` | `ConfigUtil` | campo | `FILENAME_CONFIG` | private const | |
| `Server/Utils/ConfigUtil.cs:13` | `ConfigUtil` | campo | `FILENAME_EFT_QUEST_SETTINGS` | private const | |
| `Server/Utils/ConfigUtil.cs:14` | `ConfigUtil` | campo | `FILENAME_ZONE_AND_ITEM_QUEST_POSITIONS` | private const | |
| `Server/Utils/ConfigUtil.cs:16` | `ConfigUtil` | propriedade | `ConfigFileDirectory` | protected virtual | |
| `Server/Utils/ConfigUtil.cs:18` | `ConfigUtil` | campo | `_modHelper` | private | |
| `Server/Utils/ConfigUtil.cs:20` | `ConfigUtil` | campo | `_serverModDirectory` | private | |
| `Server/Utils/ConfigUtil.cs:34` | `ConfigUtil` | campo | `_currentConfig` | private | |
| `Server/Utils/ConfigUtil.cs:48` | `ConfigUtil` | campo | `_eftQuestSettings` | private | |
| `Server/Utils/ConfigUtil.cs:62` | `ConfigUtil` | campo | `_zoneAndItemQuestPositions` | private | |
| `Server/Utils/ConfigUtil.cs:76` | `ConfigUtil` | construtor | `ConfigUtil` |  | |
| `Server/Utils/ConfigUtil.cs:81` | `ConfigUtil` | método | `GetServerModDirectory` | private | |
| `Server/Utils/ConfigUtil.cs:86` | `ConfigUtil` | método | `GetObject` | private | |
| `Server/Utils/Internal/ObjectCache.cs:5` | `ObjectCache` | campo | `cachedValue` | private | |
| `Server/Utils/Internal/ObjectCache.cs:7` | `ObjectCache` | construtor | `ObjectCache` |  | |
| `Server/Utils/Internal/ObjectCache.cs:9` | `ObjectCache` | construtor | `ObjectCache` |  | |
| `Server/Utils/Internal/ObjectCache.cs:14` | `ObjectCache` | método | `CacheValue` | public | |
| `Server/Utils/Internal/ObjectCache.cs:19` | `ObjectCache` | método | `CacheValueAndThrowIfNull` | public | |
| `Server/Utils/Internal/ObjectCache.cs:29` | `ObjectCache` | método | `GetValue` | public | |
| `Server/Utils/Internal/ObjectCache.cs:34` | `ObjectCache` | método | `GetValueAndThrowIfNull` | public | |
| `Server/Utils/Internal/ObjectCache.cs:45` | `ObjectCache` | método | `Clone` | private | |
| `Server/Utils/LoggingUtil.cs:10` | `LoggingUtil` | método | `Debug` | public | |
| `Server/Utils/LoggingUtil.cs:20` | `LoggingUtil` | método | `Info` | public | |
| `Server/Utils/LoggingUtil.cs:25` | `LoggingUtil` | método | `Warning` | public | |
| `Server/Utils/LoggingUtil.cs:30` | `LoggingUtil` | método | `Error` | public | |
| `Server/Utils/LoggingUtil.cs:35` | `LoggingUtil` | método | `GetLogPrefix` | private | |
| `Server/Utils/ModIntegrityTestingUtil.cs:10` | `ModIntegrityTestingUtil` | campo | `tests` | private readonly | |
| `Server/Utils/ModIntegrityTestingUtil.cs:11` | `ModIntegrityTestingUtil` | campo | `_loggingUtil` | private | |
| `Server/Utils/ModIntegrityTestingUtil.cs:13` | `ModIntegrityTestingUtil` | propriedade | `AllTestsPassed` | public | |
| `Server/Utils/ModIntegrityTestingUtil.cs:14` | `ModIntegrityTestingUtil` | propriedade | `AnyTestFailed` | public | |
| `Server/Utils/ModIntegrityTestingUtil.cs:16` | `ModIntegrityTestingUtil` | construtor | `ModIntegrityTestingUtil` |  | |
| `Server/Utils/ModIntegrityTestingUtil.cs:21` | `ModIntegrityTestingUtil` | método | `AddTest` | public | |
| `Server/Utils/ModIntegrityTestingUtil.cs:27` | `ModIntegrityTestingUtil` | método | `CreateTestInstance` | private | |
| `Server/Utils/ModIntegrityTestingUtil.cs:43` | `ModIntegrityTestingUtil` | método | `AddTest` | public | |
| `Server/Utils/ModIntegrityTestingUtil.cs:54` | `ModIntegrityTestingUtil` | método | `RunAllTests` | public | |
| `Server/Utils/ModIntegrityTestingUtil.cs:67` | `ModIntegrityTestingUtil` | método | `RunAllTestsAndVerifyAllPassed` | public | |
| `Server/Utils/ModIntegrityTestingUtil.cs:73` | `ModIntegrityTestingUtil` | método | `LogAllFailureMessages` | public | |
| `Server/Utils/ModIntegrityTestingUtil.cs:81` | `ModIntegrityTestingUtil` | método | `GetAllFailureMessages` | public | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:7` | `ArrayIsValidTest` | propriedade | `Result` | public | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:8` | `ArrayIsValidTest` | propriedade | `FailureMessage` | public | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:10` | `ArrayIsValidTest` | campo | `_array` | private | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:11` | `ArrayIsValidTest` | campo | `_leftColumnMustBeInts` | private | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:13` | `ArrayIsValidTest` | construtor | `ArrayIsValidTest` |  | |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:19` | `ArrayIsValidTest` | método | `Run` | public | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:7` | `ClientLibraryExistsTest` | campo | `RELATIVE_PATH_TO_CLIENT_MOD` | private const | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:9` | `ClientLibraryExistsTest` | propriedade | `Result` | public | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:10` | `ClientLibraryExistsTest` | propriedade | `FailureMessage` | public | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:12` | `ClientLibraryExistsTest` | campo | `_configUtil` | private | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:14` | `ClientLibraryExistsTest` | construtor | `ClientLibraryExistsTest` |  | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:19` | `ClientLibraryExistsTest` | método | `Run` | public | |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:32` | `ClientLibraryExistsTest` | método | `CheckIfClientModFileExists` | private | |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:5` | `IModIntegrityTest` | propriedade | `Result` | public | |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:6` | `IModIntegrityTest` | propriedade | `FailureMessage` | public | |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:7` | `IModIntegrityTest` | método | `Run` | public | |
| `Server/Utils/ProfileUtil.cs:14` | `ProfileUtil` | campo | `_databaseService` | private | |
| `Server/Utils/ProfileUtil.cs:15` | `ProfileUtil` | campo | `_profileHelper` | private | |
| `Server/Utils/ProfileUtil.cs:16` | `ProfileUtil` | campo | `_timeUtil` | private | |
| `Server/Utils/ProfileUtil.cs:17` | `ProfileUtil` | campo | `_fenceService` | private | |
| `Server/Utils/ProfileUtil.cs:19` | `ProfileUtil` | construtor | `ProfileUtil` |  | |
| `Server/Utils/ProfileUtil.cs:27` | `ProfileUtil` | método | `GetPmcProfile` | public | |
| `Server/Utils/ProfileUtil.cs:28` | `ProfileUtil` | método | `GetScavProfile` | public | |
| `Server/Utils/ProfileUtil.cs:30` | `ProfileUtil` | método | `GetBaseScavCooldownTime` | public | |
| `Server/Utils/ProfileUtil.cs:31` | `ProfileUtil` | método | `GetMaxScavCooldownTime` | public | |
| `Server/Utils/ProfileUtil.cs:33` | `ProfileUtil` | método | `GetTotalScavCooldownTimeModifier` | public | |
| `Server/Utils/ProfileUtil.cs:54` | `ProfileUtil` | método | `GetScavCooldownTimeRemaining` | public | |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:15` | `AdjustPScavChanceConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:18` | `AdjustPScavChanceConfig` | propriedade | `ChanceVsTimeRemainingFraction` | public | |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:20` | `AdjustPScavChanceConfig` | construtor | `AdjustPScavChanceConfig` |  | |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:14` | `BotCapAdjustmentsConfig` | propriedade | `UseEFTBotCaps` | public | |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:17` | `BotCapAdjustmentsConfig` | propriedade | `OnlyDecreaseBotCaps` | public | |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:20` | `BotCapAdjustmentsConfig` | propriedade | `MapSpecificAdjustments` | public | |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:22` | `BotCapAdjustmentsConfig` | construtor | `BotCapAdjustmentsConfig` |  | |
| `Shared/Configuration/BotPathingConfig.cs:14` | `BotPathingConfig` | propriedade | `MaxStartPositionDiscrepancy` | public | |
| `Shared/Configuration/BotPathingConfig.cs:17` | `BotPathingConfig` | propriedade | `IncompletePathRetryInterval` | public | |
| `Shared/Configuration/BotPathingConfig.cs:20` | `BotPathingConfig` | propriedade | `DisableEFTLocalAvoidance` | public | |
| `Shared/Configuration/BotPathingConfig.cs:22` | `BotPathingConfig` | construtor | `BotPathingConfig` |  | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:14` | `BotQuestingRequirementsConfig` | propriedade | `ExcludeBotsByLevel` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:17` | `BotQuestingRequirementsConfig` | propriedade | `RepeatQuestDelay` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:20` | `BotQuestingRequirementsConfig` | propriedade | `MaxTimePerQuest` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:23` | `BotQuestingRequirementsConfig` | propriedade | `MinHydration` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:26` | `BotQuestingRequirementsConfig` | propriedade | `MinEnergy` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:29` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthHead` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:32` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthChest` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:35` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthStomach` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:38` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthLegs` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:41` | `BotQuestingRequirementsConfig` | propriedade | `MaxOverweightPercentage` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:44` | `BotQuestingRequirementsConfig` | propriedade | `SearchTimeAfterCombat` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:47` | `BotQuestingRequirementsConfig` | propriedade | `HearingSensor` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:50` | `BotQuestingRequirementsConfig` | propriedade | `BreakForLooting` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:53` | `BotQuestingRequirementsConfig` | propriedade | `MaxFollowerDistance` | public | |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:55` | `BotQuestingRequirementsConfig` | construtor | `BotQuestingRequirementsConfig` |  | |
| `Shared/Configuration/BotQuestsConfig.cs:14` | `BotQuestsConfig` | propriedade | `DistanceRandomness` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:17` | `BotQuestsConfig` | propriedade | `DesirabilityRandomness` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:20` | `BotQuestsConfig` | propriedade | `DistanceWeighting` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:23` | `BotQuestsConfig` | propriedade | `DesirabilityWeighting` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:26` | `BotQuestsConfig` | propriedade | `DesirabilityCampingMultiplier` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:29` | `BotQuestsConfig` | propriedade | `DesirabilitySnipingMultiplier` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:32` | `BotQuestsConfig` | propriedade | `DesirabilityActiveQuestMultiplier` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:35` | `BotQuestsConfig` | propriedade | `ExfilDirectionWeighting` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:38` | `BotQuestsConfig` | propriedade | `ExfilDirectionMaxAngle` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:41` | `BotQuestsConfig` | propriedade | `ExfilReachedMinFraction` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:44` | `BotQuestsConfig` | propriedade | `BlacklistedBossHunterBosses` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:47` | `BotQuestsConfig` | propriedade | `AirdropBotInterestTime` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:50` | `BotQuestsConfig` | propriedade | `EliminationQuestSearchTime` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:53` | `BotQuestsConfig` | propriedade | `EFTQuests` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:56` | `BotQuestsConfig` | propriedade | `LightkeeperIslandQuests` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:59` | `BotQuestsConfig` | propriedade | `LabyrinthQuests` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:62` | `BotQuestsConfig` | propriedade | `SpawnRush` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:65` | `BotQuestsConfig` | propriedade | `SpawnPointWander` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:68` | `BotQuestsConfig` | propriedade | `BossHunter` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:71` | `BotQuestsConfig` | propriedade | `AirdropChaser` | public | |
| `Shared/Configuration/BotQuestsConfig.cs:73` | `BotQuestsConfig` | construtor | `BotQuestsConfig` |  | |
| `Shared/Configuration/BotSearchDistanceConfig.cs:14` | `BotSearchDistanceConfig` | propriedade | `OjectiveReachedIdeal` | public | |
| `Shared/Configuration/BotSearchDistanceConfig.cs:17` | `BotSearchDistanceConfig` | propriedade | `ObjectiveReachedNavMeshPathError` | public | |
| `Shared/Configuration/BotSearchDistanceConfig.cs:20` | `BotSearchDistanceConfig` | propriedade | `MaxNavMeshPathError` | public | |
| `Shared/Configuration/BotSearchDistanceConfig.cs:22` | `BotSearchDistanceConfig` | construtor | `BotSearchDistanceConfig` |  | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:14` | `BotSpawnTypeConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:17` | `BotSpawnTypeConfig` | propriedade | `DisabledMaps` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:20` | `BotSpawnTypeConfig` | propriedade | `MinRaidTimeRemaining` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:23` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersInitial` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:26` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersInitialLabyrinth` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:29` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersDuringRaid` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:32` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersDuringRaidFactory` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:35` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersDuringRaidLabyrinth` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:38` | `BotSpawnTypeConfig` | propriedade | `FractionOfMaxPlayers` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:41` | `BotSpawnTypeConfig` | propriedade | `TimeRandomness` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:44` | `BotSpawnTypeConfig` | propriedade | `FractionOfMaxPlayersVsRaidET` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:47` | `BotSpawnTypeConfig` | propriedade | `BotsPerGroupDistribution` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:50` | `BotSpawnTypeConfig` | propriedade | `BotDifficultyAsOnline` | public | |
| `Shared/Configuration/BotSpawnTypeConfig.cs:52` | `BotSpawnTypeConfig` | construtor | `BotSpawnTypeConfig` |  | |
| `Shared/Configuration/BotSpawnsConfig.cs:14` | `BotSpawnsConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:17` | `BotSpawnsConfig` | propriedade | `BlacklistedPMCBotBrains` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:20` | `BotSpawnsConfig` | propriedade | `PlayerScavBrainConversionChancesOverrides` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:23` | `BotSpawnsConfig` | propriedade | `SpawnRetryTime` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:26` | `BotSpawnsConfig` | propriedade | `DelayGameStartUntilBotGenFinishes` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:29` | `BotSpawnsConfig` | propriedade | `SpawnInitialBossesFirst` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:32` | `BotSpawnsConfig` | propriedade | `EftNewSpawnSystemAdjustments` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:35` | `BotSpawnsConfig` | propriedade | `BotCapAdjustments` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:38` | `BotSpawnsConfig` | propriedade | `LimitInitialBossSpawns` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:41` | `BotSpawnsConfig` | propriedade | `MaxAliveBots` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:44` | `BotSpawnsConfig` | propriedade | `PMCHostilityAdjustments` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:47` | `BotSpawnsConfig` | propriedade | `PMCs` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:50` | `BotSpawnsConfig` | propriedade | `PScavs` | public | |
| `Shared/Configuration/BotSpawnsConfig.cs:52` | `BotSpawnsConfig` | construtor | `BotSpawnsConfig` |  | |
| `Shared/Configuration/BotTypeConfig.cs:14` | `BotTypeConfig` | propriedade | `Scav` | public | |
| `Shared/Configuration/BotTypeConfig.cs:17` | `BotTypeConfig` | propriedade | `PScav` | public | |
| `Shared/Configuration/BotTypeConfig.cs:20` | `BotTypeConfig` | propriedade | `PMC` | public | |
| `Shared/Configuration/BotTypeConfig.cs:23` | `BotTypeConfig` | propriedade | `Boss` | public | |
| `Shared/Configuration/BotTypeConfig.cs:25` | `BotTypeConfig` | construtor | `BotTypeConfig` |  | |
| `Shared/Configuration/BotTypeValueConfig.cs:14` | `BotTypeValueConfig` | propriedade | `Scav` | public | |
| `Shared/Configuration/BotTypeValueConfig.cs:17` | `BotTypeValueConfig` | propriedade | `PScav` | public | |
| `Shared/Configuration/BotTypeValueConfig.cs:20` | `BotTypeValueConfig` | propriedade | `PMC` | public | |
| `Shared/Configuration/BotTypeValueConfig.cs:23` | `BotTypeValueConfig` | propriedade | `Boss` | public | |
| `Shared/Configuration/BotTypeValueConfig.cs:25` | `BotTypeValueConfig` | construtor | `BotTypeValueConfig` |  | |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:14` | `BrainLayerPrioritiesConfig` | propriedade | `Questing` | public | |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:17` | `BrainLayerPrioritiesConfig` | propriedade | `Following` | public | |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:20` | `BrainLayerPrioritiesConfig` | propriedade | `Regrouping` | public | |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:23` | `BrainLayerPrioritiesConfig` | propriedade | `Sleeping` | public | |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:25` | `BrainLayerPrioritiesConfig` | construtor | `BrainLayerPrioritiesConfig` |  | |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:14` | `BrainLayerPrioritiesOptionsConfig` | propriedade | `WithSAIN` | public | |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:17` | `BrainLayerPrioritiesOptionsConfig` | propriedade | `WithoutSAIN` | public | |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:19` | `BrainLayerPrioritiesOptionsConfig` | construtor | `BrainLayerPrioritiesOptionsConfig` |  | |
| `Shared/Configuration/BreakForLootingConfig.cs:14` | `BreakForLootingConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/BreakForLootingConfig.cs:17` | `BreakForLootingConfig` | propriedade | `MinTimeBetweenLootingChecks` | public | |
| `Shared/Configuration/BreakForLootingConfig.cs:20` | `BreakForLootingConfig` | propriedade | `MinTimeBetweenFollowerLootingChecks` | public | |
| `Shared/Configuration/BreakForLootingConfig.cs:23` | `BreakForLootingConfig` | propriedade | `MinTimeBetweenLootingEvents` | public | |
| `Shared/Configuration/BreakForLootingConfig.cs:26` | `BreakForLootingConfig` | propriedade | `MaxTimeToStartLooting` | public | |
| `Shared/Configuration/BreakForLootingConfig.cs:29` | `BreakForLootingConfig` | propriedade | `MaxLootScanTime` | public | |
| `Shared/Configuration/BreakForLootingConfig.cs:32` | `BreakForLootingConfig` | propriedade | `MaxDistanceFromBoss` | public | |
| `Shared/Configuration/BreakForLootingConfig.cs:34` | `BreakForLootingConfig` | construtor | `BreakForLootingConfig` |  | |
| `Shared/Configuration/DebugConfig.cs:14` | `DebugConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/DebugConfig.cs:17` | `DebugConfig` | propriedade | `AlwaysSpawnPMCs` | public | |
| `Shared/Configuration/DebugConfig.cs:20` | `DebugConfig` | propriedade | `AlwaysSpawnPScavs` | public | |
| `Shared/Configuration/DebugConfig.cs:23` | `DebugConfig` | propriedade | `ShowZoneOutlines` | public | |
| `Shared/Configuration/DebugConfig.cs:26` | `DebugConfig` | propriedade | `ShowFailedPaths` | public | |
| `Shared/Configuration/DebugConfig.cs:29` | `DebugConfig` | propriedade | `ShowDoorInteractionTestPoints` | public | |
| `Shared/Configuration/DebugConfig.cs:32` | `DebugConfig` | propriedade | `AllowZeroDistanceSleeping` | public | |
| `Shared/Configuration/DebugConfig.cs:34` | `DebugConfig` | construtor | `DebugConfig` |  | |
| `Shared/Configuration/DistanceAngleConfig.cs:14` | `DistanceAngleConfig` | propriedade | `Distance` | public | |
| `Shared/Configuration/DistanceAngleConfig.cs:17` | `DistanceAngleConfig` | propriedade | `Angle` | public | |
| `Shared/Configuration/DistanceAngleConfig.cs:19` | `DistanceAngleConfig` | construtor | `DistanceAngleConfig` |  | |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:14` | `EftNewSpawnSystemAdjustmentsConfig` | propriedade | `NonWaveRetryDelayAfterBlocked` | public | |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:17` | `EftNewSpawnSystemAdjustmentsConfig` | propriedade | `ScavSpawnRateTimeWindow` | public | |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:19` | `EftNewSpawnSystemAdjustmentsConfig` | construtor | `EftNewSpawnSystemAdjustmentsConfig` |  | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:14` | `ExtractionRequirementsConfig` | propriedade | `UseSAINForExtracting` | public | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:17` | `ExtractionRequirementsConfig` | propriedade | `MinAliveTime` | public | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:20` | `ExtractionRequirementsConfig` | propriedade | `MustExtractTimeRemaining` | public | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:23` | `ExtractionRequirementsConfig` | propriedade | `TotalQuests` | public | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:26` | `ExtractionRequirementsConfig` | propriedade | `EFTQuests` | public | |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:28` | `ExtractionRequirementsConfig` | construtor | `ExtractionRequirementsConfig` |  | |
| `Shared/Configuration/HearingSensorConfig.cs:14` | `HearingSensorConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:17` | `HearingSensorConfig` | propriedade | `MinCorrectedSoundPower` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:20` | `HearingSensorConfig` | propriedade | `MaxDistanceFootsteps` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:23` | `HearingSensorConfig` | propriedade | `MaxDistanceGunfire` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:26` | `HearingSensorConfig` | propriedade | `MaxDistanceGunfireSuppressed` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:29` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierFootsteps` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:32` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierHeadset` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:35` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierHelmetLowDeaf` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:38` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierHelmetHighDeaf` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:41` | `HearingSensorConfig` | propriedade | `SuspiciousTime` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:44` | `HearingSensorConfig` | propriedade | `MaxSuspiciousTime` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:47` | `HearingSensorConfig` | propriedade | `SuspicionCooldownTime` | public | |
| `Shared/Configuration/HearingSensorConfig.cs:49` | `HearingSensorConfig` | construtor | `HearingSensorConfig` |  | |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:12` | `LabyrinthQuestsConfig` | propriedade | `MaxColliderMagnitudeToBlockNavmesh` | public | |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:15` | `LabyrinthQuestsConfig` | propriedade | `PMCBotsTriggerAlarms` | public | |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:18` | `LabyrinthQuestsConfig` | propriedade | `BlockNavmeshForStartingChamberTraps` | public | |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:21` | `LabyrinthQuestsConfig` | propriedade | `BlockNavmeshForIntoxicationTraps` | public | |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:23` | `LabyrinthQuestsConfig` | construtor | `LabyrinthQuestsConfig` |  | |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs:14` | `LightkeeperIslandQuestsConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs:16` | `LightkeeperIslandQuestsConfig` | construtor | `LightkeeperIslandQuestsConfig` |  | |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:14` | `LimitInitialBossSpawnsConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:17` | `LimitInitialBossSpawnsConfig` | propriedade | `DisableRogueDelay` | public | |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:20` | `LimitInitialBossSpawnsConfig` | propriedade | `MaxInitialBosses` | public | |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:23` | `LimitInitialBossSpawnsConfig` | propriedade | `MaxInitialRogues` | public | |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:25` | `LimitInitialBossSpawnsConfig` | construtor | `LimitInitialBossSpawnsConfig` |  | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:14` | `MaxFollowerDistanceConfig` | propriedade | `MaxWaitTime` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:17` | `MaxFollowerDistanceConfig` | propriedade | `MinRegroupTime` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:20` | `MaxFollowerDistanceConfig` | propriedade | `RegroupPauseTime` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:23` | `MaxFollowerDistanceConfig` | propriedade | `TargetPositionVariationAllowed` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:26` | `MaxFollowerDistanceConfig` | propriedade | `TargetRangeQuesting` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:29` | `MaxFollowerDistanceConfig` | propriedade | `TargetRangeCombat` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:32` | `MaxFollowerDistanceConfig` | propriedade | `Nearest` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:35` | `MaxFollowerDistanceConfig` | propriedade | `Furthest` | public | |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:37` | `MaxFollowerDistanceConfig` | construtor | `MaxFollowerDistanceConfig` |  | |
| `Shared/Configuration/MinMaxConfig.cs:14` | `MinMaxConfig` | propriedade | `Min` | public | |
| `Shared/Configuration/MinMaxConfig.cs:17` | `MinMaxConfig` | propriedade | `Max` | public | |
| `Shared/Configuration/MinMaxConfig.cs:19` | `MinMaxConfig` | construtor | `MinMaxConfig` |  | |
| `Shared/Configuration/MinMaxConfig.cs:24` | `MinMaxConfig` | construtor | `MinMaxConfig` |  | |
| `Shared/Configuration/ModConfig.cs:14` | `ModConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/ModConfig.cs:17` | `ModConfig` | propriedade | `Debug` | public | |
| `Shared/Configuration/ModConfig.cs:20` | `ModConfig` | propriedade | `MaxCalcTimePerFrame` | public | |
| `Shared/Configuration/ModConfig.cs:23` | `ModConfig` | propriedade | `ChanceOfBeingHostileTowardBosses` | public | |
| `Shared/Configuration/ModConfig.cs:26` | `ModConfig` | propriedade | `Questing` | public | |
| `Shared/Configuration/ModConfig.cs:29` | `ModConfig` | propriedade | `BotSpawns` | public | |
| `Shared/Configuration/ModConfig.cs:32` | `ModConfig` | propriedade | `AdjustPScavChance` | public | |
| `Shared/Configuration/ModConfig.cs:34` | `ModConfig` | construtor | `ModConfig` |  | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:14` | `PMCHostilityAdjustmentsConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:17` | `PMCHostilityAdjustmentsConfig` | propriedade | `PMCsAlwaysHostileAgainstPMCs` | public | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:20` | `PMCHostilityAdjustmentsConfig` | propriedade | `PMCsAlwaysHostileAgainstScavs` | public | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:23` | `PMCHostilityAdjustmentsConfig` | propriedade | `GlobalScavEnemyChance` | public | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:26` | `PMCHostilityAdjustmentsConfig` | propriedade | `PMCEnemyRoles` | public | |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:28` | `PMCHostilityAdjustmentsConfig` | construtor | `PMCHostilityAdjustmentsConfig` |  | |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:12` | `PlayerScavBrainConversionChancesOverridesConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:15` | `PlayerScavBrainConversionChancesOverridesConfig` | propriedade | `Chances` | public | |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:17` | `PlayerScavBrainConversionChancesOverridesConfig` | construtor | `PlayerScavBrainConversionChancesOverridesConfig` |  | |
| `Shared/Configuration/QuestGenerationConfig.cs:14` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceItem` | public | |
| `Shared/Configuration/QuestGenerationConfig.cs:17` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceZone` | public | |
| `Shared/Configuration/QuestGenerationConfig.cs:20` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceSpawn` | public | |
| `Shared/Configuration/QuestGenerationConfig.cs:23` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceDoors` | public | |
| `Shared/Configuration/QuestGenerationConfig.cs:25` | `QuestGenerationConfig` | construtor | `QuestGenerationConfig` |  | |
| `Shared/Configuration/QuestSettingsConfig.cs:14` | `QuestSettingsConfig` | propriedade | `Desirability` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:17` | `QuestSettingsConfig` | propriedade | `PMCsOnly` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:20` | `QuestSettingsConfig` | propriedade | `MaxBotsPerQuest` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:23` | `QuestSettingsConfig` | propriedade | `MinDistance` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:26` | `QuestSettingsConfig` | propriedade | `MaxDistance` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:29` | `QuestSettingsConfig` | propriedade | `MaxRaidET` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:32` | `QuestSettingsConfig` | propriedade | `ChanceOfHavingKeys` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:35` | `QuestSettingsConfig` | propriedade | `MatchLootingBehaviorDistance` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:38` | `QuestSettingsConfig` | propriedade | `MinLevel` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:41` | `QuestSettingsConfig` | propriedade | `MaxLevel` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:44` | `QuestSettingsConfig` | propriedade | `LevelRange` | public | |
| `Shared/Configuration/QuestSettingsConfig.cs:46` | `QuestSettingsConfig` | construtor | `QuestSettingsConfig` |  | |
| `Shared/Configuration/QuestingConfig.cs:14` | `QuestingConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/QuestingConfig.cs:17` | `QuestingConfig` | propriedade | `BotPathingUpdateInterval` | public | |
| `Shared/Configuration/QuestingConfig.cs:20` | `QuestingConfig` | propriedade | `BrainLayerPriorities` | public | |
| `Shared/Configuration/QuestingConfig.cs:23` | `QuestingConfig` | propriedade | `QuestSelectionTimeout` | public | |
| `Shared/Configuration/QuestingConfig.cs:26` | `QuestingConfig` | propriedade | `BTRRunDistance` | public | |
| `Shared/Configuration/QuestingConfig.cs:29` | `QuestingConfig` | propriedade | `AllowedBotTypesForQuesting` | public | |
| `Shared/Configuration/QuestingConfig.cs:32` | `QuestingConfig` | propriedade | `StuckBotDetection` | public | |
| `Shared/Configuration/QuestingConfig.cs:35` | `QuestingConfig` | propriedade | `UnlockingDoors` | public | |
| `Shared/Configuration/QuestingConfig.cs:38` | `QuestingConfig` | propriedade | `MinTimeBetweenSwitchingObjectives` | public | |
| `Shared/Configuration/QuestingConfig.cs:41` | `QuestingConfig` | propriedade | `DefaultWaitTimeAfterObjectiveCompletion` | public | |
| `Shared/Configuration/QuestingConfig.cs:44` | `QuestingConfig` | propriedade | `UpdateBotZoneAfterStopping` | public | |
| `Shared/Configuration/QuestingConfig.cs:47` | `QuestingConfig` | propriedade | `WaitTimeBeforePlanting` | public | |
| `Shared/Configuration/QuestingConfig.cs:50` | `QuestingConfig` | propriedade | `QuestGeneration` | public | |
| `Shared/Configuration/QuestingConfig.cs:53` | `QuestingConfig` | propriedade | `BotSearchDistances` | public | |
| `Shared/Configuration/QuestingConfig.cs:56` | `QuestingConfig` | propriedade | `BotPathing` | public | |
| `Shared/Configuration/QuestingConfig.cs:59` | `QuestingConfig` | propriedade | `BotQuestingRequirements` | public | |
| `Shared/Configuration/QuestingConfig.cs:62` | `QuestingConfig` | propriedade | `ExtractionRequirements` | public | |
| `Shared/Configuration/QuestingConfig.cs:65` | `QuestingConfig` | propriedade | `SprintingLimitations` | public | |
| `Shared/Configuration/QuestingConfig.cs:68` | `QuestingConfig` | propriedade | `BotQuests` | public | |
| `Shared/Configuration/QuestingConfig.cs:70` | `QuestingConfig` | construtor | `QuestingConfig` |  | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:14` | `ScavRaidSettingsConfig` | propriedade | `ReduceLootByPercent` | public | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:17` | `ScavRaidSettingsConfig` | propriedade | `MinDynamicLootPercent` | public | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:20` | `ScavRaidSettingsConfig` | propriedade | `MinStaticLootPercent` | public | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:23` | `ScavRaidSettingsConfig` | propriedade | `ReducedChancePercent` | public | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:26` | `ScavRaidSettingsConfig` | propriedade | `ReductionPercentWeights` | public | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:29` | `ScavRaidSettingsConfig` | propriedade | `AdjustWaves` | public | |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:31` | `ScavRaidSettingsConfig` | construtor | `ScavRaidSettingsConfig` |  | |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:14` | `SearchTimeAfterCombatConfig` | propriedade | `PrioritizedSAIN` | public | |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:17` | `SearchTimeAfterCombatConfig` | propriedade | `PrioritizedQuesting` | public | |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:19` | `SearchTimeAfterCombatConfig` | construtor | `SearchTimeAfterCombatConfig` |  | |
| `Shared/Configuration/ServerResponses/ServerErrorResponse.cs:9` | `ServerErrorResponse` | construtor | `ServerErrorResponse` |  | |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:15` | `ServerResponse` | propriedade | `StatusCode` | public | |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:18` | `ServerResponse` | propriedade | `ErrorMessage` | public | |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:21` | `ServerResponse` | propriedade | `Data` | public | |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:23` | `ServerResponse` | construtor | `ServerResponse` |  | |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:28` | `ServerResponse` | construtor | `ServerResponse` |  | |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:9` | `TypedServerResponse` | campo | `type` | private | |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:11` | `TypedServerResponse` | construtor | `TypedServerResponse` |  | |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:16` | `TypedServerResponse` | construtor | `TypedServerResponse` |  | |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:21` | `TypedServerResponse` | método | `GetData` | public | |
| `Shared/Configuration/SprintingLimitationsConfig.cs:14` | `SprintingLimitationsConfig` | propriedade | `EnableDebounceTime` | public | |
| `Shared/Configuration/SprintingLimitationsConfig.cs:17` | `SprintingLimitationsConfig` | propriedade | `Stamina` | public | |
| `Shared/Configuration/SprintingLimitationsConfig.cs:20` | `SprintingLimitationsConfig` | propriedade | `SharpPathCorners` | public | |
| `Shared/Configuration/SprintingLimitationsConfig.cs:23` | `SprintingLimitationsConfig` | propriedade | `ApproachingClosedDoors` | public | |
| `Shared/Configuration/SprintingLimitationsConfig.cs:25` | `SprintingLimitationsConfig` | construtor | `SprintingLimitationsConfig` |  | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:14` | `StuckBotDetectionConfig` | propriedade | `Distance` | public | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:17` | `StuckBotDetectionConfig` | propriedade | `Time` | public | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:20` | `StuckBotDetectionConfig` | propriedade | `MaxCount` | public | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:23` | `StuckBotDetectionConfig` | propriedade | `FollowerBreakTime` | public | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:26` | `StuckBotDetectionConfig` | propriedade | `MaxNotAbleBodiedTime` | public | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:29` | `StuckBotDetectionConfig` | propriedade | `StuckBotRemedies` | public | |
| `Shared/Configuration/StuckBotDetectionConfig.cs:31` | `StuckBotDetectionConfig` | construtor | `StuckBotDetectionConfig` |  | |
| `Shared/Configuration/StuckBotRemediesConfig.cs:14` | `StuckBotRemediesConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/StuckBotRemediesConfig.cs:17` | `StuckBotRemediesConfig` | propriedade | `MinTimeBeforeJumping` | public | |
| `Shared/Configuration/StuckBotRemediesConfig.cs:20` | `StuckBotRemediesConfig` | propriedade | `JumpDebounceTime` | public | |
| `Shared/Configuration/StuckBotRemediesConfig.cs:23` | `StuckBotRemediesConfig` | propriedade | `MinTimeBeforeVaulting` | public | |
| `Shared/Configuration/StuckBotRemediesConfig.cs:26` | `StuckBotRemediesConfig` | propriedade | `VaultDebounceTime` | public | |
| `Shared/Configuration/StuckBotRemediesConfig.cs:28` | `StuckBotRemediesConfig` | construtor | `StuckBotRemediesConfig` |  | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:14` | `UnlockingDoorsConfig` | propriedade | `Enabled` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:17` | `UnlockingDoorsConfig` | propriedade | `SearchRadius` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:20` | `UnlockingDoorsConfig` | propriedade | `MaxDistanceToUnlock` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:23` | `UnlockingDoorsConfig` | propriedade | `DoorApproachPositionSearchRadius` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:26` | `UnlockingDoorsConfig` | propriedade | `DoorApproachPositionSearchOffset` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:29` | `UnlockingDoorsConfig` | propriedade | `PauseTimeAfterUnlocking` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:32` | `UnlockingDoorsConfig` | propriedade | `DebounceTime` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:35` | `UnlockingDoorsConfig` | propriedade | `DefaultChanceOfBotsHavingKeys` | public | |
| `Shared/Configuration/UnlockingDoorsConfig.cs:37` | `UnlockingDoorsConfig` | construtor | `UnlockingDoorsConfig` |  | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:15` | `ZoneAndItemPositionInfoConfig` | propriedade | `Position` | public | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:18` | `ZoneAndItemPositionInfoConfig` | propriedade | `MustUnlockNearbyDoor` | public | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:21` | `ZoneAndItemPositionInfoConfig` | propriedade | `NearbyDoorSearchRadius` | public | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:24` | `ZoneAndItemPositionInfoConfig` | propriedade | `NearbyDoorInteractionPosition` | public | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:26` | `ZoneAndItemPositionInfoConfig` | construtor | `ZoneAndItemPositionInfoConfig` |  | |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:31` | `ZoneAndItemPositionInfoConfig` | construtor | `ZoneAndItemPositionInfoConfig` |  | |
| `Shared/Helpers/SharedConfigHelpers.cs:13` | `SharedConfigHelpers` | método | `IsModEnabled` | public static | |
| `Shared/Helpers/SharedConfigHelpers.cs:14` | `SharedConfigHelpers` | método | `IsDebugEnabled` | public static | |
| `Shared/Helpers/SharedConfigHelpers.cs:16` | `SharedConfigHelpers` | método | `DisableMod` | public static | |
| `Shared/Helpers/SharedConfigHelpers.cs:18` | `SharedConfigHelpers` | método | `InterpolateForFirstCol` | public static | |
| `Shared/Helpers/SharedConfigHelpers.cs:48` | `SharedConfigHelpers` | método | `GetValueFromTotalChanceFraction` | public static | |
| `Shared/Helpers/SharedConfigHelpers.cs:77` | `SharedConfigHelpers` | método | `ValidateArray` | public static | |
| `Shared/Helpers/SharedMathHelpers.cs:9` | `SharedMathHelpers` | método | `IsAnInteger` | public static | |
| `Shared/Helpers/SharedMathHelpers.cs:10` | `SharedMathHelpers` | método | `IsAnInteger` | public static | |
| `Shared/Helpers/SharedRouterHelpers.cs:9` | `SharedRouterHelpers` | método | `GetRoutePath` | public static | |
| `Shared/Models/SerializableVector3.cs:12` | `SerializableVector3` | propriedade | `X` | public | |
| `Shared/Models/SerializableVector3.cs:15` | `SerializableVector3` | propriedade | `Y` | public | |
| `Shared/Models/SerializableVector3.cs:18` | `SerializableVector3` | propriedade | `Z` | public | |
| `Shared/Models/SerializableVector3.cs:20` | `SerializableVector3` | construtor | `SerializableVector3` |  | |
| `Shared/Models/SerializableVector3.cs:25` | `SerializableVector3` | construtor | `SerializableVector3` |  | |
| `Shared/Models/SerializableVector3.cs:32` | `SerializableVector3` | método | `Any` | public | |
| `Tests/Common/FileLocationTests.cs:5` | `FileLocationTests` | campo | `modMetadata` | private | |
| `Tests/Common/FileLocationTests.cs:8` | `FileLocationTests` | método | `Setup` | public | |
| `Tests/Common/FileLocationTests.cs:14` | `FileLocationTests` | método | `EnsureEftExecutableExists` | public | |
| `Tests/Server/BuildPropertyTests.cs:7` | `BuildPropertyTests` | campo | `modMetadata` | private | |
| `Tests/Server/BuildPropertyTests.cs:10` | `BuildPropertyTests` | método | `Setup` | public | |
| `Tests/Server/BuildPropertyTests.cs:16` | `BuildPropertyTests` | método | `CheckModTitle` | public | |
| `Tests/Server/BuildPropertyTests.cs:26` | `BuildPropertyTests` | método | `CheckAssemblyVersion` | public | |
| `Tests/Server/Internal/DI.cs:15` | `DI` | campo | `_serviceProvider` | private static | |
| `Tests/Server/Internal/DI.cs:17` | `DI` | campo | `_instance` | private static | |
| `Tests/Server/Internal/DI.cs:19` | `DI` | construtor | `DI` |  | |
| `Tests/Server/Internal/DI.cs:24` | `DI` | método | `GetInstance` | public static | |
| `Tests/Server/Internal/DI.cs:29` | `DI` | método | `ConfigureServices` | private | |
| `Tests/Server/Internal/DI.cs:61` | `DI` | método | `GetService` | public | |
| `Tests/Server/Internal/MockConfigUtil.cs:13` | `MockConfigUtil` | campo | `_configFileDirectory` | private | |
| `Tests/Server/Internal/MockConfigUtil.cs:27` | `MockConfigUtil` | construtor | `MockConfigUtil` |  | |
| `Tests/Server/Internal/MockConfigUtil.cs:29` | `MockConfigUtil` | método | `GetConfigFileDirectory` | private | |
| `Tests/Server/Internal/MockLogger.cs:14` | `MockLogger` | método | `LogWithColor` | public | |
| `Tests/Server/Internal/MockLogger.cs:19` | `MockLogger` | método | `Success` | public | |
| `Tests/Server/Internal/MockLogger.cs:24` | `MockLogger` | método | `Error` | public | |
| `Tests/Server/Internal/MockLogger.cs:29` | `MockLogger` | método | `Warning` | public | |
| `Tests/Server/Internal/MockLogger.cs:34` | `MockLogger` | método | `Info` | public | |
| `Tests/Server/Internal/MockLogger.cs:39` | `MockLogger` | método | `Debug` | public | |
| `Tests/Server/Internal/MockLogger.cs:44` | `MockLogger` | método | `Critical` | public | |
| `Tests/Server/Internal/MockLogger.cs:49` | `MockLogger` | método | `Log` | public | |
| `Tests/Server/Internal/MockLogger.cs:60` | `MockLogger` | método | `WriteToLogFile` | public | |
| `Tests/Server/Internal/MockLogger.cs:65` | `MockLogger` | método | `IsLogEnabled` | public | |
| `Tests/Server/Internal/MockLogger.cs:70` | `MockLogger` | método | `DumpAndStop` | public | |
| `Tests/Server/Internal/MockLogger.cs:75` | `MockLogger` | método | `LogWithColor` | public | |
| `Tests/Server/Internal/MockLogger.cs:80` | `MockLogger` | método | `WriteToLogFile` | public | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:12` | `RunFromSptInstallDirectoryService` | campo | `RELATIVE_PATH_TO_SPT_INSTALL_DIRECTORY` | private const | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:14` | `RunFromSptInstallDirectoryService` | campo | `_cd` | private static | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:28` | `RunFromSptInstallDirectoryService` | campo | `_pathToSptInstallDirectory` | private static | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:42` | `RunFromSptInstallDirectoryService` | método | `RunFromSptInstallDirectory` | public static | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:49` | `RunFromSptInstallDirectoryService` | método | `RunFromSptInstallDirectory` | public static | |
| `Tests/Server/Internal/RunFromSptInstallDirectoryService.cs:58` | `RunFromSptInstallDirectoryService` | método | `GetPathToSptInstallDirectory` | private static | |
