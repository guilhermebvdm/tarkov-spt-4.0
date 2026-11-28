# Inventário — ABPS 2.0.19 — B01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/botplacementsystem-csharp-2.0.19`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **24** · Linhas: **3050**
- Tipos: **21**
- Ocorrências de patch (atributos + alvos): **33**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/Spawning/PMCSpawning.cs` | 448 | PmcGroupSpawne| B01 | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs` | 114 | BossSpawnTracking, CustomizedObject, RequestDat| B01 | B01 §doc |
| `Client/Utils/Utility.cs` | 161 | Utilit| B01 | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs` | 303 | PmcSpawnHookPatc| B01 | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs` | 211 | NonWavesSpawnSystemPatc| B01 | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs` | 203 | TryToSpawnInZonePatc| B01 | B01 §doc |
| `Client/Patches/IsPlayerEnemyPatch.cs` | 46 | IsPlayerEnemyPatc| B01 | B01 §doc |
| `Client/Patches/SetMaxBotCountPatch.cs` | 52 | SetMaxBotCountPatc| B01 | B01 §doc |
| `Client/Patches/AssaultGroupPatch.cs` | 24 | AssaultGroupPatc| B01 | B01 §doc |
| `Client/Patches/BotOwnerCreationPatch.cs` | 46 | BotOwnerCreationPatc| B01 | B01 §doc |
| `Client/Patches/PlayerOnDeadPatch.cs` | 60 | PlayerOnDeadPatc| B01 | B01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs` | 42 | BotsControllerInitPatc| B01 | B01 §doc |
| `Client/Patches/BossSpawnScenarioStopPatch.cs` | 23 | BossSpawnScenarioStopPatc| B01 | B01 §doc |
| `Client/Patches/BossSpawnScenarioSpawnProgressPatch.cs` | 71 | BossSpawnScenarioSpawnProgressPatc| B01 | B01 §doc |
| `Client/Patches/BossProgressiveRegressivePatch.cs` | 34 | BossProgressiveRegressivePatc| B01 | B01 §doc |
| `Client/Patches/MenuLoadPatch.cs` | 30 | MenuLoadPatc| B01 | B01 §doc |
| `Server/Controllers/PmcSpawns.cs` | 239 | | B01 | B01 §doc |
| `Server/Controllers/ScavSpawns.cs` | 171 | | B01 | B01 §doc |
| `Server/Controllers/BossSpawns.cs` | 228 | | B01 | B01 §doc |
| `Server/Controllers/MapSpawns.cs` | 225 | | B01 | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs` | 221 | | B01 | B01 §doc |
| `Server/Patches/AdjustWaves_Patch.cs` | 54 | AdjustWaves_Patc| B01 | B01 §doc |
| `Server/Patches/AdjustPmcSpawns_Patch.cs` | 24 | AdjustPmcSpawns_Patc| B01 | B01 §doc |
| `Server/Patches/ReplaceBotHostility_Patch.cs` | 20 | ReplaceBotHostility_Patc| B01 | B01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/Spawning/PMCSpawning.cs:15` | class | `PmcGroupSpawner` | public | MonoBehaviour | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:11` | class | `BossSpawnTracking` | public |  | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:103` | class | `CustomizedObject` | public |  | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:109` | struct | `RequestData` | private |  | B01 §doc |
| `Client/Utils/Utility.cs:13` | class | `Utility` | internal |  | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:15` | class | `PmcSpawnHookPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:14` | class | `NonWavesSpawnSystemPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:14` | class | `TryToSpawnInZonePatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/IsPlayerEnemyPatch.cs:9` | class | `IsPlayerEnemyPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/SetMaxBotCountPatch.cs:9` | class | `SetMaxBotCountPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/AssaultGroupPatch.cs:8` | class | `AssaultGroupPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/BotOwnerCreationPatch.cs:9` | class | `BotOwnerCreationPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/PlayerOnDeadPatch.cs:9` | class | `PlayerOnDeadPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:10` | class | `BotsControllerInitPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/BossSpawnScenarioStopPatch.cs:9` | class | `BossSpawnScenarioStopPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/BossSpawnScenarioSpawnProgressPatch.cs:10` | class | `BossSpawnScenarioSpawnProgressPatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/BossProgressiveRegressivePatch.cs:11` | class | `BossProgressiveRegressivePatch` | internal | ModulePatch | B01 §doc |
| `Client/Patches/MenuLoadPatch.cs:13` | class | `MenuLoadPatch` | public | ModulePatch | B01 §doc |
| `Server/Patches/AdjustWaves_Patch.cs:17` | class | `AdjustWaves_Patch` | public | AbstractPatch | B01 §doc |
| `Server/Patches/AdjustPmcSpawns_Patch.cs:12` | class | `AdjustPmcSpawns_Patch` | public | AbstractPatch | B01 §doc |
| `Server/Patches/ReplaceBotHostility_Patch.cs:8` | class | `ReplaceBotHostility_Patch` | public | AbstractPatch | B01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Patches/PmcSpawnHookPatch.cs:19` | `PmcSpawnHookPatch` | alvo | `AccessTools.Method(typeof(BossSpawnerClass), nameof(BossSpawnerClass.method_2))` | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:22` | `PmcSpawnHookPatch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:20` | `NonWavesSpawnSystemPatch` | alvo | `AccessTools.Method(typeof(NonWavesSpawnScenario), nameof(NonWavesSpawnScenario.Update))` | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:23` | `NonWavesSpawnSystemPatch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:18` | `TryToSpawnInZonePatch` | alvo | `AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.TryToSpawnInZoneAndDelay))` | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:21` | `TryToSpawnInZonePatch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Client/Patches/IsPlayerEnemyPatch.cs:13` | `IsPlayerEnemyPatch` | alvo | `AccessTools.Method(typeof(BotsGroup), nameof(BotsGroup.IsPlayerEnemy))` | B01 §doc |
| `Client/Patches/IsPlayerEnemyPatch.cs:16` | `IsPlayerEnemyPatch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Client/Patches/SetMaxBotCountPatch.cs:13` | `SetMaxBotCountPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.SetSettings))` | B01 §doc |
| `Client/Patches/SetMaxBotCountPatch.cs:16` | `SetMaxBotCountPatch` | atributo | `[PatchPostfix]` | B01 §doc |
| `Client/Patches/AssaultGroupPatch.cs:12` | `AssaultGroupPatch` | alvo | `AccessTools.Method(typeof(ProfileInfoSettingsClass), nameof(ProfileInfoSettingsClass.TryChangeRoleToAssaultGroup))` | B01 §doc |
| `Client/Patches/AssaultGroupPatch.cs:15` | `AssaultGroupPatch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Client/Patches/BotOwnerCreationPatch.cs:13` | `BotOwnerCreationPatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Create))` | B01 §doc |
| `Client/Patches/BotOwnerCreationPatch.cs:16` | `BotOwnerCreationPatch` | atributo | `[PatchPostfix]` | B01 §doc |
| `Client/Patches/PlayerOnDeadPatch.cs:13` | `PlayerOnDeadPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.OnDead))` | B01 §doc |
| `Client/Patches/PlayerOnDeadPatch.cs:16` | `PlayerOnDeadPatch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:14` | `BotsControllerInitPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | B01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:17` | `BotsControllerInitPatch` | atributo | `[PatchPostfix]` | B01 §doc |
| `Client/Patches/BossSpawnScenarioStopPatch.cs:13` | `BossSpawnScenarioStopPatch` | alvo | `AccessTools.Method(typeof(BossSpawnScenario), nameof(BossSpawnScenario.Stop))` | B01 §doc |
| `Client/Patches/BossSpawnScenarioStopPatch.cs:16` | `BossSpawnScenarioStopPatch` | atributo | `[PatchPostfix]` | B01 §doc |
| `Client/Patches/BossSpawnScenarioSpawnProgressPatch.cs:14` | `BossSpawnScenarioSpawnProgressPatch` | alvo | `AccessTools.Method(typeof(BossSpawnScenario), nameof(BossSpawnScenario.smethod_0))` | B01 §doc |
| `Client/Patches/BossSpawnScenarioSpawnProgressPatch.cs:17` | `BossSpawnScenarioSpawnProgressPatch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Client/Patches/BossProgressiveRegressivePatch.cs:15` | `BossProgressiveRegressivePatch` | alvo | `AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.method_10))` | B01 §doc |
| `Client/Patches/BossProgressiveRegressivePatch.cs:18` | `BossProgressiveRegressivePatch` | atributo | `[PatchPostfix]` | B01 §doc |
| `Client/Patches/MenuLoadPatch.cs:20` | `MenuLoadPatch` | alvo | `.GetMethod("RequestBuilds") != null)` | B01 §doc |
| `Client/Patches/MenuLoadPatch.cs:21` | `MenuLoadPatch` | alvo | `AccessTools.Method(type, "RequestBuilds")` | B01 §doc |
| `Client/Patches/MenuLoadPatch.cs:24` | `MenuLoadPatch` | atributo | `[PatchPostfix]` | B01 §doc |
| `Server/Patches/AdjustWaves_Patch.cs:21` | `AdjustWaves_Patch` | alvo | `AccessTools.Method(typeof(RaidTimeAdjustmentService),"AdjustWaves")` | B01 §doc |
| `Server/Patches/AdjustWaves_Patch.cs:24` | `AdjustWaves_Patch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Server/Patches/AdjustPmcSpawns_Patch.cs:16` | `AdjustPmcSpawns_Patch` | alvo | `AccessTools.Method(typeof(RaidTimeAdjustmentService),"AdjustPMCSpawns")` | B01 §doc |
| `Server/Patches/AdjustPmcSpawns_Patch.cs:19` | `AdjustPmcSpawns_Patch` | atributo | `[PatchPrefix]` | B01 §doc |
| `Server/Patches/ReplaceBotHostility_Patch.cs:12` | `ReplaceBotHostility_Patch` | alvo | `AccessTools.Method(typeof(SeasonalEventService),"ReplaceBotHostility")` | B01 §doc |
| `Server/Patches/ReplaceBotHostility_Patch.cs:15` | `ReplaceBotHostility_Patch` | atributo | `[PatchPrefix]` | B01 §doc |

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
| `Client/Spawning/PMCSpawning.cs:17` | `PmcGroupSpawner` | campo | `_bossSpawnerClass` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:18` | `PmcGroupSpawner` | campo | `_botSpawner` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:19` | `PmcGroupSpawner` | campo | `_iBotCreator` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:21` | `PmcGroupSpawner` | campo | `AllPmcGroups` | public static readonly | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:22` | `PmcGroupSpawner` | campo | `FollowerToLeader` | private static readonly | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:23` | `PmcGroupSpawner` | campo | `WavePmcGroupClassData` | private static readonly | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:25` | `PmcGroupSpawner` | campo | `Initialized` | public static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:27` | `PmcGroupSpawner` | método | `InitializePmcSpawner` | public static async | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:72` | `PmcGroupSpawner` | método | `StartSpawnPmcGroup` | public static async | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:121` | `PmcGroupSpawner` | método | `SpawnLeader` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:134` | `PmcGroupSpawner` | método | `SpawnFollowers` | private static async | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:149` | `PmcGroupSpawner` | método | `GenerateFollowerData` | private static async | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:185` | `PmcGroupSpawner` | método | `RegisterFollowers` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:200` | `PmcGroupSpawner` | método | `SpawnBotsInZoneOnPositions` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:205` | `PmcGroupSpawner` | método | `AddSpawnPointDataAndSpawn` | private static async | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:243` | `PmcGroupSpawner` | método | `TryToSpawnInZoneAndDelay` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:253` | `PmcGroupSpawner` | método | `TryToSpawnInZoneInner` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:347` | `PmcGroupSpawner` | método | `SpawnBot` | private static | B01 §doc |
| `Client/Spawning/PMCSpawning.cs:383` | `PmcGroupSpawner` | método | `GetGroupAndSetEnemies` | private static | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:13` | `BossSpawnTracking` | propriedade | `BossInfoOutOfRaid` | private static | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:14` | `BossSpawnTracking` | propriedade | `BossInfoForProfile` | public static | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:16` | `BossSpawnTracking` | campo | `TrackedBosses` | public static readonly | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:39` | `BossSpawnTracking` | método | `UpdateBossSpawnChance` | public static | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:59` | `BossSpawnTracking` | método | `EndRaidMergeData` | public static | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:65` | `BossSpawnTracking` | método | `SaveRaidEndInServer` | public static | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:84` | `BossSpawnTracking` | método | `LoadFromServer` | public static async | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:105` | `CustomizedObject` | campo | `SpawnedLastRaid` | public | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:106` | `CustomizedObject` | campo | `Chance` | public | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:111` | `RequestData` | campo | `ProfileId` | public | B01 §doc |
| `Client/Spawning/BossSpawnTracking.cs:112` | `RequestData` | campo | `Data` | public | B01 §doc |
| `Client/Utils/Utility.cs:15` | `Utility` | campo | `Initialized` | public static | B01 §doc |
| `Client/Utils/Utility.cs:18` | `Utility` | campo | `_allSpawnPoints` | private static | B01 §doc |
| `Client/Utils/Utility.cs:19` | `Utility` | campo | `PlayerSpawnPoints` | public static | B01 §doc |
| `Client/Utils/Utility.cs:20` | `Utility` | campo | `BackupPlayerSpawnPoints` | public static | B01 §doc |
| `Client/Utils/Utility.cs:21` | `Utility` | campo | `CombinedSpawnPoints` | public static | B01 §doc |
| `Client/Utils/Utility.cs:22` | `Utility` | campo | `_cachedZoneSpawnPoints` | private static | B01 §doc |
| `Client/Utils/Utility.cs:25` | `Utility` | campo | `CurrentMapZones` | public static | B01 §doc |
| `Client/Utils/Utility.cs:26` | `Utility` | campo | `CachedNonSnipeZones` | public static | B01 §doc |
| `Client/Utils/Utility.cs:29` | `Utility` | campo | `ReservedSpawnPositions` | public static readonly | B01 §doc |
| `Client/Utils/Utility.cs:30` | `Utility` | campo | `SpawnPointLock` | public static readonly | B01 §doc |
| `Client/Utils/Utility.cs:31` | `Utility` | campo | `CachedPmcs` | public static | B01 §doc |
| `Client/Utils/Utility.cs:32` | `Utility` | campo | `CachedAssaultBots` | public static | B01 §doc |
| `Client/Utils/Utility.cs:33` | `Utility` | campo | `CachedBosses` | public static | B01 §doc |
| `Client/Utils/Utility.cs:34` | `Utility` | campo | `CachedConnectedPlayers` | public static | B01 §doc |
| `Client/Utils/Utility.cs:35` | `Utility` | campo | `BotsSpawnedPerPlayer` | public static | B01 §doc |
| `Client/Utils/Utility.cs:37` | `Utility` | campo | `MapHotSpots` | public static readonly | B01 §doc |
| `Client/Utils/Utility.cs:46` | `Utility` | método | `GetPlayerProfile` | public static | B01 §doc |
| `Client/Utils/Utility.cs:60` | `Utility` | método | `InitializeSpawnPoints` | public static | B01 §doc |
| `Client/Utils/Utility.cs:119` | `Utility` | método | `GetZoneSpawnPoints` | public static | B01 §doc |
| `Client/Utils/Utility.cs:124` | `Utility` | método | `GetNewValidBotZone` | public static | B01 §doc |
| `Client/Utils/Utility.cs:130` | `Utility` | método | `IsPlayerHeadless` | public static | B01 §doc |
| `Client/Utils/Utility.cs:135` | `Utility` | método | `IsPlayerHeadless` | public static | B01 §doc |
| `Client/Utils/Utility.cs:140` | `Utility` | método | `WaitForHumanPlayer` | public static async | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:17` | `PmcSpawnHookPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:23` | `PmcSpawnHookPatch` | método | `PatchPrefix` | private static | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:115` | `PmcSpawnHookPatch` | método | `GetValidSpawnPoints` | private static | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:137` | `PmcSpawnHookPatch` | método | `GetPlayerSpawnPoints` | private static | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:184` | `PmcSpawnHookPatch` | método | `GetAnySpawnPoints` | private static | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:224` | `PmcSpawnHookPatch` | método | `IsValid` | private static | B01 §doc |
| `Client/Patches/PmcSpawnHookPatch.cs:276` | `PmcSpawnHookPatch` | método | `GetDistanceForMap` | private static | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:16` | `NonWavesSpawnSystemPatch` | campo | `_nextDespawnCheckTime` | private static | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:18` | `NonWavesSpawnSystemPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:24` | `NonWavesSpawnSystemPatch` | método | `PatchPrefix` | private static | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:127` | `NonWavesSpawnSystemPatch` | método | `DespawnFurthestBots` | private static | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:149` | `NonWavesSpawnSystemPatch` | método | `GetPlayerCountAndCenter` | private static | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:168` | `NonWavesSpawnSystemPatch` | método | `AttemptToDespawnBot` | private static | B01 §doc |
| `Client/Patches/NonWavesSpawnSystemPatch.cs:188` | `NonWavesSpawnSystemPatch` | método | `GetValidBotZone` | private static | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:16` | `TryToSpawnInZonePatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:22` | `TryToSpawnInZonePatch` | método | `PatchPrefix` | private static | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:94` | `TryToSpawnInZonePatch` | método | `GetValidSpawnPoints` | private static | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:118` | `TryToSpawnInZonePatch` | método | `IsValid` | private static | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:159` | `TryToSpawnInZonePatch` | método | `GetDistanceForMap` | private static | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:187` | `TryToSpawnInZonePatch` | método | `DoesMapHaveHotzones` | private static | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:191` | `TryToSpawnInZonePatch` | método | `IsZoneHotzone` | private static | B01 §doc |
| `Client/Patches/TryToSpawnInZonePatch.cs:195` | `TryToSpawnInZonePatch` | método | `GetNewSpawnPoints` | private static | B01 §doc |
| `Client/Patches/IsPlayerEnemyPatch.cs:11` | `IsPlayerEnemyPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/IsPlayerEnemyPatch.cs:17` | `IsPlayerEnemyPatch` | método | `PatchPrefix` | private static | B01 §doc |
| `Client/Patches/SetMaxBotCountPatch.cs:11` | `SetMaxBotCountPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/SetMaxBotCountPatch.cs:17` | `SetMaxBotCountPatch` | método | `PatchPostfix` | private static | B01 §doc |
| `Client/Patches/AssaultGroupPatch.cs:10` | `AssaultGroupPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/AssaultGroupPatch.cs:16` | `AssaultGroupPatch` | método | `PatchPrefix` | private static | B01 §doc |
| `Client/Patches/BotOwnerCreationPatch.cs:11` | `BotOwnerCreationPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/BotOwnerCreationPatch.cs:17` | `BotOwnerCreationPatch` | método | `PatchPostfix` | private static | B01 §doc |
| `Client/Patches/PlayerOnDeadPatch.cs:11` | `PlayerOnDeadPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/PlayerOnDeadPatch.cs:17` | `PlayerOnDeadPatch` | método | `PatchPrefix` | private static | B01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:12` | `BotsControllerInitPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:18` | `BotsControllerInitPatch` | método | `PatchPostfix` | private static | B01 §doc |
| `Client/Patches/BossSpawnScenarioStopPatch.cs:11` | `BossSpawnScenarioStopPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/BossSpawnScenarioStopPatch.cs:17` | `BossSpawnScenarioStopPatch` | método | `PatchPostfix` | private static | B01 §doc |
| `Client/Patches/BossSpawnScenarioSpawnProgressPatch.cs:12` | `BossSpawnScenarioSpawnProgressPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/BossSpawnScenarioSpawnProgressPatch.cs:18` | `BossSpawnScenarioSpawnProgressPatch` | método | `PatchPrefix` | private static | B01 §doc |
| `Client/Patches/BossProgressiveRegressivePatch.cs:13` | `BossProgressiveRegressivePatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/BossProgressiveRegressivePatch.cs:19` | `BossProgressiveRegressivePatch` | método | `PatchPostfix` | private static | B01 §doc |
| `Client/Patches/MenuLoadPatch.cs:15` | `MenuLoadPatch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Client/Patches/MenuLoadPatch.cs:25` | `MenuLoadPatch` | método | `Postfix` | public static async | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:12` | `None` | método | `PmcSpawns` | public | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:18` | `None` | método | `GetCustomMapData` | public | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:23` | `None` | método | `GetConfigValueForLocation` | private | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:43` | `None` | método | `GeneratePmcWaves` | private | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:109` | `None` | método | `FormatRemainingTime` | static | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:117` | `None` | método | `GenerateStartingPmcWaves` | private | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:164` | `None` | método | `GetDefaultValuesForBoss` | private | B01 §doc |
| `Server/Controllers/PmcSpawns.cs:178` | `None` | método | `GenerateScavRaidRemainingPmcs` | public | B01 §doc |
| `Server/Controllers/ScavSpawns.cs:13` | `None` | método | `ScavSpawns` | public | B01 §doc |
| `Server/Controllers/ScavSpawns.cs:19` | `None` | método | `GetCustomMapData` | public | B01 §doc |
| `Server/Controllers/ScavSpawns.cs:24` | `None` | método | `GetConfigValueForLocation` | private | B01 §doc |
| `Server/Controllers/ScavSpawns.cs:44` | `None` | método | `GetLateStartMapData` | public | B01 §doc |
| `Server/Controllers/ScavSpawns.cs:79` | `None` | método | `GenerateStartingScavs` | private | B01 §doc |
| `Server/Controllers/ScavSpawns.cs:139` | `None` | método | `GetMarksmanSpawnZones` | private | B01 §doc |
| `Server/Controllers/ScavSpawns.cs:153` | `None` | método | `GetNonMarksmanSpawnZones` | private | B01 §doc |
| `Server/Controllers/BossSpawns.cs:15` | `None` | método | `BossSpawns` | public | B01 §doc |
| `Server/Controllers/BossSpawns.cs:22` | `None` | campo | `_botConfig` | private readonly | B01 §doc |
| `Server/Controllers/BossSpawns.cs:24` | `None` | método | `GetCustomMapData` | public | B01 §doc |
| `Server/Controllers/BossSpawns.cs:29` | `None` | método | `GetConfigValueForLocation` | private | B01 §doc |
| `Server/Controllers/BossSpawns.cs:101` | `None` | método | `IsWeeklyBoss` | private | B01 §doc |
| `Server/Controllers/BossSpawns.cs:114` | `None` | método | `GenerateBossWaves` | private | B01 §doc |
| `Server/Controllers/BossSpawns.cs:176` | `None` | método | `GetDefaultValuesForBoss` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:13` | `None` | método | `MapSpawns` | public | B01 §doc |
| `Server/Controllers/MapSpawns.cs:24` | `None` | campo | `_validMaps` | private readonly | B01 §doc |
| `Server/Controllers/MapSpawns.cs:41` | `None` | campo | `_botMapCache` | private readonly | B01 §doc |
| `Server/Controllers/MapSpawns.cs:42` | `None` | campo | `_scavMapCache` | private readonly | B01 §doc |
| `Server/Controllers/MapSpawns.cs:43` | `None` | campo | `_locationData` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:45` | `None` | método | `OnLoad` | public | B01 §doc |
| `Server/Controllers/MapSpawns.cs:55` | `None` | método | `ConfigureInitialData` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:92` | `None` | método | `BuildInitialCache` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:100` | `None` | método | `BuildBossWaves` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:121` | `None` | método | `BuildPmcWaves` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:143` | `None` | método | `BuildStartingScavs` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:164` | `None` | método | `ReplaceOriginalLocations` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:174` | `None` | método | `RebuildMap` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:187` | `None` | método | `BuildBossWavesForMap` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:197` | `None` | método | `BuildPmcWavesForMap` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:207` | `None` | método | `BuildStartingScavsForMap` | private | B01 §doc |
| `Server/Controllers/MapSpawns.cs:219` | `None` | método | `ReplaceOriginalLocationForMap` | private | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:11` | `None` | método | `VanillaAdjustments` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:16` | `None` | campo | `_locationConfig` | private readonly | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:17` | `None` | campo | `_pmcConfig` | private readonly | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:18` | `None` | campo | `_botConfig` | private readonly | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:20` | `None` | método | `DisableVanillaSettings` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:29` | `None` | método | `DisableNewSpawnSystem` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:37` | `None` | método | `DisableOldSpawnSystem` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:48` | `None` | método | `EnableAllSpawnSystems` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:63` | `None` | método | `DisableAllSpawnSystems` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:71` | `None` | método | `AdjustNewWaveSettings` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:125` | `None` | método | `RemoveExistingWaves` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:130` | `None` | método | `CheckAndAddScavBrainTypes` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:143` | `None` | método | `FixPMCHostility` | public | B01 §doc |
| `Server/Controllers/VanillaAdjustments.cs:216` | `None` | método | `RemoveCustomPMCWaves` | public | B01 §doc |
| `Server/Patches/AdjustWaves_Patch.cs:19` | `AdjustWaves_Patch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Server/Patches/AdjustWaves_Patch.cs:25` | `AdjustWaves_Patch` | método | `Prefix` | public static | B01 §doc |
| `Server/Patches/AdjustPmcSpawns_Patch.cs:14` | `AdjustPmcSpawns_Patch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Server/Patches/AdjustPmcSpawns_Patch.cs:20` | `AdjustPmcSpawns_Patch` | método | `Prefix` | public static | B01 §doc |
| `Server/Patches/ReplaceBotHostility_Patch.cs:10` | `ReplaceBotHostility_Patch` | método | `GetTargetMethod` | protected override | B01 §doc |
| `Server/Patches/ReplaceBotHostility_Patch.cs:16` | `ReplaceBotHostility_Patch` | método | `Prefix` | public static | B01 §doc |
