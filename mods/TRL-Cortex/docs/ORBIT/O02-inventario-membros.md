# Inventário — ORBIT 1.2.1 — O02

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **13** · Linhas: **2073**
- Tipos: **40**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Entities/Agent.cs` | 167 | Agen| O02 | O02 §doc |
| `Orbit/Entities/AgentComponents.cs` | 195 | AreaSweepJob, GuardStatus, Guard, LookType, Look, MovementStatus, MovementUrgency, Movement, SoftStuckStatus, HardStuckStatus, HardStuck, SoftStuck, Stuc| O02 | O02 §doc |
| `Orbit/Entities/Entity.cs` | 41 | Entit| O02 | O02 §doc |
| `Orbit/Entities/EntityStorage.cs` | 224 | IComponentArray, ComponentArray<T>, EntityArray<T>, AgentArray, SquadArray, Dataset<T, TE>, AgentData, SquadDat| O02 | O02 §doc |
| `Orbit/Entities/MainObjective.cs` | 87 | MainObjectiveType, MainObjectiv| O02 | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs` | 78 | ObjectiveStatus, Objective, SquadObjectiveState, SquadObjectiv| O02 | O02 §doc |
| `Orbit/Entities/Squad.cs` | 306 | Squa| O02 | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs` | 292 | MainObjectiveBuilde| O02 | O02 §doc |
| `Orbit/Sain/PersonalityArchetype.cs` | 16 | PersonalityArchetyp| O02 | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs` | 25 | PersonalityFallbac| O02 | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs` | 233 | PersonalityProfile, ArchetypeTabl| O02 | O02 §doc |
| `Orbit/Sain/SainPersonality.cs` | 196 | SainPersonalit| O02 | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs` | 213 | BotType, LootingFaction, ExtractFaction, BotTypeUtil| O02 | O02 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Entities/Agent.cs:16` | class | `Agent` | public | Entity(id, taskScores) | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:19` | struct | `AreaSweepJob` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:26` | enum | `GuardStatus` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:34` | class | `Guard` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:48` | enum | `LookType` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:54` | class | `Look` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:62` | enum | `MovementStatus` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:69` | enum | `MovementUrgency` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:76` | class | `Movement` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:114` | enum | `SoftStuckStatus` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:122` | enum | `HardStuckStatus` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:130` | class | `HardStuck` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:151` | class | `SoftStuck` | public |  | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:171` | class | `Stuck` | public |  | O02 §doc |
| `Orbit/Entities/Entity.cs:11` | class | `Entity` | public | IEquatable<Entity> | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:19` | interface | `IComponentArray` | public |  | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:25` | class | `ComponentArray<T>` | public | IComponentArray | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:67` | class | `EntityArray<T>` | public |  | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:140` | class | `AgentArray` | public | EntityArray<Agent>(capacity) | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:151` | class | `SquadArray` | public | EntityArray<Squad>(capacity) | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:172` | class | `Dataset<T, TE>` | public |  | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:206` | class | `AgentData` | public | Dataset<Agent, AgentArray>(new AgentArray()) | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:216` | class | `SquadData` | public | Dataset<Squad, SquadArray>(new SquadArray()) | O02 §doc |
| `Orbit/Entities/MainObjective.cs:9` | enum | `MainObjectiveType` | public |  | O02 §doc |
| `Orbit/Entities/MainObjective.cs:31` | class | `MainObjective` | public |  | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:9` | enum | `ObjectiveStatus` | public |  | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:19` | class | `Objective` | public |  | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:58` | enum | `SquadObjectiveState` | public |  | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:64` | class | `SquadObjective` | public |  | O02 §doc |
| `Orbit/Entities/Squad.cs:14` | class | `Squad` | public | Entity(id, taskScores) | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:23` | class | `MainObjectiveBuilder` | public static |  | O02 §doc |
| `Orbit/Sain/PersonalityArchetype.cs:9` | enum | `PersonalityArchetype` | public |  | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:12` | class | `PersonalityFallback` | public static |  | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:12` | class | `PersonalityProfile` | public sealed |  | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:189` | struct | `ArchetypeTable` | private readonly |  | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:17` | class | `SainPersonality` | public static |  | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:20` | enum | `BotType` | public |  | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:44` | enum | `LootingFaction` | public |  | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:59` | enum | `ExtractFaction` | public |  | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:67` | class | `BotTypeUtils` | public static |  | O02 §doc |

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
| `Orbit/Entities/Agent.cs:18` | `Agent` | campo | `IsActive` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:19` | `Agent` | campo | `IsLeader` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:20` | `Agent` | campo | `Squad` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:22` | `Agent` | campo | `Bot` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:23` | `Agent` | campo | `Player` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:25` | `Agent` | campo | `Movement` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:26` | `Agent` | campo | `Stuck` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:27` | `Agent` | campo | `Look` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:29` | `Agent` | campo | `Objective` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:30` | `Agent` | campo | `Guard` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:41` | `Agent` | campo | `LastFailedPoiId` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:48` | `Agent` | campo | `OwnKillCorpseLocId` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:56` | `Agent` | campo | `ConsecutiveSamePoiFailures` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:65` | `Agent` | campo | `LoSBlockedPoiId` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:68` | `Agent` | campo | `LoSBlockedSinceTime` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:79` | `Agent` | campo | `GuardOnLootPoiSinceTime` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:89` | `Agent` | campo | `RecentOpenedDoors` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:99` | `Agent` | campo | `RecentPoiBlacklistTimes` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:109` | `Agent` | campo | `OwnExtractLootThreshold` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:115` | `Agent` | campo | `SoloExtractRequested` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:116` | `Agent` | campo | `SoloExtractReason` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:117` | `Agent` | campo | `SoloExtractTarget` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:118` | `Agent` | campo | `SoloLootThresholdRolled` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:125` | `Agent` | campo | `SoloExtractIsEmergency` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:126` | `Agent` | campo | `EmergencyHpLow` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:127` | `Agent` | campo | `EmergencyHpLowTime` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:130` | `Agent` | campo | `EmergencyLowSince` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:133` | `Agent` | campo | `EmergencyHpHist` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:134` | `Agent` | campo | `EmergencyHpHistTime` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:135` | `Agent` | campo | `EmergencyHpHistCount` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:138` | `Agent` | campo | `EmergencyExtractStillSince` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:139` | `Agent` | campo | `EmergencyExtractLastPos` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:146` | `Agent` | campo | `OwnMiniLootValueThreshold` | public | O02 §doc |
| `Orbit/Entities/Agent.cs:153` | `Agent` | campo | `ValueSkippedPoiIds` | public readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:155` | `Agent` | campo | `_bodyTransform` | private readonly | O02 §doc |
| `Orbit/Entities/Agent.cs:163` | `Agent` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:21` | `AreaSweepJob` | campo | `Handle` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:22` | `AreaSweepJob` | campo | `Commands` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:23` | `AreaSweepJob` | campo | `Hits` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:36` | `Guard` | campo | `Status` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:37` | `Guard` | campo | `CoverPoint` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:38` | `Guard` | campo | `AreaSweepJob` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:39` | `Guard` | campo | `WatchTimeout` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:40` | `Guard` | campo | `WatchDirections` | public readonly | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:42` | `Guard` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:56` | `Look` | campo | `Target` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:57` | `Look` | campo | `Type` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:78` | `Movement` | campo | `Infinity` | public static readonly | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:82` | `Movement` | campo | `Target` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:83` | `Movement` | campo | `Path` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:84` | `Movement` | campo | `Status` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:86` | `Movement` | campo | `CurrentCorner` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:87` | `Movement` | campo | `Retry` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:89` | `Movement` | campo | `Speed` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:90` | `Movement` | campo | `Pose` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:91` | `Movement` | campo | `Sprint` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:92` | `Movement` | campo | `Prone` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:93` | `Movement` | campo | `Urgency` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:98` | `Movement` | campo | `DoorInteractHoldUntil` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:106` | `Movement` | campo | `VoxelUpdatePacing` | public readonly | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:108` | `Movement` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:132` | `HardStuck` | campo | `PositionHistory` | public readonly | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:133` | `HardStuck` | campo | `AverageSpeed` | public readonly | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:135` | `HardStuck` | campo | `Status` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:136` | `HardStuck` | campo | `LastUpdate` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:137` | `HardStuck` | campo | `Timer` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:141` | `HardStuck` | campo | `TeleportCount` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:142` | `HardStuck` | campo | `LastTeleportPos` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:144` | `HardStuck` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:153` | `SoftStuck` | campo | `LastPosition` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:154` | `SoftStuck` | campo | `LastSpeed` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:156` | `SoftStuck` | campo | `Status` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:157` | `SoftStuck` | campo | `LastUpdate` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:158` | `SoftStuck` | campo | `Timer` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:161` | `SoftStuck` | método | `Reset` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:167` | `SoftStuck` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:173` | `Stuck` | campo | `Pacing` | public readonly | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:175` | `Stuck` | campo | `Hard` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:176` | `Stuck` | campo | `Soft` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:181` | `Stuck` | campo | `IdleRescueAnchor` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:182` | `Stuck` | campo | `IdleRescueSince` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:183` | `Stuck` | campo | `IdleRescued` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:188` | `Stuck` | campo | `SpawnIslandPos` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:189` | `Stuck` | campo | `SpawnIslandSeenAt` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:190` | `Stuck` | campo | `SpawnIslandRescued` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:191` | `Stuck` | campo | `SpawnIslandAttempts` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:192` | `Stuck` | campo | `SpawnIslandNextProbeAt` | public | O02 §doc |
| `Orbit/Entities/AgentComponents.cs:194` | `Stuck` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/Entity.cs:13` | `Entity` | campo | `Id` | public readonly | O02 §doc |
| `Orbit/Entities/Entity.cs:15` | `Entity` | campo | `TaskScores` | public readonly | O02 §doc |
| `Orbit/Entities/Entity.cs:16` | `Entity` | campo | `TaskAssignment` | public | O02 §doc |
| `Orbit/Entities/Entity.cs:18` | `Entity` | método | `Equals` | public | O02 §doc |
| `Orbit/Entities/Entity.cs:25` | `Entity` | método | `Equals` | public override | O02 §doc |
| `Orbit/Entities/Entity.cs:32` | `Entity` | método | `GetHashCode` | public override | O02 §doc |
| `Orbit/Entities/Entity.cs:34` | `Entity` | campo | `operator` | public static | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:27` | `ComponentArray` | campo | `_data` | private readonly | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:35` | `ComponentArray` | método | `Add` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:52` | `ComponentArray` | método | `Remove` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:60` | `ComponentArray` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:69` | `EntityArray` | campo | `Values` | public readonly | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:71` | `EntityArray` | campo | `_idSlots` | private readonly | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:72` | `EntityArray` | campo | `_freeIds` | private readonly | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:84` | `EntityArray` | método | `Reserve` | protected | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:103` | `EntityArray` | método | `Remove` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:142` | `AgentArray` | método | `Add` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:153` | `SquadArray` | método | `Add` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:174` | `Dataset` | campo | `Entities` | public readonly | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:176` | `Dataset` | campo | `_components` | private readonly | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:177` | `Dataset` | campo | `_componentsTypeMap` | private readonly | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:179` | `Dataset` | método | `AddEntityComponents` | protected | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:185` | `Dataset` | método | `RemoveEntity` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:192` | `Dataset` | método | `RegisterComponent` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:198` | `Dataset` | método | `GetComponentArray` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:203` | `Dataset` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:208` | `AgentData` | método | `AddEntity` | public | O02 §doc |
| `Orbit/Entities/EntityStorage.cs:218` | `SquadData` | método | `AddEntity` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:33` | `MainObjective` | campo | `Type` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:35` | `MainObjective` | campo | `CellCoords` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:39` | `MainObjective` | campo | `Position` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:40` | `MainObjective` | campo | `Completed` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:47` | `MainObjective` | campo | `KillsRoamStartedAt` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:51` | `MainObjective` | campo | `KillsRoamTargetDuration` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:56` | `MainObjective` | campo | `LootValueStartedAt` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:60` | `MainObjective` | campo | `LootValueEnteredAt` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:65` | `MainObjective` | campo | `LootValueElapsedEngaged` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:69` | `MainObjective` | campo | `LootValueLastEngagedAt` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:73` | `MainObjective` | campo | `LootValueInterrupted` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:77` | `MainObjective` | campo | `LootValueTotal` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:83` | `MainObjective` | campo | `QuestTriggerId` | public | O02 §doc |
| `Orbit/Entities/MainObjective.cs:86` | `MainObjective` | campo | `QuestTitle` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:21` | `Objective` | campo | `Status` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:22` | `Objective` | campo | `Location` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:23` | `Objective` | campo | `ArrivalPath` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:31` | `Objective` | campo | `SplinterParent` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:42` | `Objective` | campo | `DispatchTime` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:51` | `Objective` | campo | `ExfilOutsideTriggerSince` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:53` | `Objective` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:66` | `SquadObjective` | campo | `Location` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:67` | `SquadObjective` | campo | `LocationPrevious` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:68` | `SquadObjective` | campo | `CoverPoints` | public readonly | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:70` | `SquadObjective` | campo | `Status` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:72` | `SquadObjective` | campo | `StartTime` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:73` | `SquadObjective` | campo | `Duration` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:74` | `SquadObjective` | campo | `DurationAdjusted` | public | O02 §doc |
| `Orbit/Entities/ObjectiveComponents.cs:76` | `SquadObjective` | método | `ToString` | public override | O02 §doc |
| `Orbit/Entities/Squad.cs:16` | `Squad` | campo | `Members` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:17` | `Squad` | campo | `Objective` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:18` | `Squad` | campo | `TargetMembersCount` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:29` | `Squad` | campo | `CompletedPoiIds` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:37` | `Squad` | campo | `LootCellCooldowns` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:45` | `Squad` | campo | `CellFloorAssignments` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:51` | `Squad` | campo | `LastLootCell` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:58` | `Squad` | campo | `LastKnownCell` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:65` | `Squad` | campo | `RecentlyRefreshedCells` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:73` | `Squad` | campo | `SpawnCell` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:80` | `Squad` | campo | `ExtractRequested` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:87` | `Squad` | campo | `ExtractRequestedReason` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:94` | `Squad` | campo | `ExtractValueRandomization` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:102` | `Squad` | campo | `ConsecutiveDispatchFailures` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:111` | `Squad` | campo | `ConsecutiveFailedDispatches` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:118` | `Squad` | campo | `RecentlyVisitedPoiCooldowns` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:126` | `Squad` | campo | `TimeExtractThresholdSeconds` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:135` | `Squad` | campo | `MainObjectives` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:140` | `Squad` | campo | `CombatCallerMemberIdx` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:144` | `Squad` | campo | `CombatCallerLastSeenAt` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:149` | `Squad` | campo | `CombatCallerPosition` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:157` | `Squad` | campo | `PreInterruptObjectiveLocation` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:163` | `Squad` | campo | `LastOpportunisticCorpseScanTime` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:169` | `Squad` | campo | `CorpseWatchdogLocId` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:170` | `Squad` | campo | `CorpseWatchdogSince` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:176` | `Squad` | campo | `LastDecisionTickTime` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:179` | `Squad` | campo | `DecisionThrottled` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:188` | `Squad` | campo | `SpawnPosition` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:195` | `Squad` | campo | `DerivedEntryPoint` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:196` | `Squad` | campo | `ExfilEligibilityLogged` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:200` | `Squad` | campo | `NearestExfilCached` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:201` | `Squad` | campo | `NearestExfilCachedAt` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:207` | `Squad` | campo | `Archetype` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:214` | `Squad` | campo | `Personality` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:222` | `Squad` | campo | `SainResolutionPending` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:229` | `Squad` | campo | `SainResolveDeadline` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:236` | `Squad` | campo | `CombatCallerWaypoint` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:244` | `Squad` | campo | `PendingOwnKillKillerAgentId` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:251` | `Squad` | campo | `PendingOwnKillCorpseLocId` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:261` | `Squad` | campo | `PendingDeadMemberRecoveryProfileId` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:268` | `Squad` | campo | `PendingDeadMemberRecoveryValue` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:275` | `Squad` | campo | `ForceUnlockDoorIds` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:283` | `Squad` | campo | `OpenCarverDoors` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:291` | `Squad` | campo | `FailedDoorUnlockIds` | public readonly | O02 §doc |
| `Orbit/Entities/Squad.cs:293` | `Squad` | campo | `Leader` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:301` | `Squad` | método | `AddAgent` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:303` | `Squad` | método | `RemoveAgent` | public | O02 §doc |
| `Orbit/Entities/Squad.cs:305` | `Squad` | método | `ToString` | public override | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:25` | `MainObjectiveBuilder` | método | `Generate` | public static | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:109` | `MainObjectiveBuilder` | campo | `MaxRetriesOnDuplicate` | const | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:179` | `MainObjectiveBuilder` | método | `RollKills` | private static | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:197` | `MainObjectiveBuilder` | método | `RollLootValue` | private static | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:217` | `MainObjectiveBuilder` | método | `RollQuest` | private static | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:261` | `MainObjectiveBuilder` | método | `SquadAlreadyHasQuest` | private static | O02 §doc |
| `Orbit/Sain/MainObjectiveBuilder.cs:272` | `MainObjectiveBuilder` | método | `BuildQuestPool` | private static | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:14` | `PersonalityFallback` | campo | `PmcMainCountMin` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:15` | `PersonalityFallback` | campo | `PmcMainCountMax` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:16` | `PersonalityFallback` | campo | `PmcMixQuest` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:17` | `PersonalityFallback` | campo | `PmcMixKills` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:18` | `PersonalityFallback` | campo | `PmcMixLootValue` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:19` | `PersonalityFallback` | campo | `KillsRoamDuration` | public static readonly | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:20` | `PersonalityFallback` | campo | `LootCoverage` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:21` | `PersonalityFallback` | campo | `ScavengeSweepRadius` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:22` | `PersonalityFallback` | campo | `SplinterSearchRadius` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:23` | `PersonalityFallback` | campo | `TopLootCellsMax` | public const | O02 §doc |
| `Orbit/Sain/PersonalityFallback.cs:24` | `PersonalityFallback` | campo | `LockedDoorUnlockProba` | public const | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:14` | `PersonalityProfile` | campo | `Archetype` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:17` | `PersonalityProfile` | campo | `MainMixQuestWeight` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:18` | `PersonalityProfile` | campo | `MainMixKillsWeight` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:19` | `PersonalityProfile` | campo | `MainMixLootValueWeight` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:20` | `PersonalityProfile` | campo | `MainCount` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:21` | `PersonalityProfile` | campo | `KillsRoamDuration` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:22` | `PersonalityProfile` | campo | `TopLootCellsMax` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:25` | `PersonalityProfile` | campo | `ExtractLootThreshold` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:26` | `PersonalityProfile` | campo | `LootCoverage` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:27` | `PersonalityProfile` | campo | `ScavengeSweepRadius` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:28` | `PersonalityProfile` | campo | `SplinterSearchRadius` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:29` | `PersonalityProfile` | campo | `MiniLootValueThreshold` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:30` | `PersonalityProfile` | campo | `LockedDoorUnlockProba` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:34` | `PersonalityProfile` | campo | `SprintPropensity` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:36` | `PersonalityProfile` | construtor | `PersonalityProfile` |  | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:71` | `PersonalityProfile` | método | `RollExtractThresholdFor` | public static | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:80` | `PersonalityProfile` | método | `GetMiniLootThresholdFor` | public static | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:90` | `PersonalityProfile` | método | `Roll` | public static | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:113` | `PersonalityProfile` | método | `ResolveTable` | private static | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:191` | `ArchetypeTable` | campo | `MainMixQuest` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:192` | `ArchetypeTable` | campo | `MainMixKills` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:193` | `ArchetypeTable` | campo | `MainMixLootValue` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:194` | `ArchetypeTable` | campo | `MainCount` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:195` | `ArchetypeTable` | campo | `KillsRoamDuration` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:196` | `ArchetypeTable` | campo | `TopLootCellsMax` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:197` | `ArchetypeTable` | campo | `ExtractLootThreshold` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:198` | `ArchetypeTable` | campo | `LootCoverage` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:199` | `ArchetypeTable` | campo | `ScavengeSweepRadius` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:200` | `ArchetypeTable` | campo | `SplinterSearchRadius` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:201` | `ArchetypeTable` | campo | `MiniLootValueThreshold` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:202` | `ArchetypeTable` | campo | `LockedDoorUnlockProba` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:203` | `ArchetypeTable` | campo | `SprintPropensity` | public readonly | O02 §doc |
| `Orbit/Sain/PersonalityProfile.cs:205` | `ArchetypeTable` | construtor | `ArchetypeTable` |  | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:19` | `SainPersonality` | campo | `_initAttempted` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:20` | `SainPersonality` | campo | `_typesResolved` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:21` | `SainPersonality` | campo | `_botManagerComponentType` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:22` | `SainPersonality` | campo | `_ePersonalityType` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:23` | `SainPersonality` | campo | `_botsProperty` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:24` | `SainPersonality` | campo | `_instanceProperty` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:25` | `SainPersonality` | campo | `_cachedBotManager` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:26` | `SainPersonality` | campo | `_cachedBotManagerWorld` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:28` | `SainPersonality` | propriedade | `IsSainAvailable` | public static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:30` | `SainPersonality` | método | `InitIfNeeded` | public static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:61` | `SainPersonality` | método | `ResolveBotManager` | private static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:118` | `SainPersonality` | método | `GetBrainName` | public static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:173` | `SainPersonality` | método | `MapBrainToArchetype` | public static | O02 §doc |
| `Orbit/Sain/SainPersonality.cs:187` | `SainPersonality` | método | `ContainsToken` | private static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:70` | `BotTypeUtils` | método | `HasScav` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:71` | `BotTypeUtils` | método | `HasPmc` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:72` | `BotTypeUtils` | método | `HasPlayerScav` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:73` | `BotTypeUtils` | método | `HasRaider` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:74` | `BotTypeUtils` | método | `HasCultist` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:75` | `BotTypeUtils` | método | `HasBoss` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:76` | `BotTypeUtils` | método | `HasFollower` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:77` | `BotTypeUtils` | método | `HasBloodhound` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:78` | `BotTypeUtils` | método | `HasGoon` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:82` | `BotTypeUtils` | método | `IsBotEnabled` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:85` | `BotTypeUtils` | método | `IsBotEnabled` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:88` | `BotTypeUtils` | método | `IsBotEnabled` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:139` | `BotTypeUtils` | método | `IsPMC` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:142` | `BotTypeUtils` | método | `IsScav` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:149` | `BotTypeUtils` | método | `IsGoon` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:158` | `BotTypeUtils` | método | `IsCultist` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:167` | `BotTypeUtils` | método | `IsRaider` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:171` | `BotTypeUtils` | método | `IsBloodhound` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:176` | `BotTypeUtils` | método | `IsBoss` | public static | O02 §doc |
| `Orbit/Helpers/BotTypeUtils.cs:203` | `BotTypeUtils` | método | `WillBeAPlayerScav` | public static | O02 §doc |
