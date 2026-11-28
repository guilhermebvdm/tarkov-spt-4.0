# Inventário — QuestingBots 0.11.0 — Q06

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **13** · Linhas: **2537**
- Tipos: **15**
- Ocorrências de patch (atributos + alvos): **19**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/Components/LightkeeperIslandMonitor.cs` | 330 | LightkeeperIslandMonito| Q06 | Q06 §doc |
| `Client/Components/LocationData.cs` | 1290 | LocationDat| Q06 | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs` | 325 | WeaponClass, ItemHelper| Q06 | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs` | 58 | RaidHelper| Q06 | Q06 §doc |
| `Client/Patches/AirdropLandPatch.cs` | 47 | AirdropLandPatc| Q06 | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs` | 103 | CanDeactivateMinePatch, LastUpdateInf| Q06 | Q06 §doc |
| `Client/Patches/CheckLookEnemyPatch.cs` | 48 | CheckLookEnemyPatc| Q06 | Q06 §doc |
| `Client/Patches/DisableLocalAvoidancePatch.cs` | 40 | DisableLocalAvoidancePatc| Q06 | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs` | 28 | LighthouseTraderZoneAwakePatc| Q06 | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs` | 75 | LighthouseTraderZonePlayerAttackPatc| Q06 | Q06 §doc |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs` | 63 | MineDirectionalShouldExplodePatc| Q06 | Q06 §doc |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs` | 46 | OnBeenKilledByAggressorPatc| Q06 | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs` | 84 | TriggerZoneBotPoliticPatc| Q06 | Q06 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/Components/LightkeeperIslandMonitor.cs:17` | class | `LightkeeperIslandMonitor` | public | BehaviorExtensions.MonoBehaviourDelayedUpdate | Q06 §doc |
| `Client/Components/LocationData.cs:23` | class | `LocationData` | public | MonoBehaviour | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:16` | enum | `WeaponClass` | public |  | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:31` | class | `ItemHelpers` | public static |  | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:11` | class | `RaidHelpers` | public static |  | Q06 §doc |
| `Client/Patches/AirdropLandPatch.cs:16` | class | `AirdropLandPatch` | internal | ModulePatch | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:15` | class | `CanDeactivateMinePatch` | public | ModulePatch | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:17` | struct | `LastUpdateInfo` | private |  | Q06 §doc |
| `Client/Patches/CheckLookEnemyPatch.cs:13` | class | `CheckLookEnemyPatch` | public | ModulePatch | Q06 §doc |
| `Client/Patches/DisableLocalAvoidancePatch.cs:15` | class | `DisableLocalAvoidancePatch` | public | ModulePatch | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:14` | class | `LighthouseTraderZoneAwakePatch` | public | ModulePatch | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:16` | class | `LighthouseTraderZonePlayerAttackPatch` | public | ModulePatch | Q06 §doc |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:17` | class | `MineDirectionalShouldExplodePatch` | public | ModulePatch | Q06 §doc |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:15` | class | `OnBeenKilledByAggressorPatch` | public | ModulePatch | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:19` | class | `TriggerZoneBotPoliticPatch` | public | ModulePatch | Q06 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Patches/AirdropLandPatch.cs:21` | `AirdropLandPatch` | alvo | `typeof(AirdropLogicClass).GetMethod("method_15", BindingFlags.Public \| BindingFlags.Instance)` | Q06 §doc |
| `Client/Patches/AirdropLandPatch.cs:24` | `AirdropLandPatch` | atributo | `[PatchPostfix]` | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:35` | `CanDeactivateMinePatch` | alvo | `typeof(BotBewarePlantedMine).GetMethod(nameof(BotBewarePlantedMine.CanDeactivate), BindingFlags.Public \| BindingFlags.Instance)` | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:38` | `CanDeactivateMinePatch` | atributo | `[PatchPostfix]` | Q06 §doc |
| `Client/Patches/CheckLookEnemyPatch.cs:17` | `CheckLookEnemyPatch` | alvo | `typeof(EnemyInfo).GetMethod(nameof(EnemyInfo.CheckLookEnemy), BindingFlags.Public \| BindingFlags.Instance)` | Q06 §doc |
| `Client/Patches/CheckLookEnemyPatch.cs:20` | `CheckLookEnemyPatch` | atributo | `[PatchPrefix]` | Q06 §doc |
| `Client/Patches/DisableLocalAvoidancePatch.cs:19` | `DisableLocalAvoidancePatch` | alvo | `AccessTools.Field(typeof(BotMover), nameof(BotMover.LocalAvoidance)).FieldType` | Q06 §doc |
| `Client/Patches/DisableLocalAvoidancePatch.cs:20` | `DisableLocalAvoidancePatch` | alvo | `.GetMethod("ManualUpdate", BindingFlags.Public \| BindingFlags.Instance)` | Q06 §doc |
| `Client/Patches/DisableLocalAvoidancePatch.cs:23` | `DisableLocalAvoidancePatch` | atributo | `[PatchPrefix]` | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:18` | `LighthouseTraderZoneAwakePatch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.Awake), BindingFlags.Public \| BindingFlags.Instance)` | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:21` | `LighthouseTraderZoneAwakePatch` | atributo | `[PatchPostfix]` | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:29` | `LighthouseTraderZonePlayerAttackPatch` | atributo | `[PatchPostfix]` | Q06 §doc |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:32` | `MineDirectionalShouldExplodePatch` | atributo | `[PatchPrefix]` | Q06 §doc |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:19` | `OnBeenKilledByAggressorPatch` | alvo | `typeof(Player).GetMethod(nameof(Player.OnBeenKilledByAggressor), BindingFlags.Public \| BindingFlags.Instance)` | Q06 §doc |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:22` | `OnBeenKilledByAggressorPatch` | atributo | `[PatchPostfix]` | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:23` | `TriggerZoneBotPoliticPatch` | alvo | `typeof(TriggerZone).GetMethod(nameof(TriggerZone.method_1), BindingFlags.Public \| BindingFlags.Instance)` | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:26` | `TriggerZoneBotPoliticPatch` | atributo | `[PatchTranspiler]` | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:29` | `TriggerZoneBotPoliticPatch` | alvo | `AccessTools.PropertyGetter(typeof(Player), nameof(Player.IsAI))` | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:30` | `TriggerZoneBotPoliticPatch` | alvo | `AccessTools.Method(typeof(TriggerZoneBotPoliticPatch), nameof(ShouldIgnorePlayer))` | Q06 §doc |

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
| `Client/Components/LightkeeperIslandMonitor.cs:19` | `LightkeeperIslandMonitor` | propriedade | `LightkeeperTraderZoneColliderHandler` | public static | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:21` | `LightkeeperIslandMonitor` | campo | `locationData` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:22` | `LightkeeperIslandMonitor` | campo | `playersOnIsland` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:23` | `LightkeeperIslandMonitor` | campo | `botsWithQuestsOnIsland` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:24` | `LightkeeperIslandMonitor` | campo | `originalAllies` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:25` | `LightkeeperIslandMonitor` | campo | `originalEnemies` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:27` | `LightkeeperIslandMonitor` | propriedade | `PlayersOnLightkeeperIsland` | public | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:28` | `LightkeeperIslandMonitor` | propriedade | `BotsWithQuestsOnLightkeeperIsland` | public | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:30` | `LightkeeperIslandMonitor` | método | `Awake` | protected | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:50` | `LightkeeperIslandMonitor` | método | `OnDestroy` | protected | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:55` | `LightkeeperIslandMonitor` | método | `Update` | protected | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:68` | `LightkeeperIslandMonitor` | método | `playerAllowStatusChanged` | private static | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:95` | `LightkeeperIslandMonitor` | método | `ShouldPlayerBeFriendlyWithZryachiyAndFollowers` | public | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:101` | `LightkeeperIslandMonitor` | método | `ShouldGroupBeFriendlyWithZryachiyAndFollowers` | public | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:106` | `LightkeeperIslandMonitor` | método | `IsPointOnLightkeeperIsland` | public | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:117` | `LightkeeperIslandMonitor` | método | `IsPlayerOnLightkeeperIsland` | public | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:143` | `LightkeeperIslandMonitor` | método | `IsBotObjectiveOnLightkeeperIsland` | public | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:170` | `LightkeeperIslandMonitor` | método | `formAlliancesWithZryachiyAndFollowers` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:179` | `LightkeeperIslandMonitor` | método | `toggleHostility` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:206` | `LightkeeperIslandMonitor` | método | `setTemporaryAlliances` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:229` | `LightkeeperIslandMonitor` | método | `canSetAlliance` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:246` | `LightkeeperIslandMonitor` | método | `revertAlliances` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:290` | `LightkeeperIslandMonitor` | método | `setOriginalAllies` | private | Q06 §doc |
| `Client/Components/LightkeeperIslandMonitor.cs:310` | `LightkeeperIslandMonitor` | método | `setOriginalEnemies` | private | Q06 §doc |
| `Client/Components/LocationData.cs:25` | `LocationData` | campo | `BOT_EVENT_ID_ALARM_ON` | public const | Q06 §doc |
| `Client/Components/LocationData.cs:26` | `LocationData` | campo | `BOT_EVENT_ID_ALARM_OFF` | public const | Q06 §doc |
| `Client/Components/LocationData.cs:28` | `LocationData` | propriedade | `MaxTotalBots` | public | Q06 §doc |
| `Client/Components/LocationData.cs:29` | `LocationData` | propriedade | `MaxDistanceBetweenSpawnPoints` | public | Q06 §doc |
| `Client/Components/LocationData.cs:30` | `LocationData` | propriedade | `CurrentLocation` | public | Q06 §doc |
| `Client/Components/LocationData.cs:31` | `LocationData` | propriedade | `CurrentRaidSettings` | public | Q06 §doc |
| `Client/Components/LocationData.cs:32` | `LocationData` | propriedade | `AlarmState` | public | Q06 §doc |
| `Client/Components/LocationData.cs:34` | `LocationData` | campo | `awakeTime` | private readonly | Q06 §doc |
| `Client/Components/LocationData.cs:35` | `LocationData` | campo | `lightkeeperIslandMonitor` | private | Q06 §doc |
| `Client/Components/LocationData.cs:36` | `LocationData` | campo | `nearestNavMeshPoint` | private | Q06 §doc |
| `Client/Components/LocationData.cs:37` | `LocationData` | campo | `alarmTriggerZones` | private | Q06 §doc |
| `Client/Components/LocationData.cs:38` | `LocationData` | campo | `triggerZonesForGameObjects` | private | Q06 §doc |
| `Client/Components/LocationData.cs:39` | `LocationData` | campo | `handlerTriggerStatesForGameObjects` | private | Q06 §doc |
| `Client/Components/LocationData.cs:40` | `LocationData` | campo | `navMeshObstaclesControlledBySwitches` | private | Q06 §doc |
| `Client/Components/LocationData.cs:41` | `LocationData` | campo | `IdsForSwitches` | private | Q06 §doc |
| `Client/Components/LocationData.cs:42` | `LocationData` | campo | `IDsForWorldInteractiveObjects` | private | Q06 §doc |
| `Client/Components/LocationData.cs:43` | `LocationData` | campo | `areLockedDoorsUnlocked` | private | Q06 §doc |
| `Client/Components/LocationData.cs:44` | `LocationData` | campo | `doorInteractionPositions` | private | Q06 §doc |
| `Client/Components/LocationData.cs:45` | `LocationData` | campo | `noPowerTipsForDoors` | private | Q06 §doc |
| `Client/Components/LocationData.cs:46` | `LocationData` | campo | `maxExfilPointDistance` | private | Q06 §doc |
| `Client/Components/LocationData.cs:48` | `LocationData` | método | `IsTriggerZoneForAlarm` | public | Q06 §doc |
| `Client/Components/LocationData.cs:50` | `LocationData` | método | `CreateNavMeshObstacleOutlinePathName` | private | Q06 §doc |
| `Client/Components/LocationData.cs:52` | `LocationData` | método | `Awake` | protected | Q06 §doc |
| `Client/Components/LocationData.cs:97` | `LocationData` | método | `OnDestroy` | protected | Q06 §doc |
| `Client/Components/LocationData.cs:102` | `LocationData` | método | `Update` | protected | Q06 §doc |
| `Client/Components/LocationData.cs:107` | `LocationData` | método | `HandleBotEvent` | private | Q06 §doc |
| `Client/Components/LocationData.cs:128` | `LocationData` | método | `OutlinePartisanZones` | private | Q06 §doc |
| `Client/Components/LocationData.cs:153` | `LocationData` | método | `UpdateMaxTotalBots` | public | Q06 §doc |
| `Client/Components/LocationData.cs:165` | `LocationData` | método | `IsPointOnLightkeeperIsland` | public | Q06 §doc |
| `Client/Components/LocationData.cs:180` | `LocationData` | método | `FindAllInteractiveObjects` | public | Q06 §doc |
| `Client/Components/LocationData.cs:193` | `LocationData` | método | `FindAllAlarms` | private | Q06 §doc |
| `Client/Components/LocationData.cs:212` | `LocationData` | método | `FindAllHandlerTriggerStates` | private | Q06 §doc |
| `Client/Components/LocationData.cs:223` | `LocationData` | método | `FindAllTraps` | private | Q06 §doc |
| `Client/Components/LocationData.cs:248` | `LocationData` | método | `AddLinkedTriggerZone` | private | Q06 §doc |
| `Client/Components/LocationData.cs:259` | `LocationData` | método | `GetAllLinkedTriggerZones` | private | Q06 §doc |
| `Client/Components/LocationData.cs:270` | `LocationData` | método | `TryAddNavMeshObstacleToIntoxicationTrap` | private | Q06 §doc |
| `Client/Components/LocationData.cs:291` | `LocationData` | método | `FindAllSwitches` | private | Q06 §doc |
| `Client/Components/LocationData.cs:311` | `LocationData` | método | `FindTrapsForSwitch` | private | Q06 §doc |
| `Client/Components/LocationData.cs:342` | `LocationData` | método | `AddNavMeshObstacleForSwitch` | private | Q06 §doc |
| `Client/Components/LocationData.cs:373` | `LocationData` | método | `ToggleNavMeshObstacle` | private | Q06 §doc |
| `Client/Components/LocationData.cs:397` | `LocationData` | método | `GetTriggerIdsForSwitch` | private | Q06 §doc |
| `Client/Components/LocationData.cs:411` | `LocationData` | método | `GetControlledTriggerIdsForSwitch` | private | Q06 §doc |
| `Client/Components/LocationData.cs:448` | `LocationData` | método | `reportSwitchChange` | private | Q06 §doc |
| `Client/Components/LocationData.cs:462` | `LocationData` | método | `DisableAllNavMeshObstaclesForSwitch` | private | Q06 §doc |
| `Client/Components/LocationData.cs:475` | `LocationData` | método | `FindSwitch` | public | Q06 §doc |
| `Client/Components/LocationData.cs:485` | `LocationData` | método | `FindAllLockedDoors` | private | Q06 §doc |
| `Client/Components/LocationData.cs:546` | `LocationData` | método | `doorHasNoPowerTip` | private | Q06 §doc |
| `Client/Components/LocationData.cs:593` | `LocationData` | método | `FindWorldInteractiveObjectsByID` | public | Q06 §doc |
| `Client/Components/LocationData.cs:603` | `LocationData` | método | `FindAllWorldInteractiveObjectsNearPosition` | public | Q06 §doc |
| `Client/Components/LocationData.cs:610` | `LocationData` | método | `FindAllWorldInteractiveObjectsNearPosition` | public | Q06 §doc |
| `Client/Components/LocationData.cs:618` | `LocationData` | método | `FindAllDoorsNearPosition` | public | Q06 §doc |
| `Client/Components/LocationData.cs:626` | `LocationData` | método | `FindLockedDoorsNearPosition` | public | Q06 §doc |
| `Client/Components/LocationData.cs:670` | `LocationData` | método | `ReportUnlockedDoor` | public | Q06 §doc |
| `Client/Components/LocationData.cs:678` | `LocationData` | método | `GetAllValidSpawnPointParams` | public | Q06 §doc |
| `Client/Components/LocationData.cs:717` | `LocationData` | método | `isOutsideNearTransitOnFactory` | private static | Q06 §doc |
| `Client/Components/LocationData.cs:722` | `LocationData` | método | `isInsideBrokenSiloOnFactory` | private static | Q06 §doc |
| `Client/Components/LocationData.cs:728` | `LocationData` | método | `TryGetObjectNearPosition` | public | Q06 §doc |
| `Client/Components/LocationData.cs:777` | `LocationData` | método | `GetMainPlayerPosition` | public static | Q06 §doc |
| `Client/Components/LocationData.cs:793` | `LocationData` | método | `GetMainPlayerSpawnPoint` | public | Q06 §doc |
| `Client/Components/LocationData.cs:804` | `LocationData` | método | `FindNearestNavMeshPosition` | public | Q06 §doc |
| `Client/Components/LocationData.cs:823` | `LocationData` | método | `AreAnyPositionsCloseToOtherPlayers` | public | Q06 §doc |
| `Client/Components/LocationData.cs:837` | `LocationData` | método | `IsPositionCloseToOtherPlayers` | public | Q06 §doc |
| `Client/Components/LocationData.cs:866` | `LocationData` | método | `TryGetFurthestSpawnPointFromAllPlayers` | public | Q06 §doc |
| `Client/Components/LocationData.cs:871` | `LocationData` | método | `TryGetFurthestSpawnPointFromAllPlayers` | public | Q06 §doc |
| `Client/Components/LocationData.cs:876` | `LocationData` | método | `TryGetFurthestSpawnPointFromPlayers` | public | Q06 §doc |
| `Client/Components/LocationData.cs:881` | `LocationData` | método | `TryGetFurthestSpawnPointFromPlayers` | public | Q06 §doc |
| `Client/Components/LocationData.cs:887` | `LocationData` | método | `TryGetFurthestSpawnPointFromPositions` | public | Q06 §doc |
| `Client/Components/LocationData.cs:892` | `LocationData` | método | `TryGetFurthestSpawnPointFromPositions` | public | Q06 §doc |
| `Client/Components/LocationData.cs:938` | `LocationData` | método | `GetFurthestSpawnPointFromPositions` | public | Q06 §doc |
| `Client/Components/LocationData.cs:978` | `LocationData` | método | `GetFurthestSpawnPointFromReferenceSpawnPoints` | public | Q06 §doc |
| `Client/Components/LocationData.cs:983` | `LocationData` | método | `GetNearestSpawnPoints` | public | Q06 §doc |
| `Client/Components/LocationData.cs:988` | `LocationData` | método | `GetNearestSpawnPoints` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1018` | `LocationData` | método | `GetNearbySpawnPoints` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1023` | `LocationData` | método | `GetNearbySpawnPoints` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1028` | `LocationData` | método | `GetNearestSpawnPoint` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1066` | `LocationData` | método | `GetNearestSpawnPoint` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1071` | `LocationData` | método | `GetNearestSpawnPoint` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1076` | `LocationData` | método | `GetDoorInteractionPosition` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1161` | `LocationData` | método | `FindFirstAccessibleDoor` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1208` | `LocationData` | método | `GetMaxDistanceBetweenExfils` | public | Q06 §doc |
| `Client/Components/LocationData.cs:1232` | `LocationData` | método | `calculateMaxDistanceBetweenSpawnPoints` | private | Q06 §doc |
| `Client/Components/LocationData.cs:1250` | `LocationData` | método | `handleCustomQuestKeypress` | private | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:33` | `ItemHelpers` | método | `GetInventoryController` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:41` | `ItemHelpers` | método | `ToWeaponClasses` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:46` | `ItemHelpers` | método | `HasAnyRequiredWeapon` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:59` | `ItemHelpers` | método | `HasAnyAllowedWeapon` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:72` | `ItemHelpers` | método | `GetEquippedWeaponClasses` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:77` | `ItemHelpers` | método | `GetEquippedWeaponClassNames` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:82` | `ItemHelpers` | método | `GetMaxWeaponSightingRange` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:87` | `ItemHelpers` | método | `GetEquippedWeapons` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:103` | `ItemHelpers` | método | `HearingMultiplier` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:134` | `ItemHelpers` | método | `CreateFakeStash` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:144` | `ItemHelpers` | método | `TryAddToFakeStash` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:157` | `ItemHelpers` | método | `TryAddToFakeStash` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:164` | `ItemHelpers` | método | `TryTransferItem` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:222` | `ItemHelpers` | método | `FindLocationForItem` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:248` | `ItemHelpers` | método | `IsBundleLoaded` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:269` | `ItemHelpers` | método | `LoadBundle` | public static | Q06 §doc |
| `Client/Helpers/ItemHelpers.cs:294` | `ItemHelpers` | método | `FindKeyComponent` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:13` | `RaidHelpers` | propriedade | `ForcePScavs` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:15` | `RaidHelpers` | propriedade | `IsScavRun` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:16` | `RaidHelpers` | propriedade | `OriginalEscapeTimeSeconds` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:17` | `RaidHelpers` | propriedade | `InitialRaidTimeFraction` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:18` | `RaidHelpers` | propriedade | `MinimumSurvivalTime` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:20` | `RaidHelpers` | método | `IsHostRaid` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:22` | `RaidHelpers` | método | `HasRaidStarted` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:23` | `RaidHelpers` | método | `GetRemainingRaidTimeSeconds` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:24` | `RaidHelpers` | método | `GetRaidTimeRemainingFraction` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:25` | `RaidHelpers` | método | `GetRaidElapsedSeconds` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:26` | `RaidHelpers` | método | `GetSecondsSinceSpawning` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:28` | `RaidHelpers` | método | `IsBeginningOfRaid` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:29` | `RaidHelpers` | método | `MinimumSurvivalTimeExceeded` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:30` | `RaidHelpers` | método | `HumanPlayersRecentlySpawned` | public static | Q06 §doc |
| `Client/Helpers/RaidHelpers.cs:32` | `RaidHelpers` | método | `ShouldSpawnPScavByChance` | public static | Q06 §doc |
| `Client/Patches/AirdropLandPatch.cs:18` | `AirdropLandPatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/AirdropLandPatch.cs:25` | `AirdropLandPatch` | método | `PatchPostfix` | protected static | Q06 §doc |
| `Client/Patches/AirdropLandPatch.cs:40` | `AirdropLandPatch` | método | `AddNavMeshObstacle` | private static | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:19` | `LastUpdateInfo` | campo | `Time` | public | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:20` | `LastUpdateInfo` | campo | `State` | public | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:22` | `LastUpdateInfo` | construtor | `LastUpdateInfo` |  | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:29` | `CanDeactivateMinePatch` | campo | `UPDATE_DELAY` | private const | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:31` | `CanDeactivateMinePatch` | campo | `lastUpdateInfoForBotOwners` | private static | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:33` | `CanDeactivateMinePatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:39` | `CanDeactivateMinePatch` | método | `PatchPostfix` | protected static | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:61` | `CanDeactivateMinePatch` | método | `CanUpdate` | private static | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:73` | `CanDeactivateMinePatch` | método | `GetLastValue` | private static | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:84` | `CanDeactivateMinePatch` | método | `HasCompletePath` | private static | Q06 §doc |
| `Client/Patches/CanDeactivateMinePatch.cs:90` | `CanDeactivateMinePatch` | método | `UpdateLastValue` | private static | Q06 §doc |
| `Client/Patches/CheckLookEnemyPatch.cs:15` | `CheckLookEnemyPatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/CheckLookEnemyPatch.cs:21` | `CheckLookEnemyPatch` | método | `PatchPrefix` | protected static | Q06 §doc |
| `Client/Patches/DisableLocalAvoidancePatch.cs:17` | `DisableLocalAvoidancePatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/DisableLocalAvoidancePatch.cs:24` | `DisableLocalAvoidancePatch` | método | `PatchPrefix` | protected static | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:16` | `LighthouseTraderZoneAwakePatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZoneAwakePatch.cs:22` | `LighthouseTraderZoneAwakePatch` | método | `PatchPostfix` | protected static | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:18` | `LighthouseTraderZonePlayerAttackPatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/Lighthouse/LighthouseTraderZonePlayerAttackPatch.cs:30` | `LighthouseTraderZonePlayerAttackPatch` | método | `PatchPostfix` | protected static | Q06 §doc |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:19` | `MineDirectionalShouldExplodePatch` | campo | `lighthouseMinesGameObjectName` | private static readonly | Q06 §doc |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:21` | `MineDirectionalShouldExplodePatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/Lighthouse/MineDirectionalShouldExplodePatch.cs:33` | `MineDirectionalShouldExplodePatch` | método | `PatchPrefix` | protected static | Q06 §doc |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:17` | `OnBeenKilledByAggressorPatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/OnBeenKilledByAggressorPatch.cs:23` | `OnBeenKilledByAggressorPatch` | método | `PatchPostfix` | protected static | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:21` | `TriggerZoneBotPoliticPatch` | método | `GetTargetMethod` | protected override | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:27` | `TriggerZoneBotPoliticPatch` | método | `PatchTranspiler` | protected static | Q06 §doc |
| `Client/Patches/TriggerZoneBotPoliticPatch.cs:55` | `TriggerZoneBotPoliticPatch` | método | `ShouldIgnorePlayer` | private static | Q06 §doc |
