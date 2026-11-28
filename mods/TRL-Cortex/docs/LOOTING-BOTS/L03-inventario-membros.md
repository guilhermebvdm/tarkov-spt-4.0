# Inventário — LootingBots 1.7.0 — L03

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **10** · Linhas: **2893**
- Tipos: **15**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `LootingBots/Actions/LootingAction.cs` | 30 | LootingActio| L03 | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs` | 58 | LootingMoveActio| L03 | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs` | 88 | LootingSwapActio| L03 | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs` | 57 | LootingThrowActio| L03 | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs` | 233 | ItemAppraise| L03 | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs` | 1355 | GearValue, ValuePair, BotStats, LootingInventoryControlle| L03 | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs` | 413 | LootingTransactionControlle| L03 | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs` | 264 | EquipmentType, CanEquipEquipmentType, EquipmentTypeUtil| L03 | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs` | 60 | ListActionPoo| L03 | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs` | 335 | LootUtil| L03 | L03 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `LootingBots/Actions/LootingAction.cs:9` | class | `LootingAction` | public abstract |  | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:11` | class | `LootingMoveAction` | public | LootingAction | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:12` | class | `LootingSwapAction` | public | LootingAction | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:11` | class | `LootingThrowAction` | public | LootingAction | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:11` | class | `ItemAppraiser` | public |  | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:13` | class | `GearValue` | public |  | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:20` | class | `ValuePair` | public |  | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:38` | class | `BotStats` | public |  | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:80` | class | `LootingInventoryController` | public |  | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:9` | class | `LootingTransactionController` | public |  | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:6` | enum | `EquipmentType` | public |  | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:39` | enum | `CanEquipEquipmentType` | public |  | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:56` | class | `EquipmentTypeUtils` | public static |  | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:6` | class | `ListActionPool` | public static |  | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:9` | class | `LootUtils` | public static |  | L03 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|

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
| `LootingBots/Actions/LootingAction.cs:14` | `LootingAction` | propriedade | `Item` | public | L03 §doc |
| `LootingBots/Actions/LootingAction.cs:19` | `LootingAction` | propriedade | `NetWorthDelta` | public | L03 §doc |
| `LootingBots/Actions/LootingAction.cs:21` | `LootingAction` | método | `ExecuteAsync` | public abstract | L03 §doc |
| `LootingBots/Actions/LootingAction.cs:23` | `LootingAction` | método | `Return` | public abstract | L03 §doc |
| `LootingBots/Actions/LootingAction.cs:25` | `LootingAction` | método | `Reset` | protected virtual | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:13` | `LootingMoveAction` | campo | `_pool` | private static readonly | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:23` | `LootingMoveAction` | método | `Create` | public static | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:28` | `LootingMoveAction` | método | `Rent` | public static | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:41` | `LootingMoveAction` | propriedade | `Place` | public | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:43` | `LootingMoveAction` | método | `ExecuteAsync` | public override | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:48` | `LootingMoveAction` | método | `Return` | public override | L03 §doc |
| `LootingBots/Actions/LootingMoveAction.cs:53` | `LootingMoveAction` | método | `Reset` | protected override | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:14` | `LootingSwapAction` | campo | `_pool` | private static readonly | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:24` | `LootingSwapAction` | método | `Create` | public static | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:29` | `LootingSwapAction` | método | `Rent` | public static | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:43` | `LootingSwapAction` | propriedade | `ToSwap` | public | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:48` | `LootingSwapAction` | propriedade | `TransferItems` | public | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:50` | `LootingSwapAction` | método | `ExecuteAsync` | public override async | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:77` | `LootingSwapAction` | método | `Return` | public override | L03 §doc |
| `LootingBots/Actions/LootingSwapAction.cs:82` | `LootingSwapAction` | método | `Reset` | protected override | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:13` | `LootingThrowAction` | campo | `_pool` | private static readonly | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:22` | `LootingThrowAction` | método | `Create` | public static | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:27` | `LootingThrowAction` | método | `Rent` | public static | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:40` | `LootingThrowAction` | propriedade | `TransferItems` | public | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:42` | `LootingThrowAction` | método | `ExecuteAsync` | public override | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:47` | `LootingThrowAction` | método | `Return` | public override | L03 §doc |
| `LootingBots/Actions/LootingThrowAction.cs:52` | `LootingThrowAction` | método | `Reset` | protected override | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:13` | `ItemAppraiser` | campo | `LastPriceUpdate` | public readonly | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:15` | `ItemAppraiser` | campo | `HandbookData` | public | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:16` | `ItemAppraiser` | campo | `MarketData` | public | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:18` | `ItemAppraiser` | propriedade | `IsUpdatingPrices` | public | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:20` | `ItemAppraiser` | método | `UpdatePricesAsync` | public async | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:65` | `ItemAppraiser` | método | `GetItemPrice` | public | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:106` | `ItemAppraiser` | método | `GetWeaponHandbookPrice` | public | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:145` | `ItemAppraiser` | método | `GetItemHandbookPrice` | public | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:169` | `ItemAppraiser` | método | `GetWeaponMarketPrice` | public | L03 §doc |
| `LootingBots/Components/ItemAppraiser.cs:209` | `ItemAppraiser` | método | `GetItemMarketPrice` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:15` | `GearValue` | campo | `Primary` | public readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:16` | `GearValue` | campo | `Secondary` | public readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:17` | `GearValue` | campo | `Holster` | public readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:22` | `ValuePair` | campo | `Id` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:23` | `ValuePair` | campo | `Value` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:25` | `ValuePair` | método | `UpdatePair` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:31` | `ValuePair` | método | `UpdatePair` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:40` | `BotStats` | campo | `WeaponValues` | public readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:42` | `BotStats` | campo | `NetWorth` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:43` | `BotStats` | campo | `InitialNetWorth` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:44` | `BotStats` | campo | `AvailableGridSpaces` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:45` | `BotStats` | campo | `TotalGridSpaces` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:47` | `BotStats` | propriedade | `Looted` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:49` | `BotStats` | método | `AddNetValue` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:54` | `BotStats` | método | `SubtractNetValue` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:59` | `BotStats` | método | `ApplyNetValueDelta` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:64` | `BotStats` | método | `StatsDebugPanel` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:82` | `LootingInventoryController` | campo | `_log` | private readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:83` | `LootingInventoryController` | campo | `_transactionController` | private readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:84` | `LootingInventoryController` | campo | `_botOwner` | private readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:85` | `LootingInventoryController` | campo | `_botInventoryController` | private readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:86` | `LootingInventoryController` | campo | `_lootingBrain` | private readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:87` | `LootingInventoryController` | campo | `_itemAppraiser` | private readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:89` | `LootingInventoryController` | campo | `Stats` | public readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:135` | `LootingInventoryController` | campo | `CurrentItemPrice` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:137` | `LootingInventoryController` | campo | `ShouldSort` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:139` | `LootingInventoryController` | construtor | `LootingInventoryController` |  | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:166` | `LootingInventoryController` | método | `CalculateGearValue` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:226` | `LootingInventoryController` | método | `CalculateInitialNetWorth` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:255` | `LootingInventoryController` | método | `UpdateGridStats` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:310` | `LootingInventoryController` | método | `TryAddItemsToBotAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:492` | `LootingInventoryController` | método | `SimulateExamineTimeAsync` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:503` | `LootingInventoryController` | método | `UpdateActiveWeapon` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:528` | `LootingInventoryController` | método | `RefillAndReload` | private | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:541` | `LootingInventoryController` | método | `GetEquipAction` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:622` | `LootingInventoryController` | método | `IsUsableMag` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:627` | `LootingInventoryController` | método | `IsUsableAmmo` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:632` | `LootingInventoryController` | campo | `_weaponSlots` | private static readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:639` | `LootingInventoryController` | método | `HasAcceptableMagazineSlot` | private static | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:659` | `LootingInventoryController` | método | `HasAcceptableAmmoSlot` | private static | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:681` | `LootingInventoryController` | campo | `_throwUselessMagsScratch` | private readonly | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:687` | `LootingInventoryController` | método | `ThrowUselessMagsAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:760` | `LootingInventoryController` | método | `GetWeaponEquipAction` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:896` | `LootingInventoryController` | método | `ShouldSwapGear` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:970` | `LootingInventoryController` | método | `IsBetterArmorThanEquipped` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:979` | `LootingInventoryController` | método | `LootIsMoreValuable` | private | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:988` | `LootingInventoryController` | método | `GetArmorDifference` | public static | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1043` | `LootingInventoryController` | método | `LootNestedItemsAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1096` | `LootingInventoryController` | método | `ThrowUndervaluedItemsAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1180` | `LootingInventoryController` | método | `StripWeaponAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1234` | `LootingInventoryController` | método | `IsValuableEnough` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1251` | `LootingInventoryController` | método | `AllowedToEquip` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1268` | `LootingInventoryController` | método | `AllowedToPickup` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1292` | `LootingInventoryController` | método | `GetSwapAction` | public | L03 §doc |
| `LootingBots/Components/LootingInventoryController.cs:1310` | `LootingInventoryController` | método | `OnWeaponTaken` | private | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:11` | `LootingTransactionController` | campo | `NetworkTransactionTimeout` | private const | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:19` | `LootingTransactionController` | método | `AddExtraAmmo` | public | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:104` | `LootingTransactionController` | método | `TryEquipItemAsync` | public | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:131` | `LootingTransactionController` | método | `TryPickupItemAsync` | public | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:176` | `LootingTransactionController` | método | `MoveItemAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:234` | `LootingTransactionController` | método | `SwapItemsAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:278` | `LootingTransactionController` | método | `MergeItemAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:333` | `LootingTransactionController` | método | `ThrowItemAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:372` | `LootingTransactionController` | método | `TryRunNetworkTransactionWithTimeoutAsync` | public async | L03 §doc |
| `LootingBots/Components/LootingTransactionController.cs:404` | `LootingTransactionController` | método | `SimulatePlayerDelayAsync` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:58` | `EquipmentTypeUtils` | método | `HasBackpack` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:63` | `EquipmentTypeUtils` | método | `HasTacticalRig` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:68` | `EquipmentTypeUtils` | método | `HasArmoredRig` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:73` | `EquipmentTypeUtils` | método | `HasChestArmor` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:78` | `EquipmentTypeUtils` | método | `HasGrenade` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:83` | `EquipmentTypeUtils` | método | `HasWeapon` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:88` | `EquipmentTypeUtils` | método | `HasHelmet` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:93` | `EquipmentTypeUtils` | método | `HasArmorPlate` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:98` | `EquipmentTypeUtils` | método | `HasDogtag` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:103` | `EquipmentTypeUtils` | método | `HasEarpiece` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:108` | `EquipmentTypeUtils` | método | `HasFaceCover` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:113` | `EquipmentTypeUtils` | método | `HasEyewear` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:118` | `EquipmentTypeUtils` | método | `HasArmband` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:126` | `EquipmentTypeUtils` | método | `IsItemEligible` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:198` | `EquipmentTypeUtils` | método | `IsTacticalRig` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:203` | `EquipmentTypeUtils` | método | `IsArmoredRig` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:220` | `EquipmentTypeUtils` | método | `IsBackpack` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:225` | `EquipmentTypeUtils` | método | `IsHelmet` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:230` | `EquipmentTypeUtils` | método | `IsChestArmor` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:235` | `EquipmentTypeUtils` | método | `IsFaceCover` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:240` | `EquipmentTypeUtils` | método | `IsEyewear` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:245` | `EquipmentTypeUtils` | método | `IsArmorPlate` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:250` | `EquipmentTypeUtils` | método | `IsDogtag` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:255` | `EquipmentTypeUtils` | método | `IsEarpiece` | public static | L03 §doc |
| `LootingBots/Utilities/EquipmentTypes.cs:260` | `EquipmentTypeUtils` | método | `IsArmband` | public static | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:8` | `ListActionPool` | campo | `_pool` | private static readonly | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:10` | `ListActionPool` | método | `Create` | public static | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:18` | `ListActionPool` | método | `Rent` | public static | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:26` | `ListActionPool` | método | `Return` | public static | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:35` | `ListActionPool` | método | `Reset` | public static | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:43` | `ListActionPool` | método | `OnRelease` | private static | L03 §doc |
| `LootingBots/Utilities/ListActionPool.cs:52` | `ListActionPool` | método | `LogOnDestroyInstance` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:11` | `LootUtils` | campo | `RESERVED_SLOT_COUNT` | public const | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:12` | `LootUtils` | campo | `LowPolyMask` | public static readonly | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:13` | `LootUtils` | campo | `LootMask` | public static readonly | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:14` | `LootUtils` | campo | `_playerCorpseField` | public static readonly | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:16` | `LootUtils` | campo | `WeaponSlots` | private static readonly | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:23` | `LootUtils` | campo | `StorageSlots` | private static readonly | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:31` | `LootUtils` | campo | `OtherSlots` | private static readonly | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:45` | `LootUtils` | método | `GetContainerSize` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:63` | `LootUtils` | método | `IsSingleUseKey` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:73` | `LootUtils` | método | `InteractContainer` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:104` | `LootUtils` | método | `GetAvailableGridSlots` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:130` | `LootUtils` | método | `GetSizeOfContainedItems` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:147` | `LootUtils` | método | `GetItemSize` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:157` | `LootUtils` | método | `FindItemToMerge` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:200` | `LootUtils` | método | `GetPriorityItems` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:224` | `LootUtils` | método | `GetItemInSlotsNonAlloc` | private static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:261` | `LootUtils` | método | `GetRootItem` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:274` | `LootUtils` | método | `GetRootItemId` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:287` | `LootUtils` | método | `GetLootName` | public static | L03 §doc |
| `LootingBots/Utilities/LootUtils.cs:303` | `LootUtils` | método | `HasBlockingItem` | public static | L03 §doc |
