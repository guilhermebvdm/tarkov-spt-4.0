# Inventário — QuestingBots 0.11.0 — Q01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **68** · Linhas: **4116**
- Tipos: **72**
- Ocorrências de patch (atributos + alvos): **13**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **42**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttribute| Q01 | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs` | 211 | EnumeratorWithTimeLimi| Q01 | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs` | 97 | MethodWithTimeLimi| Q01 | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs` | 93 | GameCompatibilityCheckHelpe| Q01 | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs` | 77 | LoggingHelper| Q01 | Q01 §doc |
| `Client/Helpers/RecodableComponentHelpers.cs` | 66 | RecodableComponentHelper| Q01 | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs` | 88 | SemanticVersionHelper| Q01 | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs` | 140 | TarkovTypeHelper| Q01 | Q01 §doc |
| `Client/Helpers/UnityHelpers.cs` | 21 | UnityHelper| Q01 | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs` | 47 | AccessToolsLazyLoadField<Tin, Tout| Q01 | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs` | 52 | EnumeratorCollectio| Q01 | Q01 §doc |
| `Client/Models/JSONObject.cs` | 105 | JSONObject<T| Q01 | Q01 §doc |
| `Client/Models/SemanticVersionRange.cs` | 23 | SemanticVersionRang| Q01 | Q01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs` | 41 | BotsControllerInitPatc| Q01 | Q01 §doc |
| `Client/Patches/BotsControllerStopPatch.cs` | 63 | BotsControllerStopPatc| Q01 | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs` | 65 | MenuShowPatc| Q01 | Q01 §doc |
| `Client/Patches/ReturnToPoolPatch.cs` | 29 | ReturnToPoolPatc| Q01 | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs` | 67 | ServerRequestPatch, WaveInfoWithPScavFla| Q01 | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs` | 74 | TarkovInitPatc| Q01 | Q01 §doc |
| `Client/QuestingBotsPlugin.cs` | 207 | QuestingBotsPlugi| Q01 | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs` | 271 | TarkovMaps, BotTypeException, QuestingBotType, BotPathOverlayType, QuestingBotsPluginConfi| Q01 | Q01 §doc |
| `Client/Utils/ConfigUtil.cs` | 281 | ConfigUti| Q01 | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs` | 57 | EftAccessToolsUti| Q01 | Q01 §doc |
| `Client/Utils/LoggingUtil.cs` | 156 | LoggingUti| Q01 | Q01 §doc |
| `Shared/Configuration/AdjustPScavChanceConfig.cs` | 25 | AdjustPScavChanceConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs` | 27 | BotCapAdjustmentsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotPathingConfig.cs` | 27 | BotPathingConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs` | 60 | BotQuestingRequirementsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs` | 78 | BotQuestsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotSearchDistanceConfig.cs` | 27 | BotSearchDistanceConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs` | 57 | BotSpawnTypeConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs` | 57 | BotSpawnsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotTypeConfig.cs` | 30 | BotTypeConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BotTypeValueConfig.cs` | 30 | BotTypeValueConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs` | 30 | BrainLayerPrioritiesConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs` | 24 | BrainLayerPrioritiesOptionsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs` | 39 | BreakForLootingConfi| Q01 | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs` | 39 | DebugConfi| Q01 | Q01 §doc |
| `Shared/Configuration/DistanceAngleConfig.cs` | 24 | DistanceAngleConfi| Q01 | Q01 §doc |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs` | 24 | EftNewSpawnSystemAdjustmentsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs` | 33 | ExtractionRequirementsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs` | 54 | HearingSensorConfi| Q01 | Q01 §doc |
| `Shared/Configuration/LabyrinthQuestsConfig.cs` | 28 | LabyrinthQuestsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs` | 21 | LightkeeperIslandQuestsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs` | 30 | LimitInitialBossSpawnsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs` | 42 | MaxFollowerDistanceConfi| Q01 | Q01 §doc |
| `Shared/Configuration/MinMaxConfig.cs` | 70 | MinMaxConfi| Q01 | Q01 §doc |
| `Shared/Configuration/ModConfig.cs` | 39 | ModConfi| Q01 | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs` | 33 | PMCHostilityAdjustmentsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs` | 22 | PlayerScavBrainConversionChancesOverridesConfi| Q01 | Q01 §doc |
| `Shared/Configuration/QuestGenerationConfig.cs` | 30 | QuestGenerationConfi| Q01 | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs` | 51 | QuestSettingsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs` | 75 | QuestingConfi| Q01 | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs` | 36 | ScavRaidSettingsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs` | 24 | SearchTimeAfterCombatConfi| Q01 | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerErrorResponse.cs` | 15 | ServerErrorRespons| Q01 | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerResponse.cs` | 33 | ServerRespons| Q01 | Q01 §doc |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs` | 26 | TypedServerResponse<T| Q01 | Q01 §doc |
| `Shared/Configuration/SprintingLimitationsConfig.cs` | 30 | SprintingLimitationsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs` | 36 | StuckBotDetectionConfi| Q01 | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs` | 33 | StuckBotRemediesConfi| Q01 | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs` | 42 | UnlockingDoorsConfi| Q01 | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs` | 39 | ZoneAndItemPositionInfoConfi| Q01 | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs` | 95 | SharedConfigHelper| Q01 | Q01 §doc |
| `Shared/Helpers/SharedMathHelpers.cs` | 12 | SharedMathHelper| Q01 | Q01 §doc |
| `Shared/Helpers/SharedRouterHelpers.cs` | 19 | SharedRouterHelper| Q01 | Q01 §doc |
| `Shared/ModInfo.cs` | 29 | | Q01 | Q01 §doc |
| `Shared/Models/SerializableVector3.cs` | 41 | SerializableVector| Q01 | Q01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:12` | class | `EnumeratorWithTimeLimit` | internal | MethodWithTimeLimit | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:13` | class | `MethodWithTimeLimit` | internal abstract |  | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:12` | class | `GameCompatibilityCheckHelper` | public static |  | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:9` | class | `LoggingHelpers` | internal static |  | Q01 §doc |
| `Client/Helpers/RecodableComponentHelpers.cs:11` | class | `RecodableComponentHelpers` | public static |  | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:9` | class | `SemanticVersionHelpers` | public static |  | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:10` | class | `TarkovTypeHelpers` | public static |  | Q01 §doc |
| `Client/Helpers/UnityHelpers.cs:9` | class | `UnityHelpers` | public static |  | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs:9` | class | `AccessToolsLazyLoadField<Tin, Tout>` | public |  | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:10` | class | `EnumeratorCollection` | public | IEnumerator, IDisposable, IEnumerator<object> | Q01 §doc |
| `Client/Models/JSONObject.cs:14` | class | `JSONObject<T>` | public abstract |  | Q01 §doc |
| `Client/Models/SemanticVersionRange.cs:8` | class | `SemanticVersionRange` | public |  | Q01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:14` | class | `BotsControllerInitPatch` | public | ModulePatch | Q01 §doc |
| `Client/Patches/BotsControllerStopPatch.cs:15` | class | `BotsControllerStopPatch` | public | ModulePatch | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:15` | class | `MenuShowPatch` | public | ModulePatch | Q01 §doc |
| `Client/Patches/ReturnToPoolPatch.cs:9` | class | `ReturnToPoolPatch` | internal | ModulePatch | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:17` | class | `ServerRequestPatch` | internal | ModulePatch | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:55` | class | `WaveInfoWithPScavFlag` | internal | WaveInfoClass | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs:20` | class | `TarkovInitPatch` | public | ModulePatch | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:24` | class | `QuestingBotsPlugin` | public | BaseUnityPlugin | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:17` | enum | `TarkovMaps` | public |  | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:35` | enum | `BotTypeException` | public |  | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:47` | enum | `QuestingBotType` | public |  | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:57` | enum | `BotPathOverlayType` | public |  | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:66` | class | `QuestingBotsPluginConfig` | public static |  | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:18` | class | `ConfigUtil` | internal |  | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:11` | class | `EftAccessToolsUtil` | public |  | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:9` | class | `LoggingUtil` | internal |  | Q01 §doc |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:12` | class | `AdjustPScavChanceConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:11` | class | `BotCapAdjustmentsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotPathingConfig.cs:11` | class | `BotPathingConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:11` | class | `BotQuestingRequirementsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:11` | class | `BotQuestsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotSearchDistanceConfig.cs:11` | class | `BotSearchDistanceConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:11` | class | `BotSpawnTypeConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:11` | class | `BotSpawnsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotTypeConfig.cs:11` | class | `BotTypeConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BotTypeValueConfig.cs:11` | class | `BotTypeValueConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:11` | class | `BrainLayerPrioritiesConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:11` | class | `BrainLayerPrioritiesOptionsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:11` | class | `BreakForLootingConfig` | public |  | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:11` | class | `DebugConfig` | public |  | Q01 §doc |
| `Shared/Configuration/DistanceAngleConfig.cs:11` | class | `DistanceAngleConfig` | public |  | Q01 §doc |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:11` | class | `EftNewSpawnSystemAdjustmentsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:11` | class | `ExtractionRequirementsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:11` | class | `HearingSensorConfig` | public |  | Q01 §doc |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:9` | class | `LabyrinthQuestsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs:11` | class | `LightkeeperIslandQuestsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:11` | class | `LimitInitialBossSpawnsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:11` | class | `MaxFollowerDistanceConfig` | public |  | Q01 §doc |
| `Shared/Configuration/MinMaxConfig.cs:11` | class | `MinMaxConfig` | public |  | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:11` | class | `ModConfig` | public |  | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:11` | class | `PMCHostilityAdjustmentsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:9` | class | `PlayerScavBrainConversionChancesOverridesConfig` | public |  | Q01 §doc |
| `Shared/Configuration/QuestGenerationConfig.cs:11` | class | `QuestGenerationConfig` | public |  | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:11` | class | `QuestSettingsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:11` | class | `QuestingConfig` | public |  | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:11` | class | `ScavRaidSettingsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:11` | class | `SearchTimeAfterCombatConfig` | public |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerErrorResponse.cs:7` | class | `ServerErrorResponse` | public | ServerResponse | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:12` | class | `ServerResponse` | public |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:7` | class | `TypedServerResponse<T>` | public | ServerResponse | Q01 §doc |
| `Shared/Configuration/SprintingLimitationsConfig.cs:11` | class | `SprintingLimitationsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:11` | class | `StuckBotDetectionConfig` | public |  | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs:11` | class | `StuckBotRemediesConfig` | public |  | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:11` | class | `UnlockingDoorsConfig` | public |  | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:12` | class | `ZoneAndItemPositionInfoConfig` | public |  | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs:11` | class | `SharedConfigHelpers` | public static |  | Q01 §doc |
| `Shared/Helpers/SharedMathHelpers.cs:7` | class | `SharedMathHelpers` | public static |  | Q01 §doc |
| `Shared/Helpers/SharedRouterHelpers.cs:7` | class | `SharedRouterHelpers` | public static |  | Q01 §doc |
| `Shared/Models/SerializableVector3.cs:9` | class | `SerializableVector3` | public |  | Q01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/Models/AccessToolsLazyLoadField.cs:25` | `AccessToolsLazyLoadField` | alvo | `AccessTools.Field(typeof(Tin), _fieldName) ?? throw new MissingFieldException(typeof(Tin).FullName, _fieldName)` | Q01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:18` | `BotsControllerInitPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.Init), BindingFlags.Public \| BindingFlags.Instance)` | Q01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:21` | `BotsControllerInitPatch` | atributo | `[PatchPostfix]` | Q01 §doc |
| `Client/Patches/BotsControllerStopPatch.cs:19` | `BotsControllerStopPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.StopGettingInfo), BindingFlags.Public \| BindingFlags.Instance)` | Q01 §doc |
| `Client/Patches/BotsControllerStopPatch.cs:22` | `BotsControllerStopPatch` | atributo | `[PatchPostfix]` | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:22` | `MenuShowPatch` | alvo | `typeof(MenuScreen).GetMethods().First(m => m.Name == nameof(MenuScreen.Show))` | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:25` | `MenuShowPatch` | atributo | `[PatchPostfix]` | Q01 §doc |
| `Client/Patches/ReturnToPoolPatch.cs:13` | `ReturnToPoolPatch` | alvo | `typeof(AssetPoolObject).GetMethod(nameof(AssetPoolObject.ReturnToPool), new Type[] { typeof(GameObject), typeof(bool) })` | Q01 §doc |
| `Client/Patches/ReturnToPoolPatch.cs:16` | `ReturnToPoolPatch` | atributo | `[PatchPrefix]` | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:28` | `ServerRequestPatch` | alvo | `.GetMethod(methodName, BindingFlags.Public \| BindingFlags.Static)` | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:31` | `ServerRequestPatch` | atributo | `[PatchPrefix]` | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs:24` | `TarkovInitPatch` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.Init), BindingFlags.Public \| BindingFlags.Instance)` | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs:27` | `TarkovInitPatch` | atributo | `[PatchPostfix]` | Q01 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Client/QuestingBotsPluginConfig.cs:123` | `QuestingBotsPluginConfig` | `QuestingEnabled = Config.Bind("Main", "Enable Questing",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:125` | `QuestingBotsPluginConfig` | `ShowSpawnDebugMessages = Config.Bind("Main", "Show Debug Messages for Spawning",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:127` | `QuestingBotsPluginConfig` | `ShowHostilityDebugMessages = Config.Bind("Main", "Show Debug Messages for Bot Hostilities",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:129` | `QuestingBotsPluginConfig` | `SprintingEnabled = Config.Bind("Main", "Allow Bots to Sprint while Questing",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:131` | `QuestingBotsPluginConfig` | `MinSprintingDistance = Config.Bind("Main", "Sprinting Distance Limit from Objectives (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:136` | `QuestingBotsPluginConfig` | `ScavLimitsEnabled = Config.Bind("Scav Spawn Restrictions", "Enable Scav Spawn Restrictions",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:138` | `QuestingBotsPluginConfig` | `ScavSpawningExclusionRadiusMapFraction = Config.Bind("Scav Spawn Restrictions", "Map Fraction for Scav Spawning Exclusion Radius",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:140` | `QuestingBotsPluginConfig` | `ScavSpawnRateLimit = Config.Bind("Scav Spawn Restrictions", "Permitted Scav Spawn Rate",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:142` | `QuestingBotsPluginConfig` | `ScavSpawnLimitThreshold = Config.Bind("Scav Spawn Restrictions", "Threshold for Scav Spawn Rate Limit",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:144` | `QuestingBotsPluginConfig` | `ScavMaxAliveLimit = Config.Bind("Scav Spawn Restrictions", "Max Alive Scavs",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:151` | `QuestingBotsPluginConfig` | `SleepingEnabled = Config.Bind("AI Limiter", "Enable AI Limiting",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:153` | `QuestingBotsPluginConfig` | `SleepingEnabledForQuestingBots = Config.Bind("AI Limiter", "Enable AI Limiting for Bots That Are Questing",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:155` | `QuestingBotsPluginConfig` | `MapsToAllowSleepingForQuestingBots = Config.Bind("AI Limiter", "Maps to Allow AI Limiting for Bots That Are Questing",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:157` | `QuestingBotsPluginConfig` | `SleeplessBotTypes = Config.Bind("AI Limiter", "Bot Types that Cannot be Disabled",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:159` | `QuestingBotsPluginConfig` | `MinBotsToEnableSleeping = Config.Bind("AI Limiter", "Min Bots to Enable AI Limiting",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:161` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToQuestingBots = Config.Bind("AI Limiter", "Distance from Bots That Are Questing (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:164` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansGlobal = Config.Bind("AI Limiter", "Distance from Human Players (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:166` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansCustoms = Config.Bind("AI Limiter", "Distance from Human Players on Customs (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:168` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansFactory = Config.Bind("AI Limiter", "Distance from Human Players on Factory (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:170` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansInterchange = Config.Bind("AI Limiter", "Distance from Human Players on Interchange (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:172` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansLabs = Config.Bind("AI Limiter", "Distance from Human Players on Labs (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:174` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansLighthouse = Config.Bind("AI Limiter", "Distance from Human Players on Lighthouse (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:176` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansReserve = Config.Bind("AI Limiter", "Distance from Human Players on Reserve (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:178` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansShoreline = Config.Bind("AI Limiter", "Distance from Human Players on Shoreline (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:180` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansStreets = Config.Bind("AI Limiter", "Distance from Human Players on Streets (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:182` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansWoods = Config.Bind("AI Limiter", "Distance from Human Players on Woods (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:184` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansGroundZero = Config.Bind("AI Limiter", "Distance from Human Players on GroundZero (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:186` | `QuestingBotsPluginConfig` | `SleepingMinDistanceToHumansLabyrinth = Config.Bind("AI Limiter", "Distance from Human Players on Labyrinth (m)",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:189` | `QuestingBotsPluginConfig` | `ShowBotInfoOverlays = Config.Bind("Debug", "Show Bot Info Overlays",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:191` | `QuestingBotsPluginConfig` | `ShowBotPathOverlays = Config.Bind("Debug", "Show Bot Path Overlays",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:193` | `QuestingBotsPluginConfig` | `ShowBotPathVisualizations = Config.Bind("Debug", "Show Bot Path Visualizations",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:195` | `QuestingBotsPluginConfig` | `BotPathOverlayTypes = Config.Bind("Debug", "Bot Path Overlay Types",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:197` | `QuestingBotsPluginConfig` | `ShowQuestInfoOverlays = Config.Bind("Debug", "Show Quest Info Overlays",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:199` | `QuestingBotsPluginConfig` | `ShowQuestInfoForSpawnSearchQuests = Config.Bind("Debug", "Show Quest Info for Spawn-Search Quests",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:201` | `QuestingBotsPluginConfig` | `QuestOverlayMaxDistance = Config.Bind("Debug", "Max Distance (m) to Show Quest Info",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:203` | `QuestingBotsPluginConfig` | `QuestOverlayFontSize = Config.Bind("Debug", "Font Size for Quest Info",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:205` | `QuestingBotsPluginConfig` | `BotFilter = Config.Bind("Debug", "Bot Filter",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:209` | `QuestingBotsPluginConfig` | `EnableBenchmarking = Config.Bind("Debug", "Enable Performance Benchmarking",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:213` | `QuestingBotsPluginConfig` | `CreateQuestLocations = Config.Bind("Custom Quest Locations", "Enable Quest Location Saving",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:215` | `QuestingBotsPluginConfig` | `ShowCurrentLocation = Config.Bind("Custom Quest Locations", "Display Current Location",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:217` | `QuestingBotsPluginConfig` | `QuestLocationName = Config.Bind("Custom Quest Locations", "Quest Location Name",` | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:219` | `QuestingBotsPluginConfig` | `StoreQuestLocationKey = Config.Bind("Custom Quest Locations", "Store New Quest Location",` | Q01 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Client/QuestingBotsPlugin.cs:17` | `[BepInIncompatibility("com.pandahhcorp.aidisabler")]` | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:18` | `[BepInIncompatibility("com.dvize.AILimit")]` | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:19` | `[BepInIncompatibility("com.janky.phobos")]` | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:20` | `[BepInIncompatibility("com.chazut.orbit")]` | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:21` | `[BepInDependency("xyz.drakia.waypoints", "1.8.2")]` | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:22` | `[BepInDependency("xyz.drakia.bigbrain", "1.4.0")]` | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:23` | `[BepInPlugin(ModInfo.GUID, ModInfo.MODNAME, ModInfo.MOD_VERSION)]` | Q01 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Client/ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:45` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:85` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:90` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:95` | `ConfigurationManagerAttributes` | campo | `Category` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:100` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:105` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:111` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:117` | `ConfigurationManagerAttributes` | campo | `Description` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:122` | `ConfigurationManagerAttributes` | campo | `DispName` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:128` | `ConfigurationManagerAttributes` | campo | `Order` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:133` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:138` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:143` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | Q01 §doc |
| `Client/ConfigurationManagerAttributes.cs:148` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:14` | `EnumeratorWithTimeLimit` | construtor | `EnumeratorWithTimeLimit` |  | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:19` | `EnumeratorWithTimeLimit` | método | `Reset` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:33` | `EnumeratorWithTimeLimit` | método | `Run` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:40` | `EnumeratorWithTimeLimit` | método | `Run` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:47` | `EnumeratorWithTimeLimit` | método | `Run` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:54` | `EnumeratorWithTimeLimit` | método | `Repeat` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:60` | `EnumeratorWithTimeLimit` | método | `Repeat` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:67` | `EnumeratorWithTimeLimit` | método | `Repeat` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:74` | `EnumeratorWithTimeLimit` | método | `WaitForCondition` | public | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:112` | `EnumeratorWithTimeLimit` | método | `Run_Internal` | private | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:151` | `EnumeratorWithTimeLimit` | método | `Repeat_Internal` | private | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:182` | `EnumeratorWithTimeLimit` | método | `Run_Internal_Init` | private | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:197` | `EnumeratorWithTimeLimit` | método | `Run_Internal_End` | private | Q01 §doc |
| `Client/CoroutineExtensions/EnumeratorWithTimeLimit.cs:205` | `EnumeratorWithTimeLimit` | método | `Abort` | public | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:15` | `MethodWithTimeLimit` | propriedade | `MethodName` | public | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:16` | `MethodWithTimeLimit` | propriedade | `IsRunning` | public | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:17` | `MethodWithTimeLimit` | propriedade | `IsCompleted` | public | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:19` | `MethodWithTimeLimit` | campo | `cycleTimes` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:20` | `MethodWithTimeLimit` | campo | `cycleTimer` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:21` | `MethodWithTimeLimit` | campo | `jobTimer` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:22` | `MethodWithTimeLimit` | campo | `maxTimePerIteration` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:23` | `MethodWithTimeLimit` | campo | `stopRequested` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:24` | `MethodWithTimeLimit` | campo | `hadToWait` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:26` | `MethodWithTimeLimit` | construtor | `MethodWithTimeLimit` |  | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:31` | `MethodWithTimeLimit` | método | `SetMethodName` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:44` | `MethodWithTimeLimit` | método | `WaitForNextFrame` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:57` | `MethodWithTimeLimit` | método | `FinishedWaitingForFrames` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:66` | `MethodWithTimeLimit` | método | `AbortWaitingForFrames` | protected | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:75` | `MethodWithTimeLimit` | método | `messageTextPrefix` | private | Q01 §doc |
| `Client/CoroutineExtensions/MethodWithTimeLimit.cs:92` | `MethodWithTimeLimit` | método | `messageTextSuffix` | private | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:14` | `GameCompatibilityCheckHelper` | campo | `sptCommonAssemblyName` | private static readonly | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:16` | `GameCompatibilityCheckHelper` | método | `GetSPTVersionString` | public static | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:35` | `GameCompatibilityCheckHelper` | método | `IsSPTWithinVersionRange` | public static | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:50` | `GameCompatibilityCheckHelper` | método | `IsSPTWithinVersionRange` | public static | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:67` | `GameCompatibilityCheckHelper` | método | `IsCompatible` | public static | Q01 §doc |
| `Client/Helpers/GameCompatibilityCheckHelper.cs:81` | `GameCompatibilityCheckHelper` | método | `IsNvidiaReflexEnabled` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:11` | `LoggingHelpers` | método | `GetText` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:12` | `LoggingHelpers` | método | `GetText` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:13` | `LoggingHelpers` | método | `GetText` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:15` | `LoggingHelpers` | método | `GetFullName` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:16` | `LoggingHelpers` | método | `GetFullName` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:18` | `LoggingHelpers` | método | `GetText` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:28` | `LoggingHelpers` | método | `GetText` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:38` | `LoggingHelpers` | método | `GetText` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:48` | `LoggingHelpers` | método | `GetFullName` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:50` | `LoggingHelpers` | método | `GetFullName` | public static | Q01 §doc |
| `Client/Helpers/LoggingHelpers.cs:67` | `LoggingHelpers` | método | `Abbreviate` | public static | Q01 §doc |
| `Client/Helpers/RecodableComponentHelpers.cs:13` | `RecodableComponentHelpers` | campo | `lightkeeperTraderId` | private static | Q01 §doc |
| `Client/Helpers/RecodableComponentHelpers.cs:15` | `RecodableComponentHelpers` | método | `HasAGreenOrYellowDSP` | public static | Q01 §doc |
| `Client/Helpers/RecodableComponentHelpers.cs:32` | `RecodableComponentHelpers` | método | `TryReduceLightkeeperStanding` | public static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:11` | `SemanticVersionHelpers` | método | `ParseRange` | public static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:64` | `SemanticVersionHelpers` | método | `TokenizeRange` | private static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:80` | `SemanticVersionHelpers` | método | `NextRevision` | private static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:81` | `SemanticVersionHelpers` | método | `NextBuild` | private static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:82` | `SemanticVersionHelpers` | método | `NextMinor` | private static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:83` | `SemanticVersionHelpers` | método | `NextMajor` | private static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:85` | `SemanticVersionHelpers` | método | `Min` | private static | Q01 §doc |
| `Client/Helpers/SemanticVersionHelpers.cs:86` | `SemanticVersionHelpers` | método | `Max` | private static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:12` | `TarkovTypeHelpers` | método | `FindTargetTypeByMethod` | public static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:26` | `TarkovTypeHelpers` | método | `FindTargetTypeByMethod` | public static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:40` | `TarkovTypeHelpers` | método | `FindTargetTypeByField` | public static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:54` | `TarkovTypeHelpers` | método | `IsUnmapped` | public static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:66` | `TarkovTypeHelpers` | método | `HasAllParameterTypes` | public static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:81` | `TarkovTypeHelpers` | método | `HasAllParameterTypesInOrder` | public static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:101` | `TarkovTypeHelpers` | método | `findTargetType_Internal` | private static | Q01 §doc |
| `Client/Helpers/TarkovTypeHelpers.cs:115` | `TarkovTypeHelpers` | método | `getTypeObjects` | private static | Q01 §doc |
| `Client/Helpers/UnityHelpers.cs:11` | `UnityHelpers` | método | `ToUnityVector3` | public static | Q01 §doc |
| `Client/Helpers/UnityHelpers.cs:16` | `UnityHelpers` | método | `ToSerializableVector3` | public static | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs:11` | `AccessToolsLazyLoadField` | campo | `_fieldName` | private | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs:12` | `AccessToolsLazyLoadField` | campo | `_defaultValue` | private | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs:13` | `AccessToolsLazyLoadField` | campo | `_fieldInfo` | private | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs:15` | `AccessToolsLazyLoadField` | construtor | `AccessToolsLazyLoadField` |  | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs:21` | `AccessToolsLazyLoadField` | método | `GetFieldInfo` | private | Q01 §doc |
| `Client/Models/AccessToolsLazyLoadField.cs:31` | `AccessToolsLazyLoadField` | método | `GetValue` | public | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:12` | `EnumeratorCollection` | campo | `modifiedEnumerator` | private | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:13` | `EnumeratorCollection` | campo | `originalEnumerator` | private | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:14` | `EnumeratorCollection` | campo | `prefixEnumerator` | private | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:15` | `EnumeratorCollection` | campo | `suffixEnumerator` | private | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:17` | `EnumeratorCollection` | construtor | `EnumeratorCollection` |  | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:28` | `EnumeratorCollection` | método | `MoveNext` | public | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:39` | `EnumeratorCollection` | método | `combineEnumerators` | private | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:47` | `EnumeratorCollection` | método | `Dispose` | public | Q01 §doc |
| `Client/Models/EnumeratorCollection.cs:50` | `EnumeratorCollection` | método | `Reset` | public | Q01 §doc |
| `Client/Models/JSONObject.cs:16` | `JSONObject` | propriedade | `DefaultPropertySearchBindingFlags` | public static | Q01 §doc |
| `Client/Models/JSONObject.cs:18` | `JSONObject` | método | `UpdateJSONProperties` | public | Q01 §doc |
| `Client/Models/JSONObject.cs:23` | `JSONObject` | método | `UpdateJSONProperties` | public | Q01 §doc |
| `Client/Models/JSONObject.cs:31` | `JSONObject` | método | `UpdateJSONProperty` | public | Q01 §doc |
| `Client/Models/JSONObject.cs:36` | `JSONObject` | método | `UpdateJSONProperty` | public | Q01 §doc |
| `Client/Models/SemanticVersionRange.cs:10` | `SemanticVersionRange` | propriedade | `MinVersion` | public | Q01 §doc |
| `Client/Models/SemanticVersionRange.cs:11` | `SemanticVersionRange` | propriedade | `MaxVersion` | public | Q01 §doc |
| `Client/Models/SemanticVersionRange.cs:13` | `SemanticVersionRange` | construtor | `SemanticVersionRange` |  | Q01 §doc |
| `Client/Models/SemanticVersionRange.cs:19` | `SemanticVersionRange` | método | `Parse` | public static | Q01 §doc |
| `Client/Models/SemanticVersionRange.cs:21` | `SemanticVersionRange` | método | `ToString` | public override | Q01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:16` | `BotsControllerInitPatch` | método | `GetTargetMethod` | protected override | Q01 §doc |
| `Client/Patches/BotsControllerInitPatch.cs:22` | `BotsControllerInitPatch` | método | `PatchPostfix` | protected static | Q01 §doc |
| `Client/Patches/BotsControllerStopPatch.cs:17` | `BotsControllerStopPatch` | método | `GetTargetMethod` | protected override | Q01 §doc |
| `Client/Patches/BotsControllerStopPatch.cs:23` | `BotsControllerStopPatch` | método | `PatchPostfix` | protected static | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:17` | `MenuShowPatch` | campo | `_displayedReflexWarning` | private static | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:19` | `MenuShowPatch` | método | `GetTargetMethod` | protected override | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:26` | `MenuShowPatch` | método | `PatchPostfix` | protected static | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:34` | `MenuShowPatch` | método | `shouldShowNvidiaReflexWarning` | private static | Q01 §doc |
| `Client/Patches/MenuShowPatch.cs:56` | `MenuShowPatch` | método | `showNvidiaReflexWarning` | private static | Q01 §doc |
| `Client/Patches/ReturnToPoolPatch.cs:11` | `ReturnToPoolPatch` | método | `GetTargetMethod` | protected override | Q01 §doc |
| `Client/Patches/ReturnToPoolPatch.cs:17` | `ReturnToPoolPatch` | método | `PatchPrefix` | protected static | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:19` | `ServerRequestPatch` | campo | `botGenerationEndpoint` | private static readonly | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:21` | `ServerRequestPatch` | método | `GetTargetMethod` | protected override | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:32` | `ServerRequestPatch` | método | `PatchPrefix` | protected static | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:43` | `ServerRequestPatch` | método | `AddPScavFlagsToWaves` | private static | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:59` | `WaveInfoWithPScavFlag` | campo | `GeneratePScav` | public | Q01 §doc |
| `Client/Patches/ServerRequestPatch.cs:61` | `WaveInfoWithPScavFlag` | construtor | `WaveInfoWithPScavFlag` |  | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs:22` | `TarkovInitPatch` | método | `GetTargetMethod` | protected override | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs:28` | `TarkovInitPatch` | método | `PatchPostfix` | protected static | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs:39` | `TarkovInitPatch` | método | `checkSPTVersion` | private static | Q01 §doc |
| `Client/Patches/TarkovInitPatch.cs:56` | `TarkovInitPatch` | método | `addQuestingBotsBrainLayers` | private static | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:26` | `QuestingBotsPlugin` | método | `Awake` | protected | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:47` | `QuestingBotsPlugin` | método | `EnableMod` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:70` | `QuestingBotsPlugin` | método | `EnableCommonPatches` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:86` | `QuestingBotsPlugin` | método | `EnableLighthousePatches` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:93` | `QuestingBotsPlugin` | método | `EnableLabyrinthPatches` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:103` | `QuestingBotsPlugin` | método | `EnableDebugPatches` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:119` | `QuestingBotsPlugin` | método | `AddBenchmarkingPatches` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:125` | `QuestingBotsPlugin` | método | `EnableSpawningPatches` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:163` | `QuestingBotsPlugin` | método | `RegisterBotGenerators` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:182` | `QuestingBotsPlugin` | método | `EnablePlayerScavGenerationPatches` | private | Q01 §doc |
| `Client/QuestingBotsPlugin.cs:192` | `QuestingBotsPlugin` | método | `ShouldEnablePlayerScavGenerationPatches` | private | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:68` | `QuestingBotsPluginConfig` | campo | `TarkovMapIDToEnum` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:69` | `QuestingBotsPluginConfig` | campo | `ExceptionFlagForWildSpawnType` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:71` | `QuestingBotsPluginConfig` | campo | `QuestingEnabled` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:72` | `QuestingBotsPluginConfig` | campo | `ShowSpawnDebugMessages` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:73` | `QuestingBotsPluginConfig` | campo | `ShowHostilityDebugMessages` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:74` | `QuestingBotsPluginConfig` | campo | `SprintingEnabled` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:75` | `QuestingBotsPluginConfig` | campo | `MinSprintingDistance` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:77` | `QuestingBotsPluginConfig` | campo | `ScavLimitsEnabled` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:78` | `QuestingBotsPluginConfig` | campo | `ScavSpawningExclusionRadiusMapFraction` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:79` | `QuestingBotsPluginConfig` | campo | `ScavSpawnRateLimit` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:80` | `QuestingBotsPluginConfig` | campo | `ScavSpawnLimitThreshold` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:81` | `QuestingBotsPluginConfig` | campo | `ScavMaxAliveLimit` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:83` | `QuestingBotsPluginConfig` | campo | `SleepingEnabled` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:84` | `QuestingBotsPluginConfig` | campo | `SleepingEnabledForQuestingBots` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:85` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansGlobal` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:86` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansCustoms` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:87` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansFactory` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:88` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansInterchange` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:89` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansLabs` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:90` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansLighthouse` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:91` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansReserve` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:92` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansShoreline` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:93` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansStreets` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:94` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansWoods` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:95` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansGroundZero` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:96` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToHumansLabyrinth` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:97` | `QuestingBotsPluginConfig` | campo | `SleepingMinDistanceToQuestingBots` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:98` | `QuestingBotsPluginConfig` | campo | `MapsToAllowSleepingForQuestingBots` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:99` | `QuestingBotsPluginConfig` | campo | `SleeplessBotTypes` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:100` | `QuestingBotsPluginConfig` | campo | `MinBotsToEnableSleeping` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:102` | `QuestingBotsPluginConfig` | campo | `ShowBotInfoOverlays` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:103` | `QuestingBotsPluginConfig` | campo | `ShowBotPathOverlays` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:104` | `QuestingBotsPluginConfig` | campo | `ShowBotPathVisualizations` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:105` | `QuestingBotsPluginConfig` | campo | `BotPathOverlayTypes` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:106` | `QuestingBotsPluginConfig` | campo | `ShowQuestInfoOverlays` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:107` | `QuestingBotsPluginConfig` | campo | `ShowQuestInfoForSpawnSearchQuests` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:108` | `QuestingBotsPluginConfig` | campo | `QuestOverlayFontSize` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:109` | `QuestingBotsPluginConfig` | campo | `QuestOverlayMaxDistance` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:110` | `QuestingBotsPluginConfig` | campo | `BotFilter` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:111` | `QuestingBotsPluginConfig` | campo | `EnableBenchmarking` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:113` | `QuestingBotsPluginConfig` | campo | `CreateQuestLocations` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:114` | `QuestingBotsPluginConfig` | campo | `ShowCurrentLocation` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:115` | `QuestingBotsPluginConfig` | campo | `QuestLocationName` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:116` | `QuestingBotsPluginConfig` | campo | `StoreQuestLocationKey` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:118` | `QuestingBotsPluginConfig` | método | `BuildConfigOptions` | public static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:223` | `QuestingBotsPluginConfig` | método | `indexMapIDs` | private static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:240` | `QuestingBotsPluginConfig` | método | `indexWildSpawnTypeExceptions` | private static | Q01 §doc |
| `Client/QuestingBotsPluginConfig.cs:256` | `QuestingBotsPluginConfig` | método | `addBrainsToExceptions` | private static | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:20` | `ConfigUtil` | campo | `_currentConfig` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:34` | `ConfigUtil` | campo | `_currentUsecChance` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:48` | `ConfigUtil` | campo | `_scavRaidSettings` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:62` | `ConfigUtil` | campo | `_serializerSettings` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:76` | `ConfigUtil` | construtor | `ConfigUtil` |  | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:78` | `ConfigUtil` | método | `findSerializerSettings` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:93` | `ConfigUtil` | método | `GetConfig` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:107` | `ConfigUtil` | método | `GetUSECChance` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:119` | `ConfigUtil` | método | `GetScavRaidSettings` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:129` | `ConfigUtil` | método | `GetAllQuestTemplates` | public | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:139` | `ConfigUtil` | método | `GetEFTQuestSettings` | public | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:149` | `ConfigUtil` | método | `GetZoneAndItemPositions` | public | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:159` | `ConfigUtil` | método | `GetCustomQuests` | public | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:200` | `ConfigUtil` | método | `GetJson` | private | Q01 §doc |
| `Client/Utils/ConfigUtil.cs:237` | `ConfigUtil` | método | `TryDeserializeObject` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:13` | `EftAccessToolsUtil` | campo | `triggerZoneTriggerId` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:14` | `EftAccessToolsUtil` | campo | `handlerTriggerStateTriggerId` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:15` | `EftAccessToolsUtil` | campo | `handlerEffectTriggerId` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:17` | `EftAccessToolsUtil` | campo | `handlerPlaySoundAdvancedPlayTrigger` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:19` | `EftAccessToolsUtil` | campo | `handlerTriggerStateControlledTriggerId` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:21` | `EftAccessToolsUtil` | campo | `handlerEffectEffects` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:23` | `EftAccessToolsUtil` | campo | `botsEventId` | private | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:25` | `EftAccessToolsUtil` | construtor | `EftAccessToolsUtil` |  | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:40` | `EftAccessToolsUtil` | método | `GetTriggerId` | public | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:41` | `EftAccessToolsUtil` | método | `GetTriggerId` | public | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:42` | `EftAccessToolsUtil` | método | `GetTriggerId` | public | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:44` | `EftAccessToolsUtil` | método | `GetPlayTriggerId` | public | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:46` | `EftAccessToolsUtil` | método | `GetControlledTriggerId` | public | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:48` | `EftAccessToolsUtil` | método | `GetEffects` | public | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:50` | `EftAccessToolsUtil` | método | `GetBotsEventId` | public | Q01 §doc |
| `Client/Utils/EftAccessToolsUtil.cs:51` | `EftAccessToolsUtil` | método | `GetBotsEventId` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:11` | `LoggingUtil` | campo | `MOD_RELATIVE_PATH` | public const | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:13` | `LoggingUtil` | campo | `_logger` | private | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:15` | `LoggingUtil` | campo | `_loggingPath` | private | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:29` | `LoggingUtil` | método | `GetLoggingPath` | private | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:37` | `LoggingUtil` | construtor | `LoggingUtil` |  | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:42` | `LoggingUtil` | método | `LogDebug` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:52` | `LoggingUtil` | método | `LogInfo` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:62` | `LoggingUtil` | método | `LogWarning` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:72` | `LoggingUtil` | método | `LogError` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:82` | `LoggingUtil` | método | `LogDebugToServerConsole` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:88` | `LoggingUtil` | método | `LogInfoToServerConsole` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:94` | `LoggingUtil` | método | `LogWarningToServerConsole` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:100` | `LoggingUtil` | método | `LogErrorToServerConsole` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:106` | `LoggingUtil` | método | `CreateLogFile` | public | Q01 §doc |
| `Client/Utils/LoggingUtil.cs:127` | `LoggingUtil` | método | `AppendQuestLocationToCurrentLogFile` | public | Q01 §doc |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:15` | `AdjustPScavChanceConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:18` | `AdjustPScavChanceConfig` | propriedade | `ChanceVsTimeRemainingFraction` | public | Q01 §doc |
| `Shared/Configuration/AdjustPScavChanceConfig.cs:20` | `AdjustPScavChanceConfig` | construtor | `AdjustPScavChanceConfig` |  | Q01 §doc |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:14` | `BotCapAdjustmentsConfig` | propriedade | `UseEFTBotCaps` | public | Q01 §doc |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:17` | `BotCapAdjustmentsConfig` | propriedade | `OnlyDecreaseBotCaps` | public | Q01 §doc |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:20` | `BotCapAdjustmentsConfig` | propriedade | `MapSpecificAdjustments` | public | Q01 §doc |
| `Shared/Configuration/BotCapAdjustmentsConfig.cs:22` | `BotCapAdjustmentsConfig` | construtor | `BotCapAdjustmentsConfig` |  | Q01 §doc |
| `Shared/Configuration/BotPathingConfig.cs:14` | `BotPathingConfig` | propriedade | `MaxStartPositionDiscrepancy` | public | Q01 §doc |
| `Shared/Configuration/BotPathingConfig.cs:17` | `BotPathingConfig` | propriedade | `IncompletePathRetryInterval` | public | Q01 §doc |
| `Shared/Configuration/BotPathingConfig.cs:20` | `BotPathingConfig` | propriedade | `DisableEFTLocalAvoidance` | public | Q01 §doc |
| `Shared/Configuration/BotPathingConfig.cs:22` | `BotPathingConfig` | construtor | `BotPathingConfig` |  | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:14` | `BotQuestingRequirementsConfig` | propriedade | `ExcludeBotsByLevel` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:17` | `BotQuestingRequirementsConfig` | propriedade | `RepeatQuestDelay` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:20` | `BotQuestingRequirementsConfig` | propriedade | `MaxTimePerQuest` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:23` | `BotQuestingRequirementsConfig` | propriedade | `MinHydration` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:26` | `BotQuestingRequirementsConfig` | propriedade | `MinEnergy` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:29` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthHead` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:32` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthChest` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:35` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthStomach` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:38` | `BotQuestingRequirementsConfig` | propriedade | `MinHealthLegs` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:41` | `BotQuestingRequirementsConfig` | propriedade | `MaxOverweightPercentage` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:44` | `BotQuestingRequirementsConfig` | propriedade | `SearchTimeAfterCombat` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:47` | `BotQuestingRequirementsConfig` | propriedade | `HearingSensor` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:50` | `BotQuestingRequirementsConfig` | propriedade | `BreakForLooting` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:53` | `BotQuestingRequirementsConfig` | propriedade | `MaxFollowerDistance` | public | Q01 §doc |
| `Shared/Configuration/BotQuestingRequirementsConfig.cs:55` | `BotQuestingRequirementsConfig` | construtor | `BotQuestingRequirementsConfig` |  | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:14` | `BotQuestsConfig` | propriedade | `DistanceRandomness` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:17` | `BotQuestsConfig` | propriedade | `DesirabilityRandomness` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:20` | `BotQuestsConfig` | propriedade | `DistanceWeighting` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:23` | `BotQuestsConfig` | propriedade | `DesirabilityWeighting` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:26` | `BotQuestsConfig` | propriedade | `DesirabilityCampingMultiplier` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:29` | `BotQuestsConfig` | propriedade | `DesirabilitySnipingMultiplier` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:32` | `BotQuestsConfig` | propriedade | `DesirabilityActiveQuestMultiplier` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:35` | `BotQuestsConfig` | propriedade | `ExfilDirectionWeighting` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:38` | `BotQuestsConfig` | propriedade | `ExfilDirectionMaxAngle` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:41` | `BotQuestsConfig` | propriedade | `ExfilReachedMinFraction` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:44` | `BotQuestsConfig` | propriedade | `BlacklistedBossHunterBosses` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:47` | `BotQuestsConfig` | propriedade | `AirdropBotInterestTime` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:50` | `BotQuestsConfig` | propriedade | `EliminationQuestSearchTime` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:53` | `BotQuestsConfig` | propriedade | `EFTQuests` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:56` | `BotQuestsConfig` | propriedade | `LightkeeperIslandQuests` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:59` | `BotQuestsConfig` | propriedade | `LabyrinthQuests` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:62` | `BotQuestsConfig` | propriedade | `SpawnRush` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:65` | `BotQuestsConfig` | propriedade | `SpawnPointWander` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:68` | `BotQuestsConfig` | propriedade | `BossHunter` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:71` | `BotQuestsConfig` | propriedade | `AirdropChaser` | public | Q01 §doc |
| `Shared/Configuration/BotQuestsConfig.cs:73` | `BotQuestsConfig` | construtor | `BotQuestsConfig` |  | Q01 §doc |
| `Shared/Configuration/BotSearchDistanceConfig.cs:14` | `BotSearchDistanceConfig` | propriedade | `OjectiveReachedIdeal` | public | Q01 §doc |
| `Shared/Configuration/BotSearchDistanceConfig.cs:17` | `BotSearchDistanceConfig` | propriedade | `ObjectiveReachedNavMeshPathError` | public | Q01 §doc |
| `Shared/Configuration/BotSearchDistanceConfig.cs:20` | `BotSearchDistanceConfig` | propriedade | `MaxNavMeshPathError` | public | Q01 §doc |
| `Shared/Configuration/BotSearchDistanceConfig.cs:22` | `BotSearchDistanceConfig` | construtor | `BotSearchDistanceConfig` |  | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:14` | `BotSpawnTypeConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:17` | `BotSpawnTypeConfig` | propriedade | `DisabledMaps` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:20` | `BotSpawnTypeConfig` | propriedade | `MinRaidTimeRemaining` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:23` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersInitial` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:26` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersInitialLabyrinth` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:29` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersDuringRaid` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:32` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersDuringRaidFactory` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:35` | `BotSpawnTypeConfig` | propriedade | `MinDistanceFromPlayersDuringRaidLabyrinth` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:38` | `BotSpawnTypeConfig` | propriedade | `FractionOfMaxPlayers` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:41` | `BotSpawnTypeConfig` | propriedade | `TimeRandomness` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:44` | `BotSpawnTypeConfig` | propriedade | `FractionOfMaxPlayersVsRaidET` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:47` | `BotSpawnTypeConfig` | propriedade | `BotsPerGroupDistribution` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:50` | `BotSpawnTypeConfig` | propriedade | `BotDifficultyAsOnline` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnTypeConfig.cs:52` | `BotSpawnTypeConfig` | construtor | `BotSpawnTypeConfig` |  | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:14` | `BotSpawnsConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:17` | `BotSpawnsConfig` | propriedade | `BlacklistedPMCBotBrains` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:20` | `BotSpawnsConfig` | propriedade | `PlayerScavBrainConversionChancesOverrides` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:23` | `BotSpawnsConfig` | propriedade | `SpawnRetryTime` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:26` | `BotSpawnsConfig` | propriedade | `DelayGameStartUntilBotGenFinishes` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:29` | `BotSpawnsConfig` | propriedade | `SpawnInitialBossesFirst` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:32` | `BotSpawnsConfig` | propriedade | `EftNewSpawnSystemAdjustments` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:35` | `BotSpawnsConfig` | propriedade | `BotCapAdjustments` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:38` | `BotSpawnsConfig` | propriedade | `LimitInitialBossSpawns` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:41` | `BotSpawnsConfig` | propriedade | `MaxAliveBots` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:44` | `BotSpawnsConfig` | propriedade | `PMCHostilityAdjustments` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:47` | `BotSpawnsConfig` | propriedade | `PMCs` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:50` | `BotSpawnsConfig` | propriedade | `PScavs` | public | Q01 §doc |
| `Shared/Configuration/BotSpawnsConfig.cs:52` | `BotSpawnsConfig` | construtor | `BotSpawnsConfig` |  | Q01 §doc |
| `Shared/Configuration/BotTypeConfig.cs:14` | `BotTypeConfig` | propriedade | `Scav` | public | Q01 §doc |
| `Shared/Configuration/BotTypeConfig.cs:17` | `BotTypeConfig` | propriedade | `PScav` | public | Q01 §doc |
| `Shared/Configuration/BotTypeConfig.cs:20` | `BotTypeConfig` | propriedade | `PMC` | public | Q01 §doc |
| `Shared/Configuration/BotTypeConfig.cs:23` | `BotTypeConfig` | propriedade | `Boss` | public | Q01 §doc |
| `Shared/Configuration/BotTypeConfig.cs:25` | `BotTypeConfig` | construtor | `BotTypeConfig` |  | Q01 §doc |
| `Shared/Configuration/BotTypeValueConfig.cs:14` | `BotTypeValueConfig` | propriedade | `Scav` | public | Q01 §doc |
| `Shared/Configuration/BotTypeValueConfig.cs:17` | `BotTypeValueConfig` | propriedade | `PScav` | public | Q01 §doc |
| `Shared/Configuration/BotTypeValueConfig.cs:20` | `BotTypeValueConfig` | propriedade | `PMC` | public | Q01 §doc |
| `Shared/Configuration/BotTypeValueConfig.cs:23` | `BotTypeValueConfig` | propriedade | `Boss` | public | Q01 §doc |
| `Shared/Configuration/BotTypeValueConfig.cs:25` | `BotTypeValueConfig` | construtor | `BotTypeValueConfig` |  | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:14` | `BrainLayerPrioritiesConfig` | propriedade | `Questing` | public | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:17` | `BrainLayerPrioritiesConfig` | propriedade | `Following` | public | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:20` | `BrainLayerPrioritiesConfig` | propriedade | `Regrouping` | public | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:23` | `BrainLayerPrioritiesConfig` | propriedade | `Sleeping` | public | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesConfig.cs:25` | `BrainLayerPrioritiesConfig` | construtor | `BrainLayerPrioritiesConfig` |  | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:14` | `BrainLayerPrioritiesOptionsConfig` | propriedade | `WithSAIN` | public | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:17` | `BrainLayerPrioritiesOptionsConfig` | propriedade | `WithoutSAIN` | public | Q01 §doc |
| `Shared/Configuration/BrainLayerPrioritiesOptionsConfig.cs:19` | `BrainLayerPrioritiesOptionsConfig` | construtor | `BrainLayerPrioritiesOptionsConfig` |  | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:14` | `BreakForLootingConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:17` | `BreakForLootingConfig` | propriedade | `MinTimeBetweenLootingChecks` | public | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:20` | `BreakForLootingConfig` | propriedade | `MinTimeBetweenFollowerLootingChecks` | public | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:23` | `BreakForLootingConfig` | propriedade | `MinTimeBetweenLootingEvents` | public | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:26` | `BreakForLootingConfig` | propriedade | `MaxTimeToStartLooting` | public | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:29` | `BreakForLootingConfig` | propriedade | `MaxLootScanTime` | public | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:32` | `BreakForLootingConfig` | propriedade | `MaxDistanceFromBoss` | public | Q01 §doc |
| `Shared/Configuration/BreakForLootingConfig.cs:34` | `BreakForLootingConfig` | construtor | `BreakForLootingConfig` |  | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:14` | `DebugConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:17` | `DebugConfig` | propriedade | `AlwaysSpawnPMCs` | public | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:20` | `DebugConfig` | propriedade | `AlwaysSpawnPScavs` | public | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:23` | `DebugConfig` | propriedade | `ShowZoneOutlines` | public | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:26` | `DebugConfig` | propriedade | `ShowFailedPaths` | public | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:29` | `DebugConfig` | propriedade | `ShowDoorInteractionTestPoints` | public | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:32` | `DebugConfig` | propriedade | `AllowZeroDistanceSleeping` | public | Q01 §doc |
| `Shared/Configuration/DebugConfig.cs:34` | `DebugConfig` | construtor | `DebugConfig` |  | Q01 §doc |
| `Shared/Configuration/DistanceAngleConfig.cs:14` | `DistanceAngleConfig` | propriedade | `Distance` | public | Q01 §doc |
| `Shared/Configuration/DistanceAngleConfig.cs:17` | `DistanceAngleConfig` | propriedade | `Angle` | public | Q01 §doc |
| `Shared/Configuration/DistanceAngleConfig.cs:19` | `DistanceAngleConfig` | construtor | `DistanceAngleConfig` |  | Q01 §doc |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:14` | `EftNewSpawnSystemAdjustmentsConfig` | propriedade | `NonWaveRetryDelayAfterBlocked` | public | Q01 §doc |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:17` | `EftNewSpawnSystemAdjustmentsConfig` | propriedade | `ScavSpawnRateTimeWindow` | public | Q01 §doc |
| `Shared/Configuration/EftNewSpawnSystemAdjustmentsConfig.cs:19` | `EftNewSpawnSystemAdjustmentsConfig` | construtor | `EftNewSpawnSystemAdjustmentsConfig` |  | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:14` | `ExtractionRequirementsConfig` | propriedade | `UseSAINForExtracting` | public | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:17` | `ExtractionRequirementsConfig` | propriedade | `MinAliveTime` | public | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:20` | `ExtractionRequirementsConfig` | propriedade | `MustExtractTimeRemaining` | public | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:23` | `ExtractionRequirementsConfig` | propriedade | `TotalQuests` | public | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:26` | `ExtractionRequirementsConfig` | propriedade | `EFTQuests` | public | Q01 §doc |
| `Shared/Configuration/ExtractionRequirementsConfig.cs:28` | `ExtractionRequirementsConfig` | construtor | `ExtractionRequirementsConfig` |  | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:14` | `HearingSensorConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:17` | `HearingSensorConfig` | propriedade | `MinCorrectedSoundPower` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:20` | `HearingSensorConfig` | propriedade | `MaxDistanceFootsteps` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:23` | `HearingSensorConfig` | propriedade | `MaxDistanceGunfire` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:26` | `HearingSensorConfig` | propriedade | `MaxDistanceGunfireSuppressed` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:29` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierFootsteps` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:32` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierHeadset` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:35` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierHelmetLowDeaf` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:38` | `HearingSensorConfig` | propriedade | `LoudnessMultiplierHelmetHighDeaf` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:41` | `HearingSensorConfig` | propriedade | `SuspiciousTime` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:44` | `HearingSensorConfig` | propriedade | `MaxSuspiciousTime` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:47` | `HearingSensorConfig` | propriedade | `SuspicionCooldownTime` | public | Q01 §doc |
| `Shared/Configuration/HearingSensorConfig.cs:49` | `HearingSensorConfig` | construtor | `HearingSensorConfig` |  | Q01 §doc |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:12` | `LabyrinthQuestsConfig` | propriedade | `MaxColliderMagnitudeToBlockNavmesh` | public | Q01 §doc |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:15` | `LabyrinthQuestsConfig` | propriedade | `PMCBotsTriggerAlarms` | public | Q01 §doc |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:18` | `LabyrinthQuestsConfig` | propriedade | `BlockNavmeshForStartingChamberTraps` | public | Q01 §doc |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:21` | `LabyrinthQuestsConfig` | propriedade | `BlockNavmeshForIntoxicationTraps` | public | Q01 §doc |
| `Shared/Configuration/LabyrinthQuestsConfig.cs:23` | `LabyrinthQuestsConfig` | construtor | `LabyrinthQuestsConfig` |  | Q01 §doc |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs:14` | `LightkeeperIslandQuestsConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/LightkeeperIslandQuestsConfig.cs:16` | `LightkeeperIslandQuestsConfig` | construtor | `LightkeeperIslandQuestsConfig` |  | Q01 §doc |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:14` | `LimitInitialBossSpawnsConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:17` | `LimitInitialBossSpawnsConfig` | propriedade | `DisableRogueDelay` | public | Q01 §doc |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:20` | `LimitInitialBossSpawnsConfig` | propriedade | `MaxInitialBosses` | public | Q01 §doc |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:23` | `LimitInitialBossSpawnsConfig` | propriedade | `MaxInitialRogues` | public | Q01 §doc |
| `Shared/Configuration/LimitInitialBossSpawnsConfig.cs:25` | `LimitInitialBossSpawnsConfig` | construtor | `LimitInitialBossSpawnsConfig` |  | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:14` | `MaxFollowerDistanceConfig` | propriedade | `MaxWaitTime` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:17` | `MaxFollowerDistanceConfig` | propriedade | `MinRegroupTime` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:20` | `MaxFollowerDistanceConfig` | propriedade | `RegroupPauseTime` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:23` | `MaxFollowerDistanceConfig` | propriedade | `TargetPositionVariationAllowed` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:26` | `MaxFollowerDistanceConfig` | propriedade | `TargetRangeQuesting` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:29` | `MaxFollowerDistanceConfig` | propriedade | `TargetRangeCombat` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:32` | `MaxFollowerDistanceConfig` | propriedade | `Nearest` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:35` | `MaxFollowerDistanceConfig` | propriedade | `Furthest` | public | Q01 §doc |
| `Shared/Configuration/MaxFollowerDistanceConfig.cs:37` | `MaxFollowerDistanceConfig` | construtor | `MaxFollowerDistanceConfig` |  | Q01 §doc |
| `Shared/Configuration/MinMaxConfig.cs:14` | `MinMaxConfig` | propriedade | `Min` | public | Q01 §doc |
| `Shared/Configuration/MinMaxConfig.cs:17` | `MinMaxConfig` | propriedade | `Max` | public | Q01 §doc |
| `Shared/Configuration/MinMaxConfig.cs:19` | `MinMaxConfig` | construtor | `MinMaxConfig` |  | Q01 §doc |
| `Shared/Configuration/MinMaxConfig.cs:24` | `MinMaxConfig` | construtor | `MinMaxConfig` |  | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:14` | `ModConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:17` | `ModConfig` | propriedade | `Debug` | public | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:20` | `ModConfig` | propriedade | `MaxCalcTimePerFrame` | public | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:23` | `ModConfig` | propriedade | `ChanceOfBeingHostileTowardBosses` | public | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:26` | `ModConfig` | propriedade | `Questing` | public | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:29` | `ModConfig` | propriedade | `BotSpawns` | public | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:32` | `ModConfig` | propriedade | `AdjustPScavChance` | public | Q01 §doc |
| `Shared/Configuration/ModConfig.cs:34` | `ModConfig` | construtor | `ModConfig` |  | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:14` | `PMCHostilityAdjustmentsConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:17` | `PMCHostilityAdjustmentsConfig` | propriedade | `PMCsAlwaysHostileAgainstPMCs` | public | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:20` | `PMCHostilityAdjustmentsConfig` | propriedade | `PMCsAlwaysHostileAgainstScavs` | public | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:23` | `PMCHostilityAdjustmentsConfig` | propriedade | `GlobalScavEnemyChance` | public | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:26` | `PMCHostilityAdjustmentsConfig` | propriedade | `PMCEnemyRoles` | public | Q01 §doc |
| `Shared/Configuration/PMCHostilityAdjustmentsConfig.cs:28` | `PMCHostilityAdjustmentsConfig` | construtor | `PMCHostilityAdjustmentsConfig` |  | Q01 §doc |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:12` | `PlayerScavBrainConversionChancesOverridesConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:15` | `PlayerScavBrainConversionChancesOverridesConfig` | propriedade | `Chances` | public | Q01 §doc |
| `Shared/Configuration/PlayerScavBrainConversionChancesOverridesConfig.cs:17` | `PlayerScavBrainConversionChancesOverridesConfig` | construtor | `PlayerScavBrainConversionChancesOverridesConfig` |  | Q01 §doc |
| `Shared/Configuration/QuestGenerationConfig.cs:14` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceItem` | public | Q01 §doc |
| `Shared/Configuration/QuestGenerationConfig.cs:17` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceZone` | public | Q01 §doc |
| `Shared/Configuration/QuestGenerationConfig.cs:20` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceSpawn` | public | Q01 §doc |
| `Shared/Configuration/QuestGenerationConfig.cs:23` | `QuestGenerationConfig` | propriedade | `NavMeshSearchDistanceDoors` | public | Q01 §doc |
| `Shared/Configuration/QuestGenerationConfig.cs:25` | `QuestGenerationConfig` | construtor | `QuestGenerationConfig` |  | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:14` | `QuestSettingsConfig` | propriedade | `Desirability` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:17` | `QuestSettingsConfig` | propriedade | `PMCsOnly` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:20` | `QuestSettingsConfig` | propriedade | `MaxBotsPerQuest` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:23` | `QuestSettingsConfig` | propriedade | `MinDistance` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:26` | `QuestSettingsConfig` | propriedade | `MaxDistance` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:29` | `QuestSettingsConfig` | propriedade | `MaxRaidET` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:32` | `QuestSettingsConfig` | propriedade | `ChanceOfHavingKeys` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:35` | `QuestSettingsConfig` | propriedade | `MatchLootingBehaviorDistance` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:38` | `QuestSettingsConfig` | propriedade | `MinLevel` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:41` | `QuestSettingsConfig` | propriedade | `MaxLevel` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:44` | `QuestSettingsConfig` | propriedade | `LevelRange` | public | Q01 §doc |
| `Shared/Configuration/QuestSettingsConfig.cs:46` | `QuestSettingsConfig` | construtor | `QuestSettingsConfig` |  | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:14` | `QuestingConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:17` | `QuestingConfig` | propriedade | `BotPathingUpdateInterval` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:20` | `QuestingConfig` | propriedade | `BrainLayerPriorities` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:23` | `QuestingConfig` | propriedade | `QuestSelectionTimeout` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:26` | `QuestingConfig` | propriedade | `BTRRunDistance` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:29` | `QuestingConfig` | propriedade | `AllowedBotTypesForQuesting` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:32` | `QuestingConfig` | propriedade | `StuckBotDetection` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:35` | `QuestingConfig` | propriedade | `UnlockingDoors` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:38` | `QuestingConfig` | propriedade | `MinTimeBetweenSwitchingObjectives` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:41` | `QuestingConfig` | propriedade | `DefaultWaitTimeAfterObjectiveCompletion` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:44` | `QuestingConfig` | propriedade | `UpdateBotZoneAfterStopping` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:47` | `QuestingConfig` | propriedade | `WaitTimeBeforePlanting` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:50` | `QuestingConfig` | propriedade | `QuestGeneration` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:53` | `QuestingConfig` | propriedade | `BotSearchDistances` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:56` | `QuestingConfig` | propriedade | `BotPathing` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:59` | `QuestingConfig` | propriedade | `BotQuestingRequirements` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:62` | `QuestingConfig` | propriedade | `ExtractionRequirements` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:65` | `QuestingConfig` | propriedade | `SprintingLimitations` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:68` | `QuestingConfig` | propriedade | `BotQuests` | public | Q01 §doc |
| `Shared/Configuration/QuestingConfig.cs:70` | `QuestingConfig` | construtor | `QuestingConfig` |  | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:14` | `ScavRaidSettingsConfig` | propriedade | `ReduceLootByPercent` | public | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:17` | `ScavRaidSettingsConfig` | propriedade | `MinDynamicLootPercent` | public | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:20` | `ScavRaidSettingsConfig` | propriedade | `MinStaticLootPercent` | public | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:23` | `ScavRaidSettingsConfig` | propriedade | `ReducedChancePercent` | public | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:26` | `ScavRaidSettingsConfig` | propriedade | `ReductionPercentWeights` | public | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:29` | `ScavRaidSettingsConfig` | propriedade | `AdjustWaves` | public | Q01 §doc |
| `Shared/Configuration/ScavRaidSettingsConfig.cs:31` | `ScavRaidSettingsConfig` | construtor | `ScavRaidSettingsConfig` |  | Q01 §doc |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:14` | `SearchTimeAfterCombatConfig` | propriedade | `PrioritizedSAIN` | public | Q01 §doc |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:17` | `SearchTimeAfterCombatConfig` | propriedade | `PrioritizedQuesting` | public | Q01 §doc |
| `Shared/Configuration/SearchTimeAfterCombatConfig.cs:19` | `SearchTimeAfterCombatConfig` | construtor | `SearchTimeAfterCombatConfig` |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerErrorResponse.cs:9` | `ServerErrorResponse` | construtor | `ServerErrorResponse` |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:15` | `ServerResponse` | propriedade | `StatusCode` | public | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:18` | `ServerResponse` | propriedade | `ErrorMessage` | public | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:21` | `ServerResponse` | propriedade | `Data` | public | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:23` | `ServerResponse` | construtor | `ServerResponse` |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/ServerResponse.cs:28` | `ServerResponse` | construtor | `ServerResponse` |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:9` | `TypedServerResponse` | campo | `type` | private | Q01 §doc |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:11` | `TypedServerResponse` | construtor | `TypedServerResponse` |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:16` | `TypedServerResponse` | construtor | `TypedServerResponse` |  | Q01 §doc |
| `Shared/Configuration/ServerResponses/TypedServerResponse.cs:21` | `TypedServerResponse` | método | `GetData` | public | Q01 §doc |
| `Shared/Configuration/SprintingLimitationsConfig.cs:14` | `SprintingLimitationsConfig` | propriedade | `EnableDebounceTime` | public | Q01 §doc |
| `Shared/Configuration/SprintingLimitationsConfig.cs:17` | `SprintingLimitationsConfig` | propriedade | `Stamina` | public | Q01 §doc |
| `Shared/Configuration/SprintingLimitationsConfig.cs:20` | `SprintingLimitationsConfig` | propriedade | `SharpPathCorners` | public | Q01 §doc |
| `Shared/Configuration/SprintingLimitationsConfig.cs:23` | `SprintingLimitationsConfig` | propriedade | `ApproachingClosedDoors` | public | Q01 §doc |
| `Shared/Configuration/SprintingLimitationsConfig.cs:25` | `SprintingLimitationsConfig` | construtor | `SprintingLimitationsConfig` |  | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:14` | `StuckBotDetectionConfig` | propriedade | `Distance` | public | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:17` | `StuckBotDetectionConfig` | propriedade | `Time` | public | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:20` | `StuckBotDetectionConfig` | propriedade | `MaxCount` | public | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:23` | `StuckBotDetectionConfig` | propriedade | `FollowerBreakTime` | public | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:26` | `StuckBotDetectionConfig` | propriedade | `MaxNotAbleBodiedTime` | public | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:29` | `StuckBotDetectionConfig` | propriedade | `StuckBotRemedies` | public | Q01 §doc |
| `Shared/Configuration/StuckBotDetectionConfig.cs:31` | `StuckBotDetectionConfig` | construtor | `StuckBotDetectionConfig` |  | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs:14` | `StuckBotRemediesConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs:17` | `StuckBotRemediesConfig` | propriedade | `MinTimeBeforeJumping` | public | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs:20` | `StuckBotRemediesConfig` | propriedade | `JumpDebounceTime` | public | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs:23` | `StuckBotRemediesConfig` | propriedade | `MinTimeBeforeVaulting` | public | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs:26` | `StuckBotRemediesConfig` | propriedade | `VaultDebounceTime` | public | Q01 §doc |
| `Shared/Configuration/StuckBotRemediesConfig.cs:28` | `StuckBotRemediesConfig` | construtor | `StuckBotRemediesConfig` |  | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:14` | `UnlockingDoorsConfig` | propriedade | `Enabled` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:17` | `UnlockingDoorsConfig` | propriedade | `SearchRadius` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:20` | `UnlockingDoorsConfig` | propriedade | `MaxDistanceToUnlock` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:23` | `UnlockingDoorsConfig` | propriedade | `DoorApproachPositionSearchRadius` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:26` | `UnlockingDoorsConfig` | propriedade | `DoorApproachPositionSearchOffset` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:29` | `UnlockingDoorsConfig` | propriedade | `PauseTimeAfterUnlocking` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:32` | `UnlockingDoorsConfig` | propriedade | `DebounceTime` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:35` | `UnlockingDoorsConfig` | propriedade | `DefaultChanceOfBotsHavingKeys` | public | Q01 §doc |
| `Shared/Configuration/UnlockingDoorsConfig.cs:37` | `UnlockingDoorsConfig` | construtor | `UnlockingDoorsConfig` |  | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:15` | `ZoneAndItemPositionInfoConfig` | propriedade | `Position` | public | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:18` | `ZoneAndItemPositionInfoConfig` | propriedade | `MustUnlockNearbyDoor` | public | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:21` | `ZoneAndItemPositionInfoConfig` | propriedade | `NearbyDoorSearchRadius` | public | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:24` | `ZoneAndItemPositionInfoConfig` | propriedade | `NearbyDoorInteractionPosition` | public | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:26` | `ZoneAndItemPositionInfoConfig` | construtor | `ZoneAndItemPositionInfoConfig` |  | Q01 §doc |
| `Shared/Configuration/ZoneAndItemPositionInfoConfig.cs:31` | `ZoneAndItemPositionInfoConfig` | construtor | `ZoneAndItemPositionInfoConfig` |  | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs:13` | `SharedConfigHelpers` | método | `IsModEnabled` | public static | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs:14` | `SharedConfigHelpers` | método | `IsDebugEnabled` | public static | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs:16` | `SharedConfigHelpers` | método | `DisableMod` | public static | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs:18` | `SharedConfigHelpers` | método | `InterpolateForFirstCol` | public static | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs:48` | `SharedConfigHelpers` | método | `GetValueFromTotalChanceFraction` | public static | Q01 §doc |
| `Shared/Helpers/SharedConfigHelpers.cs:77` | `SharedConfigHelpers` | método | `ValidateArray` | public static | Q01 §doc |
| `Shared/Helpers/SharedMathHelpers.cs:9` | `SharedMathHelpers` | método | `IsAnInteger` | public static | Q01 §doc |
| `Shared/Helpers/SharedMathHelpers.cs:10` | `SharedMathHelpers` | método | `IsAnInteger` | public static | Q01 §doc |
| `Shared/Helpers/SharedRouterHelpers.cs:9` | `SharedRouterHelpers` | método | `GetRoutePath` | public static | Q01 §doc |
| `Shared/Models/SerializableVector3.cs:12` | `SerializableVector3` | propriedade | `X` | public | Q01 §doc |
| `Shared/Models/SerializableVector3.cs:15` | `SerializableVector3` | propriedade | `Y` | public | Q01 §doc |
| `Shared/Models/SerializableVector3.cs:18` | `SerializableVector3` | propriedade | `Z` | public | Q01 §doc |
| `Shared/Models/SerializableVector3.cs:20` | `SerializableVector3` | construtor | `SerializableVector3` |  | Q01 §doc |
| `Shared/Models/SerializableVector3.cs:25` | `SerializableVector3` | construtor | `SerializableVector3` |  | Q01 §doc |
| `Shared/Models/SerializableVector3.cs:32` | `SerializableVector3` | método | `Any` | public | Q01 §doc |
