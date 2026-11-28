# Inventário — ORBIT 1.2.1 — O04

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **12** · Linhas: **2529**
- Tipos: **27**
- Ocorrências de patch (atributos + alvos): **12**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Systems/MovementSystem.cs` | 1461 | MovementSystem, DoorOpenWatch, StuckRemediation, SoftStuckRemediation, HardStuckRemediatio| O04 | O04 §doc |
| `Orbit/Systems/DoorSystem.cs` | 84 | DoorSyste| O04 | O04 §doc |
| `Orbit/Systems/LookSystem.cs` | 80 | LookSyste| O04 | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs` | 113 | DoorNavMes| O04 | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs` | 88 | DoorRoutingDiag, Pendin| O04 | O04 §doc |
| `Orbit/Helpers/PathHelper.cs` | 165 | PathHelpe| O04 | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs` | 61 | PositionHistor| O04 | O04 §doc |
| `Orbit/Helpers/SprintGate.cs` | 18 | SprintGat| O04 | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs` | 81 | PerfMonito| O04 | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs` | 191 | ListHelpers, VectorExtensions, TimePacing, FramePacing, RollingAverage, ColliderDistanceComparer, ControllerExtension| O04 | O04 §doc |
| `Orbit/Patches/MovementFixes.cs` | 164 | SoftTeleportTracePatch, HardTeleportTracePatch, MovementContextHumanizePatch, ManualFixedUpdateSkipPatch, BotVaultingPatc| O04 | O04 §doc |
| `Orbit/Patches/DoorUnlockTracePatch.cs` | 23 | DoorUnlockTracePatc| O04 | O04 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Systems/MovementSystem.cs:19` | class | `MovementSystem` | public |  | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:367` | struct | `DoorOpenWatch` | private |  | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1249` | class | `StuckRemediation` | private |  | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1266` | class | `SoftStuckRemediation` | private |  | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1343` | class | `HardStuckRemediation` | private |  | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:19` | class | `DoorSystem` | public |  | O04 §doc |
| `Orbit/Systems/LookSystem.cs:15` | class | `LookSystem` | public |  | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:20` | class | `DoorNavMesh` | public static |  | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:15` | class | `DoorRoutingDiag` | public static |  | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:19` | struct | `Pending` | private |  | O04 §doc |
| `Orbit/Helpers/PathHelper.cs:9` | class | `PathHelper` | public static |  | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:12` | class | `PositionHistory` | public |  | O04 §doc |
| `Orbit/Helpers/SprintGate.cs:9` | class | `SprintGate` | public static |  | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:11` | class | `PerfMonitor` | public static |  | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:13` | class | `ListHelpers` | public static |  | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:37` | class | `VectorExtensions` | public static |  | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:50` | class | `TimePacing` | public |  | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:73` | class | `FramePacing` | public |  | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:98` | class | `RollingAverage` | public |  | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:156` | class | `ColliderDistanceComparer` | public | IComparer<Collider> | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:170` | class | `ControllerExtensions` | public static |  | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:16` | class | `SoftTeleportTracePatch` | public | ModulePatch | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:65` | class | `HardTeleportTracePatch` | public | ModulePatch | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:106` | class | `MovementContextHumanizePatch` | public | ModulePatch | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:128` | class | `ManualFixedUpdateSkipPatch` | public | ModulePatch | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:147` | class | `BotVaultingPatch` | public | ModulePatch | O04 §doc |
| `Orbit/Patches/DoorUnlockTracePatch.cs:12` | class | `DoorUnlockTracePatch` | public | ModulePatch | O04 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Orbit/Patches/MovementFixes.cs:20` | `SoftTeleportTracePatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.Teleport))` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:23` | `SoftTeleportTracePatch` | atributo | `[PatchPrefix]` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:69` | `HardTeleportTracePatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.method_10))` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:72` | `HardTeleportTracePatch` | atributo | `[PatchPrefix]` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:110` | `MovementContextHumanizePatch` | alvo | `AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.IsAI))` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:113` | `MovementContextHumanizePatch` | atributo | `[PatchPrefix]` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:132` | `ManualFixedUpdateSkipPatch` | alvo | `typeof(BotMover).GetMethod(nameof(BotMover.ManualFixedUpdate))` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:135` | `ManualFixedUpdateSkipPatch` | atributo | `[PatchPrefix]` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:151` | `BotVaultingPatch` | alvo | `typeof(Player).GetMethod(nameof(Player.InitVaultingComponent))` | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:154` | `BotVaultingPatch` | atributo | `[PatchPrefix]` | O04 §doc |
| `Orbit/Patches/DoorUnlockTracePatch.cs:15` | `DoorUnlockTracePatch` | alvo | `typeof(WorldInteractiveObject).GetMethod(nameof(WorldInteractiveObject.Unlock))` | O04 §doc |
| `Orbit/Patches/DoorUnlockTracePatch.cs:17` | `DoorUnlockTracePatch` | atributo | `[PatchPostfix]` | O04 §doc |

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
| `Orbit/Systems/MovementSystem.cs:21` | `MovementSystem` | campo | `TargetEps` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:22` | `MovementSystem` | campo | `TargetEpsSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:23` | `MovementSystem` | campo | `CornerWalkEpsSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:24` | `MovementSystem` | campo | `CornerSprintEpsSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:25` | `MovementSystem` | campo | `RetryLimit` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:27` | `MovementSystem` | campo | `_navJobExecutor` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:28` | `MovementSystem` | campo | `_moveJobs` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:29` | `MovementSystem` | campo | `_stuckRemediation` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:30` | `MovementSystem` | campo | `_humanPlayers` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:31` | `MovementSystem` | campo | `_waypointSystem` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:32` | `MovementSystem` | campo | `_rescuePath` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:33` | `MovementSystem` | campo | `_wpScratch` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:35` | `MovementSystem` | construtor | `MovementSystem` |  | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:44` | `MovementSystem` | método | `Update` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:105` | `MovementSystem` | método | `IsMovementTargetCurrent` | public static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:109` | `MovementSystem` | método | `ResetGait` | public static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:120` | `MovementSystem` | método | `MoveToByPath` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:136` | `MovementSystem` | método | `MoveToDirect` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:140` | `MovementSystem` | método | `MoveRetry` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:155` | `MovementSystem` | método | `ScheduleMoveJob` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:167` | `MovementSystem` | método | `StartMovement` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:184` | `MovementSystem` | método | `UpdateMovement` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:315` | `MovementSystem` | método | `CalcMoveDirection` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:327` | `MovementSystem` | método | `HoldForDoorInteraction` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:347` | `MovementSystem` | campo | `DoorHoldMoveSpeed` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:353` | `MovementSystem` | campo | `DoorInteractHoldSeconds` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:356` | `MovementSystem` | campo | `DoorKeyUnlockMaxDistanceSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:365` | `MovementSystem` | campo | `_pendingDoorOpens` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:369` | `DoorOpenWatch` | campo | `Agent` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:370` | `DoorOpenWatch` | campo | `Door` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:371` | `DoorOpenWatch` | campo | `RequestedAtTime` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:372` | `DoorOpenWatch` | campo | `DoorPos` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:373` | `DoorOpenWatch` | campo | `InitDistance` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:374` | `DoorOpenWatch` | campo | `Kind` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:377` | `MovementSystem` | campo | `DoorWatchTimeoutSeconds` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:378` | `MovementSystem` | campo | `DoorWatchMinPhaseDistance` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:380` | `MovementSystem` | método | `DoorWatchKey` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:383` | `MovementSystem` | método | `StartDoorWatch` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:400` | `MovementSystem` | campo | `_doorWatchRemoveBuffer` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:402` | `MovementSystem` | método | `TickDoorOpenWatches` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:458` | `MovementSystem` | método | `HandleDoors` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:582` | `MovementSystem` | método | `OpenDoor` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:651` | `MovementSystem` | campo | `_doorInteractCooldown` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:652` | `MovementSystem` | campo | `DoorInteractCooldownSeconds` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:654` | `MovementSystem` | campo | `MaxRecentOpenedDoors` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:661` | `MovementSystem` | campo | `CloseDoorBehindMinDistance` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:669` | `MovementSystem` | campo | `CloseDoorBehindMaxDistance` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:677` | `MovementSystem` | campo | `RapidChurnWindowSeconds` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:686` | `MovementSystem` | campo | `RapidChurnThreshold` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:694` | `MovementSystem` | método | `RegisterPoiBlacklistAndMaybeCloseDoors` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:721` | `MovementSystem` | método | `CloseRecentDoorsBehindAgent` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:783` | `MovementSystem` | método | `XzDistance` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:793` | `MovementSystem` | campo | `PathCrossLookaheadSegments` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:809` | `MovementSystem` | método | `IsBotApproachingDoor` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:823` | `MovementSystem` | campo | `VerticalReachMeters` | const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:846` | `MovementSystem` | campo | `ForwardRayLength` | const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:871` | `MovementSystem` | campo | `DoorColliderRayLength` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:874` | `MovementSystem` | método | `ResetPath` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:883` | `MovementSystem` | método | `AssignPath` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:892` | `MovementSystem` | método | `CanSprint` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:916` | `MovementSystem` | campo | `TeleportVisLayerMask` | private static readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:918` | `MovementSystem` | campo | `TeleportVisBodyParts` | private static readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:930` | `MovementSystem` | método | `TeleportSafe` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:964` | `MovementSystem` | campo | `IdleRescueNoMoveRadiusSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:965` | `MovementSystem` | campo | `IdleRescueThresholdSeconds` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:966` | `MovementSystem` | campo | `IdleRescueMinObjectiveDistSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:967` | `MovementSystem` | campo | `IdleRescueRingRadii` | private static readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:970` | `MovementSystem` | campo | `SpawnIslandGraceSeconds` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:971` | `MovementSystem` | campo | `SpawnIslandMoveRadiusSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:972` | `MovementSystem` | campo | `SpawnIslandMinReferenceDistSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:973` | `MovementSystem` | campo | `SpawnIslandBotSafetyRadiusSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:974` | `MovementSystem` | campo | `SpawnIslandWaypointSearchRadius` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:976` | `MovementSystem` | método | `TryIdleIslandRescue` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1023` | `MovementSystem` | método | `RescueTeleportToConnectedPoint` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1054` | `MovementSystem` | método | `RescueTeleportNearSquadmate` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1061` | `MovementSystem` | campo | `minDistSqr` | const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1096` | `MovementSystem` | método | `SpawnIslandRetryDelay` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1099` | `MovementSystem` | método | `TrySpawnIslandRescue` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1186` | `MovementSystem` | método | `TryFindReachableWaypoint` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1227` | `MovementSystem` | método | `IsPathComplete` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1231` | `MovementSystem` | método | `IsClearOfPlayersAndBots` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1251` | `StuckRemediation` | campo | `_softRemediation` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1252` | `StuckRemediation` | campo | `_hardRemediation` | private readonly | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1254` | `StuckRemediation` | método | `Update` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1268` | `SoftStuckRemediation` | campo | `SpeedThreshold` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1269` | `SoftStuckRemediation` | campo | `VaultAttemptDelay` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1270` | `SoftStuckRemediation` | campo | `JumpAttemptDelay` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1271` | `SoftStuckRemediation` | campo | `FailedDelay` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1273` | `SoftStuckRemediation` | método | `Update` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1345` | `HardStuckRemediation` | campo | `StuckRadiusSqr` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1347` | `HardStuckRemediation` | campo | `PathRetryDelay` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1348` | `HardStuckRemediation` | campo | `TeleportDelay` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1349` | `HardStuckRemediation` | campo | `FailedDelay` | private const | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1351` | `HardStuckRemediation` | método | `Update` | public | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1421` | `HardStuckRemediation` | método | `Reset` | private static | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1435` | `HardStuckRemediation` | método | `AttemptTeleport` | private | O04 §doc |
| `Orbit/Systems/MovementSystem.cs:1443` | `HardStuckRemediation` | campo | `reStuckRadiusSqr` | const | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:21` | `DoorSystem` | campo | `Doors` | public readonly | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:27` | `DoorSystem` | campo | `_startedLocked` | private readonly | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:29` | `DoorSystem` | construtor | `DoorSystem` |  | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:44` | `DoorSystem` | método | `IsPassable` | private static | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:47` | `DoorSystem` | método | `RegisterBot` | public | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:55` | `DoorSystem` | método | `UnregisterBot` | public | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:61` | `DoorSystem` | método | `HandleDoorStateChanged` | private | O04 §doc |
| `Orbit/Systems/DoorSystem.cs:78` | `DoorSystem` | método | `SetIgnored` | private static | O04 §doc |
| `Orbit/Systems/LookSystem.cs:17` | `LookSystem` | campo | `MoveLookAheadDistSqr` | private const | O04 §doc |
| `Orbit/Systems/LookSystem.cs:18` | `LookSystem` | campo | `MoveTargetProxmityDistSqr` | private const | O04 §doc |
| `Orbit/Systems/LookSystem.cs:20` | `LookSystem` | método | `Update` | public static | O04 §doc |
| `Orbit/Systems/LookSystem.cs:49` | `LookSystem` | método | `LookToPoint` | public static | O04 §doc |
| `Orbit/Systems/LookSystem.cs:57` | `LookSystem` | método | `LookToDirection` | public static | O04 §doc |
| `Orbit/Systems/LookSystem.cs:70` | `LookSystem` | método | `RandomDirectionInEllipse` | public static | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:24` | `DoorNavMesh` | campo | `_linksByDoorInstanceId` | private static readonly | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:25` | `DoorNavMesh` | campo | `_linksByDoorId` | private static readonly | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:26` | `DoorNavMesh` | campo | `_carverOpenedDoorIds` | private static readonly | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:29` | `DoorNavMesh` | método | `RegisterLink` | public static | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:40` | `DoorNavMesh` | método | `GetLink` | public static | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:51` | `DoorNavMesh` | método | `OpenCarver` | public static | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:66` | `DoorNavMesh` | método | `CloseCarver` | public static | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:77` | `DoorNavMesh` | método | `IsCarverOpened` | public static | O04 §doc |
| `Orbit/Helpers/DoorNavMesh.cs:83` | `DoorNavMesh` | método | `LogLinkCensus` | public static | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:17` | `DoorRoutingDiag` | campo | `AfterDelaySeconds` | private const | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:21` | `Pending` | campo | `Door` | public | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:22` | `Pending` | campo | `Link` | public | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:23` | `Pending` | campo | `Origin` | public | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:24` | `Pending` | campo | `Target` | public | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:25` | `Pending` | campo | `Label` | public | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:26` | `Pending` | campo | `DueTime` | public | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:29` | `DoorRoutingDiag` | campo | `_pending` | private static readonly | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:30` | `DoorRoutingDiag` | campo | `_path` | private static readonly | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:33` | `DoorRoutingDiag` | método | `LogBefore` | public static | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:55` | `DoorRoutingDiag` | método | `Tick` | public static | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:69` | `DoorRoutingDiag` | método | `Snapshot` | private static | O04 §doc |
| `Orbit/Helpers/DoorRoutingDiag.cs:86` | `DoorRoutingDiag` | método | `CarverStr` | private static | O04 §doc |
| `Orbit/Helpers/PathHelper.cs:12` | `PathHelper` | método | `ClosestPointOnLine` | public static | O04 §doc |
| `Orbit/Helpers/PathHelper.cs:31` | `PathHelper` | método | `ClosestPointOnLine` | public static | O04 §doc |
| `Orbit/Helpers/PathHelper.cs:49` | `PathHelper` | método | `TotalLength` | public static | O04 §doc |
| `Orbit/Helpers/PathHelper.cs:75` | `PathHelper` | método | `CalcForwardPoint` | public static | O04 §doc |
| `Orbit/Helpers/PathHelper.cs:109` | `PathHelper` | método | `Segments2dIntersectXZ` | public static | O04 §doc |
| `Orbit/Helpers/PathHelper.cs:132` | `PathHelper` | método | `CalculatePathAngleJitter` | public static | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:14` | `PositionHistory` | campo | `_bufferSize` | private readonly | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:15` | `PositionHistory` | campo | `_positions` | private readonly | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:16` | `PositionHistory` | campo | `_writeIndex` | private | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:17` | `PositionHistory` | campo | `_validCount` | private | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:19` | `PositionHistory` | construtor | `PositionHistory` |  | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:27` | `PositionHistory` | método | `Update` | public | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:35` | `PositionHistory` | método | `GetDistanceSqr` | public | O04 §doc |
| `Orbit/Helpers/PositionHistory.cs:56` | `PositionHistory` | método | `Reset` | public | O04 §doc |
| `Orbit/Helpers/SprintGate.cs:11` | `SprintGate` | método | `IsAllowedByFaction` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:13` | `PerfMonitor` | campo | `WindowSeconds` | private const | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:14` | `PerfMonitor` | campo | `HitchThreshold` | private const | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:15` | `PerfMonitor` | campo | `BigHitchThreshold` | private const | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:17` | `PerfMonitor` | campo | `_windowStart` | private static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:18` | `PerfMonitor` | campo | `_frames` | private static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:19` | `PerfMonitor` | campo | `_sumDt` | private static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:20` | `PerfMonitor` | campo | `_maxDt` | private static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:21` | `PerfMonitor` | campo | `_hitches` | private static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:22` | `PerfMonitor` | campo | `_bigHitches` | private static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:23` | `PerfMonitor` | campo | `_gc0` | private static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:28` | `PerfMonitor` | campo | `SpawnIslandProbes` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:29` | `PerfMonitor` | campo | `RallyWaypointsCreated` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:30` | `PerfMonitor` | campo | `SweepJobsSubmitted` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:31` | `PerfMonitor` | campo | `SweepJobsCompleted` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:32` | `PerfMonitor` | campo | `SweepJobsDrained` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:33` | `PerfMonitor` | campo | `NavJobsQueuedPeak` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:36` | `PerfMonitor` | método | `Reset` | public static | O04 §doc |
| `Orbit/Helpers/PerfMonitor.cs:53` | `PerfMonitor` | método | `Tick` | public static | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:16` | `ListHelpers` | método | `SwapRemove` | public static | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:29` | `ListHelpers` | método | `SwapRemoveAt` | public static | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:40` | `VectorExtensions` | método | `ToVector2` | public static | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:43` | `VectorExtensions` | método | `ToVector3` | public static | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:52` | `TimePacing` | campo | `Interval` | public readonly | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:53` | `TimePacing` | campo | `_triggerTime` | private | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:56` | `TimePacing` | método | `Blocked` | public | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:64` | `TimePacing` | método | `Allowed` | public | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:75` | `FramePacing` | campo | `_triggerCount` | private | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:78` | `FramePacing` | método | `Blocked` | public | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:86` | `FramePacing` | método | `Allowed` | public | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:100` | `RollingAverage` | campo | `_buffer` | private readonly | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:101` | `RollingAverage` | campo | `_writeIndex` | private | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:102` | `RollingAverage` | campo | `_sum` | private | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:103` | `RollingAverage` | campo | `_count` | private | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:104` | `RollingAverage` | campo | `_updatesSinceRecalc` | private | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:112` | `RollingAverage` | método | `Update` | public | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:135` | `RollingAverage` | método | `Recalculate` | private | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:143` | `RollingAverage` | método | `Reset` | public | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:158` | `ColliderDistanceComparer` | método | `Compare` | public | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:172` | `ControllerExtensions` | método | `IsChangingWeaponNonLinq` | public static | O04 §doc |
| `Orbit/Helpers/MiscHelpers.cs:182` | `ControllerExtensions` | método | `HasAnyHandsActionNonLinq` | public static | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:18` | `SoftTeleportTracePatch` | método | `GetTargetMethod` | protected override | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:24` | `SoftTeleportTracePatch` | método | `Patch` | public static | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:67` | `HardTeleportTracePatch` | método | `GetTargetMethod` | protected override | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:73` | `HardTeleportTracePatch` | método | `Patch` | public static | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:108` | `MovementContextHumanizePatch` | método | `GetTargetMethod` | protected override | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:114` | `MovementContextHumanizePatch` | método | `Patch` | public static | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:130` | `ManualFixedUpdateSkipPatch` | método | `GetTargetMethod` | protected override | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:136` | `ManualFixedUpdateSkipPatch` | método | `PatchPrefix` | public static | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:149` | `BotVaultingPatch` | método | `GetTargetMethod` | protected override | O04 §doc |
| `Orbit/Patches/MovementFixes.cs:155` | `BotVaultingPatch` | método | `Patch` | public static | O04 §doc |
| `Orbit/Patches/DoorUnlockTracePatch.cs:14` | `DoorUnlockTracePatch` | método | `GetTargetMethod` | protected override | O04 §doc |
| `Orbit/Patches/DoorUnlockTracePatch.cs:18` | `DoorUnlockTracePatch` | método | `Patch` | public static | O04 §doc |
