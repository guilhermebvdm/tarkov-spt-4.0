# Graph Report - modded  (2026-11-02)

## Corpus Check
- 14 files · ~5,311 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 176 nodes · 277 edges · 14 communities (12 shown, 1 thin omitted)
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 12 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `91d457cf`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Awake
- ItemUiContextPatch
- Plugin
- .Prefix
- Settings
- BeltSlot.Patches
- UI_Mappings
- .Prefix
- InventoryControllerPatch
- InventoryScreenPatch
- .PostFix
- .Prefix
- BeltSlot

## God Nodes (most connected - your core abstractions)
1. `Plugin` - 39 edges
2. `UI_Mappings` - 21 edges
3. `BeltSlot.Patches` - 10 edges
4. `ContainersPanelPatch` - 6 edges
5. `InventoryScreenPatch` - 6 edges
6. `Settings` - 5 edges
7. `ContainersPanelPatch2` - 5 edges
8. `MainMenuControllerClassPatch` - 5 edges
9. `ComplexStashPanelPatch` - 5 edges
10. `ComplexStashPanelPatch2` - 5 edges

## Surprising Connections (you probably didn't know these)
- `Plugin` --references--> `UI_Mappings`  [EXTRACTED]
  mods/BeltSlot/modded/Plugin.cs → mods/BeltSlot/modded/Helpers/UI Mappings.cs

## Import Cycles
- None detected.

## Communities (14 total, 1 thin omitted)

### Community 0 - ".Awake"
Cohesion: 0.11
Nodes (15): ComplexStashPanel, ItemView, ModulePatch, ComplexStashPanelPatch, ComplexStashPanelPatch2, ContainersPanelPatch, ContainersPanelPatch2, ItemViewPatch (+7 more)

### Community 1 - "ItemUiContextPatch"
Cohesion: 0.29
Nodes (4): ItemUiContext, ItemUiContextPatch, MethodBase, PatchPostfix

### Community 2 - "Plugin"
Cohesion: 0.11
Nodes (17): BaseUnityPlugin, CurrentScreenSingletonClass, EEftScreenType, HashSet, ManualLogSource, Plugin, Instance, Log (+9 more)

### Community 3 - ".Prefix"
Cohesion: 0.40
Nodes (4): ContainersPanel, EquipmentSlot, PatchPrefix, SlotView

### Community 4 - "Settings"
Cohesion: 0.20
Nodes (8): ConfigEntry, ConfigFile, BeltSlot.Helpers, BeltSlotLocationOption, AbovePockets, BelowPockets, Settings, BeltSlotLocation

### Community 6 - "BeltSlot.Patches"
Cohesion: 0.11
Nodes (10): BeltSlot.Patches, BeltSlot, EquipmentBuildsScreenPatch, EquipmentBuildsScreen, MethodBase, PatchPostfix, InventoryEquipmentPatch, InventoryEquipment (+2 more)

### Community 7 - "UI_Mappings"
Cohesion: 0.18
Nodes (11): UI_Mappings, CommonUI, EquipmentBuildsScreen, GameObject, InventoryScreen, Slot, SlotView, MatchmakerInsuranceScreen (+3 more)

### Community 11 - ".Prefix"
Cohesion: 0.20
Nodes (7): GetPrioritizedContainersPatch, IContainer, IEnumerable, InventoryEquipment, Item, MethodBase, PatchPrefix

### Community 13 - "InventoryControllerPatch"
Cohesion: 0.25
Nodes (5): Inventory, InventoryController, InventoryControllerPatch, MethodBase, PatchPrefix

### Community 14 - "InventoryScreenPatch"
Cohesion: 0.25
Nodes (5): InventoryScreenPatch, InventoryScreen, MethodBase, PatchPostfix, PatchPrefix

### Community 17 - ".Prefix"
Cohesion: 0.20
Nodes (7): GetPrioritizedContainersPackNStrapPatch, IContainer, IEnumerable, InventoryEquipment, Item, MethodBase, PatchPrefix

### Community 19 - "BeltSlot"
Cohesion: 0.67
Nodes (3): BeltSlot, netstandard2.1, Microsoft.NET.Sdk

## Knowledge Gaps
- **9 isolated node(s):** `netstandard2.1`, `Microsoft.NET.Sdk`, `AbovePockets`, `BelowPockets`, `BeltSlotLocation` (+4 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 71 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **1 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Plugin` connect `Plugin` to `.Awake`, `BeltSlot.Patches`, `UI_Mappings`?**
  _High betweenness centrality (0.383) - this node is a cross-community bridge._
- **Why does `UI_Mappings` connect `UI_Mappings` to `.Awake`, `Plugin`, `Settings`?**
  _High betweenness centrality (0.222) - this node is a cross-community bridge._
- **Why does `GetPrioritizedContainersPatch` connect `.Prefix` to `.Awake`?**
  _High betweenness centrality (0.099) - this node is a cross-community bridge._
- **What connects `netstandard2.1`, `Microsoft.NET.Sdk`, `AbovePockets` to the rest of the system?**
  _9 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `.Awake` be split into smaller, more focused modules?**
  _Cohesion score 0.11264367816091954 - nodes in this community are weakly interconnected._
- **Should `Plugin` be split into smaller, more focused modules?**
  _Cohesion score 0.10526315789473684 - nodes in this community are weakly interconnected._
- **Should `BeltSlot.Patches` be split into smaller, more focused modules?**
  _Cohesion score 0.1111111111111111 - nodes in this community are weakly interconnected._