# Graph Report - modded  (2026-10-26)

## Corpus Check
- 44 files · ~19,549 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 646 nodes · 1201 edges · 34 communities (33 shown, 1 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 120 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `57556c73`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- LootingInventoryController
- BotLog
- LootFinder
- LootingAction
- LootingBots.Utilities
- EquipmentType
- ModMetadata
- LootUtils
- BotType
- LootingBrain
- LootingLayer
- LogLevel
- LootingBots
- ActiveBotCache
- LootingBotsInterop
- CanEquipEquipmentType
- External
- Log
- OnAirdropLandedPatch
- LootingBots.csproj
- ActiveLootCache
- .PatchPostfix
- .DrawSphere
- .GetClosestPlayer
- .PatchPrefix
- LootDataHaveActionsPatch
- LootDataSetTargetLootClusterPatch
- PeacefulLogic
- .Postfix
- LootingBotsServerMod.csproj
- ColliderDistanceComparer
- .PatchPrefix
- ModulePatch
- .UpdatePricesAsync

## God Nodes (most connected - your core abstractions)
1. `LootingBrain` - 51 edges
2. `LootingInventoryController` - 45 edges
3. `LootFinder` - 38 edges
4. `EquipmentType` - 31 edges
5. `BotLog` - 30 edges
6. `LootingBots.Utilities` - 27 edges
7. `EquipmentTypeUtils` - 26 edges
8. `BotType` - 21 edges
9. `LootingAction` - 19 edges
10. `ModMetadata` - 17 edges

## Surprising Connections (you probably didn't know these)
- `ItemAppraiser` --references--> `Log`  [EXTRACTED]
  mods/SPT-LootingBots/modded/LootingBots/Components/ItemAppraiser.cs → mods/SPT-LootingBots/modded/LootingBots/Utilities/Log.cs
- `LootFinder` --references--> `LootingBrain`  [EXTRACTED]
  mods/SPT-LootingBots/modded/LootingBots/Components/LootFinder.cs → mods/SPT-LootingBots/modded/LootingBots/Components/LootingBrain.cs
- `LootFinder` --references--> `BotLog`  [EXTRACTED]
  mods/SPT-LootingBots/modded/LootingBots/Components/LootFinder.cs → mods/SPT-LootingBots/modded/LootingBots/Utilities/Log.cs
- `LootingLayer` --references--> `LootFinder`  [EXTRACTED]
  mods/SPT-LootingBots/modded/LootingBots/LootingLayer.cs → mods/SPT-LootingBots/modded/LootingBots/Components/LootFinder.cs
- `LootingBrain` --references--> `Item`  [EXTRACTED]
  mods/SPT-LootingBots/modded/LootingBots/Components/LootingBrain.cs → mods/SPT-LootingBots/modded/LootingBots/Components/LootFinder.cs

## Import Cycles
- None detected.

## Communities (34 total, 1 thin omitted)

### Community 0 - "LootingInventoryController"
Cohesion: 0.08
Nodes (27): AmmoItemClass, ArmorComponent, ArmoredEquipmentItemClass, HandbookData, IHandsController, Dictionary, Stopwatch, ItemAppraiser (+19 more)

### Community 1 - "BotLog"
Cohesion: 0.08
Nodes (32): Callback, EInteractionType, InventoryControllerResultStruct, IResult, CancellationToken, Task, CancellationToken, Task (+24 more)

### Community 2 - "LootFinder"
Cohesion: 0.06
Nodes (29): ArrayPool, BotOwner, CancellationToken, CancellationTokenSource, Collider, DamageInfoStruct, InteractableObject, LootableContainer (+21 more)

### Community 3 - "LootingAction"
Cohesion: 0.06
Nodes (23): CancellationToken, Item, Task, LootingAction, Item, NetWorthDelta, Item, ItemAddress (+15 more)

### Community 4 - "LootingBots.Utilities"
Cohesion: 0.08
Nodes (15): LootingBots.Utilities, LootingBots.Components, LootingBots.Patches, LootingBots.Actions, LootingBots.Logic, LootingBots, PathExtensions, StringBuilder (+7 more)

### Community 5 - "EquipmentType"
Cohesion: 0.10
Nodes (16): Item, EquipmentType, All, Armband, ArmoredRig, ArmorPlate, Backpack, Chest (+8 more)

### Community 6 - "ModMetadata"
Cohesion: 0.05
Nodes (34): AbstractModMetadata, BotConfig, ConfigServer, LootingBotsServerMod, LootingBotsServerMod.Models, DatabaseServer, IOnLoad, ISptLogger (+26 more)

### Community 7 - "LootUtils"
Cohesion: 0.11
Nodes (14): FieldRef, KeyComponent, EquipmentSlot, InteractableObject, InventoryController, InventoryEquipment, Item, List (+6 more)

### Community 8 - "BotType"
Cohesion: 0.11
Nodes (14): WildSpawnType, BotType, All, Bloodhound, Boss, Cultist, Follower, None (+6 more)

### Community 9 - "LootingBrain"
Cohesion: 0.12
Nodes (17): HashSet, BotOwner, CancellationTokenSource, InteractableObject, List, Stopwatch, Vector3, LootingBrain (+9 more)

### Community 10 - "LootingLayer"
Cohesion: 0.14
Nodes (4): CustomLayer, Action, StringBuilder, LootingLayer

### Community 11 - "LogLevel"
Cohesion: 0.17
Nodes (9): BotOwner, LogLevel, All, Debug, Error, Info, None, Warning (+1 more)

### Community 12 - "LootingBots"
Cohesion: 0.22
Nodes (9): BaseUnityPlugin, ConfigEntryBase&gt;, Func, ConfigurationManagerAttributes, ConfigEntry, ItemAppraiser, LootingBots, ItemAppraiser (+1 more)

### Community 13 - "ActiveBotCache"
Cohesion: 0.22
Nodes (6): BotOwner, List, ActiveBotCache, IsAbleToCache, IsCacheActive, IsOverCapacity

### Community 14 - "LootingBotsInterop"
Cohesion: 0.27
Nodes (5): BotOwner, LootingBotsInterop, LootItem, MethodInfo, Type

### Community 15 - "CanEquipEquipmentType"
Cohesion: 0.15
Nodes (13): CanEquipEquipmentType, All, Armband, ArmoredRig, Backpack, Chest, Earpiece, Eyewear (+5 more)

### Community 16 - "External"
Cohesion: 0.44
Nodes (3): ConditionalWeakTable, BotOwner, External

### Community 17 - "Log"
Cohesion: 0.20
Nodes (7): ConfigEntry, Log, DebugEnabled, ErrorEnabled, InfoEnabled, WarningEnabled, ManualLogSource

### Community 18 - "OnAirdropLandedPatch"
Cohesion: 0.25
Nodes (6): AirdropLogicClass, Action, LootableContainer, MethodBase, PatchPostfix, OnAirdropLandedPatch

### Community 19 - "LootingBots.csproj"
Cohesion: 0.22
Nodes (8): netstandard2.1, Microsoft.NET.Sdk, BepInEx.Core (5.*), Microsoft.CodeAnalysis.NetAnalyzers (10.0.*-*), Microsoft.Unity.Analyzers (1.25.*-*), Microsoft.VisualStudio.Threading.Analyzers (17.14.*-*), RoR2.BepInEx.Analyzers (1.0.*-*), UnityEngine.Modules (2022.3.43)

### Community 20 - "ActiveLootCache"
Cohesion: 0.25
Nodes (7): BotOwner, Dictionary, IPlayer, List, ActiveLootCache, ActiveLoot, ActivePlayers

### Community 21 - ".PatchPostfix"
Cohesion: 0.25
Nodes (6): BotDifficultySettingsClass, BotLocationModifier, MethodBase, PatchPostfix, WildSpawnType, EnableWeaponSwitchingPatch

### Community 22 - ".DrawSphere"
Cohesion: 0.25
Nodes (6): Color, GameObject, Collider, Vector3, GameObjectHelper, Renderer

### Community 23 - ".GetClosestPlayer"
Cohesion: 0.29
Nodes (5): BotOwner, IEnumerable, IPlayer, Item, LootingBotsExtensions

### Community 24 - ".PatchPrefix"
Cohesion: 0.25
Nodes (3): MethodBase, PatchPrefix, CleanCacheOnRaidEndPatch

### Community 25 - "LootDataHaveActionsPatch"
Cohesion: 0.25
Nodes (5): CodeInstruction, IEnumerable, MethodBase, PatchTranspiler, LootDataHaveActionsPatch

### Community 26 - "LootDataSetTargetLootClusterPatch"
Cohesion: 0.25
Nodes (5): CodeInstruction, IEnumerable, MethodBase, PatchTranspiler, LootDataSetTargetLootClusterPatch

### Community 27 - "PeacefulLogic"
Cohesion: 0.29
Nodes (5): CustomLogic, ActionData, BotOwner, PeacefulLogic, PeacefulNodeClass

### Community 28 - ".Postfix"
Cohesion: 0.29
Nodes (6): EBodyPart, EDamageType, LocalPlayer, DamageInfoStruct, IPlayer, PatchPostfix

### Community 29 - "LootingBotsServerMod.csproj"
Cohesion: 0.29
Nodes (5): net9.0, Microsoft.NET.Sdk, SPTarkov.Common (4.0.0), SPTarkov.DI (4.0.0), SPTarkov.Server.Core (4.0.0)

### Community 30 - "ColliderDistanceComparer"
Cohesion: 0.40
Nodes (4): IComparer, Collider, Vector3, ColliderDistanceComparer

### Community 31 - ".PatchPrefix"
Cohesion: 0.33
Nodes (4): BotOwner, MethodBase, PatchPrefix, RemoveLootingBrainPatch

### Community 32 - "ModulePatch"
Cohesion: 0.40
Nodes (3): MethodBase, InvokeOnKillPatch, ModulePatch

## Knowledge Gaps
- **115 isolated node(s):** `net9.0`, `SPTarkov.Common (4.0.0)`, `SPTarkov.DI (4.0.0)`, `SPTarkov.Server.Core (4.0.0)`, `Microsoft.NET.Sdk` (+110 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 265 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **1 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `LootingBots.Utilities` connect `LootingBots.Utilities` to `LootFinder`, `EquipmentType`, `LootUtils`, `LogLevel`, `ActiveBotCache`, `ActiveLootCache`, `.DrawSphere`, `ColliderDistanceComparer`?**
  _High betweenness centrality (0.198) - this node is a cross-community bridge._
- **Why does `LootingBrain` connect `LootingBrain` to `LootingInventoryController`, `BotLog`, `LootFinder`, `LootingBots.Utilities`, `BotType`, `LootingLayer`, `ActiveBotCache`, `External`, `.PatchPrefix`?**
  _High betweenness centrality (0.170) - this node is a cross-community bridge._
- **Why does `BotLog` connect `BotLog` to `LootingInventoryController`, `LootFinder`, `LootingBrain`, `LogLevel`, `External`, `Log`?**
  _High betweenness centrality (0.132) - this node is a cross-community bridge._
- **What connects `net9.0`, `SPTarkov.Common (4.0.0)`, `SPTarkov.DI (4.0.0)` to the rest of the system?**
  _115 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `LootingInventoryController` be split into smaller, more focused modules?**
  _Cohesion score 0.07814207650273224 - nodes in this community are weakly interconnected._
- **Should `BotLog` be split into smaller, more focused modules?**
  _Cohesion score 0.0768361581920904 - nodes in this community are weakly interconnected._
- **Should `LootFinder` be split into smaller, more focused modules?**
  _Cohesion score 0.05723905723905724 - nodes in this community are weakly interconnected._