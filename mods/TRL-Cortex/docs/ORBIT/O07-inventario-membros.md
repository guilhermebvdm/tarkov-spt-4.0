# Inventário — ORBIT 1.2.1 — O07

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/ORBIT/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **11** · Linhas: **1714**
- Tipos: **23**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs` | 41 | ArmorScore| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs` | 131 | ArmorSwapper, Outcome, WouldSwapResul| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs` | 31 | BackpackScore| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs` | 170 | BackpackSwapper, Outcome, WouldSwapResul| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetScorer.cs` | 24 | HeadsetScore| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs` | 97 | HeadsetSwapper, Outcome, WouldSwapResul| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs` | 62 | WeaponWeights, MapWeaponWeight| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs` | 73 | RigScore| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs` | 176 | RigSwapper, Outcome, WouldSwapResul| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs` | 241 | WeaponScorer, AmmoSnapsho| O07 | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs` | 668 | WeaponSwapper, Outcome, WouldSwapResul| O07 | O07 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:10` | class | `ArmorScorer` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:15` | class | `ArmorSwapper` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:17` | enum | `Outcome` | public |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:27` | struct | `WouldSwapResult` | public readonly |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:10` | class | `BackpackScorer` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:16` | class | `BackpackSwapper` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:18` | enum | `Outcome` | public |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:20` | struct | `WouldSwapResult` | public readonly |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetScorer.cs:12` | class | `HeadsetScorer` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:15` | class | `HeadsetSwapper` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:17` | enum | `Outcome` | public |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:19` | struct | `WouldSwapResult` | public readonly |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:10` | struct | `WeaponWeights` | public readonly |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:26` | class | `MapWeaponWeights` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:10` | class | `RigScorer` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:16` | class | `RigSwapper` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:18` | enum | `Outcome` | public |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:20` | struct | `WouldSwapResult` | public readonly |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:13` | class | `WeaponScorer` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:89` | struct | `AmmoSnapshot` | public readonly |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:19` | class | `WeaponSwapper` | public static |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:21` | enum | `Outcome` | public |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:31` | struct | `WouldSwapResult` | public readonly |  | O07 §doc |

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
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:12` | `ArmorScorer` | campo | `ArmorClassWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:13` | `ArmorScorer` | campo | `DurabilityWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:14` | `ArmorScorer` | campo | `PriceTieBreakerWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorScorer.cs:16` | `ArmorScorer` | método | `Score` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:29` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:30` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:35` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:36` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:37` | `WouldSwapResult` | propriedade | `No` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:45` | `ArmorSwapper` | método | `WouldSwap` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:60` | `ArmorSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:71` | `ArmorSwapper` | método | `TryEquipOnlyAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:91` | `ArmorSwapper` | método | `TryHandleAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/ArmorSwapper.cs:119` | `ArmorSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:12` | `BackpackScorer` | campo | `CellWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:13` | `BackpackScorer` | campo | `PriceTieBreakerWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackScorer.cs:15` | `BackpackScorer` | método | `Score` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:22` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:23` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:24` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:25` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:26` | `WouldSwapResult` | propriedade | `No` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:29` | `BackpackSwapper` | método | `WouldSwap` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:42` | `BackpackSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:51` | `BackpackSwapper` | método | `TryEquipOnlyAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:64` | `BackpackSwapper` | método | `TryHandleAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:88` | `BackpackSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:122` | `BackpackSwapper` | método | `FreeCells` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/BackpackSwapper.cs:131` | `BackpackSwapper` | método | `TransferBackpackContentsAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetScorer.cs:14` | `HeadsetScorer` | método | `Score` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:21` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:22` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:23` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:24` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:25` | `WouldSwapResult` | propriedade | `No` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:28` | `HeadsetSwapper` | método | `WouldSwap` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:42` | `HeadsetSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:48` | `HeadsetSwapper` | método | `TryEquipOnlyAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:61` | `HeadsetSwapper` | método | `TryHandleAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/HeadsetSwapper.cs:85` | `HeadsetSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:12` | `WeaponWeights` | campo | `Ergo` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:13` | `WeaponWeights` | campo | `Recoil` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:14` | `WeaponWeights` | campo | `EffectiveDist` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:15` | `WeaponWeights` | campo | `AmmoQuality` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:17` | `WeaponWeights` | construtor | `WeaponWeights` |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:28` | `MapWeaponWeights` | campo | `LongRange` | private static readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:29` | `MapWeaponWeights` | campo | `Balanced` | private static readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:30` | `MapWeaponWeights` | campo | `CloseQuarters` | private static readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:34` | `MapWeaponWeights` | campo | `Profiles` | private static readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/MapWeaponWeights.cs:52` | `MapWeaponWeights` | método | `Resolve` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:12` | `RigScorer` | campo | `CellWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:13` | `RigScorer` | campo | `ArmorClassWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:14` | `RigScorer` | campo | `PriceTieBreakerWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:16` | `RigScorer` | método | `Score` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:36` | `RigScorer` | método | `IsArmoredRig` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:39` | `RigScorer` | método | `TotalCells` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigScorer.cs:57` | `RigScorer` | método | `UsedCells` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:22` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:23` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:24` | `WouldSwapResult` | campo | `DisplacedItem` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:25` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:26` | `WouldSwapResult` | propriedade | `No` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:29` | `RigSwapper` | método | `WouldSwap` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:46` | `RigSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:59` | `RigSwapper` | método | `TryEquipOnlyAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:72` | `RigSwapper` | método | `TryHandleAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:102` | `RigSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/RigSwapper.cs:137` | `RigSwapper` | método | `TransferRigContentsAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:15` | `WeaponScorer` | campo | `NoAmmoFloor` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:16` | `WeaponScorer` | campo | `AmmoCountWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:17` | `WeaponScorer` | campo | `AmmoCountCap` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:18` | `WeaponScorer` | campo | `PriceTieBreakerWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:19` | `WeaponScorer` | campo | `PenWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:20` | `WeaponScorer` | campo | `DamageWeight` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:21` | `WeaponScorer` | campo | `LowPenThreshold` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:22` | `WeaponScorer` | campo | `LowPenPenalty` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:23` | `WeaponScorer` | campo | `ShotgunRecoilFactor` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:24` | `WeaponScorer` | campo | `SemiAutoRecoilFactor` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:31` | `WeaponScorer` | método | `Score` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:75` | `WeaponScorer` | método | `DescribeWeaponMods` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:91` | `AmmoSnapshot` | campo | `TotalRounds` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:92` | `AmmoSnapshot` | campo | `BestPenetration` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:93` | `AmmoSnapshot` | campo | `BestDamage` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:94` | `AmmoSnapshot` | construtor | `AmmoSnapshot` |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:97` | `WeaponScorer` | método | `CollectUsableAmmo` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:150` | `WeaponScorer` | método | `IsAmmoUsableByWeapon` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:163` | `WeaponScorer` | método | `ResolveRecoilFactor` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:185` | `WeaponScorer` | método | `ConsiderAmmoQuality` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:198` | `WeaponScorer` | método | `Walk` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponScorer.cs:234` | `WeaponScorer` | método | `IsSecuredContainerSlot` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:33` | `WouldSwapResult` | campo | `WouldSwap` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:34` | `WouldSwapResult` | campo | `CandidateScore` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:42` | `WouldSwapResult` | campo | `DisplacedWeapon` | public readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:43` | `WouldSwapResult` | construtor | `WouldSwapResult` |  | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:44` | `WouldSwapResult` | propriedade | `No` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:53` | `WeaponSwapper` | método | `WouldSwap` | public static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:99` | `WeaponSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:137` | `WeaponSwapper` | método | `TryHandleAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:155` | `WeaponSwapper` | campo | `WeaponSlotsPrimaryFirst` | private static readonly | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:167` | `WeaponSwapper` | método | `TryEquipOnlyAsync` | public static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:176` | `WeaponSwapper` | método | `TryEquipIntoFirstEmptySlotAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:192` | `WeaponSwapper` | método | `EvaluateAndPerformAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:201` | `WeaponSwapper` | campo | `margin` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:231` | `WeaponSwapper` | método | `HandleHolsterCandidateAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:259` | `WeaponSwapper` | método | `HandlePrimaryCandidateAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:341` | `WeaponSwapper` | campo | `NetworkTransactionTimeoutMs` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:345` | `WeaponSwapper` | campo | `PostTransactionSettleMs` | private const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:347` | `WeaponSwapper` | método | `RunGuardedTransactionAsync` | internal static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:394` | `WeaponSwapper` | método | `SwapInPlaceAsync` | internal static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:416` | `WeaponSwapper` | método | `MoveIntoSlotAsync` | internal static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:437` | `WeaponSwapper` | método | `DescribeAddress` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:455` | `WeaponSwapper` | método | `ResolveOwnerLabel` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:474` | `WeaponSwapper` | método | `SyncBotBetweenSwaps` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:484` | `WeaponSwapper` | método | `WaitForIsChangingWeaponAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:486` | `WeaponSwapper` | campo | `maxWaitMs` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:487` | `WeaponSwapper` | campo | `pollIntervalMs` | const | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:505` | `WeaponSwapper` | método | `FinalizeWeaponSwapAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:523` | `WeaponSwapper` | método | `BotHasGoodPenWeapon` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:543` | `WeaponSwapper` | método | `StripValuableModsBeforeDiscardAsync` | private static async | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:630` | `WeaponSwapper` | método | `GatherPostSwapWeapons` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:651` | `WeaponSwapper` | método | `CombineAmmoPools` | private static | O07 §doc |
| `Orbit/Looting/WeaponSwap/WeaponSwapper.cs:659` | `WeaponSwapper` | método | `CollectBotInventoryAmmoPool` | private static | O07 §doc |
