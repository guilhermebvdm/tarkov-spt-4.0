# Inventário — QuestingBots 0.11.0 — Q04

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **15** · Linhas: **3451**
- Tipos: **18**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/Components/BotQuestBuilder.cs` | 626 | BotQuestBuilde| Q04 | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs` | 149 | QuestMinLevelFinde| Q04 | Q04 §doc |
| `Client/Components/QuestValidationComponent.cs` | 71 | QuestValidationComponen| Q04 | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs` | 977 | BotJobAssignmentFactor| Q04 | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs` | 398 | QuestHelper| Q04 | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs` | 276 | JobAssignmentStatus, BotJobAssignmen| Q04 | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs` | 42 | JobAssignmen| Q04 | Q04 §doc |
| `Client/Models/Questing/Quest.cs` | 301 | Ques| Q04 | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs` | 44 | QuestItemObjectiv| Q04 | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs` | 251 | LootAfterCompleting, QuestObjectiv| Q04 | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs` | 182 | QuestAction, QuestObjectiveSte| Q04 | Q04 §doc |
| `Client/Models/Questing/QuestSpawnPointObjective.cs` | 41 | QuestSpawnPointObjectiv| Q04 | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs` | 45 | QuestZoneObjectiv| Q04 | Q04 §doc |
| `Client/Models/Questing/SptRawQuestClass.cs` | 23 | SptRawQuestClas| Q04 | Q04 §doc |
| `Client/Models/Questing/StoredQuestLocation.cs` | 25 | StoredQuestLocatio| Q04 | Q04 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/Components/BotQuestBuilder.cs:22` | class | `BotQuestBuilder` | public | MonoBehaviour | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:15` | class | `QuestMinLevelFinder` | public |  | Q04 §doc |
| `Client/Components/QuestValidationComponent.cs:15` | class | `QuestValidationComponent` | public | MonoBehaviour | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:20` | class | `BotJobAssignmentFactory` | public static |  | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:18` | class | `QuestHelpers` | public static |  | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:17` | enum | `JobAssignmentStatus` | public |  | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:27` | class | `BotJobAssignment` | public | JobAssignment | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:10` | class | `JobAssignment` | public | ICloneable | Q04 §doc |
| `Client/Models/Questing/Quest.cs:19` | class | `Quest` | public | JSONObject<Quest> | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs:11` | class | `QuestItemObjective` | public | QuestObjective | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:16` | enum | `LootAfterCompleting` | public |  | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:23` | class | `QuestObjective` | public |  | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:17` | enum | `QuestAction` | public |  | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:32` | class | `QuestObjectiveStep` | public |  | Q04 §doc |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:11` | class | `QuestSpawnPointObjective` | public | QuestObjective | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs:10` | class | `QuestZoneObjective` | public | QuestObjective | Q04 §doc |
| `Client/Models/Questing/SptRawQuestClass.cs:8` | class | `SptRawQuestClass` | public | RawQuestClass | Q04 §doc |
| `Client/Models/Questing/StoredQuestLocation.cs:11` | class | `StoredQuestLocation` | public |  | Q04 §doc |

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
| `Client/Components/BotQuestBuilder.cs:24` | `BotQuestBuilder` | propriedade | `IsBuildingQuests` | public | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:25` | `BotQuestBuilder` | propriedade | `HaveQuestsBeenBuilt` | public | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:27` | `BotQuestBuilder` | campo | `enumeratorWithTimeLimit` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:28` | `BotQuestBuilder` | campo | `zoneAndItemQuestPositions` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:29` | `BotQuestBuilder` | campo | `questPathFinder` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:30` | `BotQuestBuilder` | campo | `zoneIDsInLocation` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:32` | `BotQuestBuilder` | método | `Awake` | protected | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:38` | `BotQuestBuilder` | método | `Update` | protected | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:43` | `BotQuestBuilder` | método | `GetStaticPaths` | public | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:48` | `BotQuestBuilder` | método | `StartAddAirdropChaserQuest` | public | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:64` | `BotQuestBuilder` | método | `AddAirdropChaserQuest` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:88` | `BotQuestBuilder` | método | `LoadAllQuests` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:227` | `BotQuestBuilder` | método | `LoadCustomQuests` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:278` | `BotQuestBuilder` | método | `LoadQuest` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:321` | `BotQuestBuilder` | método | `ProcessTrigger` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:402` | `BotQuestBuilder` | método | `findNavMeshPointForCollider` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:453` | `BotQuestBuilder` | método | `getPointCostForCollider` | private static | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:474` | `BotQuestBuilder` | método | `updateEFTQuestObjectives` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:513` | `BotQuestBuilder` | método | `createGoToPositionQuest` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:549` | `BotQuestBuilder` | método | `createSpawnPointQuest` | private | Q04 §doc |
| `Client/Components/BotQuestBuilder.cs:598` | `BotQuestBuilder` | método | `getBossSpawnZones` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:17` | `QuestMinLevelFinder` | campo | `cachedMinLevelsForQuestIds` | private static | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:19` | `QuestMinLevelFinder` | campo | `minLevelsForQuests` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:21` | `QuestMinLevelFinder` | campo | `targetQuest` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:23` | `QuestMinLevelFinder` | construtor | `QuestMinLevelFinder` |  | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:28` | `QuestMinLevelFinder` | método | `ClearCache` | public static | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:33` | `QuestMinLevelFinder` | método | `FindMinLevel` | public | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:35` | `QuestMinLevelFinder` | método | `FindMinLevel` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:56` | `QuestMinLevelFinder` | método | `UpdateCache` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:69` | `QuestMinLevelFinder` | método | `UpdateMinLevelFromQuestRequirements` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:98` | `QuestMinLevelFinder` | método | `GetLevelFromConditionLevel` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:109` | `QuestMinLevelFinder` | método | `GetLevelFromConditionQuest` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:122` | `QuestMinLevelFinder` | método | `UpdateMinLevel` | private | Q04 §doc |
| `Client/Components/QuestMinLevelFinder.cs:135` | `QuestMinLevelFinder` | método | `UpdateCachedMinLevel` | private | Q04 §doc |
| `Client/Components/QuestValidationComponent.cs:17` | `QuestValidationComponent` | campo | `ignoredLocations` | private static | Q04 §doc |
| `Client/Components/QuestValidationComponent.cs:19` | `QuestValidationComponent` | campo | `questsValidated` | private | Q04 §doc |
| `Client/Components/QuestValidationComponent.cs:21` | `QuestValidationComponent` | método | `Update` | protected | Q04 §doc |
| `Client/Components/QuestValidationComponent.cs:51` | `QuestValidationComponent` | método | `validateAllQuestFiles` | private | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:22` | `BotJobAssignmentFactory` | campo | `enumeratorWithTimeLimit` | private static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:23` | `BotJobAssignmentFactory` | campo | `allQuests` | private static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:24` | `BotJobAssignmentFactory` | campo | `botJobAssignments` | private static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:26` | `BotJobAssignmentFactory` | propriedade | `QuestCount` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:28` | `BotJobAssignmentFactory` | método | `FindQuestsWithZone` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:29` | `BotJobAssignmentFactory` | método | `CanMoreBotsDoQuest` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:31` | `BotJobAssignmentFactory` | método | `Clear` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:45` | `BotJobAssignmentFactory` | método | `ProcessAllQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:51` | `BotJobAssignmentFactory` | método | `ProcessAllQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:57` | `BotJobAssignmentFactory` | método | `ProcessAllQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:63` | `BotJobAssignmentFactory` | método | `AddQuest` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:91` | `BotJobAssignmentFactory` | método | `FindQuest` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:102` | `BotJobAssignmentFactory` | método | `RemoveBlacklistedQuestObjectives` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:159` | `BotJobAssignmentFactory` | método | `FailAllJobAssignmentsForBot` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:172` | `BotJobAssignmentFactory` | método | `InactivateAllJobAssignmentsForBot` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:185` | `BotJobAssignmentFactory` | método | `NumberOfConsecutiveFailedAssignments` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:199` | `BotJobAssignmentFactory` | método | `NumberOfActiveBots` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:218` | `BotJobAssignmentFactory` | método | `RemainingObjectivesForBot` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:242` | `BotJobAssignmentFactory` | método | `NearestToBot` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:264` | `BotJobAssignmentFactory` | método | `TimeWhenLastEndedForBot` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:286` | `BotJobAssignmentFactory` | método | `ElapsedTimeWhenLastEndedForBot` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:297` | `BotJobAssignmentFactory` | método | `TimeWhenBotStarted` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:317` | `BotJobAssignmentFactory` | método | `ElapsedTimeSinceBotStarted` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:328` | `BotJobAssignmentFactory` | método | `CanAssignToBot` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:381` | `BotJobAssignmentFactory` | método | `TryArchiveIfBotCanRepeat` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:407` | `BotJobAssignmentFactory` | método | `TryArchiveRepeatableAssignments` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:419` | `BotJobAssignmentFactory` | método | `CanBotRepeatQuestObjective` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:438` | `BotJobAssignmentFactory` | método | `HasBotBeingDoingQuestTooLong` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:449` | `BotJobAssignmentFactory` | método | `GetCurrentJobAssignment` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:486` | `BotJobAssignmentFactory` | método | `DoesBotHaveNewJobAssignment` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:521` | `BotJobAssignmentFactory` | método | `GetNewBotJobAssignment` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:627` | `BotJobAssignmentFactory` | método | `RegisterBotJobAssignment` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:639` | `BotJobAssignmentFactory` | método | `GetAllPossibleQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:652` | `BotJobAssignmentFactory` | método | `GetRandomQuest` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:751` | `BotJobAssignmentFactory` | método | `GetAllQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:761` | `BotJobAssignmentFactory` | método | `GetCompletedOrAchivedQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:766` | `BotJobAssignmentFactory` | método | `NumberOfCompletedOrAchivedQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:775` | `BotJobAssignmentFactory` | método | `NumberOfCompletedOrAchivedEFTQuests` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:785` | `BotJobAssignmentFactory` | método | `WriteQuestLogFile` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:835` | `BotJobAssignmentFactory` | método | `WriteBotJobAssignmentLogFile` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:897` | `BotJobAssignmentFactory` | método | `CreateAllPossibleJobAssignments` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:916` | `BotJobAssignmentFactory` | método | `GetQuestObjectivesNearPosition` | public static | Q04 §doc |
| `Client/Controllers/BotJobAssignmentFactory.cs:948` | `BotJobAssignmentFactory` | método | `CheckBotJobAssignmentValidity` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:20` | `QuestHelpers` | campo | `zoneAndItemQuestPositions` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:21` | `QuestHelpers` | campo | `allZoneIDsForCondition` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:22` | `QuestHelpers` | campo | `plantTimeForCondition` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:23` | `QuestHelpers` | campo | `beaconTimeForCondition` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:25` | `QuestHelpers` | método | `ClearCache` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:34` | `QuestHelpers` | método | `ApplyQuestSettingsFromConfig` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:44` | `QuestHelpers` | método | `ApplyQuestSettingsFromConfig` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:50` | `QuestHelpers` | método | `ValidateQuestFiles` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:64` | `QuestHelpers` | método | `LoadZoneAndItemQuestPositions` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:77` | `QuestHelpers` | método | `GetAllZoneIDs` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:92` | `QuestHelpers` | método | `FindPlantTime` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:103` | `QuestHelpers` | método | `FindBeaconTime` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:114` | `QuestHelpers` | método | `LocateQuestItems` | public static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:231` | `QuestHelpers` | método | `getAllZoneIDs` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:297` | `QuestHelpers` | método | `FindPlantTime` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:325` | `QuestHelpers` | método | `FindBeaconTime` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:353` | `QuestHelpers` | método | `findQuestValue` | private static | Q04 §doc |
| `Client/Helpers/QuestHelpers.cs:371` | `QuestHelpers` | método | `recursiveConditionSearch` | private static | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:29` | `BotJobAssignment` | propriedade | `Status` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:30` | `BotJobAssignment` | propriedade | `BotOwner` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:31` | `BotJobAssignment` | propriedade | `BotName` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:32` | `BotJobAssignment` | propriedade | `BotNickname` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:33` | `BotJobAssignment` | propriedade | `BotLevel` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:34` | `BotJobAssignment` | propriedade | `DoorToUnlock` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:35` | `BotJobAssignment` | propriedade | `StartTime` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:36` | `BotJobAssignment` | propriedade | `EndTime` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:37` | `BotJobAssignment` | propriedade | `HasCompletePath` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:38` | `BotJobAssignment` | propriedade | `MinElapsedTime` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:40` | `BotJobAssignment` | propriedade | `IsActive` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:41` | `BotJobAssignment` | propriedade | `IsCompletedOrArchived` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:42` | `BotJobAssignment` | propriedade | `LookToPosition` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:43` | `BotJobAssignment` | propriedade | `TargetPosition` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:44` | `BotJobAssignment` | propriedade | `IgnoreHearing` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:45` | `BotJobAssignment` | propriedade | `ForceUnlock` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:46` | `BotJobAssignment` | propriedade | `RequireForFollowers` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:47` | `BotJobAssignment` | propriedade | `PrioritizeOverFollowing` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:48` | `BotJobAssignment` | propriedade | `MustTeleport` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:50` | `BotJobAssignment` | campo | `_objectiveManager` | private | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:64` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:70` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:81` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:90` | `BotJobAssignment` | construtor | `BotJobAssignment` |  | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:95` | `BotJobAssignment` | método | `TimeSinceStarted` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:105` | `BotJobAssignment` | método | `TimeSinceEnded` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:115` | `BotJobAssignment` | método | `HasWaitedLongEnoughAfterEnding` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:120` | `BotJobAssignment` | método | `TrySetNextObjectiveStep` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:139` | `BotJobAssignment` | método | `InitializeObjectiveStep` | private | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:148` | `BotJobAssignment` | método | `Complete` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:165` | `BotJobAssignment` | método | `InstructFollowersToComplete` | private | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:194` | `BotJobAssignment` | método | `Fail` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:206` | `BotJobAssignment` | método | `Start` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:211` | `BotJobAssignment` | método | `Inactivate` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:221` | `BotJobAssignment` | método | `Archive` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:226` | `BotJobAssignment` | método | `SetDoorToUnlock` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:232` | `BotJobAssignment` | método | `DoorIsUnlocked` | public | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:243` | `BotJobAssignment` | método | `startInternal` | private | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:254` | `BotJobAssignment` | método | `endInternal` | private | Q04 §doc |
| `Client/Models/Questing/BotJobAssignment.cs:264` | `BotJobAssignment` | método | `updateBotInfo` | private | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:12` | `JobAssignment` | propriedade | `QuestAssignment` | public | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:13` | `JobAssignment` | propriedade | `QuestObjectiveAssignment` | public | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:14` | `JobAssignment` | propriedade | `QuestObjectiveStepAssignment` | public | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:16` | `JobAssignment` | propriedade | `Position` | public | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:17` | `JobAssignment` | propriedade | `IsSpawnSearchQuest` | public | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:19` | `JobAssignment` | construtor | `JobAssignment` |  | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:24` | `JobAssignment` | construtor | `JobAssignment` |  | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:31` | `JobAssignment` | método | `ToString` | public override | Q04 §doc |
| `Client/Models/Questing/JobAssignment.cs:37` | `JobAssignment` | método | `Clone` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:22` | `Quest` | propriedade | `IsRepeatable` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:25` | `Quest` | propriedade | `PMCsOnly` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:28` | `Quest` | propriedade | `IsCamping` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:31` | `Quest` | propriedade | `IsSniping` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:34` | `Quest` | propriedade | `MinLevel` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:37` | `Quest` | propriedade | `MaxLevel` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:40` | `Quest` | propriedade | `MaxBots` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:43` | `Quest` | propriedade | `MaxBotsInGroup` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:46` | `Quest` | propriedade | `Desirability` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:49` | `Quest` | propriedade | `MinRaidET` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:52` | `Quest` | propriedade | `MaxRaidET` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:55` | `Quest` | propriedade | `MaxTimeOnQuest` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:58` | `Quest` | propriedade | `AlarmQuest` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:61` | `Quest` | propriedade | `CanRunBetweenObjectives` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:64` | `Quest` | propriedade | `RequiredSwitches` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:67` | `Quest` | propriedade | `ForbiddenWeapons` | private | Q04 §doc |
| `Client/Models/Questing/Quest.cs:70` | `Quest` | propriedade | `BotRoleFilter` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:73` | `Quest` | propriedade | `Template` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:76` | `Quest` | propriedade | `IsActiveForPlayer` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:79` | `Quest` | propriedade | `name` | private | Q04 §doc |
| `Client/Models/Questing/Quest.cs:82` | `Quest` | propriedade | `serializableWaypointPositions` | private | Q04 §doc |
| `Client/Models/Questing/Quest.cs:85` | `Quest` | propriedade | `objectives` | private | Q04 §doc |
| `Client/Models/Questing/Quest.cs:88` | `Quest` | campo | `waypointPositions` | private | Q04 §doc |
| `Client/Models/Questing/Quest.cs:90` | `Quest` | propriedade | `IsEFTQuest` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:93` | `Quest` | propriedade | `AllObjectives` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:94` | `Quest` | propriedade | `NumberOfObjectives` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:97` | `Quest` | propriedade | `ValidObjectives` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:98` | `Quest` | propriedade | `NumberOfValidObjectives` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:100` | `Quest` | construtor | `Quest` |  | Q04 §doc |
| `Client/Models/Questing/Quest.cs:105` | `Quest` | construtor | `Quest` |  | Q04 §doc |
| `Client/Models/Questing/Quest.cs:110` | `Quest` | construtor | `Quest` |  | Q04 §doc |
| `Client/Models/Questing/Quest.cs:115` | `Quest` | método | `ToString` | public override | Q04 §doc |
| `Client/Models/Questing/Quest.cs:120` | `Quest` | método | `GetName` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:135` | `Quest` | método | `Clear` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:140` | `Quest` | método | `GetWaypointPositions` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:174` | `Quest` | método | `CanAssignBot` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:207` | `Quest` | método | `AddObjective` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:214` | `Quest` | método | `TryRemoveObjective` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:227` | `Quest` | método | `GetObjectiveForZoneID` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:233` | `Quest` | método | `GetObjectiveForLootItem` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:239` | `Quest` | método | `GetObjectiveForLootItem` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:245` | `Quest` | método | `GetObjectiveForSpawnPoint` | public | Q04 §doc |
| `Client/Models/Questing/Quest.cs:251` | `Quest` | método | `GetObjective` | private | Q04 §doc |
| `Client/Models/Questing/Quest.cs:270` | `Quest` | método | `isSwitchInCorrectPosition` | private | Q04 §doc |
| `Client/Models/Questing/Quest.cs:286` | `Quest` | método | `canAssignForBotType` | private | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs:13` | `QuestItemObjective` | propriedade | `Item` | public | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs:15` | `QuestItemObjective` | campo | `ItemName` | private | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs:17` | `QuestItemObjective` | construtor | `QuestItemObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs:22` | `QuestItemObjective` | construtor | `QuestItemObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs:28` | `QuestItemObjective` | método | `Clear` | public override | Q04 §doc |
| `Client/Models/Questing/QuestItemObjective.cs:34` | `QuestItemObjective` | método | `ToString` | public override | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:26` | `QuestObjective` | propriedade | `IsRepeatable` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:29` | `QuestObjective` | propriedade | `MinDistanceFromBot` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:32` | `QuestObjective` | propriedade | `MaxDistanceFromBot` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:35` | `QuestObjective` | propriedade | `MaxRunDistance` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:39` | `QuestObjective` | propriedade | `LootAfterCompletingSetting` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:42` | `QuestObjective` | campo | `DoorIDToUnlock` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:45` | `QuestObjective` | campo | `InteractionPositionToUnlockDoor` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:48` | `QuestObjective` | propriedade | `IgnoreHearing` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:51` | `QuestObjective` | propriedade | `PrioritizeOverFollowing` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:54` | `QuestObjective` | campo | `name` | private | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:57` | `QuestObjective` | campo | `questObjectiveSteps` | private | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:59` | `QuestObjective` | propriedade | `Name` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:60` | `QuestObjective` | propriedade | `AllSteps` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:61` | `QuestObjective` | propriedade | `StepCount` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:63` | `QuestObjective` | construtor | `QuestObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:68` | `QuestObjective` | construtor | `QuestObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:73` | `QuestObjective` | construtor | `QuestObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:78` | `QuestObjective` | construtor | `QuestObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:83` | `QuestObjective` | método | `ToString` | public override | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:88` | `QuestObjective` | método | `Clear` | public virtual | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:97` | `QuestObjective` | método | `DeleteAllSteps` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:102` | `QuestObjective` | método | `AddStep` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:115` | `QuestObjective` | método | `SetName` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:120` | `QuestObjective` | método | `GetFirstStepPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:130` | `QuestObjective` | método | `SetFirstPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:140` | `QuestObjective` | método | `SetAllPositions` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:148` | `QuestObjective` | método | `SetFirstWaitTimeAfterCompleting` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:158` | `QuestObjective` | método | `GetAllPositions` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:163` | `QuestObjective` | método | `TrySnapAllStepPositionsToNavMesh` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:180` | `QuestObjective` | método | `TryFindAllInteractiveObjects` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:196` | `QuestObjective` | método | `CanAssignBot` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:225` | `QuestObjective` | método | `GetNextObjectiveStep` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjective.cs:243` | `QuestObjective` | método | `UpdateQuestObjectiveStepNumbers` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:35` | `QuestObjectiveStep` | propriedade | `WaitTimeAfterCompleting` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:38` | `QuestObjectiveStep` | propriedade | `SerializablePosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:41` | `QuestObjectiveStep` | propriedade | `SerializableLookToPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:44` | `QuestObjectiveStep` | propriedade | `SerializableTargetPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:48` | `QuestObjectiveStep` | propriedade | `ActionType` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:51` | `QuestObjectiveStep` | propriedade | `MinElapsedTime` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:54` | `QuestObjectiveStep` | propriedade | `SwitchID` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:57` | `QuestObjectiveStep` | propriedade | `MaxDistance` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:60` | `QuestObjectiveStep` | propriedade | `ChanceOfHavingKey` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:63` | `QuestObjectiveStep` | propriedade | `ForceUnlock` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:66` | `QuestObjectiveStep` | propriedade | `RequireForFollowers` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:69` | `QuestObjectiveStep` | propriedade | `StepNumber` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:72` | `QuestObjectiveStep` | propriedade | `InteractiveObject` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:74` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:79` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:84` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:89` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:94` | `QuestObjectiveStep` | construtor | `QuestObjectiveStep` |  | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:99` | `QuestObjectiveStep` | método | `ToString` | public override | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:104` | `QuestObjectiveStep` | método | `GetPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:114` | `QuestObjectiveStep` | método | `GetLookToPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:124` | `QuestObjectiveStep` | método | `GetTargetPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:134` | `QuestObjectiveStep` | método | `SetPosition` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:145` | `QuestObjectiveStep` | método | `TrySnapToNavMesh` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:164` | `QuestObjectiveStep` | método | `TryFindSwitch` | public | Q04 §doc |
| `Client/Models/Questing/QuestObjectiveStep.cs:175` | `QuestObjectiveStep` | método | `GetRandomMinElapsedTime` | public | Q04 §doc |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:13` | `QuestSpawnPointObjective` | propriedade | `SpawnPoint` | public | Q04 §doc |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:15` | `QuestSpawnPointObjective` | construtor | `QuestSpawnPointObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:20` | `QuestSpawnPointObjective` | construtor | `QuestSpawnPointObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:25` | `QuestSpawnPointObjective` | método | `Clear` | public override | Q04 §doc |
| `Client/Models/Questing/QuestSpawnPointObjective.cs:31` | `QuestSpawnPointObjective` | método | `ToString` | public override | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs:12` | `QuestZoneObjective` | propriedade | `ZoneID` | public | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs:14` | `QuestZoneObjective` | construtor | `QuestZoneObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs:19` | `QuestZoneObjective` | construtor | `QuestZoneObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs:24` | `QuestZoneObjective` | construtor | `QuestZoneObjective` |  | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs:29` | `QuestZoneObjective` | método | `Clear` | public override | Q04 §doc |
| `Client/Models/Questing/QuestZoneObjective.cs:35` | `QuestZoneObjective` | método | `ToString` | public override | Q04 §doc |
| `Client/Models/Questing/SptRawQuestClass.cs:11` | `SptRawQuestClass` | campo | `SptQuestName` | public | Q04 §doc |
| `Client/Models/Questing/SptRawQuestClass.cs:13` | `SptRawQuestClass` | construtor | `SptRawQuestClass` |  | Q04 §doc |
| `Client/Models/Questing/SptRawQuestClass.cs:18` | `SptRawQuestClass` | construtor | `SptRawQuestClass` |  | Q04 §doc |
| `Client/Models/Questing/StoredQuestLocation.cs:14` | `StoredQuestLocation` | propriedade | `Name` | public | Q04 §doc |
| `Client/Models/Questing/StoredQuestLocation.cs:17` | `StoredQuestLocation` | propriedade | `Position` | public | Q04 §doc |
| `Client/Models/Questing/StoredQuestLocation.cs:19` | `StoredQuestLocation` | construtor | `StoredQuestLocation` |  | Q04 §doc |
