# Inventário — LootingBots 1.7.0 — L01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **20** · Linhas: **1900**
- Tipos: **23**
- Ocorrências de patch (atributos + alvos): **19**
- Chamadas BigBrain: **7** · Entradas de configuração (`.Bind`): **34**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `LootingBots/LootingBots.cs` | 547 | LootingBot| L01 | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs` | 103 | ConfigurationManagerAttribute| L01 | L01 §doc |
| `LootingBots/External.cs` | 144 | Externa| L01 | L01 §doc |
| `LootingBots/LootingBotsInterop.cs` | 158 | LootingBotsIntero| L01 | L01 §doc |
| `LootingBots/LootingBotsExtensions.cs` | 47 | LootingBotsExtension| L01 | L01 §doc |
| `LootingBots/LootingLayer.cs` | 122 | LootingLaye| L01 | L01 §doc |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs` | 27 | CleanCacheOnRaidEndPatc| L01 | L01 §doc |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs` | 32 | EnableWeaponSwitchingPatc| L01 | L01 §doc |
| `LootingBots/Patches/InvokeOnKillPatch.cs` | 37 | InvokeOnKillPatc| L01 | L01 §doc |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs` | 24 | LootDataHaveActionsPatc| L01 | L01 §doc |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs` | 20 | LootDataSetTargetLootClusterPatc| L01 | L01 §doc |
| `LootingBots/Patches/OnAirdropLandedPatch.cs` | 27 | OnAirdropLandedPatc| L01 | L01 §doc |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs` | 37 | RemoveLootingBrainPatc| L01 | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs` | 61 | ActiveBotCach| L01 | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs` | 180 | BotType, BotTypeUtil| L01 | L01 §doc |
| `LootingBots/Utilities/GameObjectHelper.cs` | 21 | GameObjectHelpe| L01 | L01 §doc |
| `LootingBots/Utilities/Log.cs` | 183 | LogLevel, BotLog, Log, LogUtil| L01 | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs` | 20 | ModMetadat| L01 | L01 §doc |
| `LootingBotsServerMod/Models/ConfigModel.cs` | 7 | ConfigMode| L01 | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs` | 103 | | L01 | L01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `LootingBots/LootingBots.cs:14` | class | `LootingBots` | public | BaseUnityPlugin | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | L01 §doc |
| `LootingBots/External.cs:9` | class | `External` | public static |  | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:9` | class | `LootingBotsInterop` | internal static |  | L01 §doc |
| `LootingBots/LootingBotsExtensions.cs:6` | class | `LootingBotsExtensions` | public static |  | L01 §doc |
| `LootingBots/LootingLayer.cs:11` | class | `LootingLayer` | internal | CustomLayer | L01 §doc |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:8` | class | `CleanCacheOnRaidEndPatch` | public | ModulePatch | L01 §doc |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:8` | class | `EnableWeaponSwitchingPatch` | public | ModulePatch | L01 §doc |
| `LootingBots/Patches/InvokeOnKillPatch.cs:10` | class | `InvokeOnKillPatch` | public | ModulePatch | L01 §doc |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:9` | class | `LootDataHaveActionsPatch` | public | ModulePatch | L01 §doc |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:8` | class | `LootDataSetTargetLootClusterPatch` | public | ModulePatch | L01 §doc |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:7` | class | `OnAirdropLandedPatch` | public | ModulePatch | L01 §doc |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:9` | class | `RemoveLootingBrainPatch` | public | ModulePatch | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs:8` | class | `ActiveBotCache` | public static |  | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:7` | enum | `BotType` | public |  | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:22` | class | `BotTypeUtils` | public static |  | L01 §doc |
| `LootingBots/Utilities/GameObjectHelper.cs:9` | class | `GameObjectHelper` | public static |  | L01 §doc |
| `LootingBots/Utilities/Log.cs:6` | enum | `LogLevel` | public |  | L01 §doc |
| `LootingBots/Utilities/Log.cs:39` | class | `BotLog` | public |  | L01 §doc |
| `LootingBots/Utilities/Log.cs:117` | class | `Log` | public |  | L01 §doc |
| `LootingBots/Utilities/Log.cs:157` | class | `LogUtils` | public static |  | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:7` | record | `ModMetadata` | public | AbstractModMetadata | L01 §doc |
| `LootingBotsServerMod/Models/ConfigModel.cs:3` | record | `ConfigModel` | public |  | L01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `LootingBots/LootingBotsInterop.cs:59` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")` | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:60` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")` | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:61` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "CheckIfInventoryFull")` | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:62` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetNetLootValue")` | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:63` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetItemPrice")` | L01 §doc |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:12` | `CleanCacheOnRaidEndPatch` | alvo | `typeof(GameWorld).GetMethod(nameof(GameWorld.Dispose), BindingFlags.Public \| BindingFlags.Instance)` | L01 §doc |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:15` | `CleanCacheOnRaidEndPatch` | atributo | `[PatchPrefix]` | L01 §doc |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:12` | `EnableWeaponSwitchingPatch` | alvo | `typeof(BotDifficultySettingsClass).GetMethod(nameof(BotDifficultySettingsClass.ApplyPresetLocation))` | L01 §doc |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:15` | `EnableWeaponSwitchingPatch` | atributo | `[PatchPostfix]` | L01 §doc |
| `LootingBots/Patches/InvokeOnKillPatch.cs:14` | `InvokeOnKillPatch` | alvo | `typeof(LocalPlayer).GetMethod(nameof(LocalPlayer.OnBeenKilledByAggressor))` | L01 §doc |
| `LootingBots/Patches/InvokeOnKillPatch.cs:17` | `InvokeOnKillPatch` | atributo | `[PatchPostfix]` | L01 §doc |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:13` | `LootDataHaveActionsPatch` | alvo | `typeof(PatrolLootPointsData).GetMethod(` | L01 §doc |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:19` | `LootDataHaveActionsPatch` | atributo | `[PatchTranspiler]` | L01 §doc |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:12` | `LootDataSetTargetLootClusterPatch` | alvo | `typeof(PatrolLootPointsData).GetMethod(nameof(PatrolLootPointsData.SetTargetLootCluster))` | L01 §doc |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:15` | `LootDataSetTargetLootClusterPatch` | atributo | `[PatchTranspiler]` | L01 §doc |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:14` | `OnAirdropLandedPatch` | alvo | `typeof(AirdropLogicClass).GetMethod(nameof(AirdropLogicClass.method_0))` | L01 §doc |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:17` | `OnAirdropLandedPatch` | atributo | `[PatchPostfix]` | L01 §doc |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:13` | `RemoveLootingBrainPatch` | alvo | `typeof(BotOwner).GetMethod(nameof(BotOwner.Dispose), BindingFlags.Public \| BindingFlags.Instance)` | L01 §doc |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:16` | `RemoveLootingBrainPatch` | atributo | `[PatchPrefix]` | L01 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `LootingBots/LootingBots.cs:461` | `LootingBots` | `BrainManager.RemoveLayer(` | L01 §doc |
| `LootingBots/LootingBots.cs:467` | `LootingBots` | `BrainManager.RemoveLayer("LootPatrol", ["Assault", "PmcUsec", "PmcBear"]);` | L01 §doc |
| `LootingBots/LootingBots.cs:469` | `LootingBots` | `BrainManager.AddCustomLayer(` | L01 §doc |
| `LootingBots/LootingBots.cs:500` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["PMC", "PmcUsec", "PmcBear", "ExUsec", "ArenaFighter"], 5);` | L01 §doc |
| `LootingBots/LootingBots.cs:502` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["SectantWarrior"], 13);` | L01 §doc |
| `LootingBots/LootingBots.cs:504` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["SectantPriest"], 13);` | L01 §doc |
| `LootingBots/LootingBots.cs:506` | `LootingBots` | `BrainManager.AddCustomLayer(typeof(LootingLayer), ["Obdolbs"], 11);` | L01 §doc |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `LootingBots/LootingBots.cs:90` | `LootingBots` | `CorpseLootingEnabled = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:100` | `LootingBots` | `DetectCorpseNeedsSight = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:110` | `LootingBots` | `DetectCorpseDistance = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:121` | `LootingBots` | `ContainerLootingEnabled = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:131` | `LootingBots` | `DetectContainerNeedsSight = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:141` | `LootingBots` | `DetectContainerDistance = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:152` | `LootingBots` | `LooseItemLootingEnabled = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:162` | `LootingBots` | `DetectItemNeedsSight = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:172` | `LootingBots` | `DetectItemDistance = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:183` | `LootingBots` | `LootingLogLevels = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:193` | `LootingBots` | `InteropLogLevels = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:203` | `LootingBots` | `FilterLogsOnBot = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:213` | `LootingBots` | `DebugLootNavigation = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:225` | `LootingBots` | `InitialStartTimer = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:235` | `LootingBots` | `LootScanInterval = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:245` | `LootingBots` | `TransactionDelay = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:255` | `LootingBots` | `UseExamineTime = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:269` | `LootingBots` | `BotsAlwaysCloseContainers = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:279` | `LootingBots` | `UseMarketPrices = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:289` | `LootingBots` | `ValueFromMods = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:299` | `LootingBots` | `CanStripAttachments = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:309` | `LootingBots` | `LootTimeout = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:319` | `LootingBots` | `PMCMinLootThreshold = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:329` | `LootingBots` | `PMCMaxLootThreshold = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:339` | `LootingBots` | `PMCGearToEquip = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:349` | `LootingBots` | `PMCGearToPickup = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:359` | `LootingBots` | `ScavMinLootThreshold = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:369` | `LootingBots` | `ScavMaxLootThreshold = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:379` | `LootingBots` | `ScavGearToEquip = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:389` | `LootingBots` | `ScavGearToPickup = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:400` | `LootingBots` | `ItemAppraiserLogLevels = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:414` | `LootingBots` | `MaxActiveLootingBots = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:424` | `LootingBots` | `LimitDistanceFromPlayer = Config.Bind(` | L01 §doc |
| `LootingBots/LootingBots.cs:434` | `LootingBots` | `MaxConcurrentScans = Config.Bind(` | L01 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `LootingBots/LootingBots.cs:12` | `[BepInPlugin(MOD_GUID, MOD_NAME, MOD_VERSION)]` | L01 §doc |
| `LootingBots/LootingBots.cs:13` | `[BepInDependency("xyz.drakia.bigbrain", "1.4.0")]` | L01 §doc |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `LootingBots/LootingBots.cs:16` | `LootingBots` | campo | `_patchManager` | private | L01 §doc |
| `LootingBots/LootingBots.cs:18` | `LootingBots` | campo | `MOD_GUID` | private const | L01 §doc |
| `LootingBots/LootingBots.cs:19` | `LootingBots` | campo | `MOD_NAME` | private const | L01 §doc |
| `LootingBots/LootingBots.cs:20` | `LootingBots` | campo | `MOD_VERSION` | private const | L01 §doc |
| `LootingBots/LootingBots.cs:22` | `LootingBots` | campo | `SettingsDefaults` | public const | L01 §doc |
| `LootingBots/LootingBots.cs:24` | `LootingBots` | campo | `CanPickupEquipmentDefaults` | public const | L01 §doc |
| `LootingBots/LootingBots.cs:39` | `LootingBots` | campo | `CorpseLootingEnabled` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:40` | `LootingBots` | campo | `ContainerLootingEnabled` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:41` | `LootingBots` | campo | `LooseItemLootingEnabled` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:42` | `LootingBots` | campo | `InitialStartTimer` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:44` | `LootingBots` | campo | `LootScanInterval` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:45` | `LootingBots` | campo | `DetectItemDistance` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:46` | `LootingBots` | campo | `DetectItemNeedsSight` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:47` | `LootingBots` | campo | `DetectContainerDistance` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:48` | `LootingBots` | campo | `DetectContainerNeedsSight` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:49` | `LootingBots` | campo | `DetectCorpseDistance` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:50` | `LootingBots` | campo | `DetectCorpseNeedsSight` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:52` | `LootingBots` | campo | `DebugLootNavigation` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:53` | `LootingBots` | campo | `LootingLogLevels` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:54` | `LootingBots` | campo | `InteropLogLevels` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:56` | `LootingBots` | campo | `FilterLogsOnBot` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:57` | `LootingBots` | campo | `LootLog` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:58` | `LootingBots` | campo | `InteropLog` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:61` | `LootingBots` | campo | `BotsAlwaysCloseContainers` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:62` | `LootingBots` | campo | `UseMarketPrices` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:63` | `LootingBots` | campo | `TransactionDelay` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:64` | `LootingBots` | campo | `UseExamineTime` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:65` | `LootingBots` | campo | `ValueFromMods` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:66` | `LootingBots` | campo | `CanStripAttachments` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:67` | `LootingBots` | campo | `LootTimeout` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:69` | `LootingBots` | campo | `PMCMinLootThreshold` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:70` | `LootingBots` | campo | `PMCMaxLootThreshold` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:71` | `LootingBots` | campo | `ScavMinLootThreshold` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:72` | `LootingBots` | campo | `ScavMaxLootThreshold` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:74` | `LootingBots` | campo | `PMCGearToEquip` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:75` | `LootingBots` | campo | `PMCGearToPickup` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:76` | `LootingBots` | campo | `ScavGearToEquip` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:77` | `LootingBots` | campo | `ScavGearToPickup` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:79` | `LootingBots` | campo | `ItemAppraiserLogLevels` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:80` | `LootingBots` | campo | `ItemAppraiserLog` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:81` | `LootingBots` | propriedade | `ItemAppraiser` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:84` | `LootingBots` | campo | `MaxActiveLootingBots` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:85` | `LootingBots` | campo | `LimitDistanceFromPlayer` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:86` | `LootingBots` | campo | `MaxConcurrentScans` | public static | L01 §doc |
| `LootingBots/LootingBots.cs:88` | `LootingBots` | método | `LootFinderSettings` | public | L01 §doc |
| `LootingBots/LootingBots.cs:267` | `LootingBots` | método | `LootSettings` | public | L01 §doc |
| `LootingBots/LootingBots.cs:412` | `LootingBots` | método | `PerformanceSettings` | public | L01 §doc |
| `LootingBots/LootingBots.cs:446` | `LootingBots` | método | `Awake` | public | L01 §doc |
| `LootingBots/LootingBots.cs:509` | `LootingBots` | método | `Update` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:44` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:49` | `ConfigurationManagerAttributes` | campo | `Category` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:54` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:59` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:65` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:71` | `ConfigurationManagerAttributes` | campo | `Description` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:76` | `ConfigurationManagerAttributes` | campo | `DispName` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:82` | `ConfigurationManagerAttributes` | campo | `Order` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:87` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:92` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:97` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | L01 §doc |
| `LootingBots/ConfigurationManagerAttributes.cs:102` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | L01 §doc |
| `LootingBots/External.cs:11` | `External` | campo | `_interopLogs` | private static readonly | L01 §doc |
| `LootingBots/External.cs:16` | `External` | método | `ForceBotToScanLoot` | public static | L01 §doc |
| `LootingBots/External.cs:44` | `External` | método | `PreventBotFromLooting` | public static | L01 §doc |
| `LootingBots/External.cs:70` | `External` | método | `CheckIfInventoryFull` | public static | L01 §doc |
| `LootingBots/External.cs:89` | `External` | método | `GetNetLootValue` | public static | L01 §doc |
| `LootingBots/External.cs:109` | `External` | método | `GetItemPrice` | public static | L01 §doc |
| `LootingBots/External.cs:114` | `External` | método | `GetAllComponents` | private static | L01 §doc |
| `LootingBots/External.cs:121` | `External` | método | `GetLootingBrain` | private static | L01 §doc |
| `LootingBots/External.cs:127` | `External` | método | `GetLootFinder` | private static | L01 §doc |
| `LootingBots/External.cs:133` | `External` | método | `GetOrCreateInteropLog` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:11` | `LootingBotsInterop` | campo | `_LootingBotsLoadedChecked` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:12` | `LootingBotsInterop` | campo | `_LootingBotsInteropInited` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:14` | `LootingBotsInterop` | campo | `_IsLootingBotsLoaded` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:15` | `LootingBotsInterop` | campo | `_LootingBotsExternalType` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:16` | `LootingBotsInterop` | campo | `_ForceBotToScanLootMethod` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:17` | `LootingBotsInterop` | campo | `_PreventBotFromLootingMethod` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:18` | `LootingBotsInterop` | campo | `_CheckIfInventoryFullMethod` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:19` | `LootingBotsInterop` | campo | `_GetNetLootValueMethod` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:20` | `LootingBotsInterop` | campo | `_GetItemPriceMethod` | private static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:26` | `LootingBotsInterop` | método | `IsLootingBotsLoaded` | public static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:42` | `LootingBotsInterop` | método | `Init` | public static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:74` | `LootingBotsInterop` | método | `TryForceBotToScanLoot` | public static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:93` | `LootingBotsInterop` | método | `TryPreventBotFromLooting` | public static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:110` | `LootingBotsInterop` | método | `CheckIfInventoryFull` | public static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:127` | `LootingBotsInterop` | método | `GetNetLootValue` | public static | L01 §doc |
| `LootingBots/LootingBotsInterop.cs:145` | `LootingBotsInterop` | método | `GetItemPrice` | public static | L01 §doc |
| `LootingBots/LootingBotsExtensions.cs:8` | `LootingBotsExtensions` | método | `GetClosestPlayer` | public static | L01 §doc |
| `LootingBots/LootingBotsExtensions.cs:37` | `LootingBotsExtensions` | método | `GetFirstItem` | public static | L01 §doc |
| `LootingBots/LootingLayer.cs:13` | `LootingLayer` | campo | `_lootingBrain` | private readonly | L01 §doc |
| `LootingBots/LootingLayer.cs:14` | `LootingLayer` | campo | `_lootFinder` | private readonly | L01 §doc |
| `LootingBots/LootingLayer.cs:16` | `LootingLayer` | construtor | `LootingLayer` |  | L01 §doc |
| `LootingBots/LootingLayer.cs:28` | `LootingLayer` | método | `GetName` | public override | L01 §doc |
| `LootingBots/LootingLayer.cs:33` | `LootingLayer` | método | `IsActive` | public override | L01 §doc |
| `LootingBots/LootingLayer.cs:40` | `LootingLayer` | método | `Start` | public override | L01 §doc |
| `LootingBots/LootingLayer.cs:47` | `LootingLayer` | método | `Stop` | public override | L01 §doc |
| `LootingBots/LootingLayer.cs:56` | `LootingLayer` | método | `GetNextAction` | public override | L01 §doc |
| `LootingBots/LootingLayer.cs:71` | `LootingLayer` | método | `IsCurrentActionEnding` | public override | L01 §doc |
| `LootingBots/LootingLayer.cs:91` | `LootingLayer` | método | `BuildDebugText` | public override | L01 §doc |
| `LootingBots/LootingLayer.cs:118` | `LootingLayer` | método | `EndLooting` | public | L01 §doc |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:10` | `CleanCacheOnRaidEndPatch` | método | `GetTargetMethod` | protected override | L01 §doc |
| `LootingBots/Patches/CleanCacheOnRaidEndPatch.cs:16` | `CleanCacheOnRaidEndPatch` | método | `PatchPrefix` | private static | L01 §doc |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:10` | `EnableWeaponSwitchingPatch` | método | `GetTargetMethod` | protected override | L01 §doc |
| `LootingBots/Patches/EnableWeaponSwitchingPatch.cs:16` | `EnableWeaponSwitchingPatch` | método | `PatchPostfix` | private static | L01 §doc |
| `LootingBots/Patches/InvokeOnKillPatch.cs:12` | `InvokeOnKillPatch` | método | `GetTargetMethod` | protected override | L01 §doc |
| `LootingBots/Patches/InvokeOnKillPatch.cs:18` | `InvokeOnKillPatch` | método | `Postfix` | protected static | L01 §doc |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:11` | `LootDataHaveActionsPatch` | método | `GetTargetMethod` | protected override | L01 §doc |
| `LootingBots/Patches/LootDataHaveActionsPatch.cs:20` | `LootDataHaveActionsPatch` | método | `Transpile` | public static | L01 §doc |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:10` | `LootDataSetTargetLootClusterPatch` | método | `GetTargetMethod` | protected override | L01 §doc |
| `LootingBots/Patches/LootDataSetTargetLootClusterPatch.cs:16` | `LootDataSetTargetLootClusterPatch` | método | `Transpile` | public static | L01 §doc |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:9` | `OnAirdropLandedPatch` | campo | `OnAirdropLanded` | public static | L01 §doc |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:12` | `OnAirdropLandedPatch` | método | `GetTargetMethod` | protected override | L01 §doc |
| `LootingBots/Patches/OnAirdropLandedPatch.cs:18` | `OnAirdropLandedPatch` | método | `Postfix` | public static | L01 §doc |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:11` | `RemoveLootingBrainPatch` | método | `GetTargetMethod` | protected override | L01 §doc |
| `LootingBots/Patches/RemoveLootingBrainPatch.cs:17` | `RemoveLootingBrainPatch` | método | `PatchPrefix` | private static | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs:10` | `ActiveBotCache` | campo | `ActiveBots` | public static readonly | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs:27` | `ActiveBotCache` | método | `Reset` | public static | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs:32` | `ActiveBotCache` | método | `Add` | public static | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs:42` | `ActiveBotCache` | método | `Has` | public static | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs:47` | `ActiveBotCache` | método | `Remove` | public static | L01 §doc |
| `LootingBots/Utilities/ActiveBotCache.cs:57` | `ActiveBotCache` | método | `GetSize` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:24` | `BotTypeUtils` | método | `HasScav` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:29` | `BotTypeUtils` | método | `HasPmc` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:34` | `BotTypeUtils` | método | `HasPlayerScav` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:39` | `BotTypeUtils` | método | `HasRaider` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:44` | `BotTypeUtils` | método | `HasCultist` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:49` | `BotTypeUtils` | método | `HasBoss` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:54` | `BotTypeUtils` | método | `HasFollower` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:59` | `BotTypeUtils` | método | `HasBloodhound` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:64` | `BotTypeUtils` | método | `IsBotEnabled` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:74` | `BotTypeUtils` | método | `IsBotEnabled` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:136` | `BotTypeUtils` | método | `IsPMC` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:141` | `BotTypeUtils` | método | `IsScav` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:146` | `BotTypeUtils` | método | `IsBoss` | public static | L01 §doc |
| `LootingBots/Utilities/BotTypes.cs:169` | `BotTypeUtils` | método | `WillBeAPlayerScav` | public static | L01 §doc |
| `LootingBots/Utilities/GameObjectHelper.cs:11` | `GameObjectHelper` | método | `DrawSphere` | public static | L01 §doc |
| `LootingBots/Utilities/Log.cs:41` | `BotLog` | campo | `_log` | private readonly | L01 §doc |
| `LootingBots/Utilities/Log.cs:42` | `BotLog` | campo | `_botOwner` | private readonly | L01 §doc |
| `LootingBots/Utilities/Log.cs:43` | `BotLog` | campo | `_botString` | private readonly | L01 §doc |
| `LootingBots/Utilities/Log.cs:72` | `BotLog` | construtor | `BotLog` |  | L01 §doc |
| `LootingBots/Utilities/Log.cs:79` | `BotLog` | método | `LogDebug` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:87` | `BotLog` | método | `LogInfo` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:95` | `BotLog` | método | `LogWarning` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:103` | `BotLog` | método | `LogError` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:111` | `BotLog` | método | `FormatMessage` | private | L01 §doc |
| `LootingBots/Utilities/Log.cs:136` | `Log` | método | `LogDebug` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:141` | `Log` | método | `LogInfo` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:146` | `Log` | método | `LogWarning` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:151` | `Log` | método | `LogError` | public | L01 §doc |
| `LootingBots/Utilities/Log.cs:159` | `LogUtils` | método | `HasError` | public static | L01 §doc |
| `LootingBots/Utilities/Log.cs:164` | `LogUtils` | método | `HasWarning` | public static | L01 §doc |
| `LootingBots/Utilities/Log.cs:169` | `LogUtils` | método | `HasInfo` | public static | L01 §doc |
| `LootingBots/Utilities/Log.cs:174` | `LogUtils` | método | `HasDebug` | public static | L01 §doc |
| `LootingBots/Utilities/Log.cs:179` | `LogUtils` | método | `Name` | public static | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:9` | `ModMetadata` | propriedade | `ModGuid` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:10` | `ModMetadata` | propriedade | `Name` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:11` | `ModMetadata` | propriedade | `Author` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:12` | `ModMetadata` | propriedade | `Contributors` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:13` | `ModMetadata` | propriedade | `Version` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:14` | `ModMetadata` | propriedade | `SptVersion` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:15` | `ModMetadata` | propriedade | `Incompatibilities` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:16` | `ModMetadata` | propriedade | `ModDependencies` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:17` | `ModMetadata` | propriedade | `Url` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:18` | `ModMetadata` | propriedade | `IsBundleMod` | public override | L01 §doc |
| `LootingBotsServerMod/ModMetadata.cs:19` | `ModMetadata` | propriedade | `License` | public override | L01 §doc |
| `LootingBotsServerMod/Models/ConfigModel.cs:5` | `ConfigModel` | propriedade | `PmcSpawnWithLoot` | public | L01 §doc |
| `LootingBotsServerMod/Models/ConfigModel.cs:6` | `ConfigModel` | propriedade | `ScavSpawnWithLoot` | public | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs:14` | `None` | método | `PostDBLoad` | public | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs:22` | `None` | campo | `_config` | private readonly | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs:26` | `None` | campo | `_pmcConfig` | private readonly | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs:27` | `None` | campo | `_botConfig` | private readonly | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs:29` | `None` | método | `OnLoad` | public | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs:81` | `None` | método | `EmptyInventory` | protected | L01 §doc |
| `LootingBotsServerMod/PostDBLoad.cs:96` | `None` | método | `ClearWeights` | protected | L01 §doc |
