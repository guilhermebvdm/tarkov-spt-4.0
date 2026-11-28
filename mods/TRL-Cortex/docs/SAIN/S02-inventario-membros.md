# Inventário — SAIN 4.4.3 — S02

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **40** · Linhas: **5306**
- Tipos: **55**
- Ocorrências de patch (atributos + alvos): **10**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/BotBase.cs` | 129 | BotBase, BotComponentClassBase, BotSubClass<T| S02 | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs` | 41 | BotGlobalEventsClas| S02 | S02 §doc |
| `SAIN/Classes/Bot/OperationResult.cs` | 13 | OperationResul| S02 | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs` | 73 | SAINAILimi| S02 | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs` | 179 | SAINActivationClas| S02 | S02 §doc |
| `SAIN/Classes/Bot/SAINNotLooking.cs` | 73 | SAINNotLookin| S02 | S02 §doc |
| `SAIN/Classes/BotManager/BotManagerBase.cs` | 24 | BotManagerBas| S02 | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs` | 250 | BotSpawnControlle| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs` | 17 | BotJobsClas| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs` | 167 | PlayerTickData, PlayerTickJob, DirectionDataJo| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs` | 313 | EnemyPathVisibilityRaycastJo| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs` | 241 | EnemyPlaceRaycastJob, CalcEnemyPlaceJo| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs` | 263 | FlashlightRaycastJo| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs` | 39 | JobManage| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs` | 161 | RandomVisiblePointGeneratorJo| S02 | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs` | 228 | VisionRaycastJo| S02 | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs` | 42 | ExpirableBoo| S02 | S02 §doc |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs` | 11 | GameWorldBas| S02 | S02 §doc |
| `SAIN/Classes/PlayerManager/IGameWorldClass.cs` | 10 | IGameWorldClas| S02 | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs` | 143 | LocationClas| S02 | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs` | 253 | PlayerSpawnTracke| S02 | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs` | 63 | PlayerTransformClas| S02 | S02 §doc |
| `SAIN/Components/BotComponent.cs` | 561 | BotComponen| S02 | S02 §doc |
| `SAIN/Components/BotComponentBase.cs` | 45 | BotComponentBas| S02 | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs` | 148 | BotManagerComponen| S02 | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs` | 339 | GameWorldComponen| S02 | S02 §doc |
| `SAIN/Components/ISPlayer.cs` | 11 | ISPlaye| S02 | S02 §doc |
| `SAIN/Components/PlayerComponent.cs` | 429 | PlayerComponen| S02 | S02 §doc |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs` | 29 | ActivateBotComponentPatc| S02 | S02 §doc |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs` | 32 | AddBotComponentPatc| S02 | S02 §doc |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs` | 52 | AddGameWorldPatc| S02 | S02 §doc |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs` | 30 | GetBotControllerPatc| S02 | S02 §doc |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs` | 33 | WorldTickPatc| S02 | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs` | 35 | IBotRaycastJobSingleOwner, IBotRaycastJobSingleTarget, IDisposableJobFor, IRaycastJo| S02 | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs` | 228 | RaycastJob, PathVisionJo| S02 | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs` | 162 | ISainJob, SainJobTemplat| S02 | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs` | 32 | RandomDi| S02 | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs` | 221 | PredictivePositionSmoother, SmoothingDebugge| S02 | S02 §doc |
| `SAIN/Types/RotationTypes.cs` | 33 | TurnSettings, EBotLookMode, EBotLookSmoothingMod| S02 | S02 §doc |
| `SAIN/Types/predictivesmooth.cs` | 153 | BotTurnData, SmoothTurnConfig, PredictiveLookSmoothin| S02 | S02 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/BotBase.cs:15` | class | `BotBase` | public abstract | IBotClass | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:77` | class | `BotComponentClassBase` | public abstract | BotBase | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:125` | class | `BotSubClass<T>` | public abstract | BotBase(sainClass.Bot) | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:6` | class | `BotGlobalEventsClass` | public | BotComponentClassBase | S02 §doc |
| `SAIN/Classes/Bot/OperationResult.cs:3` | struct | `OperationResult` | public |  | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:8` | class | `SAINAILimit` | public | BotComponentClassBase | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:12` | class | `SAINActivationClass` | public | BotComponentClassBase(botComponent) | S02 §doc |
| `SAIN/Classes/Bot/SAINNotLooking.cs:7` | class | `SAINNotLooking` | public static |  | S02 §doc |
| `SAIN/Classes/BotManager/BotManagerBase.cs:7` | class | `BotManagerBase` | public abstract |  | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:9` | class | `BotSpawnController` | public | BotManagerBase | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:5` | class | `BotJobsClass` | public | BotManagerBase(botController) | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:12` | struct | `PlayerTickData` | public |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:62` | struct | `PlayerTickJob` | public | IJobFor | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:91` | class | `DirectionDataJob` | public | BotManagerBase | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:14` | class | `EnemyPathVisibilityRaycastJob` | public | SainJobTemplate, IDisposable | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:10` | class | `EnemyPlaceRaycastJob` | public | BotManagerBase | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:12` | struct | `CalcEnemyPlaceJob` | public | IJobFor | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:12` | class | `FlashlightRaycastJob` | public | SainJobTemplate, IDisposable | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:8` | class | `JobManager` | public | IDisposable | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:13` | class | `RandomVisiblePointGeneratorJob` | public | SainJobTemplate, IDisposable | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:13` | class | `VisionRaycastJob` | public | BotManagerBase | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:6` | class | `ExpirableBool` | public |  | S02 §doc |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs:3` | class | `GameWorldBase` | public abstract |  | S02 §doc |
| `SAIN/Classes/PlayerManager/IGameWorldClass.cs:3` | interface | `IGameWorldClass` | public |  | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:6` | class | `LocationClass` | public | GameWorldBase, IGameWorldClass | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:8` | class | `PlayerSpawnTracker` | public |  | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:8` | class | `PlayerTransformClass` | public sealed |  | S02 §doc |
| `SAIN/Components/BotComponent.cs:24` | class | `BotComponent` | public | BotComponentBase, ISPlayer | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:9` | class | `BotComponentBase` | public abstract | MonoBehaviour, IDisposable | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:13` | class | `BotManagerComponent` | public | MonoBehaviour | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:15` | class | `GameWorldComponent` | public | MonoBehaviour | S02 §doc |
| `SAIN/Components/ISPlayer.cs:5` | interface | `ISPlayer` | public |  | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:21` | class | `PlayerComponent` | public | MonoBehaviour, IDisposable, ISPlayer | S02 §doc |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:12` | class | `ActivateBotComponentPatch` | public | ModulePatch | S02 §doc |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:13` | class | `AddBotComponentPatch` | public | ModulePatch | S02 §doc |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:14` | class | `AddGameWorldPatch` | public | ModulePatch | S02 §doc |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:12` | class | `GetBotControllerPatch` | public | ModulePatch | S02 §doc |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:11` | class | `WorldTickPatch` | public | ModulePatch | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:9` | interface | `IBotRaycastJobSingleOwner` | public |  | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:14` | interface | `IBotRaycastJobSingleTarget` | public |  | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:19` | interface | `IDisposableJobFor` | public | IJobFor, IDisposable | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:21` | interface | `IRaycastJob` | public | IDisposable | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:10` | struct | `RaycastJob` | public | IRaycastJob, IBotRaycastJobSingleOwner, IBotRaycastJobSingleTarget | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:178` | struct | `PathVisionJob` | public |  | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:12` | interface | `ISainJob` | public |  | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:19` | class | `SainJobTemplate` | public abstract |  | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs:6` | struct | `RandomDir` | public readonly |  | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:6` | class | `PredictivePositionSmoother` | public |  | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:130` | class | `SmoothingDebugger` | public | MonoBehaviour | S02 §doc |
| `SAIN/Types/RotationTypes.cs:5` | struct | `TurnSettings` | public |  | S02 §doc |
| `SAIN/Types/RotationTypes.cs:18` | enum | `EBotLookMode` | public |  | S02 §doc |
| `SAIN/Types/RotationTypes.cs:28` | enum | `EBotLookSmoothingMode` | public |  | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:5` | struct | `BotTurnData` | public |  | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:23` | struct | `SmoothTurnConfig` | public |  | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:31` | class | `PredictiveLookSmoothing` | public static |  | S02 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:16` | `ActivateBotComponentPatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_10))` | S02 §doc |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:19` | `ActivateBotComponentPatch` | atributo | `[PatchPostfix]` | S02 §doc |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:17` | `AddBotComponentPatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.PreActivate))` | S02 §doc |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:20` | `AddBotComponentPatch` | atributo | `[PatchPostfix]` | S02 §doc |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:18` | `AddGameWorldPatch` | alvo | `AccessTools.Method(typeof(GameWorldUnityTickListener), nameof(GameWorldUnityTickListener.Create))` | S02 §doc |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:21` | `AddGameWorldPatch` | atributo | `[PatchPostfix]` | S02 §doc |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:16` | `GetBotControllerPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | S02 §doc |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:19` | `GetBotControllerPatch` | atributo | `[PatchPostfix]` | S02 §doc |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:15` | `WorldTickPatch` | alvo | `AccessTools.Method(typeof(EFT.GameWorld), nameof(EFT.GameWorld.DoWorldTick))` | S02 §doc |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:18` | `WorldTickPatch` | atributo | `[PatchPostfix]` | S02 §doc |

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
| `SAIN/Classes/Bot/BotBase.cs:17` | `BotBase` | propriedade | `Bot` | public | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:38` | `BotBase` | método | `Init` | public virtual | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:46` | `BotBase` | método | `ShallTick` | public virtual | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:59` | `BotBase` | método | `ManualUpdate` | public virtual | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:61` | `BotBase` | método | `UpdatePresetSettings` | protected virtual | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:63` | `BotBase` | método | `Dispose` | public virtual | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:68` | `BotBase` | propriedade | `TickRequirement` | public | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:69` | `BotBase` | propriedade | `CanEverTick` | public | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:70` | `BotBase` | propriedade | `TickInterval` | public | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:71` | `BotBase` | propriedade | `LastTickTime` | public | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:79` | `BotComponentClassBase` | construtor | `BotComponentClassBase` |  | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:85` | `BotComponentClassBase` | método | `Init` | public override | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:96` | `BotComponentClassBase` | método | `ManualUpdate` | public override | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:107` | `BotComponentClassBase` | método | `Dispose` | public override | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:117` | `BotComponentClassBase` | método | `AddSubClass` | protected | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:122` | `BotComponentClassBase` | campo | `SubClasses` | protected readonly | S02 §doc |
| `SAIN/Classes/Bot/BotBase.cs:128` | `BotSubClass` | propriedade | `BaseClass` | protected | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:8` | `BotGlobalEventsClass` | campo | `OnEnterPeace` | public | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:10` | `BotGlobalEventsClass` | campo | `OnExitPeace` | public | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:12` | `BotGlobalEventsClass` | construtor | `BotGlobalEventsClass` |  | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:18` | `BotGlobalEventsClass` | método | `Init` | public override | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:24` | `BotGlobalEventsClass` | método | `Dispose` | public override | S02 §doc |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:30` | `BotGlobalEventsClass` | método | `PeaceChanged` | public | S02 §doc |
| `SAIN/Classes/Bot/OperationResult.cs:5` | `OperationResult` | campo | `Success` | public | S02 §doc |
| `SAIN/Classes/Bot/OperationResult.cs:6` | `OperationResult` | campo | `Error` | public | S02 §doc |
| `SAIN/Classes/Bot/OperationResult.cs:8` | `OperationResult` | construtor | `OperationResult` |  | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:10` | `SAINAILimit` | campo | `OnAILimitChanged` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:11` | `SAINAILimit` | propriedade | `CurrentAILimit` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:12` | `SAINAILimit` | propriedade | `ClosestPlayerDistanceSqr` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:14` | `SAINAILimit` | construtor | `SAINAILimit` |  | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:20` | `SAINAILimit` | método | `ManualUpdate` | public override | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:26` | `SAINAILimit` | método | `CheckAILimit` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:54` | `SAINAILimit` | método | `CheckDistances` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINAILimit.cs:72` | `SAINAILimit` | campo | `_checkDistanceTime` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:14` | `SAINActivationClass` | campo | `_activate_standby_human` | private const | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:15` | `SAINActivationClass` | campo | `_activate_standby_ai` | private const | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:16` | `SAINActivationClass` | campo | `_activate_standby_check_freq` | private const | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:18` | `SAINActivationClass` | propriedade | `ActiveLayer` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:19` | `SAINActivationClass` | propriedade | `CurrentAction` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:21` | `SAINActivationClass` | método | `SetCurrentAction` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:31` | `SAINActivationClass` | propriedade | `BotActiveToggle` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:37` | `SAINActivationClass` | propriedade | `BotStandByToggle` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:43` | `SAINActivationClass` | propriedade | `GameEndingToggle` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:49` | `SAINActivationClass` | propriedade | `SAINLayersActiveToggle` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:55` | `SAINActivationClass` | propriedade | `BotInCombatToggle` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:57` | `SAINActivationClass` | método | `SetActive` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:73` | `SAINActivationClass` | método | `SetInCombat` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:78` | `SAINActivationClass` | método | `SetActiveLayer` | public | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:83` | `SAINActivationClass` | método | `ManualUpdate` | public override | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:100` | `SAINActivationClass` | método | `CheckBotActive` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:120` | `SAINActivationClass` | método | `CheckStandBy` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:132` | `SAINActivationClass` | método | `CheckAllEnemies` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:159` | `SAINActivationClass` | método | `CheckGameEnding` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:166` | `SAINActivationClass` | método | `Init` | public override | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:172` | `SAINActivationClass` | método | `Dispose` | public override | S02 §doc |
| `SAIN/Classes/Bot/SAINActivationClass.cs:178` | `SAINActivationClass` | campo | `_nextCheckEnemiesTime` | private | S02 §doc |
| `SAIN/Classes/Bot/SAINNotLooking.cs:14` | `SAINNotLooking` | método | `GetSpreadIncrease` | public static | S02 §doc |
| `SAIN/Classes/Bot/SAINNotLooking.cs:23` | `SAINNotLooking` | método | `GetVisionSpeedDecrease` | public static | S02 §doc |
| `SAIN/Classes/Bot/SAINNotLooking.cs:32` | `SAINNotLooking` | método | `CheckIfPlayerNotLooking` | private static | S02 §doc |
| `SAIN/Classes/Bot/SAINNotLooking.cs:45` | `SAINNotLooking` | método | `CheckIfPlayerNotLooking` | private static | S02 §doc |
| `SAIN/Classes/BotManager/BotManagerBase.cs:9` | `BotManagerBase` | propriedade | `BotController` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:11` | `BotSpawnController` | campo | `OnBotAdded` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:13` | `BotSpawnController` | campo | `OnBotRemoved` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:15` | `BotSpawnController` | construtor | `BotSpawnController` |  | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:22` | `BotSpawnController` | método | `PlayerRemoved` | private | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:30` | `BotSpawnController` | propriedade | `Instance` | public static | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:32` | `BotSpawnController` | propriedade | `BotDictionary` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:34` | `BotSpawnController` | propriedade | `StrictExclusionList` | public static | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:50` | `BotSpawnController` | método | `ManualUpdate` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:80` | `BotSpawnController` | método | `AddBot` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:127` | `BotSpawnController` | método | `OnBotActivated` | private | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:151` | `BotSpawnController` | propriedade | `BotGroup1` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:152` | `BotSpawnController` | propriedade | `BotGroup2` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:154` | `BotSpawnController` | propriedade | `VanillaBots` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:155` | `BotSpawnController` | propriedade | `SAINBots` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:157` | `BotSpawnController` | método | `Subscribe` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:166` | `BotSpawnController` | método | `UnSubscribe` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:175` | `BotSpawnController` | campo | `Subscribed` | private | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:177` | `BotSpawnController` | método | `GetSAIN` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:182` | `BotSpawnController` | método | `GetSAIN` | public | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:191` | `BotSpawnController` | método | `CheckExisting` | private | S02 §doc |
| `SAIN/Classes/BotManager/BotSpawnController.cs:213` | `BotSpawnController` | método | `RemoveBot` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:7` | `BotJobsClass` | propriedade | `PlayerDistancesJob` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:8` | `BotJobsClass` | propriedade | `VisionJob` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:9` | `BotJobsClass` | propriedade | `EnemyPlaceJob` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:11` | `BotJobsClass` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:14` | `PlayerTickData` | campo | `currentOwner` | public readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:15` | `PlayerTickData` | campo | `OwnerProfileId` | public readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:16` | `PlayerTickData` | campo | `OwnerViewPosition` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:17` | `PlayerTickData` | campo | `OwnerPosition` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:18` | `PlayerTickData` | campo | `OwnerLookDirection` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:20` | `PlayerTickData` | campo | `OtherPlayerData` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:21` | `PlayerTickData` | campo | `OtherPlayerDirectionData` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:23` | `PlayerTickData` | método | `Prepare` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:40` | `PlayerTickData` | método | `Execute` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:51` | `PlayerTickData` | método | `ReadData` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:65` | `PlayerTickJob` | campo | `Input` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:68` | `PlayerTickJob` | campo | `Output` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:70` | `PlayerTickJob` | método | `Execute` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:77` | `PlayerTickJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:93` | `DirectionDataJob` | campo | `_PlayerTickJobHandle` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:94` | `DirectionDataJob` | campo | `_PlayerTickJob` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:95` | `DirectionDataJob` | campo | `_playerTickData` | private readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:97` | `DirectionDataJob` | construtor | `DirectionDataJob` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:103` | `DirectionDataJob` | método | `DirectionDataJobLoop` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:162` | `DirectionDataJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:16` | `EnemyPathVisibilityRaycastJob` | construtor | `EnemyPathVisibilityRaycastJob` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:22` | `EnemyPathVisibilityRaycastJob` | método | `updateSettings` | private static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:27` | `EnemyPathVisibilityRaycastJob` | campo | `VisionJobs` | protected readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:28` | `EnemyPathVisibilityRaycastJob` | campo | `ShootJobs` | protected readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:29` | `EnemyPathVisibilityRaycastJob` | campo | `queryParams` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:31` | `EnemyPathVisibilityRaycastJob` | campo | `_commandsPerJob` | private static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:33` | `EnemyPathVisibilityRaycastJob` | construtor | `EnemyPathVisibilityRaycastJob` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:42` | `EnemyPathVisibilityRaycastJob` | método | `PrimaryFunction` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:63` | `EnemyPathVisibilityRaycastJob` | método | `ScheduleJobs` | private static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:73` | `EnemyPathVisibilityRaycastJob` | método | `CreateJobs` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:115` | `EnemyPathVisibilityRaycastJob` | método | `ScheduleShootCommands` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:170` | `EnemyPathVisibilityRaycastJob` | método | `CheckVisionCommandsTest` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:220` | `EnemyPathVisibilityRaycastJob` | método | `ReadResults` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:265` | `EnemyPathVisibilityRaycastJob` | método | `CalcEnemyPaths` | private static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:281` | `EnemyPathVisibilityRaycastJob` | método | `CanProceed` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:287` | `EnemyPathVisibilityRaycastJob` | método | `LoopCondition` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:292` | `EnemyPathVisibilityRaycastJob` | método | `Stop` | public override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:298` | `EnemyPathVisibilityRaycastJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:15` | `CalcEnemyPlaceJob` | campo | `PlacePositions` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:18` | `CalcEnemyPlaceJob` | campo | `BotPositions` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:21` | `CalcEnemyPlaceJob` | campo | `EnemyPositions` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:24` | `CalcEnemyPlaceJob` | campo | `PlaceDistancesToBot` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:27` | `CalcEnemyPlaceJob` | campo | `PlaceDistancesToEnemy` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:29` | `CalcEnemyPlaceJob` | método | `Execute` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:38` | `CalcEnemyPlaceJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:67` | `EnemyPlaceRaycastJob` | construtor | `EnemyPlaceRaycastJob` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:73` | `EnemyPlaceRaycastJob` | campo | `EnemyPlaceJobHandle` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:74` | `EnemyPlaceRaycastJob` | campo | `EnemyPlaceJob` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:75` | `EnemyPlaceRaycastJob` | campo | `PlacesToCheck` | private readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:77` | `EnemyPlaceRaycastJob` | método | `EnemyPlaceJobLoop` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:212` | `EnemyPlaceRaycastJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:236` | `EnemyPlaceRaycastJob` | campo | `_hits` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:237` | `EnemyPlaceRaycastJob` | campo | `_commands` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:238` | `EnemyPlaceRaycastJob` | campo | `RaycastJobHandle` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:240` | `EnemyPlaceRaycastJob` | campo | `Mask` | private readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:14` | `FlashlightRaycastJob` | campo | `LaserTraceDistance` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:16` | `FlashlightRaycastJob` | campo | `Wide_FlashLightBeamAngle` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:17` | `FlashlightRaycastJob` | campo | `Wide_FlashlightBeamPointCount` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:18` | `FlashlightRaycastJob` | campo | `Wide_FlashlightTraceDistance` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:20` | `FlashlightRaycastJob` | campo | `Tight_FlashLightBeamAngle` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:21` | `FlashlightRaycastJob` | campo | `Tight_FlashlightBeamPointCount` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:22` | `FlashlightRaycastJob` | campo | `Tight_FlashlightTraceDistance` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:24` | `FlashlightRaycastJob` | construtor | `FlashlightRaycastJob` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:31` | `FlashlightRaycastJob` | campo | `RaycastJobs` | protected readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:32` | `FlashlightRaycastJob` | campo | `_rotationsList_Wide` | protected readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:33` | `FlashlightRaycastJob` | campo | `_rotationsList_Tight` | protected readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:35` | `FlashlightRaycastJob` | método | `PrimaryFunction` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:58` | `FlashlightRaycastJob` | método | `CreateFlashlightJobs` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:93` | `FlashlightRaycastJob` | método | `ReadFlashlightJobData` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:126` | `FlashlightRaycastJob` | método | `CreateLightDetectionJobs` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:159` | `FlashlightRaycastJob` | método | `ReadLightDetectionJobData` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:185` | `FlashlightRaycastJob` | campo | `_directionsList` | private readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:187` | `FlashlightRaycastJob` | método | `ScheduleJobs` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:202` | `FlashlightRaycastJob` | método | `GenerateRandomYawPitchRotationsNonAlloc` | public static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:214` | `FlashlightRaycastJob` | método | `CreateFlashlightBeam` | private static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:227` | `FlashlightRaycastJob` | método | `GenerateRandomDirections` | protected static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:237` | `FlashlightRaycastJob` | método | `CanProceed` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:243` | `FlashlightRaycastJob` | método | `LoopCondition` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:248` | `FlashlightRaycastJob` | método | `Stop` | public override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:254` | `FlashlightRaycastJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:10` | `JobManager` | construtor | `JobManager` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:17` | `JobManager` | método | `Start` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:25` | `JobManager` | método | `Stop` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:30` | `JobManager` | campo | `Jobs` | public readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:32` | `JobManager` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:15` | `RandomVisiblePointGeneratorJob` | construtor | `RandomVisiblePointGeneratorJob` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:21` | `RandomVisiblePointGeneratorJob` | campo | `RaycastJobs` | protected readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:23` | `RandomVisiblePointGeneratorJob` | método | `PrimaryFunction` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:99` | `RandomVisiblePointGeneratorJob` | método | `ScheduleJobs` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:107` | `RandomVisiblePointGeneratorJob` | método | `GenerateRandomDirections` | protected static | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:117` | `RandomVisiblePointGeneratorJob` | método | `AwaitCompletion` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:121` | `RandomVisiblePointGeneratorJob` | campo | `MaxFramesToWait` | const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:142` | `RandomVisiblePointGeneratorJob` | método | `CanProceed` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:148` | `RandomVisiblePointGeneratorJob` | método | `LoopCondition` | protected override | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:153` | `RandomVisiblePointGeneratorJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:15` | `VisionRaycastJob` | campo | `_losParams` | private static readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:16` | `VisionRaycastJob` | campo | `_visParams` | private static readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:17` | `VisionRaycastJob` | campo | `_shootParams` | private static readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:19` | `VisionRaycastJob` | campo | `VISION_UPDATE_INTERVAL` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:20` | `VisionRaycastJob` | campo | `VISION_JOB_INTERVAL` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:21` | `VisionRaycastJob` | campo | `RAYCAST_CHECKS` | private const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:23` | `VisionRaycastJob` | campo | `_disposed` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:24` | `VisionRaycastJob` | campo | `_enemies` | private readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:25` | `VisionRaycastJob` | campo | `_colliderTypes` | private readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:26` | `VisionRaycastJob` | campo | `_castPoints` | private readonly | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:28` | `VisionRaycastJob` | construtor | `VisionRaycastJob` |  | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:35` | `VisionRaycastJob` | método | `EnemyVisionJob` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:71` | `VisionRaycastJob` | método | `UpdateEFTVision` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:104` | `VisionRaycastJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:123` | `VisionRaycastJob` | campo | `_handle` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:125` | `VisionRaycastJob` | método | `CreateCommands` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:132` | `VisionRaycastJob` | campo | `MinDist` | const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:133` | `VisionRaycastJob` | campo | `Padding` | const | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:172` | `VisionRaycastJob` | método | `AnalyzeHits` | private | S02 §doc |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:210` | `VisionRaycastJob` | método | `FindEnemies` | private static | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:8` | `ExpirableBool` | construtor | `ExpirableBool` |  | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:36` | `ExpirableBool` | campo | `TimeSet` | public | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:37` | `ExpirableBool` | campo | `_value` | private | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:38` | `ExpirableBool` | campo | `_resetTime` | private | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:39` | `ExpirableBool` | campo | `_expireTime` | private readonly | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:40` | `ExpirableBool` | campo | `_randomMin` | private readonly | S02 §doc |
| `SAIN/Classes/ExpirableBool.cs:41` | `ExpirableBool` | campo | `_randomMax` | private readonly | S02 §doc |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs:5` | `GameWorldBase` | propriedade | `GameWorld` | protected | S02 §doc |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs:7` | `GameWorldBase` | construtor | `GameWorldBase` |  | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:13` | `LocationClass` | propriedade | `Season` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:14` | `LocationClass` | propriedade | `Location` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:16` | `LocationClass` | construtor | `LocationClass` |  | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:19` | `LocationClass` | método | `Init` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:21` | `LocationClass` | método | `ManualUpdate` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:27` | `LocationClass` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:29` | `LocationClass` | método | `findWeather` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:51` | `LocationClass` | método | `findLocation` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:59` | `LocationClass` | método | `parseLocation` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:140` | `LocationClass` | campo | `_weatherFound` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:141` | `LocationClass` | campo | `_nextCheckWeatherTime` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:142` | `LocationClass` | campo | `_foundLocation` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:10` | `PlayerSpawnTracker` | campo | `OnPlayerAdded` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:11` | `PlayerSpawnTracker` | campo | `OnPlayerRemoved` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:12` | `PlayerSpawnTracker` | campo | `AlivePlayerArray` | public readonly | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:13` | `PlayerSpawnTracker` | campo | `AlivePlayersDictionary` | public readonly | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:14` | `PlayerSpawnTracker` | campo | `DeadPlayers` | public readonly | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:16` | `PlayerSpawnTracker` | método | `GetPlayerComponent` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:26` | `PlayerSpawnTracker` | método | `GetPlayerComponent` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:36` | `PlayerSpawnTracker` | método | `FindClosestHumanPlayer` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:60` | `PlayerSpawnTracker` | método | `FindClosestHumanPlayer` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:79` | `PlayerSpawnTracker` | método | `AddPlayerManual` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:97` | `PlayerSpawnTracker` | método | `AddPlayer` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:127` | `PlayerSpawnTracker` | método | `RemovePerson` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:151` | `PlayerSpawnTracker` | construtor | `PlayerSpawnTracker` |  | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:157` | `PlayerSpawnTracker` | método | `Dispose` | public | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:178` | `PlayerSpawnTracker` | método | `TryAddPlayerComponent` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:199` | `PlayerSpawnTracker` | método | `TryRemove` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:221` | `PlayerSpawnTracker` | método | `ClearNullPlayers` | private | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:250` | `PlayerSpawnTracker` | campo | `_ids` | private readonly | S02 §doc |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:252` | `PlayerSpawnTracker` | campo | `_sainGameWorld` | private readonly | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:10` | `PlayerTransformClass` | propriedade | `Position` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:11` | `PlayerTransformClass` | propriedade | `EyePosition` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:12` | `PlayerTransformClass` | propriedade | `BodyPosition` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:13` | `PlayerTransformClass` | propriedade | `LookDirection` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:15` | `PlayerTransformClass` | propriedade | `HeadData` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:16` | `PlayerTransformClass` | propriedade | `NavData` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:17` | `PlayerTransformClass` | propriedade | `VelocityData` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:18` | `PlayerTransformClass` | propriedade | `WeaponData` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:25` | `PlayerTransformClass` | método | `Right` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:30` | `PlayerTransformClass` | método | `Left` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:35` | `PlayerTransformClass` | método | `AngledLookDirection` | public | S02 §doc |
| `SAIN/Classes/PlayerTransformClass.cs:40` | `PlayerTransformClass` | método | `ManualUpdate` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:31` | `BotComponent` | método | `GetDistanceToPlayer` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:36` | `BotComponent` | método | `IsPlayerInRange` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:41` | `BotComponent` | método | `ActivateIfBotActive` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:49` | `BotComponent` | método | `Activate` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:85` | `BotComponent` | campo | `_activated` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:87` | `BotComponent` | campo | `OnBotActivated` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:89` | `BotComponent` | propriedade | `IsCheater` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:116` | `BotComponent` | propriedade | `GlobalEvents` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:117` | `BotComponent` | propriedade | `BusyHandsDetector` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:118` | `BotComponent` | propriedade | `Shoot` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:119` | `BotComponent` | propriedade | `WeightManagement` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:120` | `BotComponent` | propriedade | `Medical` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:121` | `BotComponent` | propriedade | `BotActivation` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:122` | `BotComponent` | propriedade | `DoorOpener` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:123` | `BotComponent` | propriedade | `ManualShoot` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:124` | `BotComponent` | propriedade | `CurrentTarget` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:125` | `BotComponent` | propriedade | `BackpackDropper` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:126` | `BotComponent` | propriedade | `BotLight` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:127` | `BotComponent` | propriedade | `SpaceAwareness` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:128` | `BotComponent` | propriedade | `AimDownSightsController` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:129` | `BotComponent` | propriedade | `AILimit` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:130` | `BotComponent` | propriedade | `Suppression` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:131` | `BotComponent` | propriedade | `Vault` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:132` | `BotComponent` | propriedade | `Search` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:133` | `BotComponent` | propriedade | `Memory` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:134` | `BotComponent` | propriedade | `EnemyController` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:135` | `BotComponent` | propriedade | `FriendlyFire` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:136` | `BotComponent` | propriedade | `Vision` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:137` | `BotComponent` | propriedade | `Mover` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:138` | `BotComponent` | propriedade | `BotStuck` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:139` | `BotComponent` | propriedade | `Hearing` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:140` | `BotComponent` | propriedade | `Talk` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:141` | `BotComponent` | propriedade | `Decision` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:142` | `BotComponent` | propriedade | `Cover` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:143` | `BotComponent` | propriedade | `Info` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:144` | `BotComponent` | propriedade | `Squad` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:145` | `BotComponent` | propriedade | `SelfActions` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:146` | `BotComponent` | propriedade | `Grenade` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:147` | `BotComponent` | propriedade | `Steering` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:148` | `BotComponent` | propriedade | `Aim` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:181` | `BotComponent` | campo | `LastCheckVisibleTime` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:189` | `BotComponent` | método | `ManualUpdate` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:222` | `BotComponent` | método | `TickClassGroup` | private static | S02 §doc |
| `SAIN/Components/BotComponent.cs:230` | `BotComponent` | método | `InitializeBot` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:252` | `BotComponent` | método | `CreateClasses` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:300` | `BotComponent` | método | `AddBotClass` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:310` | `BotComponent` | método | `AddBotTickClass` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:338` | `BotComponent` | método | `AddToSquad` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:352` | `BotComponent` | método | `InitClasses` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:369` | `BotComponent` | método | `FinishInit` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:421` | `BotComponent` | método | `VerifyBrain` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:448` | `BotComponent` | método | `IsAssignedBrainAllowed` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:462` | `BotComponent` | método | `OnDisable` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:468` | `BotComponent` | método | `OnEnable` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:470` | `BotComponent` | método | `LateUpdate` | public | S02 §doc |
| `SAIN/Components/BotComponent.cs:476` | `BotComponent` | método | `HandleDumbShit` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:503` | `BotComponent` | método | `Dispose` | public override | S02 §doc |
| `SAIN/Components/BotComponent.cs:529` | `BotComponent` | método | `ResetBot` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:537` | `BotComponent` | campo | `_botClasses` | private readonly | S02 §doc |
| `SAIN/Components/BotComponent.cs:542` | `BotComponent` | campo | `_alwaysTickClasses` | private readonly | S02 §doc |
| `SAIN/Components/BotComponent.cs:547` | `BotComponent` | campo | `_tickWhenActiveClasses` | private readonly | S02 §doc |
| `SAIN/Components/BotComponent.cs:552` | `BotComponent` | campo | `_tickWhenNoSleepClasses` | private readonly | S02 §doc |
| `SAIN/Components/BotComponent.cs:557` | `BotComponent` | campo | `_tickWhenCombatClasses` | private readonly | S02 §doc |
| `SAIN/Components/BotComponent.cs:559` | `BotComponent` | campo | `_defaultMoveSpeed` | private | S02 §doc |
| `SAIN/Components/BotComponent.cs:560` | `BotComponent` | campo | `_defaultSprintSpeed` | private | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:11` | `BotComponentBase` | campo | `OnDispose` | public | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:13` | `BotComponentBase` | propriedade | `ProfileId` | public | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:15` | `BotComponentBase` | propriedade | `PlayerComponent` | public | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:16` | `BotComponentBase` | propriedade | `BotOwner` | public | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:17` | `BotComponentBase` | propriedade | `Player` | public | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:18` | `BotComponentBase` | propriedade | `Transform` | public | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:30` | `BotComponentBase` | método | `Init` | public virtual | S02 §doc |
| `SAIN/Components/BotComponentBase.cs:41` | `BotComponentBase` | método | `Dispose` | public virtual | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:15` | `BotManagerComponent` | propriedade | `Instance` | public static | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:48` | `BotManagerComponent` | campo | `_eventHandler` | private | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:50` | `BotManagerComponent` | propriedade | `SAINGameWorld` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:51` | `BotManagerComponent` | propriedade | `DefaultController` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:63` | `BotManagerComponent` | campo | `_spawner` | private | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:64` | `BotManagerComponent` | propriedade | `GrenadeController` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:65` | `BotManagerComponent` | propriedade | `BotJobs` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:66` | `BotManagerComponent` | propriedade | `BotExtractManager` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:67` | `BotManagerComponent` | propriedade | `TimeVision` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:68` | `BotManagerComponent` | propriedade | `WeatherVision` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:69` | `BotManagerComponent` | propriedade | `BotSpawnController` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:70` | `BotManagerComponent` | propriedade | `BotSquads` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:71` | `BotManagerComponent` | propriedade | `BotHearing` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:73` | `BotManagerComponent` | método | `PlayerEnviromentChanged` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:78` | `BotManagerComponent` | método | `Activate` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:93` | `BotManagerComponent` | método | `ManualUpdate` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:111` | `BotManagerComponent` | método | `Dispose` | public | S02 §doc |
| `SAIN/Components/BotManagerComponent.cs:143` | `BotManagerComponent` | método | `GetSAIN` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:17` | `GameWorldComponent` | método | `TryGetPlayerComponent` | public static | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:36` | `GameWorldComponent` | método | `RegisterShot` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:61` | `GameWorldComponent` | método | `TrackBullet` | private | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:76` | `GameWorldComponent` | campo | `MaxFlyByDistSqr` | const | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:109` | `GameWorldComponent` | propriedade | `Instance` | public static | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:110` | `GameWorldComponent` | propriedade | `GameWorld` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:111` | `GameWorldComponent` | propriedade | `PlayerTracker` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:112` | `GameWorldComponent` | propriedade | `SAINBotController` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:113` | `GameWorldComponent` | propriedade | `ExtractFinder` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:114` | `GameWorldComponent` | propriedade | `Doors` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:115` | `GameWorldComponent` | propriedade | `Location` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:116` | `GameWorldComponent` | propriedade | `SpawnPointMarkers` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:117` | `GameWorldComponent` | propriedade | `JobManager` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:119` | `GameWorldComponent` | método | `WorldTick` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:126` | `GameWorldComponent` | método | `ManualUpdate` | protected | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:150` | `GameWorldComponent` | campo | `_Sounds_PlayerCache_Interval` | private const | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:151` | `GameWorldComponent` | campo | `_Sounds_BotCache_Interval` | private const | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:153` | `GameWorldComponent` | método | `TickSoundCaches` | protected | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:183` | `GameWorldComponent` | método | `UpdatePlayerSoundCache` | protected static | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:221` | `GameWorldComponent` | método | `findSpawnPointMarkers` | private | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:238` | `GameWorldComponent` | método | `GetAllSpawnPointPositionsOnNavMesh` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:259` | `GameWorldComponent` | método | `Activate` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:268` | `GameWorldComponent` | campo | `_activated` | private | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:270` | `GameWorldComponent` | método | `Init` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:306` | `GameWorldComponent` | método | `DestroyComponent` | public | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:337` | `GameWorldComponent` | campo | `_Sounds_PlayerCache_Time` | private | S02 §doc |
| `SAIN/Components/GameWorldComponent.cs:338` | `GameWorldComponent` | campo | `_Sounds_BotCache_Time` | private | S02 §doc |
| `SAIN/Components/ISPlayer.cs:7` | `ISPlayer` | propriedade | `NavMeshPosition` | public | S02 §doc |
| `SAIN/Components/ISPlayer.cs:9` | `ISPlayer` | método | `GetDistanceToPlayer` | public | S02 §doc |
| `SAIN/Components/ISPlayer.cs:10` | `ISPlayer` | método | `IsPlayerInRange` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:28` | `PlayerComponent` | campo | `MaxCachedSounds` | private const | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:30` | `PlayerComponent` | campo | `OnShoot` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:32` | `PlayerComponent` | campo | `OnBulletFlyBy` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:34` | `PlayerComponent` | campo | `OnComponentDestroyed` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:36` | `PlayerComponent` | propriedade | `ProfileId` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:37` | `PlayerComponent` | propriedade | `Flashlight` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:38` | `PlayerComponent` | propriedade | `AIData` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:39` | `PlayerComponent` | propriedade | `Equipment` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:40` | `PlayerComponent` | propriedade | `Transform` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:57` | `PlayerComponent` | método | `InitializeBotOwner` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:71` | `PlayerComponent` | método | `InitializeBotComponent` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:84` | `PlayerComponent` | propriedade | `Name` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:85` | `PlayerComponent` | propriedade | `ActivationClass` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:86` | `PlayerComponent` | propriedade | `IsAI` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:87` | `PlayerComponent` | propriedade | `IsSAINBot` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:88` | `PlayerComponent` | propriedade | `BotOwner` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:89` | `PlayerComponent` | propriedade | `BotComponent` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:90` | `PlayerComponent` | propriedade | `Player` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:92` | `PlayerComponent` | propriedade | `CharacterController` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:93` | `PlayerComponent` | propriedade | `PlayerTickData` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:94` | `PlayerComponent` | propriedade | `OtherPlayersData` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:95` | `PlayerComponent` | propriedade | `BodyParts` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:96` | `PlayerComponent` | propriedade | `SoundController` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:98` | `PlayerComponent` | campo | `OnWeaponEquipped` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:117` | `PlayerComponent` | campo | `OnItemEquipped` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:136` | `PlayerComponent` | propriedade | `AISoundCachedEvents` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:138` | `PlayerComponent` | método | `SetItemEquippedInHands` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:144` | `PlayerComponent` | método | `PlayAISound` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:165` | `PlayerComponent` | método | `AddCachedAISoundEvent` | protected | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:229` | `PlayerComponent` | método | `GetDistanceToPlayer` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:238` | `PlayerComponent` | método | `IsPlayerInRange` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:244` | `PlayerComponent` | método | `ManualUpdate` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:262` | `PlayerComponent` | método | `GetPreparedTickData` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:270` | `PlayerComponent` | método | `SetTickData` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:275` | `PlayerComponent` | método | `RegisterFlyBy` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:280` | `PlayerComponent` | método | `OnMakingShot` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:293` | `PlayerComponent` | método | `StartCoroutines` | private | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:298` | `PlayerComponent` | método | `Init` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:330` | `PlayerComponent` | método | `HandleCoroutines` | private | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:343` | `PlayerComponent` | método | `DelayInit` | private | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:353` | `PlayerComponent` | método | `OnDisable` | private | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:359` | `PlayerComponent` | método | `Dispose` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:377` | `PlayerComponent` | método | `PlayVoiceLine` | public | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:406` | `PlayerComponent` | método | `drawTransformGizmos` | private | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:426` | `PlayerComponent` | campo | `_gearCoroutine` | private | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:427` | `PlayerComponent` | campo | `_currentItem` | private | S02 §doc |
| `SAIN/Components/PlayerComponent.cs:428` | `PlayerComponent` | campo | `_currentWeapon` | private | S02 §doc |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:14` | `ActivateBotComponentPatch` | método | `GetTargetMethod` | protected override | S02 §doc |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:20` | `ActivateBotComponentPatch` | método | `PatchPostfix` | public static | S02 §doc |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:15` | `AddBotComponentPatch` | método | `GetTargetMethod` | protected override | S02 §doc |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:21` | `AddBotComponentPatch` | método | `PatchPostfix` | public static | S02 §doc |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:16` | `AddGameWorldPatch` | método | `GetTargetMethod` | protected override | S02 §doc |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:22` | `AddGameWorldPatch` | método | `PatchPostfix` | public static | S02 §doc |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:14` | `GetBotControllerPatch` | método | `GetTargetMethod` | protected override | S02 §doc |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:20` | `GetBotControllerPatch` | método | `Patch` | public static | S02 §doc |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:13` | `WorldTickPatch` | método | `GetTargetMethod` | protected override | S02 §doc |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:19` | `WorldTickPatch` | método | `Patch` | public static | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:11` | `IBotRaycastJobSingleOwner` | propriedade | `Owner` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:16` | `IBotRaycastJobSingleTarget` | propriedade | `Target` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:23` | `IRaycastJob` | método | `Schedule` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:25` | `IRaycastJob` | método | `Complete` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:27` | `IRaycastJob` | propriedade | `IsScheduled` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:28` | `IRaycastJob` | propriedade | `IsCompleted` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:29` | `IRaycastJob` | propriedade | `IsCreated` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:30` | `IRaycastJob` | propriedade | `Handle` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:31` | `IRaycastJob` | propriedade | `Hits` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:32` | `IRaycastJob` | propriedade | `Commands` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:33` | `IRaycastJob` | propriedade | `TotalRaycasts` | public | S02 §doc |
| `SAIN/Types/Jobs/JobInterfaces.cs:34` | `IRaycastJob` | propriedade | `Mask` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:12` | `RaycastJob` | construtor | `RaycastJob` |  | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:22` | `RaycastJob` | construtor | `RaycastJob` |  | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:33` | `RaycastJob` | construtor | `RaycastJob` |  | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:43` | `RaycastJob` | construtor | `RaycastJob` |  | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:53` | `RaycastJob` | método | `Schedule` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:60` | `RaycastJob` | método | `Complete` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:76` | `RaycastJob` | propriedade | `Owner` | public readonly | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:77` | `RaycastJob` | propriedade | `Target` | public readonly | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:83` | `RaycastJob` | propriedade | `TotalRaycasts` | public readonly | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:89` | `RaycastJob` | propriedade | `Mask` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:90` | `RaycastJob` | propriedade | `Hits` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:91` | `RaycastJob` | propriedade | `Commands` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:92` | `RaycastJob` | propriedade | `Handle` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:94` | `RaycastJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:112` | `RaycastJob` | campo | `OffsetCount` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:113` | `RaycastJob` | campo | `_IsScheduled` | private | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:114` | `RaycastJob` | campo | `Points` | internal | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:116` | `RaycastJob` | método | `CreateCommands` | private static | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:132` | `RaycastJob` | método | `CreateCommands` | private static | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:143` | `RaycastJob` | método | `CreateCommands` | private static | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:160` | `RaycastJob` | método | `CreateCommands` | private static | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:180` | `PathVisionJob` | construtor | `PathVisionJob` |  | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:192` | `PathVisionJob` | construtor | `PathVisionJob` |  | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:205` | `PathVisionJob` | propriedade | `Enemy` | public readonly | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:207` | `PathVisionJob` | propriedade | `Handle` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:208` | `PathVisionJob` | propriedade | `Hits` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:209` | `PathVisionJob` | propriedade | `Commands` | public | S02 §doc |
| `SAIN/Types/Jobs/RaycastJob.cs:211` | `PathVisionJob` | método | `Dispose` | public | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:14` | `ISainJob` | método | `Start` | public | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:16` | `ISainJob` | método | `Stop` | public | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:22` | `SainJobTemplate` | campo | `Name` | protected readonly | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:23` | `SainJobTemplate` | campo | `Looping` | protected readonly | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:24` | `SainJobTemplate` | campo | `LoopInterval` | protected readonly | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:25` | `SainJobTemplate` | campo | `Owner` | protected readonly | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:32` | `SainJobTemplate` | campo | `Coroutine` | protected | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:34` | `SainJobTemplate` | método | `Loop` | protected virtual | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:55` | `SainJobTemplate` | método | `PrimaryFunction` | protected virtual | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:60` | `SainJobTemplate` | método | `LoopCondition` | protected virtual | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:65` | `SainJobTemplate` | método | `CanProceed` | protected virtual | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:70` | `SainJobTemplate` | método | `Start` | public virtual | S02 §doc |
| `SAIN/Types/Jobs/SainJobTemplate.cs:87` | `SainJobTemplate` | método | `Stop` | public virtual | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs:8` | `RandomDir` | construtor | `RandomDir` |  | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs:15` | `RandomDir` | construtor | `RandomDir` |  | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs:22` | `RandomDir` | construtor | `RandomDir` |  | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs:29` | `RandomDir` | campo | `Direction` | public readonly | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs:30` | `RandomDir` | campo | `DirectionNormal` | public readonly | S02 §doc |
| `SAIN/Types/Jobs/VectorJobTypes.cs:31` | `RandomDir` | campo | `Magnitude` | public readonly | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:8` | `PredictivePositionSmoother` | campo | `_smoothedPosition` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:9` | `PredictivePositionSmoother` | campo | `_targetVelocity` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:10` | `PredictivePositionSmoother` | campo | `_currentVelocity` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:11` | `PredictivePositionSmoother` | campo | `_velocitySmoothing` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:12` | `PredictivePositionSmoother` | campo | `_initialized` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:15` | `PredictivePositionSmoother` | propriedade | `SmoothTime` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:17` | `PredictivePositionSmoother` | propriedade | `PredictionStrength` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:18` | `PredictivePositionSmoother` | propriedade | `VelocitySmoothTime` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:19` | `PredictivePositionSmoother` | propriedade | `MaxPredictionDistance` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:41` | `PredictivePositionSmoother` | método | `Initialize` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:57` | `PredictivePositionSmoother` | método | `Update` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:121` | `PredictivePositionSmoother` | método | `Snap` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:132` | `SmoothingDebugger` | campo | `player` | public | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:134` | `SmoothingDebugger` | campo | `_sphere1` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:135` | `SmoothingDebugger` | campo | `_line1` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:137` | `SmoothingDebugger` | campo | `_sphere2` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:138` | `SmoothingDebugger` | campo | `_line2` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:140` | `SmoothingDebugger` | campo | `_naiveSmoothedPosition` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:141` | `SmoothingDebugger` | campo | `_naiveSmoothedVelocity` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:143` | `SmoothingDebugger` | campo | `_positionSmoother` | private readonly | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:145` | `SmoothingDebugger` | método | `Awake` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:156` | `SmoothingDebugger` | método | `FixedUpdate` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:174` | `SmoothingDebugger` | método | `UpdatePositions` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:181` | `SmoothingDebugger` | método | `CreateLine` | private | S02 §doc |
| `SAIN/Types/PlayerSmoothing.cs:199` | `SmoothingDebugger` | método | `CreateSphere` | private | S02 §doc |
| `SAIN/Types/RotationTypes.cs:8` | `TurnSettings` | campo | `SmoothingValue` | public | S02 §doc |
| `SAIN/Types/RotationTypes.cs:11` | `TurnSettings` | campo | `MaxTurnSpeed` | public | S02 §doc |
| `SAIN/Types/RotationTypes.cs:15` | `TurnSettings` | campo | `SmoothingMode` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:7` | `BotTurnData` | campo | `CurrentLookDirection` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:8` | `BotTurnData` | campo | `NewTargetLookDirection` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:9` | `BotTurnData` | campo | `LastTargetLookDirection` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:10` | `BotTurnData` | campo | `TargetVelocity` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:11` | `BotTurnData` | campo | `TargetVelocityMagnitude` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:13` | `BotTurnData` | campo | `RandomSwayOffset` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:15` | `BotTurnData` | campo | `Config` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:25` | `SmoothTurnConfig` | campo | `SmoothingFactor` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:26` | `SmoothTurnConfig` | campo | `MaxAngularVelocity` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:27` | `SmoothTurnConfig` | campo | `ConvergenceBoost` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:28` | `SmoothTurnConfig` | campo | `MinPitch` | public | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:36` | `PredictiveLookSmoothing` | método | `UpdateSmoothedDirection` | public static | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:63` | `PredictiveLookSmoothing` | método | `UpdateTargetVelocity` | private static | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:95` | `PredictiveLookSmoothing` | método | `CalculateAdaptiveSmoothingFactor` | private static | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:107` | `PredictiveLookSmoothing` | campo | `CONVERGENCE_THRESHOLD` | const | S02 §doc |
| `SAIN/Types/predictivesmooth.cs:126` | `PredictiveLookSmoothing` | método | `SmoothTowardsTarget` | private static | S02 §doc |
