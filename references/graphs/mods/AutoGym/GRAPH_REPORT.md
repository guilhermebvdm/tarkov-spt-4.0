# Graph Report - modded  (2026-10-21)

## Corpus Check
- 3 files · ~1,454 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 49 nodes · 73 edges · 7 communities (6 shown, 1 thin omitted)
- Extraction: 100% EXTRACTED · 0% INFERRED · 0% AMBIGUOUS
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `133ae621`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Capture
- WorkoutGearVisibility
- ShrinkingCircleQtePatch
- WorkoutBodySkinSwap
- Plugin.cs
- Plugin
- AutoGym.csproj

## God Nodes (most connected - your core abstractions)
1. `WorkoutGearVisibility` - 12 edges
2. `ShrinkingCircleQtePatch` - 6 edges
3. `WorkoutBodySkinSwap` - 6 edges
4. `Plugin` - 5 edges
5. `GameObjectVisibilityState` - 5 edges
6. `RendererVisibilityState` - 5 edges
7. `AutoGym` - 2 edges
8. `HideoutPlayerOwnerPrepareWorkoutPatch` - 2 edges
9. `HideoutPlayerOwnerStopWorkoutPatch` - 2 edges
10. `IVisibilityState` - 2 edges

## Surprising Connections (you probably didn't know these)
- `WorkoutGearVisibility` --references--> `IVisibilityState`  [EXTRACTED]
  mods/AutoGym/modded/Plugin.cs →   _Bridges community 1 → community 0_

## Import Cycles
- None detected.

## Communities (7 total, 1 thin omitted)

### Community 0 - ".Capture"
Cohesion: 0.29
Nodes (7): GameObject, HashSet, IVisibilityState, List, GameObjectVisibilityState, RendererVisibilityState, Renderer

### Community 1 - "WorkoutGearVisibility"
Cohesion: 0.31
Nodes (5): Dictionary, EquipmentSlot, IVisibilityState, WorkoutGearVisibility, HideoutPlayerOwner

### Community 2 - "ShrinkingCircleQtePatch"
Cohesion: 0.46
Nodes (4): FieldInfo, ShrinkingCircleQtePatch, Task, ShrinkingCircleQTE

### Community 3 - "WorkoutBodySkinSwap"
Cohesion: 0.32
Nodes (5): GClass1661, PlayerBody, WorkoutBodySkinSwap, HideoutPlayerOwner, Task

### Community 4 - "Plugin.cs"
Cohesion: 0.33
Nodes (3): AutoGym, HideoutPlayerOwnerPrepareWorkoutPatch, HideoutPlayerOwnerStopWorkoutPatch

### Community 5 - "Plugin"
Cohesion: 0.40
Nodes (4): BaseUnityPlugin, ConfigEntry, ManualLogSource, Plugin

## Knowledge Gaps
- **2 isolated node(s):** `netstandard2.1`, `Microsoft.NET.Sdk`
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 14 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **1 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `WorkoutGearVisibility` connect `WorkoutGearVisibility` to `.Capture`, `Plugin.cs`?**
  _High betweenness centrality (0.408) - this node is a cross-community bridge._
- **Why does `ShrinkingCircleQtePatch` connect `ShrinkingCircleQtePatch` to `Plugin.cs`?**
  _High betweenness centrality (0.245) - this node is a cross-community bridge._
- **Why does `Plugin` connect `Plugin` to `Plugin.cs`?**
  _High betweenness centrality (0.151) - this node is a cross-community bridge._
- **What connects `netstandard2.1`, `Microsoft.NET.Sdk` to the rest of the system?**
  _2 weakly-connected nodes found - possible documentation gaps or missing edges._