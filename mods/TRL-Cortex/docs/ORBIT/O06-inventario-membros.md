# Inventário — ORBIT 1.2.1 — O06

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **8** · Linhas: **2677**
- Tipos: **10**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **8**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Looting/OrbitLootHandler.cs` | 1555 | OrbitLootHandler, DrainEntr| O06 | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs` | 838 | LootContainerAction, BotLootStat| O06 | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs` | 112 | HandbookPriceCach| O06 | O06 §doc |
| `Orbit/Looting/ILootHandler.cs` | 22 | ILootHandle| O06 | O06 §doc |
| `Orbit/Looting/ItemPriceLookup.cs` | 43 | ItemPriceLooku| O06 | O06 §doc |
| `Orbit/Looting/LootConfig.cs` | 76 | LootConfi| O06 | O06 §doc |
| `Orbit/Looting/LootKind.cs` | 9 | LootKin| O06 | O06 §doc |
| `Orbit/Looting/LootStats.cs` | 22 | LootStat| O06 | O06 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Looting/OrbitLootHandler.cs:18` | class | `OrbitLootHandler` | public | MonoBehaviour, ILootHandler | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1549` | struct | `DrainEntry` | public readonly |  | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:19` | class | `LootContainerAction` | public | Task<Agent>(hysteresis) | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:655` | class | `BotLootState` | internal |  | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:19` | class | `HandbookPriceCache` | public static |  | O06 §doc |
| `Orbit/Looting/ILootHandler.cs:7` | interface | `ILootHandler` | public |  | O06 §doc |
| `Orbit/Looting/ItemPriceLookup.cs:7` | class | `ItemPriceLookup` | public static |  | O06 §doc |
| `Orbit/Looting/LootConfig.cs:6` | class | `LootConfig` | public static |  | O06 §doc |
| `Orbit/Looting/LootKind.cs:3` | enum | `LootKind` | public |  | O06 §doc |
| `Orbit/Looting/LootStats.cs:3` | class | `LootStats` | public |  | O06 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Orbit/Looting/LootConfig.cs:41` | `LootConfig` | `LootingEnabled = config.Bind("01. Essentials", "Enable looting", LootingFactionsDefault,` | O06 §doc |
| `Orbit/Looting/LootConfig.cs:45` | `LootConfig` | `DetectDistance = config.Bind(section, "Detect loot distance (m)", 80f,` | O06 §doc |
| `Orbit/Looting/LootConfig.cs:49` | `LootConfig` | `CorpseRequiresSightOrSquadKill = config.Bind(section, "Corpse requires LoS or squad kill", true,` | O06 §doc |
| `Orbit/Looting/LootConfig.cs:53` | `LootConfig` | `ExtractAllowedFor = config.Bind(section, "Extract allowed for", ExtractFaction.Pmc \| ExtractFaction.PlayerScav,` | O06 §doc |
| `Orbit/Looting/LootConfig.cs:57` | `LootConfig` | `ExtractAtLootValuePlayerScav = config.Bind("03. PlayerScav", "Extract at loot value (₽)", 200000f,` | O06 §doc |
| `Orbit/Looting/LootConfig.cs:61` | `LootConfig` | `SoloLootExtractChancePct = config.Bind(section, "Solo extract on own loot threshold (%)", 50,` | O06 §doc |
| `Orbit/Looting/LootConfig.cs:66` | `LootConfig` | `EmergencyExtractEnabled = config.Bind("01. Essentials", "Emergency extract when wounded", true,` | O06 §doc |
| `Orbit/Looting/LootConfig.cs:70` | `LootConfig` | `ScavLootChancePct = config.Bind(section, "Scav: per-item loot chance (%)", 30,` | O06 §doc |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Looting/OrbitLootHandler.cs:22` | `OrbitLootHandler` | campo | `DefaultMinPickupPrice` | internal const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:23` | `OrbitLootHandler` | campo | `ContainerOpenAnimMs` | private const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:24` | `OrbitLootHandler` | campo | `InitialSearchMs` | private const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:25` | `OrbitLootHandler` | campo | `PerItemRevealMs` | private const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:26` | `OrbitLootHandler` | campo | `MaxRevealCapMs` | private const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:27` | `OrbitLootHandler` | campo | `InstantGrabDelayMs` | private const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:29` | `OrbitLootHandler` | campo | `CorpseLootableSlotsPmc` | private static readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:38` | `OrbitLootHandler` | campo | `CorpseLootableSlotsNonPmc` | private static readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:48` | `OrbitLootHandler` | campo | `SearchableCorpseSlots` | private static readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:54` | `OrbitLootHandler` | campo | `_bot` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:55` | `OrbitLootHandler` | campo | `_cts` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:67` | `OrbitLootHandler` | campo | `_lastLootActivityTime` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:69` | `OrbitLootHandler` | campo | `LootSessionInactivityTimeoutSeconds` | private const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:72` | `OrbitLootHandler` | método | `BumpLootActivity` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:76` | `OrbitLootHandler` | campo | `_currentSourceRoot` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:80` | `OrbitLootHandler` | campo | `_swappedWeaponIds` | private readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:85` | `OrbitLootHandler` | campo | `_allowWeaponSwapPath` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:93` | `OrbitLootHandler` | campo | `_postSwapWeapons` | private readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:96` | `OrbitLootHandler` | propriedade | `Stats` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:97` | `OrbitLootHandler` | propriedade | `LootTaskRunning` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:99` | `OrbitLootHandler` | propriedade | `CurrentTarget` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:100` | `OrbitLootHandler` | propriedade | `CurrentTargetKind` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:101` | `OrbitLootHandler` | propriedade | `ApproachPosition` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:102` | `OrbitLootHandler` | propriedade | `TargetWorldPosition` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:103` | `OrbitLootHandler` | propriedade | `ForceEnabled` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:105` | `OrbitLootHandler` | propriedade | `Nick` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:107` | `OrbitLootHandler` | método | `Init` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:123` | `OrbitLootHandler` | método | `Update` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:137` | `OrbitLootHandler` | método | `StartLooting` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:168` | `OrbitLootHandler` | método | `RunAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:227` | `OrbitLootHandler` | método | `LookAtLootTarget` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:242` | `OrbitLootHandler` | método | `FreezeBotForLootSession` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:261` | `OrbitLootHandler` | método | `UnfreezeBotAfterLootSession` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:277` | `OrbitLootHandler` | método | `StopLooting` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:284` | `OrbitLootHandler` | método | `Cancel` | public | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:291` | `OrbitLootHandler` | método | `GetMinPickupPrice` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:299` | `OrbitLootHandler` | método | `LootContainerAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:337` | `OrbitLootHandler` | método | `LootContainerDrainAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:579` | `OrbitLootHandler` | método | `ResolveBestGearForEmptySlot` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:596` | `OrbitLootHandler` | método | `CanEquipWeaponIntoEmptySlot` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:609` | `OrbitLootHandler` | método | `LootCorpseAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:984` | `OrbitLootHandler` | campo | `_cycleWarningSeen` | private static readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:986` | `OrbitLootHandler` | método | `IsDescendantOfWeaponSet` | private static | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:989` | `OrbitLootHandler` | campo | `maxDepth` | const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1016` | `OrbitLootHandler` | método | `DrainProgressiveAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1046` | `OrbitLootHandler` | método | `LootLooseItemAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1061` | `OrbitLootHandler` | método | `TransferItemAsync` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1064` | `OrbitLootHandler` | método | `TransferItemAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1130` | `OrbitLootHandler` | método | `SyncBotWeaponStateAfterSwap` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1152` | `OrbitLootHandler` | método | `WaitForHandsControllerSettleAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1154` | `OrbitLootHandler` | campo | `maxWaitMs` | const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1155` | `OrbitLootHandler` | campo | `pollIntervalMs` | const | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1180` | `OrbitLootHandler` | método | `SyncBotWeaponStateAtSessionEnd` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1198` | `OrbitLootHandler` | método | `IsDescendantOfSwappedWeapon` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1213` | `OrbitLootHandler` | método | `PickupLooseAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1251` | `OrbitLootHandler` | método | `ValidatePickup` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1308` | `OrbitLootHandler` | método | `IsBotScav` | private static | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1316` | `OrbitLootHandler` | método | `FindPlace` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1327` | `OrbitLootHandler` | método | `RunTransactionAsync` | private async | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1345` | `OrbitLootHandler` | método | `RecordPickup` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1359` | `OrbitLootHandler` | método | `EnumerateItemsForDrain` | private static | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1389` | `OrbitLootHandler` | método | `CollectImmediateChildren` | private static | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1408` | `OrbitLootHandler` | método | `IsValueGateBypass` | private static | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1431` | `OrbitLootHandler` | método | `FitsPostSwapWeapon` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1473` | `OrbitLootHandler` | método | `ResolvePostSwapWeapons` | private | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1512` | `OrbitLootHandler` | método | `DescribeFreeSpace` | private static | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1523` | `OrbitLootHandler` | método | `AppendSlotFreeSpace` | private static | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1551` | `DrainEntry` | campo | `Item` | public readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1552` | `DrainEntry` | campo | `Path` | public readonly | O06 §doc |
| `Orbit/Looting/OrbitLootHandler.cs:1553` | `DrainEntry` | construtor | `DrainEntry` |  | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:23` | `LootContainerAction` | campo | `UtilityScore` | private const | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:28` | `LootContainerAction` | campo | `LootingWatchdogSeconds` | private const | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:30` | `LootContainerAction` | campo | `_states` | private readonly | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:31` | `LootContainerAction` | campo | `_lootingStartTime` | private readonly | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:33` | `LootContainerAction` | método | `UpdateScore` | public override | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:73` | `LootContainerAction` | método | `Update` | public override | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:79` | `LootContainerAction` | método | `UpdateAgent` | private | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:214` | `LootContainerAction` | campo | `ScavengeSweepMaxCandidates` | private const | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:222` | `LootContainerAction` | método | `SumSquadLootedAlive` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:246` | `LootContainerAction` | método | `ReevaluateExtractForSquad` | public static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:266` | `LootContainerAction` | método | `ReevaluateExtractOnDeath` | public static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:314` | `LootContainerAction` | método | `CheckExtractTrigger` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:376` | `LootContainerAction` | método | `CheckSoloLootExtract` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:420` | `LootContainerAction` | método | `ApplyValueSkipBlacklist` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:471` | `LootContainerAction` | método | `GetOrResolveAgentMiniLootThreshold` | internal static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:491` | `LootContainerAction` | método | `ResolveFallbackThreshold` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:498` | `LootContainerAction` | método | `IsBotScavProfile` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:513` | `LootContainerAction` | método | `GetOrResolveAgentExtractThreshold` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:559` | `LootContainerAction` | método | `TryScavengeSweep` | private | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:625` | `LootContainerAction` | método | `Deactivate` | protected override | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:662` | `BotLootState` | propriedade | `StuckLootTimeoutSeconds` | private static | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:664` | `BotLootState` | campo | `_agent` | private readonly | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:665` | `BotLootState` | campo | `_location` | private readonly | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:666` | `BotLootState` | campo | `_brain` | private readonly | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:667` | `BotLootState` | campo | `_lootedAtStart` | private | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:668` | `BotLootState` | campo | `_beganAt` | private | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:669` | `BotLootState` | campo | `_started` | private | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:671` | `BotLootState` | propriedade | `IsDone` | public | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:672` | `BotLootState` | propriedade | `Success` | public | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:679` | `BotLootState` | propriedade | `ItemsTaken` | public | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:681` | `BotLootState` | construtor | `BotLootState` |  | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:696` | `BotLootState` | método | `Begin` | public | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:759` | `BotLootState` | método | `Tick` | public | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:810` | `BotLootState` | método | `Cancel` | public | O06 §doc |
| `Orbit/Tasks/Actions/LootContainerAction.cs:832` | `BotLootState` | método | `CleanupBrainTarget` | private | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:21` | `HandbookPriceCache` | campo | `_prices` | private static | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:23` | `HandbookPriceCache` | propriedade | `Loaded` | public static | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:24` | `HandbookPriceCache` | propriedade | `Count` | public static | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:26` | `HandbookPriceCache` | método | `TryGet` | public static | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:40` | `HandbookPriceCache` | método | `Init` | public static | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:75` | `HandbookPriceCache` | método | `LoadFromHttp` | private static | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:81` | `HandbookPriceCache` | método | `LoadFromDisk` | private static | O06 §doc |
| `Orbit/Looting/HandbookPriceCache.cs:93` | `HandbookPriceCache` | método | `ParseHandbook` | private static | O06 §doc |
| `Orbit/Looting/ItemPriceLookup.cs:9` | `ItemPriceLookup` | método | `GetPrice` | public static | O06 §doc |
| `Orbit/Looting/ItemPriceLookup.cs:23` | `ItemPriceLookup` | método | `GetPricePerSlot` | public static | O06 §doc |
| `Orbit/Looting/ItemPriceLookup.cs:32` | `ItemPriceLookup` | método | `SumInventoryWorth` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:8` | `LootConfig` | campo | `LootingFactionsDefault` | public const | O06 §doc |
| `Orbit/Looting/LootConfig.cs:11` | `LootConfig` | campo | `LootTimeout` | public const | O06 §doc |
| `Orbit/Looting/LootConfig.cs:14` | `LootConfig` | campo | `ExtractAtLootValuePmc` | public const | O06 §doc |
| `Orbit/Looting/LootConfig.cs:16` | `LootConfig` | campo | `LootingEnabled` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:17` | `LootConfig` | campo | `DetectDistance` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:18` | `LootConfig` | campo | `CorpseRequiresSightOrSquadKill` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:19` | `LootConfig` | campo | `ExtractAllowedFor` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:20` | `LootConfig` | campo | `ExtractAtLootValuePlayerScav` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:21` | `LootConfig` | campo | `SoloLootExtractChancePct` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:22` | `LootConfig` | campo | `EmergencyExtractEnabled` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:23` | `LootConfig` | campo | `ScavLootChancePct` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:30` | `LootConfig` | campo | `SwapMargin` | public const | O06 §doc |
| `Orbit/Looting/LootConfig.cs:32` | `LootConfig` | campo | `_initialized` | private static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:34` | `LootConfig` | método | `Init` | public static | O06 §doc |
| `Orbit/Looting/LootConfig.cs:39` | `LootConfig` | campo | `section` | const | O06 §doc |
| `Orbit/Looting/LootStats.cs:5` | `LootStats` | campo | `TotalGained` | public | O06 §doc |
| `Orbit/Looting/LootStats.cs:6` | `LootStats` | campo | `InventoryValue` | public | O06 §doc |
| `Orbit/Looting/LootStats.cs:7` | `LootStats` | campo | `SpawnValue` | public | O06 §doc |
| `Orbit/Looting/LootStats.cs:8` | `LootStats` | campo | `FreeGridCells` | public | O06 §doc |
| `Orbit/Looting/LootStats.cs:9` | `LootStats` | campo | `LastItemsTaken` | public | O06 §doc |
| `Orbit/Looting/LootStats.cs:15` | `LootStats` | campo | `LastMaxPerSlotSeen` | public | O06 §doc |
| `Orbit/Looting/LootStats.cs:21` | `LootStats` | campo | `LastHadBypassItem` | public | O06 §doc |
