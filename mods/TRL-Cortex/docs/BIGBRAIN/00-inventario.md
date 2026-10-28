# Inventário — BigBrain (references/spt-bigbrain)

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/spt-bigbrain`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **20** · Linhas: **1916**
- Tipos: **26**
- Ocorrências de patch (atributos + alvos): **20**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **1**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `BigBrainPlugin.cs` | 48 | BigBrainPlugin | 01 | 01 §doc |
| `Utils.cs` | 50 | Utils | 01 | 01 §doc |
| `Brains/BrainManager.cs` | 312 | BrainManager, LayerInfo, ExcludeLayerInfo, ExcludedLayerInfo | 01 | 01 §doc |
| `Brains/CustomBrain.cs` | 13 | CustomBrain | 01 | 01 §doc |
| `Brains/CustomLayer.cs` | 48 | CustomLayer, Action, ActionData | 01 | 01 §doc |
| `Brains/CustomLogic.cs` | 22 | CustomLogic | 01 | 01 §doc |
| `Internal/AbstractLayerInfo.cs` | 23 | AbstractLayerInfo | 01 | 01 §doc |
| `Internal/BrainHelpers.cs` | 146 | BrainHelpers | 02 | 02 §doc |
| `Internal/CollectionIntersection.cs` | 55 | CollectionIntersection<T> | 01 | 01 §doc |
| `Internal/CustomLayerWrapper.cs` | 134 | CustomLayerWrapper | 02 | 02 §doc |
| `Internal/CustomLogicWrapper.cs` | 38 | CustomLogicWrapper | 02 | 02 §doc |
| `Internal/ExcludeLayerHelpers.cs` | 240 | ExcludeLayerHelpers | 01 | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs` | 238 | ExcludeLayerSplitter | 01 | 01 §doc |
| `Patches/BotAgentUpdatePatch.cs` | 76 | BotAgentUpdatePatch | 02 | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs` | 76 | BotBaseBrainActivateLayerPatch | 02 | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs` | 62 | BotBaseBrainActivatePatch | 02 | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs` | 110 | BotBaseBrainUpdatePatch | 02 | 02 §doc |
| `Patches/BotBrainCreateLogicNodePatch.cs` | 63 | BotBrainCreateLogicNodePatch | 02 | 02 §doc |
| `Patches/BotStandartBotBrainActivatePatch.cs` | 44 | BotStandartBotBrainActivatePatch | 02 | 02 §doc |
| `VersionChecker/TarkovVersion.cs` | 118 | TarkovVersion, ConfigurationManagerAttributes | 01 | 01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `BigBrainPlugin.cs:12` | class | `BigBrainPlugin` | internal | BaseUnityPlugin | 01 §doc |
| `Utils.cs:9` | class | `Utils` | internal |  | 01 §doc |
| `Brains/BrainManager.cs:14` | class | `BrainManager` | public |  | 01 §doc |
| `Brains/BrainManager.cs:69` | class | `LayerInfo` | public | AbstractLayerInfo | 01 §doc |
| `Brains/BrainManager.cs:95` | class | `ExcludeLayerInfo` | public | AbstractLayerInfo | 01 §doc |
| `Brains/BrainManager.cs:117` | class | `ExcludedLayerInfo` | internal |  | 01 §doc |
| `Brains/CustomBrain.cs:10` | class | `CustomBrain` | public abstract |  | 01 §doc |
| `Brains/CustomLayer.cs:7` | class | `CustomLayer` | public abstract |  | 01 §doc |
| `Brains/CustomLayer.cs:29` | class | `Action` | public |  | 01 §doc |
| `Brains/CustomLayer.cs:43` | class | `ActionData` | public | GClass26 | 01 §doc |
| `Brains/CustomLogic.cs:6` | class | `CustomLogic` | public abstract |  | 01 §doc |
| `Internal/AbstractLayerInfo.cs:10` | class | `AbstractLayerInfo` | public abstract |  | 01 §doc |
| `Internal/BrainHelpers.cs:10` | class | `BrainHelpers` | internal static |  | 02 §doc |
| `Internal/CollectionIntersection.cs:9` | class | `CollectionIntersection<T>` | internal |  | 01 §doc |
| `Internal/CustomLayerWrapper.cs:15` | class | `CustomLayerWrapper` | internal | BaseLogicLayerSimpleAbstractClass | 02 §doc |
| `Internal/CustomLogicWrapper.cs:9` | class | `CustomLogicWrapper` | internal | BaseNodeAbstractClass | 02 §doc |
| `Internal/ExcludeLayerHelpers.cs:13` | class | `ExcludeLayerHelpers` | internal static |  | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:12` | class | `ExcludeLayerSplitter` | internal |  | 01 §doc |
| `Patches/BotAgentUpdatePatch.cs:17` | class | `BotAgentUpdatePatch` | internal | ModulePatch | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs:16` | class | `BotBaseBrainActivateLayerPatch` | internal | ModulePatch | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:15` | class | `BotBaseBrainActivatePatch` | internal | ModulePatch | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:17` | class | `BotBaseBrainUpdatePatch` | internal | ModulePatch | 02 §doc |
| `Patches/BotBrainCreateLogicNodePatch.cs:15` | class | `BotBrainCreateLogicNodePatch` | internal | ModulePatch | 02 §doc |
| `Patches/BotStandartBotBrainActivatePatch.cs:11` | class | `BotStandartBotBrainActivatePatch` | internal | ModulePatch | 02 §doc |
| `VersionChecker/TarkovVersion.cs:16` | class | `TarkovVersion` | public | Attribute | 01 §doc |
| `VersionChecker/TarkovVersion.cs:98` | class | `ConfigurationManagerAttributes` | internal sealed |  | 01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Utils.cs:13` | `Utils` | alvo | `AccessTools.GetDeclaredFields(classType).FirstOrDefault(` | 01 §doc |
| `Utils.cs:19` | `Utils` | alvo | `AccessTools.GetDeclaredProperties(classType).FirstOrDefault(` | 01 §doc |
| `Patches/BotAgentUpdatePatch.cs:21` | `BotAgentUpdatePatch` | alvo | `AccessTools.Method(typeof(AICoreLogicAgentClass), "Update")` | 02 §doc |
| `Patches/BotAgentUpdatePatch.cs:24` | `BotAgentUpdatePatch` | atributo | `[PatchPrefix]` | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs:25` | `BotBaseBrainActivateLayerPatch` | alvo | `AccessTools.Field(aiCoreStrategyClassType, "List_0")` | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs:27` | `BotBaseBrainActivateLayerPatch` | alvo | `AccessTools.GetDeclaredMethods(aiCoreStrategyClassType).Single(x =>` | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs:34` | `BotBaseBrainActivateLayerPatch` | atributo | `[PatchPrefix]` | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:24` | `BotBaseBrainActivatePatch` | alvo | `AccessTools.GetDeclaredFields(baseBrainType).Single(x => x.FieldType == typeof(BotOwner))` | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:25` | `BotBaseBrainActivatePatch` | alvo | `AccessTools.GetDeclaredMethods(aiCoreStrategyType).Single(x =>` | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:31` | `BotBaseBrainActivatePatch` | alvo | `AccessTools.Method(aiCoreStrategyType, "Activate")` | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:34` | `BotBaseBrainActivatePatch` | atributo | `[PatchPrefix]` | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:30` | `BotBaseBrainUpdatePatch` | alvo | `AccessTools.Field(baseBrainType, "Owner")` | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:33` | `BotBaseBrainUpdatePatch` | alvo | `AccessTools.PropertyGetter(aiCoreStrategyType, activeLayerPropertyName)` | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:34` | `BotBaseBrainUpdatePatch` | alvo | `AccessTools.PropertySetter(aiCoreStrategyType, activeLayerPropertyName)` | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:39` | `BotBaseBrainUpdatePatch` | alvo | `AccessTools.Method(aiCoreStrategyType, "Update")` | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:42` | `BotBaseBrainUpdatePatch` | atributo | `[PatchPrefix]` | 02 §doc |
| `Patches/BotBrainCreateLogicNodePatch.cs:20` | `BotBrainCreateLogicNodePatch` | alvo | `AccessTools.GetDeclaredMethods(typeof(StandartBotBrain)).Single(x =>` | 02 §doc |
| `Patches/BotBrainCreateLogicNodePatch.cs:27` | `BotBrainCreateLogicNodePatch` | atributo | `[PatchPrefix]` | 02 §doc |
| `Patches/BotStandartBotBrainActivatePatch.cs:15` | `BotStandartBotBrainActivatePatch` | alvo | `AccessTools.Method(typeof(StandartBotBrain), "Activate")` | 02 §doc |
| `Patches/BotStandartBotBrainActivatePatch.cs:18` | `BotStandartBotBrainActivatePatch` | atributo | `[PatchPostfix]` | 02 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `VersionChecker/TarkovVersion.cs:58` | `TarkovVersion` | `Config.Bind("", "TarkovVersion", "", new ConfigDescription(` | 01 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `BigBrainPlugin.cs:8` | `[BepInPlugin("xyz.drakia.bigbrain", "DrakiaXYZ-BigBrain", "1.4.0")]` | 01 §doc |
| `BigBrainPlugin.cs:10` | `[BepInDependency("com.SPT.core", "4.0.0")]` | 01 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `BigBrainPlugin.cs:15` | `BigBrainPlugin` | propriedade | `BigBrainLogger` | internal static | 01 §doc |
| `BigBrainPlugin.cs:17` | `BigBrainPlugin` | método | `Awake` | public | 01 §doc |
| `Utils.cs:11` | `Utils` | método | `GetFieldByType` | public static | 01 §doc |
| `Utils.cs:17` | `Utils` | método | `GetPropertyNameByType` | public static | 01 §doc |
| `Utils.cs:23` | `Utils` | método | `HasSameContents` | public static | 01 §doc |
| `Utils.cs:38` | `Utils` | método | `CreateCollectionText` | internal static | 01 §doc |
| `Brains/BrainManager.cs:16` | `BrainManager` | campo | `START_LAYER_ID` | public const | 01 §doc |
| `Brains/BrainManager.cs:17` | `BrainManager` | campo | `START_LOGIC_ID` | public const | 01 §doc |
| `Brains/BrainManager.cs:19` | `BrainManager` | campo | `_instance` | private static | 01 §doc |
| `Brains/BrainManager.cs:33` | `BrainManager` | campo | `_allWildSpawnTypes` | private static | 01 §doc |
| `Brains/BrainManager.cs:49` | `BrainManager` | campo | `_currentLayerId` | private static | 01 §doc |
| `Brains/BrainManager.cs:51` | `BrainManager` | campo | `CustomLayers` | internal | 01 §doc |
| `Brains/BrainManager.cs:52` | `BrainManager` | campo | `CustomLogics` | internal | 01 §doc |
| `Brains/BrainManager.cs:53` | `BrainManager` | campo | `CustomLogicList` | internal | 01 §doc |
| `Brains/BrainManager.cs:54` | `BrainManager` | campo | `ExcludeLayers` | internal | 01 §doc |
| `Brains/BrainManager.cs:55` | `BrainManager` | campo | `ActivatedBots` | internal | 01 §doc |
| `Brains/BrainManager.cs:56` | `BrainManager` | campo | `ExcludedLayers` | internal | 01 §doc |
| `Brains/BrainManager.cs:59` | `BrainManager` | propriedade | `CustomLayersReadOnly` | public static | 01 §doc |
| `Brains/BrainManager.cs:60` | `BrainManager` | propriedade | `CustomLogicsReadOnly` | public static | 01 §doc |
| `Brains/BrainManager.cs:61` | `BrainManager` | propriedade | `ExcludeLayersReadOnly` | public static | 01 §doc |
| `Brains/BrainManager.cs:62` | `BrainManager` | propriedade | `ExcludedLayerCount` | public static | 01 §doc |
| `Brains/BrainManager.cs:64` | `BrainManager` | campo | `_strategyField` | private static | 01 §doc |
| `Brains/BrainManager.cs:67` | `BrainManager` | construtor | `BrainManager` |  | 01 §doc |
| `Brains/BrainManager.cs:71` | `LayerInfo` | propriedade | `customLayerType` | public | 01 §doc |
| `Brains/BrainManager.cs:72` | `LayerInfo` | propriedade | `customLayerPriority` | public | 01 §doc |
| `Brains/BrainManager.cs:73` | `LayerInfo` | propriedade | `customLayerId` | public | 01 §doc |
| `Brains/BrainManager.cs:75` | `LayerInfo` | propriedade | `CustomLayerBrains` | public | 01 §doc |
| `Brains/BrainManager.cs:76` | `LayerInfo` | propriedade | `CustomLayerRoles` | public | 01 §doc |
| `Brains/BrainManager.cs:78` | `LayerInfo` | construtor | `LayerInfo` |  | 01 §doc |
| `Brains/BrainManager.cs:88` | `LayerInfo` | construtor | `LayerInfo` |  | 01 §doc |
| `Brains/BrainManager.cs:97` | `ExcludeLayerInfo` | propriedade | `excludeLayerName` | public | 01 §doc |
| `Brains/BrainManager.cs:99` | `ExcludeLayerInfo` | propriedade | `ExcludeLayerBrains` | public | 01 §doc |
| `Brains/BrainManager.cs:100` | `ExcludeLayerInfo` | propriedade | `ExcludeLayerRoles` | public | 01 §doc |
| `Brains/BrainManager.cs:102` | `ExcludeLayerInfo` | construtor | `ExcludeLayerInfo` |  | 01 §doc |
| `Brains/BrainManager.cs:110` | `ExcludeLayerInfo` | construtor | `ExcludeLayerInfo` |  | 01 §doc |
| `Brains/BrainManager.cs:119` | `ExcludedLayerInfo` | propriedade | `BotOwner` | public | 01 §doc |
| `Brains/BrainManager.cs:120` | `ExcludedLayerInfo` | propriedade | `Layer` | public | 01 §doc |
| `Brains/BrainManager.cs:121` | `ExcludedLayerInfo` | propriedade | `BrainName` | public | 01 §doc |
| `Brains/BrainManager.cs:122` | `ExcludedLayerInfo` | propriedade | `LayerName` | public | 01 §doc |
| `Brains/BrainManager.cs:123` | `ExcludedLayerInfo` | propriedade | `Index` | public | 01 §doc |
| `Brains/BrainManager.cs:125` | `ExcludedLayerInfo` | propriedade | `Role` | public | 01 §doc |
| `Brains/BrainManager.cs:127` | `ExcludedLayerInfo` | construtor | `ExcludedLayerInfo` |  | 01 §doc |
| `Brains/BrainManager.cs:138` | `BrainManager` | método | `AddCustomLayer` | public static | 01 §doc |
| `Brains/BrainManager.cs:155` | `BrainManager` | método | `AddCustomLayer` | public static | 01 §doc |
| `Brains/BrainManager.cs:160` | `BrainManager` | método | `AddCustomLayers` | public static | 01 §doc |
| `Brains/BrainManager.cs:165` | `BrainManager` | método | `AddCustomLayers` | public static | 01 §doc |
| `Brains/BrainManager.cs:170` | `BrainManager` | método | `RemoveLayer` | public static | 01 §doc |
| `Brains/BrainManager.cs:195` | `BrainManager` | método | `RemoveLayer` | public static | 01 §doc |
| `Brains/BrainManager.cs:200` | `BrainManager` | método | `RemoveLayers` | public static | 01 §doc |
| `Brains/BrainManager.cs:205` | `BrainManager` | método | `RemoveLayers` | public static | 01 §doc |
| `Brains/BrainManager.cs:210` | `BrainManager` | método | `RestoreLayer` | public static | 01 §doc |
| `Brains/BrainManager.cs:234` | `BrainManager` | método | `RestoreLayer` | public static | 01 §doc |
| `Brains/BrainManager.cs:239` | `BrainManager` | método | `RestoreLayers` | public static | 01 §doc |
| `Brains/BrainManager.cs:244` | `BrainManager` | método | `RestoreLayers` | public static | 01 §doc |
| `Brains/BrainManager.cs:249` | `BrainManager` | método | `IsCustomLayerActive` | public static | 01 §doc |
| `Brains/BrainManager.cs:260` | `BrainManager` | método | `GetActiveLayerName` | public static | 01 §doc |
| `Brains/BrainManager.cs:269` | `BrainManager` | método | `GetActiveLayer` | public static | 01 §doc |
| `Brains/BrainManager.cs:296` | `BrainManager` | método | `GetActiveLogic` | public static | 01 §doc |
| `Brains/CustomLayer.cs:9` | `CustomLayer` | propriedade | `BotOwner` | public | 01 §doc |
| `Brains/CustomLayer.cs:10` | `CustomLayer` | propriedade | `Priority` | public | 01 §doc |
| `Brains/CustomLayer.cs:11` | `CustomLayer` | propriedade | `CurrentAction` | public | 01 §doc |
| `Brains/CustomLayer.cs:13` | `CustomLayer` | construtor | `CustomLayer` |  | 01 §doc |
| `Brains/CustomLayer.cs:19` | `CustomLayer` | método | `GetName` | public abstract | 01 §doc |
| `Brains/CustomLayer.cs:20` | `CustomLayer` | método | `IsActive` | public abstract | 01 §doc |
| `Brains/CustomLayer.cs:21` | `CustomLayer` | método | `GetNextAction` | public abstract | 01 §doc |
| `Brains/CustomLayer.cs:22` | `CustomLayer` | método | `IsCurrentActionEnding` | public abstract | 01 §doc |
| `Brains/CustomLayer.cs:24` | `CustomLayer` | método | `Start` | public virtual | 01 §doc |
| `Brains/CustomLayer.cs:25` | `CustomLayer` | método | `Stop` | public virtual | 01 §doc |
| `Brains/CustomLayer.cs:27` | `CustomLayer` | método | `BuildDebugText` | public virtual | 01 §doc |
| `Brains/CustomLayer.cs:31` | `Action` | propriedade | `Type` | public | 01 §doc |
| `Brains/CustomLayer.cs:32` | `Action` | propriedade | `Reason` | public | 01 §doc |
| `Brains/CustomLayer.cs:33` | `Action` | propriedade | `Data` | public | 01 §doc |
| `Brains/CustomLayer.cs:35` | `Action` | construtor | `Action` |  | 01 §doc |
| `Brains/CustomLogic.cs:8` | `CustomLogic` | propriedade | `BotOwner` | public | 01 §doc |
| `Brains/CustomLogic.cs:10` | `CustomLogic` | construtor | `CustomLogic` |  | 01 §doc |
| `Brains/CustomLogic.cs:15` | `CustomLogic` | método | `Start` | public virtual | 01 §doc |
| `Brains/CustomLogic.cs:16` | `CustomLogic` | método | `Stop` | public virtual | 01 §doc |
| `Brains/CustomLogic.cs:18` | `CustomLogic` | método | `Update` | public abstract | 01 §doc |
| `Brains/CustomLogic.cs:20` | `CustomLogic` | método | `BuildDebugText` | public virtual | 01 §doc |
| `Internal/AbstractLayerInfo.cs:12` | `AbstractLayerInfo` | campo | `brainNames` | internal | 01 §doc |
| `Internal/AbstractLayerInfo.cs:13` | `AbstractLayerInfo` | campo | `roles` | internal | 01 §doc |
| `Internal/AbstractLayerInfo.cs:15` | `AbstractLayerInfo` | método | `AffectsBot` | internal | 01 §doc |
| `Internal/AbstractLayerInfo.cs:17` | `AbstractLayerInfo` | método | `ContainsAll` | internal | 01 §doc |
| `Internal/AbstractLayerInfo.cs:18` | `AbstractLayerInfo` | método | `ContainsAll` | internal | 01 §doc |
| `Internal/AbstractLayerInfo.cs:20` | `AbstractLayerInfo` | método | `ContainsAny` | internal | 01 §doc |
| `Internal/AbstractLayerInfo.cs:21` | `AbstractLayerInfo` | método | `ContainsAny` | internal | 01 §doc |
| `Internal/BrainHelpers.cs:12` | `BrainHelpers` | método | `RemoveAllExcludedLayers` | internal static | 02 §doc |
| `Internal/BrainHelpers.cs:25` | `BrainHelpers` | método | `RemoveLayerForBot` | internal static | 02 §doc |
| `Internal/BrainHelpers.cs:45` | `BrainHelpers` | método | `RemoveLayerForBot` | internal static | 02 §doc |
| `Internal/BrainHelpers.cs:96` | `BrainHelpers` | método | `RestoreLayerForBot` | internal static | 02 §doc |
| `Internal/CollectionIntersection.cs:11` | `CollectionIntersection` | propriedade | `Collection1` | public | 01 §doc |
| `Internal/CollectionIntersection.cs:12` | `CollectionIntersection` | propriedade | `Collection2` | public | 01 §doc |
| `Internal/CollectionIntersection.cs:13` | `CollectionIntersection` | propriedade | `CommonElements` | public | 01 §doc |
| `Internal/CollectionIntersection.cs:14` | `CollectionIntersection` | propriedade | `UniqueCollection1Elements` | public | 01 §doc |
| `Internal/CollectionIntersection.cs:15` | `CollectionIntersection` | propriedade | `UniqueCollection2Elements` | public | 01 §doc |
| `Internal/CollectionIntersection.cs:17` | `CollectionIntersection` | propriedade | `HasCommonAndUniqueElements` | public | 01 §doc |
| `Internal/CollectionIntersection.cs:19` | `CollectionIntersection` | construtor | `CollectionIntersection` |  | 01 §doc |
| `Internal/CollectionIntersection.cs:29` | `CollectionIntersection` | método | `GetUniqueElementCollections` | public | 01 §doc |
| `Internal/CollectionIntersection.cs:42` | `CollectionIntersection` | método | `GetAllElementCollections` | public | 01 §doc |
| `Internal/CustomLayerWrapper.cs:17` | `CustomLayerWrapper` | campo | `_currentLogicId` | private static | 02 §doc |
| `Internal/CustomLayerWrapper.cs:19` | `CustomLayerWrapper` | campo | `Logger` | protected | 02 §doc |
| `Internal/CustomLayerWrapper.cs:20` | `CustomLayerWrapper` | campo | `customLayer` | private readonly | 02 §doc |
| `Internal/CustomLayerWrapper.cs:21` | `CustomLayerWrapper` | campo | `endAction` | private | 02 §doc |
| `Internal/CustomLayerWrapper.cs:22` | `CustomLayerWrapper` | campo | `continueAction` | private | 02 §doc |
| `Internal/CustomLayerWrapper.cs:24` | `CustomLayerWrapper` | construtor | `CustomLayerWrapper` |  | 02 §doc |
| `Internal/CustomLayerWrapper.cs:30` | `CustomLayerWrapper` | método | `GetDecision` | public override | 02 §doc |
| `Internal/CustomLayerWrapper.cs:55` | `CustomLayerWrapper` | método | `Name` | public override | 02 §doc |
| `Internal/CustomLayerWrapper.cs:60` | `CustomLayerWrapper` | método | `ShallUseNow` | public override | 02 §doc |
| `Internal/CustomLayerWrapper.cs:65` | `CustomLayerWrapper` | método | `ShallEndCurrentDecision` | public override | 02 §doc |
| `Internal/CustomLayerWrapper.cs:89` | `CustomLayerWrapper` | método | `Start` | public | 02 §doc |
| `Internal/CustomLayerWrapper.cs:94` | `CustomLayerWrapper` | método | `Stop` | public | 02 §doc |
| `Internal/CustomLayerWrapper.cs:101` | `CustomLayerWrapper` | método | `StopCurrentLogic` | private | 02 §doc |
| `Internal/CustomLayerWrapper.cs:111` | `CustomLayerWrapper` | método | `GetLogicInstance` | static internal | 02 §doc |
| `Internal/CustomLayerWrapper.cs:128` | `CustomLayerWrapper` | método | `CustomLayer` | internal | 02 §doc |
| `Internal/CustomLogicWrapper.cs:11` | `CustomLogicWrapper` | campo | `customLogic` | private | 02 §doc |
| `Internal/CustomLogicWrapper.cs:13` | `CustomLogicWrapper` | construtor | `CustomLogicWrapper` |  | 02 §doc |
| `Internal/CustomLogicWrapper.cs:18` | `CustomLogicWrapper` | método | `UpdateNodeByBrain` | public override | 02 §doc |
| `Internal/CustomLogicWrapper.cs:23` | `CustomLogicWrapper` | método | `Start` | public | 02 §doc |
| `Internal/CustomLogicWrapper.cs:28` | `CustomLogicWrapper` | método | `Stop` | public | 02 §doc |
| `Internal/CustomLogicWrapper.cs:33` | `CustomLogicWrapper` | método | `CustomLogic` | internal | 02 §doc |
| `Internal/ExcludeLayerHelpers.cs:15` | `ExcludeLayerHelpers` | método | `IsAffectedByLayer` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:20` | `ExcludeLayerHelpers` | método | `IsAffectedBySettings` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:35` | `ExcludeLayerHelpers` | método | `DoesLayerExist` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:40` | `ExcludeLayerHelpers` | método | `GetFirstMatch` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:53` | `ExcludeLayerHelpers` | método | `GetFirstWithOneOrMoreOfEachSetting` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:66` | `ExcludeLayerHelpers` | método | `HasSameSettings` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:81` | `ExcludeLayerHelpers` | método | `HasSameSettings` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:106` | `ExcludeLayerHelpers` | método | `HasOneOrMoreOfEachSetting` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:131` | `ExcludeLayerHelpers` | método | `RemoveAllWithOneOrMoreOfEachSetting` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:168` | `ExcludeLayerHelpers` | método | `RemoveDuplicates` | internal static | 01 §doc |
| `Internal/ExcludeLayerHelpers.cs:225` | `ExcludeLayerHelpers` | método | `WriteAllToConsole` | internal static | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:14` | `ExcludeLayerSplitter` | campo | `_layerName` | private | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:15` | `ExcludeLayerSplitter` | campo | `_brainNames` | private | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:16` | `ExcludeLayerSplitter` | campo | `_roles` | private | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:20` | `ExcludeLayerSplitter` | construtor | `ExcludeLayerSplitter` |  | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:27` | `ExcludeLayerSplitter` | método | `SplitOrAddLayersForSettings` | internal static | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:32` | `ExcludeLayerSplitter` | método | `SplitLayersForSettings` | internal static | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:37` | `ExcludeLayerSplitter` | método | `splitOrAddLayersForSettings` | private | 01 §doc |
| `Internal/ExcludeLayerSplitter.cs:66` | `ExcludeLayerSplitter` | método | `splitLayersForSettings` | private | 01 §doc |
| `Patches/BotAgentUpdatePatch.cs:19` | `BotAgentUpdatePatch` | método | `GetTargetMethod` | protected override | 02 §doc |
| `Patches/BotAgentUpdatePatch.cs:25` | `BotAgentUpdatePatch` | método | `PatchPrefix` | public static | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs:18` | `BotBaseBrainActivateLayerPatch` | campo | `_activeLayerListField` | private static | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs:20` | `BotBaseBrainActivateLayerPatch` | método | `GetTargetMethod` | protected override | 02 §doc |
| `Patches/BotBaseBrainActivateLayerPatch.cs:35` | `BotBaseBrainActivateLayerPatch` | método | `PatchPrefix` | public static | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:17` | `BotBaseBrainActivatePatch` | campo | `_botOwnerField` | private static | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:18` | `BotBaseBrainActivatePatch` | campo | `_addLayerMethod` | private static | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:19` | `BotBaseBrainActivatePatch` | método | `GetTargetMethod` | protected override | 02 §doc |
| `Patches/BotBaseBrainActivatePatch.cs:35` | `BotBaseBrainActivatePatch` | método | `PatchPrefix` | public static | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:19` | `BotBaseBrainUpdatePatch` | campo | `_activeLayerGetter` | private static | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:20` | `BotBaseBrainUpdatePatch` | campo | `_activeLayerSetter` | private static | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:21` | `BotBaseBrainUpdatePatch` | campo | `_activeLayerListField` | private static | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:22` | `BotBaseBrainUpdatePatch` | campo | `_onLayerChangedToField` | private static | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:23` | `BotBaseBrainUpdatePatch` | campo | `_ownerField` | private static | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:25` | `BotBaseBrainUpdatePatch` | método | `GetTargetMethod` | protected override | 02 §doc |
| `Patches/BotBaseBrainUpdatePatch.cs:43` | `BotBaseBrainUpdatePatch` | método | `PatchPrefix` | public static | 02 §doc |
| `Patches/BotBrainCreateLogicNodePatch.cs:18` | `BotBrainCreateLogicNodePatch` | método | `GetTargetMethod` | protected override | 02 §doc |
| `Patches/BotBrainCreateLogicNodePatch.cs:28` | `BotBrainCreateLogicNodePatch` | método | `PatchPrefix` | public static | 02 §doc |
| `Patches/BotStandartBotBrainActivatePatch.cs:13` | `BotStandartBotBrainActivatePatch` | método | `GetTargetMethod` | protected override | 02 §doc |
| `Patches/BotStandartBotBrainActivatePatch.cs:19` | `BotStandartBotBrainActivatePatch` | método | `PatchPostfix` | public static | 02 §doc |
| `VersionChecker/TarkovVersion.cs:18` | `TarkovVersion` | campo | `version` | private | 01 §doc |
| `VersionChecker/TarkovVersion.cs:19` | `TarkovVersion` | construtor | `TarkovVersion` |  | 01 §doc |
| `VersionChecker/TarkovVersion.cs:20` | `TarkovVersion` | construtor | `TarkovVersion` |  | 01 §doc |
| `VersionChecker/TarkovVersion.cs:45` | `TarkovVersion` | método | `CheckEftVersion` | public static | 01 §doc |
| `VersionChecker/TarkovVersion.cs:76` | `TarkovVersion` | método | `ErrorLabelDrawer` | static | 01 §doc |
| `VersionChecker/TarkovVersion.cs:100` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:101` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:102` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:103` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:104` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:105` | `ConfigurationManagerAttributes` | campo | `Category` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:106` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:107` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:108` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:109` | `ConfigurationManagerAttributes` | campo | `Description` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:110` | `ConfigurationManagerAttributes` | campo | `DispName` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:111` | `ConfigurationManagerAttributes` | campo | `Order` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:112` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:113` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:114` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | 01 §doc |
| `VersionChecker/TarkovVersion.cs:115` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | 01 §doc |
