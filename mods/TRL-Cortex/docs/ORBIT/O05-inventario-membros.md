# Inventário — ORBIT 1.2.1 — O05

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **4** · Linhas: **2768**
- Tipos: **6**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs` | 1599 | GotoObjectiveStrateg| O05 | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs` | 589 | GotoObjectiveActio| O05 | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs` | 334 | GuardAction, Compare| O05 | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs` | 246 | ExtractAction, VExStat| O05 | O05 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:26` | class | `GotoObjectiveStrategy` | public | Task<Squad>(hysteresis) | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:18` | class | `GotoObjectiveAction` | public | Task<Agent>(hysteresis) | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:19` | class | `GuardAction` | public | Task<Agent>(hysteresis) | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:326` | class | `Comparer` | public sealed | Comparer<ValueTuple<float, Vector3>> | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:25` | class | `ExtractAction` | public | Task<Agent>(hysteresis) | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:50` | class | `VExState` | private sealed |  | O05 §doc |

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
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:28` | `GotoObjectiveStrategy` | campo | `_moveTimeout` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:29` | `GotoObjectiveStrategy` | campo | `_guardDuration` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:30` | `GotoObjectiveStrategy` | campo | `_guardDurationCut` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:31` | `GotoObjectiveStrategy` | campo | `_adjustedGuardDuration` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:36` | `GotoObjectiveStrategy` | campo | `_scavSyntheticIdleDuration` | private readonly | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:38` | `GotoObjectiveStrategy` | método | `UpdateScore` | public override | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:48` | `GotoObjectiveStrategy` | método | `Activate` | public override | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:62` | `GotoObjectiveStrategy` | método | `Deactivate` | public override | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:69` | `GotoObjectiveStrategy` | método | `Update` | public override | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:380` | `GotoObjectiveStrategy` | campo | `_splinterScratch` | private readonly | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:383` | `GotoObjectiveStrategy` | campo | `_agentSkipScratch` | private readonly | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:389` | `GotoObjectiveStrategy` | método | `UnionWithAgentSkips` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:400` | `GotoObjectiveStrategy` | campo | `_emergencyHpParts` | private static readonly | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:407` | `GotoObjectiveStrategy` | campo | `EmergencyDropWindowSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:408` | `GotoObjectiveStrategy` | campo | `EmergencyMinDropFraction` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:409` | `GotoObjectiveStrategy` | campo | `EmergencyRecoverFraction` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:410` | `GotoObjectiveStrategy` | campo | `EmergencyFallSubWindowSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:411` | `GotoObjectiveStrategy` | campo | `EmergencyFallEps` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:414` | `GotoObjectiveStrategy` | campo | `EmergencyMaxSampleGapSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:415` | `GotoObjectiveStrategy` | campo | `EmergencyStagnantLowFraction` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:416` | `GotoObjectiveStrategy` | campo | `EmergencyStagnantLowSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:419` | `GotoObjectiveStrategy` | campo | `EmergencyBleedStoppedSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:425` | `GotoObjectiveStrategy` | método | `CanSoloExtract` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:436` | `GotoObjectiveStrategy` | método | `ClearEmergencyExtract` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:450` | `GotoObjectiveStrategy` | método | `UpdateEmergencyExtract` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:534` | `GotoObjectiveStrategy` | método | `CorpseValueSkippedByAnyMember` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:546` | `GotoObjectiveStrategy` | método | `SquadAnyMemberInCombat` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:559` | `GotoObjectiveStrategy` | método | `HpFromAtLeastAgo` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:578` | `GotoObjectiveStrategy` | método | `HpFraction` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:594` | `GotoObjectiveStrategy` | método | `ShouldDeferDecisionTick` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:612` | `GotoObjectiveStrategy` | método | `UpdateAgents` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1076` | `GotoObjectiveStrategy` | método | `TickMainObjectives` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1098` | `GotoObjectiveStrategy` | método | `CheckMainCompletion` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1222` | `GotoObjectiveStrategy` | método | `IsLootCellCleaned` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1247` | `GotoObjectiveStrategy` | campo | `UnreachabilityRefreshCooldownSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1249` | `GotoObjectiveStrategy` | método | `RefreshUnreachabilityAroundLeader` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1277` | `GotoObjectiveStrategy` | método | `ShouldUseIndependentDispatch` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1305` | `GotoObjectiveStrategy` | método | `ActiveIndependentMain` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1327` | `GotoObjectiveStrategy` | método | `DetectAndUpdateCombatCaller` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1376` | `GotoObjectiveStrategy` | método | `CheckTimeExtractTrigger` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1401` | `GotoObjectiveStrategy` | método | `RollExtractThreshold` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1414` | `GotoObjectiveStrategy` | campo | `UnreachableBlacklistThreshold` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1419` | `GotoObjectiveStrategy` | campo | `CorpseStuckTimeoutSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1425` | `GotoObjectiveStrategy` | método | `AnyMemberDesignatedForCorpse` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1441` | `GotoObjectiveStrategy` | método | `SquadAnyMemberPursuingCorpse` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1460` | `GotoObjectiveStrategy` | método | `GetInProgressMainAnchor` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1473` | `GotoObjectiveStrategy` | método | `AssignNewObjective` | private | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1556` | `GotoObjectiveStrategy` | método | `ShufflePickCoverPoints` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1578` | `GotoObjectiveStrategy` | método | `ResetDuration` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1586` | `GotoObjectiveStrategy` | método | `AdjustDuration` | private static | O05 §doc |
| `Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs:1593` | `GotoObjectiveStrategy` | método | `AdjustDuration` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:20` | `GotoObjectiveAction` | campo | `UtilityBase` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:21` | `GotoObjectiveAction` | campo | `UtilityBoost` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:22` | `GotoObjectiveAction` | campo | `UtilityBoostMaxDistSqr` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:27` | `GotoObjectiveAction` | campo | `WalkApproachDistanceSqr` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:34` | `GotoObjectiveAction` | campo | `NavSnapArrivalRadius` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:35` | `GotoObjectiveAction` | campo | `NavSnapArrivalRadiusSqr` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:41` | `GotoObjectiveAction` | campo | `CorpseNavSnapArrivalRadius` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:42` | `GotoObjectiveAction` | campo | `CorpseNavSnapArrivalRadiusSqr` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:51` | `GotoObjectiveAction` | campo | `DispatchGraceSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:59` | `GotoObjectiveAction` | campo | `ExfilOutsideTriggerForceExtractSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:63` | `GotoObjectiveAction` | campo | `StuckEnRouteThresholdSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:64` | `GotoObjectiveAction` | campo | `StuckEnRouteMoveDistSqr` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:67` | `GotoObjectiveAction` | método | `UpdateScore` | public override | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:114` | `GotoObjectiveAction` | método | `Update` | public override | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:368` | `GotoObjectiveAction` | método | `Deactivate` | protected override | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:386` | `GotoObjectiveAction` | método | `ShouldSprintToObjective` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:400` | `GotoObjectiveAction` | campo | `LoSBlockedTimeoutSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:408` | `GotoObjectiveAction` | método | `TrackLoSBlocked` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:433` | `GotoObjectiveAction` | método | `ClearLoSBlockedTracking` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:444` | `GotoObjectiveAction` | método | `TrackArrivalFailure` | private | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:508` | `GotoObjectiveAction` | método | `IsAgentInsideExfilTrigger` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:522` | `GotoObjectiveAction` | método | `ActivateExfilForBot` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:557` | `GotoObjectiveAction` | método | `RequiresArrivalLoSCheck` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:565` | `GotoObjectiveAction` | método | `HasArrivalLineOfSight` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GotoObjectiveAction.cs:577` | `GotoObjectiveAction` | método | `IsLootableForAgent` | internal static | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:21` | `GuardAction` | campo | `UtilityBoost` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:22` | `GuardAction` | campo | `UtilityBase` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:23` | `GuardAction` | campo | `InnerRadiusRatio` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:24` | `GuardAction` | campo | `SweepAngle` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:25` | `GuardAction` | campo | `MaxWatchCandidateCount` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:27` | `GuardAction` | campo | `_candidateBuffer` | private readonly | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:28` | `GuardAction` | campo | `_sortBuffer` | private readonly | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:30` | `GuardAction` | método | `UpdateScore` | public override | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:64` | `GuardAction` | campo | `GuardOnLootPoiTimeoutSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:66` | `GuardAction` | método | `Update` | public override | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:174` | `GuardAction` | método | `Deactivate` | protected override | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:188` | `GuardAction` | método | `SubmitAreaSweepJob` | private | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:213` | `GuardAction` | campo | `angleStep` | const | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:285` | `GuardAction` | método | `DrainAreaSweepJob` | private static | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:296` | `GuardAction` | método | `CompleteAreaSweepJob` | private | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:328` | `Comparer` | campo | `Instance` | public static readonly | O05 §doc |
| `Orbit/Tasks/Actions/GuardAction.cs:331` | `Comparer` | método | `Compare` | public override | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:29` | `ExtractAction` | campo | `UtilityScore` | private const | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:33` | `ExtractAction` | campo | `FootExtractStandTime` | private const | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:38` | `ExtractAction` | campo | `VExCountdownSeconds` | private const | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:43` | `ExtractAction` | campo | `VExWaitTimeout` | private const | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:47` | `ExtractAction` | campo | `_footExtractStartTime` | private readonly | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:52` | `VExState` | campo | `Exfil` | public | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:53` | `VExState` | campo | `FirstArrivalTime` | public | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:54` | `VExState` | campo | `CountdownStartTime` | public | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:56` | `ExtractAction` | campo | `_vexSquadStates` | private readonly | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:58` | `ExtractAction` | método | `UpdateScore` | public override | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:68` | `ExtractAction` | método | `Update` | public override | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:74` | `ExtractAction` | método | `UpdateAgent` | private | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:96` | `ExtractAction` | método | `UpdateFootExtract` | private | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:113` | `ExtractAction` | método | `UpdateVExExtract` | private | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:162` | `ExtractAction` | método | `IsAllSquadAtVEx` | private static | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:174` | `ExtractAction` | método | `DespawnSquadAtVEx` | private | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:204` | `ExtractAction` | método | `DespawnAgent` | private static | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:236` | `ExtractAction` | método | `ForceDespawn` | internal static | O05 §doc |
| `Orbit/Tasks/Actions/ExtractAction.cs:238` | `ExtractAction` | método | `Deactivate` | protected override | O05 §doc |
