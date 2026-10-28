# Graph Report - SPT-Waypoints-1.8.2  (2026-10-27)

## Corpus Check
- 19 files · ~7,558 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 167 nodes · 231 edges · 15 communities
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 8 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `57556c73`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- NavMeshDebugComponent
- .Awake
- DoorLinkPatch
- .ValidateDependencies
- DrakiaXYZ.Waypoints.Patches
- .drawSphere
- BotZoneDebugComponent
- TarkovVersion
- PerfTimingPatch
- WaypointPatch
- SwitchDoorBlockerPatch
- DrakiaXYZ-Waypoints

## God Nodes (most connected - your core abstractions)
1. `BotZoneDebugComponent` - 14 edges
2. `DoorLinkPatch` - 11 edges
3. `NavMeshDebugComponent` - 10 edges
4. `DrakiaXYZ.Waypoints.Patches` - 8 edges
5. `DrakiaXYZ.Waypoints.Helpers` - 6 edges
6. `Settings` - 6 edges
7. `WaypointPatch` - 6 edges
8. `TarkovVersion` - 6 edges
9. `ConfigurationManagerAttributes` - 5 edges
10. `DebugPatch` - 5 edges

## Surprising Connections (you probably didn't know these)
- `BotZoneDebugComponent` --implements--> `IDisposable`  [EXTRACTED]
  references/SPT-Waypoints-1.8.2/Components/BotZoneDebugComponent.cs →   _Bridges community 6 → community 0_
- `DoorLinkPatch` --inherits--> `ModulePatch`  [EXTRACTED]
  references/SPT-Waypoints-1.8.2/Patches/DoorLinkPatch.cs →   _Bridges community 1 → community 2_
- `ExfilDoorBlockerPatch` --inherits--> `ModulePatch`  [EXTRACTED]
  references/SPT-Waypoints-1.8.2/Patches/ExfilDoorBlockerPatch.cs →   _Bridges community 1 → community 4_
- `SwitchDoorBlockerPatch` --inherits--> `ModulePatch`  [EXTRACTED]
  references/SPT-Waypoints-1.8.2/Patches/SwitchDoorBlockerPatch.cs →   _Bridges community 1 → community 10_
- `WaypointPatch` --inherits--> `ModulePatch`  [EXTRACTED]
  references/SPT-Waypoints-1.8.2/Patches/WaypointPatch.cs →   _Bridges community 1 → community 9_

## Import Cycles
- None detected.

## Communities (15 total, 0 thin omitted)

### Community 0 - "NavMeshDebugComponent"
Cohesion: 0.13
Nodes (12): List, Object, NavMeshDebugComponent, ConfigEntry, EventArgs, Settings, IDisposable, MeshFilter (+4 more)

### Community 1 - ".Awake"
Cohesion: 0.10
Nodes (13): EDoorState, ConfigFile, ModulePatch, MethodBase, DebugPatch, MethodBase, NavMeshDoorLink, PatchPrefix (+5 more)

### Community 2 - "DoorLinkPatch"
Cohesion: 0.24
Nodes (10): AICoversData, AIDoorsHolder, Door, BotsController, MethodBase, NavMeshDoorLink, NavMeshObstacle, PatchPostfix (+2 more)

### Community 3 - ".ValidateDependencies"
Cohesion: 0.13
Nodes (13): ConfigEntryBase&gt;, ConfigurationManagerAttributes, CustomHotkeyDrawerFunc, Func, ConfigEntryBase, ConfigFile, CustomHotkeyDrawerFunc, Func (+5 more)

### Community 4 - "DrakiaXYZ.Waypoints.Patches"
Cohesion: 0.12
Nodes (9): DrakiaXYZ.Waypoints.VersionChecker, DrakiaXYZ.Waypoints.Patches, DrakiaXYZ.Helpers, DrakiaXYZ.Waypoints, ExfiltrationDoor, MethodBase, NavMeshObstacle, PatchPrefix (+1 more)

### Community 5 - ".drawSphere"
Cohesion: 0.17
Nodes (8): Color, DrakiaXYZ.Waypoints.Helpers, DrakiaXYZ.Waypoints.Components, GameObject, Collider, Renderer, Vector3, GameObjectHelper

### Community 6 - "BotZoneDebugComponent"
Cohesion: 0.23
Nodes (7): BotZone, Collider, List, Object, Renderer, BotZoneDebugComponent, SpawnPointMarker

### Community 7 - "TarkovVersion"
Cohesion: 0.18
Nodes (10): Attribute, ConfigEntryBase, ConfigFile, CustomHotkeyDrawerFunc, Func, ManualLogSource, PluginInfo, ConfigurationManagerAttributes (+2 more)

### Community 8 - "PerfTimingPatch"
Cohesion: 0.22
Nodes (7): BaseUnityPlugin, Stopwatch, ManualLogSource, PatchPostfix, PatchPrefix, PerfTimingPatch, WaypointsPlugin

### Community 9 - "WaypointPatch"
Cohesion: 0.22
Nodes (6): GameWorld, BotsController, BotZone, MethodBase, PatchPrefix, WaypointPatch

### Community 10 - "SwitchDoorBlockerPatch"
Cohesion: 0.22
Nodes (6): Collider, MethodBase, NavMeshObstacle, PatchPrefix, SwitchDoorBlockerPatch, Switch

### Community 11 - "DrakiaXYZ-Waypoints"
Cohesion: 0.67
Nodes (3): DrakiaXYZ-Waypoints, netstandard2.1, Microsoft.NET.Sdk

## Knowledge Gaps
- **4 isolated node(s):** `netstandard2.1`, `Microsoft.NET.Sdk`, `BuildVersion`, `DrakiaXYZ.Waypoints`
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 70 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `DoorLinkPatch` connect `DoorLinkPatch` to `.Awake`, `DrakiaXYZ.Waypoints.Patches`?**
  _High betweenness centrality (0.205) - this node is a cross-community bridge._
- **Why does `DebugPatch` connect `.Awake` to `NavMeshDebugComponent`, `.drawSphere`?**
  _High betweenness centrality (0.164) - this node is a cross-community bridge._
- **Why does `BotZoneDebugComponent` connect `BotZoneDebugComponent` to `NavMeshDebugComponent`, `.drawSphere`?**
  _High betweenness centrality (0.140) - this node is a cross-community bridge._
- **What connects `netstandard2.1`, `Microsoft.NET.Sdk`, `BuildVersion` to the rest of the system?**
  _4 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `NavMeshDebugComponent` be split into smaller, more focused modules?**
  _Cohesion score 0.12554112554112554 - nodes in this community are weakly interconnected._
- **Should `.Awake` be split into smaller, more focused modules?**
  _Cohesion score 0.09956709956709957 - nodes in this community are weakly interconnected._
- **Should `.ValidateDependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._