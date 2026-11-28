# Inventário — SAIN 4.4.3 — S01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **20** · Linhas: **3147**
- Tipos: **25**
- Ocorrências de patch (atributos + alvos): **9**
- Chamadas BigBrain: **60** · Entradas de configuração (`.Bind`): **2**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/GlobalSuppressions.cs` | 28 | | S01 | S01 §doc |
| `SAIN/Interfaces.cs` | 37 | ESAINTickState, IBotClass, IBotDecisionClas| S01 | S01 §doc |
| `SAIN/Interop/SAINExternal.cs` | 277 | SAINExternal, ECombatReaso| S01 | S01 §doc |
| `SAIN/Interop/SAINInterop.cs` | 306 | SAINInterop, ExtractionInf| S01 | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs` | 42 | AssemblyInfoClas| S01 | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs` | 511 | BigBrainHandler, BrainAssignmen| S01 | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs` | 96 | ConfigEditingTracke| S01 | S01 §doc |
| `SAIN/Plugin/ModDetection.cs` | 150 | ModDetection, FikaIntero| S01 | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs` | 177 | PresetHandle| S01 | S01 §doc |
| `SAIN/Plugin/SAINDifficulty.cs` | 13 | SAINDifficult| S01 | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs` | 869 | SAINDifficultyClas| S01 | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs` | 268 | SAINEnableClas| S01 | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttribute| S01 | S01 §doc |
| `SAIN/SAINPlugin.cs` | 108 | SAINPlugi| S01 | S01 §doc |
| `SAINServerMod/Models/Preset/Personalities/EPersonality.cs` | 19 | EPersonalit| S01 | S01 §doc |
| `SAINServerMod/Models/Preset/Personalities/NicknamesModel.cs` | 19 | NicknamesMode| S01 | S01 §doc |
| `SAINServerMod/OnLoad/PreSptLoad.cs` | 14 | PreSptLoa| S01 | S01 §doc |
| `SAINServerMod/Routers/Static/SAINStaticRouter.cs` | 21 | SAINStaticRoute| S01 | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs` | 20 | SAINServermodMetadat| S01 | S01 §doc |
| `SAINServerMod/Services/ConfigService.cs` | 23 | ConfigServic| S01 | S01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Interfaces.cs:7` | enum | `ESAINTickState` | public |  | S01 §doc |
| `SAIN/Interfaces.cs:19` | interface | `IBotClass` | public | IDisposable | S01 §doc |
| `SAIN/Interfaces.cs:34` | interface | `IBotDecisionClass` | public |  | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:14` | class | `SAINExternal` | public static |  | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:268` | enum | `ECombatReason` | public |  | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:16` | class | `SAINInterop` | internal static |  | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:290` | class | `ExtractionInfo` | public |  | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:10` | class | `AssemblyInfoClass` | public static |  | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:15` | class | `BigBrainHandler` | public static |  | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:94` | class | `BrainAssignment` | public static |  | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:8` | class | `ConfigEditingTracker` | internal static |  | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:11` | class | `ModDetection` | public static |  | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:33` | class | `FikaInterop` | public static |  | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:9` | class | `PresetHandler` | internal |  | S01 §doc |
| `SAIN/Plugin/SAINDifficulty.cs:3` | enum | `SAINDifficulty` | public |  | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:9` | class | `SAINDifficultyClass` | internal static |  | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:10` | class | `SAINEnableClass` | public static |  | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | S01 §doc |
| `SAIN/SAINPlugin.cs:21` | class | `SAINPlugin` | public | BaseUnityPlugin | S01 §doc |
| `SAINServerMod/Models/Preset/Personalities/EPersonality.cs:3` | enum | `EPersonality` | public |  | S01 §doc |
| `SAINServerMod/Models/Preset/Personalities/NicknamesModel.cs:3` | class | `NicknamesModel` | public sealed |  | S01 §doc |
| `SAINServerMod/OnLoad/PreSptLoad.cs:8` | class | `PreSptLoad` | public sealed | IOnLoad | S01 §doc |
| `SAINServerMod/Routers/Static/SAINStaticRouter.cs:10` | class | `SAINStaticRouter` | public sealed |  | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:7` | record | `SAINServermodMetadata` | public sealed | AbstractModMetadata | S01 §doc |
| `SAINServerMod/Services/ConfigService.cs:10` | class | `ConfigService` | public sealed |  | S01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Interop/SAINInterop.cs:69` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "ExtractBot")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:70` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TrySetExfilForBot")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:71` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IsPathTowardEnemy")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:72` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TimeSinceSenseEnemy")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:73` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "CanBotQuest")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:74` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractedBots")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:75` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractionInfos")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:77` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IgnoreHearing")` | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:78` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetPersonality")` | S01 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `SAIN/Plugin/BigBrainHandler.cs:308` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:309` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:310` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:311` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:315` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:323` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:324` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:325` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:326` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:330` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:338` | `BrainAssignment` | `BrainManager.RemoveLayers(SAINLayerNames, brainNames);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:339` | `BrainAssignment` | `BrainManager.RestoreLayers(layerNames, brainNames);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:345` | `BrainAssignment` | `BrainManager.RestoreLayers(SAINLayerNames, brainNames);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:346` | `BrainAssignment` | `BrainManager.RemoveLayers(layerNames, brainNames);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:359` | `BrainAssignment` | `BrainManager.RemoveLayers(SAINLayerNames, brainNames, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:360` | `BrainAssignment` | `BrainManager.RestoreLayers(layerNames, brainNames, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:366` | `BrainAssignment` | `BrainManager.RestoreLayers(SAINLayerNames, brainNames, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:367` | `BrainAssignment` | `BrainManager.RemoveLayers(layerNames, brainNames, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:376` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), pmcBrain, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:377` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), pmcBrain, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:378` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), pmcBrain, settings.SAINExtractLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:379` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), pmcBrain, settings.SAINCombatSquadLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:380` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), pmcBrain, settings.SAINCombatSoloLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:394` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:395` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:396` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:397` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:398` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:408` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), raiderBrain, 99, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:409` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), raiderBrain, 80, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:410` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), raiderBrain, settings.SAINExtractLayerPriority, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:411` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), raiderBrain, settings.SAINCombatSquadLayerPriority, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:412` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), raiderBrain, settings.SAINCombatSoloLayerPriority, roles);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:421` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:422` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:423` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:424` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:425` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:434` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:435` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:436` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:437` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:438` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:447` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:448` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:449` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:450` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:451` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:460` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:461` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:462` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 70);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:463` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 69);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:472` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:473` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:474` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 70);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:475` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 69);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:482` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:483` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:484` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 64);` | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:485` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 62);` | S01 §doc |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `SAIN/SAINPlugin.cs:69` | `SAINPlugin` | `OpenEditorButton = Config.Bind(category, "Open Editor", false, "Opens the Editor on press");` | S01 §doc |
| `SAIN/SAINPlugin.cs:70` | `SAINPlugin` | `OpenEditorConfigEntry = Config.Bind(` | S01 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `SAIN/SAINPlugin.cs:15` | `[BepInPlugin(SAINGUID, SAINName, SAINVersion)]` | S01 §doc |
| `SAIN/SAINPlugin.cs:16` | `[BepInDependency(BigBrainGUID, BigBrainVersion)]` | S01 §doc |
| `SAIN/SAINPlugin.cs:18` | `[BepInProcess(EscapeFromTarkov)]` | S01 §doc |
| `SAIN/SAINPlugin.cs:19` | `[BepInIncompatibility("com.dvize.BushNoESP")]` | S01 §doc |
| `SAIN/SAINPlugin.cs:20` | `[BepInIncompatibility("com.dvize.NoGrenadeESP")]` | S01 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Interop/SAINExternal.cs:16` | `SAINExternal` | método | `IgnoreHearing` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:28` | `SAINExternal` | método | `GetPersonality` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:38` | `SAINExternal` | método | `GetBotComponent` | private static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:47` | `SAINExternal` | método | `ExtractBot` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:60` | `SAINExternal` | método | `GetExtractedBots` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:82` | `SAINExternal` | método | `GetExtractionInfos` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:104` | `SAINExternal` | método | `TrySetExfilForBot` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:132` | `SAINExternal` | método | `TimeSinceSenseEnemy` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:149` | `SAINExternal` | método | `IsPathTowardEnemy` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:172` | `SAINExternal` | método | `CanBotQuest` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:200` | `SAINExternal` | método | `IsQuestTowardTarget` | public static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:215` | `SAINExternal` | método | `IsBotSearching` | private static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:227` | `SAINExternal` | método | `IsBotInCombat` | private static | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:229` | `SAINExternal` | campo | `TimeSinceSeenThreshold` | const | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:230` | `SAINExternal` | campo | `TimeSinceHeardThreshold` | const | S01 §doc |
| `SAIN/Interop/SAINExternal.cs:231` | `SAINExternal` | campo | `TimeSinceUnderFireThreshold` | const | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:18` | `SAINInterop` | campo | `_SAINLoadedChecked` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:19` | `SAINInterop` | campo | `_SAINInteropInited` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:21` | `SAINInterop` | campo | `_IsSAINLoaded` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:22` | `SAINInterop` | campo | `_SAINExternalType` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:24` | `SAINInterop` | campo | `_ExtractBotMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:25` | `SAINInterop` | campo | `_SetExfilForBotMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:26` | `SAINInterop` | campo | `_IsPathTowardEnemyMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:27` | `SAINInterop` | campo | `_TimeSinceSenseEnemyMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:28` | `SAINInterop` | campo | `_CanBotQuestMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:29` | `SAINInterop` | campo | `_GetExtractedBotsMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:30` | `SAINInterop` | campo | `_GetExtractionInfosMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:31` | `SAINInterop` | campo | `_IgnoreHearingMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:32` | `SAINInterop` | campo | `_GetPersonalityMethod` | private static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:37` | `SAINInterop` | método | `IsSAINLoaded` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:52` | `SAINInterop` | método | `Init` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:93` | `SAINInterop` | método | `IgnoreHearing` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:118` | `SAINInterop` | método | `GetPersonality` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:145` | `SAINInterop` | método | `GetExtractedBots` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:171` | `SAINInterop` | método | `GetExtractedBots` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:195` | `SAINInterop` | método | `TryExtractBot` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:213` | `SAINInterop` | método | `TrySetExfilForBot` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:236` | `SAINInterop` | método | `IsPathTowardEnemy` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:259` | `SAINInterop` | método | `CanBotQuest` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:274` | `SAINInterop` | método | `TimeSinceSenseEnemy` | public static | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:292` | `ExtractionInfo` | construtor | `ExtractionInfo` |  | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:301` | `ExtractionInfo` | campo | `BotNickname` | public readonly | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:302` | `ExtractionInfo` | campo | `ProfileID` | public readonly | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:303` | `ExtractionInfo` | campo | `Reason` | public readonly | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:304` | `ExtractionInfo` | campo | `ExtractionPoint` | public readonly | S01 §doc |
| `SAIN/Interop/SAINInterop.cs:305` | `ExtractionInfo` | campo | `TimeExtracted` | public readonly | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:12` | `AssemblyInfoClass` | campo | `Title` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:13` | `AssemblyInfoClass` | campo | `Description` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:14` | `AssemblyInfoClass` | campo | `Configuration` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:15` | `AssemblyInfoClass` | campo | `Company` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:16` | `AssemblyInfoClass` | campo | `Product` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:17` | `AssemblyInfoClass` | campo | `Copyright` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:18` | `AssemblyInfoClass` | campo | `Trademark` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:19` | `AssemblyInfoClass` | campo | `Culture` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:21` | `AssemblyInfoClass` | campo | `TarkovVersion` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:23` | `AssemblyInfoClass` | campo | `EscapeFromTarkov` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:25` | `AssemblyInfoClass` | campo | `SAINGUID` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:26` | `AssemblyInfoClass` | campo | `SAINName` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:27` | `AssemblyInfoClass` | campo | `SAINVersion` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:28` | `AssemblyInfoClass` | campo | `SAINPresetVersion` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:30` | `AssemblyInfoClass` | campo | `SPTVersion` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:32` | `AssemblyInfoClass` | campo | `RealismModKey` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:34` | `AssemblyInfoClass` | campo | `SPTGUID` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:35` | `AssemblyInfoClass` | campo | `QuestingBotsGUID` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:36` | `AssemblyInfoClass` | campo | `FikaGUID` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:37` | `AssemblyInfoClass` | campo | `FikaHeadlessGUID` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:38` | `AssemblyInfoClass` | campo | `LootingBotsGUID` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:40` | `AssemblyInfoClass` | campo | `BigBrainGUID` | public const | S01 §doc |
| `SAIN/Plugin/AssemblyInfoClass.cs:41` | `AssemblyInfoClass` | campo | `BigBrainVersion` | public const | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:17` | `BigBrainHandler` | campo | `INCLUDE_RAIDER_BRAIN_FOR_PMCS` | public const | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:19` | `BigBrainHandler` | campo | `_commonVanillaLayersToRemove` | private static readonly | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:34` | `BigBrainHandler` | campo | `_SAINLayers` | private static readonly | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:35` | `BigBrainHandler` | campo | `_SAINLayerNames` | private static readonly | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:63` | `BigBrainHandler` | método | `Init` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:68` | `BigBrainHandler` | método | `FindAllSAINLayers` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:92` | `BigBrainHandler` | campo | `BigBrainInitialized` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:96` | `BrainAssignment` | método | `Init` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:113` | `BrainAssignment` | método | `ToggleVanillaLayersForAllBots` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:124` | `BrainAssignment` | método | `ToggleVanillaLayersForPMCs` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:148` | `BrainAssignment` | método | `ToggleVanillaLayersForScavs` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:166` | `BrainAssignment` | método | `ToggleVanillaLayersForRaiders` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:185` | `BrainAssignment` | método | `ToggleVanillaLayersForOthers` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:194` | `BrainAssignment` | método | `ToggleVanillaLayersForRogues` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:213` | `BrainAssignment` | método | `ToggleVanillaLayersForBloodHounds` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:232` | `BrainAssignment` | método | `ToggleVanillaLayersForBosses` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:254` | `BrainAssignment` | método | `ToggleVanillaLayersForFollowers` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:277` | `BrainAssignment` | método | `ToggleVanillaLayersForGoons` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:294` | `BrainAssignment` | método | `ToggleVanillaLayersForBrains` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:299` | `BrainAssignment` | método | `ToggleVanillaLayersForBrainsAndRoles` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:304` | `BrainAssignment` | método | `AddCustomLayersToBrains` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:319` | `BrainAssignment` | método | `AddCustomLayersToBrainsAndRoles` | public static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:334` | `BrainAssignment` | método | `ToggleVanillaLayers` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:350` | `BrainAssignment` | método | `ToggleVanillaLayers` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:371` | `BrainAssignment` | método | `AddCustomLayersToPMCs` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:388` | `BrainAssignment` | método | `AddCustomLayersToScavs` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:403` | `BrainAssignment` | método | `AddCustomLayersToRaiders` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:415` | `BrainAssignment` | método | `AddCustomLayersToOthers` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:428` | `BrainAssignment` | método | `AddCustomLayersToRogues` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:441` | `BrainAssignment` | método | `AddCustomLayersToBloodHounds` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:454` | `BrainAssignment` | método | `AddCustomLayersToBosses` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:466` | `BrainAssignment` | método | `AddCustomLayersToFollowers` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:478` | `BrainAssignment` | método | `AddCustomLayersToGoons` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:488` | `BrainAssignment` | método | `CheckExtractEnabled` | private static | S01 §doc |
| `SAIN/Plugin/BigBrainHandler.cs:496` | `BrainAssignment` | método | `GetBrainList` | private static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:10` | `ConfigEditingTracker` | método | `Update` | public static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:15` | `ConfigEditingTracker` | propriedade | `SettingChangedThisFrame` | public static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:17` | `ConfigEditingTracker` | método | `Add` | public static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:24` | `ConfigEditingTracker` | método | `AddConfigValue` | private static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:34` | `ConfigEditingTracker` | método | `Remove` | public static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:40` | `ConfigEditingTracker` | método | `WasEdited` | public static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:45` | `ConfigEditingTracker` | método | `Clear` | public static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:52` | `ConfigEditingTracker` | método | `GetUnsavedValuesString` | public static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:57` | `ConfigEditingTracker` | campo | `_float` | private static readonly | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:58` | `ConfigEditingTracker` | campo | `_bool` | private static readonly | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:60` | `ConfigEditingTracker` | método | `AddToStringBuilder` | private static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:76` | `ConfigEditingTracker` | método | `ClearAndCreateStringBuilder` | private static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:87` | `ConfigEditingTracker` | campo | `_unsavedValues` | private static | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:88` | `ConfigEditingTracker` | campo | `_stringBuilder` | private static readonly | S01 §doc |
| `SAIN/Plugin/ConfigEditingTracker.cs:95` | `ConfigEditingTracker` | campo | `EditedConfigValues` | public static readonly | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:13` | `ModDetection` | construtor | `ModDetection` |  | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:18` | `ModDetection` | método | `ManualUpdate` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:27` | `ModDetection` | propriedade | `LootingBotsLoaded` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:28` | `ModDetection` | propriedade | `RealismLoaded` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:29` | `ModDetection` | propriedade | `QuestingBotsLoaded` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:30` | `ModDetection` | propriedade | `ProjectFikaLoaded` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:31` | `ModDetection` | propriedade | `ProjectFikaHeadlessLoaded` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:35` | `FikaInterop` | propriedade | `FikaAssembly` | private static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:36` | `FikaInterop` | propriedade | `FikaBackendUtils` | private static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:37` | `FikaInterop` | propriedade | `IsServerProperty` | private static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:38` | `FikaInterop` | propriedade | `IsClientProperty` | private static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:40` | `FikaInterop` | método | `InitializeInterop` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:61` | `FikaInterop` | método | `IsServer` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:71` | `FikaInterop` | método | `IsClient` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:82` | `ModDetection` | método | `CheckPlugins` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:116` | `ModDetection` | método | `UpdateArmorClassCoef` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:129` | `ModDetection` | método | `ModDetectionGUI` | public static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:142` | `ModDetection` | método | `IsDetected` | private static | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:148` | `ModDetection` | campo | `ModsCheckTimer` | private static readonly | S01 §doc |
| `SAIN/Plugin/ModDetection.cs:149` | `ModDetection` | campo | `ModsChecked` | private static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:11` | `PresetHandler` | campo | `DefaultPreset` | public const | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:12` | `PresetHandler` | campo | `DefaultPresetDescription` | public const | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:14` | `PresetHandler` | campo | `Settings` | private const | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:16` | `PresetHandler` | campo | `OnPresetUpdated` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:17` | `PresetHandler` | campo | `OnEditorSettingsChanged` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:19` | `PresetHandler` | campo | `CustomPresetOptions` | public static readonly | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:21` | `PresetHandler` | campo | `LoadedPreset` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:23` | `PresetHandler` | campo | `EditorDefaults` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:25` | `PresetHandler` | método | `LoadCustomPresetOptions` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:30` | `PresetHandler` | método | `Init` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:42` | `PresetHandler` | método | `LoadPresetDefinition` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:64` | `PresetHandler` | método | `SavePresetDefinition` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:84` | `PresetHandler` | método | `loadDefault` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:93` | `PresetHandler` | método | `InitPresetFromDefinition` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:125` | `PresetHandler` | método | `ExportEditorDefaults` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:139` | `PresetHandler` | método | `ImportEditorDefaults` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:151` | `PresetHandler` | método | `UpdateExistingBots` | public static | S01 §doc |
| `SAIN/Plugin/PresetHandler.cs:159` | `PresetHandler` | método | `CheckIfPresetLoaded` | private static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:11` | `SAINDifficultyClass` | campo | `PresetNameEasy` | private const | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:12` | `SAINDifficultyClass` | campo | `PresetNameNormal` | private const | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:13` | `SAINDifficultyClass` | campo | `PresetNameHard` | private const | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:14` | `SAINDifficultyClass` | campo | `PresetNameHarderPMCs` | private const | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:15` | `SAINDifficultyClass` | campo | `DefaultPresetDescription` | private const | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:16` | `SAINDifficultyClass` | campo | `PresetNameVeryHard` | private const | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:17` | `SAINDifficultyClass` | campo | `PresetNameImpossible` | private const | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:19` | `SAINDifficultyClass` | campo | `DefaultPresetDefinitions` | public static readonly | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:21` | `SAINDifficultyClass` | construtor | `SAINDifficultyClass` |  | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:74` | `SAINDifficultyClass` | método | `GetDefaultPreset` | public static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:109` | `SAINDifficultyClass` | método | `CreateEasyPreset` | private static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:201` | `SAINDifficultyClass` | método | `CreateNormalPreset` | private static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:295` | `SAINDifficultyClass` | método | `CreateBasePreset` | private static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:623` | `SAINDifficultyClass` | método | `CreateHarderPMCsPreset` | private static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:630` | `SAINDifficultyClass` | método | `ApplyHarderPMCs` | private static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:693` | `SAINDifficultyClass` | método | `CreateVeryHardPreset` | private static | S01 §doc |
| `SAIN/Plugin/SAINDifficultyClass.cs:779` | `SAINDifficultyClass` | método | `CreateImpossiblePreset` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:12` | `SAINEnableClass` | construtor | `SAINEnableClass` |  | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:17` | `SAINEnableClass` | campo | `ExcludedBots` | private static readonly | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:18` | `SAINEnableClass` | campo | `EnabledBots` | private static readonly | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:23` | `SAINEnableClass` | método | `IsSAINDisabledForBot` | public static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:73` | `SAINEnableClass` | método | `IsSAINDisabledForBot` | public static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:114` | `SAINEnableClass` | método | `Clear` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:120` | `SAINEnableClass` | método | `ClearBot` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:134` | `SAINEnableClass` | método | `IsBotExcluded` | public static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:142` | `SAINEnableClass` | método | `IsBotExcluded` | public static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:165` | `SAINEnableClass` | método | `ShallExludeByWildSpawnType` | public static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:174` | `SAINEnableClass` | método | `IsAlwaysEnabled` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:179` | `SAINEnableClass` | método | `ExcludeBoss` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:184` | `SAINEnableClass` | método | `ExcludeGoons` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:189` | `SAINEnableClass` | método | `ExcludeFollower` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:194` | `SAINEnableClass` | método | `ExcludeScav` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:199` | `SAINEnableClass` | método | `ExcludeOthers` | private static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:225` | `SAINEnableClass` | método | `IsPlayerScav` | public static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:241` | `SAINEnableClass` | método | `IsBotInCombat` | public static | S01 §doc |
| `SAIN/Plugin/SAINEnableClass.cs:247` | `SAINEnableClass` | método | `GetSAIN` | public static | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:45` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:85` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:90` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:95` | `ConfigurationManagerAttributes` | campo | `Category` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:100` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:105` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:111` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:117` | `ConfigurationManagerAttributes` | campo | `Description` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:122` | `ConfigurationManagerAttributes` | campo | `DispName` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:128` | `ConfigurationManagerAttributes` | campo | `Order` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:133` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:138` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:143` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | S01 §doc |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:148` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | S01 §doc |
| `SAIN/SAINPlugin.cs:23` | `SAINPlugin` | campo | `_patchManager` | private | S01 §doc |
| `SAIN/SAINPlugin.cs:50` | `SAINPlugin` | campo | `ForceSoloDecision` | public static | S01 §doc |
| `SAIN/SAINPlugin.cs:52` | `SAINPlugin` | campo | `ForceSquadDecision` | public static | S01 §doc |
| `SAIN/SAINPlugin.cs:54` | `SAINPlugin` | campo | `ForceSelfDecision` | public static | S01 §doc |
| `SAIN/SAINPlugin.cs:56` | `SAINPlugin` | método | `Awake` | public | S01 §doc |
| `SAIN/SAINPlugin.cs:66` | `SAINPlugin` | método | `BindConfigs` | private | S01 §doc |
| `SAIN/SAINPlugin.cs:78` | `SAINPlugin` | propriedade | `OpenEditorButton` | public static | S01 §doc |
| `SAIN/SAINPlugin.cs:80` | `SAINPlugin` | propriedade | `OpenEditorConfigEntry` | public static | S01 §doc |
| `SAIN/SAINPlugin.cs:87` | `SAINPlugin` | método | `Update` | public | S01 §doc |
| `SAIN/SAINPlugin.cs:94` | `SAINPlugin` | método | `Start` | public | S01 §doc |
| `SAIN/SAINPlugin.cs:99` | `SAINPlugin` | método | `LateUpdate` | public | S01 §doc |
| `SAIN/SAINPlugin.cs:104` | `SAINPlugin` | método | `OnGUI` | public | S01 §doc |
| `SAINServerMod/Models/Preset/Personalities/NicknamesModel.cs:5` | `NicknamesModel` | propriedade | `NicknamePersonalities` | public | S01 §doc |
| `SAINServerMod/OnLoad/PreSptLoad.cs:10` | `PreSptLoad` | método | `OnLoad` | public async | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:9` | `SAINServermodMetadata` | propriedade | `ModGuid` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:10` | `SAINServermodMetadata` | propriedade | `Name` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:11` | `SAINServermodMetadata` | propriedade | `Author` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:12` | `SAINServermodMetadata` | propriedade | `Contributors` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:13` | `SAINServermodMetadata` | propriedade | `Version` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:14` | `SAINServermodMetadata` | propriedade | `SptVersion` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:15` | `SAINServermodMetadata` | propriedade | `Incompatibilities` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:16` | `SAINServermodMetadata` | propriedade | `ModDependencies` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:17` | `SAINServermodMetadata` | propriedade | `Url` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:18` | `SAINServermodMetadata` | propriedade | `IsBundleMod` | public override | S01 §doc |
| `SAINServerMod/SAINServermodMetadata.cs:19` | `SAINServermodMetadata` | propriedade | `License` | public override | S01 §doc |
| `SAINServerMod/Services/ConfigService.cs:12` | `ConfigService` | propriedade | `ModPath` | public | S01 §doc |
| `SAINServerMod/Services/ConfigService.cs:13` | `ConfigService` | propriedade | `NicknamesModel` | public | S01 §doc |
| `SAINServerMod/Services/ConfigService.cs:15` | `ConfigService` | método | `LoadAsync` | public async | S01 §doc |
