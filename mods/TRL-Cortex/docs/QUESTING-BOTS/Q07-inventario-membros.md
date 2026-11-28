# Inventário — QuestingBots 0.11.0 — Q07

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **29** · Linhas: **2920**
- Tipos: **30**
- Ocorrências de patch (atributos + alvos): **42**
- Chamadas BigBrain: **1** · Entradas de configuração (`.Bind`): **3**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/Components/Spawning/BotGenerator.cs` | 787 | BotGenerator, ActivateBotMethodsWrappe| Q07 | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs` | 156 | PMCGenerato| Q07 | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs` | 218 | PScavGenerato| Q07 | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs` | 182 | BotSpawnInf| Q07 | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs` | 40 | PScavProfilePatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs` | 105 | ActivateBossesByWavePatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/AddEnemyPatch.cs` | 80 | AddEnemyPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs` | 40 | BotDiedPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs` | 35 | ExceptAIPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs` | 30 | GetListByZonePatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs` | 34 | TryToSpawnInZoneAndDelayPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs` | 126 | BotsGroupIsPlayerEnemyPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs` | 144 | GameStartPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs` | 29 | GetAllBossPlayersPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs` | 63 | HeadlessGameStartPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs` | 70 | InitBossSpawnLocationPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs` | 25 | BotsControllerStopPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs` | 76 | NonWavesSpawnScenarioCreatePatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs` | 69 | SpawnPointIsValidPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs` | 137 | TrySpawnFreeAndDelayPatch, ScavSpawnBlockReaso| Q07 | Q07 §doc |
| `Client/Patches/Spawning/SetNewBossPatch.cs` | 56 | SetNewBossPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs` | 64 | TimeHasComeScreenClassChangeStatusPatc| Q07 | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs` | 53 | TryLoadBotsProfilesOnStartPatc| Q07 | Q07 §doc |
| `Interop/Client-CustomBotGenExample/LoggingController.cs` | 28 | LoggingControlle| Q07 | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs` | 37 | ParalyzeActio| Q07 | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs` | 37 | ParalyzeLaye| Q07 | Q07 §doc |
| `Interop/Client-CustomBotGenExample/Properties/AssemblyInfo.cs` | 33 | | Q07 | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs` | 54 | QuestingBotsCustomBotGenExamplePlugi| Q07 | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs` | 112 | TestBotGenerato| Q07 | Q07 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/Components/Spawning/BotGenerator.cs:20` | class | `BotGenerator` | public abstract | MonoBehaviour | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:715` | class | `ActivateBotMethodsWrapper` | internal |  | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:15` | class | `PMCGenerator` | public | BotGenerator | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:15` | class | `PScavGenerator` | public | BotGenerator | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:16` | class | `BotSpawnInfo` | public |  | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs:13` | class | `PScavProfilePatch` | internal | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:15` | class | `ActivateBossesByWavePatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/AddEnemyPatch.cs:16` | class | `AddEnemyPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:13` | class | `BotDiedPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:15` | class | `ExceptAIPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:13` | class | `GetListByZonePatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:15` | class | `TryToSpawnInZoneAndDelayPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:18` | class | `BotsGroupIsPlayerEnemyPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:18` | class | `GameStartPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:12` | class | `GetAllBossPlayersPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:20` | class | `HeadlessGameStartPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:14` | class | `InitBossSpawnLocationPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:12` | class | `BotsControllerStopPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:15` | class | `NonWavesSpawnScenarioCreatePatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:17` | class | `SpawnPointIsValidPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:16` | class | `TrySpawnFreeAndDelayPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:20` | enum | `ScavSpawnBlockReason` | private |  | Q07 §doc |
| `Client/Patches/Spawning/SetNewBossPatch.cs:15` | class | `SetNewBossPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:11` | class | `TimeHasComeScreenClassChangeStatusPatch` | public | ModulePatch | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:15` | class | `TryLoadBotsProfilesOnStartPatch` | public | ModulePatch | Q07 §doc |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:9` | class | `LoggingController` | public static |  | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:11` | class | `ParalyzeAction` | public | CustomLogic | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:13` | class | `ParalyzeLayer` | public | CustomLayer | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:17` | class | `QuestingBotsCustomBotGenExamplePlugin` | public | BaseUnityPlugin | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:12` | class | `TestBotGenerator` | public | QuestingBots.Components.Spawning.BotGenerator | Q07 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Patches/PScavProfilePatch.cs:21` | `PScavProfilePatch` | alvo | `AccessTools.Field(targetType, "List_0")` | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs:25` | `PScavProfilePatch` | alvo | `.GetMethod("GetNewProfile", new Type[] { typeof(BotCreationDataClass), typeof(bool) })` | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs:28` | `PScavProfilePatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:19` | `ActivateBossesByWavePatch` | alvo | `typeof(BotsController).GetMethod(` | Q07 §doc |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:27` | `ActivateBossesByWavePatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/AddEnemyPatch.cs:20` | `AddEnemyPatch` | alvo | `typeof(BotsGroup).GetMethod(nameof(BotsGroup.AddEnemy), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/AddEnemyPatch.cs:23` | `AddEnemyPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:17` | `BotDiedPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.BotDied), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:20` | `BotDiedPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:24` | `ExceptAIPatch` | alvo | `.GetMethod(methodName, BindingFlags.Public \| BindingFlags.Static)` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:27` | `ExceptAIPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:17` | `GetListByZonePatch` | alvo | `typeof(BotsClass).GetMethod(nameof(BotsClass.GetListByZone), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:20` | `GetListByZonePatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:19` | `TryToSpawnInZoneAndDelayPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.TryToSpawnInZoneAndDelay), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:22` | `TryToSpawnInZoneAndDelayPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:22` | `BotsGroupIsPlayerEnemyPatch` | alvo | `typeof(BotsGroup).GetMethod(nameof(BotsGroup.IsPlayerEnemy), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:25` | `BotsGroupIsPlayerEnemyPatch` | atributo | `[PatchTranspiler]` | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:28` | `BotsGroupIsPlayerEnemyPatch` | alvo | `typeof(BotsGroup).GetMethod(nameof(BotsGroup.IsSuitable), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:29` | `BotsGroupIsPlayerEnemyPatch` | alvo | `typeof(BotsGroupIsPlayerEnemyPatch).GetMethod(nameof(ShouldAlwaysBeAllies), BindingFlags.NonPublic \| BindingFlags.Static)` | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:65` | `BotsGroupIsPlayerEnemyPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:87` | `BotsGroupIsPlayerEnemyPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:27` | `GameStartPatch` | alvo | `AccessTools.Field(typeof(LocalGame), "wavesSpawnScenario_0")` | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:29` | `GameStartPatch` | alvo | `typeof(BaseLocalGame<EftGamePlayerOwner>).GetMethod("vmethod_5", BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:32` | `GameStartPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:16` | `GetAllBossPlayersPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.GetAllBossPLayers), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:19` | `GetAllBossPlayersPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:27` | `HeadlessGameStartPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:27` | `InitBossSpawnLocationPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:16` | `BotsControllerStopPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.StopGettingInfo), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:19` | `BotsControllerStopPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:34` | `NonWavesSpawnScenarioCreatePatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:27` | `SpawnPointIsValidPatch` | alvo | `.GetMethod(` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:35` | `SpawnPointIsValidPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:36` | `TrySpawnFreeAndDelayPatch` | alvo | `AccessTools.Field(typeof(NonWavesSpawnScenario), "float_2")` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:38` | `TrySpawnFreeAndDelayPatch` | alvo | `typeof(BotSpawner).GetMethod(nameof(BotSpawner.TrySpawnFreeAndDelay), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:41` | `TrySpawnFreeAndDelayPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/SetNewBossPatch.cs:28` | `SetNewBossPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/SetNewBossPatch.cs:37` | `SetNewBossPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:21` | `TimeHasComeScreenClassChangeStatusPatch` | alvo | `.GetMethod(nameof(MatchmakerPlayerControllerClass.UpdateMatchingStatus), BindingFlags.Public \| BindingFlags.Instance)` | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:24` | `TimeHasComeScreenClassChangeStatusPatch` | atributo | `[PatchPostfix]` | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:38` | `TryLoadBotsProfilesOnStartPatch` | atributo | `[PatchPrefix]` | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:47` | `TryLoadBotsProfilesOnStartPatch` | atributo | `[PatchPostfix]` | Q07 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:51` | `QuestingBotsCustomBotGenExamplePlugin` | `BrainManager.AddCustomLayer(typeof(ParalyzeLayer), allBrains.ToStringList(), 999);` | Q07 §doc |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:39` | `QuestingBotsCustomBotGenExamplePlugin` | `Enabled = Config.Bind("Main", "Enabled", true, "Allow test bots to spawn");` | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:41` | `QuestingBotsCustomBotGenExamplePlugin` | `SpawnBotKey = Config.Bind("Main", "Key for Spawning Test Bots", new KeyboardShortcut(KeyCode.F5),` | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:44` | `QuestingBotsCustomBotGenExamplePlugin` | `MaxAliveBots = Config.Bind("Main", "Max Alive Test Bots", 1,` | Q07 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:15` | `[BepInDependency("com.danw.questingbots", "0.11.0")]` | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:16` | `[BepInPlugin("com.danw.questingbotscustombotgenexample", "QuestingBots-CustomBotGenExample", "1.4.0")]` | Q07 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Client/Components/Spawning/BotGenerator.cs:22` | `BotGenerator` | propriedade | `IsSpawningBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:23` | `BotGenerator` | propriedade | `BotTypeName` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:24` | `BotGenerator` | propriedade | `HasGeneratedBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:25` | `BotGenerator` | propriedade | `MaxGeneratedBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:26` | `BotGenerator` | propriedade | `GeneratedBotCount` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:28` | `BotGenerator` | propriedade | `WaitForInitialBossesToSpawn` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:29` | `BotGenerator` | propriedade | `MaxAliveBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:30` | `BotGenerator` | propriedade | `RetryTimeSeconds` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:32` | `BotGenerator` | campo | `PendingSpawnPoints` | protected | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:34` | `BotGenerator` | campo | `BotGroups` | protected readonly | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:35` | `BotGenerator` | campo | `retrySpawnTimer` | private readonly | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:36` | `BotGenerator` | campo | `updateTimer` | private readonly | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:37` | `BotGenerator` | campo | `random` | private readonly | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:39` | `BotGenerator` | propriedade | `RemainingBotGenerators` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:40` | `BotGenerator` | propriedade | `CurrentBotGeneratorProgress` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:41` | `BotGenerator` | propriedade | `CurrentBotGeneratorType` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:43` | `BotGenerator` | campo | `botGenerationTask` | private static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:44` | `BotGenerator` | campo | `botGeneratorList` | private static readonly | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:45` | `BotGenerator` | campo | `registeredBotGenerators` | private static readonly | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:46` | `BotGenerator` | campo | `botSpawnInfoCache` | private static readonly | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:48` | `BotGenerator` | propriedade | `SpawnedGroupCount` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:49` | `BotGenerator` | propriedade | `RemainingGroupsToSpawnCount` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:50` | `BotGenerator` | propriedade | `HasRemainingSpawns` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:51` | `BotGenerator` | método | `GetBotGroups` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:52` | `BotGenerator` | propriedade | `MaxBotsToGenerate` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:53` | `BotGenerator` | propriedade | `GeneratorProgress` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:55` | `BotGenerator` | construtor | `BotGenerator` |  | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:60` | `BotGenerator` | método | `GetMaxGeneratedBots` | protected abstract | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:61` | `BotGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected abstract | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:62` | `BotGenerator` | método | `CanSpawnBots` | protected abstract | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:63` | `BotGenerator` | método | `GenerateBotGroupTask` | protected abstract | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:64` | `BotGenerator` | método | `GetSpawnPositionsForBotGroup` | protected abstract | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:69` | `BotGenerator` | método | `Init` | protected abstract | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:70` | `BotGenerator` | método | `Awake` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:76` | `BotGenerator` | método | `awake_Internal` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:85` | `BotGenerator` | método | `Refresh` | protected abstract | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:86` | `BotGenerator` | método | `Update` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:92` | `BotGenerator` | método | `update_Internal` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:120` | `BotGenerator` | método | `Clear` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:125` | `BotGenerator` | método | `RegisterBotGenerator` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:130` | `BotGenerator` | método | `PlayerWantsBotsInRaid` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:141` | `BotGenerator` | método | `IsPositionCloseToAnyGeneratedBots` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:160` | `BotGenerator` | método | `AreAnyPositionsCloseToAnyGeneratedBots` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:179` | `BotGenerator` | método | `GetAllGeneratedBotProfileIDs` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:184` | `BotGenerator` | método | `GetAllGeneratedBotProfiles` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:200` | `BotGenerator` | método | `AreAnyPositionsCloseToGeneratedBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:214` | `BotGenerator` | método | `IsPositionCloseToGeneratedBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:233` | `BotGenerator` | método | `GetGeneratedBotProfileIDs` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:238` | `BotGenerator` | método | `GetGeneratedBotProfiles` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:250` | `BotGenerator` | método | `TryGetBotGroup` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:271` | `BotGenerator` | método | `AddNewBotGroup` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:276` | `BotGenerator` | método | `TryGetBotGroupFromAnyGenerator` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:297` | `BotGenerator` | método | `GetSpawnGroupMembers` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:313` | `BotGenerator` | método | `AllowedToSpawnBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:340` | `BotGenerator` | método | `HaveInitialBossWavesSpawned` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:361` | `BotGenerator` | método | `AliveBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:372` | `BotGenerator` | método | `CanSpawnAdditionalBots` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:374` | `BotGenerator` | método | `BotsAllowedToSpawnForGeneratorType` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:379` | `BotGenerator` | método | `RemainingBotsToSpawn` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:390` | `BotGenerator` | método | `RunBotGenerationTasks` | public static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:408` | `BotGenerator` | método | `runBotGenerationTasks` | private static async | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:426` | `BotGenerator` | método | `waitForEFTBotPresetGenerator` | private static async | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:435` | `BotGenerator` | método | `generateAllBotsTask` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:475` | `BotGenerator` | método | `GenerateBotGroup` | protected async | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:525` | `BotGenerator` | método | `GetBotDifficulty` | protected | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:535` | `BotGenerator` | método | `BotsAllowedToSpawnInCurrentLocation` | protected | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:543` | `BotGenerator` | método | `SetMaxAliveBots` | protected | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:557` | `BotGenerator` | método | `GetMinSpawnDistanceFromOtherPlayers` | protected | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:584` | `BotGenerator` | método | `spawnBotGroups` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:648` | `BotGenerator` | método | `spawnBotGroup` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:688` | `BotGenerator` | método | `SpawnBots` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:709` | `BotGenerator` | método | `GetClosestCorePoint` | private static | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:717` | `ActivateBotMethodsWrapper` | campo | `group` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:718` | `ActivateBotMethodsWrapper` | campo | `botSpawnInfo` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:719` | `ActivateBotMethodsWrapper` | campo | `setBossAction` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:720` | `ActivateBotMethodsWrapper` | campo | `stopWatch` | private | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:722` | `ActivateBotMethodsWrapper` | construtor | `ActivateBotMethodsWrapper` |  | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:728` | `ActivateBotMethodsWrapper` | método | `GetGroupAndSetEnemies` | public | Q07 §doc |
| `Client/Components/Spawning/BotGenerator.cs:760` | `ActivateBotMethodsWrapper` | método | `CreateBotCallback` | public | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:17` | `PMCGenerator` | campo | `random` | private static | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:19` | `PMCGenerator` | construtor | `PMCGenerator` |  | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:21` | `PMCGenerator` | método | `Init` | protected override | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:29` | `PMCGenerator` | método | `Refresh` | protected override | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:31` | `PMCGenerator` | método | `CanSpawnBots` | protected override | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:32` | `PMCGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected override | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:34` | `PMCGenerator` | método | `GetMaxGeneratedBots` | protected override | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:59` | `PMCGenerator` | método | `GenerateBotGroupTask` | protected override async | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:90` | `PMCGenerator` | método | `GetSpawnPositionsForBotGroup` | protected override | Q07 §doc |
| `Client/Components/Spawning/PMCGenerator.cs:140` | `PMCGenerator` | método | `getPMCCount` | private | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:17` | `PScavGenerator` | campo | `random` | private static | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:19` | `PScavGenerator` | campo | `botSpawnSchedule` | private | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:21` | `PScavGenerator` | construtor | `PScavGenerator` |  | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:23` | `PScavGenerator` | método | `Init` | protected override | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:31` | `PScavGenerator` | método | `Refresh` | protected override | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:33` | `PScavGenerator` | método | `GetMaxGeneratedBots` | protected override | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:51` | `PScavGenerator` | método | `CanSpawnBots` | protected override | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:72` | `PScavGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected override | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:87` | `PScavGenerator` | método | `GenerateBotGroupTask` | protected override async | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:111` | `PScavGenerator` | método | `GetSpawnPositionsForBotGroup` | protected override | Q07 §doc |
| `Client/Components/Spawning/PScavGenerator.cs:160` | `PScavGenerator` | método | `createBotSpawnSchedule` | private | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:18` | `BotSpawnInfo` | propriedade | `Data` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:19` | `BotSpawnInfo` | propriedade | `BotGenerator` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:20` | `BotSpawnInfo` | propriedade | `HasSpawnStarted` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:21` | `BotSpawnInfo` | propriedade | `IsInitialSpawn` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:22` | `BotSpawnInfo` | propriedade | `RaidETRangeToSpawn` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:24` | `BotSpawnInfo` | campo | `bots` | private | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:26` | `BotSpawnInfo` | propriedade | `GeneratedBotCount` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:27` | `BotSpawnInfo` | propriedade | `RemainingBotsToSpawn` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:28` | `BotSpawnInfo` | propriedade | `HaveAllBotsSpawned` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:29` | `BotSpawnInfo` | propriedade | `AreAllAliveBotsActive` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:30` | `BotSpawnInfo` | propriedade | `SpawnedBots` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:32` | `BotSpawnInfo` | construtor | `BotSpawnInfo` |  | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:38` | `BotSpawnInfo` | construtor | `BotSpawnInfo` |  | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:43` | `BotSpawnInfo` | método | `StartSpawn` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:54` | `BotSpawnInfo` | método | `GetGeneratedProfiles` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:69` | `BotSpawnInfo` | método | `ContainsProfile` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:79` | `BotSpawnInfo` | método | `ShouldBotBeBoss` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:94` | `BotSpawnInfo` | método | `WaitForFollowersAndSetBoss` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:113` | `BotSpawnInfo` | método | `AddBotOwner` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:123` | `BotSpawnInfo` | método | `SeparateBotOwner` | public | Q07 §doc |
| `Client/Models/BotSpawnInfo.cs:161` | `BotSpawnInfo` | método | `SetNewBoss` | public | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs:15` | `PScavProfilePatch` | campo | `targetType` | private static | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs:16` | `PScavProfilePatch` | campo | `profileListField` | private static | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs:18` | `PScavProfilePatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/PScavProfilePatch.cs:29` | `PScavProfilePatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:17` | `ActivateBossesByWavePatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:28` | `ActivateBossesByWavePatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/ActivateBossesByWavePatch.cs:50` | `ActivateBossesByWavePatch` | método | `shouldSuppressBossWave` | private static | Q07 §doc |
| `Client/Patches/Spawning/AddEnemyPatch.cs:18` | `AddEnemyPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/AddEnemyPatch.cs:24` | `AddEnemyPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:15` | `BotDiedPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/Advanced/BotDiedPatch.cs:21` | `BotDiedPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:17` | `ExceptAIPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/Advanced/ExceptAIPatch.cs:28` | `ExceptAIPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:15` | `GetListByZonePatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/Advanced/GetListByZonePatch.cs:21` | `GetListByZonePatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:17` | `TryToSpawnInZoneAndDelayPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/Advanced/TryToSpawnInZoneAndDelayPatch.cs:23` | `TryToSpawnInZoneAndDelayPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:20` | `BotsGroupIsPlayerEnemyPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:26` | `BotsGroupIsPlayerEnemyPatch` | método | `PatchTranspiler` | protected static | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:49` | `BotsGroupIsPlayerEnemyPatch` | método | `ShouldAlwaysBeAllies` | private static | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:66` | `BotsGroupIsPlayerEnemyPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/BotsGroupIsPlayerEnemyPatch.cs:88` | `BotsGroupIsPlayerEnemyPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:20` | `GameStartPatch` | propriedade | `IsDelayingGameStart` | public static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:22` | `GameStartPatch` | campo | `missedBossWaves` | private static readonly | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:23` | `GameStartPatch` | campo | `wavesSpawnScenarioField` | private static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:25` | `GameStartPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:33` | `GameStartPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:52` | `GameStartPatch` | método | `ClearMissedWaves` | public static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:57` | `GameStartPatch` | método | `AddMissedBossWave` | public static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:62` | `GameStartPatch` | método | `addDebugMessageAfterEnumerator` | private static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:68` | `GameStartPatch` | método | `spawnMissedWavesCoroutine` | private static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:75` | `GameStartPatch` | método | `SpawnMissedWaves` | public static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:92` | `GameStartPatch` | método | `WaitForBotGenerators` | public static | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:94` | `GameStartPatch` | campo | `waitIterationDuration` | const | Q07 §doc |
| `Client/Patches/Spawning/GameStartPatch.cs:121` | `GameStartPatch` | método | `WriteSpawnMessages` | public static | Q07 §doc |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:14` | `GetAllBossPlayersPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/GetAllBossPlayersPatch.cs:20` | `GetAllBossPlayersPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:22` | `HeadlessGameStartPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:28` | `HeadlessGameStartPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/HeadlessGameStartPatch.cs:45` | `HeadlessGameStartPatch` | método | `WaitForBotGenerators` | private static async | Q07 §doc |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:16` | `InitBossSpawnLocationPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/InitBossSpawnLocationPatch.cs:28` | `InitBossSpawnLocationPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:14` | `BotsControllerStopPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/BotsControllerStopPatch.cs:20` | `BotsControllerStopPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:17` | `NonWavesSpawnScenarioCreatePatch` | propriedade | `MostRecentNonWavesSpawnScenario` | public static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:19` | `NonWavesSpawnScenarioCreatePatch` | campo | `spawnedScavTimes` | private static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:21` | `NonWavesSpawnScenarioCreatePatch` | propriedade | `TotalSpawnedScavs` | public static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:23` | `NonWavesSpawnScenarioCreatePatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:35` | `NonWavesSpawnScenarioCreatePatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:40` | `NonWavesSpawnScenarioCreatePatch` | método | `Clear` | public static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:46` | `NonWavesSpawnScenarioCreatePatch` | método | `AddSpawnedScavs` | public static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/NonWavesSpawnScenarioCreatePatch.cs:59` | `NonWavesSpawnScenarioCreatePatch` | método | `GetSpawnedScavCount` | public static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:19` | `SpawnPointIsValidPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/SpawnPointIsValidPatch.cs:36` | `SpawnPointIsValidPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:18` | `TrySpawnFreeAndDelayPatch` | campo | `nextRetryTimeDelayField` | private static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:26` | `TrySpawnFreeAndDelayPatch` | campo | `scavRoles` | private static readonly | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:34` | `TrySpawnFreeAndDelayPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:42` | `TrySpawnFreeAndDelayPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:100` | `TrySpawnFreeAndDelayPatch` | método | `isNormalScavProfile` | private static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:105` | `TrySpawnFreeAndDelayPatch` | método | `allowSpawn` | private static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:117` | `TrySpawnFreeAndDelayPatch` | método | `blockSpawn` | private static | Q07 §doc |
| `Client/Patches/Spawning/ScavLimits/TrySpawnFreeAndDelayPatch.cs:128` | `TrySpawnFreeAndDelayPatch` | método | `logScavSpawnRate` | private static | Q07 §doc |
| `Client/Patches/Spawning/SetNewBossPatch.cs:17` | `SetNewBossPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/SetNewBossPatch.cs:29` | `SetNewBossPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/SetNewBossPatch.cs:38` | `SetNewBossPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:13` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `instance` | private static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:14` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `previousText` | private static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:15` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `previousProgress` | private static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:16` | `TimeHasComeScreenClassChangeStatusPatch` | campo | `isOverridingText` | private static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:18` | `TimeHasComeScreenClassChangeStatusPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:25` | `TimeHasComeScreenClassChangeStatusPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:37` | `TimeHasComeScreenClassChangeStatusPatch` | método | `ChangeStatus` | public static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:43` | `TimeHasComeScreenClassChangeStatusPatch` | método | `RestorePreviousStatus` | public static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:49` | `TimeHasComeScreenClassChangeStatusPatch` | método | `checkForInstances` | private static | Q07 §doc |
| `Client/Patches/Spawning/TimeHasComeScreenClassChangeStatusPatch.cs:57` | `TimeHasComeScreenClassChangeStatusPatch` | método | `changeStatus` | private static | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:17` | `TryLoadBotsProfilesOnStartPatch` | propriedade | `GenerateBotsTasks` | public static | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:19` | `TryLoadBotsProfilesOnStartPatch` | propriedade | `RemainingBotGenerationTasks` | public static | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:21` | `TryLoadBotsProfilesOnStartPatch` | método | `GetTargetMethod` | protected override | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:39` | `TryLoadBotsProfilesOnStartPatch` | método | `PatchPrefix` | protected static | Q07 §doc |
| `Client/Patches/Spawning/TryLoadBotsProfilesOnStartPatch.cs:48` | `TryLoadBotsProfilesOnStartPatch` | método | `PatchPostfix` | protected static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:11` | `LoggingController` | propriedade | `Logger` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:13` | `LoggingController` | método | `LogInfo` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:18` | `LoggingController` | método | `LogWarning` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/LoggingController.cs:23` | `LoggingController` | método | `LogError` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:13` | `ParalyzeAction` | propriedade | `baseAction` | protected | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:15` | `ParalyzeAction` | construtor | `ParalyzeAction` |  | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:21` | `ParalyzeAction` | método | `Start` | public override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:27` | `ParalyzeAction` | método | `Stop` | public override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeAction.cs:32` | `ParalyzeAction` | método | `Update` | public override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:15` | `ParalyzeLayer` | campo | `isEnabled` | private | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:17` | `ParalyzeLayer` | construtor | `ParalyzeLayer` |  | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:25` | `ParalyzeLayer` | método | `WasBotSpawnedByGenerator` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:30` | `ParalyzeLayer` | método | `GetName` | public override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:32` | `ParalyzeLayer` | método | `GetNextAction` | public override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:33` | `ParalyzeLayer` | método | `IsCurrentActionEnding` | public override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/ParalyzeLayer.cs:35` | `ParalyzeLayer` | método | `IsActive` | public override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:19` | `QuestingBotsCustomBotGenExamplePlugin` | campo | `Enabled` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:20` | `QuestingBotsCustomBotGenExamplePlugin` | campo | `SpawnBotKey` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:21` | `QuestingBotsCustomBotGenExamplePlugin` | campo | `MaxAliveBots` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:23` | `QuestingBotsCustomBotGenExamplePlugin` | método | `Awake` | protected | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:37` | `QuestingBotsCustomBotGenExamplePlugin` | método | `addConfigOptions` | private | Q07 §doc |
| `Interop/Client-CustomBotGenExample/QuestingBotsCustomBotGenExamplePlugin.cs:48` | `QuestingBotsCustomBotGenExamplePlugin` | método | `enableParalysis` | private | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:14` | `TestBotGenerator` | propriedade | `DistanceToSpawnFromMainPlayer` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:15` | `TestBotGenerator` | propriedade | `BotsToCache` | public static | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:17` | `TestBotGenerator` | campo | `locationData` | private | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:18` | `TestBotGenerator` | campo | `botSpawnKeyPressed` | private | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:20` | `TestBotGenerator` | construtor | `TestBotGenerator` |  | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:22` | `TestBotGenerator` | método | `Init` | protected override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:36` | `TestBotGenerator` | método | `setMaxAliveBots` | private | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:38` | `TestBotGenerator` | método | `Refresh` | protected override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:51` | `TestBotGenerator` | método | `GetMaxGeneratedBots` | protected override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:52` | `TestBotGenerator` | método | `GetNumberOfBotsAllowedToSpawn` | protected override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:54` | `TestBotGenerator` | método | `CanSpawnBots` | protected override | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:74` | `TestBotGenerator` | método | `didUserRequestABotSpawn` | private | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:84` | `TestBotGenerator` | método | `GenerateBotGroupTask` | protected override async | Q07 §doc |
| `Interop/Client-CustomBotGenExample/TestBotGenerator.cs:89` | `TestBotGenerator` | método | `GetSpawnPositionsForBotGroup` | protected override | Q07 §doc |
