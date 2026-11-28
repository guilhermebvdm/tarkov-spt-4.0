# Inventário — LootingBots 1.7.0 — L02

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **9** · Linhas: **1780**
- Tipos: **11**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `LootingBots/Components/LootFinder.cs` | 660 | LootFinder, LootType, PathExtension| L02 | L02 §doc |
| `LootingBots/Components/LootingBrain.cs` | 568 | LootingBrai| L02 | L02 §doc |
| `LootingBots/Logic/FindLootLogic.cs` | 43 | FindLootLogi| L02 | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs` | 263 | LootingLogi| L02 | L02 §doc |
| `LootingBots/Logic/PeacefulLogic.cs` | 19 | PeacefulLogi| L02 | L02 §doc |
| `LootingBots/Utilities/ColliderDistanceComparer.cs` | 13 | ColliderDistanceCompare| L02 | L02 §doc |
| `LootingBots/Utilities/LootCache.cs` | 107 | ActiveLootCach| L02 | L02 §doc |
| `LootingBots/Utilities/NonLinqUtils.cs` | 32 | NonLinqUtil| L02 | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs` | 75 | ScanSchedule| L02 | L02 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `LootingBots/Components/LootFinder.cs:13` | class | `LootFinder` | public | MonoBehaviour | L02 §doc |
| `LootingBots/Components/LootFinder.cs:58` | enum | `LootType` | public | byte | L02 §doc |
| `LootingBots/Components/LootFinder.cs:628` | class | `PathExtensions` | public static |  | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:10` | class | `LootingBrain` | public | MonoBehaviour | L02 §doc |
| `LootingBots/Logic/FindLootLogic.cs:8` | class | `FindLootLogic` | internal | CustomLogic(botOwner) | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:10` | class | `LootingLogic` | internal | CustomLogic(botOwner) | L02 §doc |
| `LootingBots/Logic/PeacefulLogic.cs:11` | class | `PeacefulLogic` | internal | CustomLogic(botOwner) | L02 §doc |
| `LootingBots/Utilities/ColliderDistanceComparer.cs:5` | class | `ColliderDistanceComparer` | public | IComparer<Collider> | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:10` | class | `ActiveLootCache` | public static |  | L02 §doc |
| `LootingBots/Utilities/NonLinqUtils.cs:5` | class | `NonLinqUtils` | public static |  | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:3` | class | `ScanScheduler` | public static |  | L02 §doc |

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
| `LootingBots/Components/LootFinder.cs:15` | `LootFinder` | campo | `_colliderPool` | private static readonly | L02 §doc |
| `LootingBots/Components/LootFinder.cs:17` | `LootFinder` | campo | `_lootingBrain` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:18` | `LootFinder` | campo | `_botOwner` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:19` | `LootFinder` | campo | `_log` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:21` | `LootFinder` | campo | `_scanTimer` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:22` | `LootFinder` | campo | `_lockUntilNextScan` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:24` | `LootFinder` | campo | `MaxEmptyAttempts` | private const | L02 §doc |
| `LootingBots/Components/LootFinder.cs:25` | `LootFinder` | campo | `EmptyAttemptsCooldown` | private const | L02 §doc |
| `LootingBots/Components/LootFinder.cs:26` | `LootFinder` | campo | `_emptyAttempts` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:31` | `LootFinder` | campo | `_containerLootingEnabled` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:32` | `LootFinder` | campo | `_needsContainerSight` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:33` | `LootFinder` | campo | `_itemLootingEnabled` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:34` | `LootFinder` | campo | `_needsItemSight` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:35` | `LootFinder` | campo | `_corpseLootingEnabled` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:36` | `LootFinder` | campo | `_needsCorpseSight` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:66` | `LootFinder` | propriedade | `IsScanRunning` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:67` | `LootFinder` | campo | `_lootFinderCts` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:69` | `LootFinder` | campo | `_priorityLootableContainers` | private readonly | L02 §doc |
| `LootingBots/Components/LootFinder.cs:70` | `LootFinder` | campo | `_priorityCorpses` | private readonly | L02 §doc |
| `LootingBots/Components/LootFinder.cs:72` | `LootFinder` | método | `Init` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:97` | `LootFinder` | método | `ResetScanTimer` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:106` | `LootFinder` | método | `BeginSearch` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:120` | `LootFinder` | método | `ForceScan` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:127` | `LootFinder` | método | `OverrideNextScanTime` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:133` | `LootFinder` | método | `SetLockUntilNextScan` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:138` | `LootFinder` | método | `StopFindingLoot` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:150` | `LootFinder` | método | `OnDestroy` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:165` | `LootFinder` | método | `FindLootAsync` | private async | L02 §doc |
| `LootingBots/Components/LootFinder.cs:217` | `LootFinder` | campo | `maxRangeCalculations` | const | L02 §doc |
| `LootingBots/Components/LootFinder.cs:382` | `LootFinder` | método | `FindPrioritizedLoot` | public | L02 §doc |
| `LootingBots/Components/LootFinder.cs:503` | `LootFinder` | método | `IsLootInRange` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:524` | `LootFinder` | método | `IsLootInSight` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:552` | `LootFinder` | método | `GetDestination` | private static | L02 §doc |
| `LootingBots/Components/LootFinder.cs:580` | `LootFinder` | método | `OnAirdropLanded` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:590` | `LootFinder` | método | `OnKilledEnemyPlayer` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:606` | `LootFinder` | método | `ExceptionHandler` | private | L02 §doc |
| `LootingBots/Components/LootFinder.cs:633` | `PathExtensions` | método | `CalculatePathLengthWithMaxRange` | public static | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:12` | `LootingBrain` | campo | `BotOwner` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:15` | `LootingBrain` | campo | `InventoryController` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:18` | `LootingBrain` | campo | `ActiveLoot` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:21` | `LootingBrain` | campo | `ActiveLootType` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:24` | `LootingBrain` | campo | `Destination` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:27` | `LootingBrain` | campo | `LootObjectPosition` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:30` | `LootingBrain` | campo | `IgnoredLootIds` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:33` | `LootingBrain` | campo | `NonNavigableLootIds` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:35` | `LootingBrain` | campo | `IsPlayerScav` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:37` | `LootingBrain` | campo | `LockUntilNextScan` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:40` | `LootingBrain` | campo | `ForceBrainEnabled` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:79` | `LootingBrain` | propriedade | `LootTaskRunning` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:80` | `LootingBrain` | campo | `DistanceToLoot` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:83` | `LootingBrain` | campo | `LootingStartDelay` | public const | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:86` | `LootingBrain` | campo | `PeformanceTimerInterval` | const | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:116` | `LootingBrain` | campo | `_isDisabledForPerformance` | private | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:117` | `LootingBrain` | campo | `_performanceTimer` | private | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:118` | `LootingBrain` | campo | `_log` | private | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:119` | `LootingBrain` | campo | `_lootingCts` | private | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:121` | `LootingBrain` | método | `Init` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:135` | `LootingBrain` | método | `Start` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:166` | `LootingBrain` | método | `Update` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:253` | `LootingBrain` | método | `StartLooting` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:279` | `LootingBrain` | método | `StopLooting` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:291` | `LootingBrain` | método | `OnDestroy` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:296` | `LootingBrain` | campo | `_lootTimer` | private readonly | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:297` | `LootingBrain` | campo | `_itemsToLoot` | private readonly | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:302` | `LootingBrain` | método | `LootCorpseAsync` | private async | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:343` | `LootingBrain` | método | `LootContainerAsync` | private async | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:393` | `LootingBrain` | método | `LootItemAsync` | public async | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:427` | `LootingBrain` | método | `OnLootTaskEnd` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:442` | `LootingBrain` | método | `UpdateGridStats` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:452` | `LootingBrain` | método | `IsLootIgnored` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:461` | `LootingBrain` | método | `IsValuableEnough` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:473` | `LootingBrain` | método | `HandleNonNavigableLoot` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:488` | `LootingBrain` | método | `IgnoreLoot` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:496` | `LootingBrain` | método | `Cleanup` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:510` | `LootingBrain` | método | `CleanupLoot` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:529` | `LootingBrain` | método | `SetLoot` | public | L02 §doc |
| `LootingBots/Components/LootingBrain.cs:544` | `LootingBrain` | método | `ExceptionHandler` | private | L02 §doc |
| `LootingBots/Logic/FindLootLogic.cs:10` | `FindLootLogic` | campo | `_lootingBrain` | private readonly | L02 §doc |
| `LootingBots/Logic/FindLootLogic.cs:11` | `FindLootLogic` | campo | `_lootFinder` | private readonly | L02 §doc |
| `LootingBots/Logic/FindLootLogic.cs:12` | `FindLootLogic` | campo | `_log` | private readonly | L02 §doc |
| `LootingBots/Logic/FindLootLogic.cs:14` | `FindLootLogic` | método | `Update` | public override | L02 §doc |
| `LootingBots/Logic/FindLootLogic.cs:37` | `FindLootLogic` | método | `Stop` | public override | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:12` | `LootingLogic` | campo | `_lootingBrain` | private readonly | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:13` | `LootingLogic` | campo | `_log` | private readonly | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:14` | `LootingLogic` | campo | `_closeEnoughTimer` | private | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:15` | `LootingLogic` | campo | `_moveTimer` | private | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:16` | `LootingLogic` | campo | `_stuckCount` | private | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:17` | `LootingLogic` | campo | `_navigationAttempts` | private | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:18` | `LootingLogic` | campo | `_destination` | private | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:26` | `LootingLogic` | método | `Update` | public override | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:35` | `LootingLogic` | método | `Stop` | public override | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:45` | `LootingLogic` | método | `TryLoot` | private | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:111` | `LootingLogic` | método | `HasLOS` | public | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:134` | `LootingLogic` | método | `TryMoveToLoot` | public | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:208` | `LootingLogic` | método | `IsCloseEnough` | private | L02 §doc |
| `LootingBots/Logic/LootingLogic.cs:244` | `LootingLogic` | método | `IsBotStuck` | private | L02 §doc |
| `LootingBots/Logic/PeacefulLogic.cs:13` | `PeacefulLogic` | campo | `_baseLogic` | private readonly | L02 §doc |
| `LootingBots/Logic/PeacefulLogic.cs:15` | `PeacefulLogic` | método | `Update` | public override | L02 §doc |
| `LootingBots/Utilities/ColliderDistanceComparer.cs:7` | `ColliderDistanceComparer` | método | `Compare` | public | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:13` | `ActiveLootCache` | propriedade | `ActivePlayers` | public static | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:15` | `ActiveLootCache` | propriedade | `ActiveLoot` | public static | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:17` | `ActiveLootCache` | método | `Init` | public static | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:40` | `ActiveLootCache` | método | `Reset` | public static | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:46` | `ActiveLootCache` | método | `CacheActiveLootId` | public static | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:51` | `ActiveLootCache` | método | `IsLootInUse` | public static | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:56` | `ActiveLootCache` | campo | `_keysToRemoveScratch` | private static readonly | L02 §doc |
| `LootingBots/Utilities/LootCache.cs:58` | `ActiveLootCache` | método | `Cleanup` | public static | L02 §doc |
| `LootingBots/Utilities/NonLinqUtils.cs:7` | `NonLinqUtils` | método | `IsChangingWeaponNonLinq` | public static | L02 §doc |
| `LootingBots/Utilities/NonLinqUtils.cs:20` | `NonLinqUtils` | método | `HasAnyHandsActionNonLinq` | public static | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:5` | `ScanScheduler` | campo | `_tickets` | private static readonly | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:6` | `ScanScheduler` | campo | `_init` | private static | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:7` | `ScanScheduler` | campo | `_capacity` | private static | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:9` | `ScanScheduler` | método | `Init` | public static | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:27` | `ScanScheduler` | método | `Reset` | public static | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:33` | `ScanScheduler` | método | `CanStartScan` | public static | L02 §doc |
| `LootingBots/Utilities/ScanScheduler.cs:45` | `ScanScheduler` | método | `Return` | public static | L02 §doc |
