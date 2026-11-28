# Inventário — LootingBots 1.7.0

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **39** · Linhas: **6573**
- Tipos: **49**
- Ocorrências de patch (atributos + alvos): **19**
- Chamadas BigBrain: **7** · Entradas de configuração (`.Bind`): **34**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `LootingBots/ConfigurationManagerAttributes.cs` | 103 | ConfigurationManagerAttributes | | |
| `LootingBots/External.cs` | 144 | External | | |
| `LootingBots/LootingBots.cs` | 547 | LootingBots | | |
| `LootingBots/LootingBotsExtensions.cs` | 47 | LootingBotsExtensions | | |
| `LootingBots/LootingBotsInterop.cs` | 158 | LootingBotsInterop | | |
| `LootingBots/LootingLayer.cs` | 122 | LootingLayer | | |
| `LootingBots/Actions/LootingAction.cs` | 30 | LootingAction | | |
| `LootingBots/Actions/LootingMoveAction.cs` | 58 | LootingMoveAction | | |
| `LootingBots/Actions/LootingSwapAction.cs` | 88 | LootingSwapAction | | |
| `LootingBots/Actions/LootingThrowAction.cs` | 57 | LootingThrowAction | | |
| `LootingBots/Components/ItemAppraiser.cs` | 233 | ItemAppraiser | | |
| `LootingBots/Components/LootFinder.cs` | 660 | LootFinder, LootType, PathExtensions | | |
| `LootingBots/Components/LootingBrain.cs` | 568 | LootingBrain | | |
| `LootingBots/Components/LootingInventoryController.cs` | 1355 | GearValue, ValuePair, BotStats, LootingInventoryController | | |
| `LootingBots/Components/LootingTransactionController.cs` | 413 | LootingTransactionController | | |
| `LootingBots/Logic/FindLootLogic.cs` | 43 | FindLootLogic | | |
| `LootingBots/Logic/LootingLogic.cs` | 263 | LootingLogic | | |
| `LootingBots/Logic/PeacefulLogic.cs` | 19 | PeacefulLogic | | |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs` | 27 | CleanCacheOnRaidEndPatch | | |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs` | 32 | EnableWeaponSwitchingPatch | | |
| `LootingBots/Patches/InvokeOnKillPatch.cs` | 37 | InvokeOnKillPatch | | |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs` | 24 | LootDataHaveActionsPatch | | |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs` | 20 | LootDataSetTargetLootClusterPatch | | |
| `LootingBots/Patches/OnAirdropLandedPatch.cs` | 27 | OnAirdropLandedPatch | | |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs` | 37 | RemoveLootingBrainPatch | | |
| `LootingBots/Utilities/ActiveBotCache.cs` | 61 | ActiveBotCache | | |
| `LootingBots/Utilities/BotTypes.cs` | 180 | BotType, BotTypeUtils | | |
| `LootingBots/Utilities/ColliderDistanceComparer.cs` | 13 | ColliderDistanceComparer | | |
| `LootingBots/Utilities/EquipmentTypes.cs` | 264 | EquipmentType, CanEquipEquipmentType, EquipmentTypeUtils | | |
| `LootingBots/Utilities/GameObjectHelper.cs` | 21 | GameObjectHelper | | |
| `LootingBots/Utilities/ListActionPool.cs` | 60 | ListActionPool | | |
| `LootingBots/Utilities/Log.cs` | 183 | LogLevel, BotLog, Log, LogUtils | | |
| `LootingBots/Utilities/LootCache.cs` | 107 | ActiveLootCache | | |
| `LootingBots/Utilities/LootUtils.cs` | 335 | LootUtils | | |
| `LootingBots/Utilities/NonLinqUtils.cs` | 32 | NonLinqUtils | | |
| `LootingBots/Utilities/ScanScheduler.cs` | 75 | ScanScheduler | | |
| `LootingBotsServerMod/ModMetadata.cs` | 20 | ModMetadata | | |
| `LootingBotsServerMod/PostDBLoad.cs` | 103 | — | | |
| `LootingBotsServerMod/Models/ConfigModel.cs` | 7 | ConfigModel | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `LootingBots/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `LootingBots/External.cs:9` | class | `External` | public static |  | |
| `LootingBots/LootingBots.cs:14` | class | `LootingBots` | public | BaseUnityPlugin | |
| `LootingBots/LootingBotsExtensions.cs:6` | class | `LootingBotsExtensions` | public static |  | |
| `LootingBots/LootingBotsInterop.cs:9` | class | `LootingBotsInterop` | internal static |  | |
| `LootingBots/LootingLayer.cs:11` | class | `LootingLayer` | internal | CustomLayer | |
| `LootingBots/Actions/LootingAction.cs:9` | class | `LootingAction` | public abstract |  | |
| `LootingBots/Actions/LootingMoveAction.cs:11` | class | `LootingMoveAction` | public | LootingAction | |
| `LootingBots/Actions/LootingSwapAction.cs:12` | class | `LootingSwapAction` | public | LootingAction | |
| `LootingBots/Actions/LootingThrowAction.cs:11` | class | `LootingThrowAction` | public | LootingAction | |
| `LootingBots/Components/ItemAppraiser.cs:11` | class | `ItemAppraiser` | public |  | |
| `LootingBots/Components/LootFinder.cs:13` | class | `LootFinder` | public | MonoBehaviour | |
| `LootingBots/Components/LootFinder.cs:58` | enum | `LootType` | public | byte | |
| `LootingBots/Components/LootFinder.cs:628` | class | `PathExtensions` | public static |  | |
| `LootingBots/Components/LootingBrain.cs:10` | class | `LootingBrain` | public | MonoBehaviour | |
| `LootingBots/Components/LootingInventoryController.cs:13` | class | `GearValue` | public |  | |
| `LootingBots/Components/LootingInventoryController.cs:20` | class | `ValuePair` | public |  | |
| `LootingBots/Components/LootingInventoryController.cs:38` | class | `BotStats` | public |  | |
| `LootingBots/Components/LootingInventoryController.cs:80` | class | `LootingInventoryController` | public |  | |
| `LootingBots/Components/LootingTransactionController.cs:9` | class | `LootingTransactionController` | public |  | |
| `LootingBots/Logic/FindLootLogic.cs:8` | class | `FindLootLogic` | internal | CustomLogic(botOwner) | |
| `LootingBots/Logic/LootingLogic.cs:10` | class | `LootingLogic` | internal | CustomLogic(botOwner) | |
| `LootingBots/Logic/PeacefulLogic.cs:11` | class | `PeacefulLogic` | internal | CustomLogic(botOwner) | |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:8` | class | `CleanCacheOnRaidEndPatch` | public | ModulePatch | |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:8` | class | `EnableWeaponSwitchingPatch` | public | ModulePatch | |
| `LootingBots/Patches/InvokeOnKillPatch.cs:10` | class | `InvokeOnKillPatch` | public | ModulePatch | |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:9` | class | `LootDataHaveActionsPatch` | public | ModulePatch | |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:8` | class | `LootDataSetTargetLootClusterPatch` | public | ModulePatch | |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:7` | class | `OnAirdropLandedPatch` | public | ModulePatch | |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:9` | class | `RemoveLootingBrainPatch` | public | ModulePatch | |
| `LootingBots/Utilities/ActiveBotCache.cs:8` | class | `ActiveBotCache` | public static |  | |
| `LootingBots/Utilities/BotTypes.cs:7` | enum | `BotType` | public |  | |
| `LootingBots/Utilities/BotTypes.cs:22` | class | `BotTypeUtils` | public static |  | |
| `LootingBots/Utilities/ColliderDistanceComparer.cs:5` | class | `ColliderDistanceComparer` | public | IComparer<Collider> | |
| `LootingBots/Utilities/EquipmentTypes.cs:6` | enum | `EquipmentType` | public |  | |
| `LootingBots/Utilities/EquipmentTypes.cs:39` | enum | `CanEquipEquipmentType` | public |  | |
| `LootingBots/Utilities/EquipmentTypes.cs:56` | class | `EquipmentTypeUtils` | public static |  | |
| `LootingBots/Utilities/GameObjectHelper.cs:9` | class | `GameObjectHelper` | public static |  | |
| `LootingBots/Utilities/ListActionPool.cs:6` | class | `ListActionPool` | public static |  | |
| `LootingBots/Utilities/Log.cs:6` | enum | `LogLevel` | public |  | |
| `LootingBots/Utilities/Log.cs:39` | class | `BotLog` | public |  | |
| `LootingBots/Utilities/Log.cs:117` | class | `Log` | public |  | |
| `LootingBots/Utilities/Log.cs:157` | class | `LogUtils` | public static |  | |
| `LootingBots/Utilities/LootCache.cs:10` | class | `ActiveLootCache` | public static |  | |
| `LootingBots/Utilities/LootUtils.cs:9` | class | `LootUtils` | public static |  | |
| `LootingBots/Utilities/NonLinqUtils.cs:5` | class | `NonLinqUtils` | public static |  | |
| `LootingBots/Utilities/ScanScheduler.cs:3` | class | `ScanScheduler` | public static |  | |
| `LootingBotsServerMod/ModMetadata.cs:7` | record | `ModMetadata` | public | AbstractModMetadata | |
| `LootingBotsServerMod/Models/ConfigModel.cs:3` | record | `ConfigModel` | public |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `LootingBots/LootingBotsInterop.cs:59` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")` | |
| `LootingBots/LootingBotsInterop.cs:60` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")` | |
| `LootingBots/LootingBotsInterop.cs:61` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "CheckIfInventoryFull")` | |
| `LootingBots/LootingBotsInterop.cs:62` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetNetLootValue")` | |
| `LootingBots/LootingBotsInterop.cs:63` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetItemPrice")` | |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:12` | `CleanCacheOnRaidEndPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.Dispose), BindingFlags.Public \| BindingFlags.Instance)` | |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:15` | `CleanCacheOnRaidEndPatch` | atributo | `[PatchPrefix]` | |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:12` | `EnableWeaponSwitchingPatch` | alvo | `typeof(BotDifficultySettingsClass).GetMethod(nameof(BotDifficultySettingsClass.ApplyPresetLocation))` | |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:15` | `EnableWeaponSwitchingPatch` | atributo | `[PatchPostfix]` | |
| `LootingBots/Patches/InvokeOnKillPatch.cs:14` | `InvokeOnKillPatch` | alvo | `typeof(LocalPlayer).GetMethod(nameof(LocalPlayer.OnBeenKilledByAggressor))` | |
| `LootingBots/Patches/InvokeOnKillPatch.cs:17` | `InvokeOnKillPatch` | atributo | `[PatchPostfix]` | |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:13` | `LootDataHaveActionsPatch` | alvo | `typeof(PatrolLootPointsData).GetMethod(` | |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:19` | `LootDataHaveActionsPatch` | atributo | `[PatchTranspiler]` | |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:12` | `LootDataSetTargetLootClusterPatch` | alvo | `typeof(PatrolLootPointsData).GetMethod(nameof(PatrolLootPointsData.SetTargetLootCluster))` | |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:15` | `LootDataSetTargetLootClusterPatch` | atributo | `[PatchTranspiler]` | |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:14` | `OnAirdropLandedPatch` | alvo | `typeof(AirdropLogicClass).GetMethod(nameof(AirdropLogicClass.method_0))` | |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:17` | `OnAirdropLandedPatch` | atributo | `[PatchPostfix]` | |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:13` | `RemoveLootingBrainPatch` | alvo | `typeof(BotOwner).GetMethod(nameof(BotOwner.Dispose), BindingFlags.Public \| BindingFlags.Instance)` | |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:16` | `RemoveLootingBrainPatch` | atributo | `[PatchPrefix]` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `LootingBots/LootingBots.cs:461` | `LootingBots` | `BrainManager.RemoveLayer(` | |
| `LootingBots/LootingBots.cs:467` | `LootingBots` | `BrainManager.RemoveLayer("LootPatrol", ["Assault", "PmcUsec", "PmcBear"]);` | |
| `LootingBots/LootingBots.cs:469` | `LootingBots` | `BrainManager.AddCustomLayer(` | |
| `LootingBots/LootingBots.cs:500` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["PMC", "PmcUsec", "PmcBear", "ExUsec", "ArenaFighter"], 5);` | |
| `LootingBots/LootingBots.cs:502` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["SectantWarrior"], 13);` | |
| `LootingBots/LootingBots.cs:504` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["SectantPriest"], 13);` | |
| `LootingBots/LootingBots.cs:506` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["Obdolbs"], 11);` | |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `LootingBots/LootingBots.cs:90` | `LootingBots` | `CorpseLootingEnabled = Config.Bind(` | |
| `LootingBots/LootingBots.cs:100` | `LootingBots` | `DetectCorpseNeedsSight = Config.Bind(` | |
| `LootingBots/LootingBots.cs:110` | `LootingBots` | `DetectCorpseDistance = Config.Bind(` | |
| `LootingBots/LootingBots.cs:121` | `LootingBots` | `ContainerLootingEnabled = Config.Bind(` | |
| `LootingBots/LootingBots.cs:131` | `LootingBots` | `DetectContainerNeedsSight = Config.Bind(` | |
| `LootingBots/LootingBots.cs:141` | `LootingBots` | `DetectContainerDistance = Config.Bind(` | |
| `LootingBots/LootingBots.cs:152` | `LootingBots` | `LooseItemLootingEnabled = Config.Bind(` | |
| `LootingBots/LootingBots.cs:162` | `LootingBots` | `DetectItemNeedsSight = Config.Bind(` | |
| `LootingBots/LootingBots.cs:172` | `LootingBots` | `DetectItemDistance = Config.Bind(` | |
| `LootingBots/LootingBots.cs:183` | `LootingBots` | `LootingLogLevels = Config.Bind(` | |
| `LootingBots/LootingBots.cs:193` | `LootingBots` | `InteropLogLevels = Config.Bind(` | |
| `LootingBots/LootingBots.cs:203` | `LootingBots` | `FilterLogsOnBot = Config.Bind(` | |
| `LootingBots/LootingBots.cs:213` | `LootingBots` | `DebugLootNavigation = Config.Bind(` | |
| `LootingBots/LootingBots.cs:225` | `LootingBots` | `InitialStartTimer = Config.Bind(` | |
| `LootingBots/LootingBots.cs:235` | `LootingBots` | `LootScanInterval = Config.Bind(` | |
| `LootingBots/LootingBots.cs:245` | `LootingBots` | `TransactionDelay = Config.Bind(` | |
| `LootingBots/LootingBots.cs:255` | `LootingBots` | `UseExamineTime = Config.Bind(` | |
| `LootingBots/LootingBots.cs:269` | `LootingBots` | `BotsAlwaysCloseContainers = Config.Bind(` | |
| `LootingBots/LootingBots.cs:279` | `LootingBots` | `UseMarketPrices = Config.Bind(` | |
| `LootingBots/LootingBots.cs:289` | `LootingBots` | `ValueFromMods = Config.Bind(` | |
| `LootingBots/LootingBots.cs:299` | `LootingBots` | `CanStripAttachments = Config.Bind(` | |
| `LootingBots/LootingBots.cs:309` | `LootingBots` | `LootTimeout = Config.Bind(` | |
| `LootingBots/LootingBots.cs:319` | `LootingBots` | `PMCMinLootThreshold = Config.Bind(` | |
| `LootingBots/LootingBots.cs:329` | `LootingBots` | `PMCMaxLootThreshold = Config.Bind(` | |
| `LootingBots/LootingBots.cs:339` | `LootingBots` | `PMCGearToEquip = Config.Bind(` | |
| `LootingBots/LootingBots.cs:349` | `LootingBots` | `PMCGearToPickup = Config.Bind(` | |
| `LootingBots/LootingBots.cs:359` | `LootingBots` | `ScavMinLootThreshold = Config.Bind(` | |
| `LootingBots/LootingBots.cs:369` | `LootingBots` | `ScavMaxLootThreshold = Config.Bind(` | |
| `LootingBots/LootingBots.cs:379` | `LootingBots` | `ScavGearToEquip = Config.Bind(` | |
| `LootingBots/LootingBots.cs:389` | `LootingBots` | `ScavGearToPickup = Config.Bind(` | |
| `LootingBots/LootingBots.cs:400` | `LootingBots` | `ItemAppraiserLogLevels = Config.Bind(` | |
| `LootingBots/LootingBots.cs:414` | `LootingBots` | `MaxActiveLootingBots = Config.Bind(` | |
| `LootingBots/LootingBots.cs:424` | `LootingBots` | `LimitDistanceFromPlayer = Config.Bind(` | |
| `LootingBots/LootingBots.cs:434` | `LootingBots` | `MaxConcurrentScans = Config.Bind(` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `LootingBots/LootingBots.cs:12` | `[BepInPlugin(MOD_GUID, MOD_NAME, MOD_VERSION)]` | |
| `LootingBots/LootingBots.cs:13` | `[BepInDependency("xyz.drakia.bigbrain", "1.4.0")]` | |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `LootingBots/ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:44` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:49` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:54` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:59` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:65` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:71` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:76` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:82` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:87` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:92` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:97` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `LootingBots/ConfigurationManagerAttributes.cs:102` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
| `LootingBots/External.cs:11` | `External` | campo | `_interopLogs` | private static readonly | |
| `LootingBots/External.cs:16` | `External` | método | `ForceBotToScanLoot` | public static | |
| `LootingBots/External.cs:44` | `External` | método | `PreventBotFromLooting` | public static | |
| `LootingBots/External.cs:70` | `External` | método | `CheckIfInventoryFull` | public static | |
| `LootingBots/External.cs:89` | `External` | método | `GetNetLootValue` | public static | |
| `LootingBots/External.cs:109` | `External` | método | `GetItemPrice` | public static | |
| `LootingBots/External.cs:114` | `External` | método | `GetAllComponents` | private static | |
| `LootingBots/External.cs:121` | `External` | método | `GetLootingBrain` | private static | |
| `LootingBots/External.cs:127` | `External` | método | `GetLootFinder` | private static | |
| `LootingBots/External.cs:133` | `External` | método | `GetOrCreateInteropLog` | private static | |
| `LootingBots/LootingBots.cs:16` | `LootingBots` | campo | `_patchManager` | private | |
| `LootingBots/LootingBots.cs:18` | `LootingBots` | campo | `MOD_GUID` | private const | |
| `LootingBots/LootingBots.cs:19` | `LootingBots` | campo | `MOD_NAME` | private const | |
| `LootingBots/LootingBots.cs:20` | `LootingBots` | campo | `MOD_VERSION` | private const | |
| `LootingBots/LootingBots.cs:22` | `LootingBots` | campo | `SettingsDefaults` | public const | |
| `LootingBots/LootingBots.cs:24` | `LootingBots` | campo | `CanPickupEquipmentDefaults` | public const | |
| `LootingBots/LootingBots.cs:39` | `LootingBots` | campo | `CorpseLootingEnabled` | public static | |
| `LootingBots/LootingBots.cs:40` | `LootingBots` | campo | `ContainerLootingEnabled` | public static | |
| `LootingBots/LootingBots.cs:41` | `LootingBots` | campo | `LooseItemLootingEnabled` | public static | |
| `LootingBots/LootingBots.cs:42` | `LootingBots` | campo | `InitialStartTimer` | public static | |
| `LootingBots/LootingBots.cs:44` | `LootingBots` | campo | `LootScanInterval` | public static | |
| `LootingBots/LootingBots.cs:45` | `LootingBots` | campo | `DetectItemDistance` | public static | |
| `LootingBots/LootingBots.cs:46` | `LootingBots` | campo | `DetectItemNeedsSight` | public static | |
| `LootingBots/LootingBots.cs:47` | `LootingBots` | campo | `DetectContainerDistance` | public static | |
| `LootingBots/LootingBots.cs:48` | `LootingBots` | campo | `DetectContainerNeedsSight` | public static | |
| `LootingBots/LootingBots.cs:49` | `LootingBots` | campo | `DetectCorpseDistance` | public static | |
| `LootingBots/LootingBots.cs:50` | `LootingBots` | campo | `DetectCorpseNeedsSight` | public static | |
| `LootingBots/LootingBots.cs:52` | `LootingBots` | campo | `DebugLootNavigation` | public static | |
| `LootingBots/LootingBots.cs:53` | `LootingBots` | campo | `LootingLogLevels` | public static | |
| `LootingBots/LootingBots.cs:54` | `LootingBots` | campo | `InteropLogLevels` | public static | |
| `LootingBots/LootingBots.cs:56` | `LootingBots` | campo | `FilterLogsOnBot` | public static | |
| `LootingBots/LootingBots.cs:57` | `LootingBots` | campo | `LootLog` | public static | |
| `LootingBots/LootingBots.cs:58` | `LootingBots` | campo | `InteropLog` | public static | |
| `LootingBots/LootingBots.cs:61` | `LootingBots` | campo | `BotsAlwaysCloseContainers` | public static | |
| `LootingBots/LootingBots.cs:62` | `LootingBots` | campo | `UseMarketPrices` | public static | |
| `LootingBots/LootingBots.cs:63` | `LootingBots` | campo | `TransactionDelay` | public static | |
| `LootingBots/LootingBots.cs:64` | `LootingBots` | campo | `UseExamineTime` | public static | |
| `LootingBots/LootingBots.cs:65` | `LootingBots` | campo | `ValueFromMods` | public static | |
| `LootingBots/LootingBots.cs:66` | `LootingBots` | campo | `CanStripAttachments` | public static | |
| `LootingBots/LootingBots.cs:67` | `LootingBots` | campo | `LootTimeout` | public static | |
| `LootingBots/LootingBots.cs:69` | `LootingBots` | campo | `PMCMinLootThreshold` | public static | |
| `LootingBots/LootingBots.cs:70` | `LootingBots` | campo | `PMCMaxLootThreshold` | public static | |
| `LootingBots/LootingBots.cs:71` | `LootingBots` | campo | `ScavMinLootThreshold` | public static | |
| `LootingBots/LootingBots.cs:72` | `LootingBots` | campo | `ScavMaxLootThreshold` | public static | |
| `LootingBots/LootingBots.cs:74` | `LootingBots` | campo | `PMCGearToEquip` | public static | |
| `LootingBots/LootingBots.cs:75` | `LootingBots` | campo | `PMCGearToPickup` | public static | |
| `LootingBots/LootingBots.cs:76` | `LootingBots` | campo | `ScavGearToEquip` | public static | |
| `LootingBots/LootingBots.cs:77` | `LootingBots` | campo | `ScavGearToPickup` | public static | |
| `LootingBots/LootingBots.cs:79` | `LootingBots` | campo | `ItemAppraiserLogLevels` | public static | |
| `LootingBots/LootingBots.cs:80` | `LootingBots` | campo | `ItemAppraiserLog` | public static | |
| `LootingBots/LootingBots.cs:81` | `LootingBots` | propriedade | `ItemAppraiser` | public static | |
| `LootingBots/LootingBots.cs:84` | `LootingBots` | campo | `MaxActiveLootingBots` | public static | |
| `LootingBots/LootingBots.cs:85` | `LootingBots` | campo | `LimitDistanceFromPlayer` | public static | |
| `LootingBots/LootingBots.cs:86` | `LootingBots` | campo | `MaxConcurrentScans` | public static | |
| `LootingBots/LootingBots.cs:88` | `LootingBots` | método | `LootFinderSettings` | public | |
| `LootingBots/LootingBots.cs:267` | `LootingBots` | método | `LootSettings` | public | |
| `LootingBots/LootingBots.cs:412` | `LootingBots` | método | `PerformanceSettings` | public | |
| `LootingBots/LootingBots.cs:446` | `LootingBots` | método | `Awake` | public | |
| `LootingBots/LootingBots.cs:509` | `LootingBots` | método | `Update` | public | |
| `LootingBots/LootingBotsExtensions.cs:8` | `LootingBotsExtensions` | método | `GetClosestPlayer` | public static | |
| `LootingBots/LootingBotsExtensions.cs:37` | `LootingBotsExtensions` | método | `GetFirstItem` | public static | |
| `LootingBots/LootingBotsInterop.cs:11` | `LootingBotsInterop` | campo | `_LootingBotsLoadedChecked` | private static | |
| `LootingBots/LootingBotsInterop.cs:12` | `LootingBotsInterop` | campo | `_LootingBotsInteropInited` | private static | |
| `LootingBots/LootingBotsInterop.cs:14` | `LootingBotsInterop` | campo | `_IsLootingBotsLoaded` | private static | |
| `LootingBots/LootingBotsInterop.cs:15` | `LootingBotsInterop` | campo | `_LootingBotsExternalType` | private static | |
| `LootingBots/LootingBotsInterop.cs:16` | `LootingBotsInterop` | campo | `_ForceBotToScanLootMethod` | private static | |
| `LootingBots/LootingBotsInterop.cs:17` | `LootingBotsInterop` | campo | `_PreventBotFromLootingMethod` | private static | |
| `LootingBots/LootingBotsInterop.cs:18` | `LootingBotsInterop` | campo | `_CheckIfInventoryFullMethod` | private static | |
| `LootingBots/LootingBotsInterop.cs:19` | `LootingBotsInterop` | campo | `_GetNetLootValueMethod` | private static | |
| `LootingBots/LootingBotsInterop.cs:20` | `LootingBotsInterop` | campo | `_GetItemPriceMethod` | private static | |
| `LootingBots/LootingBotsInterop.cs:26` | `LootingBotsInterop` | método | `IsLootingBotsLoaded` | public static | |
| `LootingBots/LootingBotsInterop.cs:42` | `LootingBotsInterop` | método | `Init` | public static | |
| `LootingBots/LootingBotsInterop.cs:74` | `LootingBotsInterop` | método | `TryForceBotToScanLoot` | public static | |
| `LootingBots/LootingBotsInterop.cs:93` | `LootingBotsInterop` | método | `TryPreventBotFromLooting` | public static | |
| `LootingBots/LootingBotsInterop.cs:110` | `LootingBotsInterop` | método | `CheckIfInventoryFull` | public static | |
| `LootingBots/LootingBotsInterop.cs:127` | `LootingBotsInterop` | método | `GetNetLootValue` | public static | |
| `LootingBots/LootingBotsInterop.cs:145` | `LootingBotsInterop` | método | `GetItemPrice` | public static | |
| `LootingBots/LootingLayer.cs:13` | `LootingLayer` | campo | `_lootingBrain` | private readonly | |
| `LootingBots/LootingLayer.cs:14` | `LootingLayer` | campo | `_lootFinder` | private readonly | |
| `LootingBots/LootingLayer.cs:16` | `LootingLayer` | construtor | `LootingLayer` |  | |
| `LootingBots/LootingLayer.cs:28` | `LootingLayer` | método | `GetName` | public override | |
| `LootingBots/LootingLayer.cs:33` | `LootingLayer` | método | `IsActive` | public override | |
| `LootingBots/LootingLayer.cs:40` | `LootingLayer` | método | `Start` | public override | |
| `LootingBots/LootingLayer.cs:47` | `LootingLayer` | método | `Stop` | public override | |
| `LootingBots/LootingLayer.cs:56` | `LootingLayer` | método | `GetNextAction` | public override | |
| `LootingBots/LootingLayer.cs:71` | `LootingLayer` | método | `IsCurrentActionEnding` | public override | |
| `LootingBots/LootingLayer.cs:91` | `LootingLayer` | método | `BuildDebugText` | public override | |
| `LootingBots/LootingLayer.cs:118` | `LootingLayer` | método | `EndLooting` | public | |
| `LootingBots/Actions/LootingAction.cs:14` | `LootingAction` | propriedade | `Item` | public | |
| `LootingBots/Actions/LootingAction.cs:19` | `LootingAction` | propriedade | `NetWorthDelta` | public | |
| `LootingBots/Actions/LootingAction.cs:21` | `LootingAction` | método | `ExecuteAsync` | public abstract | |
| `LootingBots/Actions/LootingAction.cs:23` | `LootingAction` | método | `Return` | public abstract | |
| `LootingBots/Actions/LootingAction.cs:25` | `LootingAction` | método | `Reset` | protected virtual | |
| `LootingBots/Actions/LootingMoveAction.cs:13` | `LootingMoveAction` | campo | `_pool` | private static readonly | |
| `LootingBots/Actions/LootingMoveAction.cs:23` | `LootingMoveAction` | método | `Create` | public static | |
| `LootingBots/Actions/LootingMoveAction.cs:28` | `LootingMoveAction` | método | `Rent` | public static | |
| `LootingBots/Actions/LootingMoveAction.cs:41` | `LootingMoveAction` | propriedade | `Place` | public | |
| `LootingBots/Actions/LootingMoveAction.cs:43` | `LootingMoveAction` | método | `ExecuteAsync` | public override | |
| `LootingBots/Actions/LootingMoveAction.cs:48` | `LootingMoveAction` | método | `Return` | public override | |
| `LootingBots/Actions/LootingMoveAction.cs:53` | `LootingMoveAction` | método | `Reset` | protected override | |
| `LootingBots/Actions/LootingSwapAction.cs:14` | `LootingSwapAction` | campo | `_pool` | private static readonly | |
| `LootingBots/Actions/LootingSwapAction.cs:24` | `LootingSwapAction` | método | `Create` | public static | |
| `LootingBots/Actions/LootingSwapAction.cs:29` | `LootingSwapAction` | método | `Rent` | public static | |
| `LootingBots/Actions/LootingSwapAction.cs:43` | `LootingSwapAction` | propriedade | `ToSwap` | public | |
| `LootingBots/Actions/LootingSwapAction.cs:48` | `LootingSwapAction` | propriedade | `TransferItems` | public | |
| `LootingBots/Actions/LootingSwapAction.cs:50` | `LootingSwapAction` | método | `ExecuteAsync` | public override async | |
| `LootingBots/Actions/LootingSwapAction.cs:77` | `LootingSwapAction` | método | `Return` | public override | |
| `LootingBots/Actions/LootingSwapAction.cs:82` | `LootingSwapAction` | método | `Reset` | protected override | |
| `LootingBots/Actions/LootingThrowAction.cs:13` | `LootingThrowAction` | campo | `_pool` | private static readonly | |
| `LootingBots/Actions/LootingThrowAction.cs:22` | `LootingThrowAction` | método | `Create` | public static | |
| `LootingBots/Actions/LootingThrowAction.cs:27` | `LootingThrowAction` | método | `Rent` | public static | |
| `LootingBots/Actions/LootingThrowAction.cs:40` | `LootingThrowAction` | propriedade | `TransferItems` | public | |
| `LootingBots/Actions/LootingThrowAction.cs:42` | `LootingThrowAction` | método | `ExecuteAsync` | public override | |
| `LootingBots/Actions/LootingThrowAction.cs:47` | `LootingThrowAction` | método | `Return` | public override | |
| `LootingBots/Actions/LootingThrowAction.cs:52` | `LootingThrowAction` | método | `Reset` | protected override | |
| `LootingBots/Components/ItemAppraiser.cs:13` | `ItemAppraiser` | campo | `LastPriceUpdate` | public readonly | |
| `LootingBots/Components/ItemAppraiser.cs:15` | `ItemAppraiser` | campo | `HandbookData` | public | |
| `LootingBots/Components/ItemAppraiser.cs:16` | `ItemAppraiser` | campo | `MarketData` | public | |
| `LootingBots/Components/ItemAppraiser.cs:18` | `ItemAppraiser` | propriedade | `IsUpdatingPrices` | public | |
| `LootingBots/Components/ItemAppraiser.cs:20` | `ItemAppraiser` | método | `UpdatePricesAsync` | public async | |
| `LootingBots/Components/ItemAppraiser.cs:65` | `ItemAppraiser` | método | `GetItemPrice` | public | |
| `LootingBots/Components/ItemAppraiser.cs:106` | `ItemAppraiser` | método | `GetWeaponHandbookPrice` | public | |
| `LootingBots/Components/ItemAppraiser.cs:145` | `ItemAppraiser` | método | `GetItemHandbookPrice` | public | |
| `LootingBots/Components/ItemAppraiser.cs:169` | `ItemAppraiser` | método | `GetWeaponMarketPrice` | public | |
| `LootingBots/Components/ItemAppraiser.cs:209` | `ItemAppraiser` | método | `GetItemMarketPrice` | public | |
| `LootingBots/Components/LootFinder.cs:15` | `LootFinder` | campo | `_colliderPool` | private static readonly | |
| `LootingBots/Components/LootFinder.cs:17` | `LootFinder` | campo | `_lootingBrain` | private | |
| `LootingBots/Components/LootFinder.cs:18` | `LootFinder` | campo | `_botOwner` | private | |
| `LootingBots/Components/LootFinder.cs:19` | `LootFinder` | campo | `_log` | private | |
| `LootingBots/Components/LootFinder.cs:21` | `LootFinder` | campo | `_scanTimer` | private | |
| `LootingBots/Components/LootFinder.cs:22` | `LootFinder` | campo | `_lockUntilNextScan` | private | |
| `LootingBots/Components/LootFinder.cs:24` | `LootFinder` | campo | `MaxEmptyAttempts` | private const | |
| `LootingBots/Components/LootFinder.cs:25` | `LootFinder` | campo | `EmptyAttemptsCooldown` | private const | |
| `LootingBots/Components/LootFinder.cs:26` | `LootFinder` | campo | `_emptyAttempts` | private | |
| `LootingBots/Components/LootFinder.cs:31` | `LootFinder` | campo | `_containerLootingEnabled` | private | |
| `LootingBots/Components/LootFinder.cs:32` | `LootFinder` | campo | `_needsContainerSight` | private | |
| `LootingBots/Components/LootFinder.cs:33` | `LootFinder` | campo | `_itemLootingEnabled` | private | |
| `LootingBots/Components/LootFinder.cs:34` | `LootFinder` | campo | `_needsItemSight` | private | |
| `LootingBots/Components/LootFinder.cs:35` | `LootFinder` | campo | `_corpseLootingEnabled` | private | |
| `LootingBots/Components/LootFinder.cs:36` | `LootFinder` | campo | `_needsCorpseSight` | private | |
| `LootingBots/Components/LootFinder.cs:66` | `LootFinder` | propriedade | `IsScanRunning` | public | |
| `LootingBots/Components/LootFinder.cs:67` | `LootFinder` | campo | `_lootFinderCts` | private | |
| `LootingBots/Components/LootFinder.cs:69` | `LootFinder` | campo | `_priorityLootableContainers` | private readonly | |
| `LootingBots/Components/LootFinder.cs:70` | `LootFinder` | campo | `_priorityCorpses` | private readonly | |
| `LootingBots/Components/LootFinder.cs:72` | `LootFinder` | método | `Init` | public | |
| `LootingBots/Components/LootFinder.cs:97` | `LootFinder` | método | `ResetScanTimer` | public | |
| `LootingBots/Components/LootFinder.cs:106` | `LootFinder` | método | `BeginSearch` | public | |
| `LootingBots/Components/LootFinder.cs:120` | `LootFinder` | método | `ForceScan` | public | |
| `LootingBots/Components/LootFinder.cs:127` | `LootFinder` | método | `OverrideNextScanTime` | public | |
| `LootingBots/Components/LootFinder.cs:133` | `LootFinder` | método | `SetLockUntilNextScan` | public | |
| `LootingBots/Components/LootFinder.cs:138` | `LootFinder` | método | `StopFindingLoot` | public | |
| `LootingBots/Components/LootFinder.cs:150` | `LootFinder` | método | `OnDestroy` | public | |
| `LootingBots/Components/LootFinder.cs:165` | `LootFinder` | método | `FindLootAsync` | private async | |
| `LootingBots/Components/LootFinder.cs:217` | `LootFinder` | campo | `maxRangeCalculations` | const | |
| `LootingBots/Components/LootFinder.cs:382` | `LootFinder` | método | `FindPrioritizedLoot` | public | |
| `LootingBots/Components/LootFinder.cs:503` | `LootFinder` | método | `IsLootInRange` | private | |
| `LootingBots/Components/LootFinder.cs:524` | `LootFinder` | método | `IsLootInSight` | private | |
| `LootingBots/Components/LootFinder.cs:552` | `LootFinder` | método | `GetDestination` | private static | |
| `LootingBots/Components/LootFinder.cs:580` | `LootFinder` | método | `OnAirdropLanded` | private | |
| `LootingBots/Components/LootFinder.cs:590` | `LootFinder` | método | `OnKilledEnemyPlayer` | private | |
| `LootingBots/Components/LootFinder.cs:606` | `LootFinder` | método | `ExceptionHandler` | private | |
| `LootingBots/Components/LootFinder.cs:633` | `PathExtensions` | método | `CalculatePathLengthWithMaxRange` | public static | |
| `LootingBots/Components/LootingBrain.cs:12` | `LootingBrain` | campo | `BotOwner` | public | |
| `LootingBots/Components/LootingBrain.cs:15` | `LootingBrain` | campo | `InventoryController` | public | |
| `LootingBots/Components/LootingBrain.cs:18` | `LootingBrain` | campo | `ActiveLoot` | public | |
| `LootingBots/Components/LootingBrain.cs:21` | `LootingBrain` | campo | `ActiveLootType` | public | |
| `LootingBots/Components/LootingBrain.cs:24` | `LootingBrain` | campo | `Destination` | public | |
| `LootingBots/Components/LootingBrain.cs:27` | `LootingBrain` | campo | `LootObjectPosition` | public | |
| `LootingBots/Components/LootingBrain.cs:30` | `LootingBrain` | campo | `IgnoredLootIds` | public | |
| `LootingBots/Components/LootingBrain.cs:33` | `LootingBrain` | campo | `NonNavigableLootIds` | public | |
| `LootingBots/Components/LootingBrain.cs:35` | `LootingBrain` | campo | `IsPlayerScav` | public | |
| `LootingBots/Components/LootingBrain.cs:37` | `LootingBrain` | campo | `LockUntilNextScan` | public | |
| `LootingBots/Components/LootingBrain.cs:40` | `LootingBrain` | campo | `ForceBrainEnabled` | public | |
| `LootingBots/Components/LootingBrain.cs:79` | `LootingBrain` | propriedade | `LootTaskRunning` | public | |
| `LootingBots/Components/LootingBrain.cs:80` | `LootingBrain` | campo | `DistanceToLoot` | public | |
| `LootingBots/Components/LootingBrain.cs:83` | `LootingBrain` | campo | `LootingStartDelay` | public const | |
| `LootingBots/Components/LootingBrain.cs:86` | `LootingBrain` | campo | `PeformanceTimerInterval` | const | |
| `LootingBots/Components/LootingBrain.cs:116` | `LootingBrain` | campo | `_isDisabledForPerformance` | private | |
| `LootingBots/Components/LootingBrain.cs:117` | `LootingBrain` | campo | `_performanceTimer` | private | |
| `LootingBots/Components/LootingBrain.cs:118` | `LootingBrain` | campo | `_log` | private | |
| `LootingBots/Components/LootingBrain.cs:119` | `LootingBrain` | campo | `_lootingCts` | private | |
| `LootingBots/Components/LootingBrain.cs:121` | `LootingBrain` | método | `Init` | public | |
| `LootingBots/Components/LootingBrain.cs:135` | `LootingBrain` | método | `Start` | public | |
| `LootingBots/Components/LootingBrain.cs:166` | `LootingBrain` | método | `Update` | public | |
| `LootingBots/Components/LootingBrain.cs:253` | `LootingBrain` | método | `StartLooting` | public | |
| `LootingBots/Components/LootingBrain.cs:279` | `LootingBrain` | método | `StopLooting` | public | |
| `LootingBots/Components/LootingBrain.cs:291` | `LootingBrain` | método | `OnDestroy` | public | |
| `LootingBots/Components/LootingBrain.cs:296` | `LootingBrain` | campo | `_lootTimer` | private readonly | |
| `LootingBots/Components/LootingBrain.cs:297` | `LootingBrain` | campo | `_itemsToLoot` | private readonly | |
| `LootingBots/Components/LootingBrain.cs:302` | `LootingBrain` | método | `LootCorpseAsync` | private async | |
| `LootingBots/Components/LootingBrain.cs:343` | `LootingBrain` | método | `LootContainerAsync` | private async | |
| `LootingBots/Components/LootingBrain.cs:393` | `LootingBrain` | método | `LootItemAsync` | public async | |
| `LootingBots/Components/LootingBrain.cs:427` | `LootingBrain` | método | `OnLootTaskEnd` | public | |
| `LootingBots/Components/LootingBrain.cs:442` | `LootingBrain` | método | `UpdateGridStats` | public | |
| `LootingBots/Components/LootingBrain.cs:452` | `LootingBrain` | método | `IsLootIgnored` | public | |
| `LootingBots/Components/LootingBrain.cs:461` | `LootingBrain` | método | `IsValuableEnough` | public | |
| `LootingBots/Components/LootingBrain.cs:473` | `LootingBrain` | método | `HandleNonNavigableLoot` | public | |
| `LootingBots/Components/LootingBrain.cs:488` | `LootingBrain` | método | `IgnoreLoot` | public | |
| `LootingBots/Components/LootingBrain.cs:496` | `LootingBrain` | método | `Cleanup` | public | |
| `LootingBots/Components/LootingBrain.cs:510` | `LootingBrain` | método | `CleanupLoot` | public | |
| `LootingBots/Components/LootingBrain.cs:529` | `LootingBrain` | método | `SetLoot` | public | |
| `LootingBots/Components/LootingBrain.cs:544` | `LootingBrain` | método | `ExceptionHandler` | private | |
| `LootingBots/Components/LootingInventoryController.cs:15` | `GearValue` | campo | `Primary` | public readonly | |
| `LootingBots/Components/LootingInventoryController.cs:16` | `GearValue` | campo | `Secondary` | public readonly | |
| `LootingBots/Components/LootingInventoryController.cs:17` | `GearValue` | campo | `Holster` | public readonly | |
| `LootingBots/Components/LootingInventoryController.cs:22` | `ValuePair` | campo | `Id` | public | |
| `LootingBots/Components/LootingInventoryController.cs:23` | `ValuePair` | campo | `Value` | public | |
| `LootingBots/Components/LootingInventoryController.cs:25` | `ValuePair` | método | `UpdatePair` | public | |
| `LootingBots/Components/LootingInventoryController.cs:31` | `ValuePair` | método | `UpdatePair` | public | |
| `LootingBots/Components/LootingInventoryController.cs:40` | `BotStats` | campo | `WeaponValues` | public readonly | |
| `LootingBots/Components/LootingInventoryController.cs:42` | `BotStats` | campo | `NetWorth` | public | |
| `LootingBots/Components/LootingInventoryController.cs:43` | `BotStats` | campo | `InitialNetWorth` | public | |
| `LootingBots/Components/LootingInventoryController.cs:44` | `BotStats` | campo | `AvailableGridSpaces` | public | |
| `LootingBots/Components/LootingInventoryController.cs:45` | `BotStats` | campo | `TotalGridSpaces` | public | |
| `LootingBots/Components/LootingInventoryController.cs:47` | `BotStats` | propriedade | `Looted` | public | |
| `LootingBots/Components/LootingInventoryController.cs:49` | `BotStats` | método | `AddNetValue` | public | |
| `LootingBots/Components/LootingInventoryController.cs:54` | `BotStats` | método | `SubtractNetValue` | public | |
| `LootingBots/Components/LootingInventoryController.cs:59` | `BotStats` | método | `ApplyNetValueDelta` | public | |
| `LootingBots/Components/LootingInventoryController.cs:64` | `BotStats` | método | `StatsDebugPanel` | public | |
| `LootingBots/Components/LootingInventoryController.cs:82` | `LootingInventoryController` | campo | `_log` | private readonly | |
| `LootingBots/Components/LootingInventoryController.cs:83` | `LootingInventoryController` | campo | `_transactionController` | private readonly | |
| `LootingBots/Components/LootingInventoryController.cs:84` | `LootingInventoryController` | campo | `_botOwner` | private readonly | |
| `LootingBots/Components/LootingInventoryController.cs:85` | `LootingInventoryController` | campo | `_botInventoryController` | private readonly | |
| `LootingBots/Components/LootingInventoryController.cs:86` | `LootingInventoryController` | campo | `_lootingBrain` | private readonly | |
| `LootingBots/Components/LootingInventoryController.cs:87` | `LootingInventoryController` | campo | `_itemAppraiser` | private readonly | |
| `LootingBots/Components/LootingInventoryController.cs:89` | `LootingInventoryController` | campo | `Stats` | public readonly | |
| `LootingBots/Components/LootingInventoryController.cs:135` | `LootingInventoryController` | campo | `CurrentItemPrice` | public | |
| `LootingBots/Components/LootingInventoryController.cs:137` | `LootingInventoryController` | campo | `ShouldSort` | public | |
| `LootingBots/Components/LootingInventoryController.cs:139` | `LootingInventoryController` | construtor | `LootingInventoryController` |  | |
| `LootingBots/Components/LootingInventoryController.cs:166` | `LootingInventoryController` | método | `CalculateGearValue` | public | |
| `LootingBots/Components/LootingInventoryController.cs:226` | `LootingInventoryController` | método | `CalculateInitialNetWorth` | public | |
| `LootingBots/Components/LootingInventoryController.cs:255` | `LootingInventoryController` | método | `UpdateGridStats` | public | |
| `LootingBots/Components/LootingInventoryController.cs:310` | `LootingInventoryController` | método | `TryAddItemsToBotAsync` | public async | |
| `LootingBots/Components/LootingInventoryController.cs:492` | `LootingInventoryController` | método | `SimulateExamineTimeAsync` | public | |
| `LootingBots/Components/LootingInventoryController.cs:503` | `LootingInventoryController` | método | `UpdateActiveWeapon` | public | |
| `LootingBots/Components/LootingInventoryController.cs:528` | `LootingInventoryController` | método | `RefillAndReload` | private | |
| `LootingBots/Components/LootingInventoryController.cs:541` | `LootingInventoryController` | método | `GetEquipAction` | public | |
| `LootingBots/Components/LootingInventoryController.cs:622` | `LootingInventoryController` | método | `IsUsableMag` | public | |
| `LootingBots/Components/LootingInventoryController.cs:627` | `LootingInventoryController` | método | `IsUsableAmmo` | public | |
| `LootingBots/Components/LootingInventoryController.cs:632` | `LootingInventoryController` | campo | `_weaponSlots` | private static readonly | |
| `LootingBots/Components/LootingInventoryController.cs:639` | `LootingInventoryController` | método | `HasAcceptableMagazineSlot` | private static | |
| `LootingBots/Components/LootingInventoryController.cs:659` | `LootingInventoryController` | método | `HasAcceptableAmmoSlot` | private static | |
| `LootingBots/Components/LootingInventoryController.cs:681` | `LootingInventoryController` | campo | `_throwUselessMagsScratch` | private readonly | |
| `LootingBots/Components/LootingInventoryController.cs:687` | `LootingInventoryController` | método | `ThrowUselessMagsAsync` | public async | |
| `LootingBots/Components/LootingInventoryController.cs:760` | `LootingInventoryController` | método | `GetWeaponEquipAction` | public | |
| `LootingBots/Components/LootingInventoryController.cs:896` | `LootingInventoryController` | método | `ShouldSwapGear` | public | |
| `LootingBots/Components/LootingInventoryController.cs:970` | `LootingInventoryController` | método | `IsBetterArmorThanEquipped` | public | |
| `LootingBots/Components/LootingInventoryController.cs:979` | `LootingInventoryController` | método | `LootIsMoreValuable` | private | |
| `LootingBots/Components/LootingInventoryController.cs:988` | `LootingInventoryController` | método | `GetArmorDifference` | public static | |
| `LootingBots/Components/LootingInventoryController.cs:1043` | `LootingInventoryController` | método | `LootNestedItemsAsync` | public async | |
| `LootingBots/Components/LootingInventoryController.cs:1096` | `LootingInventoryController` | método | `ThrowUndervaluedItemsAsync` | public async | |
| `LootingBots/Components/LootingInventoryController.cs:1180` | `LootingInventoryController` | método | `StripWeaponAsync` | public async | |
| `LootingBots/Components/LootingInventoryController.cs:1234` | `LootingInventoryController` | método | `IsValuableEnough` | public | |
| `LootingBots/Components/LootingInventoryController.cs:1251` | `LootingInventoryController` | método | `AllowedToEquip` | public | |
| `LootingBots/Components/LootingInventoryController.cs:1268` | `LootingInventoryController` | método | `AllowedToPickup` | public | |
| `LootingBots/Components/LootingInventoryController.cs:1292` | `LootingInventoryController` | método | `GetSwapAction` | public | |
| `LootingBots/Components/LootingInventoryController.cs:1310` | `LootingInventoryController` | método | `OnWeaponTaken` | private | |
| `LootingBots/Components/LootingTransactionController.cs:11` | `LootingTransactionController` | campo | `NetworkTransactionTimeout` | private const | |
| `LootingBots/Components/LootingTransactionController.cs:19` | `LootingTransactionController` | método | `AddExtraAmmo` | public | |
| `LootingBots/Components/LootingTransactionController.cs:104` | `LootingTransactionController` | método | `TryEquipItemAsync` | public | |
| `LootingBots/Components/LootingTransactionController.cs:131` | `LootingTransactionController` | método | `TryPickupItemAsync` | public | |
| `LootingBots/Components/LootingTransactionController.cs:176` | `LootingTransactionController` | método | `MoveItemAsync` | public async | |
| `LootingBots/Components/LootingTransactionController.cs:234` | `LootingTransactionController` | método | `SwapItemsAsync` | public async | |
| `LootingBots/Components/LootingTransactionController.cs:278` | `LootingTransactionController` | método | `MergeItemAsync` | public async | |
| `LootingBots/Components/LootingTransactionController.cs:333` | `LootingTransactionController` | método | `ThrowItemAsync` | public async | |
| `LootingBots/Components/LootingTransactionController.cs:372` | `LootingTransactionController` | método | `TryRunNetworkTransactionWithTimeoutAsync` | public async | |
| `LootingBots/Components/LootingTransactionController.cs:404` | `LootingTransactionController` | método | `SimulatePlayerDelayAsync` | public static | |
| `LootingBots/Logic/FindLootLogic.cs:10` | `FindLootLogic` | campo | `_lootingBrain` | private readonly | |
| `LootingBots/Logic/FindLootLogic.cs:11` | `FindLootLogic` | campo | `_lootFinder` | private readonly | |
| `LootingBots/Logic/FindLootLogic.cs:12` | `FindLootLogic` | campo | `_log` | private readonly | |
| `LootingBots/Logic/FindLootLogic.cs:14` | `FindLootLogic` | método | `Update` | public override | |
| `LootingBots/Logic/FindLootLogic.cs:37` | `FindLootLogic` | método | `Stop` | public override | |
| `LootingBots/Logic/LootingLogic.cs:12` | `LootingLogic` | campo | `_lootingBrain` | private readonly | |
| `LootingBots/Logic/LootingLogic.cs:13` | `LootingLogic` | campo | `_log` | private readonly | |
| `LootingBots/Logic/LootingLogic.cs:14` | `LootingLogic` | campo | `_closeEnoughTimer` | private | |
| `LootingBots/Logic/LootingLogic.cs:15` | `LootingLogic` | campo | `_moveTimer` | private | |
| `LootingBots/Logic/LootingLogic.cs:16` | `LootingLogic` | campo | `_stuckCount` | private | |
| `LootingBots/Logic/LootingLogic.cs:17` | `LootingLogic` | campo | `_navigationAttempts` | private | |
| `LootingBots/Logic/LootingLogic.cs:18` | `LootingLogic` | campo | `_destination` | private | |
| `LootingBots/Logic/LootingLogic.cs:26` | `LootingLogic` | método | `Update` | public override | |
| `LootingBots/Logic/LootingLogic.cs:35` | `LootingLogic` | método | `Stop` | public override | |
| `LootingBots/Logic/LootingLogic.cs:45` | `LootingLogic` | método | `TryLoot` | private | |
| `LootingBots/Logic/LootingLogic.cs:111` | `LootingLogic` | método | `HasLOS` | public | |
| `LootingBots/Logic/LootingLogic.cs:134` | `LootingLogic` | método | `TryMoveToLoot` | public | |
| `LootingBots/Logic/LootingLogic.cs:208` | `LootingLogic` | método | `IsCloseEnough` | private | |
| `LootingBots/Logic/LootingLogic.cs:244` | `LootingLogic` | método | `IsBotStuck` | private | |
| `LootingBots/Logic/PeacefulLogic.cs:13` | `PeacefulLogic` | campo | `_baseLogic` | private readonly | |
| `LootingBots/Logic/PeacefulLogic.cs:15` | `PeacefulLogic` | método | `Update` | public override | |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:10` | `CleanCacheOnRaidEndPatch` | método | `GetTargetMethod` | protected override | |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:16` | `CleanCacheOnRaidEndPatch` | método | `PatchPrefix` | private static | |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:10` | `EnableWeaponSwitchingPatch` | método | `GetTargetMethod` | protected override | |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:16` | `EnableWeaponSwitchingPatch` | método | `PatchPostfix` | private static | |
| `LootingBots/Patches/InvokeOnKillPatch.cs:12` | `InvokeOnKillPatch` | método | `GetTargetMethod` | protected override | |
| `LootingBots/Patches/InvokeOnKillPatch.cs:18` | `InvokeOnKillPatch` | método | `Postfix` | protected static | |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:11` | `LootDataHaveActionsPatch` | método | `GetTargetMethod` | protected override | |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:20` | `LootDataHaveActionsPatch` | método | `Transpile` | public static | |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:10` | `LootDataSetTargetLootClusterPatch` | método | `GetTargetMethod` | protected override | |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:16` | `LootDataSetTargetLootClusterPatch` | método | `Transpile` | public static | |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:9` | `OnAirdropLandedPatch` | campo | `OnAirdropLanded` | public static | |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:12` | `OnAirdropLandedPatch` | método | `GetTargetMethod` | protected override | |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:18` | `OnAirdropLandedPatch` | método | `Postfix` | public static | |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:11` | `RemoveLootingBrainPatch` | método | `GetTargetMethod` | protected override | |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:17` | `RemoveLootingBrainPatch` | método | `PatchPrefix` | private static | |
| `LootingBots/Utilities/ActiveBotCache.cs:10` | `ActiveBotCache` | campo | `ActiveBots` | public static readonly | |
| `LootingBots/Utilities/ActiveBotCache.cs:27` | `ActiveBotCache` | método | `Reset` | public static | |
| `LootingBots/Utilities/ActiveBotCache.cs:32` | `ActiveBotCache` | método | `Add` | public static | |
| `LootingBots/Utilities/ActiveBotCache.cs:42` | `ActiveBotCache` | método | `Has` | public static | |
| `LootingBots/Utilities/ActiveBotCache.cs:47` | `ActiveBotCache` | método | `Remove` | public static | |
| `LootingBots/Utilities/ActiveBotCache.cs:57` | `ActiveBotCache` | método | `GetSize` | public static | |
| `LootingBots/Utilities/BotTypes.cs:24` | `BotTypeUtils` | método | `HasScav` | public static | |
| `LootingBots/Utilities/BotTypes.cs:29` | `BotTypeUtils` | método | `HasPmc` | public static | |
| `LootingBots/Utilities/BotTypes.cs:34` | `BotTypeUtils` | método | `HasPlayerScav` | public static | |
| `LootingBots/Utilities/BotTypes.cs:39` | `BotTypeUtils` | método | `HasRaider` | public static | |
| `LootingBots/Utilities/BotTypes.cs:44` | `BotTypeUtils` | método | `HasCultist` | public static | |
| `LootingBots/Utilities/BotTypes.cs:49` | `BotTypeUtils` | método | `HasBoss` | public static | |
| `LootingBots/Utilities/BotTypes.cs:54` | `BotTypeUtils` | método | `HasFollower` | public static | |
| `LootingBots/Utilities/BotTypes.cs:59` | `BotTypeUtils` | método | `HasBloodhound` | public static | |
| `LootingBots/Utilities/BotTypes.cs:64` | `BotTypeUtils` | método | `IsBotEnabled` | public static | |
| `LootingBots/Utilities/BotTypes.cs:74` | `BotTypeUtils` | método | `IsBotEnabled` | public static | |
| `LootingBots/Utilities/BotTypes.cs:136` | `BotTypeUtils` | método | `IsPMC` | public static | |
| `LootingBots/Utilities/BotTypes.cs:141` | `BotTypeUtils` | método | `IsScav` | public static | |
| `LootingBots/Utilities/BotTypes.cs:146` | `BotTypeUtils` | método | `IsBoss` | public static | |
| `LootingBots/Utilities/BotTypes.cs:169` | `BotTypeUtils` | método | `WillBeAPlayerScav` | public static | |
| `LootingBots/Utilities/ColliderDistanceComparer.cs:7` | `ColliderDistanceComparer` | método | `Compare` | public | |
| `LootingBots/Utilities/EquipmentTypes.cs:58` | `EquipmentTypeUtils` | método | `HasBackpack` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:63` | `EquipmentTypeUtils` | método | `HasTacticalRig` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:68` | `EquipmentTypeUtils` | método | `HasArmoredRig` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:73` | `EquipmentTypeUtils` | método | `HasChestArmor` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:78` | `EquipmentTypeUtils` | método | `HasGrenade` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:83` | `EquipmentTypeUtils` | método | `HasWeapon` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:88` | `EquipmentTypeUtils` | método | `HasHelmet` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:93` | `EquipmentTypeUtils` | método | `HasArmorPlate` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:98` | `EquipmentTypeUtils` | método | `HasDogtag` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:103` | `EquipmentTypeUtils` | método | `HasEarpiece` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:108` | `EquipmentTypeUtils` | método | `HasFaceCover` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:113` | `EquipmentTypeUtils` | método | `HasEyewear` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:118` | `EquipmentTypeUtils` | método | `HasArmband` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:126` | `EquipmentTypeUtils` | método | `IsItemEligible` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:198` | `EquipmentTypeUtils` | método | `IsTacticalRig` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:203` | `EquipmentTypeUtils` | método | `IsArmoredRig` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:220` | `EquipmentTypeUtils` | método | `IsBackpack` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:225` | `EquipmentTypeUtils` | método | `IsHelmet` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:230` | `EquipmentTypeUtils` | método | `IsChestArmor` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:235` | `EquipmentTypeUtils` | método | `IsFaceCover` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:240` | `EquipmentTypeUtils` | método | `IsEyewear` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:245` | `EquipmentTypeUtils` | método | `IsArmorPlate` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:250` | `EquipmentTypeUtils` | método | `IsDogtag` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:255` | `EquipmentTypeUtils` | método | `IsEarpiece` | public static | |
| `LootingBots/Utilities/EquipmentTypes.cs:260` | `EquipmentTypeUtils` | método | `IsArmband` | public static | |
| `LootingBots/Utilities/GameObjectHelper.cs:11` | `GameObjectHelper` | método | `DrawSphere` | public static | |
| `LootingBots/Utilities/ListActionPool.cs:8` | `ListActionPool` | campo | `_pool` | private static readonly | |
| `LootingBots/Utilities/ListActionPool.cs:10` | `ListActionPool` | método | `Create` | public static | |
| `LootingBots/Utilities/ListActionPool.cs:18` | `ListActionPool` | método | `Rent` | public static | |
| `LootingBots/Utilities/ListActionPool.cs:26` | `ListActionPool` | método | `Return` | public static | |
| `LootingBots/Utilities/ListActionPool.cs:35` | `ListActionPool` | método | `Reset` | public static | |
| `LootingBots/Utilities/ListActionPool.cs:43` | `ListActionPool` | método | `OnRelease` | private static | |
| `LootingBots/Utilities/ListActionPool.cs:52` | `ListActionPool` | método | `LogOnDestroyInstance` | public static | |
| `LootingBots/Utilities/Log.cs:41` | `BotLog` | campo | `_log` | private readonly | |
| `LootingBots/Utilities/Log.cs:42` | `BotLog` | campo | `_botOwner` | private readonly | |
| `LootingBots/Utilities/Log.cs:43` | `BotLog` | campo | `_botString` | private readonly | |
| `LootingBots/Utilities/Log.cs:72` | `BotLog` | construtor | `BotLog` |  | |
| `LootingBots/Utilities/Log.cs:79` | `BotLog` | método | `LogDebug` | public | |
| `LootingBots/Utilities/Log.cs:87` | `BotLog` | método | `LogInfo` | public | |
| `LootingBots/Utilities/Log.cs:95` | `BotLog` | método | `LogWarning` | public | |
| `LootingBots/Utilities/Log.cs:103` | `BotLog` | método | `LogError` | public | |
| `LootingBots/Utilities/Log.cs:111` | `BotLog` | método | `FormatMessage` | private | |
| `LootingBots/Utilities/Log.cs:136` | `Log` | método | `LogDebug` | public | |
| `LootingBots/Utilities/Log.cs:141` | `Log` | método | `LogInfo` | public | |
| `LootingBots/Utilities/Log.cs:146` | `Log` | método | `LogWarning` | public | |
| `LootingBots/Utilities/Log.cs:151` | `Log` | método | `LogError` | public | |
| `LootingBots/Utilities/Log.cs:159` | `LogUtils` | método | `HasError` | public static | |
| `LootingBots/Utilities/Log.cs:164` | `LogUtils` | método | `HasWarning` | public static | |
| `LootingBots/Utilities/Log.cs:169` | `LogUtils` | método | `HasInfo` | public static | |
| `LootingBots/Utilities/Log.cs:174` | `LogUtils` | método | `HasDebug` | public static | |
| `LootingBots/Utilities/Log.cs:179` | `LogUtils` | método | `Name` | public static | |
| `LootingBots/Utilities/LootCache.cs:13` | `ActiveLootCache` | propriedade | `ActivePlayers` | public static | |
| `LootingBots/Utilities/LootCache.cs:15` | `ActiveLootCache` | propriedade | `ActiveLoot` | public static | |
| `LootingBots/Utilities/LootCache.cs:17` | `ActiveLootCache` | método | `Init` | public static | |
| `LootingBots/Utilities/LootCache.cs:40` | `ActiveLootCache` | método | `Reset` | public static | |
| `LootingBots/Utilities/LootCache.cs:46` | `ActiveLootCache` | método | `CacheActiveLootId` | public static | |
| `LootingBots/Utilities/LootCache.cs:51` | `ActiveLootCache` | método | `IsLootInUse` | public static | |
| `LootingBots/Utilities/LootCache.cs:56` | `ActiveLootCache` | campo | `_keysToRemoveScratch` | private static readonly | |
| `LootingBots/Utilities/LootCache.cs:58` | `ActiveLootCache` | método | `Cleanup` | public static | |
| `LootingBots/Utilities/LootUtils.cs:11` | `LootUtils` | campo | `RESERVED_SLOT_COUNT` | public const | |
| `LootingBots/Utilities/LootUtils.cs:12` | `LootUtils` | campo | `LowPolyMask` | public static readonly | |
| `LootingBots/Utilities/LootUtils.cs:13` | `LootUtils` | campo | `LootMask` | public static readonly | |
| `LootingBots/Utilities/LootUtils.cs:14` | `LootUtils` | campo | `_playerCorpseField` | public static readonly | |
| `LootingBots/Utilities/LootUtils.cs:16` | `LootUtils` | campo | `WeaponSlots` | private static readonly | |
| `LootingBots/Utilities/LootUtils.cs:23` | `LootUtils` | campo | `StorageSlots` | private static readonly | |
| `LootingBots/Utilities/LootUtils.cs:31` | `LootUtils` | campo | `OtherSlots` | private static readonly | |
| `LootingBots/Utilities/LootUtils.cs:45` | `LootUtils` | método | `GetContainerSize` | public static | |
| `LootingBots/Utilities/LootUtils.cs:63` | `LootUtils` | método | `IsSingleUseKey` | public static | |
| `LootingBots/Utilities/LootUtils.cs:73` | `LootUtils` | método | `InteractContainer` | public static | |
| `LootingBots/Utilities/LootUtils.cs:104` | `LootUtils` | método | `GetAvailableGridSlots` | public static | |
| `LootingBots/Utilities/LootUtils.cs:130` | `LootUtils` | método | `GetSizeOfContainedItems` | public static | |
| `LootingBots/Utilities/LootUtils.cs:147` | `LootUtils` | método | `GetItemSize` | public static | |
| `LootingBots/Utilities/LootUtils.cs:157` | `LootUtils` | método | `FindItemToMerge` | public static | |
| `LootingBots/Utilities/LootUtils.cs:200` | `LootUtils` | método | `GetPriorityItems` | public static | |
| `LootingBots/Utilities/LootUtils.cs:224` | `LootUtils` | método | `GetItemInSlotsNonAlloc` | private static | |
| `LootingBots/Utilities/LootUtils.cs:261` | `LootUtils` | método | `GetRootItem` | public static | |
| `LootingBots/Utilities/LootUtils.cs:274` | `LootUtils` | método | `GetRootItemId` | public static | |
| `LootingBots/Utilities/LootUtils.cs:287` | `LootUtils` | método | `GetLootName` | public static | |
| `LootingBots/Utilities/LootUtils.cs:303` | `LootUtils` | método | `HasBlockingItem` | public static | |
| `LootingBots/Utilities/NonLinqUtils.cs:7` | `NonLinqUtils` | método | `IsChangingWeaponNonLinq` | public static | |
| `LootingBots/Utilities/NonLinqUtils.cs:20` | `NonLinqUtils` | método | `HasAnyHandsActionNonLinq` | public static | |
| `LootingBots/Utilities/ScanScheduler.cs:5` | `ScanScheduler` | campo | `_tickets` | private static readonly | |
| `LootingBots/Utilities/ScanScheduler.cs:6` | `ScanScheduler` | campo | `_init` | private static | |
| `LootingBots/Utilities/ScanScheduler.cs:7` | `ScanScheduler` | campo | `_capacity` | private static | |
| `LootingBots/Utilities/ScanScheduler.cs:9` | `ScanScheduler` | método | `Init` | public static | |
| `LootingBots/Utilities/ScanScheduler.cs:27` | `ScanScheduler` | método | `Reset` | public static | |
| `LootingBots/Utilities/ScanScheduler.cs:33` | `ScanScheduler` | método | `CanStartScan` | public static | |
| `LootingBots/Utilities/ScanScheduler.cs:45` | `ScanScheduler` | método | `Return` | public static | |
| `LootingBotsServerMod/ModMetadata.cs:9` | `ModMetadata` | propriedade | `ModGuid` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:10` | `ModMetadata` | propriedade | `Name` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:11` | `ModMetadata` | propriedade | `Author` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:12` | `ModMetadata` | propriedade | `Contributors` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:13` | `ModMetadata` | propriedade | `Version` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:14` | `ModMetadata` | propriedade | `SptVersion` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:15` | `ModMetadata` | propriedade | `Incompatibilities` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:16` | `ModMetadata` | propriedade | `ModDependencies` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:17` | `ModMetadata` | propriedade | `Url` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:18` | `ModMetadata` | propriedade | `IsBundleMod` | public override | |
| `LootingBotsServerMod/ModMetadata.cs:19` | `ModMetadata` | propriedade | `License` | public override | |
| `LootingBotsServerMod/PostDBLoad.cs:14` | `None` | método | `PostDBLoad` | public | |
| `LootingBotsServerMod/PostDBLoad.cs:22` | `None` | campo | `_config` | private readonly | |
| `LootingBotsServerMod/PostDBLoad.cs:26` | `None` | campo | `_pmcConfig` | private readonly | |
| `LootingBotsServerMod/PostDBLoad.cs:27` | `None` | campo | `_botConfig` | private readonly | |
| `LootingBotsServerMod/PostDBLoad.cs:29` | `None` | método | `OnLoad` | public | |
| `LootingBotsServerMod/PostDBLoad.cs:81` | `None` | método | `EmptyInventory` | protected | |
| `LootingBotsServerMod/PostDBLoad.cs:96` | `None` | método | `ClearWeights` | protected | |
| `LootingBotsServerMod/Models/ConfigModel.cs:5` | `ConfigModel` | propriedade | `PmcSpawnWithLoot` | public | |
| `LootingBotsServerMod/Models/ConfigModel.cs:6` | `ConfigModel` | propriedade | `ScavSpawnWithLoot` | public | |
