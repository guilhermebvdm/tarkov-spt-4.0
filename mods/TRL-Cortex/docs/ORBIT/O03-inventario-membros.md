# Inventário — ORBIT 1.2.1 — O03

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **10** · Linhas: **3770**
- Tipos: **16**
- Ocorrências de patch (atributos + alvos): **8**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Systems/WaypointSystem.cs` | 2896 | Cell, WaypointSystem, Zon| O03 | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs` | 54 | CoverCategory, CoverPoin| O03 | O03 §doc |
| `Orbit/Navigation/DangerZoneCarver.cs` | 51 | DangerZoneCarve| O03 | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs` | 60 | NavJob, NavJobExecuto| O03 | O03 §doc |
| `Orbit/Navigation/Waypoint.cs` | 85 | WaypointCategor| O03 | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs` | 356 | WaypointGatherer, CoverData, Exfi| O03 | O03 §doc |
| `Orbit/Patches/NavMesh.cs` | 52 | DoorCarverShrinkPatc| O03 | O03 §doc |
| `Orbit/Patches/CorpseRegistrationPatch.cs` | 153 | CorpseRegistrationPatc| O03 | O03 §doc |
| `Orbit/Patches/InventoryChangePatch.cs` | 36 | InventoryChangePatc| O03 | O03 §doc |
| `Orbit/Patches/AirdropLandedPatch.cs` | 27 | AirdropLandedPatc| O03 | O03 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Systems/WaypointSystem.cs:18` | struct | `Cell` | public |  | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:37` | class | `WaypointSystem` | public |  | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2886` | struct | `Zone` | public readonly |  | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:6` | enum | `CoverCategory` | public |  | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:19` | struct | `CoverPoint` | public readonly | IEquatable<CoverPoint> | O03 §doc |
| `Orbit/Navigation/DangerZoneCarver.cs:12` | class | `DangerZoneCarver` | public static |  | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:11` | class | `NavJob` | public |  | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:25` | class | `NavJobExecutor` | public |  | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:8` | enum | `WaypointCategory` | public |  | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:22` | class | `Waypoint` | public | IEquatable<Waypoint> | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:20` | class | `WaypointGatherer` | public |  | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:337` | struct | `CoverData` | private readonly |  | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:343` | struct | `Exfil` | private readonly | IEquatable<Exfil> | O03 §doc |
| `Orbit/Patches/NavMesh.cs:13` | class | `DoorCarverShrinkPatch` | public | ModulePatch | O03 §doc |
| `Orbit/Patches/CorpseRegistrationPatch.cs:21` | class | `CorpseRegistrationPatch` | public | ModulePatch | O03 §doc |
| `Orbit/Patches/InventoryChangePatch.cs:19` | class | `InventoryChangePatch` | public | ModulePatch | O03 §doc |
| `Orbit/Patches/AirdropLandedPatch.cs:12` | class | `AirdropLandedPatch` | public | ModulePatch | O03 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Orbit/Patches/NavMesh.cs:17` | `DoorCarverShrinkPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))` | O03 §doc |
| `Orbit/Patches/NavMesh.cs:20` | `DoorCarverShrinkPatch` | atributo | `[PatchPostfix]` | O03 §doc |
| `Orbit/Patches/CorpseRegistrationPatch.cs:27` | `CorpseRegistrationPatch` | alvo | `typeof(Player).GetMethod(nameof(Player.CreateCorpse), Type.EmptyTypes)` | O03 §doc |
| `Orbit/Patches/CorpseRegistrationPatch.cs:30` | `CorpseRegistrationPatch` | atributo | `[PatchPostfix]` | O03 §doc |
| `Orbit/Patches/InventoryChangePatch.cs:23` | `InventoryChangePatch` | alvo | `typeof(Player).GetMethod(nameof(Player.OnItemAddedOrRemoved), BindingFlags.Instance \| BindingFlags.Public)` | O03 §doc |
| `Orbit/Patches/InventoryChangePatch.cs:26` | `InventoryChangePatch` | atributo | `[PatchPostfix]` | O03 §doc |
| `Orbit/Patches/AirdropLandedPatch.cs:18` | `AirdropLandedPatch` | alvo | `typeof(AirdropLogicClass).GetMethod(nameof(AirdropLogicClass.method_0))` | O03 §doc |
| `Orbit/Patches/AirdropLandedPatch.cs:21` | `AirdropLandedPatch` | atributo | `[PatchPostfix]` | O03 §doc |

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
| `Orbit/Systems/WaypointSystem.cs:20` | `Cell` | campo | `Waypoints` | public readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:21` | `Cell` | campo | `Congestion` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:22` | `Cell` | campo | `CorpseCount` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:39` | `WaypointSystem` | campo | `_cells` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:40` | `WaypointSystem` | campo | `_cellSize` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:41` | `WaypointSystem` | campo | `_cellSubSize` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:42` | `WaypointSystem` | campo | `_gridSize` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:43` | `WaypointSystem` | campo | `_worldMin` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:45` | `WaypointSystem` | campo | `_validCellQueue` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:46` | `WaypointSystem` | campo | `_assignments` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:48` | `WaypointSystem` | campo | `_botsController` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:49` | `WaypointSystem` | campo | `_zoneConfig` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:50` | `WaypointSystem` | campo | `_zones` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:51` | `WaypointSystem` | campo | `_advectionField` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:52` | `WaypointSystem` | campo | `_mapId` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:56` | `WaypointSystem` | campo | `_humanPlayers` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:57` | `WaypointSystem` | campo | `_convergenceField` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:58` | `WaypointSystem` | campo | `_convergencePlayerCoords` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:59` | `WaypointSystem` | campo | `_convergenceUpdatePacing` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:60` | `WaypointSystem` | campo | `_convergence` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:61` | `WaypointSystem` | campo | `_convergenceRadius` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:62` | `WaypointSystem` | campo | `_convergenceForce` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:64` | `WaypointSystem` | campo | `_tempCoordsBuffer` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:65` | `WaypointSystem` | campo | `_waypointGatherer` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:69` | `WaypointSystem` | campo | `_waypointCells` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:74` | `WaypointSystem` | campo | `_claims` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:79` | `WaypointSystem` | campo | `_lootItemIdToWaypointId` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:85` | `WaypointSystem` | campo | `_pathReachable` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:91` | `WaypointSystem` | campo | `_squadUnreachable` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:97` | `WaypointSystem` | campo | `_rawLockedDoors` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:100` | `WaypointSystem` | campo | `_pendingRemoval` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:102` | `WaypointSystem` | propriedade | `Cells` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:103` | `WaypointSystem` | propriedade | `GridSize` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:104` | `WaypointSystem` | propriedade | `WorldMin` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:105` | `WaypointSystem` | propriedade | `CellSize` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:106` | `WaypointSystem` | propriedade | `AdvectionField` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:107` | `WaypointSystem` | propriedade | `ConvergenceField` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:108` | `WaypointSystem` | propriedade | `Zones` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:110` | `WaypointSystem` | construtor | `WaypointSystem` |  | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:227` | `WaypointSystem` | método | `ReloadConfig` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:239` | `WaypointSystem` | método | `Update` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:251` | `WaypointSystem` | propriedade | `ConvergenceActive` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:253` | `WaypointSystem` | método | `CalculateConvergence` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:312` | `WaypointSystem` | método | `CalculateAdvectionZones` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:390` | `WaypointSystem` | campo | `IslandedFailureThreshold` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:392` | `WaypointSystem` | método | `RequestNear` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:527` | `WaypointSystem` | campo | `HomeAttractionMaxMagnitude` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:528` | `WaypointSystem` | campo | `HomeAttractionDistanceForFullStrength` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:536` | `WaypointSystem` | método | `ComputeHomeAttraction` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:579` | `WaypointSystem` | método | `IsCurrentCellAnchorOfPendingMain` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:592` | `WaypointSystem` | método | `ComputeMainObjectiveAttraction` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:625` | `WaypointSystem` | método | `ScavOrIslandedLocalOnly` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:641` | `WaypointSystem` | método | `IsSquadIslanded` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:655` | `WaypointSystem` | método | `AddRuntimeWaypoint` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:671` | `WaypointSystem` | campo | `_runtimeIdCounter` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:672` | `WaypointSystem` | método | `NewRuntimeWaypointId` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:678` | `WaypointSystem` | campo | `_corpseKillerSquadId` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:680` | `WaypointSystem` | método | `TagCorpseKillerSquad` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:684` | `WaypointSystem` | método | `WasCorpseKilledBySquad` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:695` | `WaypointSystem` | método | `ClearSquadCorpseCredits` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:709` | `WaypointSystem` | campo | `_corpseKillerCreditScratch` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:713` | `WaypointSystem` | campo | `OwnKillCorpseMaxCellDistance` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:718` | `WaypointSystem` | campo | `_lastLoggedOwnKillCorpse` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:724` | `WaypointSystem` | método | `TryPickOwnKillCorpse` | internal | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:784` | `WaypointSystem` | método | `TryGetOwnKillCorpseForAgent` | internal | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:818` | `WaypointSystem` | método | `HasLineOfSightToCorpse` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:835` | `WaypointSystem` | método | `SquadOwnsQuest` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:848` | `WaypointSystem` | método | `CorpseRequiresSightOrSquadKillForSquad` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:856` | `WaypointSystem` | método | `TryFindOpportunisticCorpse` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:931` | `WaypointSystem` | método | `FindRoamSplinterForMember` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:946` | `WaypointSystem` | campo | `MinSyntheticHopMeters` | const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:967` | `WaypointSystem` | campo | `selfExclusionDistSqr` | const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1050` | `WaypointSystem` | método | `NearestHumanDistanceSqr` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1068` | `WaypointSystem` | método | `CreateVirtualWaypoint` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1081` | `WaypointSystem` | método | `FindLootSplinterForFollower` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1140` | `WaypointSystem` | campo | `NearestExfilCacheTtlSeconds` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1142` | `WaypointSystem` | método | `FindNearestEligibleExfil` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1185` | `WaypointSystem` | método | `ScanNearestReachableExfil` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1211` | `WaypointSystem` | método | `LogEligibleExfilsForSquad` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1263` | `WaypointSystem` | método | `ApplyLootCoverageRollForCell` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1320` | `WaypointSystem` | método | `ClearSquadUnreachabilityForCell` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1340` | `WaypointSystem` | método | `FindNearbySweepTarget` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1396` | `WaypointSystem` | método | `RemoveWaypoint` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1431` | `WaypointSystem` | método | `RemoveLooseLootByItemId` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1442` | `WaypointSystem` | método | `TryClaim` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1455` | `WaypointSystem` | método | `ReleaseClaim` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1464` | `WaypointSystem` | método | `IsClaimed` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1466` | `WaypointSystem` | método | `RegisterWaypointInCell` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1502` | `WaypointSystem` | método | `Return` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1519` | `WaypointSystem` | método | `IsSquadPmc` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1526` | `WaypointSystem` | método | `IsLootCategory` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1535` | `WaypointSystem` | campo | `RuntimeWaypointIdStart` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1537` | `WaypointSystem` | método | `IsRuntimeWaypoint` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1546` | `WaypointSystem` | método | `CellHasRuntimeLootPoi` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1563` | `WaypointSystem` | método | `HasActiveKillsRoamMain` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1576` | `WaypointSystem` | método | `IsLootCooldownActive` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1590` | `WaypointSystem` | método | `WorldToCell` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1599` | `WaypointSystem` | campo | `TimmyWrongCellProba` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1600` | `WaypointSystem` | campo | `TimmyForgetBlacklistProba` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1602` | `WaypointSystem` | campo | `_adjacentOffsets` | private static readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1609` | `WaypointSystem` | método | `PickRandomAdjacentValidCell` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1632` | `WaypointSystem` | método | `WorldToCell` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1640` | `WaypointSystem` | método | `CellToWorld` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1654` | `WaypointSystem` | método | `XzDistanceSqr` | public static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1662` | `WaypointSystem` | método | `IsValidCell` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1665` | `WaypointSystem` | método | `RequestFar` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1685` | `WaypointSystem` | método | `AssignWaypoint` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1739` | `WaypointSystem` | método | `RollForceUnlockForPick` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1808` | `WaypointSystem` | método | `HasFailedDoorOnPath` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1826` | `WaypointSystem` | campo | `MainAnchorTolerance` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1827` | `WaypointSystem` | campo | `MainAnchorToleranceSqr` | private static readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1830` | `WaypointSystem` | método | `IsWaypointMainAnchorOfSquad` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1886` | `WaypointSystem` | método | `ResolveSquadFloor` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1914` | `WaypointSystem` | método | `RerollFloorIfExhausted` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1959` | `WaypointSystem` | campo | `_floorScratch` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1968` | `WaypointSystem` | método | `AllAliveMembersValueSkipped` | internal static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1982` | `WaypointSystem` | método | `PickFromCell` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1985` | `WaypointSystem` | campo | `_exhaustedFloorsScratch` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:1987` | `WaypointSystem` | método | `PickFromCell` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2223` | `WaypointSystem` | método | `RequiresReachabilityCheck` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2250` | `WaypointSystem` | campo | `_reachabilityScratchPath` | private readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2252` | `WaypointSystem` | método | `IsReachableFromPosition` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2258` | `WaypointSystem` | método | `IsWaypointReachable` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2317` | `WaypointSystem` | campo | `LockedDoorDetectionRadius` | private const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2320` | `WaypointSystem` | método | `IsSquadKnownUnreachable` | internal | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2327` | `WaypointSystem` | método | `CategoryAllowsLockedDoorBypass` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2343` | `WaypointSystem` | método | `CollectNearbyLockedDoors` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2378` | `WaypointSystem` | método | `WithinLootDetourRange` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2408` | `WaypointSystem` | método | `SquadCanUseWaypoint` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2491` | `WaypointSystem` | método | `HasBotUnreachableRequirement` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2521` | `WaypointSystem` | método | `SquadCanUseWaypointIgnoringEntry` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2548` | `WaypointSystem` | método | `MatchesBotSpawnEntry` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2583` | `WaypointSystem` | método | `ResolveDerivedEntryPoint` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2629` | `WaypointSystem` | método | `GetPositiveForceZoneAnchors` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2655` | `WaypointSystem` | campo | `_topLootCellsCache` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2663` | `WaypointSystem` | método | `GetTopLootCells` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2708` | `WaypointSystem` | método | `SumCellLootValue` | public | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2724` | `WaypointSystem` | método | `SumWaypointRoubleValue` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2763` | `WaypointSystem` | método | `EstimateWaypointValue` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2789` | `WaypointSystem` | método | `PropagateForce` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2791` | `WaypointSystem` | campo | `baseForce` | const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2814` | `WaypointSystem` | método | `PopulateCell` | private | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2820` | `WaypointSystem` | campo | `resolution` | const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2830` | `WaypointSystem` | campo | `poiExclusionRadius` | const | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2867` | `WaypointSystem` | método | `IsTooCloseToBuiltinPoi` | private static | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2888` | `Zone` | campo | `Coords` | public readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2889` | `Zone` | campo | `Radius` | public readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2890` | `Zone` | campo | `Force` | public readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2891` | `Zone` | campo | `Decay` | public readonly | O03 §doc |
| `Orbit/Systems/WaypointSystem.cs:2893` | `Zone` | método | `ToString` | public override | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:21` | `CoverPoint` | campo | `Position` | public readonly | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:22` | `CoverPoint` | campo | `Direction` | public readonly | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:23` | `CoverPoint` | campo | `Category` | public readonly | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:24` | `CoverPoint` | campo | `Level` | public readonly | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:26` | `CoverPoint` | construtor | `CoverPoint` |  | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:34` | `CoverPoint` | construtor | `CoverPoint` |  | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:47` | `CoverPoint` | método | `Equals` | public | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:49` | `CoverPoint` | método | `Equals` | public override | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:51` | `CoverPoint` | método | `GetHashCode` | public override | O03 §doc |
| `Orbit/Navigation/CoverPoint.cs:53` | `CoverPoint` | método | `ToString` | public override | O03 §doc |
| `Orbit/Navigation/DangerZoneCarver.cs:14` | `DangerZoneCarver` | método | `AddNavmeshCutter` | public static | O03 §doc |
| `Orbit/Navigation/DangerZoneCarver.cs:31` | `DangerZoneCarver` | método | `AddCutter` | private static | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:13` | `NavJob` | campo | `Origin` | public readonly | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:14` | `NavJob` | campo | `Target` | public readonly | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:15` | `NavJob` | campo | `Status` | public | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:16` | `NavJob` | campo | `Path` | public | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:17` | `NavJob` | propriedade | `IsReady` | public | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:27` | `NavJobExecutor` | campo | `_jobQueue` | private readonly | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:29` | `NavJobExecutor` | método | `Submit` | public | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:36` | `NavJobExecutor` | método | `Submit` | public | O03 §doc |
| `Orbit/Navigation/NavJobExecutor.cs:43` | `NavJobExecutor` | método | `Update` | public | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:22` | `Waypoint` | método | `Waypoint` | public | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:33` | `Waypoint` | campo | `_id` | private readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:34` | `Waypoint` | propriedade | `Id` | public | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:37` | `Waypoint` | campo | `Name` | public readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:38` | `Waypoint` | campo | `Position` | public readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:39` | `Waypoint` | campo | `RadiusSqr` | public readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:40` | `Waypoint` | campo | `Category` | public readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:41` | `Waypoint` | campo | `Doors` | public readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:42` | `Waypoint` | campo | `CoverPoints` | public readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:49` | `Waypoint` | campo | `Target` | public readonly | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:59` | `Waypoint` | campo | `LockedDoorsOnPath` | public | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:61` | `Waypoint` | método | `Equals` | public | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:67` | `Waypoint` | método | `Equals` | public override | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:74` | `Waypoint` | método | `GetHashCode` | public override | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:76` | `Waypoint` | campo | `operator` | public static | O03 §doc |
| `Orbit/Navigation/Waypoint.cs:84` | `Waypoint` | método | `ToString` | public override | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:22` | `WaypointGatherer` | campo | `_idCounter` | private static | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:24` | `WaypointGatherer` | método | `CollectBuiltinWaypoints` | public | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:140` | `WaypointGatherer` | método | `CreateSyntheticWaypoint` | public | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:149` | `WaypointGatherer` | campo | `arrivalRadius` | const | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:151` | `WaypointGatherer` | campo | `category` | const | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:171` | `WaypointGatherer` | método | `CreateBuiltinWaypoint` | private | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:211` | `WaypointGatherer` | método | `ValidateAndAddWaypoint` | private | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:224` | `WaypointGatherer` | método | `Shuffle` | private static | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:234` | `WaypointGatherer` | método | `HasScavCoopRequirement` | private static | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:246` | `WaypointGatherer` | método | `CollectBuiltinCoverData` | private | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:249` | `WaypointGatherer` | campo | `voxelSize` | const | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:293` | `WaypointGatherer` | método | `CollectSyntheticCoverData` | private static | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:328` | `WaypointGatherer` | método | `IsReachable` | private static | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:339` | `CoverData` | campo | `Doors` | public readonly | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:340` | `CoverData` | campo | `CoverPoints` | public readonly | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:345` | `Exfil` | campo | `Point` | public readonly | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:350` | `Exfil` | método | `Equals` | public | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:352` | `Exfil` | método | `Equals` | public override | O03 §doc |
| `Orbit/Navigation/WaypointGatherer.cs:354` | `Exfil` | método | `GetHashCode` | public override | O03 §doc |
| `Orbit/Patches/NavMesh.cs:15` | `DoorCarverShrinkPatch` | método | `GetTargetMethod` | protected override | O03 §doc |
| `Orbit/Patches/NavMesh.cs:21` | `DoorCarverShrinkPatch` | método | `Patch` | public static | O03 §doc |
| `Orbit/Patches/CorpseRegistrationPatch.cs:23` | `CorpseRegistrationPatch` | método | `GetTargetMethod` | protected override | O03 §doc |
| `Orbit/Patches/CorpseRegistrationPatch.cs:31` | `CorpseRegistrationPatch` | método | `Postfix` | public static | O03 §doc |
| `Orbit/Patches/InventoryChangePatch.cs:21` | `InventoryChangePatch` | método | `GetTargetMethod` | protected override | O03 §doc |
| `Orbit/Patches/InventoryChangePatch.cs:27` | `InventoryChangePatch` | método | `Postfix` | public static | O03 §doc |
| `Orbit/Patches/AirdropLandedPatch.cs:14` | `AirdropLandedPatch` | campo | `OnAirdropLanded` | public static | O03 §doc |
| `Orbit/Patches/AirdropLandedPatch.cs:16` | `AirdropLandedPatch` | método | `GetTargetMethod` | protected override | O03 §doc |
| `Orbit/Patches/AirdropLandedPatch.cs:22` | `AirdropLandedPatch` | método | `Postfix` | public static | O03 §doc |
