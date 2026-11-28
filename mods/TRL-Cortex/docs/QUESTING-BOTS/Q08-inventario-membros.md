# Inventário — QuestingBots 0.11.0 — Q08

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **40** · Linhas: **2051**
- Tipos: **40**
- Ocorrências de patch (atributos + alvos): **3**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Server/Helpers/CloningHelpers.cs` | 30 | CloningHelper| Q08 | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs` | 136 | ConfigHelper| Q08 | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs` | 58 | DatabaseHelper| Q08 | Q08 §doc |
| `Server/Helpers/RouterHelpers.cs` | 13 | RouterHelper| Q08 | Q08 §doc |
| `Server/Helpers/TypeHelpers.cs` | 28 | TypeHelper| Q08 | Q08 §doc |
| `Server/ModMetadata.cs` | 21 | ModMetadat| Q08 | Q08 §doc |
| `Server/Patches/Internal/ServiceRepository.cs` | 30 | ServiceRepositor| Q08 | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs` | 132 | GenerateBotWavePatc| Q08 | Q08 §doc |
| `Server/QuestingBots_Server.cs` | 53 | QuestingBots_Serve| Q08 | Q08 §doc |
| `Server/Routers/ConfigRouter.cs` | 27 | ConfigRoute| Q08 | Q08 §doc |
| `Server/Routers/EFTQuestSettingsRouter.cs` | 25 | EFTQuestSettingsRoute| Q08 | Q08 §doc |
| `Server/Routers/Internal/AbstractDynamicRouter.cs` | 15 | AbstractDynamicRoute| Q08 | Q08 §doc |
| `Server/Routers/Internal/AbstractStaticRouter.cs` | 15 | AbstractStaticRoute| Q08 | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs` | 33 | AbstractTypedDynamicRouter<T| Q08 | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs` | 33 | AbstractTypedStaticRouter<T| Q08 | Q08 §doc |
| `Server/Routers/Internal/HTTPResponseRepository.cs` | 28 | HTTPResponseRepositor| Q08 | Q08 §doc |
| `Server/Routers/Internal/IRouteHandler.cs` | 9 | IRouteHandle| Q08 | Q08 §doc |
| `Server/Routers/Internal/IRouteInfo.cs` | 12 | IRouteInf| Q08 | Q08 §doc |
| `Server/Routers/Internal/RequestData.cs` | 21 | RequestDat| Q08 | Q08 §doc |
| `Server/Routers/Internal/RouteInfo.cs` | 12 | RouteInf| Q08 | Q08 §doc |
| `Server/Routers/Internal/RouteManager.cs` | 53 | RouteManage| Q08 | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs` | 85 | TypedRouteInfo<T| Q08 | Q08 §doc |
| `Server/Routers/QuestTemplatesRouter.cs` | 36 | QuestTemplatesRoute| Q08 | Q08 §doc |
| `Server/Routers/ScavRaidSettingsRouter.cs` | 29 | ScavRaidSettingsRoute| Q08 | Q08 §doc |
| `Server/Routers/USECChanceRouter.cs` | 30 | USECChanceRoute| Q08 | Q08 §doc |
| `Server/Routers/ZoneAndItemPositionsRouter.cs` | 25 | ZoneAndItemPositionsRoute| Q08 | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs` | 55 | AutoDisableSpawningSystemServic| Q08 | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs` | 47 | AbstractServic| Q08 | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs` | 207 | BotHostilityAdjustmentServic| Q08 | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs` | 186 | InitSpawningSystemServic| Q08 | Q08 §doc |
| `Server/Services/TranslationService.cs` | 43 | TranslationServic| Q08 | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs` | 90 | UpdatePMCAndPScavBrainTypesServic| Q08 | Q08 §doc |
| `Server/Utils/ConfigUtil.cs` | 98 | ConfigUti| Q08 | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs` | 50 | ObjectCache<T| Q08 | Q08 §doc |
| `Server/Utils/LoggingUtil.cs` | 40 | LoggingUti| Q08 | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs` | 94 | ModIntegrityTestingUti| Q08 | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs` | 33 | ArrayIsValidTes| Q08 | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs` | 43 | ClientLibraryExistsTes| Q08 | Q08 §doc |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs` | 9 | IModIntegrityTes| Q08 | Q08 §doc |
| `Server/Utils/ProfileUtil.cs` | 67 | ProfileUti| Q08 | Q08 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Server/Helpers/CloningHelpers.cs:5` | class | `CloningHelpers` | public static |  | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:9` | class | `ConfigHelpers` | public static |  | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:9` | class | `DatabaseHelpers` | public static |  | Q08 §doc |
| `Server/Helpers/RouterHelpers.cs:5` | class | `RouterHelpers` | public static |  | Q08 §doc |
| `Server/Helpers/TypeHelpers.cs:5` | class | `TypeHelpers` | public static |  | Q08 §doc |
| `Server/ModMetadata.cs:5` | record | `ModMetadata` | public | AbstractModMetadata | Q08 §doc |
| `Server/Patches/Internal/ServiceRepository.cs:5` | class | `ServiceRepository` | internal static |  | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:15` | class | `GenerateBotWavePatch` | public | AbstractPatch | Q08 §doc |
| `Server/QuestingBots_Server.cs:10` | class | `QuestingBots_Server` | public | IOnLoad | Q08 §doc |
| `Server/Routers/ConfigRouter.cs:10` | class | `ConfigRouter` | internal | AbstractStaticRouter | Q08 §doc |
| `Server/Routers/EFTQuestSettingsRouter.cs:10` | class | `EFTQuestSettingsRouter` | internal | AbstractStaticRouter | Q08 §doc |
| `Server/Routers/Internal/AbstractDynamicRouter.cs:7` | class | `AbstractDynamicRouter` | internal abstract | AbstractTypedDynamicRouter<EmptyRequestData> | Q08 §doc |
| `Server/Routers/Internal/AbstractStaticRouter.cs:7` | class | `AbstractStaticRouter` | internal abstract | AbstractTypedStaticRouter<EmptyRequestData> | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:9` | class | `AbstractTypedDynamicRouter<T>` | internal abstract | DynamicRouter, IRouteHandler | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:9` | class | `AbstractTypedStaticRouter<T>` | internal abstract | StaticRouter, IRouteHandler | Q08 §doc |
| `Server/Routers/Internal/HTTPResponseRepository.cs:8` | class | `HTTPResponseRepository` | public |  | Q08 §doc |
| `Server/Routers/Internal/IRouteHandler.cs:3` | interface | `IRouteHandler` | public |  | Q08 §doc |
| `Server/Routers/Internal/IRouteInfo.cs:5` | interface | `IRouteInfo` | public |  | Q08 §doc |
| `Server/Routers/Internal/RequestData.cs:6` | struct | `RequestData` | public |  | Q08 §doc |
| `Server/Routers/Internal/RouteInfo.cs:5` | class | `RouteInfo` | internal | TypedRouteInfo<EmptyRequestData> | Q08 §doc |
| `Server/Routers/Internal/RouteManager.cs:6` | class | `RouteManager` | internal static |  | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:9` | class | `TypedRouteInfo<T>` | internal | IRouteInfo | Q08 §doc |
| `Server/Routers/QuestTemplatesRouter.cs:11` | class | `QuestTemplatesRouter` | internal | AbstractStaticRouter | Q08 §doc |
| `Server/Routers/ScavRaidSettingsRouter.cs:12` | class | `ScavRaidSettingsRouter` | internal | AbstractStaticRouter | Q08 §doc |
| `Server/Routers/USECChanceRouter.cs:12` | class | `USECChanceRouter` | internal | AbstractStaticRouter | Q08 §doc |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:10` | class | `ZoneAndItemPositionsRouter` | internal | AbstractStaticRouter | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:11` | class | `AutoDisableSpawningSystemService` | public | AbstractService | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:7` | class | `AbstractService` | public abstract | IOnLoad | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:15` | class | `BotHostilityAdjustmentService` | public | AbstractService | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:17` | class | `InitSpawningSystemService` | public | AbstractService | Q08 §doc |
| `Server/Services/TranslationService.cs:11` | class | `TranslationService` | public | AbstractService | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:11` | class | `UpdatePMCAndPScavBrainTypesService` | public | AbstractService | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:10` | class | `ConfigUtil` | public |  | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:3` | class | `ObjectCache<T>` | public |  | Q08 §doc |
| `Server/Utils/LoggingUtil.cs:8` | class | `LoggingUtil` | public |  | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:8` | class | `ModIntegrityTestingUtil` | public |  | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:5` | class | `ArrayIsValidTest` | internal | Internal.IModIntegrityTest | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:5` | class | `ClientLibraryExistsTest` | internal | Internal.IModIntegrityTest | Q08 §doc |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:3` | interface | `IModIntegrityTest` | public |  | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:12` | class | `ProfileUtil` | public |  | Q08 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:34` | `GenerateBotWavePatch` | alvo | `typeof(BotGenerator).GetMethod(methodName, BindingFlags.Instance \| BindingFlags.NonPublic)` | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:45` | `GenerateBotWavePatch` | alvo | `typeof(BotController).GetMethod("GenerateBotWave", BindingFlags.Instance \| BindingFlags.NonPublic)!` | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:48` | `GenerateBotWavePatch` | atributo | `[PatchPostfix]` | Q08 §doc |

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
| `Server/Helpers/CloningHelpers.cs:7` | `CloningHelpers` | método | `Clone` | public static | Q08 §doc |
| `Server/Helpers/CloningHelpers.cs:17` | `CloningHelpers` | método | `Clone` | public static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:11` | `ConfigHelpers` | método | `IsDataContractType` | public static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:16` | `ConfigHelpers` | campo | `_serializerSettings` | private static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:31` | `ConfigHelpers` | método | `Serialize` | public static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:43` | `ConfigHelpers` | método | `Deserialize` | public static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:55` | `ConfigHelpers` | método | `DeserializeAndInitializeMissingFields` | public static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:69` | `ConfigHelpers` | método | `BuildMapOfPresentJsonFields` | private static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:92` | `ConfigHelpers` | método | `SetDefaultValuesForMissingFields` | private static | Q08 §doc |
| `Server/Helpers/ConfigHelpers.cs:130` | `ConfigHelpers` | método | `GetDefaultValue` | private static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:11` | `DatabaseHelpers` | propriedade | `PMCRoles` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:12` | `DatabaseHelpers` | propriedade | `PMCRoleNames` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:14` | `DatabaseHelpers` | propriedade | `NormalScavRoles` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:15` | `DatabaseHelpers` | propriedade | `NormalScavRoleNames` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:17` | `DatabaseHelpers` | método | `GetAndVerifyLocation` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:28` | `DatabaseHelpers` | método | `EnumerateLocations` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:33` | `DatabaseHelpers` | método | `EnumerateLocationIDs` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:38` | `DatabaseHelpers` | método | `IsFence` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:40` | `DatabaseHelpers` | método | `NotIncludingFence` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:42` | `DatabaseHelpers` | método | `NotIncludingFence` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:47` | `DatabaseHelpers` | método | `HasOffers` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:49` | `DatabaseHelpers` | método | `WithOffers` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:51` | `DatabaseHelpers` | método | `WithOffers` | public static | Q08 §doc |
| `Server/Helpers/DatabaseHelpers.cs:56` | `DatabaseHelpers` | método | `Contains` | public static | Q08 §doc |
| `Server/Helpers/RouterHelpers.cs:7` | `RouterHelpers` | método | `SerializeToValueTask` | public static | Q08 §doc |
| `Server/Helpers/TypeHelpers.cs:7` | `TypeHelpers` | método | `CanArgumentsCanBeUsedToCreateType` | public static | Q08 §doc |
| `Server/Helpers/TypeHelpers.cs:9` | `TypeHelpers` | método | `CanArgumentsCanBeUsedToCreate` | public static | Q08 §doc |
| `Server/Helpers/TypeHelpers.cs:22` | `TypeHelpers` | método | `CanArgumentTypesCanBeUsed` | public static | Q08 §doc |
| `Server/ModMetadata.cs:7` | `ModMetadata` | propriedade | `ModGuid` | public override | Q08 §doc |
| `Server/ModMetadata.cs:8` | `ModMetadata` | propriedade | `Name` | public override | Q08 §doc |
| `Server/ModMetadata.cs:9` | `ModMetadata` | propriedade | `Author` | public override | Q08 §doc |
| `Server/ModMetadata.cs:10` | `ModMetadata` | propriedade | `Contributors` | public override | Q08 §doc |
| `Server/ModMetadata.cs:11` | `ModMetadata` | propriedade | `Version` | public override | Q08 §doc |
| `Server/ModMetadata.cs:12` | `ModMetadata` | propriedade | `SptVersion` | public override | Q08 §doc |
| `Server/ModMetadata.cs:13` | `ModMetadata` | propriedade | `Incompatibilities` | public override | Q08 §doc |
| `Server/ModMetadata.cs:14` | `ModMetadata` | propriedade | `ModDependencies` | public override | Q08 §doc |
| `Server/ModMetadata.cs:15` | `ModMetadata` | propriedade | `Url` | public override | Q08 §doc |
| `Server/ModMetadata.cs:16` | `ModMetadata` | propriedade | `IsBundleMod` | public override | Q08 §doc |
| `Server/ModMetadata.cs:17` | `ModMetadata` | propriedade | `License` | public override | Q08 §doc |
| `Server/ModMetadata.cs:19` | `ModMetadata` | campo | `RelativePathToSptInstall` | public | Q08 §doc |
| `Server/Patches/Internal/ServiceRepository.cs:7` | `ServiceRepository` | campo | `serviceRepository` | private static | Q08 §doc |
| `Server/Patches/Internal/ServiceRepository.cs:8` | `ServiceRepository` | campo | `serviceRepositoryLock` | private static | Q08 §doc |
| `Server/Patches/Internal/ServiceRepository.cs:10` | `ServiceRepository` | método | `GetService` | public static | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:17` | `GenerateBotWavePatch` | campo | `_setRandomisedGameVersionAndCategoryMethod` | private static | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:31` | `GenerateBotWavePatch` | método | `GetSetRandomisedGameVersionAndCategoryMethod` | private static | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:43` | `GenerateBotWavePatch` | método | `GetTargetMethod` | protected override | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:49` | `GenerateBotWavePatch` | método | `PatchPostfix` | public static | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:65` | `GenerateBotWavePatch` | método | `ConvertAllToPScav` | private static | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:97` | `GenerateBotWavePatch` | método | `CanConvertToPScav` | private static | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:118` | `GenerateBotWavePatch` | método | `ConvertToPScav` | private static | Q08 §doc |
| `Server/Patches/PScavGeneration/GenerateBotWavePatch.cs:126` | `GenerateBotWavePatch` | método | `SetRandomisedGameVersionAndCategory` | private static | Q08 §doc |
| `Server/QuestingBots_Server.cs:12` | `QuestingBots_Server` | campo | `LOAD_ORDER_OFFSET` | public const | Q08 §doc |
| `Server/QuestingBots_Server.cs:14` | `QuestingBots_Server` | campo | `_loggingUtil` | private | Q08 §doc |
| `Server/QuestingBots_Server.cs:15` | `QuestingBots_Server` | campo | `_configUtil` | private | Q08 §doc |
| `Server/QuestingBots_Server.cs:16` | `QuestingBots_Server` | campo | `_modIntegrityTestingUtil` | private | Q08 §doc |
| `Server/QuestingBots_Server.cs:18` | `QuestingBots_Server` | construtor | `QuestingBots_Server` |  | Q08 §doc |
| `Server/QuestingBots_Server.cs:25` | `QuestingBots_Server` | método | `OnLoad` | public | Q08 §doc |
| `Server/QuestingBots_Server.cs:32` | `QuestingBots_Server` | método | `RunModIntegrityCheck` | private | Q08 §doc |
| `Server/Routers/ConfigRouter.cs:12` | `ConfigRouter` | campo | `_routeNames` | private static readonly | Q08 §doc |
| `Server/Routers/ConfigRouter.cs:14` | `ConfigRouter` | construtor | `ConfigRouter` |  | Q08 §doc |
| `Server/Routers/ConfigRouter.cs:19` | `ConfigRouter` | método | `ShouldCreateRoutes` | public override | Q08 §doc |
| `Server/Routers/ConfigRouter.cs:21` | `ConfigRouter` | método | `HandleRoute` | public override | Q08 §doc |
| `Server/Routers/EFTQuestSettingsRouter.cs:12` | `EFTQuestSettingsRouter` | campo | `_routeNames` | private static readonly | Q08 §doc |
| `Server/Routers/EFTQuestSettingsRouter.cs:14` | `EFTQuestSettingsRouter` | construtor | `EFTQuestSettingsRouter` |  | Q08 §doc |
| `Server/Routers/EFTQuestSettingsRouter.cs:19` | `EFTQuestSettingsRouter` | método | `HandleRoute` | public override | Q08 §doc |
| `Server/Routers/Internal/AbstractDynamicRouter.cs:9` | `AbstractDynamicRouter` | construtor | `AbstractDynamicRouter` |  | Q08 §doc |
| `Server/Routers/Internal/AbstractStaticRouter.cs:9` | `AbstractStaticRouter` | construtor | `AbstractStaticRouter` |  | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:11` | `AbstractTypedDynamicRouter` | propriedade | `Config` | protected static | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:13` | `AbstractTypedDynamicRouter` | propriedade | `Logger` | protected | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:14` | `AbstractTypedDynamicRouter` | propriedade | `JsonUtil` | protected | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:16` | `AbstractTypedDynamicRouter` | construtor | `AbstractTypedDynamicRouter` |  | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:29` | `AbstractTypedDynamicRouter` | método | `ShouldCreateRoutes` | public virtual | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:30` | `AbstractTypedDynamicRouter` | método | `ShouldHandleRoutes` | public virtual | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedDynamicRouter.cs:32` | `AbstractTypedDynamicRouter` | método | `HandleRoute` | public abstract | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:11` | `AbstractTypedStaticRouter` | propriedade | `Config` | protected static | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:13` | `AbstractTypedStaticRouter` | propriedade | `Logger` | protected | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:14` | `AbstractTypedStaticRouter` | propriedade | `JsonUtil` | protected | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:16` | `AbstractTypedStaticRouter` | construtor | `AbstractTypedStaticRouter` |  | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:29` | `AbstractTypedStaticRouter` | método | `ShouldCreateRoutes` | public virtual | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:30` | `AbstractTypedStaticRouter` | método | `ShouldHandleRoutes` | public virtual | Q08 §doc |
| `Server/Routers/Internal/AbstractTypedStaticRouter.cs:32` | `AbstractTypedStaticRouter` | método | `HandleRoute` | public abstract | Q08 §doc |
| `Server/Routers/Internal/HTTPResponseRepository.cs:10` | `HTTPResponseRepository` | propriedade | `NullResponseText` | public static | Q08 §doc |
| `Server/Routers/Internal/HTTPResponseRepository.cs:12` | `HTTPResponseRepository` | campo | `_httpResponseUtil` | private | Q08 §doc |
| `Server/Routers/Internal/HTTPResponseRepository.cs:14` | `HTTPResponseRepository` | propriedade | `NullResponse` | public static | Q08 §doc |
| `Server/Routers/Internal/HTTPResponseRepository.cs:16` | `HTTPResponseRepository` | construtor | `HTTPResponseRepository` |  | Q08 §doc |
| `Server/Routers/Internal/HTTPResponseRepository.cs:23` | `HTTPResponseRepository` | método | `CreateReponses` | private | Q08 §doc |
| `Server/Routers/Internal/IRouteHandler.cs:5` | `IRouteHandler` | método | `ShouldCreateRoutes` | public | Q08 §doc |
| `Server/Routers/Internal/IRouteHandler.cs:6` | `IRouteHandler` | método | `ShouldHandleRoutes` | public | Q08 §doc |
| `Server/Routers/Internal/IRouteHandler.cs:7` | `IRouteHandler` | método | `HandleRoute` | public | Q08 §doc |
| `Server/Routers/Internal/IRouteInfo.cs:7` | `IRouteInfo` | propriedade | `Name` | public | Q08 §doc |
| `Server/Routers/Internal/IRouteInfo.cs:8` | `IRouteInfo` | propriedade | `Handler` | public | Q08 §doc |
| `Server/Routers/Internal/IRouteInfo.cs:9` | `IRouteInfo` | propriedade | `Path` | public | Q08 §doc |
| `Server/Routers/Internal/IRouteInfo.cs:10` | `IRouteInfo` | propriedade | `Action` | public | Q08 §doc |
| `Server/Routers/Internal/RequestData.cs:8` | `RequestData` | construtor | `RequestData` |  | Q08 §doc |
| `Server/Routers/Internal/RequestData.cs:16` | `RequestData` | propriedade | `Url` | public | Q08 §doc |
| `Server/Routers/Internal/RequestData.cs:17` | `RequestData` | propriedade | `Info` | public | Q08 §doc |
| `Server/Routers/Internal/RequestData.cs:18` | `RequestData` | propriedade | `SessionId` | public | Q08 §doc |
| `Server/Routers/Internal/RequestData.cs:19` | `RequestData` | propriedade | `Output` | public | Q08 §doc |
| `Server/Routers/Internal/RouteInfo.cs:7` | `RouteInfo` | construtor | `RouteInfo` |  | Q08 §doc |
| `Server/Routers/Internal/RouteManager.cs:8` | `RouteManager` | campo | `_allRegisteredRoutes` | private static readonly | Q08 §doc |
| `Server/Routers/Internal/RouteManager.cs:10` | `RouteManager` | método | `RegisterRoutes` | public static | Q08 §doc |
| `Server/Routers/Internal/RouteManager.cs:18` | `RouteManager` | método | `RegisterRoute` | public static | Q08 §doc |
| `Server/Routers/Internal/RouteManager.cs:29` | `RouteManager` | método | `GetRoutes` | public static | Q08 §doc |
| `Server/Routers/Internal/RouteManager.cs:43` | `RouteManager` | método | `GetRoute` | public static | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:11` | `TypedRouteInfo` | propriedade | `Name` | public | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:12` | `TypedRouteInfo` | propriedade | `Handler` | public | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:14` | `TypedRouteInfo` | construtor | `TypedRouteInfo` |  | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:20` | `TypedRouteInfo` | campo | `_path` | private | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:33` | `TypedRouteInfo` | campo | `_action` | private | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:47` | `TypedRouteInfo` | método | `CreateRouteAction` | private | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:69` | `TypedRouteInfo` | método | `HandleRoute` | private async | Q08 §doc |
| `Server/Routers/Internal/TypedRouteInfo.cs:75` | `TypedRouteInfo` | método | `HandleRoute` | private | Q08 §doc |
| `Server/Routers/QuestTemplatesRouter.cs:13` | `QuestTemplatesRouter` | campo | `_routeNames` | private static readonly | Q08 §doc |
| `Server/Routers/QuestTemplatesRouter.cs:15` | `QuestTemplatesRouter` | campo | `_jsonUtil` | private | Q08 §doc |
| `Server/Routers/QuestTemplatesRouter.cs:16` | `QuestTemplatesRouter` | campo | `_questHelper` | private | Q08 §doc |
| `Server/Routers/QuestTemplatesRouter.cs:18` | `QuestTemplatesRouter` | construtor | `QuestTemplatesRouter` |  | Q08 §doc |
| `Server/Routers/QuestTemplatesRouter.cs:24` | `QuestTemplatesRouter` | método | `HandleRoute` | public override | Q08 §doc |
| `Server/Routers/ScavRaidSettingsRouter.cs:14` | `ScavRaidSettingsRouter` | campo | `_routeNames` | private static readonly | Q08 §doc |
| `Server/Routers/ScavRaidSettingsRouter.cs:16` | `ScavRaidSettingsRouter` | campo | `_locationConfig` | private | Q08 §doc |
| `Server/Routers/ScavRaidSettingsRouter.cs:18` | `ScavRaidSettingsRouter` | construtor | `ScavRaidSettingsRouter` |  | Q08 §doc |
| `Server/Routers/ScavRaidSettingsRouter.cs:23` | `ScavRaidSettingsRouter` | método | `HandleRoute` | public override | Q08 §doc |
| `Server/Routers/USECChanceRouter.cs:14` | `USECChanceRouter` | campo | `_routeNames` | private static readonly | Q08 §doc |
| `Server/Routers/USECChanceRouter.cs:16` | `USECChanceRouter` | campo | `_pmcConfig` | private | Q08 §doc |
| `Server/Routers/USECChanceRouter.cs:18` | `USECChanceRouter` | construtor | `USECChanceRouter` |  | Q08 §doc |
| `Server/Routers/USECChanceRouter.cs:23` | `USECChanceRouter` | método | `HandleRoute` | public override | Q08 §doc |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:12` | `ZoneAndItemPositionsRouter` | campo | `_routeNames` | private static readonly | Q08 §doc |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:14` | `ZoneAndItemPositionsRouter` | construtor | `ZoneAndItemPositionsRouter` |  | Q08 §doc |
| `Server/Routers/ZoneAndItemPositionsRouter.cs:19` | `ZoneAndItemPositionsRouter` | método | `HandleRoute` | public override | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:13` | `AutoDisableSpawningSystemService` | campo | `SPAWNING_MOD_GUIDS` | private readonly | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:15` | `AutoDisableSpawningSystemService` | campo | `_logger` | private | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:16` | `AutoDisableSpawningSystemService` | campo | `_config` | private | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:17` | `AutoDisableSpawningSystemService` | campo | `_loadedMods` | private | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:19` | `AutoDisableSpawningSystemService` | construtor | `AutoDisableSpawningSystemService` |  | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:26` | `AutoDisableSpawningSystemService` | método | `OnLoadIfModIsEnabled` | protected override | Q08 §doc |
| `Server/Services/AutoDisableSpawningSystemService.cs:36` | `AutoDisableSpawningSystemService` | método | `DisableSpawningSystemIfAnotherSpawningModIsLoaded` | private | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:9` | `AbstractService` | propriedade | `Logger` | protected | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:10` | `AbstractService` | propriedade | `Config` | protected | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:12` | `AbstractService` | campo | `_modDisabledMessageLogged` | private static | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:14` | `AbstractService` | construtor | `AbstractService` |  | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:20` | `AbstractService` | método | `OnLoad` | public | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:34` | `AbstractService` | método | `OnLoadIfModIsEnabled` | protected abstract | Q08 §doc |
| `Server/Services/Internal/AbstractService.cs:36` | `AbstractService` | método | `LogModDisabledMessage` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:17` | `BotHostilityAdjustmentService` | campo | `_logger` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:18` | `BotHostilityAdjustmentService` | campo | `_config` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:19` | `BotHostilityAdjustmentService` | campo | `_databaseService` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:20` | `BotHostilityAdjustmentService` | campo | `_pmcConfig` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:22` | `BotHostilityAdjustmentService` | construtor | `BotHostilityAdjustmentService` |  | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:30` | `BotHostilityAdjustmentService` | método | `OnLoadIfModIsEnabled` | protected override | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:45` | `BotHostilityAdjustmentService` | método | `AdjustAllBotHostilityChances` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:62` | `BotHostilityAdjustmentService` | método | `AdjustAllBotHostilityChancesForLocation` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:75` | `BotHostilityAdjustmentService` | método | `AdjustPMCBotHostilityChances` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:118` | `BotHostilityAdjustmentService` | método | `AddMissingPMCRolesToChancedEnemies` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:145` | `BotHostilityAdjustmentService` | método | `AdjustSptPmcHostilityChances` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:175` | `BotHostilityAdjustmentService` | método | `AdjustScavEnemyBotTypes` | private | Q08 §doc |
| `Server/Services/Spawning/BotHostilityAdjustmentService.cs:188` | `BotHostilityAdjustmentService` | método | `AdjustScavEnemyBotType` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:19` | `InitSpawningSystemService` | campo | `_logger` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:20` | `InitSpawningSystemService` | campo | `_config` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:21` | `InitSpawningSystemService` | campo | `_pmcConfig` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:22` | `InitSpawningSystemService` | campo | `_botConfig` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:23` | `InitSpawningSystemService` | campo | `_locationConfig` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:24` | `InitSpawningSystemService` | campo | `_databaseService` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:26` | `InitSpawningSystemService` | construtor | `InitSpawningSystemService` |  | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:36` | `InitSpawningSystemService` | método | `OnLoadIfModIsEnabled` | protected override | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:53` | `InitSpawningSystemService` | método | `EnablePlayerScavGeneration` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:67` | `InitSpawningSystemService` | método | `ShouldDisablePlayerScavConversionChance` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:82` | `InitSpawningSystemService` | método | `DisableRogueSpawningDelayOnLighthouse` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:96` | `InitSpawningSystemService` | método | `RemovePvEPMCWaves` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:110` | `InitSpawningSystemService` | método | `RemovePvEPMCWavesFromLocation` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:129` | `InitSpawningSystemService` | método | `RemoveCustomBotWaves` | private | Q08 §doc |
| `Server/Services/Spawning/InitSpawningSystemService.cs:149` | `InitSpawningSystemService` | método | `UseEFTBotCaps` | private | Q08 §doc |
| `Server/Services/TranslationService.cs:13` | `TranslationService` | campo | `_serverLocalisationService` | private | Q08 §doc |
| `Server/Services/TranslationService.cs:15` | `TranslationService` | campo | `_cachedTranslations` | private | Q08 §doc |
| `Server/Services/TranslationService.cs:17` | `TranslationService` | construtor | `TranslationService` |  | Q08 §doc |
| `Server/Services/TranslationService.cs:22` | `TranslationService` | método | `OnLoadIfModIsEnabled` | protected override | Q08 §doc |
| `Server/Services/TranslationService.cs:27` | `TranslationService` | método | `GetLocalisedValue` | public virtual | Q08 §doc |
| `Server/Services/TranslationService.cs:40` | `TranslationService` | método | `GetLocalisedTraderName` | public | Q08 §doc |
| `Server/Services/TranslationService.cs:41` | `TranslationService` | método | `GetLocalisedItemName` | public | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:13` | `UpdatePMCAndPScavBrainTypesService` | campo | `_pmcConfig` | private | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:14` | `UpdatePMCAndPScavBrainTypesService` | campo | `_botConfig` | private | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:16` | `UpdatePMCAndPScavBrainTypesService` | construtor | `UpdatePMCAndPScavBrainTypesService` |  | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:22` | `UpdatePMCAndPScavBrainTypesService` | método | `OnLoadIfModIsEnabled` | protected override | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:30` | `UpdatePMCAndPScavBrainTypesService` | método | `UpdatePlayerScavBrainConversionChances` | private | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:59` | `UpdatePMCAndPScavBrainTypesService` | método | `RemoveBlacklistedPMCBrains` | private | Q08 §doc |
| `Server/Services/UpdatePMCAndPScavBrainTypesService.cs:76` | `UpdatePMCAndPScavBrainTypesService` | método | `RemoveBlacklistedPlayerScavBrains` | private | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:12` | `ConfigUtil` | campo | `FILENAME_CONFIG` | private const | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:13` | `ConfigUtil` | campo | `FILENAME_EFT_QUEST_SETTINGS` | private const | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:14` | `ConfigUtil` | campo | `FILENAME_ZONE_AND_ITEM_QUEST_POSITIONS` | private const | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:16` | `ConfigUtil` | propriedade | `ConfigFileDirectory` | protected virtual | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:18` | `ConfigUtil` | campo | `_modHelper` | private | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:20` | `ConfigUtil` | campo | `_serverModDirectory` | private | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:34` | `ConfigUtil` | campo | `_currentConfig` | private | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:48` | `ConfigUtil` | campo | `_eftQuestSettings` | private | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:62` | `ConfigUtil` | campo | `_zoneAndItemQuestPositions` | private | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:76` | `ConfigUtil` | construtor | `ConfigUtil` |  | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:81` | `ConfigUtil` | método | `GetServerModDirectory` | private | Q08 §doc |
| `Server/Utils/ConfigUtil.cs:86` | `ConfigUtil` | método | `GetObject` | private | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:5` | `ObjectCache` | campo | `cachedValue` | private | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:7` | `ObjectCache` | construtor | `ObjectCache` |  | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:9` | `ObjectCache` | construtor | `ObjectCache` |  | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:14` | `ObjectCache` | método | `CacheValue` | public | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:19` | `ObjectCache` | método | `CacheValueAndThrowIfNull` | public | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:29` | `ObjectCache` | método | `GetValue` | public | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:34` | `ObjectCache` | método | `GetValueAndThrowIfNull` | public | Q08 §doc |
| `Server/Utils/Internal/ObjectCache.cs:45` | `ObjectCache` | método | `Clone` | private | Q08 §doc |
| `Server/Utils/LoggingUtil.cs:10` | `LoggingUtil` | método | `Debug` | public | Q08 §doc |
| `Server/Utils/LoggingUtil.cs:20` | `LoggingUtil` | método | `Info` | public | Q08 §doc |
| `Server/Utils/LoggingUtil.cs:25` | `LoggingUtil` | método | `Warning` | public | Q08 §doc |
| `Server/Utils/LoggingUtil.cs:30` | `LoggingUtil` | método | `Error` | public | Q08 §doc |
| `Server/Utils/LoggingUtil.cs:35` | `LoggingUtil` | método | `GetLogPrefix` | private | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:10` | `ModIntegrityTestingUtil` | campo | `tests` | private readonly | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:11` | `ModIntegrityTestingUtil` | campo | `_loggingUtil` | private | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:13` | `ModIntegrityTestingUtil` | propriedade | `AllTestsPassed` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:14` | `ModIntegrityTestingUtil` | propriedade | `AnyTestFailed` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:16` | `ModIntegrityTestingUtil` | construtor | `ModIntegrityTestingUtil` |  | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:21` | `ModIntegrityTestingUtil` | método | `AddTest` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:27` | `ModIntegrityTestingUtil` | método | `CreateTestInstance` | private | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:43` | `ModIntegrityTestingUtil` | método | `AddTest` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:54` | `ModIntegrityTestingUtil` | método | `RunAllTests` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:67` | `ModIntegrityTestingUtil` | método | `RunAllTestsAndVerifyAllPassed` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:73` | `ModIntegrityTestingUtil` | método | `LogAllFailureMessages` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTestingUtil.cs:81` | `ModIntegrityTestingUtil` | método | `GetAllFailureMessages` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:7` | `ArrayIsValidTest` | propriedade | `Result` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:8` | `ArrayIsValidTest` | propriedade | `FailureMessage` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:10` | `ArrayIsValidTest` | campo | `_array` | private | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:11` | `ArrayIsValidTest` | campo | `_leftColumnMustBeInts` | private | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:13` | `ArrayIsValidTest` | construtor | `ArrayIsValidTest` |  | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ArrayIsValidTest.cs:19` | `ArrayIsValidTest` | método | `Run` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:7` | `ClientLibraryExistsTest` | campo | `RELATIVE_PATH_TO_CLIENT_MOD` | private const | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:9` | `ClientLibraryExistsTest` | propriedade | `Result` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:10` | `ClientLibraryExistsTest` | propriedade | `FailureMessage` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:12` | `ClientLibraryExistsTest` | campo | `_configUtil` | private | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:14` | `ClientLibraryExistsTest` | construtor | `ClientLibraryExistsTest` |  | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:19` | `ClientLibraryExistsTest` | método | `Run` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/ClientLibraryExistsTest.cs:32` | `ClientLibraryExistsTest` | método | `CheckIfClientModFileExists` | private | Q08 §doc |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:5` | `IModIntegrityTest` | propriedade | `Result` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:6` | `IModIntegrityTest` | propriedade | `FailureMessage` | public | Q08 §doc |
| `Server/Utils/ModIntegrityTests/Internal/IModIntegrityTest.cs:7` | `IModIntegrityTest` | método | `Run` | public | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:14` | `ProfileUtil` | campo | `_databaseService` | private | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:15` | `ProfileUtil` | campo | `_profileHelper` | private | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:16` | `ProfileUtil` | campo | `_timeUtil` | private | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:17` | `ProfileUtil` | campo | `_fenceService` | private | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:19` | `ProfileUtil` | construtor | `ProfileUtil` |  | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:27` | `ProfileUtil` | método | `GetPmcProfile` | public | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:28` | `ProfileUtil` | método | `GetScavProfile` | public | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:30` | `ProfileUtil` | método | `GetBaseScavCooldownTime` | public | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:31` | `ProfileUtil` | método | `GetMaxScavCooldownTime` | public | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:33` | `ProfileUtil` | método | `GetTotalScavCooldownTimeModifier` | public | Q08 §doc |
| `Server/Utils/ProfileUtil.cs:54` | `ProfileUtil` | método | `GetScavCooldownTimeRemaining` | public | Q08 §doc |
