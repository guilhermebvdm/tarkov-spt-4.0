# Graph Report - modded  (2026-12-08)

## Corpus Check
- 9 files · ~2,603 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 2 file(s) not represented in the graph (top: (none) 2)

## Summary
- 92 nodes · 150 edges · 9 communities (2 shown, 7 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 3 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e7ec5097`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Patch_Door_KickOpen.cs
- Plugin
- PhysicalDoor
- RaycastBreacher
- doordash
- ConfigurationManagerAttributes

## God Nodes (most connected - your core abstractions)
1. `PhysicalDoor` - 15 edges
2. `RaycastBreacher` - 13 edges
3. `PlayerDamager` - 10 edges
4. `Plugin` - 7 edges
5. `doordash` - 6 edges
6. `ConfigurationManagerAttributes` - 5 edges
7. `Patch_Door_KickOpen` - 5 edges
8. `Patch_GameWorld_OnGameStarted` - 5 edges
9. `tarkin.doordash` - 4 edges
10. `tarkin.doordash.Patches` - 3 edges

## Surprising Connections (you probably didn't know these)
- `PhysicalDoor` --references--> `PlayerDamager`  [EXTRACTED]
  mods/spt-doordash/modded/PhysicalDoor.cs → mods/spt-doordash/modded/PlayerDamager.cs

## Import Cycles
- None detected.

## Communities (9 total, 7 thin omitted)

### Community 1 - "Plugin"
Cohesion: 0.15
Nodes (3): Patch_Door_KickOpen, Patch_GameWorld_OnGameStarted, Plugin

### Community 4 - "doordash"
Cohesion: 0.29
Nodes (7): doordash, net472, BepInEx.Core (5.4.21), BepInEx.PluginInfoProps (2.1.0), Microsoft.Unity.Analyzers (1.23.0), UnityEngine.Modules (2022.3.43), Microsoft.NET.Sdk

## Knowledge Gaps
- **6 isolated node(s):** `net472`, `BepInEx.Core (5.4.21)`, `BepInEx.PluginInfoProps (2.1.0)`, `UnityEngine.Modules (2022.3.43)`, `Microsoft.Unity.Analyzers (1.23.0)` (+1 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 32 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **7 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `RaycastBreacher` connect `RaycastBreacher` to `Patch_Door_KickOpen.cs`, `Plugin`, `PhysicalDoor`?**
  _High betweenness centrality (0.244) - this node is a cross-community bridge._
- **What connects `net472`, `BepInEx.Core (5.4.21)`, `BepInEx.PluginInfoProps (2.1.0)` to the rest of the system?**
  _6 weakly-connected nodes found - possible missing edges._
- **Why does `PhysicalDoor` connect `PhysicalDoor` to `Patch_Door_KickOpen.cs`, `RaycastBreacher`?**
  _High betweenness centrality (0.197) - this node is a cross-community bridge._
- **Why does `PlayerDamager` connect `PhysicalDoor` to `Patch_Door_KickOpen.cs`, `PlayerDamager.Hit`, `PlayerDamager.Hit`?**
  _High betweenness centrality (0.121) - this node is a cross-community bridge._