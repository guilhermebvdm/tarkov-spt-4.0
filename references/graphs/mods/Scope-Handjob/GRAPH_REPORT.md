# Graph Report - modded  (2026-12-05)

## Corpus Check
- 25 files · ~51,316 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 2 file(s) not represented in the graph (top: (none) 1, .Config 1)

## Summary
- 487 nodes · 1437 edges · 13 communities (9 shown, 4 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 139 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `129557ab`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- HandDriver
- ScopeTargets
- HandRig
- Patches
- FirearmController
- ScopeHandjob
- SavedPose
- HandDriver.FilterZoomCore
- Vector3
- ScopeScreens
- ShakeMoment
- ScopeHandjob.csproj

## God Nodes (most connected - your core abstractions)
1. `HandDriver` - 178 edges
2. `HandRig` - 42 edges
3. `ScopeTargets` - 42 edges
4. `ScopeTarget` - 33 edges
5. `ScopeHandjob` - 22 edges
6. `Patches` - 20 edges
7. `Hinge` - 18 edges
8. `StanceSupport` - 18 edges
9. `Settings` - 17 edges
10. `ScopeScreens` - 16 edges

## Surprising Connections (you probably didn't know these)
- `HandDriver` --references--> `GripPlan`  [EXTRACTED]
  mods/Scope-Handjob/modded/source/src/Canted.cs → mods/Scope-Handjob/modded/source/src/GripPlan.cs
- `HandDriver` --defines--> `CommandsWaiting`  [EXTRACTED]
  mods/Scope-Handjob/modded/source/src/Canted.cs → mods/Scope-Handjob/modded/source/src/HandDriver.Grip.cs
- `HandDriver` --defines--> `EditingNow`  [EXTRACTED]
  mods/Scope-Handjob/modded/source/src/Canted.cs → mods/Scope-Handjob/modded/source/src/HandDriver.Grip.cs
- `HandDriver` --defines--> `Smarter`  [EXTRACTED]
  mods/Scope-Handjob/modded/source/src/Canted.cs → mods/Scope-Handjob/modded/source/src/HandDriver.Grip.cs
- `HandDriver` --defines--> `TuningHold`  [EXTRACTED]
  mods/Scope-Handjob/modded/source/src/Canted.cs → mods/Scope-Handjob/modded/source/src/HandDriver.Grip.cs

## Import Cycles
- None detected.

## Communities (13 total, 4 thin omitted)

### Community 0 - "HandDriver"
Cohesion: 0.05
Nodes (14): HandDriver, CommandsWaiting, EditingNow, Smarter, TuningHold, Busy, Phase, Act (+6 more)

### Community 1 - "ScopeTargets"
Cohesion: 0.08
Nodes (8): LensDarken, ScopeTarget, Alive, AwayCenter, Center, EndCenter, HomeCenter, ScopeTargets

### Community 2 - "HandRig"
Cohesion: 0.07
Nodes (14): GripPlan, Axis, Centre, Twists, Finger, Knuckle, Tip, HandRig (+6 more)

### Community 3 - "Patches"
Cohesion: 0.06
Nodes (9): HeldRequest, Patches, Plugin, Settings, Active, HandToUse, Hardcore, HoldSeconds (+1 more)

### Community 4 - "FirearmController"
Cohesion: 0.10
Nodes (10): Waiting, StanceSupport, Controller, Handler, Lowered, Lowering, State, Lowered (+2 more)

### Community 5 - "ScopeHandjob"
Cohesion: 0.12
Nodes (6): ScopeHandjob, PartKind, Button, Knob, Lever, Magnifier

### Community 6 - "SavedPose"
Cohesion: 0.08
Nodes (28): PoseFile, PoseStore, Count, Data, SavedPose, Axis, Face, Follow (+20 more)

### Community 8 - "Vector3"
Cohesion: 0.16
Nodes (6): Hinge, MeshGeometry, MeshReader, WeaponPoints, PoseFrame, Motion

### Community 10 - "ShakeMoment"
Cohesion: 0.33
Nodes (6): ShakeMoment, BackOnGrip, LeaveGrip, LeaveScope, OnScope, Press

## Knowledge Gaps
- **69 isolated node(s):** `net472`, `Microsoft.NET.Sdk`, `Twists`, `Centre`, `Axis` (+64 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 99 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **4 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `HandDriver` connect `HandDriver` to `ScopeTargets`, `HandRig`, `Patches`, `FirearmController`, `ScopeHandjob`, `SavedPose`, `HandDriver.FilterZoomCore`, `Vector3`, `ShakeMoment`?**
  _High betweenness centrality (0.572) - this node is a cross-community bridge._
- **What connects `net472`, `Microsoft.NET.Sdk`, `Twists` to the rest of the system?**
  _69 weakly-connected nodes found - possible missing edges._
- **Should `HandDriver` be split into smaller, more focused modules?**
  _Cohesion score 0.054385964912280704 - nodes in this community are weakly interconnected._
- **Why does `HandRig` connect `HandRig` to `HandDriver`, `ScopeTargets`, `ScopeHandjob`, `SavedPose`, `Vector3`?**
  _High betweenness centrality (0.094) - this node is a cross-community bridge._
- **Should `ScopeTargets` be split into smaller, more focused modules?**
  _Cohesion score 0.08298368298368299 - nodes in this community are weakly interconnected._
- **Why does `ScopeTarget` connect `ScopeTargets` to `HandDriver`, `HandRig`, `ScopeHandjob`, `SavedPose`, `Vector3`?**
  _High betweenness centrality (0.093) - this node is a cross-community bridge._
- **Should `HandRig` be split into smaller, more focused modules?**
  _Cohesion score 0.06578947368421052 - nodes in this community are weakly interconnected._