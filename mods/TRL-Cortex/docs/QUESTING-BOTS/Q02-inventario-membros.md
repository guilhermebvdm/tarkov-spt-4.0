# Inventário — QuestingBots 0.11.0 — Q02

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **41** · Linhas: **4288**
- Tipos: **48**
- Ocorrências de patch (atributos + alvos): **51**
- Chamadas BigBrain: **4** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs` | 125 | BotActionType, CustomLayerDelayedUpdat| Q02 | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs` | 44 | CustomLayerForQuestin| Q02 | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs` | 322 | CustomLogicDelayedUpdat| Q02 | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs` | 333 | GoToPositionAbstractActio| Q02 | Q02 §doc |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs` | 28 | MonoBehaviourDelayedUpdat| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs` | 69 | ExternalModHandle| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs` | 19 | AbstractBaseExternalFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs` | 44 | AbstractBaseExternalFunctionWithMonito| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs` | 19 | AbstractExtractFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs` | 51 | InternalExtractFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs` | 64 | SAINExtractFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs` | 19 | AbstractHearingFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs` | 22 | InternalHearingFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs` | 34 | SAINHearingFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs` | 21 | AbstractLootFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs` | 39 | InternalLootFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs` | 64 | LootingBotsLootFunctio| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs` | 89 | LootingBotsIntero| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs` | 228 | SAINInterop, ExtractionInf| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs` | 96 | AbstractExternalModInf| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs` | 38 | FikaModInf| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs` | 71 | HeadlessModInf| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs` | 41 | LootingBotsModInf| Q02 | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs` | 113 | SAINModInf| Q02 | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs` | 270 | LogicLayerMonito| Q02 | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingAction.cs` | 49 | SleepingActio| Q02 | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs` | 193 | SleepingLaye| Q02 | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs` | 392 | BotBrainHelper| Q02 | Q02 §doc |
| `Client/Models/BotBrainType.cs` | 27 | BotBrainTyp| Q02 | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs` | 148 | BotOwnerBrainActivatePatc| Q02 | Q02 §doc |
| `Client/QuestingBotsExternal.cs` | 157 | QuestingBotsExterna| Q02 | Q02 §doc |
| `Client/QuestingBotsInterop.cs` | 314 | QuestingBotsBotGeneratorStatus, QuestingBotsBotQuestInfo, QuestingBotsBotJobAssignmentHistoryEntry, QuestingBotsIntero| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/BotDisposedPatch.cs` | 43 | BotDisposedPatc| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs` | 153 | BotInformationLoggingComponen| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs` | 41 | BotsControllerInitPatc| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/GameStartPatch.cs` | 60 | GameStartPatc| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/LoggingController.cs` | 28 | LoggingControlle| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/Properties/AssemblyInfo.cs` | 36 | | Q02 | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs` | 47 | QuestingBotsExterna| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs` | 313 | QuestingBotsBotGeneratorStatus, QuestingBotsBotQuestInfo, QuestingBotsBotJobAssignmentHistoryEntry, QuestingBotsIntero| Q02 | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs` | 24 | QuestingBotsInteropTestPlugi| Q02 | Q02 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:12` | enum | `BotActionType` | public |  | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:31` | class | `CustomLayerDelayedUpdate` | internal abstract | CustomLayer | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:12` | class | `CustomLayerForQuesting` | internal abstract | CustomLayerDelayedUpdate | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:20` | class | `CustomLogicDelayedUpdate` | public abstract | CustomLogic | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:20` | class | `GoToPositionAbstractAction` | public abstract | CustomLogicDelayedUpdate | Q02 §doc |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:11` | class | `MonoBehaviourDelayedUpdate` | public abstract | MonoBehaviour | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:18` | class | `ExternalModHandler` | public static |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs:10` | class | `AbstractBaseExternalFunction` | public |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:11` | class | `AbstractBaseExternalFunctionWithMonitor` | public abstract | AbstractBaseExternalFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:10` | class | `AbstractExtractFunction` | public abstract | AbstractBaseExternalFunctionWithMonitor | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:13` | class | `InternalExtractFunction` | public | AbstractExtractFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:13` | class | `SAINExtractFunction` | public | AbstractExtractFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs:10` | class | `AbstractHearingFunction` | public abstract | AbstractBaseExternalFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs:10` | class | `InternalHearingFunction` | public | AbstractHearingFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs:13` | class | `SAINHearingFunction` | public | AbstractHearingFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:10` | class | `AbstractLootFunction` | public abstract | AbstractBaseExternalFunctionWithMonitor | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:10` | class | `InternalLootFunction` | public | AbstractLootFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:13` | class | `LootingBotsLootFunction` | public | AbstractLootFunction | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:16` | class | `LootingBotsInterop` | internal static |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:17` | class | `SAINInterop` | internal static |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:211` | class | `ExtractionInfo` | public |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:18` | class | `AbstractExternalModInfo` | public abstract |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:7` | class | `FikaModInfo` | public | AbstractExternalModInfo | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:11` | class | `HeadlessModInfo` | public | AbstractExternalModInfo | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:13` | class | `LootingBotsModInfo` | public | AbstractExternalModInfo | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:16` | class | `SAINModInfo` | public | AbstractExternalModInfo | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:19` | class | `LogicLayerMonitor` | public | MonoBehaviour | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingAction.cs:12` | class | `SleepingAction` | internal | CustomLogic | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:15` | class | `SleepingLayer` | internal | BehaviorExtensions.CustomLayerDelayedUpdate | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:13` | class | `BotBrainHelpers` | public static |  | Q02 §doc |
| `Client/Models/BotBrainType.cs:10` | class | `BotBrainType` | public |  | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:18` | class | `BotOwnerBrainActivatePatch` | public | ModulePatch | Q02 §doc |
| `Client/QuestingBotsExternal.cs:17` | class | `QuestingBotsExternal` | internal static |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:14` | class | `QuestingBotsBotGeneratorStatus` | internal |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:32` | class | `QuestingBotsBotQuestInfo` | internal |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:60` | class | `QuestingBotsBotJobAssignmentHistoryEntry` | internal |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:87` | class | `QuestingBotsInterop` | internal static |  | Q02 §doc |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:14` | class | `BotDisposedPatch` | public | ModulePatch | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:15` | class | `BotInformationLoggingComponent` | public | MonoBehaviour | Q02 §doc |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:14` | class | `BotsControllerInitPatch` | public | ModulePatch | Q02 §doc |
| `Interop/Client-InteropTest/GameStartPatch.cs:13` | class | `GameStartPatch` | public | ModulePatch | Q02 §doc |
| `Interop/Client-InteropTest/LoggingController.cs:9` | class | `LoggingController` | public static |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:12` | class | `QuestingBotsExternal` | internal static |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:13` | class | `QuestingBotsBotGeneratorStatus` | internal |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:31` | class | `QuestingBotsBotQuestInfo` | internal |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:59` | class | `QuestingBotsBotJobAssignmentHistoryEntry` | internal |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:86` | class | `QuestingBotsInterop` | internal static |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs:12` | class | `QuestingBotsInteropTestPlugin` | public | BaseUnityPlugin | Q02 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:44` | `GoToPositionAbstractAction` | alvo | `AccessTools.Field(typeof(BotsGroup), "<BotZone>k__BackingField")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:58` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:59` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:67` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "ExtractBot")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:68` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TrySetExfilForBot")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:69` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IsPathTowardEnemy")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:70` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TimeSinceSenseEnemy")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:71` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "CanBotQuest")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:72` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractedBots")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:73` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractionInfos")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:75` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IgnoreHearing")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:76` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetPersonality")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:28` | `HeadlessModInfo` | alvo | `AccessTools.TypeByName("Fika.Headless.Classes.GameMode.HeadlessGame")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:31` | `HeadlessModInfo` | alvo | `AccessTools.Method(headlessGameType, "RunMemoryCleanup")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:53` | `HeadlessModInfo` | alvo | `AccessTools.TypeByName("Fika.Core.Main.GameMode.IFikaGame")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:57` | `HeadlessModInfo` | alvo | `AccessTools.Property(fikaGameSingletonType, "Instance")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:61` | `HeadlessModInfo` | alvo | `AccessTools.Property(fikaGameType, "GameController")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:64` | `HeadlessModInfo` | alvo | `AccessTools.TypeByName("Fika.Core.Main.GameMode.BaseGameController")` | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:65` | `HeadlessModInfo` | alvo | `AccessTools.Property(baseGameControllerType, "SpawnPoint")` | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:173` | `LogicLayerMonitor` | alvo | `AccessTools.Field(aICoreStrategyClassType, "List_0")` | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:253` | `LogicLayerMonitor` | alvo | `AccessTools.Field(customLayerWrapperType, "customLayer")` | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:22` | `BotOwnerBrainActivatePatch` | alvo | `typeof(BotOwner).GetMethod("method_10", BindingFlags.Public \| BindingFlags.Instance)` | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:26` | `BotOwnerBrainActivatePatch` | atributo | `[PatchPostfix]` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:139` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetRemainingBotGenerators")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:140` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorProgress")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:141` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorType")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:142` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentDecision")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:143` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestActionType")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:144` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestName")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:145` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestLocation")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:146` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "IsCurrentJobAssignmentAnEftQuest")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:147` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasActiveJobAssignment")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:148` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasAQuestingBoss")` | Q02 §doc |
| `Client/QuestingBotsInterop.cs:149` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetJobAssignmentHistoryCsvData")` | Q02 §doc |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:18` | `BotDisposedPatch` | alvo | `typeof(BotOwner).GetMethod(nameof(BotOwner.Dispose), BindingFlags.Public \| BindingFlags.Instance)` | Q02 §doc |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:21` | `BotDisposedPatch` | atributo | `[PatchPostfix]` | Q02 §doc |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:20` | `BotsControllerInitPatch` | alvo | `typeof(BotsController).GetMethod(nameof(BotsController.Init), BindingFlags.Public \| BindingFlags.Instance)` | Q02 §doc |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:23` | `BotsControllerInitPatch` | atributo | `[PatchPostfix]` | Q02 §doc |
| `Interop/Client-InteropTest/GameStartPatch.cs:17` | `GameStartPatch` | alvo | `typeof(BaseLocalGame<EftGamePlayerOwner>).GetMethod("vmethod_5", BindingFlags.Public \| BindingFlags.Instance)` | Q02 §doc |
| `Interop/Client-InteropTest/GameStartPatch.cs:20` | `GameStartPatch` | atributo | `[PatchPostfix]` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:138` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetRemainingBotGenerators")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:139` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorProgress")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:140` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentBotGeneratorType")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:141` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentDecision")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:142` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestActionType")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:143` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestName")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:144` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetCurrentQuestLocation")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:145` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "IsCurrentJobAssignmentAnEftQuest")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:146` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasActiveJobAssignment")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:147` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "HasAQuestingBoss")` | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:148` | `QuestingBotsInterop` | alvo | `AccessTools.Method(_QuestingBotsExternalType, "GetJobAssignmentHistoryCsvData")` | Q02 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Client/Helpers/BotBrainHelpers.cs:23` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Sleep.SleepingLayer), allBrains.ToStringList(), brainLayerPriorities.Sleeping);` | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:31` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Objective.BotObjectiveLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Questing);` | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:34` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Follow.BotFollowerLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Following);` | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:35` | `BotBrainHelpers` | `BrainManager.AddCustomLayer(typeof(BotLogic.Follow.BotFollowerRegroupLayer), allNonSniperBrains.ToStringList(), brainLayerPriorities.Regrouping);` | Q02 §doc |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs:11` | `[BepInPlugin("com.danw.questingbotsinteroptest", "QuestingBots-InteropTest", "1.3.0")]` | Q02 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:33` | `CustomLayerDelayedUpdate` | propriedade | `updateInterval` | protected static | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:34` | `CustomLayerDelayedUpdate` | propriedade | `previousState` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:36` | `CustomLayerDelayedUpdate` | campo | `nextAction` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:37` | `CustomLayerDelayedUpdate` | campo | `previousAction` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:38` | `CustomLayerDelayedUpdate` | campo | `actionReason` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:39` | `CustomLayerDelayedUpdate` | campo | `updateTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:40` | `CustomLayerDelayedUpdate` | campo | `pauseLayerTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:41` | `CustomLayerDelayedUpdate` | campo | `pauseLayerTime` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:43` | `CustomLayerDelayedUpdate` | construtor | `CustomLayerDelayedUpdate` |  | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:48` | `CustomLayerDelayedUpdate` | construtor | `CustomLayerDelayedUpdate` |  | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:53` | `CustomLayerDelayedUpdate` | método | `IsCurrentActionEnding` | public override | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:58` | `CustomLayerDelayedUpdate` | método | `GetNextAction` | public override | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:83` | `CustomLayerDelayedUpdate` | método | `setNextAction` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:89` | `CustomLayerDelayedUpdate` | método | `canUpdate` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:105` | `CustomLayerDelayedUpdate` | método | `updatePreviousState` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:111` | `CustomLayerDelayedUpdate` | método | `pauseLayer` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerDelayedUpdate.cs:116` | `CustomLayerDelayedUpdate` | método | `pauseLayer` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:14` | `CustomLayerForQuesting` | propriedade | `objectiveManager` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:16` | `CustomLayerForQuesting` | construtor | `CustomLayerForQuesting` |  | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:21` | `CustomLayerForQuesting` | construtor | `CustomLayerForQuesting` |  | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:26` | `CustomLayerForQuesting` | método | `GetNextAction` | public override | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:31` | `CustomLayerForQuesting` | método | `IsCurrentActionEnding` | public override | Q02 §doc |
| `Client/BehaviorExtensions/CustomLayerForQuesting.cs:36` | `CustomLayerForQuesting` | método | `getPauseRequestTime` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:22` | `CustomLogicDelayedUpdate` | propriedade | `ObjectiveManager` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:23` | `CustomLogicDelayedUpdate` | propriedade | `baseAction` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:24` | `CustomLogicDelayedUpdate` | propriedade | `updateInterval` | protected static | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:26` | `CustomLogicDelayedUpdate` | campo | `updateTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:27` | `CustomLogicDelayedUpdate` | campo | `actionElapsedTime` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:28` | `CustomLogicDelayedUpdate` | campo | `sprintDelayTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:29` | `CustomLogicDelayedUpdate` | campo | `sprintDelayTime` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:32` | `CustomLogicDelayedUpdate` | campo | `baseSteeringLogic` | private | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:34` | `CustomLogicDelayedUpdate` | propriedade | `ActionElpasedTime` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:35` | `CustomLogicDelayedUpdate` | propriedade | `ActionElapsedTimeRemaining` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:36` | `CustomLogicDelayedUpdate` | propriedade | `IsSprintDelayed` | protected | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:38` | `CustomLogicDelayedUpdate` | construtor | `CustomLogicDelayedUpdate` |  | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:43` | `CustomLogicDelayedUpdate` | construtor | `CustomLogicDelayedUpdate` |  | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:48` | `CustomLogicDelayedUpdate` | método | `Start` | public override | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:58` | `CustomLogicDelayedUpdate` | método | `Stop` | public override | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:72` | `CustomLogicDelayedUpdate` | método | `StartActionElapsedTime` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:77` | `CustomLogicDelayedUpdate` | método | `PauseActionElapsedTime` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:82` | `CustomLogicDelayedUpdate` | método | `RestartActionElapsedTime` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:87` | `CustomLogicDelayedUpdate` | método | `SetBaseAction` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:92` | `CustomLogicDelayedUpdate` | método | `UpdateBaseAction` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:97` | `CustomLogicDelayedUpdate` | método | `CheckMinElapsedActionTime` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:105` | `CustomLogicDelayedUpdate` | método | `UpdateBotMovement` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:122` | `CustomLogicDelayedUpdate` | método | `UpdateBotSteering` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:128` | `CustomLogicDelayedUpdate` | método | `UpdateBotSteering` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:134` | `CustomLogicDelayedUpdate` | método | `UpdateBotMiscActions` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:139` | `CustomLogicDelayedUpdate` | método | `DelaySprint` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:146` | `CustomLogicDelayedUpdate` | método | `IsAllowedToSprint` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:178` | `CustomLogicDelayedUpdate` | método | `IsNearPathCorner` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:220` | `CustomLogicDelayedUpdate` | método | `IsNearAndMovingTowardClosedDoor` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:247` | `CustomLogicDelayedUpdate` | método | `FindNearbyDoors` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:252` | `CustomLogicDelayedUpdate` | método | `TryLookToLastCorner` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:264` | `CustomLogicDelayedUpdate` | método | `FindDangerPoint` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:292` | `CustomLogicDelayedUpdate` | método | `FindNearestDangerPoint` | public | Q02 §doc |
| `Client/BehaviorExtensions/CustomLogicDelayedUpdate.cs:311` | `CustomLogicDelayedUpdate` | método | `canUpdate` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:22` | `GoToPositionAbstractAction` | campo | `BRAIN_LAYER_ERROR_MESSAGE_INTERVAL` | private const | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:24` | `GoToPositionAbstractAction` | propriedade | `CanSprint` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:26` | `GoToPositionAbstractAction` | campo | `botZoneField` | private static | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:28` | `GoToPositionAbstractAction` | campo | `botIsStuckTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:29` | `GoToPositionAbstractAction` | campo | `timeSinceLastJumpTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:30` | `GoToPositionAbstractAction` | campo | `timeSinceLastVaultTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:31` | `GoToPositionAbstractAction` | campo | `timeSinceLastBrainLayerMessageTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:32` | `GoToPositionAbstractAction` | campo | `lastBotPosition` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:33` | `GoToPositionAbstractAction` | campo | `loggedBrainLayerError` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:35` | `GoToPositionAbstractAction` | propriedade | `StuckTime` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:36` | `GoToPositionAbstractAction` | propriedade | `TimeSinceLastJump` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:37` | `GoToPositionAbstractAction` | propriedade | `TimeSinceLastVault` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:38` | `GoToPositionAbstractAction` | propriedade | `TimeSinceLastBrainLayerMessage` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:40` | `GoToPositionAbstractAction` | construtor | `GoToPositionAbstractAction` |  | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:48` | `GoToPositionAbstractAction` | construtor | `GoToPositionAbstractAction` |  | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:53` | `GoToPositionAbstractAction` | método | `Start` | public override | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:63` | `GoToPositionAbstractAction` | método | `Stop` | public override | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:74` | `GoToPositionAbstractAction` | método | `RecalculatePath` | public | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:79` | `GoToPositionAbstractAction` | método | `RecalculatePath` | public | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:115` | `GoToPositionAbstractAction` | método | `isAQuestingBotsBrainLayerActive` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:135` | `GoToPositionAbstractAction` | método | `tryJump` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:152` | `GoToPositionAbstractAction` | método | `restartStuckTimer` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:157` | `GoToPositionAbstractAction` | método | `pauseStuckTimer` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:162` | `GoToPositionAbstractAction` | método | `resumeStuckTimer` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:167` | `GoToPositionAbstractAction` | método | `checkIfBotIsStuck` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:172` | `GoToPositionAbstractAction` | método | `checkIfBotIsStuck` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:193` | `GoToPositionAbstractAction` | método | `drawBotPath` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:217` | `GoToPositionAbstractAction` | método | `outlineTargetPosition` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:228` | `GoToPositionAbstractAction` | método | `updateBotZoneForGroup` | protected | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:255` | `GoToPositionAbstractAction` | método | `updateBotStuckDetection` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:271` | `GoToPositionAbstractAction` | método | `tryToGetUnstuck` | private | Q02 §doc |
| `Client/BehaviorExtensions/GoToPositionAbstractAction.cs:320` | `GoToPositionAbstractAction` | método | `canUseStuckRemedies` | private | Q02 §doc |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:13` | `MonoBehaviourDelayedUpdate` | propriedade | `UpdateInterval` | public | Q02 §doc |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:15` | `MonoBehaviourDelayedUpdate` | campo | `updateTimer` | private | Q02 §doc |
| `Client/BehaviorExtensions/MonoBehaviourDelayedUpdate.cs:17` | `MonoBehaviourDelayedUpdate` | método | `canUpdate` | protected | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:20` | `ExternalModHandler` | propriedade | `SAINModInfo` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:21` | `ExternalModHandler` | propriedade | `LootingBotsModInfo` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:22` | `ExternalModHandler` | propriedade | `FikaModInfo` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:23` | `ExternalModHandler` | propriedade | `HeadlessModInfo` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:25` | `ExternalModHandler` | campo | `externalMods` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:33` | `ExternalModHandler` | método | `CreateExtractFunction` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:34` | `ExternalModHandler` | método | `CreateHearingFunction` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:35` | `ExternalModHandler` | método | `CreateLootFunction` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:37` | `ExternalModHandler` | método | `GetMinimumCombatLayerPriority` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:38` | `ExternalModHandler` | método | `GetSearchTimeAfterCombat` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ExternalModHandler.cs:40` | `ExternalModHandler` | método | `CheckForExternalMods` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs:12` | `AbstractBaseExternalFunction` | propriedade | `BotOwner` | protected | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunction.cs:14` | `AbstractBaseExternalFunction` | construtor | `AbstractBaseExternalFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:13` | `AbstractBaseExternalFunctionWithMonitor` | propriedade | `MonitoredLayerName` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:15` | `AbstractBaseExternalFunctionWithMonitor` | campo | `layerMonitor` | private | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:17` | `AbstractBaseExternalFunctionWithMonitor` | propriedade | `CanMonitoredLayerBeUsed` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:19` | `AbstractBaseExternalFunctionWithMonitor` | construtor | `AbstractBaseExternalFunctionWithMonitor` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:25` | `AbstractBaseExternalFunctionWithMonitor` | método | `CanUseMonitoredLayer` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:26` | `AbstractBaseExternalFunctionWithMonitor` | método | `ResetMonitoredLayerCanUseTimer` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/AbstractBaseExternalFunctionWithMonitor.cs:28` | `AbstractBaseExternalFunctionWithMonitor` | método | `IsMonitoredLayerActive` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:12` | `AbstractExtractFunction` | construtor | `AbstractExtractFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:16` | `AbstractExtractFunction` | método | `IsTryingToExtract` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/AbstractExtractFunction.cs:17` | `AbstractExtractFunction` | método | `TryInstructBotToExtract` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:15` | `InternalExtractFunction` | propriedade | `MonitoredLayerName` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:17` | `InternalExtractFunction` | construtor | `InternalExtractFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:22` | `InternalExtractFunction` | método | `IsTryingToExtract` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:24` | `InternalExtractFunction` | método | `TryInstructBotToExtract` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/InternalExtractFunction.cs:43` | `InternalExtractFunction` | método | `tryExtractSingleBot` | private | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:15` | `SAINExtractFunction` | propriedade | `MonitoredLayerName` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:17` | `SAINExtractFunction` | construtor | `SAINExtractFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:22` | `SAINExtractFunction` | método | `IsTryingToExtract` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:24` | `SAINExtractFunction` | método | `tryExtractSingleBot` | private | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:25` | `SAINExtractFunction` | método | `trySetExfilForBot` | private | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Extract/SAINExtractFunction.cs:27` | `SAINExtractFunction` | método | `TryInstructBotToExtract` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs:12` | `AbstractHearingFunction` | construtor | `AbstractHearingFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/AbstractHearingFunction.cs:17` | `AbstractHearingFunction` | método | `TryIgnoreHearing` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs:12` | `InternalHearingFunction` | construtor | `InternalHearingFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/InternalHearingFunction.cs:17` | `InternalHearingFunction` | método | `TryIgnoreHearing` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs:15` | `SAINHearingFunction` | construtor | `SAINHearingFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Hearing/SAINHearingFunction.cs:20` | `SAINHearingFunction` | método | `TryIgnoreHearing` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:12` | `AbstractLootFunction` | construtor | `AbstractLootFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:16` | `AbstractLootFunction` | método | `IsSearchingForLoot` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:17` | `AbstractLootFunction` | método | `IsLooting` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:18` | `AbstractLootFunction` | método | `TryPreventBotFromLooting` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/AbstractLootFunction.cs:19` | `AbstractLootFunction` | método | `TryForceBotToScanLoot` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:12` | `InternalLootFunction` | propriedade | `MonitoredLayerName` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:14` | `InternalLootFunction` | construtor | `InternalLootFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:19` | `InternalLootFunction` | método | `IsSearchingForLoot` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:24` | `InternalLootFunction` | método | `IsLooting` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:29` | `InternalLootFunction` | método | `TryPreventBotFromLooting` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/InternalLootFunction.cs:34` | `InternalLootFunction` | método | `TryForceBotToScanLoot` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:15` | `LootingBotsLootFunction` | propriedade | `MonitoredLayerName` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:17` | `LootingBotsLootFunction` | propriedade | `_lootingLogicName` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:19` | `LootingBotsLootFunction` | construtor | `LootingBotsLootFunction` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:24` | `LootingBotsLootFunction` | método | `IsSearchingForLoot` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:26` | `LootingBotsLootFunction` | método | `IsLooting` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:32` | `LootingBotsLootFunction` | método | `TryPreventBotFromLooting` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Functions/Loot/LootingBotsLootFunction.cs:48` | `LootingBotsLootFunction` | método | `TryForceBotToScanLoot` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:18` | `LootingBotsInterop` | campo | `_LootingBotsLoadedChecked` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:19` | `LootingBotsInterop` | campo | `_LootingBotsInteropInited` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:21` | `LootingBotsInterop` | campo | `_IsLootingBotsLoaded` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:22` | `LootingBotsInterop` | campo | `_LootingBotsExternalType` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:23` | `LootingBotsInterop` | campo | `_ForceBotToScanLootMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:24` | `LootingBotsInterop` | campo | `_PreventBotFromLootingMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:29` | `LootingBotsInterop` | método | `IsLootingBotsLoaded` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:44` | `LootingBotsInterop` | método | `Init` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:70` | `LootingBotsInterop` | método | `TryForceBotToScanLoot` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/LootingBotsInterop.cs:81` | `LootingBotsInterop` | método | `TryPreventBotFromLooting` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:19` | `SAINInterop` | campo | `_SAINLoadedChecked` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:20` | `SAINInterop` | campo | `_SAINInteropInited` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:22` | `SAINInterop` | campo | `_IsSAINLoaded` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:23` | `SAINInterop` | campo | `_SAINExternalType` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:25` | `SAINInterop` | campo | `_ExtractBotMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:26` | `SAINInterop` | campo | `_SetExfilForBotMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:27` | `SAINInterop` | campo | `_IsPathTowardEnemyMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:28` | `SAINInterop` | campo | `_TimeSinceSenseEnemyMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:29` | `SAINInterop` | campo | `_CanBotQuestMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:30` | `SAINInterop` | campo | `_GetExtractedBotsMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:31` | `SAINInterop` | campo | `_GetExtractionInfosMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:32` | `SAINInterop` | campo | `_IgnoreHearingMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:33` | `SAINInterop` | campo | `_GetPersonalityMethod` | private static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:38` | `SAINInterop` | método | `IsSAINLoaded` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:53` | `SAINInterop` | método | `Init` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:91` | `SAINInterop` | método | `IgnoreHearing` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:105` | `SAINInterop` | método | `GetPersonality` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:121` | `SAINInterop` | método | `GetExtractedBots` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:136` | `SAINInterop` | método | `GetExtractedBots` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:149` | `SAINInterop` | método | `TryExtractBot` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:160` | `SAINInterop` | método | `TrySetExfilForBot` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:176` | `SAINInterop` | método | `IsPathTowardEnemy` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:193` | `SAINInterop` | método | `CanBotQuest` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:201` | `SAINInterop` | método | `TimeSinceSenseEnemy` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:213` | `ExtractionInfo` | construtor | `ExtractionInfo` |  | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:222` | `ExtractionInfo` | campo | `BotNickname` | public readonly | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:223` | `ExtractionInfo` | campo | `ProfileID` | public readonly | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:224` | `ExtractionInfo` | campo | `Reason` | public readonly | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:225` | `ExtractionInfo` | campo | `ExtractionPoint` | public readonly | Q02 §doc |
| `Client/BotLogic/ExternalMods/Interop/SAINInterop.cs:226` | `ExtractionInfo` | campo | `TimeExtracted` | public readonly | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:20` | `AbstractExternalModInfo` | propriedade | `GUID` | public abstract | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:22` | `AbstractExternalModInfo` | propriedade | `MinCompatibleVersion` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:23` | `AbstractExternalModInfo` | propriedade | `MaxCompatibleVersion` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:25` | `AbstractExternalModInfo` | propriedade | `IsInstalled` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:26` | `AbstractExternalModInfo` | propriedade | `PluginInfo` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:28` | `AbstractExternalModInfo` | propriedade | `IncompatibilityMessage` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:29` | `AbstractExternalModInfo` | método | `IsCompatible` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:31` | `AbstractExternalModInfo` | propriedade | `CanUseInterop` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:32` | `AbstractExternalModInfo` | método | `CheckInteropAvailability` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:34` | `AbstractExternalModInfo` | campo | `checkedIfInstalled` | private | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:36` | `AbstractExternalModInfo` | método | `CreateExtractFunction` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:37` | `AbstractExternalModInfo` | método | `CreateHearingFunction` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:38` | `AbstractExternalModInfo` | método | `CreateLootFunction` | public virtual | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:40` | `AbstractExternalModInfo` | método | `CheckIfInstalled` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:65` | `AbstractExternalModInfo` | método | `IsVersionCompatible` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:76` | `AbstractExternalModInfo` | método | `GetVersion` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/AbstractExternalModInfo.cs:86` | `AbstractExternalModInfo` | método | `GetName` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:9` | `FikaModInfo` | propriedade | `GUID` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:11` | `FikaModInfo` | propriedade | `MinCompatibleVersion` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:12` | `FikaModInfo` | propriedade | `MaxCompatibleVersion` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:14` | `FikaModInfo` | propriedade | `IncompatibilityMessage` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:16` | `FikaModInfo` | método | `IsCompatible` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/FikaModInfo.cs:36` | `FikaModInfo` | método | `CheckInteropAvailability` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:13` | `HeadlessModInfo` | propriedade | `GUID` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:15` | `HeadlessModInfo` | propriedade | `MinCompatibleVersion` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:16` | `HeadlessModInfo` | propriedade | `MaxCompatibleVersion` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:18` | `HeadlessModInfo` | propriedade | `IncompatibilityMessage` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:20` | `HeadlessModInfo` | campo | `RunMemoryCleanupMethod` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:22` | `HeadlessModInfo` | método | `IsCompatible` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:49` | `HeadlessModInfo` | método | `CheckInteropAvailability` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/HeadlessModInfo.cs:51` | `HeadlessModInfo` | método | `TryGetHeadlessSpawnPoint` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:15` | `LootingBotsModInfo` | propriedade | `GUID` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:17` | `LootingBotsModInfo` | método | `CheckInteropAvailability` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/LootingBotsModInfo.cs:31` | `LootingBotsModInfo` | método | `CreateLootFunction` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:18` | `SAINModInfo` | propriedade | `GUID` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:20` | `SAINModInfo` | campo | `minimumBrainLayerPrioritiesForBrains` | private | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:21` | `SAINModInfo` | campo | `searchTimeAfterCombatForBrains` | private | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:23` | `SAINModInfo` | método | `IsSAINLayer` | public static | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:25` | `SAINModInfo` | método | `CheckInteropAvailability` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:39` | `SAINModInfo` | método | `CreateExtractFunction` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:49` | `SAINModInfo` | método | `CreateHearingFunction` | public override | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:59` | `SAINModInfo` | método | `GetSearchTimeAfterCombat` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:76` | `SAINModInfo` | método | `GetMinimumLayerPriority` | public | Q02 §doc |
| `Client/BotLogic/ExternalMods/ModInfo/SAINModInfo.cs:89` | `SAINModInfo` | método | `findMinimumLayerPriority` | private | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:21` | `LogicLayerMonitor` | propriedade | `LayerName` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:23` | `LogicLayerMonitor` | campo | `botOwner` | private | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:24` | `LogicLayerMonitor` | campo | `layer` | private | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:25` | `LogicLayerMonitor` | campo | `maxLayerSearchTimer` | private | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:26` | `LogicLayerMonitor` | campo | `canUseTimer` | private | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:27` | `LogicLayerMonitor` | campo | `lastRequestedTimer` | private | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:28` | `LogicLayerMonitor` | campo | `maxLayerSearchTime` | private | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:30` | `LogicLayerMonitor` | propriedade | `CanLayerBeUsed` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:31` | `LogicLayerMonitor` | propriedade | `TimeSinceLastRequested` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:33` | `LogicLayerMonitor` | campo | `_QuestingBotsBrainLayers` | private static | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:50` | `LogicLayerMonitor` | campo | `_QuestingBotsBrainLayerNames` | private static | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:64` | `LogicLayerMonitor` | método | `Init` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:72` | `LogicLayerMonitor` | método | `Init` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:79` | `LogicLayerMonitor` | método | `Update` | protected | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:92` | `LogicLayerMonitor` | método | `IsLayerRequested` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:121` | `LogicLayerMonitor` | método | `CanUseLayer` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:138` | `LogicLayerMonitor` | método | `RestartCanUseTimer` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:143` | `LogicLayerMonitor` | método | `GetActiveLogicReason` | public | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:159` | `LogicLayerMonitor` | método | `GetBrainLayersForBot` | public static | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:191` | `LogicLayerMonitor` | método | `GetBrainLayerNamesForBot` | public static | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:197` | `LogicLayerMonitor` | método | `GetBrainLayerForBot` | public static | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:219` | `LogicLayerMonitor` | método | `IsBrainLayerActiveForBot` | public static | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:231` | `LogicLayerMonitor` | campo | `bigBrainCustomLayerWrapperTypeName` | private static | Q02 §doc |
| `Client/BotLogic/LogicLayerMonitor.cs:232` | `LogicLayerMonitor` | método | `GetExternalCustomLayer` | public static | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingAction.cs:14` | `SleepingAction` | construtor | `SleepingAction` |  | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingAction.cs:19` | `SleepingAction` | método | `Start` | public override | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingAction.cs:31` | `SleepingAction` | método | `Stop` | public override | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingAction.cs:44` | `SleepingAction` | método | `Update` | public override | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:17` | `SleepingLayer` | campo | `objectiveManager` | private | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:19` | `SleepingLayer` | construtor | `SleepingLayer` |  | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:24` | `SleepingLayer` | método | `GetName` | public override | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:29` | `SleepingLayer` | método | `GetNextAction` | public override | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:34` | `SleepingLayer` | método | `IsCurrentActionEnding` | public override | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:39` | `SleepingLayer` | método | `IsActive` | public override | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:133` | `SleepingLayer` | método | `isQuestingOrExtracting` | private | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:154` | `SleepingLayer` | método | `isSleeplessBot` | private | Q02 §doc |
| `Client/BotLogic/Sleep/SleepingLayer.cs:173` | `SleepingLayer` | método | `getMapSpecificHumanDistance` | private | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:15` | `BotBrainHelpers` | campo | `MAX_VANILLA_EFT_WILDSPAWNTYPE_VALUE` | public const | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:17` | `BotBrainHelpers` | método | `AddQuestingBotsBrainLayers` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:38` | `BotBrainHelpers` | método | `AddTestBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:48` | `BotBrainHelpers` | método | `AddBTRBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:53` | `BotBrainHelpers` | método | `AddNormalScavBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:66` | `BotBrainHelpers` | método | `AddSniperScavBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:71` | `BotBrainHelpers` | método | `AddBloodhoundBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:76` | `BotBrainHelpers` | método | `AddCrazyScavBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:81` | `BotBrainHelpers` | método | `AddSantaBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:86` | `BotBrainHelpers` | método | `AddRogueBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:91` | `BotBrainHelpers` | método | `AddRaiderBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:96` | `BotBrainHelpers` | método | `AddPMCBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:105` | `BotBrainHelpers` | método | `AddKnightBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:110` | `BotBrainHelpers` | método | `AddGoonFollowerBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:119` | `BotBrainHelpers` | método | `AddPartisanBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:124` | `BotBrainHelpers` | método | `AddCultistBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:129` | `BotBrainHelpers` | método | `AddCultistBossBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:141` | `BotBrainHelpers` | método | `AddZryachiyBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:151` | `BotBrainHelpers` | método | `AddZryachiyFollowerBrain` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:156` | `BotBrainHelpers` | método | `AddTagillaBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:166` | `BotBrainHelpers` | método | `AddKillaBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:175` | `BotBrainHelpers` | método | `AddNormalBossBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:188` | `BotBrainHelpers` | método | `AddNormalBossFollowerBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:209` | `BotBrainHelpers` | método | `AddInfectedBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:220` | `BotBrainHelpers` | método | `AddAllNormalBossBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:232` | `BotBrainHelpers` | método | `AddAllNormalBossFollowerBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:239` | `BotBrainHelpers` | método | `AddAllNormalBossAndFollowerBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:246` | `BotBrainHelpers` | método | `AddAllCultistBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:253` | `BotBrainHelpers` | método | `AddZryachiyAndFollowerBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:260` | `BotBrainHelpers` | método | `AddAllSniperBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:268` | `BotBrainHelpers` | método | `GetAllNonSniperBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:280` | `BotBrainHelpers` | método | `GetAllBrains` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:286` | `BotBrainHelpers` | método | `ToStringArray` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:291` | `BotBrainHelpers` | método | `ToStringList` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:296` | `BotBrainHelpers` | campo | `PMCSpawnTypes` | public static readonly | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:302` | `BotBrainHelpers` | método | `WillBeAPMC` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:304` | `BotBrainHelpers` | método | `WillBeAPMC` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:311` | `BotBrainHelpers` | método | `WillBeABoss` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:321` | `BotBrainHelpers` | método | `WillBeAPlayerScav` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:323` | `BotBrainHelpers` | método | `WillBeAPlayerScav` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:335` | `BotBrainHelpers` | método | `GetPlayerSide` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:349` | `BotBrainHelpers` | método | `GetAllHumanAndSimulatedPlayers` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:354` | `BotBrainHelpers` | método | `HumanAndSimulatedPlayers` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:356` | `BotBrainHelpers` | método | `HumanAndSimulatedPlayers` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:361` | `BotBrainHelpers` | método | `ShouldPlayerBeTreatedAsHuman` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:366` | `BotBrainHelpers` | método | `ShouldPlayerBeTreatedAsHuman` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:371` | `BotBrainHelpers` | método | `IsZryachiyOrFollower` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:376` | `BotBrainHelpers` | método | `IsZryachiyOrFollower` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:381` | `BotBrainHelpers` | método | `IsAlive` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:383` | `BotBrainHelpers` | método | `GetActiveLayerName` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:384` | `BotBrainHelpers` | método | `GetActiveLogicName` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:386` | `BotBrainHelpers` | método | `GetActiveLayerTypeName` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:387` | `BotBrainHelpers` | método | `GetActiveLogicTypeName` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:389` | `BotBrainHelpers` | método | `IsLayerActive` | public static | Q02 §doc |
| `Client/Helpers/BotBrainHelpers.cs:390` | `BotBrainHelpers` | método | `IsLogicActive` | public static | Q02 §doc |
| `Client/Models/BotBrainType.cs:12` | `BotBrainType` | propriedade | `SpawnType` | public | Q02 §doc |
| `Client/Models/BotBrainType.cs:13` | `BotBrainType` | propriedade | `Name` | public | Q02 §doc |
| `Client/Models/BotBrainType.cs:15` | `BotBrainType` | construtor | `BotBrainType` |  | Q02 §doc |
| `Client/Models/BotBrainType.cs:20` | `BotBrainType` | construtor | `BotBrainType` |  | Q02 §doc |
| `Client/Models/BotBrainType.cs:25` | `BotBrainType` | método | `ToString` | public override | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:20` | `BotOwnerBrainActivatePatch` | método | `GetTargetMethod` | protected override | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:27` | `BotOwnerBrainActivatePatch` | método | `PatchPostfix` | protected static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:39` | `BotOwnerBrainActivatePatch` | método | `registerBot` | private static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:62` | `BotOwnerBrainActivatePatch` | método | `registerBotComponents` | private static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:69` | `BotOwnerBrainActivatePatch` | método | `adjustEftBotCounts` | private static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:78` | `BotOwnerBrainActivatePatch` | método | `updateBotHostilities` | private static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:87` | `BotOwnerBrainActivatePatch` | método | `registerBotAsHumanPlayer` | private static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:100` | `BotOwnerBrainActivatePatch` | método | `deletePlayer` | private static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:115` | `BotOwnerBrainActivatePatch` | método | `shouldMakeBotGroupHostileTowardAllBosses` | private static | Q02 §doc |
| `Client/Patches/BotOwnerBrainActivatePatch.cs:130` | `BotOwnerBrainActivatePatch` | método | `reduceBotCounts` | private static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:19` | `QuestingBotsExternal` | método | `GetRemainingBotGenerators` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:20` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorProgress` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:21` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorType` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:23` | `QuestingBotsExternal` | método | `GetJobAssignmentHistoryCsvData` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:40` | `QuestingBotsExternal` | método | `GetCurrentDecision` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:53` | `QuestingBotsExternal` | método | `GetCurrentQuestActionType` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:66` | `QuestingBotsExternal` | método | `GetCurrentQuestName` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:77` | `QuestingBotsExternal` | método | `IsCurrentJobAssignmentAnEftQuest` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:88` | `QuestingBotsExternal` | método | `GetCurrentQuestLocation` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:104` | `QuestingBotsExternal` | método | `HasActiveJobAssignment` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:115` | `QuestingBotsExternal` | método | `HasAQuestingBoss` | public static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:126` | `QuestingBotsExternal` | método | `GetBotObjectiveManagerForActiveBot` | private static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:136` | `QuestingBotsExternal` | método | `GetCurrentJobAssignmentForActiveBot` | private static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:147` | `QuestingBotsExternal` | método | `IsActive` | private static | Q02 §doc |
| `Client/QuestingBotsExternal.cs:152` | `QuestingBotsExternal` | método | `IsActive` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:16` | `QuestingBotsBotGeneratorStatus` | propriedade | `IsValid` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:17` | `QuestingBotsBotGeneratorStatus` | propriedade | `RemainingBotGenerators` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:18` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorProgress` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:19` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorType` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:21` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:23` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:34` | `QuestingBotsBotQuestInfo` | propriedade | `IsValid` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:35` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentDecision` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:36` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentActionType` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:37` | `QuestingBotsBotQuestInfo` | propriedade | `QuestName` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:38` | `QuestingBotsBotQuestInfo` | propriedade | `QuestLocation` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:39` | `QuestingBotsBotQuestInfo` | propriedade | `IsEftQuest` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:41` | `QuestingBotsBotQuestInfo` | propriedade | `HasAQuest` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:43` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:45` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:52` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:62` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `IsValid` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:63` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestampText` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:64` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestampText` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:65` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestName` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:66` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestObjectiveName` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:67` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestStep` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:68` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `Status` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:70` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestamp` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:71` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestamp` | public | Q02 §doc |
| `Client/QuestingBotsInterop.cs:73` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:75` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | Q02 §doc |
| `Client/QuestingBotsInterop.cs:89` | `QuestingBotsInterop` | campo | `_QuestingBotsLoadedChecked` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:90` | `QuestingBotsInterop` | campo | `_QuestingBotsInteropInited` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:92` | `QuestingBotsInterop` | campo | `_IsQuestingBotsLoaded` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:93` | `QuestingBotsInterop` | campo | `_QuestingBotsExternalType` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:95` | `QuestingBotsInterop` | campo | `_GetRemainingBotGeneratorsMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:96` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorProgressMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:97` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorTypeMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:98` | `QuestingBotsInterop` | campo | `_GetCurrentDecisionMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:99` | `QuestingBotsInterop` | campo | `_GetCurrentQuestActionTypeMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:100` | `QuestingBotsInterop` | campo | `_GetCurrentQuestNameMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:101` | `QuestingBotsInterop` | campo | `_GetCurrentQuestLocationMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:102` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentAnEftQuestMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:103` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentActiveMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:104` | `QuestingBotsInterop` | campo | `_HasAQuestingBossMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:105` | `QuestingBotsInterop` | campo | `_GetJobAssignmentHistoryCsvDataMethod` | private static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:110` | `QuestingBotsInterop` | método | `IsQuestingBotsLoaded` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:125` | `QuestingBotsInterop` | método | `Init` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:160` | `QuestingBotsInterop` | método | `GetBotGeneratorStatus` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:177` | `QuestingBotsInterop` | método | `GetBotQuestInfo` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:208` | `QuestingBotsInterop` | método | `GetCurrentDecision` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:220` | `QuestingBotsInterop` | método | `GetCurrentQuestActionType` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:232` | `QuestingBotsInterop` | método | `GetCurrentQuestName` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:244` | `QuestingBotsInterop` | método | `GetCurrentQuestLocation` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:256` | `QuestingBotsInterop` | método | `IsCurrentJobAssignmentAnEftQuest` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:268` | `QuestingBotsInterop` | método | `HasAnActiveJobAssignment` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:280` | `QuestingBotsInterop` | método | `HasAQuestingBoss` | public static | Q02 §doc |
| `Client/QuestingBotsInterop.cs:292` | `QuestingBotsInterop` | método | `GetJobAssignmentHistory` | public static | Q02 §doc |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:16` | `BotDisposedPatch` | método | `GetTargetMethod` | protected override | Q02 §doc |
| `Interop/Client-InteropTest/BotDisposedPatch.cs:22` | `BotDisposedPatch` | método | `PatchPostfix` | protected static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:17` | `BotInformationLoggingComponent` | campo | `UPDATE_DELAY` | private const | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:18` | `BotInformationLoggingComponent` | campo | `NO_DECISION_TEXT` | private const | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:19` | `BotInformationLoggingComponent` | campo | `NO_ACTION_TEXT` | private const | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:21` | `BotInformationLoggingComponent` | campo | `updateTimer` | private | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:23` | `BotInformationLoggingComponent` | método | `Update` | protected | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:53` | `BotInformationLoggingComponent` | método | `logBotDecision` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:64` | `BotInformationLoggingComponent` | método | `logBotQuestingActionType` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:75` | `BotInformationLoggingComponent` | método | `logBotQuestName` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:86` | `BotInformationLoggingComponent` | método | `logBotQuestLocation` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:99` | `BotInformationLoggingComponent` | método | `logBotQuestIsEftQuest` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:112` | `BotInformationLoggingComponent` | método | `logBotHasActiveJobAssignment` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:119` | `BotInformationLoggingComponent` | método | `logBotHasAQuestingBoss` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotInformationLoggingComponent.cs:126` | `BotInformationLoggingComponent` | método | `logBotQuestInfo` | private static | Q02 §doc |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:16` | `BotsControllerInitPatch` | campo | `UPDATE_DELAY` | private const | Q02 §doc |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:18` | `BotsControllerInitPatch` | método | `GetTargetMethod` | protected override | Q02 §doc |
| `Interop/Client-InteropTest/BotsControllerInitPatch.cs:24` | `BotsControllerInitPatch` | método | `PatchPostfix` | protected static | Q02 §doc |
| `Interop/Client-InteropTest/GameStartPatch.cs:15` | `GameStartPatch` | método | `GetTargetMethod` | protected override | Q02 §doc |
| `Interop/Client-InteropTest/GameStartPatch.cs:21` | `GameStartPatch` | método | `PatchPostfix` | protected static | Q02 §doc |
| `Interop/Client-InteropTest/GameStartPatch.cs:38` | `GameStartPatch` | método | `checkBotGenerators` | private static async | Q02 §doc |
| `Interop/Client-InteropTest/LoggingController.cs:11` | `LoggingController` | propriedade | `Logger` | public static | Q02 §doc |
| `Interop/Client-InteropTest/LoggingController.cs:13` | `LoggingController` | método | `LogInfo` | public static | Q02 §doc |
| `Interop/Client-InteropTest/LoggingController.cs:18` | `LoggingController` | método | `LogWarning` | public static | Q02 §doc |
| `Interop/Client-InteropTest/LoggingController.cs:23` | `LoggingController` | método | `LogError` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:14` | `QuestingBotsExternal` | método | `GetRemainingBotGenerators` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:19` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorProgress` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:24` | `QuestingBotsExternal` | método | `GetCurrentBotGeneratorType` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsExternal.cs:29` | `QuestingBotsExternal` | método | `GetCurrentDecision` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:15` | `QuestingBotsBotGeneratorStatus` | propriedade | `IsValid` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:16` | `QuestingBotsBotGeneratorStatus` | propriedade | `RemainingBotGenerators` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:17` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorProgress` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:18` | `QuestingBotsBotGeneratorStatus` | propriedade | `CurrentBotGeneratorType` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:20` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:22` | `QuestingBotsBotGeneratorStatus` | construtor | `QuestingBotsBotGeneratorStatus` |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:33` | `QuestingBotsBotQuestInfo` | propriedade | `IsValid` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:34` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentDecision` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:35` | `QuestingBotsBotQuestInfo` | propriedade | `CurrentActionType` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:36` | `QuestingBotsBotQuestInfo` | propriedade | `QuestName` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:37` | `QuestingBotsBotQuestInfo` | propriedade | `QuestLocation` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:38` | `QuestingBotsBotQuestInfo` | propriedade | `IsEftQuest` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:40` | `QuestingBotsBotQuestInfo` | propriedade | `HasAQuest` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:42` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:44` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:51` | `QuestingBotsBotQuestInfo` | construtor | `QuestingBotsBotQuestInfo` |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:61` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `IsValid` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:62` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestampText` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:63` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestampText` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:64` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestName` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:65` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestObjectiveName` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:66` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `QuestStep` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:67` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `Status` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:69` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `StartTimestamp` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:70` | `QuestingBotsBotJobAssignmentHistoryEntry` | propriedade | `EndTimestamp` | public | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:72` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:74` | `QuestingBotsBotJobAssignmentHistoryEntry` | construtor | `QuestingBotsBotJobAssignmentHistoryEntry` |  | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:88` | `QuestingBotsInterop` | campo | `_QuestingBotsLoadedChecked` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:89` | `QuestingBotsInterop` | campo | `_QuestingBotsInteropInited` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:91` | `QuestingBotsInterop` | campo | `_IsQuestingBotsLoaded` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:92` | `QuestingBotsInterop` | campo | `_QuestingBotsExternalType` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:94` | `QuestingBotsInterop` | campo | `_GetRemainingBotGeneratorsMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:95` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorProgressMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:96` | `QuestingBotsInterop` | campo | `_GetCurrentBotGeneratorTypeMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:97` | `QuestingBotsInterop` | campo | `_GetCurrentDecisionMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:98` | `QuestingBotsInterop` | campo | `_GetCurrentQuestActionTypeMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:99` | `QuestingBotsInterop` | campo | `_GetCurrentQuestNameMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:100` | `QuestingBotsInterop` | campo | `_GetCurrentQuestLocationMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:101` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentAnEftQuestMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:102` | `QuestingBotsInterop` | campo | `_IsCurrentJobAssignmentActiveMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:103` | `QuestingBotsInterop` | campo | `_HasAQuestingBossMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:104` | `QuestingBotsInterop` | campo | `_GetJobAssignmentHistoryCsvDataMethod` | private static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:109` | `QuestingBotsInterop` | método | `IsQuestingBotsLoaded` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:124` | `QuestingBotsInterop` | método | `Init` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:159` | `QuestingBotsInterop` | método | `GetBotGeneratorStatus` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:176` | `QuestingBotsInterop` | método | `GetBotQuestInfo` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:207` | `QuestingBotsInterop` | método | `GetCurrentDecision` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:219` | `QuestingBotsInterop` | método | `GetCurrentQuestActionType` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:231` | `QuestingBotsInterop` | método | `GetCurrentQuestName` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:243` | `QuestingBotsInterop` | método | `GetCurrentQuestLocation` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:255` | `QuestingBotsInterop` | método | `IsCurrentJobAssignmentAnEftQuest` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:267` | `QuestingBotsInterop` | método | `HasAnActiveJobAssignment` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:279` | `QuestingBotsInterop` | método | `HasAQuestingBoss` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInterop.cs:291` | `QuestingBotsInterop` | método | `GetJobAssignmentHistory` | public static | Q02 §doc |
| `Interop/Client-InteropTest/QuestingBotsInteropTestPlugin.cs:14` | `QuestingBotsInteropTestPlugin` | método | `Awake` | protected | Q02 §doc |
