# Inventário — APBS 2.2.1 — P01

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/progressivebotsystem-csharp/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **14** · Linhas: **1714**
- Tipos: **14**
- Ocorrências de patch (atributos + alvos): **13**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Patches/GenerateBot.cs` | 26 | GenerateBotPatc| P01 | P01 §doc |
| `Patches/GenerateBotLevel.cs` | 159 | GenerateBotLeve| P01 | P01 §doc |
| `Patches/GenerateInventory.cs` | 116 | GenerateInventoryPatc| P01 | P01 §doc |
| `Patches/GeneratePlayerScav.cs` | 103 | GeneratePlayerScavPatc| P01 | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs` | 54 | PlayerScavGeneratorGeneratePatc| P01 | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs` | 95 | GetRandomizedMaxArmorDurabilityPatc| P01 | P01 §doc |
| `Helpers/BotQuestHelper.cs` | 70 | BotQuestHelpe| P01 | P01 §doc |
| `Helpers/TierHelper.cs` | 50 | | P01 | P01 §doc |
| `Helpers/BotActivityHelper.cs` | 58 | BotActivityHelpe| P01 | P01 §doc |
| `Helpers/BotEquipmentHelper.cs` | 271 | | P01 | P01 §doc |
| `Models/ApbsQuesting.cs` | 72 | QuestBotGenerationDetails, QuestDataJson, QuestDat| P01 | P01 §doc |
| `Models/ApbsBotData.cs` | 18 | ApbsBotDat| P01 | P01 §doc |
| `Models/RaidInformation.cs` | 12 | RaidInformatio| P01 | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs` | 610 | CustomBotInventoryGenerato| P01 | P01 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Patches/GenerateBot.cs:10` | class | `GenerateBotPatch` | public | AbstractPatch | P01 §doc |
| `Patches/GenerateBotLevel.cs:20` | class | `GenerateBotLevel` | public | AbstractPatch | P01 §doc |
| `Patches/GenerateInventory.cs:20` | class | `GenerateInventoryPatch` | public | AbstractPatch | P01 §doc |
| `Patches/GeneratePlayerScav.cs:13` | class | `GeneratePlayerScavPatch` | public | AbstractPatch | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:15` | class | `PlayerScavGeneratorGeneratePatch` | public | AbstractPatch | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:19` | class | `GetRandomizedMaxArmorDurabilityPatch` | public | AbstractPatch | P01 §doc |
| `Helpers/BotQuestHelper.cs:13` | class | `BotQuestHelper` | public | IOnLoad | P01 §doc |
| `Helpers/BotActivityHelper.cs:10` | class | `BotActivityHelper` | public | IOnLoad | P01 §doc |
| `Models/ApbsQuesting.cs:5` | class | `QuestBotGenerationDetails` | public |  | P01 §doc |
| `Models/ApbsQuesting.cs:11` | class | `QuestDataJson` | public |  | P01 §doc |
| `Models/ApbsQuesting.cs:15` | class | `QuestData` | public |  | P01 §doc |
| `Models/ApbsBotData.cs:5` | record | `ApbsBotData` | public |  | P01 §doc |
| `Models/RaidInformation.cs:3` | class | `RaidInformation` | public |  | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:23` | class | `CustomBotInventoryGenerator` | public |  | P01 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Patches/GenerateBot.cs:14` | `GenerateBotPatch` | alvo | `AccessTools.Method(typeof(BotGenerator),"GenerateBot")` | P01 §doc |
| `Patches/GenerateBot.cs:17` | `GenerateBotPatch` | atributo | `[PatchPostfix]` | P01 §doc |
| `Patches/GenerateBotLevel.cs:24` | `GenerateBotLevel` | alvo | `AccessTools.Method(typeof(BotLevelGenerator),(nameof(BotLevelGenerator.GenerateBotLevel)))` | P01 §doc |
| `Patches/GenerateBotLevel.cs:27` | `GenerateBotLevel` | atributo | `[PatchPrefix]` | P01 §doc |
| `Patches/GenerateInventory.cs:24` | `GenerateInventoryPatch` | alvo | `AccessTools.Method(typeof(BotInventoryGenerator), nameof(BotInventoryGenerator.GenerateInventory))` | P01 §doc |
| `Patches/GenerateInventory.cs:27` | `GenerateInventoryPatch` | atributo | `[PatchPrefix]` | P01 §doc |
| `Patches/GeneratePlayerScav.cs:22` | `GeneratePlayerScavPatch` | alvo | `AccessTools.Method(typeof(BotGenerator),"GeneratePlayerScav")` | P01 §doc |
| `Patches/GeneratePlayerScav.cs:25` | `GeneratePlayerScavPatch` | atributo | `[PatchPrefix]` | P01 §doc |
| `Patches/GeneratePlayerScav.cs:51` | `GeneratePlayerScavPatch` | atributo | `[PatchPostfix]` | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:24` | `PlayerScavGeneratorGeneratePatch` | alvo | `AccessTools.Method(typeof(PlayerScavGenerator),"Generate")` | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:27` | `PlayerScavGeneratorGeneratePatch` | atributo | `[PatchPostfix]` | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:29` | `GetRandomizedMaxArmorDurabilityPatch` | alvo | `AccessTools.Method(typeof(DurabilityLimitsHelper), nameof(DurabilityLimitsHelper.GetRandomizedMaxArmorDurability))` | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:32` | `GetRandomizedMaxArmorDurabilityPatch` | atributo | `[PatchPrefix]` | P01 §doc |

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
| `Patches/GenerateBot.cs:12` | `GenerateBotPatch` | método | `GetTargetMethod` | protected override | P01 §doc |
| `Patches/GenerateBot.cs:18` | `GenerateBotPatch` | método | `Postfix` | public static | P01 §doc |
| `Patches/GenerateBotLevel.cs:22` | `GenerateBotLevel` | método | `GetTargetMethod` | protected override | P01 §doc |
| `Patches/GenerateBotLevel.cs:28` | `GenerateBotLevel` | método | `Prefix` | public static | P01 §doc |
| `Patches/GenerateBotLevel.cs:71` | `GenerateBotLevel` | método | `ChooseBotLevel` | private static | P01 §doc |
| `Patches/GenerateBotLevel.cs:77` | `GenerateBotLevel` | método | `GetRelativePmcBotLevelRange` | private static | P01 §doc |
| `Patches/GenerateBotLevel.cs:116` | `GenerateBotLevel` | método | `SetBotPrestigeInfo` | private static | P01 §doc |
| `Patches/GenerateInventory.cs:22` | `GenerateInventoryPatch` | método | `GetTargetMethod` | protected override | P01 §doc |
| `Patches/GenerateInventory.cs:28` | `GenerateInventoryPatch` | método | `Prefix` | public static | P01 §doc |
| `Patches/GeneratePlayerScav.cs:16` | `GeneratePlayerScavPatch` | campo | `RandomUtil` | private static readonly | P01 §doc |
| `Patches/GeneratePlayerScav.cs:17` | `GeneratePlayerScavPatch` | campo | `DatabaseService` | private static readonly | P01 §doc |
| `Patches/GeneratePlayerScav.cs:20` | `GeneratePlayerScavPatch` | método | `GetTargetMethod` | protected override | P01 §doc |
| `Patches/GeneratePlayerScav.cs:26` | `GeneratePlayerScavPatch` | método | `Prefix` | public static | P01 §doc |
| `Patches/GeneratePlayerScav.cs:52` | `GeneratePlayerScavPatch` | método | `Postfix` | public static | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:18` | `PlayerScavGeneratorGeneratePatch` | campo | `Cloner` | private static readonly | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:19` | `PlayerScavGeneratorGeneratePatch` | campo | `SaveServer` | private static readonly | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:20` | `PlayerScavGeneratorGeneratePatch` | campo | `CustomBotLootCacheService` | private static readonly | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:22` | `PlayerScavGeneratorGeneratePatch` | método | `GetTargetMethod` | protected override | P01 §doc |
| `Patches/PlayerScavGeneratorGenerate.cs:28` | `PlayerScavGeneratorGeneratePatch` | método | `Postfix` | public static | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:21` | `GetRandomizedMaxArmorDurabilityPatch` | campo | `ScavRoles` | private static readonly | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:22` | `GetRandomizedMaxArmorDurabilityPatch` | campo | `BossRoles` | private static readonly | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:23` | `GetRandomizedMaxArmorDurabilityPatch` | campo | `FollowerRoles` | private static readonly | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:24` | `GetRandomizedMaxArmorDurabilityPatch` | campo | `SpecialRoles` | private static readonly | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:25` | `GetRandomizedMaxArmorDurabilityPatch` | campo | `PmcRoles` | private static readonly | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:27` | `GetRandomizedMaxArmorDurabilityPatch` | método | `GetTargetMethod` | protected override | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:33` | `GetRandomizedMaxArmorDurabilityPatch` | método | `Prefix` | public static | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:48` | `GetRandomizedMaxArmorDurabilityPatch` | campo | `message` | const | P01 §doc |
| `Patches/GetRandomizedMaxArmorDurability.cs:57` | `GetRandomizedMaxArmorDurabilityPatch` | método | `GenerateMaxArmorDurability` | private static | P01 §doc |
| `Helpers/BotQuestHelper.cs:15` | `BotQuestHelper` | construtor | `BotQuestHelper` |  | P01 §doc |
| `Helpers/BotQuestHelper.cs:24` | `BotQuestHelper` | propriedade | `QuestDataJson` | private | P01 §doc |
| `Helpers/BotQuestHelper.cs:25` | `BotQuestHelper` | campo | `_apbsLogger` | private readonly | P01 §doc |
| `Helpers/BotQuestHelper.cs:26` | `BotQuestHelper` | campo | `_randomUtil` | private readonly | P01 §doc |
| `Helpers/BotQuestHelper.cs:27` | `BotQuestHelper` | campo | `_modHelper` | private readonly | P01 §doc |
| `Helpers/BotQuestHelper.cs:29` | `BotQuestHelper` | método | `OnLoad` | public | P01 §doc |
| `Helpers/BotQuestHelper.cs:38` | `BotQuestHelper` | método | `ShouldBotHaveQuest` | public | P01 §doc |
| `Helpers/BotQuestHelper.cs:46` | `BotQuestHelper` | método | `SelectQuest` | public | P01 §doc |
| `Helpers/BotQuestHelper.cs:55` | `BotQuestHelper` | método | `GetAvailableQuests` | private | P01 §doc |
| `Helpers/TierHelper.cs:8` | `None` | método | `TierHelper` | public | P01 §doc |
| `Helpers/TierHelper.cs:12` | `None` | método | `GetTierInfo` | private | P01 §doc |
| `Helpers/TierHelper.cs:26` | `None` | método | `GetTierByLevel` | public | P01 §doc |
| `Helpers/TierHelper.cs:31` | `None` | método | `GetTierUpperLevelDeviation` | public | P01 §doc |
| `Helpers/TierHelper.cs:36` | `None` | método | `GetTierLowerLevelDeviation` | public | P01 §doc |
| `Helpers/TierHelper.cs:41` | `None` | método | `GetScavTierUpperLevelDeviation` | public | P01 §doc |
| `Helpers/TierHelper.cs:46` | `None` | método | `GetScavTierLowerLevelDeviation` | public | P01 §doc |
| `Helpers/BotActivityHelper.cs:12` | `BotActivityHelper` | campo | `_alwaysDisabled` | private readonly | P01 §doc |
| `Helpers/BotActivityHelper.cs:13` | `BotActivityHelper` | campo | `_bosses` | private readonly | P01 §doc |
| `Helpers/BotActivityHelper.cs:14` | `BotActivityHelper` | campo | `_followers` | private readonly | P01 §doc |
| `Helpers/BotActivityHelper.cs:15` | `BotActivityHelper` | campo | `_pmcs` | private readonly | P01 §doc |
| `Helpers/BotActivityHelper.cs:16` | `BotActivityHelper` | campo | `_scavs` | private readonly | P01 §doc |
| `Helpers/BotActivityHelper.cs:17` | `BotActivityHelper` | campo | `_specials` | private readonly | P01 §doc |
| `Helpers/BotActivityHelper.cs:18` | `BotActivityHelper` | campo | `_events` | private readonly | P01 §doc |
| `Helpers/BotActivityHelper.cs:20` | `BotActivityHelper` | método | `OnLoad` | public | P01 §doc |
| `Helpers/BotActivityHelper.cs:26` | `BotActivityHelper` | método | `IsBotEnabled` | public | P01 §doc |
| `Helpers/BotActivityHelper.cs:35` | `BotActivityHelper` | método | `DoesBotExist` | private | P01 §doc |
| `Helpers/BotActivityHelper.cs:43` | `BotActivityHelper` | método | `IsBotDisabled` | private | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:16` | `None` | método | `BotEquipmentHelper` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:23` | `None` | método | `OnLoad` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:29` | `None` | método | `CheckChadOrChill` | private | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:42` | `None` | método | `GetTierMods` | private | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:51` | `None` | método | `GetTierChances` | private | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:62` | `None` | método | `GetTierAmmo` | private | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:74` | `None` | método | `GetTierEquipment` | private | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:86` | `None` | método | `GetTierAppearance` | private | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:98` | `None` | método | `GetModsByBotRole` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:135` | `None` | método | `GetEquipmentByBotRole` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:167` | `None` | método | `GetEquipmentByBotRoleAndSlot` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:172` | `None` | método | `GetChancesByBotRole` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:204` | `None` | método | `GetAmmoByBotRole` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:227` | `None` | método | `GetAppearanceByBotRole` | public | P01 §doc |
| `Helpers/BotEquipmentHelper.cs:261` | `None` | método | `NewTierCalc` | private | P01 §doc |
| `Models/ApbsQuesting.cs:7` | `QuestBotGenerationDetails` | propriedade | `IsQuesting` | public | P01 §doc |
| `Models/ApbsQuesting.cs:8` | `QuestBotGenerationDetails` | propriedade | `QuestBotGear` | public | P01 §doc |
| `Models/ApbsQuesting.cs:13` | `QuestDataJson` | propriedade | `AvailableQuests` | public | P01 §doc |
| `Models/ApbsQuesting.cs:18` | `QuestData` | propriedade | `IsQuestEnabled` | public | P01 §doc |
| `Models/ApbsQuesting.cs:20` | `QuestData` | propriedade | `QuestName` | public | P01 §doc |
| `Models/ApbsQuesting.cs:22` | `QuestData` | propriedade | `RequiredMap` | public | P01 §doc |
| `Models/ApbsQuesting.cs:24` | `QuestData` | propriedade | `RequiredWeaponMods` | public | P01 §doc |
| `Models/ApbsQuesting.cs:26` | `QuestData` | propriedade | `RequiredWeaponModSlots` | public | P01 §doc |
| `Models/ApbsQuesting.cs:28` | `QuestData` | propriedade | `RequiredWeaponModBaseClasses` | public | P01 §doc |
| `Models/ApbsQuesting.cs:30` | `QuestData` | propriedade | `RequiredEquipmentSlots` | public | P01 §doc |
| `Models/ApbsQuesting.cs:31` | `QuestData` | propriedade | `Headwear` | public | P01 §doc |
| `Models/ApbsQuesting.cs:32` | `QuestData` | propriedade | `Earpiece` | public | P01 §doc |
| `Models/ApbsQuesting.cs:33` | `QuestData` | propriedade | `FaceCover` | public | P01 §doc |
| `Models/ApbsQuesting.cs:34` | `QuestData` | propriedade | `ArmorVest` | public | P01 §doc |
| `Models/ApbsQuesting.cs:35` | `QuestData` | propriedade | `Eyewear` | public | P01 §doc |
| `Models/ApbsQuesting.cs:36` | `QuestData` | propriedade | `TacticalVest` | public | P01 §doc |
| `Models/ApbsQuesting.cs:37` | `QuestData` | propriedade | `Backpack` | public | P01 §doc |
| `Models/ApbsQuesting.cs:38` | `QuestData` | propriedade | `PrimaryWeapon` | public | P01 §doc |
| `Models/ApbsQuesting.cs:39` | `QuestData` | propriedade | `Holster` | public | P01 §doc |
| `Models/ApbsQuesting.cs:40` | `QuestData` | propriedade | `Scabbard` | public | P01 §doc |
| `Models/ApbsQuesting.cs:42` | `QuestData` | propriedade | `MinLevel` | public | P01 §doc |
| `Models/ApbsQuesting.cs:44` | `QuestData` | propriedade | `MaxLevel` | public | P01 §doc |
| `Models/ApbsBotData.cs:8` | `ApbsBotData` | propriedade | `Role` | public | P01 §doc |
| `Models/ApbsBotData.cs:11` | `ApbsBotData` | propriedade | `Level` | public | P01 §doc |
| `Models/ApbsBotData.cs:14` | `ApbsBotData` | propriedade | `EquipmentRole` | public | P01 §doc |
| `Models/ApbsBotData.cs:17` | `ApbsBotData` | propriedade | `Tier` | public | P01 §doc |
| `Models/RaidInformation.cs:5` | `RaidInformation` | propriedade | `FreshProfile` | public static | P01 §doc |
| `Models/RaidInformation.cs:6` | `RaidInformation` | propriedade | `CurrentSessionId` | public static | P01 §doc |
| `Models/RaidInformation.cs:7` | `RaidInformation` | propriedade | `HighestPrestigeLevel` | public static | P01 §doc |
| `Models/RaidInformation.cs:8` | `RaidInformation` | propriedade | `CurrentRaidLevel` | public static | P01 §doc |
| `Models/RaidInformation.cs:9` | `RaidInformation` | propriedade | `RaidLocation` | public static | P01 §doc |
| `Models/RaidInformation.cs:10` | `RaidInformation` | propriedade | `NightTime` | public static | P01 §doc |
| `Models/RaidInformation.cs:11` | `RaidInformation` | propriedade | `IsInRaid` | public static | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:25` | `CustomBotInventoryGenerator` | construtor | `CustomBotInventoryGenerator` |  | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:69` | `CustomBotInventoryGenerator` | campo | `_logger` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:70` | `CustomBotInventoryGenerator` | campo | `_randomUtil` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:71` | `CustomBotInventoryGenerator` | campo | `_profileActivityService` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:72` | `CustomBotInventoryGenerator` | campo | `_botLootGenerator` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:73` | `CustomBotInventoryGenerator` | campo | `_botGeneratorHelper` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:74` | `CustomBotInventoryGenerator` | campo | `_profileHelper` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:75` | `CustomBotInventoryGenerator` | campo | `_botHelper` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:76` | `CustomBotInventoryGenerator` | campo | `_weightedRandomHelper` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:77` | `CustomBotInventoryGenerator` | campo | `_itemHelper` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:78` | `CustomBotInventoryGenerator` | campo | `_weatherHelper` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:79` | `CustomBotInventoryGenerator` | campo | `_serverLocalisationService` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:80` | `CustomBotInventoryGenerator` | campo | `_botEquipmentFilterService` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:81` | `CustomBotInventoryGenerator` | campo | `_botEquipmentModPoolService` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:82` | `CustomBotInventoryGenerator` | campo | `_botInventoryContainerService` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:83` | `CustomBotInventoryGenerator` | campo | `_botInventoryGenerator` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:85` | `CustomBotInventoryGenerator` | campo | `_botEquipmentHelper` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:86` | `CustomBotInventoryGenerator` | campo | `_customBotWeaponGenerator` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:87` | `CustomBotInventoryGenerator` | campo | `_customBotEquipmentModGenerator` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:89` | `CustomBotInventoryGenerator` | campo | `_botConfig` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:90` | `CustomBotInventoryGenerator` | campo | `_pmcConfig` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:93` | `CustomBotInventoryGenerator` | campo | `_equipmentSlotsWithInventory` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:102` | `CustomBotInventoryGenerator` | campo | `_excludedEquipmentSlots` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:118` | `CustomBotInventoryGenerator` | campo | `_slotsToCheck` | private readonly | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:120` | `CustomBotInventoryGenerator` | método | `GenerateAndAddEquipmentToBot` | public | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:323` | `CustomBotInventoryGenerator` | método | `GenerateAndAddWeaponsToBot` | public | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:364` | `CustomBotInventoryGenerator` | método | `GetPocketPoolByGameEdition` | private | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:375` | `CustomBotInventoryGenerator` | método | `GenerateEquipment` | private | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:538` | `CustomBotInventoryGenerator` | método | `CheckIfPackNStrap` | private | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:547` | `CustomBotInventoryGenerator` | método | `GetDesiredWeaponsForBot` | private | P01 §doc |
| `Generators/CustomBotInventoryGenerator.cs:566` | `CustomBotInventoryGenerator` | método | `AddWeaponAndMagazinesToInventory` | private | P01 §doc |
