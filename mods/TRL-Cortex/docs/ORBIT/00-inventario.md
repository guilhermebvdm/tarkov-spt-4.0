# Inventário — ORBIT 1.2.1

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **77** · Linhas: **18334**
- Tipos: **166**
- Ocorrências de patch (atributos + alvos): **36**
- Chamadas BigBrain: **2** · Entradas de configuração (`.Bind`): **78**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Log.cs` | 115 | OrbitLogLevel, Log, DebugMessageHandler | | |
| `Orbit/Plugin.cs` | 733 | Plugin | | |
| `Orbit/Api/OrbitTelemetry.cs` | 266 | OrbitTelemetry, OrbitBotObjective, OrbitFieldSnapshot, OrbitFieldCell, OrbitFieldZone, OrbitSquadMainObjectives, OrbitMainObjective | | |
| `Orbit/Brain/OrbitBrainLayer.cs` | 276 | IdleAction, OrbitBrainLayer | | |
| `Orbit/Config/ConfigBundle.cs` | 40 | ConfigBundle<T> | | |
| `Orbit/Config/ConfigurationManagerAttributes.cs` | 27 | ConfigurationManagerAttributes | | |
| `Orbit/Config/Primitives.cs` | 36 | Range | | |
| `Orbit/Config/WaypointConfig.cs` | 193 | WaypointConfig, MapGeometry, MapZone, Convergence, BuiltinZone, CustomZone, Defaults | | |
| `Orbit/Core/OrbitManager.cs` | 222 | OrbitManager | | |
| `Orbit/Core/Registries.cs` | 246 | BotRoster, SquadRegistry | | |
| `Orbit/Core/TaskInfrastructure.cs` | 189 | DefinitionRegistry<T>, BaseTaskManager<TEntity>, ActionManager, StrategyManager | | |
| `Orbit/Entities/Agent.cs` | 167 | Agent | | |
| `Orbit/Entities/AgentComponents.cs` | 195 | AreaSweepJob, GuardStatus, Guard, LookType, Look, MovementStatus, MovementUrgency, Movement, SoftStuckStatus, HardStuckStatus, HardStuck, SoftStuck, Stuck | | |
| `Orbit/Entities/Entity.cs` | 41 | Entity | | |
| `Orbit/Entities/EntityStorage.cs` | 224 | IComponentArray, ComponentArray<T>, EntityArray<T>, AgentArray, SquadArray, Dataset<T, TE>, AgentData, SquadData | | |
| `Orbit/Entities/MainObjective.cs` | 87 | MainObjectiveType, MainObjective | | |
| `Orbit/Entities/ObjectiveComponents.cs` | 78 | ObjectiveStatus, Objective, SquadObjectiveState, SquadObjective | | |
| `Orbit/Entities/Squad.cs` | 306 | Squad | | |
| `Orbit/Helpers/BotTypeUtils.cs` | 213 | BotType, LootingFaction, ExtractFaction, BotTypeUtils | | |
| `Orbit/Helpers/DoorNavMesh.cs` | 113 | DoorNavMesh | | |
| `Orbit/Helpers/DoorRoutingDiag.cs` | 88 | DoorRoutingDiag, Pending | | |
| `Orbit/Helpers/MiscHelpers.cs` | 191 | ListHelpers, VectorExtensions, TimePacing, FramePacing, RollingAverage, ColliderDistanceComparer, ControllerExtensions | | |
| `Orbit/Helpers/PathHelper.cs` | 165 | PathHelper | | |
| `Orbit/Helpers/PerfMonitor.cs` | 81 | PerfMonitor | | |
| `Orbit/Helpers/PositionHistory.cs` | 61 | PositionHistory | | |
| `Orbit/Helpers/SprintGate.cs` | 18 | SprintGate | | |
| `Orbit/Interop/BsgBrain.cs` | 58 | BsgBrain | | |
| `Orbit/Interop/InterpolatedStringHandlerAttribute.cs` | 8 | InterpolatedStringHandlerAttribute | | |
| `Orbit/Looting/HandbookPriceCache.cs` | 112 | HandbookPriceCache | | |
| `Orbit/Looting/ILootHandler.cs` | 22 | ILootHandler | | |
| `Orbit/Looting/ItemPriceLookup.cs` | 43 | ItemPriceLookup | | |
| `Orbit/Looting/LootConfig.cs` | 76 | LootConfig | | |
| `Orbit/Looting/LootKind.cs` | 9 | LootKind | | |
| `Orbit/Looting/LootStats.cs` | 22 | LootStats | | |
| `Orbit/Looting/OrbitLootHandler.cs` | 1555 | OrbitLootHandler, DrainEntry | | |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs` | 41 | ArmorScorer | | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs` | 131 | ArmorSwapper, Outcome, WouldSwapResult | | |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs` | 31 | BackpackScorer | | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs` | 170 | BackpackSwapper, Outcome, WouldSwapResult | | |
| `Orbit/Looting/WeaponSwap/HeadsetScorer.cs` | 24 | HeadsetScorer | | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs` | 97 | HeadsetSwapper, Outcome, WouldSwapResult | | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs` | 62 | WeaponWeights, MapWeaponWeights | | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs` | 73 | RigScorer | | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs` | 176 | RigSwapper, Outcome, WouldSwapResult | | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs` | 241 | WeaponScorer, AmmoSnapshot | | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs` | 668 | WeaponSwapper, Outcome, WouldSwapResult | | |
| `Orbit/Navigation/CoverPoint.cs` | 54 | CoverCategory, CoverPoint | | |
| `Orbit/Navigation/DangerZoneCarver.cs` | 51 | DangerZoneCarver | | |
| `Orbit/Navigation/NavJobExecutor.cs` | 60 | NavJob, NavJobExecutor | | |
| `Orbit/Navigation/Waypoint.cs` | 85 | WaypointCategory | | |
| `Orbit/Navigation/WaypointGatherer.cs` | 356 | WaypointGatherer, CoverData, Exfil | | |
| `Orbit/Patches/AirdropLandedPatch.cs` | 27 | AirdropLandedPatch | | |
| `Orbit/Patches/BypassLayerPatches.cs` | 67 | BypassGate, AssaultEnemyFarBypassPatch, ExfilLayerBypassPatch, PtrlBirdEyeBypassPatch | | |
| `Orbit/Patches/CorpseRegistrationPatch.cs` | 153 | CorpseRegistrationPatch | | |
| `Orbit/Patches/DoorUnlockTracePatch.cs` | 23 | DoorUnlockTracePatch | | |
| `Orbit/Patches/InventoryChangePatch.cs` | 36 | InventoryChangePatch | | |
| `Orbit/Patches/Lifecycle.cs` | 105 | OrbitInitPatch, OrbitTickPatch, OrbitDisposePatch | | |
| `Orbit/Patches/MovementFixes.cs` | 164 | SoftTeleportTracePatch, HardTeleportTracePatch, MovementContextHumanizePatch, ManualFixedUpdateSkipPatch, BotVaultingPatch | | |
| `Orbit/Patches/NavMesh.cs` | 52 | DoorCarverShrinkPatch | | |
| `Orbit/Patches/RescueInterceptPatch.cs` | 94 | RescueInterceptPatch | | |
| `Orbit/Properties/AssemblyInfo.cs` | 17 | — | | |
| `Orbit/Sain/MainObjectiveBuilder.cs` | 292 | MainObjectiveBuilder | | |
| `Orbit/Sain/PersonalityArchetype.cs` | 16 | PersonalityArchetype | | |
| `Orbit/Sain/PersonalityFallback.cs` | 25 | PersonalityFallback | | |
| `Orbit/Sain/PersonalityProfile.cs` | 233 | PersonalityProfile, ArchetypeTable | | |
| `Orbit/Sain/SainPersonality.cs` | 196 | SainPersonality | | |
| `Orbit/Systems/DoorSystem.cs` | 84 | DoorSystem | | |
| `Orbit/Systems/LookSystem.cs` | 80 | LookSystem | | |
| `Orbit/Systems/MovementSystem.cs` | 1461 | MovementSystem, DoorOpenWatch, StuckRemediation, SoftStuckRemediation, HardStuckRemediation | | |
| `Orbit/Systems/WaypointSystem.cs` | 2896 | Cell, WaypointSystem, Zone | | |
| `Orbit/Tasks/Task.cs` | 74 | TaskAssignment, BaseTask, Task<T> | | |
| `Orbit/Tasks/Actions/ExtractAction.cs` | 246 | ExtractAction, VExState | | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs` | 589 | GotoObjectiveAction | | |
| `Orbit/Tasks/Actions/GuardAction.cs` | 334 | GuardAction, Comparer | | |
| `Orbit/Tasks/Actions/LootContainerAction.cs` | 838 | LootContainerAction, BotLootState | | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs` | 1599 | GotoObjectiveStrategy | | |
| `Orbit/UI/VersionLabelPatch.cs` | 37 | VersionLabelPatch | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Log.cs:9` | enum | `OrbitLogLevel` | public |  | |
| `Orbit/Log.cs:23` | class | `Log` | public static |  | |
| `Orbit/Log.cs:89` | struct | `DebugMessageHandler` | public |  | |
| `Orbit/Plugin.cs:36` | class | `Plugin` | public | BaseUnityPlugin | |
| `Orbit/Api/OrbitTelemetry.cs:14` | class | `OrbitTelemetry` | public static |  | |
| `Orbit/Api/OrbitTelemetry.cs:202` | class | `OrbitBotObjective` | public |  | |
| `Orbit/Api/OrbitTelemetry.cs:214` | class | `OrbitFieldSnapshot` | public |  | |
| `Orbit/Api/OrbitTelemetry.cs:225` | class | `OrbitFieldCell` | public |  | |
| `Orbit/Api/OrbitTelemetry.cs:233` | class | `OrbitFieldZone` | public |  | |
| `Orbit/Api/OrbitTelemetry.cs:242` | class | `OrbitSquadMainObjectives` | public |  | |
| `Orbit/Api/OrbitTelemetry.cs:249` | class | `OrbitMainObjective` | public |  | |
| `Orbit/Brain/OrbitBrainLayer.cs:19` | class | `IdleAction` | internal | CustomLogic(botOwner) | |
| `Orbit/Brain/OrbitBrainLayer.cs:33` | class | `OrbitBrainLayer` | public | CustomLayer | |
| `Orbit/Config/ConfigBundle.cs:13` | class | `ConfigBundle<T>` | public |  | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:9` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `Orbit/Config/Primitives.cs:12` | struct | `Range` | public |  | |
| `Orbit/Config/WaypointConfig.cs:13` | class | `WaypointConfig` | public |  | |
| `Orbit/Config/WaypointConfig.cs:29` | class | `MapGeometry` | public |  | |
| `Orbit/Config/WaypointConfig.cs:36` | class | `MapZone` | public |  | |
| `Orbit/Config/WaypointConfig.cs:51` | class | `Convergence` | public |  | |
| `Orbit/Config/WaypointConfig.cs:71` | class | `BuiltinZone` | public |  | |
| `Orbit/Config/WaypointConfig.cs:80` | class | `CustomZone` | public |  | |
| `Orbit/Config/WaypointConfig.cs:88` | class | `Defaults` | private static |  | |
| `Orbit/Core/OrbitManager.cs:23` | class | `OrbitManager` | public |  | |
| `Orbit/Core/Registries.cs:23` | class | `BotRoster` | public |  | |
| `Orbit/Core/Registries.cs:79` | class | `SquadRegistry` | public |  | |
| `Orbit/Core/TaskInfrastructure.cs:22` | class | `DefinitionRegistry<T>` | public |  | |
| `Orbit/Core/TaskInfrastructure.cs:44` | class | `BaseTaskManager<TEntity>` | public |  | |
| `Orbit/Core/TaskInfrastructure.cs:114` | class | `ActionManager` | public | BaseTaskManager<Agent>(tasks) | |
| `Orbit/Core/TaskInfrastructure.cs:153` | class | `StrategyManager` | public | BaseTaskManager<Squad>(tasks) | |
| `Orbit/Entities/Agent.cs:16` | class | `Agent` | public | Entity(id, taskScores) | |
| `Orbit/Entities/AgentComponents.cs:19` | struct | `AreaSweepJob` | public |  | |
| `Orbit/Entities/AgentComponents.cs:26` | enum | `GuardStatus` | public |  | |
| `Orbit/Entities/AgentComponents.cs:34` | class | `Guard` | public |  | |
| `Orbit/Entities/AgentComponents.cs:48` | enum | `LookType` | public |  | |
| `Orbit/Entities/AgentComponents.cs:54` | class | `Look` | public |  | |
| `Orbit/Entities/AgentComponents.cs:62` | enum | `MovementStatus` | public |  | |
| `Orbit/Entities/AgentComponents.cs:69` | enum | `MovementUrgency` | public |  | |
| `Orbit/Entities/AgentComponents.cs:76` | class | `Movement` | public |  | |
| `Orbit/Entities/AgentComponents.cs:114` | enum | `SoftStuckStatus` | public |  | |
| `Orbit/Entities/AgentComponents.cs:122` | enum | `HardStuckStatus` | public |  | |
| `Orbit/Entities/AgentComponents.cs:130` | class | `HardStuck` | public |  | |
| `Orbit/Entities/AgentComponents.cs:151` | class | `SoftStuck` | public |  | |
| `Orbit/Entities/AgentComponents.cs:171` | class | `Stuck` | public |  | |
| `Orbit/Entities/Entity.cs:11` | class | `Entity` | public | IEquatable<Entity> | |
| `Orbit/Entities/EntityStorage.cs:19` | interface | `IComponentArray` | public |  | |
| `Orbit/Entities/EntityStorage.cs:25` | class | `ComponentArray<T>` | public | IComponentArray | |
| `Orbit/Entities/EntityStorage.cs:67` | class | `EntityArray<T>` | public |  | |
| `Orbit/Entities/EntityStorage.cs:140` | class | `AgentArray` | public | EntityArray<Agent>(capacity) | |
| `Orbit/Entities/EntityStorage.cs:151` | class | `SquadArray` | public | EntityArray<Squad>(capacity) | |
| `Orbit/Entities/EntityStorage.cs:172` | class | `Dataset<T, TE>` | public |  | |
| `Orbit/Entities/EntityStorage.cs:206` | class | `AgentData` | public | Dataset<Agent, AgentArray>(new AgentArray()) | |
| `Orbit/Entities/EntityStorage.cs:216` | class | `SquadData` | public | Dataset<Squad, SquadArray>(new SquadArray()) | |
| `Orbit/Entities/MainObjective.cs:9` | enum | `MainObjectiveType` | public |  | |
| `Orbit/Entities/MainObjective.cs:31` | class | `MainObjective` | public |  | |
| `Orbit/Entities/ObjectiveComponents.cs:9` | enum | `ObjectiveStatus` | public |  | |
| `Orbit/Entities/ObjectiveComponents.cs:19` | class | `Objective` | public |  | |
| `Orbit/Entities/ObjectiveComponents.cs:58` | enum | `SquadObjectiveState` | public |  | |
| `Orbit/Entities/ObjectiveComponents.cs:64` | class | `SquadObjective` | public |  | |
| `Orbit/Entities/Squad.cs:14` | class | `Squad` | public | Entity(id, taskScores) | |
| `Orbit/Helpers/BotTypeUtils.cs:20` | enum | `BotType` | public |  | |
| `Orbit/Helpers/BotTypeUtils.cs:44` | enum | `LootingFaction` | public |  | |
| `Orbit/Helpers/BotTypeUtils.cs:59` | enum | `ExtractFaction` | public |  | |
| `Orbit/Helpers/BotTypeUtils.cs:67` | class | `BotTypeUtils` | public static |  | |
| `Orbit/Helpers/DoorNavMesh.cs:20` | class | `DoorNavMesh` | public static |  | |
| `Orbit/Helpers/DoorRoutingDiag.cs:15` | class | `DoorRoutingDiag` | public static |  | |
| `Orbit/Helpers/DoorRoutingDiag.cs:19` | struct | `Pending` | private |  | |
| `Orbit/Helpers/MiscHelpers.cs:13` | class | `ListHelpers` | public static |  | |
| `Orbit/Helpers/MiscHelpers.cs:37` | class | `VectorExtensions` | public static |  | |
| `Orbit/Helpers/MiscHelpers.cs:50` | class | `TimePacing` | public |  | |
| `Orbit/Helpers/MiscHelpers.cs:73` | class | `FramePacing` | public |  | |
| `Orbit/Helpers/MiscHelpers.cs:98` | class | `RollingAverage` | public |  | |
| `Orbit/Helpers/MiscHelpers.cs:156` | class | `ColliderDistanceComparer` | public | IComparer<Collider> | |
| `Orbit/Helpers/MiscHelpers.cs:170` | class | `ControllerExtensions` | public static |  | |
| `Orbit/Helpers/PathHelper.cs:9` | class | `PathHelper` | public static |  | |
| `Orbit/Helpers/PerfMonitor.cs:11` | class | `PerfMonitor` | public static |  | |
| `Orbit/Helpers/PositionHistory.cs:12` | class | `PositionHistory` | public |  | |
| `Orbit/Helpers/SprintGate.cs:9` | class | `SprintGate` | public static |  | |
| `Orbit/Interop/BsgBrain.cs:9` | enum | `BsgBrain` | public |  | |
| `Orbit/Interop/InterpolatedStringHandlerAttribute.cs:6` | class | `InterpolatedStringHandlerAttribute` | internal sealed | Attribute | |
| `Orbit/Looting/HandbookPriceCache.cs:19` | class | `HandbookPriceCache` | public static |  | |
| `Orbit/Looting/ILootHandler.cs:7` | interface | `ILootHandler` | public |  | |
| `Orbit/Looting/ItemPriceLookup.cs:7` | class | `ItemPriceLookup` | public static |  | |
| `Orbit/Looting/LootConfig.cs:6` | class | `LootConfig` | public static |  | |
| `Orbit/Looting/LootKind.cs:3` | enum | `LootKind` | public |  | |
| `Orbit/Looting/LootStats.cs:3` | class | `LootStats` | public |  | |
| `Orbit/Looting/OrbitLootHandler.cs:18` | class | `OrbitLootHandler` | public | MonoBehaviour, ILootHandler | |
| `Orbit/Looting/OrbitLootHandler.cs:1549` | struct | `DrainEntry` | public readonly |  | |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:10` | class | `ArmorScorer` | public static |  | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:15` | class | `ArmorSwapper` | public static |  | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:17` | enum | `Outcome` | public |  | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:27` | struct | `WouldSwapResult` | public readonly |  | |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:10` | class | `BackpackScorer` | public static |  | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:16` | class | `BackpackSwapper` | public static |  | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:18` | enum | `Outcome` | public |  | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:20` | struct | `WouldSwapResult` | public readonly |  | |
| `Orbit/Looting/WeaponSwap/HeadsetScorer.cs:12` | class | `HeadsetScorer` | public static |  | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:15` | class | `HeadsetSwapper` | public static |  | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:17` | enum | `Outcome` | public |  | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:19` | struct | `WouldSwapResult` | public readonly |  | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:10` | struct | `WeaponWeights` | public readonly |  | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:26` | class | `MapWeaponWeights` | public static |  | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:10` | class | `RigScorer` | public static |  | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:16` | class | `RigSwapper` | public static |  | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:18` | enum | `Outcome` | public |  | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:20` | struct | `WouldSwapResult` | public readonly |  | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:13` | class | `WeaponScorer` | public static |  | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:89` | struct | `AmmoSnapshot` | public readonly |  | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:19` | class | `WeaponSwapper` | public static |  | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:21` | enum | `Outcome` | public |  | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:31` | struct | `WouldSwapResult` | public readonly |  | |
| `Orbit/Navigation/CoverPoint.cs:6` | enum | `CoverCategory` | public |  | |
| `Orbit/Navigation/CoverPoint.cs:19` | struct | `CoverPoint` | public readonly | IEquatable<CoverPoint> | |
| `Orbit/Navigation/DangerZoneCarver.cs:12` | class | `DangerZoneCarver` | public static |  | |
| `Orbit/Navigation/NavJobExecutor.cs:11` | class | `NavJob` | public |  | |
| `Orbit/Navigation/NavJobExecutor.cs:25` | class | `NavJobExecutor` | public |  | |
| `Orbit/Navigation/Waypoint.cs:8` | enum | `WaypointCategory` | public |  | |
| `Orbit/Navigation/WaypointGatherer.cs:20` | class | `WaypointGatherer` | public |  | |
| `Orbit/Navigation/WaypointGatherer.cs:337` | struct | `CoverData` | private readonly |  | |
| `Orbit/Navigation/WaypointGatherer.cs:343` | struct | `Exfil` | private readonly | IEquatable<Exfil> | |
| `Orbit/Patches/AirdropLandedPatch.cs:12` | class | `AirdropLandedPatch` | public | ModulePatch | |
| `Orbit/Patches/BypassLayerPatches.cs:9` | class | `BypassGate` | internal static |  | |
| `Orbit/Patches/BypassLayerPatches.cs:19` | class | `AssaultEnemyFarBypassPatch` | public | ModulePatch | |
| `Orbit/Patches/BypassLayerPatches.cs:36` | class | `ExfilLayerBypassPatch` | public | ModulePatch | |
| `Orbit/Patches/BypassLayerPatches.cs:53` | class | `PtrlBirdEyeBypassPatch` | public | ModulePatch | |
| `Orbit/Patches/CorpseRegistrationPatch.cs:21` | class | `CorpseRegistrationPatch` | public | ModulePatch | |
| `Orbit/Patches/DoorUnlockTracePatch.cs:12` | class | `DoorUnlockTracePatch` | public | ModulePatch | |
| `Orbit/Patches/InventoryChangePatch.cs:19` | class | `InventoryChangePatch` | public | ModulePatch | |
| `Orbit/Patches/Lifecycle.cs:15` | class | `OrbitInitPatch` | public | ModulePatch | |
| `Orbit/Patches/Lifecycle.cs:43` | class | `OrbitTickPatch` | public | ModulePatch | |
| `Orbit/Patches/Lifecycle.cs:72` | class | `OrbitDisposePatch` | public | ModulePatch | |
| `Orbit/Patches/MovementFixes.cs:16` | class | `SoftTeleportTracePatch` | public | ModulePatch | |
| `Orbit/Patches/MovementFixes.cs:65` | class | `HardTeleportTracePatch` | public | ModulePatch | |
| `Orbit/Patches/MovementFixes.cs:106` | class | `MovementContextHumanizePatch` | public | ModulePatch | |
| `Orbit/Patches/MovementFixes.cs:128` | class | `ManualFixedUpdateSkipPatch` | public | ModulePatch | |
| `Orbit/Patches/MovementFixes.cs:147` | class | `BotVaultingPatch` | public | ModulePatch | |
| `Orbit/Patches/NavMesh.cs:13` | class | `DoorCarverShrinkPatch` | public | ModulePatch | |
| `Orbit/Patches/RescueInterceptPatch.cs:24` | class | `RescueInterceptPatch` | public | ModulePatch | |
| `Orbit/Sain/MainObjectiveBuilder.cs:23` | class | `MainObjectiveBuilder` | public static |  | |
| `Orbit/Sain/PersonalityArchetype.cs:9` | enum | `PersonalityArchetype` | public |  | |
| `Orbit/Sain/PersonalityFallback.cs:12` | class | `PersonalityFallback` | public static |  | |
| `Orbit/Sain/PersonalityProfile.cs:12` | class | `PersonalityProfile` | public sealed |  | |
| `Orbit/Sain/PersonalityProfile.cs:189` | struct | `ArchetypeTable` | private readonly |  | |
| `Orbit/Sain/SainPersonality.cs:17` | class | `SainPersonality` | public static |  | |
| `Orbit/Systems/DoorSystem.cs:19` | class | `DoorSystem` | public |  | |
| `Orbit/Systems/LookSystem.cs:15` | class | `LookSystem` | public |  | |
| `Orbit/Systems/MovementSystem.cs:19` | class | `MovementSystem` | public |  | |
| `Orbit/Systems/MovementSystem.cs:367` | struct | `DoorOpenWatch` | private |  | |
| `Orbit/Systems/MovementSystem.cs:1249` | class | `StuckRemediation` | private |  | |
| `Orbit/Systems/MovementSystem.cs:1266` | class | `SoftStuckRemediation` | private |  | |
| `Orbit/Systems/MovementSystem.cs:1343` | class | `HardStuckRemediation` | private |  | |
| `Orbit/Systems/WaypointSystem.cs:18` | struct | `Cell` | public |  | |
| `Orbit/Systems/WaypointSystem.cs:37` | class | `WaypointSystem` | public |  | |
| `Orbit/Systems/WaypointSystem.cs:2886` | struct | `Zone` | public readonly |  | |
| `Orbit/Tasks/Task.cs:11` | struct | `TaskAssignment` | public readonly |  | |
| `Orbit/Tasks/Task.cs:21` | class | `BaseTask` | public abstract |  | |
| `Orbit/Tasks/Task.cs:35` | class | `Task<T>` | public abstract | BaseTask(hysteresis) | |
| `Orbit/Tasks/Actions/ExtractAction.cs:25` | class | `ExtractAction` | public | Task<Agent>(hysteresis) | |
| `Orbit/Tasks/Actions/ExtractAction.cs:50` | class | `VExState` | private sealed |  | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:18` | class | `GotoObjectiveAction` | public | Task<Agent>(hysteresis) | |
| `Orbit/Tasks/Actions/GuardAction.cs:19` | class | `GuardAction` | public | Task<Agent>(hysteresis) | |
| `Orbit/Tasks/Actions/GuardAction.cs:326` | class | `Comparer` | public sealed | Comparer<ValueTuple<float, Vector3>> | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:19` | class | `LootContainerAction` | public | Task<Agent>(hysteresis) | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:655` | class | `BotLootState` | internal |  | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:26` | class | `GotoObjectiveStrategy` | public | Task<Squad>(hysteresis) | |
| `Orbit/UI/VersionLabelPatch.cs:20` | class | `VersionLabelPatch` | public | ModulePatch | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Orbit/Patches/AirdropLandedPatch.cs:18` | `AirdropLandedPatch` | alvo | `typeof(AirdropLogicClass).GetMethod(nameof(AirdropLogicClass.method_0))` | |
| `Orbit/Patches/AirdropLandedPatch.cs:21` | `AirdropLandedPatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/BypassLayerPatches.cs:23` | `AssaultEnemyFarBypassPatch` | alvo | `AccessTools.Method(typeof(GClass45), nameof(GClass45.ShallUseNow))` | |
| `Orbit/Patches/BypassLayerPatches.cs:26` | `AssaultEnemyFarBypassPatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/BypassLayerPatches.cs:40` | `ExfilLayerBypassPatch` | alvo | `AccessTools.Method(typeof(GClass75), nameof(GClass75.ShallUseNow))` | |
| `Orbit/Patches/BypassLayerPatches.cs:43` | `ExfilLayerBypassPatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/BypassLayerPatches.cs:57` | `PtrlBirdEyeBypassPatch` | alvo | `AccessTools.Method(typeof(GClass79), nameof(GClass79.ShallUseNow))` | |
| `Orbit/Patches/BypassLayerPatches.cs:60` | `PtrlBirdEyeBypassPatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/CorpseRegistrationPatch.cs:27` | `CorpseRegistrationPatch` | alvo | `typeof(Player).GetMethod(nameof(Player.CreateCorpse), Type.EmptyTypes)` | |
| `Orbit/Patches/CorpseRegistrationPatch.cs:30` | `CorpseRegistrationPatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/DoorUnlockTracePatch.cs:15` | `DoorUnlockTracePatch` | alvo | `typeof(WorldInteractiveObject).GetMethod(nameof(WorldInteractiveObject.Unlock))` | |
| `Orbit/Patches/DoorUnlockTracePatch.cs:17` | `DoorUnlockTracePatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/InventoryChangePatch.cs:23` | `InventoryChangePatch` | alvo | `typeof(Player).GetMethod(nameof(Player.OnItemAddedOrRemoved), BindingFlags.Instance \| BindingFlags.Public)` | |
| `Orbit/Patches/InventoryChangePatch.cs:26` | `InventoryChangePatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/Lifecycle.cs:19` | `OrbitInitPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.Init))` | |
| `Orbit/Patches/Lifecycle.cs:22` | `OrbitInitPatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/Lifecycle.cs:47` | `OrbitTickPatch` | alvo | `typeof(AICoreControllerClass).GetMethod(nameof(AICoreControllerClass.Update))` | |
| `Orbit/Patches/Lifecycle.cs:50` | `OrbitTickPatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/Lifecycle.cs:76` | `OrbitDisposePatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.Dispose))` | |
| `Orbit/Patches/Lifecycle.cs:79` | `OrbitDisposePatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/MovementFixes.cs:20` | `SoftTeleportTracePatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.Teleport))` | |
| `Orbit/Patches/MovementFixes.cs:23` | `SoftTeleportTracePatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/MovementFixes.cs:69` | `HardTeleportTracePatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.method_10))` | |
| `Orbit/Patches/MovementFixes.cs:72` | `HardTeleportTracePatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/MovementFixes.cs:110` | `MovementContextHumanizePatch` | alvo | `AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.IsAI))` | |
| `Orbit/Patches/MovementFixes.cs:113` | `MovementContextHumanizePatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/MovementFixes.cs:132` | `ManualFixedUpdateSkipPatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.ManualFixedUpdate))` | |
| `Orbit/Patches/MovementFixes.cs:135` | `ManualFixedUpdateSkipPatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/MovementFixes.cs:151` | `BotVaultingPatch` | alvo | `typeof(Player).GetMethod(nameof(Player.InitVaultingComponent))` | |
| `Orbit/Patches/MovementFixes.cs:154` | `BotVaultingPatch` | atributo | `[PatchPrefix]` | |
| `Orbit/Patches/NavMesh.cs:17` | `DoorCarverShrinkPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | |
| `Orbit/Patches/NavMesh.cs:20` | `DoorCarverShrinkPatch` | atributo | `[PatchPostfix]` | |
| `Orbit/Patches/RescueInterceptPatch.cs:32` | `RescueInterceptPatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.method_10))` | |
| `Orbit/Patches/RescueInterceptPatch.cs:35` | `RescueInterceptPatch` | atributo | `[PatchPrefix]` | |
| `Orbit/UI/VersionLabelPatch.cs:26` | `VersionLabelPatch` | alvo | `AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.method_6))` | |
| `Orbit/UI/VersionLabelPatch.cs:29` | `VersionLabelPatch` | atributo | `[PatchPrefix]` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Orbit/Plugin.cs:315` | `Plugin` | `BrainManager.RemoveLayer("LootPatrol", new List<string>(brains));` | |
| `Orbit/Plugin.cs:323` | `Plugin` | `BrainManager.AddCustomLayer(typeof(OrbitBrainLayer), brains, 19);` | |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Orbit/Plugin.cs:407` | `Plugin` | `SquadRally = Config.Bind(essentials, "Squad rally", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:410` | `Plugin` | `QuietLogging = Config.Bind(essentials, "Quiet logging", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:413` | `Plugin` | `LogLevels = Config.Bind(essentials, "Log levels", OrbitLogLevel.Info \| OrbitLogLevel.Warning \| OrbitLogLevel.Error, new ConfigDescription(` | |
| `Orbit/Plugin.cs:416` | `Plugin` | `PerfLogging = Config.Bind(essentials, "Performance logging", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:423` | `Plugin` | `VanillaScavs = Config.Bind(general, "Vanilla scavs (RESTART)", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:426` | `Plugin` | `VanillaGoons = Config.Bind(general, "Vanilla goons (RESTART)", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:429` | `Plugin` | `VanillaCultists = Config.Bind(general, "Vanilla cultists (RESTART)", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:432` | `Plugin` | `VanillaRaiders = Config.Bind(general, "Vanilla raiders (RESTART)", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:435` | `Plugin` | `RoamingScavs = Config.Bind(general, "Roaming Scavs", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:438` | `Plugin` | `RoamingGoons = Config.Bind(general, "Roaming Goons", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:441` | `Plugin` | `VanillaBloodhounds = Config.Bind(general, "Vanilla bloodhounds (RESTART)", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:444` | `Plugin` | `RoamingBloodhounds = Config.Bind(general, "Roaming Bloodhounds", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:449` | `Plugin` | `MainObjectivesEnabledForPlayerScav = Config.Bind(playerScav, "Enabled (goal system)", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:452` | `Plugin` | `MainObjectivesCountMinPlayerScav = Config.Bind(playerScav, "Main count min", 1, new ConfigDescription(` | |
| `Orbit/Plugin.cs:455` | `Plugin` | `MainObjectivesCountMaxPlayerScav = Config.Bind(playerScav, "Main count max", 5, new ConfigDescription(` | |
| `Orbit/Plugin.cs:458` | `Plugin` | `MainObjectivesPlayerScavQuestWeight = Config.Bind(playerScav, "Main mix — Quest %", 0.10f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:461` | `Plugin` | `MainObjectivesPlayerScavKillsWeight = Config.Bind(playerScav, "Main mix — Kills %", 0.30f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:464` | `Plugin` | `MainObjectivesPlayerScavLootValueWeight = Config.Bind(playerScav, "Main mix — LootValue %", 0.60f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:467` | `Plugin` | `TimeExtractWindowPlayerScav = Config.Bind(playerScav, "Time extract window (%)", new Vector2(10f, 30f), new ConfigDescription(` | |
| `Orbit/Plugin.cs:476` | `Plugin` | `ObjectiveGuardDuration = Config.Bind(poiGuard, "Base guard duration (s, min..max)", new Vector2(60f, 180f), new ConfigDescription(` | |
| `Orbit/Plugin.cs:479` | `Plugin` | `ObjectiveAdjustedGuardDuration = Config.Bind(poiGuard, "Synthetic POI guard duration (s, min..max)", new Vector2(3.5f, 6.5f), new ConfigDescription(` | |
| `Orbit/Plugin.cs:482` | `Plugin` | `ObjectiveGuardDurationCut = Config.Bind(poiGuard, "Loot/Quest guard duration cut (×, min..max)", new Vector2(0.2f, 0.5f), new ConfigDescription(` | |
| `Orbit/Plugin.cs:487` | `Plugin` | `AdvectionZoneRadiusScale = Config.Bind(zones, "Zone radius scale", 1f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:492` | `Plugin` | `AdvectionZoneForceScale = Config.Bind(zones, "Zone force scale", 1f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:497` | `Plugin` | `AdvectionZoneRadiusDecayScale = Config.Bind(zones, "Zone falloff scale", 1f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:502` | `Plugin` | `ConvergenceEnabled = Config.Bind(essentials, "Player convergence", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:507` | `Plugin` | `ConvergenceRadiusScale = Config.Bind(zones, "Convergence radius scale", 1f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:512` | `Plugin` | `ConvergenceForceScale = Config.Bind(zones, "Convergence force scale", 1f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:521` | `Plugin` | `MainObjectivesEnabled = Config.Bind(mainSetup, "Enabled", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:524` | `Plugin` | `MainObjectivesEnabledForPmc = Config.Bind(mainSetup, "Enabled for PMC", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:527` | `Plugin` | `MainObjectivesExtractOnAllCompleted = Config.Bind(mainTune, "Extract when all mains done", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:530` | `Plugin` | `MainObjectivesAttractionMagnitude = Config.Bind(mainTune, "Main pull strength", 4.0f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:533` | `Plugin` | `MainObjectivesKillsRoamForceMagnitude = Config.Bind(mainTune, "Kills roam pull strength", 3.0f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:536` | `Plugin` | `MainObjectivesLootValueTimeoutSeconds = Config.Bind(mainTune, "LootValue timeout (s)", 300f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:539` | `Plugin` | `MainObjectivesCombatCallerGraceSeconds = Config.Bind(mainTune, "Combat caller grace (s)", 5f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:542` | `Plugin` | `MainObjectivesRoamSplinterRadius = Config.Bind(mainTune, "Roam splinter radius (m)", 50f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:545` | `Plugin` | `SameFloorLootYTolerance = Config.Bind(mainTune, "Same-floor sweep tolerance (m)", 2.5f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:548` | `Plugin` | `CrossFloorSplinterChance = Config.Bind(mainTune, "Cross-floor splinter chance", 0.1f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:551` | `Plugin` | `TimeExtractWindowPmc = Config.Bind(mainTune, "Time extract window — PMC (%)", new Vector2(10f, 30f), new ConfigDescription(` | |
| `Orbit/Plugin.cs:554` | `Plugin` | `PmcLootCellCooldownSeconds = Config.Bind(mainTune, "PMC loot cell cooldown (s)", 600f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:557` | `Plugin` | `SyntheticVisitCooldownSeconds = Config.Bind(mainTune, "Synthetic POI cooldown (s)", 180f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:560` | `Plugin` | `OpportunisticCorpseScanIntervalSeconds = Config.Bind(mainTune, "Opportunistic corpse scan (s)", 2.5f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:565` | `Plugin` | `HijackUntar = Config.Bind(takeover, "Take over UNTAR bots", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:568` | `Plugin` | `HijackRuaf = Config.Bind(takeover, "Take over RUAF bots", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:571` | `Plugin` | `HijackBlackDivision = Config.Bind(takeover, "Take over Black Division bots", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:574` | `Plugin` | `HijackIsb = Config.Bind(takeover, "Take over ISB bots", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:577` | `Plugin` | `HijackCombineSoldiers = Config.Bind(takeover, "Take over Combine Soldiers bots", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:589` | `Plugin` | `DegradedTickrateEnabled = Config.Bind("01. Essentials", "Degraded tickrate for off-screen squads", false, new ConfigDescription(` | |
| `Orbit/Plugin.cs:592` | `Plugin` | `DegradedTickrateNearDistance = Config.Bind(perf, "Full-rate distance (m)", 200f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:595` | `Plugin` | `DegradedTickrateFarIntervalSeconds = Config.Bind(perf, "Far decision interval (s)", 6f, new ConfigDescription(` | |
| `Orbit/Plugin.cs:609` | `Plugin` | `SainPersonalityEnabled = Config.Bind(gen, "Enable SAIN personality", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:612` | `Plugin` | `SainArchetypeTimmyBrains = Config.Bind(gen, "Brain names → Timmy (RESTART)", "Timmy", new ConfigDescription(` | |
| `Orbit/Plugin.cs:615` | `Plugin` | `SainArchetypeCautiousBrains = Config.Bind(gen, "Brain names → Cautious (RESTART)", "Rat, Coward, SnappingTurtle", new ConfigDescription(` | |
| `Orbit/Plugin.cs:618` | `Plugin` | `SainArchetypeAverageBrains = Config.Bind(gen, "Brain names → Average (RESTART)", "Normal", new ConfigDescription(` | |
| `Orbit/Plugin.cs:621` | `Plugin` | `SainArchetypeAggressiveBrains = Config.Bind(gen, "Brain names → Aggressive (RESTART)", "Wreckless, Chad", new ConfigDescription(` | |
| `Orbit/Plugin.cs:624` | `Plugin` | `SainArchetypeVeryAggressiveBrains = Config.Bind(gen, "Brain names → Very aggressive (RESTART)", "GigaChad", new ConfigDescription(` | |
| `Orbit/Plugin.cs:627` | `Plugin` | `SainTimmyExtrasEnabled = Config.Bind(gen, "Timmy: erratic extras", true, new ConfigDescription(` | |
| `Orbit/Plugin.cs:708` | `Plugin` | `outQ(Config.Bind(section, "Main mix — Quest %",     mixQ, new ConfigDescription("Share of Quest mains for this archetype (auto-normalized against Kills + LootVa` | |
| `Orbit/Plugin.cs:709` | `Plugin` | `outK(Config.Bind(section, "Main mix — Kills %",     mixK, new ConfigDescription("Share of Kills mains for this archetype.", new AcceptableValueRange<float>(0f, ` | |
| `Orbit/Plugin.cs:710` | `Plugin` | `outL(Config.Bind(section, "Main mix — LootValue %", mixL, new ConfigDescription("Share of LootValue mains for this archetype.", new AcceptableValueRange<float>(` | |
| `Orbit/Plugin.cs:711` | `Plugin` | `outMainCount(Config.Bind(section, "Main count (min, max)", mainCount, new ConfigDescription("Number of mains rolled per squad, uniform in [min..max].", null, ne` | |
| `Orbit/Plugin.cs:712` | `Plugin` | `outExtract(Config.Bind(section, "Extract loot threshold (₽, min..max)", extract, new ConfigDescription("Rouble value that flips ExtractRequested. Rolled once pe` | |
| `Orbit/Plugin.cs:713` | `Plugin` | `outCoverage(Config.Bind(section, "Loot coverage % (min..max)", coverage, new ConfigDescription("Per-POI pick probability (LootValue cell + scavenge sweep). 1.0 ` | |
| `Orbit/Plugin.cs:714` | `Plugin` | `outSprint(Config.Bind(section, "Sprint propensity (0..1)", sprint, new ConfigDescription("0 = never sprint, 1 = always.", null, new ConfigurationManagerAttribut` | |
| `Orbit/Plugin.cs:715` | `Plugin` | `outLockedDoor(Config.Bind(section, "Locked door unlock %", lockedDoor, new ConfigDescription("Probability of force-unlocking a locked door for an intermediate P` | |
| `Orbit/Plugin.cs:716` | `Plugin` | `outMiniLoot(Config.Bind(section, "Mini-loot threshold (₽)", miniLoot, new ConfigDescription("Minimum item value the bot bothers picking up.", null, new Configur` | |
| `Orbit/Plugin.cs:717` | `Plugin` | `outSweep(Config.Bind(section, "Scavenge sweep radius (m)", sweep, new ConfigDescription("After a loot, chain to the nearest LooseLoot/Corpse within this radius.` | |
| `Orbit/Plugin.cs:718` | `Plugin` | `outSplinter(Config.Bind(section, "Follower splinter radius (m)", splinter, new ConfigDescription("Non-leader members spread to splinter POIs within this radius ` | |
| `Orbit/Plugin.cs:719` | `Plugin` | `outKillsRoam(Config.Bind(section, "Kills roam duration (s, min..max)", killsRoam, new ConfigDescription("Time the squad spends roaming the Kills anchor before c` | |
| `Orbit/Plugin.cs:720` | `Plugin` | `outTopLoot(Config.Bind(section, "Top loot cells max", topLoot, new ConfigDescription("LootValue rolls are restricted to the top-N richest cells. Smaller = more ` | |
| `Orbit/Looting/LootConfig.cs:41` | `LootConfig` | `LootingEnabled = config.Bind("01. Essentials", "Enable looting", LootingFactionsDefault,` | |
| `Orbit/Looting/LootConfig.cs:45` | `LootConfig` | `DetectDistance = config.Bind(section, "Detect loot distance (m)", 80f,` | |
| `Orbit/Looting/LootConfig.cs:49` | `LootConfig` | `CorpseRequiresSightOrSquadKill = config.Bind(section, "Corpse requires LoS or squad kill", true,` | |
| `Orbit/Looting/LootConfig.cs:53` | `LootConfig` | `ExtractAllowedFor = config.Bind(section, "Extract allowed for", ExtractFaction.Pmc \| ExtractFaction.PlayerScav,` | |
| `Orbit/Looting/LootConfig.cs:57` | `LootConfig` | `ExtractAtLootValuePlayerScav = config.Bind("03. PlayerScav", "Extract at loot value (₽)", 200000f,` | |
| `Orbit/Looting/LootConfig.cs:61` | `LootConfig` | `SoloLootExtractChancePct = config.Bind(section, "Solo extract on own loot threshold (%)", 50,` | |
| `Orbit/Looting/LootConfig.cs:66` | `LootConfig` | `EmergencyExtractEnabled = config.Bind("01. Essentials", "Emergency extract when wounded", true,` | |
| `Orbit/Looting/LootConfig.cs:70` | `LootConfig` | `ScavLootChancePct = config.Bind(section, "Scav: per-item loot chance (%)", 30,` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Orbit/Plugin.cs:31` | `[BepInPlugin(PluginGuid, PluginName, OrbitVersion)]` | |
| `Orbit/Plugin.cs:32` | `[BepInDependency("xyz.drakia.bigbrain")]` | |
| `Orbit/Plugin.cs:33` | `[BepInDependency("xyz.drakia.waypoints")]` | |
| `Orbit/Plugin.cs:34` | `[BepInDependency("me.sol.sain")]` | |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Log.cs:27` | `Log` | método | `Effective` | private static | |
| `Orbit/Log.cs:34` | `Log` | propriedade | `DebugEnabled` | public static | |
| `Orbit/Log.cs:36` | `Log` | método | `Debug` | public static | |
| `Orbit/Log.cs:48` | `Log` | método | `Debug` | public static | |
| `Orbit/Log.cs:55` | `Log` | método | `Info` | public static | |
| `Orbit/Log.cs:63` | `Log` | método | `Always` | public static | |
| `Orbit/Log.cs:69` | `Log` | método | `Warning` | public static | |
| `Orbit/Log.cs:76` | `Log` | método | `Error` | public static | |
| `Orbit/Log.cs:91` | `DebugMessageHandler` | campo | `_sb` | private readonly | |
| `Orbit/Log.cs:93` | `DebugMessageHandler` | construtor | `DebugMessageHandler` |  | |
| `Orbit/Log.cs:99` | `DebugMessageHandler` | propriedade | `Enabled` | internal | |
| `Orbit/Log.cs:100` | `DebugMessageHandler` | método | `GetText` | internal | |
| `Orbit/Log.cs:102` | `DebugMessageHandler` | método | `AppendLiteral` | public | |
| `Orbit/Log.cs:103` | `DebugMessageHandler` | método | `AppendFormatted` | public | |
| `Orbit/Log.cs:104` | `DebugMessageHandler` | método | `AppendFormatted` | public | |
| `Orbit/Log.cs:105` | `DebugMessageHandler` | método | `AppendFormatted` | public | |
| `Orbit/Log.cs:108` | `DebugMessageHandler` | método | `AppendFormatted` | public | |
| `Orbit/Plugin.cs:38` | `Plugin` | campo | `PluginGuid` | public const | |
| `Orbit/Plugin.cs:39` | `Plugin` | campo | `PluginName` | public const | |
| `Orbit/Plugin.cs:40` | `Plugin` | campo | `OrbitVersion` | public const | |
| `Orbit/Plugin.cs:42` | `Plugin` | campo | `LogSource` | public static | |
| `Orbit/Plugin.cs:49` | `Plugin` | campo | `RoamingScavs` | public static | |
| `Orbit/Plugin.cs:50` | `Plugin` | campo | `RoamingGoons` | public static | |
| `Orbit/Plugin.cs:51` | `Plugin` | campo | `VanillaScavs` | public static | |
| `Orbit/Plugin.cs:52` | `Plugin` | campo | `VanillaGoons` | public static | |
| `Orbit/Plugin.cs:53` | `Plugin` | campo | `VanillaCultists` | public static | |
| `Orbit/Plugin.cs:54` | `Plugin` | campo | `VanillaRaiders` | public static | |
| `Orbit/Plugin.cs:55` | `Plugin` | campo | `VanillaBloodhounds` | public static | |
| `Orbit/Plugin.cs:56` | `Plugin` | campo | `RoamingBloodhounds` | public static | |
| `Orbit/Plugin.cs:57` | `Plugin` | campo | `SquadRally` | public static | |
| `Orbit/Plugin.cs:58` | `Plugin` | campo | `QuietLogging` | public static | |
| `Orbit/Plugin.cs:59` | `Plugin` | campo | `LogLevels` | public static | |
| `Orbit/Plugin.cs:60` | `Plugin` | campo | `PerfLogging` | public static | |
| `Orbit/Plugin.cs:61` | `Plugin` | campo | `DegradedTickrateEnabled` | public static | |
| `Orbit/Plugin.cs:62` | `Plugin` | campo | `DegradedTickrateNearDistance` | public static | |
| `Orbit/Plugin.cs:63` | `Plugin` | campo | `DegradedTickrateFarIntervalSeconds` | public static | |
| `Orbit/Plugin.cs:66` | `Plugin` | campo | `ObjectiveGuardDuration` | public static | |
| `Orbit/Plugin.cs:67` | `Plugin` | campo | `ObjectiveAdjustedGuardDuration` | public static | |
| `Orbit/Plugin.cs:68` | `Plugin` | campo | `ObjectiveGuardDurationCut` | public static | |
| `Orbit/Plugin.cs:71` | `Plugin` | campo | `AdvectionZoneRadiusScale` | public static | |
| `Orbit/Plugin.cs:72` | `Plugin` | campo | `AdvectionZoneForceScale` | public static | |
| `Orbit/Plugin.cs:73` | `Plugin` | campo | `AdvectionZoneRadiusDecayScale` | public static | |
| `Orbit/Plugin.cs:74` | `Plugin` | campo | `ConvergenceEnabled` | public static | |
| `Orbit/Plugin.cs:75` | `Plugin` | campo | `ConvergenceRadiusScale` | public static | |
| `Orbit/Plugin.cs:76` | `Plugin` | campo | `ConvergenceForceScale` | public static | |
| `Orbit/Plugin.cs:79` | `Plugin` | campo | `MainObjectivesEnabledForPlayerScav` | public static | |
| `Orbit/Plugin.cs:80` | `Plugin` | campo | `MainObjectivesCountMinPlayerScav` | public static | |
| `Orbit/Plugin.cs:81` | `Plugin` | campo | `MainObjectivesCountMaxPlayerScav` | public static | |
| `Orbit/Plugin.cs:82` | `Plugin` | campo | `MainObjectivesPlayerScavQuestWeight` | public static | |
| `Orbit/Plugin.cs:83` | `Plugin` | campo | `MainObjectivesPlayerScavKillsWeight` | public static | |
| `Orbit/Plugin.cs:84` | `Plugin` | campo | `MainObjectivesPlayerScavLootValueWeight` | public static | |
| `Orbit/Plugin.cs:85` | `Plugin` | campo | `TimeExtractWindowPlayerScav` | public static | |
| `Orbit/Plugin.cs:89` | `Plugin` | campo | `MainObjectivesEnabled` | public static | |
| `Orbit/Plugin.cs:90` | `Plugin` | campo | `MainObjectivesEnabledForPmc` | public static | |
| `Orbit/Plugin.cs:91` | `Plugin` | campo | `MainObjectivesExtractOnAllCompleted` | public static | |
| `Orbit/Plugin.cs:92` | `Plugin` | campo | `MainObjectivesAttractionMagnitude` | public static | |
| `Orbit/Plugin.cs:93` | `Plugin` | campo | `MainObjectivesKillsRoamForceMagnitude` | public static | |
| `Orbit/Plugin.cs:94` | `Plugin` | campo | `MainObjectivesLootValueTimeoutSeconds` | public static | |
| `Orbit/Plugin.cs:95` | `Plugin` | campo | `MainObjectivesCombatCallerGraceSeconds` | public static | |
| `Orbit/Plugin.cs:96` | `Plugin` | campo | `MainObjectivesRoamSplinterRadius` | public static | |
| `Orbit/Plugin.cs:97` | `Plugin` | campo | `TimeExtractWindowPmc` | public static | |
| `Orbit/Plugin.cs:98` | `Plugin` | campo | `PmcLootCellCooldownSeconds` | public static | |
| `Orbit/Plugin.cs:99` | `Plugin` | campo | `SyntheticVisitCooldownSeconds` | public static | |
| `Orbit/Plugin.cs:100` | `Plugin` | campo | `OpportunisticCorpseScanIntervalSeconds` | public static | |
| `Orbit/Plugin.cs:101` | `Plugin` | campo | `SameFloorLootYTolerance` | public static | |
| `Orbit/Plugin.cs:102` | `Plugin` | campo | `CrossFloorSplinterChance` | public static | |
| `Orbit/Plugin.cs:105` | `Plugin` | campo | `HijackUntar` | public static | |
| `Orbit/Plugin.cs:106` | `Plugin` | campo | `HijackRuaf` | public static | |
| `Orbit/Plugin.cs:107` | `Plugin` | campo | `HijackBlackDivision` | public static | |
| `Orbit/Plugin.cs:108` | `Plugin` | campo | `HijackIsb` | public static | |
| `Orbit/Plugin.cs:109` | `Plugin` | campo | `HijackCombineSoldiers` | public static | |
| `Orbit/Plugin.cs:112` | `Plugin` | campo | `SainPersonalityEnabled` | public static | |
| `Orbit/Plugin.cs:113` | `Plugin` | campo | `SainArchetypeTimmyBrains` | public static | |
| `Orbit/Plugin.cs:114` | `Plugin` | campo | `SainArchetypeCautiousBrains` | public static | |
| `Orbit/Plugin.cs:115` | `Plugin` | campo | `SainArchetypeAverageBrains` | public static | |
| `Orbit/Plugin.cs:116` | `Plugin` | campo | `SainArchetypeAggressiveBrains` | public static | |
| `Orbit/Plugin.cs:117` | `Plugin` | campo | `SainArchetypeVeryAggressiveBrains` | public static | |
| `Orbit/Plugin.cs:118` | `Plugin` | campo | `SainTimmyExtrasEnabled` | public static | |
| `Orbit/Plugin.cs:121` | `Plugin` | campo | `SainTimmyMainMixQ` | public static | |
| `Orbit/Plugin.cs:122` | `Plugin` | campo | `SainTimmyMainMixK` | public static | |
| `Orbit/Plugin.cs:123` | `Plugin` | campo | `SainTimmyMainMixL` | public static | |
| `Orbit/Plugin.cs:124` | `Plugin` | campo | `SainTimmyMainCount` | public static | |
| `Orbit/Plugin.cs:125` | `Plugin` | campo | `SainTimmyExtractThreshold` | public static | |
| `Orbit/Plugin.cs:126` | `Plugin` | campo | `SainTimmyLootCoverage` | public static | |
| `Orbit/Plugin.cs:127` | `Plugin` | campo | `SainTimmySprintPropensity` | public static | |
| `Orbit/Plugin.cs:128` | `Plugin` | campo | `SainTimmyLockedDoorProba` | public static | |
| `Orbit/Plugin.cs:129` | `Plugin` | campo | `SainTimmyMiniLootThreshold` | public static | |
| `Orbit/Plugin.cs:130` | `Plugin` | campo | `SainTimmyScavengeSweepRadius` | public static | |
| `Orbit/Plugin.cs:131` | `Plugin` | campo | `SainTimmySplinterSearchRadius` | public static | |
| `Orbit/Plugin.cs:132` | `Plugin` | campo | `SainTimmyKillsRoamDuration` | public static | |
| `Orbit/Plugin.cs:133` | `Plugin` | campo | `SainTimmyTopLootCellsMax` | public static | |
| `Orbit/Plugin.cs:136` | `Plugin` | campo | `SainCautiousMainMixQ` | public static | |
| `Orbit/Plugin.cs:137` | `Plugin` | campo | `SainCautiousMainMixK` | public static | |
| `Orbit/Plugin.cs:138` | `Plugin` | campo | `SainCautiousMainMixL` | public static | |
| `Orbit/Plugin.cs:139` | `Plugin` | campo | `SainCautiousMainCount` | public static | |
| `Orbit/Plugin.cs:140` | `Plugin` | campo | `SainCautiousExtractThreshold` | public static | |
| `Orbit/Plugin.cs:141` | `Plugin` | campo | `SainCautiousLootCoverage` | public static | |
| `Orbit/Plugin.cs:142` | `Plugin` | campo | `SainCautiousSprintPropensity` | public static | |
| `Orbit/Plugin.cs:143` | `Plugin` | campo | `SainCautiousLockedDoorProba` | public static | |
| `Orbit/Plugin.cs:144` | `Plugin` | campo | `SainCautiousMiniLootThreshold` | public static | |
| `Orbit/Plugin.cs:145` | `Plugin` | campo | `SainCautiousScavengeSweepRadius` | public static | |
| `Orbit/Plugin.cs:146` | `Plugin` | campo | `SainCautiousSplinterSearchRadius` | public static | |
| `Orbit/Plugin.cs:147` | `Plugin` | campo | `SainCautiousKillsRoamDuration` | public static | |
| `Orbit/Plugin.cs:148` | `Plugin` | campo | `SainCautiousTopLootCellsMax` | public static | |
| `Orbit/Plugin.cs:151` | `Plugin` | campo | `SainAverageMainMixQ` | public static | |
| `Orbit/Plugin.cs:152` | `Plugin` | campo | `SainAverageMainMixK` | public static | |
| `Orbit/Plugin.cs:153` | `Plugin` | campo | `SainAverageMainMixL` | public static | |
| `Orbit/Plugin.cs:154` | `Plugin` | campo | `SainAverageMainCount` | public static | |
| `Orbit/Plugin.cs:155` | `Plugin` | campo | `SainAverageExtractThreshold` | public static | |
| `Orbit/Plugin.cs:156` | `Plugin` | campo | `SainAverageLootCoverage` | public static | |
| `Orbit/Plugin.cs:157` | `Plugin` | campo | `SainAverageSprintPropensity` | public static | |
| `Orbit/Plugin.cs:158` | `Plugin` | campo | `SainAverageLockedDoorProba` | public static | |
| `Orbit/Plugin.cs:159` | `Plugin` | campo | `SainAverageMiniLootThreshold` | public static | |
| `Orbit/Plugin.cs:160` | `Plugin` | campo | `SainAverageScavengeSweepRadius` | public static | |
| `Orbit/Plugin.cs:161` | `Plugin` | campo | `SainAverageSplinterSearchRadius` | public static | |
| `Orbit/Plugin.cs:162` | `Plugin` | campo | `SainAverageKillsRoamDuration` | public static | |
| `Orbit/Plugin.cs:163` | `Plugin` | campo | `SainAverageTopLootCellsMax` | public static | |
| `Orbit/Plugin.cs:166` | `Plugin` | campo | `SainAggressiveMainMixQ` | public static | |
| `Orbit/Plugin.cs:167` | `Plugin` | campo | `SainAggressiveMainMixK` | public static | |
| `Orbit/Plugin.cs:168` | `Plugin` | campo | `SainAggressiveMainMixL` | public static | |
| `Orbit/Plugin.cs:169` | `Plugin` | campo | `SainAggressiveMainCount` | public static | |
| `Orbit/Plugin.cs:170` | `Plugin` | campo | `SainAggressiveExtractThreshold` | public static | |
| `Orbit/Plugin.cs:171` | `Plugin` | campo | `SainAggressiveLootCoverage` | public static | |
| `Orbit/Plugin.cs:172` | `Plugin` | campo | `SainAggressiveSprintPropensity` | public static | |
| `Orbit/Plugin.cs:173` | `Plugin` | campo | `SainAggressiveLockedDoorProba` | public static | |
| `Orbit/Plugin.cs:174` | `Plugin` | campo | `SainAggressiveMiniLootThreshold` | public static | |
| `Orbit/Plugin.cs:175` | `Plugin` | campo | `SainAggressiveScavengeSweepRadius` | public static | |
| `Orbit/Plugin.cs:176` | `Plugin` | campo | `SainAggressiveSplinterSearchRadius` | public static | |
| `Orbit/Plugin.cs:177` | `Plugin` | campo | `SainAggressiveKillsRoamDuration` | public static | |
| `Orbit/Plugin.cs:178` | `Plugin` | campo | `SainAggressiveTopLootCellsMax` | public static | |
| `Orbit/Plugin.cs:181` | `Plugin` | campo | `SainVeryAggressiveMainMixQ` | public static | |
| `Orbit/Plugin.cs:182` | `Plugin` | campo | `SainVeryAggressiveMainMixK` | public static | |
| `Orbit/Plugin.cs:183` | `Plugin` | campo | `SainVeryAggressiveMainMixL` | public static | |
| `Orbit/Plugin.cs:184` | `Plugin` | campo | `SainVeryAggressiveMainCount` | public static | |
| `Orbit/Plugin.cs:185` | `Plugin` | campo | `SainVeryAggressiveExtractThreshold` | public static | |
| `Orbit/Plugin.cs:186` | `Plugin` | campo | `SainVeryAggressiveLootCoverage` | public static | |
| `Orbit/Plugin.cs:187` | `Plugin` | campo | `SainVeryAggressiveSprintPropensity` | public static | |
| `Orbit/Plugin.cs:188` | `Plugin` | campo | `SainVeryAggressiveLockedDoorProba` | public static | |
| `Orbit/Plugin.cs:189` | `Plugin` | campo | `SainVeryAggressiveMiniLootThreshold` | public static | |
| `Orbit/Plugin.cs:190` | `Plugin` | campo | `SainVeryAggressiveScavengeSweepRadius` | public static | |
| `Orbit/Plugin.cs:191` | `Plugin` | campo | `SainVeryAggressiveSplinterSearchRadius` | public static | |
| `Orbit/Plugin.cs:192` | `Plugin` | campo | `SainVeryAggressiveKillsRoamDuration` | public static | |
| `Orbit/Plugin.cs:193` | `Plugin` | campo | `SainVeryAggressiveTopLootCellsMax` | public static | |
| `Orbit/Plugin.cs:196` | `Plugin` | campo | `UntarPluginGuid` | private const | |
| `Orbit/Plugin.cs:197` | `Plugin` | campo | `RuafPluginGuid` | private const | |
| `Orbit/Plugin.cs:198` | `Plugin` | campo | `BlackDivPluginGuid` | private const | |
| `Orbit/Plugin.cs:203` | `Plugin` | campo | `IsbPluginGuid` | private const | |
| `Orbit/Plugin.cs:204` | `Plugin` | campo | `CombineSoldiersPluginGuid` | private const | |
| `Orbit/Plugin.cs:206` | `Plugin` | método | `Awake` | private | |
| `Orbit/Plugin.cs:218` | `Plugin` | método | `DelayedLoad` | private | |
| `Orbit/Plugin.cs:328` | `Plugin` | método | `WaitForHandbook` | private | |
| `Orbit/Plugin.cs:354` | `Plugin` | método | `ApplyFactionTakeoverToggle` | private static | |
| `Orbit/Plugin.cs:383` | `Plugin` | método | `EnableSafe` | private static | |
| `Orbit/Plugin.cs:395` | `Plugin` | método | `SetupConfig` | private | |
| `Orbit/Plugin.cs:397` | `Plugin` | campo | `essentials` | const | |
| `Orbit/Plugin.cs:398` | `Plugin` | campo | `general` | const | |
| `Orbit/Plugin.cs:399` | `Plugin` | campo | `takeover` | const | |
| `Orbit/Plugin.cs:400` | `Plugin` | campo | `playerScav` | const | |
| `Orbit/Plugin.cs:401` | `Plugin` | campo | `mainSetup` | const | |
| `Orbit/Plugin.cs:402` | `Plugin` | campo | `mainTune` | const | |
| `Orbit/Plugin.cs:403` | `Plugin` | campo | `zones` | const | |
| `Orbit/Plugin.cs:404` | `Plugin` | campo | `poiGuard` | const | |
| `Orbit/Plugin.cs:586` | `Plugin` | método | `BindPerformanceConfig` | private | |
| `Orbit/Plugin.cs:588` | `Plugin` | campo | `perf` | const | |
| `Orbit/Plugin.cs:600` | `Plugin` | método | `BindSainPersonalityConfigs` | private | |
| `Orbit/Plugin.cs:602` | `Plugin` | campo | `gen` | const | |
| `Orbit/Plugin.cs:603` | `Plugin` | campo | `timmy` | const | |
| `Orbit/Plugin.cs:604` | `Plugin` | campo | `cautio` | const | |
| `Orbit/Plugin.cs:605` | `Plugin` | campo | `averag` | const | |
| `Orbit/Plugin.cs:606` | `Plugin` | campo | `aggres` | const | |
| `Orbit/Plugin.cs:607` | `Plugin` | campo | `veryag` | const | |
| `Orbit/Plugin.cs:697` | `Plugin` | método | `BindArchetype` | private | |
| `Orbit/Plugin.cs:723` | `Plugin` | método | `AdvectionZoneParametersChanged` | private static | |
| `Orbit/Plugin.cs:729` | `Plugin` | método | `ConvergenceParametersChanged` | private static | |
| `Orbit/Api/OrbitTelemetry.cs:20` | `OrbitTelemetry` | propriedade | `IsAvailable` | public static | |
| `Orbit/Api/OrbitTelemetry.cs:26` | `OrbitTelemetry` | campo | `MainObjectivesRevision` | public static | |
| `Orbit/Api/OrbitTelemetry.cs:33` | `OrbitTelemetry` | método | `GetBotObjective` | public static | |
| `Orbit/Api/OrbitTelemetry.cs:91` | `OrbitTelemetry` | método | `GetFieldSnapshot` | public static | |
| `Orbit/Api/OrbitTelemetry.cs:149` | `OrbitTelemetry` | método | `GetMainObjectivesSnapshot` | public static | |
| `Orbit/Api/OrbitTelemetry.cs:204` | `OrbitBotObjective` | campo | `Status` | public | |
| `Orbit/Api/OrbitTelemetry.cs:205` | `OrbitBotObjective` | campo | `Category` | public | |
| `Orbit/Api/OrbitTelemetry.cs:206` | `OrbitBotObjective` | campo | `IsLeader` | public | |
| `Orbit/Api/OrbitTelemetry.cs:207` | `OrbitBotObjective` | campo | `ObjectiveX` | public | |
| `Orbit/Api/OrbitTelemetry.cs:208` | `OrbitBotObjective` | campo | `ObjectiveY` | public | |
| `Orbit/Api/OrbitTelemetry.cs:209` | `OrbitBotObjective` | campo | `ObjectiveZ` | public | |
| `Orbit/Api/OrbitTelemetry.cs:211` | `OrbitBotObjective` | campo | `ExtractReason` | public | |
| `Orbit/Api/OrbitTelemetry.cs:216` | `OrbitFieldSnapshot` | campo | `GridCols` | public | |
| `Orbit/Api/OrbitTelemetry.cs:217` | `OrbitFieldSnapshot` | campo | `GridRows` | public | |
| `Orbit/Api/OrbitTelemetry.cs:218` | `OrbitFieldSnapshot` | campo | `WorldMinX` | public | |
| `Orbit/Api/OrbitTelemetry.cs:219` | `OrbitFieldSnapshot` | campo | `WorldMinZ` | public | |
| `Orbit/Api/OrbitTelemetry.cs:220` | `OrbitFieldSnapshot` | campo | `CellSize` | public | |
| `Orbit/Api/OrbitTelemetry.cs:221` | `OrbitFieldSnapshot` | campo | `Advection` | public | |
| `Orbit/Api/OrbitTelemetry.cs:222` | `OrbitFieldSnapshot` | campo | `Zones` | public | |
| `Orbit/Api/OrbitTelemetry.cs:227` | `OrbitFieldCell` | campo | `X` | public | |
| `Orbit/Api/OrbitTelemetry.cs:228` | `OrbitFieldCell` | campo | `Y` | public | |
| `Orbit/Api/OrbitTelemetry.cs:229` | `OrbitFieldCell` | campo | `Fx` | public | |
| `Orbit/Api/OrbitTelemetry.cs:230` | `OrbitFieldCell` | campo | `Fz` | public | |
| `Orbit/Api/OrbitTelemetry.cs:235` | `OrbitFieldZone` | campo | `X` | public | |
| `Orbit/Api/OrbitTelemetry.cs:236` | `OrbitFieldZone` | campo | `Y` | public | |
| `Orbit/Api/OrbitTelemetry.cs:237` | `OrbitFieldZone` | campo | `Radius` | public | |
| `Orbit/Api/OrbitTelemetry.cs:238` | `OrbitFieldZone` | campo | `Force` | public | |
| `Orbit/Api/OrbitTelemetry.cs:239` | `OrbitFieldZone` | campo | `Decay` | public | |
| `Orbit/Api/OrbitTelemetry.cs:244` | `OrbitSquadMainObjectives` | campo | `SquadId` | public | |
| `Orbit/Api/OrbitTelemetry.cs:245` | `OrbitSquadMainObjectives` | campo | `MemberProfileIds` | public | |
| `Orbit/Api/OrbitTelemetry.cs:246` | `OrbitSquadMainObjectives` | campo | `MainObjectives` | public | |
| `Orbit/Api/OrbitTelemetry.cs:252` | `OrbitMainObjective` | campo | `Type` | public | |
| `Orbit/Api/OrbitTelemetry.cs:253` | `OrbitMainObjective` | campo | `CellX` | public | |
| `Orbit/Api/OrbitTelemetry.cs:254` | `OrbitMainObjective` | campo | `CellY` | public | |
| `Orbit/Api/OrbitTelemetry.cs:255` | `OrbitMainObjective` | campo | `X` | public | |
| `Orbit/Api/OrbitTelemetry.cs:256` | `OrbitMainObjective` | campo | `Y` | public | |
| `Orbit/Api/OrbitTelemetry.cs:257` | `OrbitMainObjective` | campo | `Z` | public | |
| `Orbit/Api/OrbitTelemetry.cs:258` | `OrbitMainObjective` | campo | `Completed` | public | |
| `Orbit/Api/OrbitTelemetry.cs:259` | `OrbitMainObjective` | campo | `KillsRoamStartedAt` | public | |
| `Orbit/Api/OrbitTelemetry.cs:260` | `OrbitMainObjective` | campo | `KillsRoamTargetDuration` | public | |
| `Orbit/Api/OrbitTelemetry.cs:261` | `OrbitMainObjective` | campo | `LootValueEnteredAt` | public | |
| `Orbit/Api/OrbitTelemetry.cs:262` | `OrbitMainObjective` | campo | `LootValueTotal` | public | |
| `Orbit/Api/OrbitTelemetry.cs:263` | `OrbitMainObjective` | campo | `LootValueInterrupted` | public | |
| `Orbit/Api/OrbitTelemetry.cs:264` | `OrbitMainObjective` | campo | `QuestTriggerId` | public | |
| `Orbit/Api/OrbitTelemetry.cs:265` | `OrbitMainObjective` | campo | `QuestTitle` | public | |
| `Orbit/Brain/OrbitBrainLayer.cs:21` | `IdleAction` | método | `Start` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:22` | `IdleAction` | método | `Stop` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:23` | `IdleAction` | método | `Update` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:35` | `OrbitBrainLayer` | campo | `LayerName` | private const | |
| `Orbit/Brain/OrbitBrainLayer.cs:37` | `OrbitBrainLayer` | campo | `_orbit` | private readonly | |
| `Orbit/Brain/OrbitBrainLayer.cs:38` | `OrbitBrainLayer` | campo | `_agent` | private readonly | |
| `Orbit/Brain/OrbitBrainLayer.cs:39` | `OrbitBrainLayer` | campo | `_excluded` | private readonly | |
| `Orbit/Brain/OrbitBrainLayer.cs:40` | `OrbitBrainLayer` | campo | `_botCollider` | private readonly | |
| `Orbit/Brain/OrbitBrainLayer.cs:44` | `OrbitBrainLayer` | campo | `SainCombatLayerName` | private const | |
| `Orbit/Brain/OrbitBrainLayer.cs:45` | `OrbitBrainLayer` | campo | `_sainCombatActive` | private | |
| `Orbit/Brain/OrbitBrainLayer.cs:46` | `OrbitBrainLayer` | campo | `_sainCombatEndedAt` | private | |
| `Orbit/Brain/OrbitBrainLayer.cs:49` | `OrbitBrainLayer` | campo | `_lastIsActive` | private | |
| `Orbit/Brain/OrbitBrainLayer.cs:50` | `OrbitBrainLayer` | campo | `_lastIsActiveDiagAt` | private | |
| `Orbit/Brain/OrbitBrainLayer.cs:54` | `OrbitBrainLayer` | campo | `_excludedRoleSubstrings` | private static readonly | |
| `Orbit/Brain/OrbitBrainLayer.cs:58` | `OrbitBrainLayer` | campo | `_vanillaScavs` | private static | |
| `Orbit/Brain/OrbitBrainLayer.cs:59` | `OrbitBrainLayer` | campo | `_vanillaGoons` | private static | |
| `Orbit/Brain/OrbitBrainLayer.cs:60` | `OrbitBrainLayer` | campo | `_vanillaCultists` | private static | |
| `Orbit/Brain/OrbitBrainLayer.cs:61` | `OrbitBrainLayer` | campo | `_vanillaRaiders` | private static | |
| `Orbit/Brain/OrbitBrainLayer.cs:62` | `OrbitBrainLayer` | campo | `_vanillaBloodhounds` | private static | |
| `Orbit/Brain/OrbitBrainLayer.cs:64` | `OrbitBrainLayer` | método | `AddExcludedRoleSubstring` | public static | |
| `Orbit/Brain/OrbitBrainLayer.cs:69` | `OrbitBrainLayer` | método | `SetVanillaScavExclusion` | public static | |
| `Orbit/Brain/OrbitBrainLayer.cs:70` | `OrbitBrainLayer` | método | `SetVanillaGoonExclusion` | public static | |
| `Orbit/Brain/OrbitBrainLayer.cs:71` | `OrbitBrainLayer` | método | `SetVanillaCultistExclusion` | public static | |
| `Orbit/Brain/OrbitBrainLayer.cs:72` | `OrbitBrainLayer` | método | `SetVanillaRaiderExclusion` | public static | |
| `Orbit/Brain/OrbitBrainLayer.cs:73` | `OrbitBrainLayer` | método | `SetVanillaBloodhoundExclusion` | public static | |
| `Orbit/Brain/OrbitBrainLayer.cs:75` | `OrbitBrainLayer` | método | `IsExcludedRole` | private static | |
| `Orbit/Brain/OrbitBrainLayer.cs:129` | `OrbitBrainLayer` | construtor | `OrbitBrainLayer` |  | |
| `Orbit/Brain/OrbitBrainLayer.cs:154` | `OrbitBrainLayer` | método | `OnDead` | private | |
| `Orbit/Brain/OrbitBrainLayer.cs:169` | `OrbitBrainLayer` | método | `OnLayerChanged` | private | |
| `Orbit/Brain/OrbitBrainLayer.cs:203` | `OrbitBrainLayer` | método | `GetName` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:205` | `OrbitBrainLayer` | método | `GetNextAction` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:207` | `OrbitBrainLayer` | método | `IsActive` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:230` | `OrbitBrainLayer` | método | `IsCurrentActionEnding` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:232` | `OrbitBrainLayer` | método | `BuildDebugText` | public override | |
| `Orbit/Brain/OrbitBrainLayer.cs:265` | `OrbitBrainLayer` | método | `GenerateUtilityReport` | private | |
| `Orbit/Config/ConfigBundle.cs:15` | `ConfigBundle` | campo | `_filePath` | private readonly | |
| `Orbit/Config/ConfigBundle.cs:17` | `ConfigBundle` | construtor | `ConfigBundle` |  | |
| `Orbit/Config/ConfigBundle.cs:34` | `ConfigBundle` | propriedade | `Value` | public | |
| `Orbit/Config/ConfigBundle.cs:36` | `ConfigBundle` | método | `Reload` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:11` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:12` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:13` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:14` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:15` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:16` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:17` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:18` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:19` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:20` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:21` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:22` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:23` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:24` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:25` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `Orbit/Config/ConfigurationManagerAttributes.cs:26` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
| `Orbit/Config/Primitives.cs:14` | `Range` | propriedade | `Zero` | public static | |
| `Orbit/Config/Primitives.cs:15` | `Range` | propriedade | `ZeroOne` | public static | |
| `Orbit/Config/Primitives.cs:17` | `Range` | propriedade | `Min` | public | |
| `Orbit/Config/Primitives.cs:18` | `Range` | propriedade | `Max` | public | |
| `Orbit/Config/Primitives.cs:20` | `Range` | método | `SampleGaussian` | public | |
| `Orbit/Config/Primitives.cs:35` | `Range` | método | `SampleUniform` | public | |
| `Orbit/Config/WaypointConfig.cs:15` | `WaypointConfig` | campo | `MapGeometries` | public readonly | |
| `Orbit/Config/WaypointConfig.cs:16` | `WaypointConfig` | campo | `MapZones` | public readonly | |
| `Orbit/Config/WaypointConfig.cs:18` | `WaypointConfig` | construtor | `WaypointConfig` |  | |
| `Orbit/Config/WaypointConfig.cs:31` | `MapGeometry` | propriedade | `Min` | public | |
| `Orbit/Config/WaypointConfig.cs:32` | `MapGeometry` | propriedade | `Max` | public | |
| `Orbit/Config/WaypointConfig.cs:33` | `MapGeometry` | propriedade | `CellSize` | public | |
| `Orbit/Config/WaypointConfig.cs:38` | `MapZone` | propriedade | `BuiltinZones` | public | |
| `Orbit/Config/WaypointConfig.cs:39` | `MapZone` | propriedade | `CustomZones` | public | |
| `Orbit/Config/WaypointConfig.cs:43` | `MapZone` | propriedade | `Convergence` | public | |
| `Orbit/Config/WaypointConfig.cs:53` | `Convergence` | propriedade | `Radius` | public | |
| `Orbit/Config/WaypointConfig.cs:54` | `Convergence` | propriedade | `Force` | public | |
| `Orbit/Config/WaypointConfig.cs:55` | `Convergence` | propriedade | `Enabled` | public | |
| `Orbit/Config/WaypointConfig.cs:57` | `Convergence` | construtor | `Convergence` |  | |
| `Orbit/Config/WaypointConfig.cs:64` | `WaypointConfig` | método | `DefaultConvergenceFor` | public static | |
| `Orbit/Config/WaypointConfig.cs:73` | `BuiltinZone` | propriedade | `Radius` | public | |
| `Orbit/Config/WaypointConfig.cs:74` | `BuiltinZone` | propriedade | `Force` | public | |
| `Orbit/Config/WaypointConfig.cs:75` | `BuiltinZone` | propriedade | `Decay` | public | |
| `Orbit/Config/WaypointConfig.cs:82` | `CustomZone` | propriedade | `Position` | public | |
| `Orbit/Config/WaypointConfig.cs:83` | `CustomZone` | propriedade | `Radius` | public | |
| `Orbit/Config/WaypointConfig.cs:84` | `CustomZone` | propriedade | `Force` | public | |
| `Orbit/Config/WaypointConfig.cs:85` | `CustomZone` | propriedade | `Decay` | public | |
| `Orbit/Config/WaypointConfig.cs:90` | `Defaults` | campo | `MapGeometries` | public static readonly | |
| `Orbit/Config/WaypointConfig.cs:107` | `Defaults` | campo | `MapZones` | public static readonly | |
| `Orbit/Config/WaypointConfig.cs:119` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:120` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:122` | `Defaults` | método | `Range` | new | |
| `Orbit/Config/WaypointConfig.cs:136` | `Defaults` | método | `Range` | new | |
| `Orbit/Config/WaypointConfig.cs:149` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:150` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:152` | `Defaults` | método | `Range` | new | |
| `Orbit/Config/WaypointConfig.cs:170` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:171` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:172` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:173` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:175` | `Defaults` | método | `Range` | new | |
| `Orbit/Config/WaypointConfig.cs:183` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:184` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:185` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:186` | `Defaults` | método | `Vector2` | new | |
| `Orbit/Config/WaypointConfig.cs:188` | `Defaults` | método | `Range` | new | |
| `Orbit/Core/OrbitManager.cs:25` | `OrbitManager` | método | `RegisterComponentsDelegate` | public | |
| `Orbit/Core/OrbitManager.cs:26` | `OrbitManager` | método | `RegisterActionsDelegate` | public | |
| `Orbit/Core/OrbitManager.cs:27` | `OrbitManager` | método | `RegisterStrategiesDelegate` | public | |
| `Orbit/Core/OrbitManager.cs:29` | `OrbitManager` | campo | `OnRegisterAgentComponents` | public static | |
| `Orbit/Core/OrbitManager.cs:30` | `OrbitManager` | campo | `OnRegisterSquadComponents` | public static | |
| `Orbit/Core/OrbitManager.cs:32` | `OrbitManager` | campo | `OnRegisterActions` | public static | |
| `Orbit/Core/OrbitManager.cs:33` | `OrbitManager` | campo | `OnRegisterStrategies` | public static | |
| `Orbit/Core/OrbitManager.cs:35` | `OrbitManager` | campo | `MapId` | public readonly | |
| `Orbit/Core/OrbitManager.cs:36` | `OrbitManager` | campo | `Waypoints` | public readonly | |
| `Orbit/Core/OrbitManager.cs:38` | `OrbitManager` | campo | `AgentData` | public readonly | |
| `Orbit/Core/OrbitManager.cs:39` | `OrbitManager` | campo | `SquadData` | public readonly | |
| `Orbit/Core/OrbitManager.cs:41` | `OrbitManager` | campo | `NavJobExecutor` | public readonly | |
| `Orbit/Core/OrbitManager.cs:43` | `OrbitManager` | campo | `MovementSystem` | public readonly | |
| `Orbit/Core/OrbitManager.cs:44` | `OrbitManager` | campo | `LookSystem` | public readonly | |
| `Orbit/Core/OrbitManager.cs:45` | `OrbitManager` | campo | `WaypointSystem` | public readonly | |
| `Orbit/Core/OrbitManager.cs:46` | `OrbitManager` | campo | `DoorSystem` | public readonly | |
| `Orbit/Core/OrbitManager.cs:48` | `OrbitManager` | campo | `ActionManager` | public readonly | |
| `Orbit/Core/OrbitManager.cs:49` | `OrbitManager` | campo | `StrategyManager` | public readonly | |
| `Orbit/Core/OrbitManager.cs:51` | `OrbitManager` | campo | `SquadRegistry` | public readonly | |
| `Orbit/Core/OrbitManager.cs:53` | `OrbitManager` | campo | `_botRoster` | private readonly | |
| `Orbit/Core/OrbitManager.cs:54` | `OrbitManager` | campo | `_liveAgents` | private readonly | |
| `Orbit/Core/OrbitManager.cs:56` | `OrbitManager` | campo | `EmergencyExtractExfilProximitySqr` | private const | |
| `Orbit/Core/OrbitManager.cs:57` | `OrbitManager` | campo | `EmergencyExtractStuckMoveRadiusSqr` | private const | |
| `Orbit/Core/OrbitManager.cs:60` | `OrbitManager` | campo | `EmergencyExtractStuckSeconds` | private const | |
| `Orbit/Core/OrbitManager.cs:61` | `OrbitManager` | campo | `_emergencyExtractDespawn` | private readonly | |
| `Orbit/Core/OrbitManager.cs:63` | `OrbitManager` | construtor | `OrbitManager` |  | |
| `Orbit/Core/OrbitManager.cs:106` | `OrbitManager` | método | `AddAgent` | public | |
| `Orbit/Core/OrbitManager.cs:124` | `OrbitManager` | método | `RemoveAgent` | public | |
| `Orbit/Core/OrbitManager.cs:137` | `OrbitManager` | método | `Update` | public | |
| `Orbit/Core/OrbitManager.cs:151` | `OrbitManager` | método | `TickEmergencyExtractWatchdog` | private | |
| `Orbit/Core/OrbitManager.cs:184` | `OrbitManager` | método | `RegisterComponents` | private | |
| `Orbit/Core/OrbitManager.cs:198` | `OrbitManager` | método | `RegisterActions` | private | |
| `Orbit/Core/OrbitManager.cs:212` | `OrbitManager` | método | `RegisterStrategies` | private | |
| `Orbit/Core/Registries.cs:25` | `BotRoster` | campo | `_agents` | private readonly | |
| `Orbit/Core/Registries.cs:27` | `BotRoster` | método | `AddAgent` | public | |
| `Orbit/Core/Registries.cs:41` | `BotRoster` | método | `RemoveAgent` | public | |
| `Orbit/Core/Registries.cs:52` | `BotRoster` | método | `IsOrbitActive` | public | |
| `Orbit/Core/Registries.cs:65` | `BotRoster` | método | `GetAgent` | public | |
| `Orbit/Core/Registries.cs:81` | `SquadRegistry` | campo | `_squadIdMap` | private readonly | |
| `Orbit/Core/Registries.cs:83` | `SquadRegistry` | método | `AddAgent` | public | |
| `Orbit/Core/Registries.cs:117` | `SquadRegistry` | método | `RemoveAgent` | public | |
| `Orbit/Core/Registries.cs:151` | `SquadRegistry` | método | `AddNewSquad` | private | |
| `Orbit/Core/Registries.cs:200` | `SquadRegistry` | campo | `SainResolveTimeoutSeconds` | private const | |
| `Orbit/Core/Registries.cs:209` | `SquadRegistry` | método | `TryResolvePersonality` | public | |
| `Orbit/Core/Registries.cs:233` | `SquadRegistry` | método | `AnyMemberActive` | private static | |
| `Orbit/Core/Registries.cs:244` | `SquadRegistry` | método | `IsPmcRole` | private static | |
| `Orbit/Core/TaskInfrastructure.cs:24` | `DefinitionRegistry` | campo | `_defs` | private readonly | |
| `Orbit/Core/TaskInfrastructure.cs:26` | `DefinitionRegistry` | propriedade | `Values` | public | |
| `Orbit/Core/TaskInfrastructure.cs:28` | `DefinitionRegistry` | método | `Add` | public | |
| `Orbit/Core/TaskInfrastructure.cs:33` | `DefinitionRegistry` | método | `Remove` | public | |
| `Orbit/Core/TaskInfrastructure.cs:46` | `BaseTaskManager` | campo | `Tasks` | public readonly | |
| `Orbit/Core/TaskInfrastructure.cs:48` | `BaseTaskManager` | método | `RemoveEntity` | public | |
| `Orbit/Core/TaskInfrastructure.cs:56` | `BaseTaskManager` | método | `UpdateScores` | protected | |
| `Orbit/Core/TaskInfrastructure.cs:63` | `BaseTaskManager` | método | `UpdateTasks` | protected | |
| `Orbit/Core/TaskInfrastructure.cs:70` | `BaseTaskManager` | método | `PickTask` | protected | |
| `Orbit/Core/TaskInfrastructure.cs:110` | `BaseTaskManager` | método | `ToString` | public override | |
| `Orbit/Core/TaskInfrastructure.cs:116` | `ActionManager` | método | `Update` | public | |
| `Orbit/Core/TaskInfrastructure.cs:124` | `ActionManager` | método | `PickTasks` | private | |
| `Orbit/Core/TaskInfrastructure.cs:155` | `StrategyManager` | campo | `_pacing` | private readonly | |
| `Orbit/Core/TaskInfrastructure.cs:157` | `StrategyManager` | método | `Update` | public | |
| `Orbit/Core/TaskInfrastructure.cs:167` | `StrategyManager` | método | `PickTasks` | private | |
| `Orbit/Entities/Agent.cs:18` | `Agent` | campo | `IsActive` | public | |
| `Orbit/Entities/Agent.cs:19` | `Agent` | campo | `IsLeader` | public | |
| `Orbit/Entities/Agent.cs:20` | `Agent` | campo | `Squad` | public | |
| `Orbit/Entities/Agent.cs:22` | `Agent` | campo | `Bot` | public readonly | |
| `Orbit/Entities/Agent.cs:23` | `Agent` | campo | `Player` | public readonly | |
| `Orbit/Entities/Agent.cs:25` | `Agent` | campo | `Movement` | public readonly | |
| `Orbit/Entities/Agent.cs:26` | `Agent` | campo | `Stuck` | public readonly | |
| `Orbit/Entities/Agent.cs:27` | `Agent` | campo | `Look` | public readonly | |
| `Orbit/Entities/Agent.cs:29` | `Agent` | campo | `Objective` | public readonly | |
| `Orbit/Entities/Agent.cs:30` | `Agent` | campo | `Guard` | public readonly | |
| `Orbit/Entities/Agent.cs:41` | `Agent` | campo | `LastFailedPoiId` | public | |
| `Orbit/Entities/Agent.cs:48` | `Agent` | campo | `OwnKillCorpseLocId` | public | |
| `Orbit/Entities/Agent.cs:56` | `Agent` | campo | `ConsecutiveSamePoiFailures` | public | |
| `Orbit/Entities/Agent.cs:65` | `Agent` | campo | `LoSBlockedPoiId` | public | |
| `Orbit/Entities/Agent.cs:68` | `Agent` | campo | `LoSBlockedSinceTime` | public | |
| `Orbit/Entities/Agent.cs:79` | `Agent` | campo | `GuardOnLootPoiSinceTime` | public | |
| `Orbit/Entities/Agent.cs:89` | `Agent` | campo | `RecentOpenedDoors` | public readonly | |
| `Orbit/Entities/Agent.cs:99` | `Agent` | campo | `RecentPoiBlacklistTimes` | public readonly | |
| `Orbit/Entities/Agent.cs:109` | `Agent` | campo | `OwnExtractLootThreshold` | public | |
| `Orbit/Entities/Agent.cs:115` | `Agent` | campo | `SoloExtractRequested` | public | |
| `Orbit/Entities/Agent.cs:116` | `Agent` | campo | `SoloExtractReason` | public | |
| `Orbit/Entities/Agent.cs:117` | `Agent` | campo | `SoloExtractTarget` | public | |
| `Orbit/Entities/Agent.cs:118` | `Agent` | campo | `SoloLootThresholdRolled` | public | |
| `Orbit/Entities/Agent.cs:125` | `Agent` | campo | `SoloExtractIsEmergency` | public | |
| `Orbit/Entities/Agent.cs:126` | `Agent` | campo | `EmergencyHpLow` | public | |
| `Orbit/Entities/Agent.cs:127` | `Agent` | campo | `EmergencyHpLowTime` | public | |
| `Orbit/Entities/Agent.cs:130` | `Agent` | campo | `EmergencyLowSince` | public | |
| `Orbit/Entities/Agent.cs:133` | `Agent` | campo | `EmergencyHpHist` | public readonly | |
| `Orbit/Entities/Agent.cs:134` | `Agent` | campo | `EmergencyHpHistTime` | public readonly | |
| `Orbit/Entities/Agent.cs:135` | `Agent` | campo | `EmergencyHpHistCount` | public | |
| `Orbit/Entities/Agent.cs:138` | `Agent` | campo | `EmergencyExtractStillSince` | public | |
| `Orbit/Entities/Agent.cs:139` | `Agent` | campo | `EmergencyExtractLastPos` | public | |
| `Orbit/Entities/Agent.cs:146` | `Agent` | campo | `OwnMiniLootValueThreshold` | public | |
| `Orbit/Entities/Agent.cs:153` | `Agent` | campo | `ValueSkippedPoiIds` | public readonly | |
| `Orbit/Entities/Agent.cs:155` | `Agent` | campo | `_bodyTransform` | private readonly | |
| `Orbit/Entities/Agent.cs:163` | `Agent` | método | `ToString` | public override | |
| `Orbit/Entities/AgentComponents.cs:21` | `AreaSweepJob` | campo | `Handle` | public | |
| `Orbit/Entities/AgentComponents.cs:22` | `AreaSweepJob` | campo | `Commands` | public | |
| `Orbit/Entities/AgentComponents.cs:23` | `AreaSweepJob` | campo | `Hits` | public | |
| `Orbit/Entities/AgentComponents.cs:36` | `Guard` | campo | `Status` | public | |
| `Orbit/Entities/AgentComponents.cs:37` | `Guard` | campo | `CoverPoint` | public | |
| `Orbit/Entities/AgentComponents.cs:38` | `Guard` | campo | `AreaSweepJob` | public | |
| `Orbit/Entities/AgentComponents.cs:39` | `Guard` | campo | `WatchTimeout` | public | |
| `Orbit/Entities/AgentComponents.cs:40` | `Guard` | campo | `WatchDirections` | public readonly | |
| `Orbit/Entities/AgentComponents.cs:42` | `Guard` | método | `ToString` | public override | |
| `Orbit/Entities/AgentComponents.cs:56` | `Look` | campo | `Target` | public | |
| `Orbit/Entities/AgentComponents.cs:57` | `Look` | campo | `Type` | public | |
| `Orbit/Entities/AgentComponents.cs:78` | `Movement` | campo | `Infinity` | public static readonly | |
| `Orbit/Entities/AgentComponents.cs:82` | `Movement` | campo | `Target` | public | |
| `Orbit/Entities/AgentComponents.cs:83` | `Movement` | campo | `Path` | public | |
| `Orbit/Entities/AgentComponents.cs:84` | `Movement` | campo | `Status` | public | |
| `Orbit/Entities/AgentComponents.cs:86` | `Movement` | campo | `CurrentCorner` | public | |
| `Orbit/Entities/AgentComponents.cs:87` | `Movement` | campo | `Retry` | public | |
| `Orbit/Entities/AgentComponents.cs:89` | `Movement` | campo | `Speed` | public | |
| `Orbit/Entities/AgentComponents.cs:90` | `Movement` | campo | `Pose` | public | |
| `Orbit/Entities/AgentComponents.cs:91` | `Movement` | campo | `Sprint` | public | |
| `Orbit/Entities/AgentComponents.cs:92` | `Movement` | campo | `Prone` | public | |
| `Orbit/Entities/AgentComponents.cs:93` | `Movement` | campo | `Urgency` | public | |
| `Orbit/Entities/AgentComponents.cs:98` | `Movement` | campo | `DoorInteractHoldUntil` | public | |
| `Orbit/Entities/AgentComponents.cs:106` | `Movement` | campo | `VoxelUpdatePacing` | public readonly | |
| `Orbit/Entities/AgentComponents.cs:108` | `Movement` | método | `ToString` | public override | |
| `Orbit/Entities/AgentComponents.cs:132` | `HardStuck` | campo | `PositionHistory` | public readonly | |
| `Orbit/Entities/AgentComponents.cs:133` | `HardStuck` | campo | `AverageSpeed` | public readonly | |
| `Orbit/Entities/AgentComponents.cs:135` | `HardStuck` | campo | `Status` | public | |
| `Orbit/Entities/AgentComponents.cs:136` | `HardStuck` | campo | `LastUpdate` | public | |
| `Orbit/Entities/AgentComponents.cs:137` | `HardStuck` | campo | `Timer` | public | |
| `Orbit/Entities/AgentComponents.cs:141` | `HardStuck` | campo | `TeleportCount` | public | |
| `Orbit/Entities/AgentComponents.cs:142` | `HardStuck` | campo | `LastTeleportPos` | public | |
| `Orbit/Entities/AgentComponents.cs:144` | `HardStuck` | método | `ToString` | public override | |
| `Orbit/Entities/AgentComponents.cs:153` | `SoftStuck` | campo | `LastPosition` | public | |
| `Orbit/Entities/AgentComponents.cs:154` | `SoftStuck` | campo | `LastSpeed` | public | |
| `Orbit/Entities/AgentComponents.cs:156` | `SoftStuck` | campo | `Status` | public | |
| `Orbit/Entities/AgentComponents.cs:157` | `SoftStuck` | campo | `LastUpdate` | public | |
| `Orbit/Entities/AgentComponents.cs:158` | `SoftStuck` | campo | `Timer` | public | |
| `Orbit/Entities/AgentComponents.cs:161` | `SoftStuck` | método | `Reset` | public | |
| `Orbit/Entities/AgentComponents.cs:167` | `SoftStuck` | método | `ToString` | public override | |
| `Orbit/Entities/AgentComponents.cs:173` | `Stuck` | campo | `Pacing` | public readonly | |
| `Orbit/Entities/AgentComponents.cs:175` | `Stuck` | campo | `Hard` | public | |
| `Orbit/Entities/AgentComponents.cs:176` | `Stuck` | campo | `Soft` | public | |
| `Orbit/Entities/AgentComponents.cs:181` | `Stuck` | campo | `IdleRescueAnchor` | public | |
| `Orbit/Entities/AgentComponents.cs:182` | `Stuck` | campo | `IdleRescueSince` | public | |
| `Orbit/Entities/AgentComponents.cs:183` | `Stuck` | campo | `IdleRescued` | public | |
| `Orbit/Entities/AgentComponents.cs:188` | `Stuck` | campo | `SpawnIslandPos` | public | |
| `Orbit/Entities/AgentComponents.cs:189` | `Stuck` | campo | `SpawnIslandSeenAt` | public | |
| `Orbit/Entities/AgentComponents.cs:190` | `Stuck` | campo | `SpawnIslandRescued` | public | |
| `Orbit/Entities/AgentComponents.cs:191` | `Stuck` | campo | `SpawnIslandAttempts` | public | |
| `Orbit/Entities/AgentComponents.cs:192` | `Stuck` | campo | `SpawnIslandNextProbeAt` | public | |
| `Orbit/Entities/AgentComponents.cs:194` | `Stuck` | método | `ToString` | public override | |
| `Orbit/Entities/Entity.cs:13` | `Entity` | campo | `Id` | public readonly | |
| `Orbit/Entities/Entity.cs:15` | `Entity` | campo | `TaskScores` | public readonly | |
| `Orbit/Entities/Entity.cs:16` | `Entity` | campo | `TaskAssignment` | public | |
| `Orbit/Entities/Entity.cs:18` | `Entity` | método | `Equals` | public | |
| `Orbit/Entities/Entity.cs:25` | `Entity` | método | `Equals` | public override | |
| `Orbit/Entities/Entity.cs:32` | `Entity` | método | `GetHashCode` | public override | |
| `Orbit/Entities/Entity.cs:34` | `Entity` | campo | `operator` | public static | |
| `Orbit/Entities/EntityStorage.cs:27` | `ComponentArray` | campo | `_data` | private readonly | |
| `Orbit/Entities/EntityStorage.cs:35` | `ComponentArray` | método | `Add` | public | |
| `Orbit/Entities/EntityStorage.cs:52` | `ComponentArray` | método | `Remove` | public | |
| `Orbit/Entities/EntityStorage.cs:60` | `ComponentArray` | método | `ToString` | public override | |
| `Orbit/Entities/EntityStorage.cs:69` | `EntityArray` | campo | `Values` | public readonly | |
| `Orbit/Entities/EntityStorage.cs:71` | `EntityArray` | campo | `_idSlots` | private readonly | |
| `Orbit/Entities/EntityStorage.cs:72` | `EntityArray` | campo | `_freeIds` | private readonly | |
| `Orbit/Entities/EntityStorage.cs:84` | `EntityArray` | método | `Reserve` | protected | |
| `Orbit/Entities/EntityStorage.cs:103` | `EntityArray` | método | `Remove` | public | |
| `Orbit/Entities/EntityStorage.cs:142` | `AgentArray` | método | `Add` | public | |
| `Orbit/Entities/EntityStorage.cs:153` | `SquadArray` | método | `Add` | public | |
| `Orbit/Entities/EntityStorage.cs:174` | `Dataset` | campo | `Entities` | public readonly | |
| `Orbit/Entities/EntityStorage.cs:176` | `Dataset` | campo | `_components` | private readonly | |
| `Orbit/Entities/EntityStorage.cs:177` | `Dataset` | campo | `_componentsTypeMap` | private readonly | |
| `Orbit/Entities/EntityStorage.cs:179` | `Dataset` | método | `AddEntityComponents` | protected | |
| `Orbit/Entities/EntityStorage.cs:185` | `Dataset` | método | `RemoveEntity` | public | |
| `Orbit/Entities/EntityStorage.cs:192` | `Dataset` | método | `RegisterComponent` | public | |
| `Orbit/Entities/EntityStorage.cs:198` | `Dataset` | método | `GetComponentArray` | public | |
| `Orbit/Entities/EntityStorage.cs:203` | `Dataset` | método | `ToString` | public override | |
| `Orbit/Entities/EntityStorage.cs:208` | `AgentData` | método | `AddEntity` | public | |
| `Orbit/Entities/EntityStorage.cs:218` | `SquadData` | método | `AddEntity` | public | |
| `Orbit/Entities/MainObjective.cs:33` | `MainObjective` | campo | `Type` | public | |
| `Orbit/Entities/MainObjective.cs:35` | `MainObjective` | campo | `CellCoords` | public | |
| `Orbit/Entities/MainObjective.cs:39` | `MainObjective` | campo | `Position` | public | |
| `Orbit/Entities/MainObjective.cs:40` | `MainObjective` | campo | `Completed` | public | |
| `Orbit/Entities/MainObjective.cs:47` | `MainObjective` | campo | `KillsRoamStartedAt` | public | |
| `Orbit/Entities/MainObjective.cs:51` | `MainObjective` | campo | `KillsRoamTargetDuration` | public | |
| `Orbit/Entities/MainObjective.cs:56` | `MainObjective` | campo | `LootValueStartedAt` | public | |
| `Orbit/Entities/MainObjective.cs:60` | `MainObjective` | campo | `LootValueEnteredAt` | public | |
| `Orbit/Entities/MainObjective.cs:65` | `MainObjective` | campo | `LootValueElapsedEngaged` | public | |
| `Orbit/Entities/MainObjective.cs:69` | `MainObjective` | campo | `LootValueLastEngagedAt` | public | |
| `Orbit/Entities/MainObjective.cs:73` | `MainObjective` | campo | `LootValueInterrupted` | public | |
| `Orbit/Entities/MainObjective.cs:77` | `MainObjective` | campo | `LootValueTotal` | public | |
| `Orbit/Entities/MainObjective.cs:83` | `MainObjective` | campo | `QuestTriggerId` | public | |
| `Orbit/Entities/MainObjective.cs:86` | `MainObjective` | campo | `QuestTitle` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:21` | `Objective` | campo | `Status` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:22` | `Objective` | campo | `Location` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:23` | `Objective` | campo | `ArrivalPath` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:31` | `Objective` | campo | `SplinterParent` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:42` | `Objective` | campo | `DispatchTime` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:51` | `Objective` | campo | `ExfilOutsideTriggerSince` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:53` | `Objective` | método | `ToString` | public override | |
| `Orbit/Entities/ObjectiveComponents.cs:66` | `SquadObjective` | campo | `Location` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:67` | `SquadObjective` | campo | `LocationPrevious` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:68` | `SquadObjective` | campo | `CoverPoints` | public readonly | |
| `Orbit/Entities/ObjectiveComponents.cs:70` | `SquadObjective` | campo | `Status` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:72` | `SquadObjective` | campo | `StartTime` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:73` | `SquadObjective` | campo | `Duration` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:74` | `SquadObjective` | campo | `DurationAdjusted` | public | |
| `Orbit/Entities/ObjectiveComponents.cs:76` | `SquadObjective` | método | `ToString` | public override | |
| `Orbit/Entities/Squad.cs:16` | `Squad` | campo | `Members` | public readonly | |
| `Orbit/Entities/Squad.cs:17` | `Squad` | campo | `Objective` | public readonly | |
| `Orbit/Entities/Squad.cs:18` | `Squad` | campo | `TargetMembersCount` | public readonly | |
| `Orbit/Entities/Squad.cs:29` | `Squad` | campo | `CompletedPoiIds` | public readonly | |
| `Orbit/Entities/Squad.cs:37` | `Squad` | campo | `LootCellCooldowns` | public readonly | |
| `Orbit/Entities/Squad.cs:45` | `Squad` | campo | `CellFloorAssignments` | public readonly | |
| `Orbit/Entities/Squad.cs:51` | `Squad` | campo | `LastLootCell` | public | |
| `Orbit/Entities/Squad.cs:58` | `Squad` | campo | `LastKnownCell` | public | |
| `Orbit/Entities/Squad.cs:65` | `Squad` | campo | `RecentlyRefreshedCells` | public readonly | |
| `Orbit/Entities/Squad.cs:73` | `Squad` | campo | `SpawnCell` | public | |
| `Orbit/Entities/Squad.cs:80` | `Squad` | campo | `ExtractRequested` | public | |
| `Orbit/Entities/Squad.cs:87` | `Squad` | campo | `ExtractRequestedReason` | public | |
| `Orbit/Entities/Squad.cs:94` | `Squad` | campo | `ExtractValueRandomization` | public | |
| `Orbit/Entities/Squad.cs:102` | `Squad` | campo | `ConsecutiveDispatchFailures` | public | |
| `Orbit/Entities/Squad.cs:111` | `Squad` | campo | `ConsecutiveFailedDispatches` | public | |
| `Orbit/Entities/Squad.cs:118` | `Squad` | campo | `RecentlyVisitedPoiCooldowns` | public readonly | |
| `Orbit/Entities/Squad.cs:126` | `Squad` | campo | `TimeExtractThresholdSeconds` | public | |
| `Orbit/Entities/Squad.cs:135` | `Squad` | campo | `MainObjectives` | public | |
| `Orbit/Entities/Squad.cs:140` | `Squad` | campo | `CombatCallerMemberIdx` | public | |
| `Orbit/Entities/Squad.cs:144` | `Squad` | campo | `CombatCallerLastSeenAt` | public | |
| `Orbit/Entities/Squad.cs:149` | `Squad` | campo | `CombatCallerPosition` | public | |
| `Orbit/Entities/Squad.cs:157` | `Squad` | campo | `PreInterruptObjectiveLocation` | public | |
| `Orbit/Entities/Squad.cs:163` | `Squad` | campo | `LastOpportunisticCorpseScanTime` | public | |
| `Orbit/Entities/Squad.cs:169` | `Squad` | campo | `CorpseWatchdogLocId` | public | |
| `Orbit/Entities/Squad.cs:170` | `Squad` | campo | `CorpseWatchdogSince` | public | |
| `Orbit/Entities/Squad.cs:176` | `Squad` | campo | `LastDecisionTickTime` | public | |
| `Orbit/Entities/Squad.cs:179` | `Squad` | campo | `DecisionThrottled` | public | |
| `Orbit/Entities/Squad.cs:188` | `Squad` | campo | `SpawnPosition` | public | |
| `Orbit/Entities/Squad.cs:195` | `Squad` | campo | `DerivedEntryPoint` | public | |
| `Orbit/Entities/Squad.cs:196` | `Squad` | campo | `ExfilEligibilityLogged` | public | |
| `Orbit/Entities/Squad.cs:200` | `Squad` | campo | `NearestExfilCached` | public | |
| `Orbit/Entities/Squad.cs:201` | `Squad` | campo | `NearestExfilCachedAt` | public | |
| `Orbit/Entities/Squad.cs:207` | `Squad` | campo | `Archetype` | public | |
| `Orbit/Entities/Squad.cs:214` | `Squad` | campo | `Personality` | public | |
| `Orbit/Entities/Squad.cs:222` | `Squad` | campo | `SainResolutionPending` | public | |
| `Orbit/Entities/Squad.cs:229` | `Squad` | campo | `SainResolveDeadline` | public | |
| `Orbit/Entities/Squad.cs:236` | `Squad` | campo | `CombatCallerWaypoint` | public | |
| `Orbit/Entities/Squad.cs:244` | `Squad` | campo | `PendingOwnKillKillerAgentId` | public | |
| `Orbit/Entities/Squad.cs:251` | `Squad` | campo | `PendingOwnKillCorpseLocId` | public | |
| `Orbit/Entities/Squad.cs:261` | `Squad` | campo | `PendingDeadMemberRecoveryProfileId` | public | |
| `Orbit/Entities/Squad.cs:268` | `Squad` | campo | `PendingDeadMemberRecoveryValue` | public | |
| `Orbit/Entities/Squad.cs:275` | `Squad` | campo | `ForceUnlockDoorIds` | public readonly | |
| `Orbit/Entities/Squad.cs:283` | `Squad` | campo | `OpenCarverDoors` | public readonly | |
| `Orbit/Entities/Squad.cs:291` | `Squad` | campo | `FailedDoorUnlockIds` | public readonly | |
| `Orbit/Entities/Squad.cs:293` | `Squad` | campo | `Leader` | public | |
| `Orbit/Entities/Squad.cs:301` | `Squad` | método | `AddAgent` | public | |
| `Orbit/Entities/Squad.cs:303` | `Squad` | método | `RemoveAgent` | public | |
| `Orbit/Entities/Squad.cs:305` | `Squad` | método | `ToString` | public override | |
| `Orbit/Helpers/BotTypeUtils.cs:70` | `BotTypeUtils` | método | `HasScav` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:71` | `BotTypeUtils` | método | `HasPmc` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:72` | `BotTypeUtils` | método | `HasPlayerScav` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:73` | `BotTypeUtils` | método | `HasRaider` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:74` | `BotTypeUtils` | método | `HasCultist` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:75` | `BotTypeUtils` | método | `HasBoss` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:76` | `BotTypeUtils` | método | `HasFollower` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:77` | `BotTypeUtils` | método | `HasBloodhound` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:78` | `BotTypeUtils` | método | `HasGoon` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:82` | `BotTypeUtils` | método | `IsBotEnabled` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:85` | `BotTypeUtils` | método | `IsBotEnabled` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:88` | `BotTypeUtils` | método | `IsBotEnabled` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:139` | `BotTypeUtils` | método | `IsPMC` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:142` | `BotTypeUtils` | método | `IsScav` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:149` | `BotTypeUtils` | método | `IsGoon` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:158` | `BotTypeUtils` | método | `IsCultist` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:167` | `BotTypeUtils` | método | `IsRaider` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:171` | `BotTypeUtils` | método | `IsBloodhound` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:176` | `BotTypeUtils` | método | `IsBoss` | public static | |
| `Orbit/Helpers/BotTypeUtils.cs:203` | `BotTypeUtils` | método | `WillBeAPlayerScav` | public static | |
| `Orbit/Helpers/DoorNavMesh.cs:24` | `DoorNavMesh` | campo | `_linksByDoorInstanceId` | private static readonly | |
| `Orbit/Helpers/DoorNavMesh.cs:25` | `DoorNavMesh` | campo | `_linksByDoorId` | private static readonly | |
| `Orbit/Helpers/DoorNavMesh.cs:26` | `DoorNavMesh` | campo | `_carverOpenedDoorIds` | private static readonly | |
| `Orbit/Helpers/DoorNavMesh.cs:29` | `DoorNavMesh` | método | `RegisterLink` | public static | |
| `Orbit/Helpers/DoorNavMesh.cs:40` | `DoorNavMesh` | método | `GetLink` | public static | |
| `Orbit/Helpers/DoorNavMesh.cs:51` | `DoorNavMesh` | método | `OpenCarver` | public static | |
| `Orbit/Helpers/DoorNavMesh.cs:66` | `DoorNavMesh` | método | `CloseCarver` | public static | |
| `Orbit/Helpers/DoorNavMesh.cs:77` | `DoorNavMesh` | método | `IsCarverOpened` | public static | |
| `Orbit/Helpers/DoorNavMesh.cs:83` | `DoorNavMesh` | método | `LogLinkCensus` | public static | |
| `Orbit/Helpers/DoorRoutingDiag.cs:17` | `DoorRoutingDiag` | campo | `AfterDelaySeconds` | private const | |
| `Orbit/Helpers/DoorRoutingDiag.cs:21` | `Pending` | campo | `Door` | public | |
| `Orbit/Helpers/DoorRoutingDiag.cs:22` | `Pending` | campo | `Link` | public | |
| `Orbit/Helpers/DoorRoutingDiag.cs:23` | `Pending` | campo | `Origin` | public | |
| `Orbit/Helpers/DoorRoutingDiag.cs:24` | `Pending` | campo | `Target` | public | |
| `Orbit/Helpers/DoorRoutingDiag.cs:25` | `Pending` | campo | `Label` | public | |
| `Orbit/Helpers/DoorRoutingDiag.cs:26` | `Pending` | campo | `DueTime` | public | |
| `Orbit/Helpers/DoorRoutingDiag.cs:29` | `DoorRoutingDiag` | campo | `_pending` | private static readonly | |
| `Orbit/Helpers/DoorRoutingDiag.cs:30` | `DoorRoutingDiag` | campo | `_path` | private static readonly | |
| `Orbit/Helpers/DoorRoutingDiag.cs:33` | `DoorRoutingDiag` | método | `LogBefore` | public static | |
| `Orbit/Helpers/DoorRoutingDiag.cs:55` | `DoorRoutingDiag` | método | `Tick` | public static | |
| `Orbit/Helpers/DoorRoutingDiag.cs:69` | `DoorRoutingDiag` | método | `Snapshot` | private static | |
| `Orbit/Helpers/DoorRoutingDiag.cs:86` | `DoorRoutingDiag` | método | `CarverStr` | private static | |
| `Orbit/Helpers/MiscHelpers.cs:16` | `ListHelpers` | método | `SwapRemove` | public static | |
| `Orbit/Helpers/MiscHelpers.cs:29` | `ListHelpers` | método | `SwapRemoveAt` | public static | |
| `Orbit/Helpers/MiscHelpers.cs:40` | `VectorExtensions` | método | `ToVector2` | public static | |
| `Orbit/Helpers/MiscHelpers.cs:43` | `VectorExtensions` | método | `ToVector3` | public static | |
| `Orbit/Helpers/MiscHelpers.cs:52` | `TimePacing` | campo | `Interval` | public readonly | |
| `Orbit/Helpers/MiscHelpers.cs:53` | `TimePacing` | campo | `_triggerTime` | private | |
| `Orbit/Helpers/MiscHelpers.cs:56` | `TimePacing` | método | `Blocked` | public | |
| `Orbit/Helpers/MiscHelpers.cs:64` | `TimePacing` | método | `Allowed` | public | |
| `Orbit/Helpers/MiscHelpers.cs:75` | `FramePacing` | campo | `_triggerCount` | private | |
| `Orbit/Helpers/MiscHelpers.cs:78` | `FramePacing` | método | `Blocked` | public | |
| `Orbit/Helpers/MiscHelpers.cs:86` | `FramePacing` | método | `Allowed` | public | |
| `Orbit/Helpers/MiscHelpers.cs:100` | `RollingAverage` | campo | `_buffer` | private readonly | |
| `Orbit/Helpers/MiscHelpers.cs:101` | `RollingAverage` | campo | `_writeIndex` | private | |
| `Orbit/Helpers/MiscHelpers.cs:102` | `RollingAverage` | campo | `_sum` | private | |
| `Orbit/Helpers/MiscHelpers.cs:103` | `RollingAverage` | campo | `_count` | private | |
| `Orbit/Helpers/MiscHelpers.cs:104` | `RollingAverage` | campo | `_updatesSinceRecalc` | private | |
| `Orbit/Helpers/MiscHelpers.cs:112` | `RollingAverage` | método | `Update` | public | |
| `Orbit/Helpers/MiscHelpers.cs:135` | `RollingAverage` | método | `Recalculate` | private | |
| `Orbit/Helpers/MiscHelpers.cs:143` | `RollingAverage` | método | `Reset` | public | |
| `Orbit/Helpers/MiscHelpers.cs:158` | `ColliderDistanceComparer` | método | `Compare` | public | |
| `Orbit/Helpers/MiscHelpers.cs:172` | `ControllerExtensions` | método | `IsChangingWeaponNonLinq` | public static | |
| `Orbit/Helpers/MiscHelpers.cs:182` | `ControllerExtensions` | método | `HasAnyHandsActionNonLinq` | public static | |
| `Orbit/Helpers/PathHelper.cs:12` | `PathHelper` | método | `ClosestPointOnLine` | public static | |
| `Orbit/Helpers/PathHelper.cs:31` | `PathHelper` | método | `ClosestPointOnLine` | public static | |
| `Orbit/Helpers/PathHelper.cs:49` | `PathHelper` | método | `TotalLength` | public static | |
| `Orbit/Helpers/PathHelper.cs:75` | `PathHelper` | método | `CalcForwardPoint` | public static | |
| `Orbit/Helpers/PathHelper.cs:109` | `PathHelper` | método | `Segments2dIntersectXZ` | public static | |
| `Orbit/Helpers/PathHelper.cs:132` | `PathHelper` | método | `CalculatePathAngleJitter` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:13` | `PerfMonitor` | campo | `WindowSeconds` | private const | |
| `Orbit/Helpers/PerfMonitor.cs:14` | `PerfMonitor` | campo | `HitchThreshold` | private const | |
| `Orbit/Helpers/PerfMonitor.cs:15` | `PerfMonitor` | campo | `BigHitchThreshold` | private const | |
| `Orbit/Helpers/PerfMonitor.cs:17` | `PerfMonitor` | campo | `_windowStart` | private static | |
| `Orbit/Helpers/PerfMonitor.cs:18` | `PerfMonitor` | campo | `_frames` | private static | |
| `Orbit/Helpers/PerfMonitor.cs:19` | `PerfMonitor` | campo | `_sumDt` | private static | |
| `Orbit/Helpers/PerfMonitor.cs:20` | `PerfMonitor` | campo | `_maxDt` | private static | |
| `Orbit/Helpers/PerfMonitor.cs:21` | `PerfMonitor` | campo | `_hitches` | private static | |
| `Orbit/Helpers/PerfMonitor.cs:22` | `PerfMonitor` | campo | `_bigHitches` | private static | |
| `Orbit/Helpers/PerfMonitor.cs:23` | `PerfMonitor` | campo | `_gc0` | private static | |
| `Orbit/Helpers/PerfMonitor.cs:28` | `PerfMonitor` | campo | `SpawnIslandProbes` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:29` | `PerfMonitor` | campo | `RallyWaypointsCreated` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:30` | `PerfMonitor` | campo | `SweepJobsSubmitted` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:31` | `PerfMonitor` | campo | `SweepJobsCompleted` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:32` | `PerfMonitor` | campo | `SweepJobsDrained` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:33` | `PerfMonitor` | campo | `NavJobsQueuedPeak` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:36` | `PerfMonitor` | método | `Reset` | public static | |
| `Orbit/Helpers/PerfMonitor.cs:53` | `PerfMonitor` | método | `Tick` | public static | |
| `Orbit/Helpers/PositionHistory.cs:14` | `PositionHistory` | campo | `_bufferSize` | private readonly | |
| `Orbit/Helpers/PositionHistory.cs:15` | `PositionHistory` | campo | `_positions` | private readonly | |
| `Orbit/Helpers/PositionHistory.cs:16` | `PositionHistory` | campo | `_writeIndex` | private | |
| `Orbit/Helpers/PositionHistory.cs:17` | `PositionHistory` | campo | `_validCount` | private | |
| `Orbit/Helpers/PositionHistory.cs:19` | `PositionHistory` | construtor | `PositionHistory` |  | |
| `Orbit/Helpers/PositionHistory.cs:27` | `PositionHistory` | método | `Update` | public | |
| `Orbit/Helpers/PositionHistory.cs:35` | `PositionHistory` | método | `GetDistanceSqr` | public | |
| `Orbit/Helpers/PositionHistory.cs:56` | `PositionHistory` | método | `Reset` | public | |
| `Orbit/Helpers/SprintGate.cs:11` | `SprintGate` | método | `IsAllowedByFaction` | public static | |
| `Orbit/Looting/HandbookPriceCache.cs:21` | `HandbookPriceCache` | campo | `_prices` | private static | |
| `Orbit/Looting/HandbookPriceCache.cs:23` | `HandbookPriceCache` | propriedade | `Loaded` | public static | |
| `Orbit/Looting/HandbookPriceCache.cs:24` | `HandbookPriceCache` | propriedade | `Count` | public static | |
| `Orbit/Looting/HandbookPriceCache.cs:26` | `HandbookPriceCache` | método | `TryGet` | public static | |
| `Orbit/Looting/HandbookPriceCache.cs:40` | `HandbookPriceCache` | método | `Init` | public static | |
| `Orbit/Looting/HandbookPriceCache.cs:75` | `HandbookPriceCache` | método | `LoadFromHttp` | private static | |
| `Orbit/Looting/HandbookPriceCache.cs:81` | `HandbookPriceCache` | método | `LoadFromDisk` | private static | |
| `Orbit/Looting/HandbookPriceCache.cs:93` | `HandbookPriceCache` | método | `ParseHandbook` | private static | |
| `Orbit/Looting/ItemPriceLookup.cs:9` | `ItemPriceLookup` | método | `GetPrice` | public static | |
| `Orbit/Looting/ItemPriceLookup.cs:23` | `ItemPriceLookup` | método | `GetPricePerSlot` | public static | |
| `Orbit/Looting/ItemPriceLookup.cs:32` | `ItemPriceLookup` | método | `SumInventoryWorth` | public static | |
| `Orbit/Looting/LootConfig.cs:8` | `LootConfig` | campo | `LootingFactionsDefault` | public const | |
| `Orbit/Looting/LootConfig.cs:11` | `LootConfig` | campo | `LootTimeout` | public const | |
| `Orbit/Looting/LootConfig.cs:14` | `LootConfig` | campo | `ExtractAtLootValuePmc` | public const | |
| `Orbit/Looting/LootConfig.cs:16` | `LootConfig` | campo | `LootingEnabled` | public static | |
| `Orbit/Looting/LootConfig.cs:17` | `LootConfig` | campo | `DetectDistance` | public static | |
| `Orbit/Looting/LootConfig.cs:18` | `LootConfig` | campo | `CorpseRequiresSightOrSquadKill` | public static | |
| `Orbit/Looting/LootConfig.cs:19` | `LootConfig` | campo | `ExtractAllowedFor` | public static | |
| `Orbit/Looting/LootConfig.cs:20` | `LootConfig` | campo | `ExtractAtLootValuePlayerScav` | public static | |
| `Orbit/Looting/LootConfig.cs:21` | `LootConfig` | campo | `SoloLootExtractChancePct` | public static | |
| `Orbit/Looting/LootConfig.cs:22` | `LootConfig` | campo | `EmergencyExtractEnabled` | public static | |
| `Orbit/Looting/LootConfig.cs:23` | `LootConfig` | campo | `ScavLootChancePct` | public static | |
| `Orbit/Looting/LootConfig.cs:30` | `LootConfig` | campo | `SwapMargin` | public const | |
| `Orbit/Looting/LootConfig.cs:32` | `LootConfig` | campo | `_initialized` | private static | |
| `Orbit/Looting/LootConfig.cs:34` | `LootConfig` | método | `Init` | public static | |
| `Orbit/Looting/LootConfig.cs:39` | `LootConfig` | campo | `section` | const | |
| `Orbit/Looting/LootStats.cs:5` | `LootStats` | campo | `TotalGained` | public | |
| `Orbit/Looting/LootStats.cs:6` | `LootStats` | campo | `InventoryValue` | public | |
| `Orbit/Looting/LootStats.cs:7` | `LootStats` | campo | `SpawnValue` | public | |
| `Orbit/Looting/LootStats.cs:8` | `LootStats` | campo | `FreeGridCells` | public | |
| `Orbit/Looting/LootStats.cs:9` | `LootStats` | campo | `LastItemsTaken` | public | |
| `Orbit/Looting/LootStats.cs:15` | `LootStats` | campo | `LastMaxPerSlotSeen` | public | |
| `Orbit/Looting/LootStats.cs:21` | `LootStats` | campo | `LastHadBypassItem` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:22` | `OrbitLootHandler` | campo | `DefaultMinPickupPrice` | internal const | |
| `Orbit/Looting/OrbitLootHandler.cs:23` | `OrbitLootHandler` | campo | `ContainerOpenAnimMs` | private const | |
| `Orbit/Looting/OrbitLootHandler.cs:24` | `OrbitLootHandler` | campo | `InitialSearchMs` | private const | |
| `Orbit/Looting/OrbitLootHandler.cs:25` | `OrbitLootHandler` | campo | `PerItemRevealMs` | private const | |
| `Orbit/Looting/OrbitLootHandler.cs:26` | `OrbitLootHandler` | campo | `MaxRevealCapMs` | private const | |
| `Orbit/Looting/OrbitLootHandler.cs:27` | `OrbitLootHandler` | campo | `InstantGrabDelayMs` | private const | |
| `Orbit/Looting/OrbitLootHandler.cs:29` | `OrbitLootHandler` | campo | `CorpseLootableSlotsPmc` | private static readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:38` | `OrbitLootHandler` | campo | `CorpseLootableSlotsNonPmc` | private static readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:48` | `OrbitLootHandler` | campo | `SearchableCorpseSlots` | private static readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:54` | `OrbitLootHandler` | campo | `_bot` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:55` | `OrbitLootHandler` | campo | `_cts` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:67` | `OrbitLootHandler` | campo | `_lastLootActivityTime` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:69` | `OrbitLootHandler` | campo | `LootSessionInactivityTimeoutSeconds` | private const | |
| `Orbit/Looting/OrbitLootHandler.cs:72` | `OrbitLootHandler` | método | `BumpLootActivity` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:76` | `OrbitLootHandler` | campo | `_currentSourceRoot` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:80` | `OrbitLootHandler` | campo | `_swappedWeaponIds` | private readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:85` | `OrbitLootHandler` | campo | `_allowWeaponSwapPath` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:93` | `OrbitLootHandler` | campo | `_postSwapWeapons` | private readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:96` | `OrbitLootHandler` | propriedade | `Stats` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:97` | `OrbitLootHandler` | propriedade | `LootTaskRunning` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:99` | `OrbitLootHandler` | propriedade | `CurrentTarget` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:100` | `OrbitLootHandler` | propriedade | `CurrentTargetKind` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:101` | `OrbitLootHandler` | propriedade | `ApproachPosition` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:102` | `OrbitLootHandler` | propriedade | `TargetWorldPosition` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:103` | `OrbitLootHandler` | propriedade | `ForceEnabled` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:105` | `OrbitLootHandler` | propriedade | `Nick` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:107` | `OrbitLootHandler` | método | `Init` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:123` | `OrbitLootHandler` | método | `Update` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:137` | `OrbitLootHandler` | método | `StartLooting` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:168` | `OrbitLootHandler` | método | `RunAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:227` | `OrbitLootHandler` | método | `LookAtLootTarget` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:242` | `OrbitLootHandler` | método | `FreezeBotForLootSession` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:261` | `OrbitLootHandler` | método | `UnfreezeBotAfterLootSession` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:277` | `OrbitLootHandler` | método | `StopLooting` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:284` | `OrbitLootHandler` | método | `Cancel` | public | |
| `Orbit/Looting/OrbitLootHandler.cs:291` | `OrbitLootHandler` | método | `GetMinPickupPrice` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:299` | `OrbitLootHandler` | método | `LootContainerAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:337` | `OrbitLootHandler` | método | `LootContainerDrainAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:579` | `OrbitLootHandler` | método | `ResolveBestGearForEmptySlot` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:596` | `OrbitLootHandler` | método | `CanEquipWeaponIntoEmptySlot` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:609` | `OrbitLootHandler` | método | `LootCorpseAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:984` | `OrbitLootHandler` | campo | `_cycleWarningSeen` | private static readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:986` | `OrbitLootHandler` | método | `IsDescendantOfWeaponSet` | private static | |
| `Orbit/Looting/OrbitLootHandler.cs:989` | `OrbitLootHandler` | campo | `maxDepth` | const | |
| `Orbit/Looting/OrbitLootHandler.cs:1016` | `OrbitLootHandler` | método | `DrainProgressiveAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:1046` | `OrbitLootHandler` | método | `LootLooseItemAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:1061` | `OrbitLootHandler` | método | `TransferItemAsync` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1064` | `OrbitLootHandler` | método | `TransferItemAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:1130` | `OrbitLootHandler` | método | `SyncBotWeaponStateAfterSwap` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1152` | `OrbitLootHandler` | método | `WaitForHandsControllerSettleAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:1154` | `OrbitLootHandler` | campo | `maxWaitMs` | const | |
| `Orbit/Looting/OrbitLootHandler.cs:1155` | `OrbitLootHandler` | campo | `pollIntervalMs` | const | |
| `Orbit/Looting/OrbitLootHandler.cs:1180` | `OrbitLootHandler` | método | `SyncBotWeaponStateAtSessionEnd` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1198` | `OrbitLootHandler` | método | `IsDescendantOfSwappedWeapon` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1213` | `OrbitLootHandler` | método | `PickupLooseAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:1251` | `OrbitLootHandler` | método | `ValidatePickup` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1308` | `OrbitLootHandler` | método | `IsBotScav` | private static | |
| `Orbit/Looting/OrbitLootHandler.cs:1316` | `OrbitLootHandler` | método | `FindPlace` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1327` | `OrbitLootHandler` | método | `RunTransactionAsync` | private async | |
| `Orbit/Looting/OrbitLootHandler.cs:1345` | `OrbitLootHandler` | método | `RecordPickup` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1359` | `OrbitLootHandler` | método | `EnumerateItemsForDrain` | private static | |
| `Orbit/Looting/OrbitLootHandler.cs:1389` | `OrbitLootHandler` | método | `CollectImmediateChildren` | private static | |
| `Orbit/Looting/OrbitLootHandler.cs:1408` | `OrbitLootHandler` | método | `IsValueGateBypass` | private static | |
| `Orbit/Looting/OrbitLootHandler.cs:1431` | `OrbitLootHandler` | método | `FitsPostSwapWeapon` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1473` | `OrbitLootHandler` | método | `ResolvePostSwapWeapons` | private | |
| `Orbit/Looting/OrbitLootHandler.cs:1512` | `OrbitLootHandler` | método | `DescribeFreeSpace` | private static | |
| `Orbit/Looting/OrbitLootHandler.cs:1523` | `OrbitLootHandler` | método | `AppendSlotFreeSpace` | private static | |
| `Orbit/Looting/OrbitLootHandler.cs:1551` | `DrainEntry` | campo | `Item` | public readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:1552` | `DrainEntry` | campo | `Path` | public readonly | |
| `Orbit/Looting/OrbitLootHandler.cs:1553` | `DrainEntry` | construtor | `DrainEntry` |  | |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:12` | `ArmorScorer` | campo | `ArmorClassWeight` | private const | |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:13` | `ArmorScorer` | campo | `DurabilityWeight` | private const | |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:14` | `ArmorScorer` | campo | `PriceTieBreakerWeight` | private const | |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:16` | `ArmorScorer` | método | `Score` | public static | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:29` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:30` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:35` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:36` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:37` | `WouldSwapResult` | propriedade | `No` | public static | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:45` | `ArmorSwapper` | método | `WouldSwap` | public static | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:60` | `ArmorSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:71` | `ArmorSwapper` | método | `TryEquipOnlyAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:91` | `ArmorSwapper` | método | `TryHandleAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:119` | `ArmorSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:12` | `BackpackScorer` | campo | `CellWeight` | private const | |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:13` | `BackpackScorer` | campo | `PriceTieBreakerWeight` | private const | |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:15` | `BackpackScorer` | método | `Score` | public static | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:22` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:23` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:24` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:25` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:26` | `WouldSwapResult` | propriedade | `No` | public static | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:29` | `BackpackSwapper` | método | `WouldSwap` | public static | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:42` | `BackpackSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:51` | `BackpackSwapper` | método | `TryEquipOnlyAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:64` | `BackpackSwapper` | método | `TryHandleAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:88` | `BackpackSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:122` | `BackpackSwapper` | método | `FreeCells` | private static | |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:131` | `BackpackSwapper` | método | `TransferBackpackContentsAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/HeadsetScorer.cs:14` | `HeadsetScorer` | método | `Score` | public static | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:21` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:22` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:23` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:24` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:25` | `WouldSwapResult` | propriedade | `No` | public static | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:28` | `HeadsetSwapper` | método | `WouldSwap` | public static | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:42` | `HeadsetSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:48` | `HeadsetSwapper` | método | `TryEquipOnlyAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:61` | `HeadsetSwapper` | método | `TryHandleAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:85` | `HeadsetSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:12` | `WeaponWeights` | campo | `Ergo` | public readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:13` | `WeaponWeights` | campo | `Recoil` | public readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:14` | `WeaponWeights` | campo | `EffectiveDist` | public readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:15` | `WeaponWeights` | campo | `AmmoQuality` | public readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:17` | `WeaponWeights` | construtor | `WeaponWeights` |  | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:28` | `MapWeaponWeights` | campo | `LongRange` | private static readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:29` | `MapWeaponWeights` | campo | `Balanced` | private static readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:30` | `MapWeaponWeights` | campo | `CloseQuarters` | private static readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:34` | `MapWeaponWeights` | campo | `Profiles` | private static readonly | |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:52` | `MapWeaponWeights` | método | `Resolve` | public static | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:12` | `RigScorer` | campo | `CellWeight` | private const | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:13` | `RigScorer` | campo | `ArmorClassWeight` | private const | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:14` | `RigScorer` | campo | `PriceTieBreakerWeight` | private const | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:16` | `RigScorer` | método | `Score` | public static | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:36` | `RigScorer` | método | `IsArmoredRig` | public static | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:39` | `RigScorer` | método | `TotalCells` | public static | |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:57` | `RigScorer` | método | `UsedCells` | public static | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:22` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:23` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:24` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:25` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:26` | `WouldSwapResult` | propriedade | `No` | public static | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:29` | `RigSwapper` | método | `WouldSwap` | public static | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:46` | `RigSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:59` | `RigSwapper` | método | `TryEquipOnlyAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:72` | `RigSwapper` | método | `TryHandleAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:102` | `RigSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:137` | `RigSwapper` | método | `TransferRigContentsAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:15` | `WeaponScorer` | campo | `NoAmmoFloor` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:16` | `WeaponScorer` | campo | `AmmoCountWeight` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:17` | `WeaponScorer` | campo | `AmmoCountCap` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:18` | `WeaponScorer` | campo | `PriceTieBreakerWeight` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:19` | `WeaponScorer` | campo | `PenWeight` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:20` | `WeaponScorer` | campo | `DamageWeight` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:21` | `WeaponScorer` | campo | `LowPenThreshold` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:22` | `WeaponScorer` | campo | `LowPenPenalty` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:23` | `WeaponScorer` | campo | `ShotgunRecoilFactor` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:24` | `WeaponScorer` | campo | `SemiAutoRecoilFactor` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:31` | `WeaponScorer` | método | `Score` | public static | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:75` | `WeaponScorer` | método | `DescribeWeaponMods` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:91` | `AmmoSnapshot` | campo | `TotalRounds` | public readonly | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:92` | `AmmoSnapshot` | campo | `BestPenetration` | public readonly | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:93` | `AmmoSnapshot` | campo | `BestDamage` | public readonly | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:94` | `AmmoSnapshot` | construtor | `AmmoSnapshot` |  | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:97` | `WeaponScorer` | método | `CollectUsableAmmo` | public static | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:150` | `WeaponScorer` | método | `IsAmmoUsableByWeapon` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:163` | `WeaponScorer` | método | `ResolveRecoilFactor` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:185` | `WeaponScorer` | método | `ConsiderAmmoQuality` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:198` | `WeaponScorer` | método | `Walk` | public static | |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:234` | `WeaponScorer` | método | `IsSecuredContainerSlot` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:33` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:34` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:42` | `WouldSwapResult` | campo | `DisplacedWeapon` | public readonly | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:43` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:44` | `WouldSwapResult` | propriedade | `No` | public static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:53` | `WeaponSwapper` | método | `WouldSwap` | public static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:99` | `WeaponSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:137` | `WeaponSwapper` | método | `TryHandleAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:155` | `WeaponSwapper` | campo | `WeaponSlotsPrimaryFirst` | private static readonly | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:167` | `WeaponSwapper` | método | `TryEquipOnlyAsync` | public static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:176` | `WeaponSwapper` | método | `TryEquipIntoFirstEmptySlotAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:192` | `WeaponSwapper` | método | `EvaluateAndPerformAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:201` | `WeaponSwapper` | campo | `margin` | const | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:231` | `WeaponSwapper` | método | `HandleHolsterCandidateAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:259` | `WeaponSwapper` | método | `HandlePrimaryCandidateAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:341` | `WeaponSwapper` | campo | `NetworkTransactionTimeoutMs` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:345` | `WeaponSwapper` | campo | `PostTransactionSettleMs` | private const | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:347` | `WeaponSwapper` | método | `RunGuardedTransactionAsync` | internal static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:394` | `WeaponSwapper` | método | `SwapInPlaceAsync` | internal static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:416` | `WeaponSwapper` | método | `MoveIntoSlotAsync` | internal static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:437` | `WeaponSwapper` | método | `DescribeAddress` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:455` | `WeaponSwapper` | método | `ResolveOwnerLabel` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:474` | `WeaponSwapper` | método | `SyncBotBetweenSwaps` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:484` | `WeaponSwapper` | método | `WaitForIsChangingWeaponAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:486` | `WeaponSwapper` | campo | `maxWaitMs` | const | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:487` | `WeaponSwapper` | campo | `pollIntervalMs` | const | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:505` | `WeaponSwapper` | método | `FinalizeWeaponSwapAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:523` | `WeaponSwapper` | método | `BotHasGoodPenWeapon` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:543` | `WeaponSwapper` | método | `StripValuableModsBeforeDiscardAsync` | private static async | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:630` | `WeaponSwapper` | método | `GatherPostSwapWeapons` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:651` | `WeaponSwapper` | método | `CombineAmmoPools` | private static | |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:659` | `WeaponSwapper` | método | `CollectBotInventoryAmmoPool` | private static | |
| `Orbit/Navigation/CoverPoint.cs:21` | `CoverPoint` | campo | `Position` | public readonly | |
| `Orbit/Navigation/CoverPoint.cs:22` | `CoverPoint` | campo | `Direction` | public readonly | |
| `Orbit/Navigation/CoverPoint.cs:23` | `CoverPoint` | campo | `Category` | public readonly | |
| `Orbit/Navigation/CoverPoint.cs:24` | `CoverPoint` | campo | `Level` | public readonly | |
| `Orbit/Navigation/CoverPoint.cs:26` | `CoverPoint` | construtor | `CoverPoint` |  | |
| `Orbit/Navigation/CoverPoint.cs:34` | `CoverPoint` | construtor | `CoverPoint` |  | |
| `Orbit/Navigation/CoverPoint.cs:47` | `CoverPoint` | método | `Equals` | public | |
| `Orbit/Navigation/CoverPoint.cs:49` | `CoverPoint` | método | `Equals` | public override | |
| `Orbit/Navigation/CoverPoint.cs:51` | `CoverPoint` | método | `GetHashCode` | public override | |
| `Orbit/Navigation/CoverPoint.cs:53` | `CoverPoint` | método | `ToString` | public override | |
| `Orbit/Navigation/DangerZoneCarver.cs:14` | `DangerZoneCarver` | método | `AddNavmeshCutter` | public static | |
| `Orbit/Navigation/DangerZoneCarver.cs:31` | `DangerZoneCarver` | método | `AddCutter` | private static | |
| `Orbit/Navigation/NavJobExecutor.cs:13` | `NavJob` | campo | `Origin` | public readonly | |
| `Orbit/Navigation/NavJobExecutor.cs:14` | `NavJob` | campo | `Target` | public readonly | |
| `Orbit/Navigation/NavJobExecutor.cs:15` | `NavJob` | campo | `Status` | public | |
| `Orbit/Navigation/NavJobExecutor.cs:16` | `NavJob` | campo | `Path` | public | |
| `Orbit/Navigation/NavJobExecutor.cs:17` | `NavJob` | propriedade | `IsReady` | public | |
| `Orbit/Navigation/NavJobExecutor.cs:27` | `NavJobExecutor` | campo | `_jobQueue` | private readonly | |
| `Orbit/Navigation/NavJobExecutor.cs:29` | `NavJobExecutor` | método | `Submit` | public | |
| `Orbit/Navigation/NavJobExecutor.cs:36` | `NavJobExecutor` | método | `Submit` | public | |
| `Orbit/Navigation/NavJobExecutor.cs:43` | `NavJobExecutor` | método | `Update` | public | |
| `Orbit/Navigation/Waypoint.cs:22` | `None` | método | `Waypoint` | public | |
| `Orbit/Navigation/Waypoint.cs:33` | `None` | campo | `_id` | private readonly | |
| `Orbit/Navigation/Waypoint.cs:34` | `None` | propriedade | `Id` | public | |
| `Orbit/Navigation/Waypoint.cs:37` | `None` | campo | `Name` | public readonly | |
| `Orbit/Navigation/Waypoint.cs:38` | `None` | campo | `Position` | public readonly | |
| `Orbit/Navigation/Waypoint.cs:39` | `None` | campo | `RadiusSqr` | public readonly | |
| `Orbit/Navigation/Waypoint.cs:40` | `None` | campo | `Category` | public readonly | |
| `Orbit/Navigation/Waypoint.cs:41` | `None` | campo | `Doors` | public readonly | |
| `Orbit/Navigation/Waypoint.cs:42` | `None` | campo | `CoverPoints` | public readonly | |
| `Orbit/Navigation/Waypoint.cs:49` | `None` | campo | `Target` | public readonly | |
| `Orbit/Navigation/Waypoint.cs:59` | `None` | campo | `LockedDoorsOnPath` | public | |
| `Orbit/Navigation/Waypoint.cs:61` | `None` | método | `Equals` | public | |
| `Orbit/Navigation/Waypoint.cs:67` | `None` | método | `Equals` | public override | |
| `Orbit/Navigation/Waypoint.cs:74` | `None` | método | `GetHashCode` | public override | |
| `Orbit/Navigation/Waypoint.cs:76` | `None` | campo | `operator` | public static | |
| `Orbit/Navigation/Waypoint.cs:84` | `None` | método | `ToString` | public override | |
| `Orbit/Navigation/WaypointGatherer.cs:22` | `WaypointGatherer` | campo | `_idCounter` | private static | |
| `Orbit/Navigation/WaypointGatherer.cs:24` | `WaypointGatherer` | método | `CollectBuiltinWaypoints` | public | |
| `Orbit/Navigation/WaypointGatherer.cs:140` | `WaypointGatherer` | método | `CreateSyntheticWaypoint` | public | |
| `Orbit/Navigation/WaypointGatherer.cs:149` | `WaypointGatherer` | campo | `arrivalRadius` | const | |
| `Orbit/Navigation/WaypointGatherer.cs:151` | `WaypointGatherer` | campo | `category` | const | |
| `Orbit/Navigation/WaypointGatherer.cs:171` | `WaypointGatherer` | método | `CreateBuiltinWaypoint` | private | |
| `Orbit/Navigation/WaypointGatherer.cs:211` | `WaypointGatherer` | método | `ValidateAndAddWaypoint` | private | |
| `Orbit/Navigation/WaypointGatherer.cs:224` | `WaypointGatherer` | método | `Shuffle` | private static | |
| `Orbit/Navigation/WaypointGatherer.cs:234` | `WaypointGatherer` | método | `HasScavCoopRequirement` | private static | |
| `Orbit/Navigation/WaypointGatherer.cs:246` | `WaypointGatherer` | método | `CollectBuiltinCoverData` | private | |
| `Orbit/Navigation/WaypointGatherer.cs:249` | `WaypointGatherer` | campo | `voxelSize` | const | |
| `Orbit/Navigation/WaypointGatherer.cs:293` | `WaypointGatherer` | método | `CollectSyntheticCoverData` | private static | |
| `Orbit/Navigation/WaypointGatherer.cs:328` | `WaypointGatherer` | método | `IsReachable` | private static | |
| `Orbit/Navigation/WaypointGatherer.cs:339` | `CoverData` | campo | `Doors` | public readonly | |
| `Orbit/Navigation/WaypointGatherer.cs:340` | `CoverData` | campo | `CoverPoints` | public readonly | |
| `Orbit/Navigation/WaypointGatherer.cs:345` | `Exfil` | campo | `Point` | public readonly | |
| `Orbit/Navigation/WaypointGatherer.cs:350` | `Exfil` | método | `Equals` | public | |
| `Orbit/Navigation/WaypointGatherer.cs:352` | `Exfil` | método | `Equals` | public override | |
| `Orbit/Navigation/WaypointGatherer.cs:354` | `Exfil` | método | `GetHashCode` | public override | |
| `Orbit/Patches/AirdropLandedPatch.cs:14` | `AirdropLandedPatch` | campo | `OnAirdropLanded` | public static | |
| `Orbit/Patches/AirdropLandedPatch.cs:16` | `AirdropLandedPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/AirdropLandedPatch.cs:22` | `AirdropLandedPatch` | método | `Postfix` | public static | |
| `Orbit/Patches/BypassLayerPatches.cs:11` | `BypassGate` | método | `ShouldBypassForOrbitBot` | public static | |
| `Orbit/Patches/BypassLayerPatches.cs:21` | `AssaultEnemyFarBypassPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/BypassLayerPatches.cs:27` | `AssaultEnemyFarBypassPatch` | método | `Patch` | public static | |
| `Orbit/Patches/BypassLayerPatches.cs:38` | `ExfilLayerBypassPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/BypassLayerPatches.cs:44` | `ExfilLayerBypassPatch` | método | `Patch` | public static | |
| `Orbit/Patches/BypassLayerPatches.cs:55` | `PtrlBirdEyeBypassPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/BypassLayerPatches.cs:61` | `PtrlBirdEyeBypassPatch` | método | `Patch` | public static | |
| `Orbit/Patches/CorpseRegistrationPatch.cs:23` | `CorpseRegistrationPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/CorpseRegistrationPatch.cs:31` | `CorpseRegistrationPatch` | método | `Postfix` | public static | |
| `Orbit/Patches/DoorUnlockTracePatch.cs:14` | `DoorUnlockTracePatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/DoorUnlockTracePatch.cs:18` | `DoorUnlockTracePatch` | método | `Patch` | public static | |
| `Orbit/Patches/InventoryChangePatch.cs:21` | `InventoryChangePatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/InventoryChangePatch.cs:27` | `InventoryChangePatch` | método | `Postfix` | public static | |
| `Orbit/Patches/Lifecycle.cs:17` | `OrbitInitPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/Lifecycle.cs:23` | `OrbitInitPatch` | método | `Postfix` | public static | |
| `Orbit/Patches/Lifecycle.cs:45` | `OrbitTickPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/Lifecycle.cs:51` | `OrbitTickPatch` | método | `Postfix` | public static | |
| `Orbit/Patches/Lifecycle.cs:74` | `OrbitDisposePatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/Lifecycle.cs:80` | `OrbitDisposePatch` | método | `Postfix` | public static | |
| `Orbit/Patches/MovementFixes.cs:18` | `SoftTeleportTracePatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/MovementFixes.cs:24` | `SoftTeleportTracePatch` | método | `Patch` | public static | |
| `Orbit/Patches/MovementFixes.cs:67` | `HardTeleportTracePatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/MovementFixes.cs:73` | `HardTeleportTracePatch` | método | `Patch` | public static | |
| `Orbit/Patches/MovementFixes.cs:108` | `MovementContextHumanizePatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/MovementFixes.cs:114` | `MovementContextHumanizePatch` | método | `Patch` | public static | |
| `Orbit/Patches/MovementFixes.cs:130` | `ManualFixedUpdateSkipPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/MovementFixes.cs:136` | `ManualFixedUpdateSkipPatch` | método | `PatchPrefix` | public static | |
| `Orbit/Patches/MovementFixes.cs:149` | `BotVaultingPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/MovementFixes.cs:155` | `BotVaultingPatch` | método | `Patch` | public static | |
| `Orbit/Patches/NavMesh.cs:15` | `DoorCarverShrinkPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/NavMesh.cs:21` | `DoorCarverShrinkPatch` | método | `Patch` | public static | |
| `Orbit/Patches/RescueInterceptPatch.cs:26` | `RescueInterceptPatch` | campo | `RescueDistanceThreshold` | private const | |
| `Orbit/Patches/RescueInterceptPatch.cs:27` | `RescueInterceptPatch` | campo | `RescueDistanceThresholdSqr` | private const | |
| `Orbit/Patches/RescueInterceptPatch.cs:28` | `RescueInterceptPatch` | campo | `PostRescueCooldownSeconds` | private const | |
| `Orbit/Patches/RescueInterceptPatch.cs:30` | `RescueInterceptPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/Patches/RescueInterceptPatch.cs:36` | `RescueInterceptPatch` | método | `Prefix` | public static | |
| `Orbit/Sain/MainObjectiveBuilder.cs:25` | `MainObjectiveBuilder` | método | `Generate` | public static | |
| `Orbit/Sain/MainObjectiveBuilder.cs:109` | `MainObjectiveBuilder` | campo | `MaxRetriesOnDuplicate` | const | |
| `Orbit/Sain/MainObjectiveBuilder.cs:179` | `MainObjectiveBuilder` | método | `RollKills` | private static | |
| `Orbit/Sain/MainObjectiveBuilder.cs:197` | `MainObjectiveBuilder` | método | `RollLootValue` | private static | |
| `Orbit/Sain/MainObjectiveBuilder.cs:217` | `MainObjectiveBuilder` | método | `RollQuest` | private static | |
| `Orbit/Sain/MainObjectiveBuilder.cs:261` | `MainObjectiveBuilder` | método | `SquadAlreadyHasQuest` | private static | |
| `Orbit/Sain/MainObjectiveBuilder.cs:272` | `MainObjectiveBuilder` | método | `BuildQuestPool` | private static | |
| `Orbit/Sain/PersonalityFallback.cs:14` | `PersonalityFallback` | campo | `PmcMainCountMin` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:15` | `PersonalityFallback` | campo | `PmcMainCountMax` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:16` | `PersonalityFallback` | campo | `PmcMixQuest` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:17` | `PersonalityFallback` | campo | `PmcMixKills` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:18` | `PersonalityFallback` | campo | `PmcMixLootValue` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:19` | `PersonalityFallback` | campo | `KillsRoamDuration` | public static readonly | |
| `Orbit/Sain/PersonalityFallback.cs:20` | `PersonalityFallback` | campo | `LootCoverage` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:21` | `PersonalityFallback` | campo | `ScavengeSweepRadius` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:22` | `PersonalityFallback` | campo | `SplinterSearchRadius` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:23` | `PersonalityFallback` | campo | `TopLootCellsMax` | public const | |
| `Orbit/Sain/PersonalityFallback.cs:24` | `PersonalityFallback` | campo | `LockedDoorUnlockProba` | public const | |
| `Orbit/Sain/PersonalityProfile.cs:14` | `PersonalityProfile` | campo | `Archetype` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:17` | `PersonalityProfile` | campo | `MainMixQuestWeight` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:18` | `PersonalityProfile` | campo | `MainMixKillsWeight` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:19` | `PersonalityProfile` | campo | `MainMixLootValueWeight` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:20` | `PersonalityProfile` | campo | `MainCount` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:21` | `PersonalityProfile` | campo | `KillsRoamDuration` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:22` | `PersonalityProfile` | campo | `TopLootCellsMax` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:25` | `PersonalityProfile` | campo | `ExtractLootThreshold` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:26` | `PersonalityProfile` | campo | `LootCoverage` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:27` | `PersonalityProfile` | campo | `ScavengeSweepRadius` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:28` | `PersonalityProfile` | campo | `SplinterSearchRadius` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:29` | `PersonalityProfile` | campo | `MiniLootValueThreshold` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:30` | `PersonalityProfile` | campo | `LockedDoorUnlockProba` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:34` | `PersonalityProfile` | campo | `SprintPropensity` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:36` | `PersonalityProfile` | construtor | `PersonalityProfile` |  | |
| `Orbit/Sain/PersonalityProfile.cs:71` | `PersonalityProfile` | método | `RollExtractThresholdFor` | public static | |
| `Orbit/Sain/PersonalityProfile.cs:80` | `PersonalityProfile` | método | `GetMiniLootThresholdFor` | public static | |
| `Orbit/Sain/PersonalityProfile.cs:90` | `PersonalityProfile` | método | `Roll` | public static | |
| `Orbit/Sain/PersonalityProfile.cs:113` | `PersonalityProfile` | método | `ResolveTable` | private static | |
| `Orbit/Sain/PersonalityProfile.cs:191` | `ArchetypeTable` | campo | `MainMixQuest` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:192` | `ArchetypeTable` | campo | `MainMixKills` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:193` | `ArchetypeTable` | campo | `MainMixLootValue` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:194` | `ArchetypeTable` | campo | `MainCount` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:195` | `ArchetypeTable` | campo | `KillsRoamDuration` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:196` | `ArchetypeTable` | campo | `TopLootCellsMax` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:197` | `ArchetypeTable` | campo | `ExtractLootThreshold` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:198` | `ArchetypeTable` | campo | `LootCoverage` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:199` | `ArchetypeTable` | campo | `ScavengeSweepRadius` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:200` | `ArchetypeTable` | campo | `SplinterSearchRadius` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:201` | `ArchetypeTable` | campo | `MiniLootValueThreshold` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:202` | `ArchetypeTable` | campo | `LockedDoorUnlockProba` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:203` | `ArchetypeTable` | campo | `SprintPropensity` | public readonly | |
| `Orbit/Sain/PersonalityProfile.cs:205` | `ArchetypeTable` | construtor | `ArchetypeTable` |  | |
| `Orbit/Sain/SainPersonality.cs:19` | `SainPersonality` | campo | `_initAttempted` | private static | |
| `Orbit/Sain/SainPersonality.cs:20` | `SainPersonality` | campo | `_typesResolved` | private static | |
| `Orbit/Sain/SainPersonality.cs:21` | `SainPersonality` | campo | `_botManagerComponentType` | private static | |
| `Orbit/Sain/SainPersonality.cs:22` | `SainPersonality` | campo | `_ePersonalityType` | private static | |
| `Orbit/Sain/SainPersonality.cs:23` | `SainPersonality` | campo | `_botsProperty` | private static | |
| `Orbit/Sain/SainPersonality.cs:24` | `SainPersonality` | campo | `_instanceProperty` | private static | |
| `Orbit/Sain/SainPersonality.cs:25` | `SainPersonality` | campo | `_cachedBotManager` | private static | |
| `Orbit/Sain/SainPersonality.cs:26` | `SainPersonality` | campo | `_cachedBotManagerWorld` | private static | |
| `Orbit/Sain/SainPersonality.cs:28` | `SainPersonality` | propriedade | `IsSainAvailable` | public static | |
| `Orbit/Sain/SainPersonality.cs:30` | `SainPersonality` | método | `InitIfNeeded` | public static | |
| `Orbit/Sain/SainPersonality.cs:61` | `SainPersonality` | método | `ResolveBotManager` | private static | |
| `Orbit/Sain/SainPersonality.cs:118` | `SainPersonality` | método | `GetBrainName` | public static | |
| `Orbit/Sain/SainPersonality.cs:173` | `SainPersonality` | método | `MapBrainToArchetype` | public static | |
| `Orbit/Sain/SainPersonality.cs:187` | `SainPersonality` | método | `ContainsToken` | private static | |
| `Orbit/Systems/DoorSystem.cs:21` | `DoorSystem` | campo | `Doors` | public readonly | |
| `Orbit/Systems/DoorSystem.cs:27` | `DoorSystem` | campo | `_startedLocked` | private readonly | |
| `Orbit/Systems/DoorSystem.cs:29` | `DoorSystem` | construtor | `DoorSystem` |  | |
| `Orbit/Systems/DoorSystem.cs:44` | `DoorSystem` | método | `IsPassable` | private static | |
| `Orbit/Systems/DoorSystem.cs:47` | `DoorSystem` | método | `RegisterBot` | public | |
| `Orbit/Systems/DoorSystem.cs:55` | `DoorSystem` | método | `UnregisterBot` | public | |
| `Orbit/Systems/DoorSystem.cs:61` | `DoorSystem` | método | `HandleDoorStateChanged` | private | |
| `Orbit/Systems/DoorSystem.cs:78` | `DoorSystem` | método | `SetIgnored` | private static | |
| `Orbit/Systems/LookSystem.cs:17` | `LookSystem` | campo | `MoveLookAheadDistSqr` | private const | |
| `Orbit/Systems/LookSystem.cs:18` | `LookSystem` | campo | `MoveTargetProxmityDistSqr` | private const | |
| `Orbit/Systems/LookSystem.cs:20` | `LookSystem` | método | `Update` | public static | |
| `Orbit/Systems/LookSystem.cs:49` | `LookSystem` | método | `LookToPoint` | public static | |
| `Orbit/Systems/LookSystem.cs:57` | `LookSystem` | método | `LookToDirection` | public static | |
| `Orbit/Systems/LookSystem.cs:70` | `LookSystem` | método | `RandomDirectionInEllipse` | public static | |
| `Orbit/Systems/MovementSystem.cs:21` | `MovementSystem` | campo | `TargetEps` | private const | |
| `Orbit/Systems/MovementSystem.cs:22` | `MovementSystem` | campo | `TargetEpsSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:23` | `MovementSystem` | campo | `CornerWalkEpsSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:24` | `MovementSystem` | campo | `CornerSprintEpsSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:25` | `MovementSystem` | campo | `RetryLimit` | private const | |
| `Orbit/Systems/MovementSystem.cs:27` | `MovementSystem` | campo | `_navJobExecutor` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:28` | `MovementSystem` | campo | `_moveJobs` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:29` | `MovementSystem` | campo | `_stuckRemediation` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:30` | `MovementSystem` | campo | `_humanPlayers` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:31` | `MovementSystem` | campo | `_waypointSystem` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:32` | `MovementSystem` | campo | `_rescuePath` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:33` | `MovementSystem` | campo | `_wpScratch` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:35` | `MovementSystem` | construtor | `MovementSystem` |  | |
| `Orbit/Systems/MovementSystem.cs:44` | `MovementSystem` | método | `Update` | public | |
| `Orbit/Systems/MovementSystem.cs:105` | `MovementSystem` | método | `IsMovementTargetCurrent` | public static | |
| `Orbit/Systems/MovementSystem.cs:109` | `MovementSystem` | método | `ResetGait` | public static | |
| `Orbit/Systems/MovementSystem.cs:120` | `MovementSystem` | método | `MoveToByPath` | public | |
| `Orbit/Systems/MovementSystem.cs:136` | `MovementSystem` | método | `MoveToDirect` | public | |
| `Orbit/Systems/MovementSystem.cs:140` | `MovementSystem` | método | `MoveRetry` | private | |
| `Orbit/Systems/MovementSystem.cs:155` | `MovementSystem` | método | `ScheduleMoveJob` | private | |
| `Orbit/Systems/MovementSystem.cs:167` | `MovementSystem` | método | `StartMovement` | private static | |
| `Orbit/Systems/MovementSystem.cs:184` | `MovementSystem` | método | `UpdateMovement` | private | |
| `Orbit/Systems/MovementSystem.cs:315` | `MovementSystem` | método | `CalcMoveDirection` | private static | |
| `Orbit/Systems/MovementSystem.cs:327` | `MovementSystem` | método | `HoldForDoorInteraction` | private static | |
| `Orbit/Systems/MovementSystem.cs:347` | `MovementSystem` | campo | `DoorHoldMoveSpeed` | private const | |
| `Orbit/Systems/MovementSystem.cs:353` | `MovementSystem` | campo | `DoorInteractHoldSeconds` | private const | |
| `Orbit/Systems/MovementSystem.cs:356` | `MovementSystem` | campo | `DoorKeyUnlockMaxDistanceSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:365` | `MovementSystem` | campo | `_pendingDoorOpens` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:369` | `DoorOpenWatch` | campo | `Agent` | public | |
| `Orbit/Systems/MovementSystem.cs:370` | `DoorOpenWatch` | campo | `Door` | public | |
| `Orbit/Systems/MovementSystem.cs:371` | `DoorOpenWatch` | campo | `RequestedAtTime` | public | |
| `Orbit/Systems/MovementSystem.cs:372` | `DoorOpenWatch` | campo | `DoorPos` | public | |
| `Orbit/Systems/MovementSystem.cs:373` | `DoorOpenWatch` | campo | `InitDistance` | public | |
| `Orbit/Systems/MovementSystem.cs:374` | `DoorOpenWatch` | campo | `Kind` | public | |
| `Orbit/Systems/MovementSystem.cs:377` | `MovementSystem` | campo | `DoorWatchTimeoutSeconds` | private const | |
| `Orbit/Systems/MovementSystem.cs:378` | `MovementSystem` | campo | `DoorWatchMinPhaseDistance` | private const | |
| `Orbit/Systems/MovementSystem.cs:380` | `MovementSystem` | método | `DoorWatchKey` | private static | |
| `Orbit/Systems/MovementSystem.cs:383` | `MovementSystem` | método | `StartDoorWatch` | private | |
| `Orbit/Systems/MovementSystem.cs:400` | `MovementSystem` | campo | `_doorWatchRemoveBuffer` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:402` | `MovementSystem` | método | `TickDoorOpenWatches` | private | |
| `Orbit/Systems/MovementSystem.cs:458` | `MovementSystem` | método | `HandleDoors` | private | |
| `Orbit/Systems/MovementSystem.cs:582` | `MovementSystem` | método | `OpenDoor` | private | |
| `Orbit/Systems/MovementSystem.cs:651` | `MovementSystem` | campo | `_doorInteractCooldown` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:652` | `MovementSystem` | campo | `DoorInteractCooldownSeconds` | private const | |
| `Orbit/Systems/MovementSystem.cs:654` | `MovementSystem` | campo | `MaxRecentOpenedDoors` | private const | |
| `Orbit/Systems/MovementSystem.cs:661` | `MovementSystem` | campo | `CloseDoorBehindMinDistance` | private const | |
| `Orbit/Systems/MovementSystem.cs:669` | `MovementSystem` | campo | `CloseDoorBehindMaxDistance` | private const | |
| `Orbit/Systems/MovementSystem.cs:677` | `MovementSystem` | campo | `RapidChurnWindowSeconds` | private const | |
| `Orbit/Systems/MovementSystem.cs:686` | `MovementSystem` | campo | `RapidChurnThreshold` | private const | |
| `Orbit/Systems/MovementSystem.cs:694` | `MovementSystem` | método | `RegisterPoiBlacklistAndMaybeCloseDoors` | public | |
| `Orbit/Systems/MovementSystem.cs:721` | `MovementSystem` | método | `CloseRecentDoorsBehindAgent` | public | |
| `Orbit/Systems/MovementSystem.cs:783` | `MovementSystem` | método | `XzDistance` | private static | |
| `Orbit/Systems/MovementSystem.cs:793` | `MovementSystem` | campo | `PathCrossLookaheadSegments` | private const | |
| `Orbit/Systems/MovementSystem.cs:809` | `MovementSystem` | método | `IsBotApproachingDoor` | private static | |
| `Orbit/Systems/MovementSystem.cs:823` | `MovementSystem` | campo | `VerticalReachMeters` | const | |
| `Orbit/Systems/MovementSystem.cs:846` | `MovementSystem` | campo | `ForwardRayLength` | const | |
| `Orbit/Systems/MovementSystem.cs:871` | `MovementSystem` | campo | `DoorColliderRayLength` | private const | |
| `Orbit/Systems/MovementSystem.cs:874` | `MovementSystem` | método | `ResetPath` | private static | |
| `Orbit/Systems/MovementSystem.cs:883` | `MovementSystem` | método | `AssignPath` | private static | |
| `Orbit/Systems/MovementSystem.cs:892` | `MovementSystem` | método | `CanSprint` | private static | |
| `Orbit/Systems/MovementSystem.cs:916` | `MovementSystem` | campo | `TeleportVisLayerMask` | private static readonly | |
| `Orbit/Systems/MovementSystem.cs:918` | `MovementSystem` | campo | `TeleportVisBodyParts` | private static readonly | |
| `Orbit/Systems/MovementSystem.cs:930` | `MovementSystem` | método | `TeleportSafe` | private static | |
| `Orbit/Systems/MovementSystem.cs:964` | `MovementSystem` | campo | `IdleRescueNoMoveRadiusSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:965` | `MovementSystem` | campo | `IdleRescueThresholdSeconds` | private const | |
| `Orbit/Systems/MovementSystem.cs:966` | `MovementSystem` | campo | `IdleRescueMinObjectiveDistSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:967` | `MovementSystem` | campo | `IdleRescueRingRadii` | private static readonly | |
| `Orbit/Systems/MovementSystem.cs:970` | `MovementSystem` | campo | `SpawnIslandGraceSeconds` | private const | |
| `Orbit/Systems/MovementSystem.cs:971` | `MovementSystem` | campo | `SpawnIslandMoveRadiusSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:972` | `MovementSystem` | campo | `SpawnIslandMinReferenceDistSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:973` | `MovementSystem` | campo | `SpawnIslandBotSafetyRadiusSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:974` | `MovementSystem` | campo | `SpawnIslandWaypointSearchRadius` | private const | |
| `Orbit/Systems/MovementSystem.cs:976` | `MovementSystem` | método | `TryIdleIslandRescue` | private | |
| `Orbit/Systems/MovementSystem.cs:1023` | `MovementSystem` | método | `RescueTeleportToConnectedPoint` | private | |
| `Orbit/Systems/MovementSystem.cs:1054` | `MovementSystem` | método | `RescueTeleportNearSquadmate` | private | |
| `Orbit/Systems/MovementSystem.cs:1061` | `MovementSystem` | campo | `minDistSqr` | const | |
| `Orbit/Systems/MovementSystem.cs:1096` | `MovementSystem` | método | `SpawnIslandRetryDelay` | private static | |
| `Orbit/Systems/MovementSystem.cs:1099` | `MovementSystem` | método | `TrySpawnIslandRescue` | private | |
| `Orbit/Systems/MovementSystem.cs:1186` | `MovementSystem` | método | `TryFindReachableWaypoint` | private | |
| `Orbit/Systems/MovementSystem.cs:1227` | `MovementSystem` | método | `IsPathComplete` | private | |
| `Orbit/Systems/MovementSystem.cs:1231` | `MovementSystem` | método | `IsClearOfPlayersAndBots` | private | |
| `Orbit/Systems/MovementSystem.cs:1251` | `StuckRemediation` | campo | `_softRemediation` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:1252` | `StuckRemediation` | campo | `_hardRemediation` | private readonly | |
| `Orbit/Systems/MovementSystem.cs:1254` | `StuckRemediation` | método | `Update` | public | |
| `Orbit/Systems/MovementSystem.cs:1268` | `SoftStuckRemediation` | campo | `SpeedThreshold` | private const | |
| `Orbit/Systems/MovementSystem.cs:1269` | `SoftStuckRemediation` | campo | `VaultAttemptDelay` | private const | |
| `Orbit/Systems/MovementSystem.cs:1270` | `SoftStuckRemediation` | campo | `JumpAttemptDelay` | private const | |
| `Orbit/Systems/MovementSystem.cs:1271` | `SoftStuckRemediation` | campo | `FailedDelay` | private const | |
| `Orbit/Systems/MovementSystem.cs:1273` | `SoftStuckRemediation` | método | `Update` | public | |
| `Orbit/Systems/MovementSystem.cs:1345` | `HardStuckRemediation` | campo | `StuckRadiusSqr` | private const | |
| `Orbit/Systems/MovementSystem.cs:1347` | `HardStuckRemediation` | campo | `PathRetryDelay` | private const | |
| `Orbit/Systems/MovementSystem.cs:1348` | `HardStuckRemediation` | campo | `TeleportDelay` | private const | |
| `Orbit/Systems/MovementSystem.cs:1349` | `HardStuckRemediation` | campo | `FailedDelay` | private const | |
| `Orbit/Systems/MovementSystem.cs:1351` | `HardStuckRemediation` | método | `Update` | public | |
| `Orbit/Systems/MovementSystem.cs:1421` | `HardStuckRemediation` | método | `Reset` | private static | |
| `Orbit/Systems/MovementSystem.cs:1435` | `HardStuckRemediation` | método | `AttemptTeleport` | private | |
| `Orbit/Systems/MovementSystem.cs:1443` | `HardStuckRemediation` | campo | `reStuckRadiusSqr` | const | |
| `Orbit/Systems/WaypointSystem.cs:20` | `Cell` | campo | `Waypoints` | public readonly | |
| `Orbit/Systems/WaypointSystem.cs:21` | `Cell` | campo | `Congestion` | public | |
| `Orbit/Systems/WaypointSystem.cs:22` | `Cell` | campo | `CorpseCount` | public | |
| `Orbit/Systems/WaypointSystem.cs:39` | `WaypointSystem` | campo | `_cells` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:40` | `WaypointSystem` | campo | `_cellSize` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:41` | `WaypointSystem` | campo | `_cellSubSize` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:42` | `WaypointSystem` | campo | `_gridSize` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:43` | `WaypointSystem` | campo | `_worldMin` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:45` | `WaypointSystem` | campo | `_validCellQueue` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:46` | `WaypointSystem` | campo | `_assignments` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:48` | `WaypointSystem` | campo | `_botsController` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:49` | `WaypointSystem` | campo | `_zoneConfig` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:50` | `WaypointSystem` | campo | `_zones` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:51` | `WaypointSystem` | campo | `_advectionField` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:52` | `WaypointSystem` | campo | `_mapId` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:56` | `WaypointSystem` | campo | `_humanPlayers` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:57` | `WaypointSystem` | campo | `_convergenceField` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:58` | `WaypointSystem` | campo | `_convergencePlayerCoords` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:59` | `WaypointSystem` | campo | `_convergenceUpdatePacing` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:60` | `WaypointSystem` | campo | `_convergence` | private | |
| `Orbit/Systems/WaypointSystem.cs:61` | `WaypointSystem` | campo | `_convergenceRadius` | private | |
| `Orbit/Systems/WaypointSystem.cs:62` | `WaypointSystem` | campo | `_convergenceForce` | private | |
| `Orbit/Systems/WaypointSystem.cs:64` | `WaypointSystem` | campo | `_tempCoordsBuffer` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:65` | `WaypointSystem` | campo | `_waypointGatherer` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:69` | `WaypointSystem` | campo | `_waypointCells` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:74` | `WaypointSystem` | campo | `_claims` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:79` | `WaypointSystem` | campo | `_lootItemIdToWaypointId` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:85` | `WaypointSystem` | campo | `_pathReachable` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:91` | `WaypointSystem` | campo | `_squadUnreachable` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:97` | `WaypointSystem` | campo | `_rawLockedDoors` | private | |
| `Orbit/Systems/WaypointSystem.cs:100` | `WaypointSystem` | campo | `_pendingRemoval` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:102` | `WaypointSystem` | propriedade | `Cells` | public | |
| `Orbit/Systems/WaypointSystem.cs:103` | `WaypointSystem` | propriedade | `GridSize` | public | |
| `Orbit/Systems/WaypointSystem.cs:104` | `WaypointSystem` | propriedade | `WorldMin` | public | |
| `Orbit/Systems/WaypointSystem.cs:105` | `WaypointSystem` | propriedade | `CellSize` | public | |
| `Orbit/Systems/WaypointSystem.cs:106` | `WaypointSystem` | propriedade | `AdvectionField` | public | |
| `Orbit/Systems/WaypointSystem.cs:107` | `WaypointSystem` | propriedade | `ConvergenceField` | public | |
| `Orbit/Systems/WaypointSystem.cs:108` | `WaypointSystem` | propriedade | `Zones` | public | |
| `Orbit/Systems/WaypointSystem.cs:110` | `WaypointSystem` | construtor | `WaypointSystem` |  | |
| `Orbit/Systems/WaypointSystem.cs:227` | `WaypointSystem` | método | `ReloadConfig` | public | |
| `Orbit/Systems/WaypointSystem.cs:239` | `WaypointSystem` | método | `Update` | public | |
| `Orbit/Systems/WaypointSystem.cs:251` | `WaypointSystem` | propriedade | `ConvergenceActive` | private | |
| `Orbit/Systems/WaypointSystem.cs:253` | `WaypointSystem` | método | `CalculateConvergence` | public | |
| `Orbit/Systems/WaypointSystem.cs:312` | `WaypointSystem` | método | `CalculateAdvectionZones` | public | |
| `Orbit/Systems/WaypointSystem.cs:390` | `WaypointSystem` | campo | `IslandedFailureThreshold` | private const | |
| `Orbit/Systems/WaypointSystem.cs:392` | `WaypointSystem` | método | `RequestNear` | public | |
| `Orbit/Systems/WaypointSystem.cs:527` | `WaypointSystem` | campo | `HomeAttractionMaxMagnitude` | private const | |
| `Orbit/Systems/WaypointSystem.cs:528` | `WaypointSystem` | campo | `HomeAttractionDistanceForFullStrength` | private const | |
| `Orbit/Systems/WaypointSystem.cs:536` | `WaypointSystem` | método | `ComputeHomeAttraction` | private static | |
| `Orbit/Systems/WaypointSystem.cs:579` | `WaypointSystem` | método | `IsCurrentCellAnchorOfPendingMain` | private static | |
| `Orbit/Systems/WaypointSystem.cs:592` | `WaypointSystem` | método | `ComputeMainObjectiveAttraction` | private static | |
| `Orbit/Systems/WaypointSystem.cs:625` | `WaypointSystem` | método | `ScavOrIslandedLocalOnly` | private static | |
| `Orbit/Systems/WaypointSystem.cs:641` | `WaypointSystem` | método | `IsSquadIslanded` | private static | |
| `Orbit/Systems/WaypointSystem.cs:655` | `WaypointSystem` | método | `AddRuntimeWaypoint` | public | |
| `Orbit/Systems/WaypointSystem.cs:671` | `WaypointSystem` | campo | `_runtimeIdCounter` | private | |
| `Orbit/Systems/WaypointSystem.cs:672` | `WaypointSystem` | método | `NewRuntimeWaypointId` | public | |
| `Orbit/Systems/WaypointSystem.cs:678` | `WaypointSystem` | campo | `_corpseKillerSquadId` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:680` | `WaypointSystem` | método | `TagCorpseKillerSquad` | public | |
| `Orbit/Systems/WaypointSystem.cs:684` | `WaypointSystem` | método | `WasCorpseKilledBySquad` | private | |
| `Orbit/Systems/WaypointSystem.cs:695` | `WaypointSystem` | método | `ClearSquadCorpseCredits` | public | |
| `Orbit/Systems/WaypointSystem.cs:709` | `WaypointSystem` | campo | `_corpseKillerCreditScratch` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:713` | `WaypointSystem` | campo | `OwnKillCorpseMaxCellDistance` | private const | |
| `Orbit/Systems/WaypointSystem.cs:718` | `WaypointSystem` | campo | `_lastLoggedOwnKillCorpse` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:724` | `WaypointSystem` | método | `TryPickOwnKillCorpse` | internal | |
| `Orbit/Systems/WaypointSystem.cs:784` | `WaypointSystem` | método | `TryGetOwnKillCorpseForAgent` | internal | |
| `Orbit/Systems/WaypointSystem.cs:818` | `WaypointSystem` | método | `HasLineOfSightToCorpse` | private static | |
| `Orbit/Systems/WaypointSystem.cs:835` | `WaypointSystem` | método | `SquadOwnsQuest` | private static | |
| `Orbit/Systems/WaypointSystem.cs:848` | `WaypointSystem` | método | `CorpseRequiresSightOrSquadKillForSquad` | private static | |
| `Orbit/Systems/WaypointSystem.cs:856` | `WaypointSystem` | método | `TryFindOpportunisticCorpse` | public | |
| `Orbit/Systems/WaypointSystem.cs:931` | `WaypointSystem` | método | `FindRoamSplinterForMember` | public | |
| `Orbit/Systems/WaypointSystem.cs:946` | `WaypointSystem` | campo | `MinSyntheticHopMeters` | const | |
| `Orbit/Systems/WaypointSystem.cs:967` | `WaypointSystem` | campo | `selfExclusionDistSqr` | const | |
| `Orbit/Systems/WaypointSystem.cs:1050` | `WaypointSystem` | método | `NearestHumanDistanceSqr` | public | |
| `Orbit/Systems/WaypointSystem.cs:1068` | `WaypointSystem` | método | `CreateVirtualWaypoint` | public | |
| `Orbit/Systems/WaypointSystem.cs:1081` | `WaypointSystem` | método | `FindLootSplinterForFollower` | public | |
| `Orbit/Systems/WaypointSystem.cs:1140` | `WaypointSystem` | campo | `NearestExfilCacheTtlSeconds` | private const | |
| `Orbit/Systems/WaypointSystem.cs:1142` | `WaypointSystem` | método | `FindNearestEligibleExfil` | public | |
| `Orbit/Systems/WaypointSystem.cs:1185` | `WaypointSystem` | método | `ScanNearestReachableExfil` | private | |
| `Orbit/Systems/WaypointSystem.cs:1211` | `WaypointSystem` | método | `LogEligibleExfilsForSquad` | private | |
| `Orbit/Systems/WaypointSystem.cs:1263` | `WaypointSystem` | método | `ApplyLootCoverageRollForCell` | public | |
| `Orbit/Systems/WaypointSystem.cs:1320` | `WaypointSystem` | método | `ClearSquadUnreachabilityForCell` | public | |
| `Orbit/Systems/WaypointSystem.cs:1340` | `WaypointSystem` | método | `FindNearbySweepTarget` | public | |
| `Orbit/Systems/WaypointSystem.cs:1396` | `WaypointSystem` | método | `RemoveWaypoint` | public | |
| `Orbit/Systems/WaypointSystem.cs:1431` | `WaypointSystem` | método | `RemoveLooseLootByItemId` | public | |
| `Orbit/Systems/WaypointSystem.cs:1442` | `WaypointSystem` | método | `TryClaim` | public | |
| `Orbit/Systems/WaypointSystem.cs:1455` | `WaypointSystem` | método | `ReleaseClaim` | public | |
| `Orbit/Systems/WaypointSystem.cs:1464` | `WaypointSystem` | método | `IsClaimed` | public | |
| `Orbit/Systems/WaypointSystem.cs:1466` | `WaypointSystem` | método | `RegisterWaypointInCell` | private | |
| `Orbit/Systems/WaypointSystem.cs:1502` | `WaypointSystem` | método | `Return` | public | |
| `Orbit/Systems/WaypointSystem.cs:1519` | `WaypointSystem` | método | `IsSquadPmc` | private static | |
| `Orbit/Systems/WaypointSystem.cs:1526` | `WaypointSystem` | método | `IsLootCategory` | private static | |
| `Orbit/Systems/WaypointSystem.cs:1535` | `WaypointSystem` | campo | `RuntimeWaypointIdStart` | private const | |
| `Orbit/Systems/WaypointSystem.cs:1537` | `WaypointSystem` | método | `IsRuntimeWaypoint` | private static | |
| `Orbit/Systems/WaypointSystem.cs:1546` | `WaypointSystem` | método | `CellHasRuntimeLootPoi` | private static | |
| `Orbit/Systems/WaypointSystem.cs:1563` | `WaypointSystem` | método | `HasActiveKillsRoamMain` | private static | |
| `Orbit/Systems/WaypointSystem.cs:1576` | `WaypointSystem` | método | `IsLootCooldownActive` | private static | |
| `Orbit/Systems/WaypointSystem.cs:1590` | `WaypointSystem` | método | `WorldToCell` | public | |
| `Orbit/Systems/WaypointSystem.cs:1599` | `WaypointSystem` | campo | `TimmyWrongCellProba` | private const | |
| `Orbit/Systems/WaypointSystem.cs:1600` | `WaypointSystem` | campo | `TimmyForgetBlacklistProba` | private const | |
| `Orbit/Systems/WaypointSystem.cs:1602` | `WaypointSystem` | campo | `_adjacentOffsets` | private static readonly | |
| `Orbit/Systems/WaypointSystem.cs:1609` | `WaypointSystem` | método | `PickRandomAdjacentValidCell` | private | |
| `Orbit/Systems/WaypointSystem.cs:1632` | `WaypointSystem` | método | `WorldToCell` | private | |
| `Orbit/Systems/WaypointSystem.cs:1640` | `WaypointSystem` | método | `CellToWorld` | public | |
| `Orbit/Systems/WaypointSystem.cs:1654` | `WaypointSystem` | método | `XzDistanceSqr` | public static | |
| `Orbit/Systems/WaypointSystem.cs:1662` | `WaypointSystem` | método | `IsValidCell` | private | |
| `Orbit/Systems/WaypointSystem.cs:1665` | `WaypointSystem` | método | `RequestFar` | private | |
| `Orbit/Systems/WaypointSystem.cs:1685` | `WaypointSystem` | método | `AssignWaypoint` | private | |
| `Orbit/Systems/WaypointSystem.cs:1739` | `WaypointSystem` | método | `RollForceUnlockForPick` | private | |
| `Orbit/Systems/WaypointSystem.cs:1808` | `WaypointSystem` | método | `HasFailedDoorOnPath` | private static | |
| `Orbit/Systems/WaypointSystem.cs:1826` | `WaypointSystem` | campo | `MainAnchorTolerance` | private const | |
| `Orbit/Systems/WaypointSystem.cs:1827` | `WaypointSystem` | campo | `MainAnchorToleranceSqr` | private static readonly | |
| `Orbit/Systems/WaypointSystem.cs:1830` | `WaypointSystem` | método | `IsWaypointMainAnchorOfSquad` | private | |
| `Orbit/Systems/WaypointSystem.cs:1886` | `WaypointSystem` | método | `ResolveSquadFloor` | private | |
| `Orbit/Systems/WaypointSystem.cs:1914` | `WaypointSystem` | método | `RerollFloorIfExhausted` | private | |
| `Orbit/Systems/WaypointSystem.cs:1959` | `WaypointSystem` | campo | `_floorScratch` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:1968` | `WaypointSystem` | método | `AllAliveMembersValueSkipped` | internal static | |
| `Orbit/Systems/WaypointSystem.cs:1982` | `WaypointSystem` | método | `PickFromCell` | private | |
| `Orbit/Systems/WaypointSystem.cs:1985` | `WaypointSystem` | campo | `_exhaustedFloorsScratch` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:1987` | `WaypointSystem` | método | `PickFromCell` | private | |
| `Orbit/Systems/WaypointSystem.cs:2223` | `WaypointSystem` | método | `RequiresReachabilityCheck` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2250` | `WaypointSystem` | campo | `_reachabilityScratchPath` | private readonly | |
| `Orbit/Systems/WaypointSystem.cs:2252` | `WaypointSystem` | método | `IsReachableFromPosition` | public | |
| `Orbit/Systems/WaypointSystem.cs:2258` | `WaypointSystem` | método | `IsWaypointReachable` | private | |
| `Orbit/Systems/WaypointSystem.cs:2317` | `WaypointSystem` | campo | `LockedDoorDetectionRadius` | private const | |
| `Orbit/Systems/WaypointSystem.cs:2320` | `WaypointSystem` | método | `IsSquadKnownUnreachable` | internal | |
| `Orbit/Systems/WaypointSystem.cs:2327` | `WaypointSystem` | método | `CategoryAllowsLockedDoorBypass` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2343` | `WaypointSystem` | método | `CollectNearbyLockedDoors` | private | |
| `Orbit/Systems/WaypointSystem.cs:2378` | `WaypointSystem` | método | `WithinLootDetourRange` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2408` | `WaypointSystem` | método | `SquadCanUseWaypoint` | private | |
| `Orbit/Systems/WaypointSystem.cs:2491` | `WaypointSystem` | método | `HasBotUnreachableRequirement` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2521` | `WaypointSystem` | método | `SquadCanUseWaypointIgnoringEntry` | private | |
| `Orbit/Systems/WaypointSystem.cs:2548` | `WaypointSystem` | método | `MatchesBotSpawnEntry` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2583` | `WaypointSystem` | método | `ResolveDerivedEntryPoint` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2629` | `WaypointSystem` | método | `GetPositiveForceZoneAnchors` | public | |
| `Orbit/Systems/WaypointSystem.cs:2655` | `WaypointSystem` | campo | `_topLootCellsCache` | private | |
| `Orbit/Systems/WaypointSystem.cs:2663` | `WaypointSystem` | método | `GetTopLootCells` | public | |
| `Orbit/Systems/WaypointSystem.cs:2708` | `WaypointSystem` | método | `SumCellLootValue` | public | |
| `Orbit/Systems/WaypointSystem.cs:2724` | `WaypointSystem` | método | `SumWaypointRoubleValue` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2763` | `WaypointSystem` | método | `EstimateWaypointValue` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2789` | `WaypointSystem` | método | `PropagateForce` | private | |
| `Orbit/Systems/WaypointSystem.cs:2791` | `WaypointSystem` | campo | `baseForce` | const | |
| `Orbit/Systems/WaypointSystem.cs:2814` | `WaypointSystem` | método | `PopulateCell` | private | |
| `Orbit/Systems/WaypointSystem.cs:2820` | `WaypointSystem` | campo | `resolution` | const | |
| `Orbit/Systems/WaypointSystem.cs:2830` | `WaypointSystem` | campo | `poiExclusionRadius` | const | |
| `Orbit/Systems/WaypointSystem.cs:2867` | `WaypointSystem` | método | `IsTooCloseToBuiltinPoi` | private static | |
| `Orbit/Systems/WaypointSystem.cs:2888` | `Zone` | campo | `Coords` | public readonly | |
| `Orbit/Systems/WaypointSystem.cs:2889` | `Zone` | campo | `Radius` | public readonly | |
| `Orbit/Systems/WaypointSystem.cs:2890` | `Zone` | campo | `Force` | public readonly | |
| `Orbit/Systems/WaypointSystem.cs:2891` | `Zone` | campo | `Decay` | public readonly | |
| `Orbit/Systems/WaypointSystem.cs:2893` | `Zone` | método | `ToString` | public override | |
| `Orbit/Tasks/Task.cs:13` | `TaskAssignment` | campo | `Task` | public readonly | |
| `Orbit/Tasks/Task.cs:14` | `TaskAssignment` | campo | `Ordinal` | public readonly | |
| `Orbit/Tasks/Task.cs:23` | `BaseTask` | campo | `Hysteresis` | public readonly | |
| `Orbit/Tasks/Task.cs:25` | `BaseTask` | método | `Deactivate` | public abstract | |
| `Orbit/Tasks/Task.cs:27` | `BaseTask` | método | `ToString` | public override | |
| `Orbit/Tasks/Task.cs:37` | `Task` | campo | `ActiveEntities` | protected readonly | |
| `Orbit/Tasks/Task.cs:38` | `Task` | campo | `_entitySet` | private readonly | |
| `Orbit/Tasks/Task.cs:40` | `Task` | método | `UpdateScore` | public abstract | |
| `Orbit/Tasks/Task.cs:41` | `Task` | método | `Update` | public abstract | |
| `Orbit/Tasks/Task.cs:43` | `Task` | método | `Activate` | public virtual | |
| `Orbit/Tasks/Task.cs:53` | `Task` | método | `Deactivate` | public override | |
| `Orbit/Tasks/Task.cs:71` | `Task` | método | `Deactivate` | protected virtual | |
| `Orbit/Tasks/Actions/ExtractAction.cs:29` | `ExtractAction` | campo | `UtilityScore` | private const | |
| `Orbit/Tasks/Actions/ExtractAction.cs:33` | `ExtractAction` | campo | `FootExtractStandTime` | private const | |
| `Orbit/Tasks/Actions/ExtractAction.cs:38` | `ExtractAction` | campo | `VExCountdownSeconds` | private const | |
| `Orbit/Tasks/Actions/ExtractAction.cs:43` | `ExtractAction` | campo | `VExWaitTimeout` | private const | |
| `Orbit/Tasks/Actions/ExtractAction.cs:47` | `ExtractAction` | campo | `_footExtractStartTime` | private readonly | |
| `Orbit/Tasks/Actions/ExtractAction.cs:52` | `VExState` | campo | `Exfil` | public | |
| `Orbit/Tasks/Actions/ExtractAction.cs:53` | `VExState` | campo | `FirstArrivalTime` | public | |
| `Orbit/Tasks/Actions/ExtractAction.cs:54` | `VExState` | campo | `CountdownStartTime` | public | |
| `Orbit/Tasks/Actions/ExtractAction.cs:56` | `ExtractAction` | campo | `_vexSquadStates` | private readonly | |
| `Orbit/Tasks/Actions/ExtractAction.cs:58` | `ExtractAction` | método | `UpdateScore` | public override | |
| `Orbit/Tasks/Actions/ExtractAction.cs:68` | `ExtractAction` | método | `Update` | public override | |
| `Orbit/Tasks/Actions/ExtractAction.cs:74` | `ExtractAction` | método | `UpdateAgent` | private | |
| `Orbit/Tasks/Actions/ExtractAction.cs:96` | `ExtractAction` | método | `UpdateFootExtract` | private | |
| `Orbit/Tasks/Actions/ExtractAction.cs:113` | `ExtractAction` | método | `UpdateVExExtract` | private | |
| `Orbit/Tasks/Actions/ExtractAction.cs:162` | `ExtractAction` | método | `IsAllSquadAtVEx` | private static | |
| `Orbit/Tasks/Actions/ExtractAction.cs:174` | `ExtractAction` | método | `DespawnSquadAtVEx` | private | |
| `Orbit/Tasks/Actions/ExtractAction.cs:204` | `ExtractAction` | método | `DespawnAgent` | private static | |
| `Orbit/Tasks/Actions/ExtractAction.cs:236` | `ExtractAction` | método | `ForceDespawn` | internal static | |
| `Orbit/Tasks/Actions/ExtractAction.cs:238` | `ExtractAction` | método | `Deactivate` | protected override | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:20` | `GotoObjectiveAction` | campo | `UtilityBase` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:21` | `GotoObjectiveAction` | campo | `UtilityBoost` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:22` | `GotoObjectiveAction` | campo | `UtilityBoostMaxDistSqr` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:27` | `GotoObjectiveAction` | campo | `WalkApproachDistanceSqr` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:34` | `GotoObjectiveAction` | campo | `NavSnapArrivalRadius` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:35` | `GotoObjectiveAction` | campo | `NavSnapArrivalRadiusSqr` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:41` | `GotoObjectiveAction` | campo | `CorpseNavSnapArrivalRadius` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:42` | `GotoObjectiveAction` | campo | `CorpseNavSnapArrivalRadiusSqr` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:51` | `GotoObjectiveAction` | campo | `DispatchGraceSeconds` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:59` | `GotoObjectiveAction` | campo | `ExfilOutsideTriggerForceExtractSeconds` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:63` | `GotoObjectiveAction` | campo | `StuckEnRouteThresholdSeconds` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:64` | `GotoObjectiveAction` | campo | `StuckEnRouteMoveDistSqr` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:67` | `GotoObjectiveAction` | método | `UpdateScore` | public override | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:114` | `GotoObjectiveAction` | método | `Update` | public override | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:368` | `GotoObjectiveAction` | método | `Deactivate` | protected override | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:386` | `GotoObjectiveAction` | método | `ShouldSprintToObjective` | private static | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:400` | `GotoObjectiveAction` | campo | `LoSBlockedTimeoutSeconds` | private const | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:408` | `GotoObjectiveAction` | método | `TrackLoSBlocked` | private static | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:433` | `GotoObjectiveAction` | método | `ClearLoSBlockedTracking` | private static | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:444` | `GotoObjectiveAction` | método | `TrackArrivalFailure` | private | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:508` | `GotoObjectiveAction` | método | `IsAgentInsideExfilTrigger` | private static | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:522` | `GotoObjectiveAction` | método | `ActivateExfilForBot` | private static | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:557` | `GotoObjectiveAction` | método | `RequiresArrivalLoSCheck` | private static | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:565` | `GotoObjectiveAction` | método | `HasArrivalLineOfSight` | private static | |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:577` | `GotoObjectiveAction` | método | `IsLootableForAgent` | internal static | |
| `Orbit/Tasks/Actions/GuardAction.cs:21` | `GuardAction` | campo | `UtilityBoost` | private const | |
| `Orbit/Tasks/Actions/GuardAction.cs:22` | `GuardAction` | campo | `UtilityBase` | private const | |
| `Orbit/Tasks/Actions/GuardAction.cs:23` | `GuardAction` | campo | `InnerRadiusRatio` | private const | |
| `Orbit/Tasks/Actions/GuardAction.cs:24` | `GuardAction` | campo | `SweepAngle` | private const | |
| `Orbit/Tasks/Actions/GuardAction.cs:25` | `GuardAction` | campo | `MaxWatchCandidateCount` | private const | |
| `Orbit/Tasks/Actions/GuardAction.cs:27` | `GuardAction` | campo | `_candidateBuffer` | private readonly | |
| `Orbit/Tasks/Actions/GuardAction.cs:28` | `GuardAction` | campo | `_sortBuffer` | private readonly | |
| `Orbit/Tasks/Actions/GuardAction.cs:30` | `GuardAction` | método | `UpdateScore` | public override | |
| `Orbit/Tasks/Actions/GuardAction.cs:64` | `GuardAction` | campo | `GuardOnLootPoiTimeoutSeconds` | private const | |
| `Orbit/Tasks/Actions/GuardAction.cs:66` | `GuardAction` | método | `Update` | public override | |
| `Orbit/Tasks/Actions/GuardAction.cs:174` | `GuardAction` | método | `Deactivate` | protected override | |
| `Orbit/Tasks/Actions/GuardAction.cs:188` | `GuardAction` | método | `SubmitAreaSweepJob` | private | |
| `Orbit/Tasks/Actions/GuardAction.cs:213` | `GuardAction` | campo | `angleStep` | const | |
| `Orbit/Tasks/Actions/GuardAction.cs:285` | `GuardAction` | método | `DrainAreaSweepJob` | private static | |
| `Orbit/Tasks/Actions/GuardAction.cs:296` | `GuardAction` | método | `CompleteAreaSweepJob` | private | |
| `Orbit/Tasks/Actions/GuardAction.cs:328` | `Comparer` | campo | `Instance` | public static readonly | |
| `Orbit/Tasks/Actions/GuardAction.cs:331` | `Comparer` | método | `Compare` | public override | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:23` | `LootContainerAction` | campo | `UtilityScore` | private const | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:28` | `LootContainerAction` | campo | `LootingWatchdogSeconds` | private const | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:30` | `LootContainerAction` | campo | `_states` | private readonly | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:31` | `LootContainerAction` | campo | `_lootingStartTime` | private readonly | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:33` | `LootContainerAction` | método | `UpdateScore` | public override | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:73` | `LootContainerAction` | método | `Update` | public override | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:79` | `LootContainerAction` | método | `UpdateAgent` | private | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:214` | `LootContainerAction` | campo | `ScavengeSweepMaxCandidates` | private const | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:222` | `LootContainerAction` | método | `SumSquadLootedAlive` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:246` | `LootContainerAction` | método | `ReevaluateExtractForSquad` | public static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:266` | `LootContainerAction` | método | `ReevaluateExtractOnDeath` | public static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:314` | `LootContainerAction` | método | `CheckExtractTrigger` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:376` | `LootContainerAction` | método | `CheckSoloLootExtract` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:420` | `LootContainerAction` | método | `ApplyValueSkipBlacklist` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:471` | `LootContainerAction` | método | `GetOrResolveAgentMiniLootThreshold` | internal static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:491` | `LootContainerAction` | método | `ResolveFallbackThreshold` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:498` | `LootContainerAction` | método | `IsBotScavProfile` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:513` | `LootContainerAction` | método | `GetOrResolveAgentExtractThreshold` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:559` | `LootContainerAction` | método | `TryScavengeSweep` | private | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:625` | `LootContainerAction` | método | `Deactivate` | protected override | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:662` | `BotLootState` | propriedade | `StuckLootTimeoutSeconds` | private static | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:664` | `BotLootState` | campo | `_agent` | private readonly | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:665` | `BotLootState` | campo | `_location` | private readonly | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:666` | `BotLootState` | campo | `_brain` | private readonly | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:667` | `BotLootState` | campo | `_lootedAtStart` | private | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:668` | `BotLootState` | campo | `_beganAt` | private | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:669` | `BotLootState` | campo | `_started` | private | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:671` | `BotLootState` | propriedade | `IsDone` | public | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:672` | `BotLootState` | propriedade | `Success` | public | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:679` | `BotLootState` | propriedade | `ItemsTaken` | public | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:681` | `BotLootState` | construtor | `BotLootState` |  | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:696` | `BotLootState` | método | `Begin` | public | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:759` | `BotLootState` | método | `Tick` | public | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:810` | `BotLootState` | método | `Cancel` | public | |
| `Orbit/Tasks/Actions/LootContainerAction.cs:832` | `BotLootState` | método | `CleanupBrainTarget` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:28` | `GotoObjectiveStrategy` | campo | `_moveTimeout` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:29` | `GotoObjectiveStrategy` | campo | `_guardDuration` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:30` | `GotoObjectiveStrategy` | campo | `_guardDurationCut` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:31` | `GotoObjectiveStrategy` | campo | `_adjustedGuardDuration` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:36` | `GotoObjectiveStrategy` | campo | `_scavSyntheticIdleDuration` | private readonly | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:38` | `GotoObjectiveStrategy` | método | `UpdateScore` | public override | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:48` | `GotoObjectiveStrategy` | método | `Activate` | public override | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:62` | `GotoObjectiveStrategy` | método | `Deactivate` | public override | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:69` | `GotoObjectiveStrategy` | método | `Update` | public override | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:380` | `GotoObjectiveStrategy` | campo | `_splinterScratch` | private readonly | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:383` | `GotoObjectiveStrategy` | campo | `_agentSkipScratch` | private readonly | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:389` | `GotoObjectiveStrategy` | método | `UnionWithAgentSkips` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:400` | `GotoObjectiveStrategy` | campo | `_emergencyHpParts` | private static readonly | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:407` | `GotoObjectiveStrategy` | campo | `EmergencyDropWindowSeconds` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:408` | `GotoObjectiveStrategy` | campo | `EmergencyMinDropFraction` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:409` | `GotoObjectiveStrategy` | campo | `EmergencyRecoverFraction` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:410` | `GotoObjectiveStrategy` | campo | `EmergencyFallSubWindowSeconds` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:411` | `GotoObjectiveStrategy` | campo | `EmergencyFallEps` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:414` | `GotoObjectiveStrategy` | campo | `EmergencyMaxSampleGapSeconds` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:415` | `GotoObjectiveStrategy` | campo | `EmergencyStagnantLowFraction` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:416` | `GotoObjectiveStrategy` | campo | `EmergencyStagnantLowSeconds` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:419` | `GotoObjectiveStrategy` | campo | `EmergencyBleedStoppedSeconds` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:425` | `GotoObjectiveStrategy` | método | `CanSoloExtract` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:436` | `GotoObjectiveStrategy` | método | `ClearEmergencyExtract` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:450` | `GotoObjectiveStrategy` | método | `UpdateEmergencyExtract` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:534` | `GotoObjectiveStrategy` | método | `CorpseValueSkippedByAnyMember` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:546` | `GotoObjectiveStrategy` | método | `SquadAnyMemberInCombat` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:559` | `GotoObjectiveStrategy` | método | `HpFromAtLeastAgo` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:578` | `GotoObjectiveStrategy` | método | `HpFraction` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:594` | `GotoObjectiveStrategy` | método | `ShouldDeferDecisionTick` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:612` | `GotoObjectiveStrategy` | método | `UpdateAgents` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1076` | `GotoObjectiveStrategy` | método | `TickMainObjectives` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1098` | `GotoObjectiveStrategy` | método | `CheckMainCompletion` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1222` | `GotoObjectiveStrategy` | método | `IsLootCellCleaned` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1247` | `GotoObjectiveStrategy` | campo | `UnreachabilityRefreshCooldownSeconds` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1249` | `GotoObjectiveStrategy` | método | `RefreshUnreachabilityAroundLeader` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1277` | `GotoObjectiveStrategy` | método | `ShouldUseIndependentDispatch` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1305` | `GotoObjectiveStrategy` | método | `ActiveIndependentMain` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1327` | `GotoObjectiveStrategy` | método | `DetectAndUpdateCombatCaller` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1376` | `GotoObjectiveStrategy` | método | `CheckTimeExtractTrigger` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1401` | `GotoObjectiveStrategy` | método | `RollExtractThreshold` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1414` | `GotoObjectiveStrategy` | campo | `UnreachableBlacklistThreshold` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1419` | `GotoObjectiveStrategy` | campo | `CorpseStuckTimeoutSeconds` | private const | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1425` | `GotoObjectiveStrategy` | método | `AnyMemberDesignatedForCorpse` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1441` | `GotoObjectiveStrategy` | método | `SquadAnyMemberPursuingCorpse` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1460` | `GotoObjectiveStrategy` | método | `GetInProgressMainAnchor` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1473` | `GotoObjectiveStrategy` | método | `AssignNewObjective` | private | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1556` | `GotoObjectiveStrategy` | método | `ShufflePickCoverPoints` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1578` | `GotoObjectiveStrategy` | método | `ResetDuration` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1586` | `GotoObjectiveStrategy` | método | `AdjustDuration` | private static | |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1593` | `GotoObjectiveStrategy` | método | `AdjustDuration` | private static | |
| `Orbit/UI/VersionLabelPatch.cs:22` | `VersionLabelPatch` | campo | `ModName` | private const | |
| `Orbit/UI/VersionLabelPatch.cs:24` | `VersionLabelPatch` | método | `GetTargetMethod` | protected override | |
| `Orbit/UI/VersionLabelPatch.cs:30` | `VersionLabelPatch` | método | `Prefix` | public static | |
