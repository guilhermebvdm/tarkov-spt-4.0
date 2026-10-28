# Graph Report - modded  (2026-10-28)

## Corpus Check
- 33 files · ~10,717 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 379 nodes · 657 edges · 20 communities (17 shown, 2 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 18 edges (avg confidence: 0.82)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `c2127c66`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- GameObjectDisablerByPathEditorWindow
- Patch_ObstacleCalculatorModel_DistanceToMainObstacle
- ProceduralLadderBody
- PlayerLadderController
- LadderHandsDiag
- ProxyTransformModifierByPath
- ProceduralGrip
- FikaHandler
- LaddersLoader
- tarkin.ladders.bep
- tarkin.ladders.bep
- .PatchPrefix
- Ladder.cs
- ModulePatch
- Patch_Physical_CanClimb
- LadderEditor
- ladders.shared.editor/package.json
- ladders.shared/package.json
- Patch_GameWorld_OnGameStarted

## God Nodes (most connected - your core abstractions)
1. `LadderHandsDiag` - 39 edges
2. `PlayerLadderController` - 34 edges
3. `Player` - 22 edges
4. `ProceduralLadderBody` - 22 edges
5. `ProceduralGrip` - 21 edges
6. `tarkin.ladders.bep` - 18 edges
7. `GameObjectDisablerByPathEditorWindow` - 16 edges
8. `FikaHandler` - 15 edges
9. `GameObjectDisablerByPath` - 15 edges
10. `ProceduralLadderLimb` - 14 edges

## Surprising Connections (you probably didn't know these)
- `LadderHandsDiag` --references--> `Player`  [EXTRACTED]
  mods/Climbable Ladders/modded/ladders.bep/LadderHandsDiag.cs → mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs
- `PlayerLadderController` --references--> `ProceduralLadderBody`  [EXTRACTED]
  mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs → mods/Climbable Ladders/modded/ladders.bep/ProceduralLadderBody.cs
- `MainPlayerLadderControllerTracker` --references--> `PlayerLadderController`  [EXTRACTED]
  mods/Climbable Ladders/modded/ladders.fika/MainPlayerTracker.cs → mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs
- `ProceduralLadderBody` --references--> `Player`  [EXTRACTED]
  mods/Climbable Ladders/modded/ladders.bep/ProceduralLadderBody.cs → mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs
- `ObservedPlayerLadderController` --references--> `Player`  [EXTRACTED]
  mods/Climbable Ladders/modded/ladders.fika/ObservedPlayerLadderController.cs → mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs

## Import Cycles
- None detected.

## Communities (20 total, 2 thin omitted)

### Community 0 - "GameObjectDisablerByPathEditorWindow"
Cohesion: 0.11
Nodes (18): EditorWindow, GameObject, SerializedProperty, Transform, Vector2, GameObjectDisablerByPathEditorWindow, Dictionary, GameObject (+10 more)

### Community 1 - "Patch_ObstacleCalculatorModel_DistanceToMainObstacle"
Cohesion: 0.22
Nodes (6): MethodBase, PatchPostfix, Patch_ObstacleCalculatorModel_DistanceToMainObstacle, Patch_VaultingComponent, ObstacleCalculatorModel, VaultingComponent

### Community 2 - "ProceduralLadderBody"
Cohesion: 0.06
Nodes (22): AnimationCurve, Transform, Vector3, ProceduralLadderArm, FieldInfo, Quaternion, Vector3, ProceduralLadderBody (+14 more)

### Community 3 - "PlayerLadderController"
Cohesion: 0.08
Nodes (23): CancellationToken, CancellationTokenSource, Dictionary, MethodBase, PatchPrefix, Patch_MoveInputTranslator_TranslateAxes, DamageInfo, EBodyPart (+15 more)

### Community 4 - "LadderHandsDiag"
Cohesion: 0.14
Nodes (10): AbstractHandsController, BindingFlags, EOperationState, Func, FieldInfo, IEnumerator, LadderHandsDiag, HasOld (+2 more)

### Community 5 - "ProxyTransformModifierByPath"
Cohesion: 0.15
Nodes (11): Dictionary, GameObject, Mode, Quaternion, Vector3, Mode, MovePermanent, MoveTemporary (+3 more)

### Community 6 - "ProceduralGrip"
Cohesion: 0.14
Nodes (15): IEnumerable, IWeaponGripPose, List, Quaternion, Transform, Vector3, Finger, Joints (+7 more)

### Community 7 - "FikaHandler"
Cohesion: 0.07
Nodes (21): Action, BaseUnityPlugin, EStateType, FikaNetworkManagerCreatedEvent, IFikaNetworkManager, INetSerializable, NetDataReader, NetDataWriter (+13 more)

### Community 8 - "LaddersLoader"
Cohesion: 0.13
Nodes (10): AssetBundle, IDisposable, Dictionary, GameWorld, LaddersLoader, ManualLogSource, Plugin, Logger (+2 more)

### Community 9 - "tarkin.ladders.bep"
Cohesion: 0.15
Nodes (15): tarkin.ladders.bep, netstandard2.1, Microsoft.Unity.Analyzers (1.23.0), UnityEngine.Modules (2022.3.43), Microsoft.NET.Sdk, tarkin.ladders.fika, netstandard2.1, Microsoft.Unity.Analyzers (1.23.0) (+7 more)

### Community 10 - "tarkin.ladders.bep"
Cohesion: 0.26
Nodes (3): tarkin.ladders.bep, tarkin.ladders.shared, tarkin.ladders.fika

### Community 11 - ".PatchPrefix"
Cohesion: 0.25
Nodes (6): AvailableInteractionState, GamePlayerOwner, IInteractive, MethodBase, PatchPrefix, Patch_InteractionContextHelper_GetAvailableActions

### Community 12 - "Ladder.cs"
Cohesion: 0.16
Nodes (14): BoxCollider, ContextMenu, BuildHierarchyPrefix(), CheckUniqueId(), GameObject, Ladder, Vector3, GenerateUniqueName() (+6 more)

### Community 13 - "ModulePatch"
Cohesion: 0.25
Nodes (5): GameWorld, MethodBase, PatchPostfix, Patch_GameWorld_Dispose, ModulePatch

### Community 14 - "Patch_Physical_CanClimb"
Cohesion: 0.27
Nodes (5): MethodBase, PatchPostfix, Patch_Physical_CanClimb, Patch_Physical_CanVault, Physical

### Community 15 - "LadderEditor"
Cohesion: 0.25
Nodes (4): tarkin.ladders.shared.editor, Editor, SerializedProperty, LadderEditor

### Community 19 - "Patch_GameWorld_OnGameStarted"
Cohesion: 0.29
Nodes (4): GameWorld, MethodBase, PatchPostfix, Patch_GameWorld_OnGameStarted

## Knowledge Gaps
- **34 isolated node(s):** `HasOld`, `IsBarMode`, `Logger`, `Joints`, `IsAlternative` (+29 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 123 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **2 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PlayerLadderController` connect `PlayerLadderController` to `ProceduralLadderBody`, `LadderHandsDiag`, `FikaHandler`, `LaddersLoader`, `tarkin.ladders.bep`, `.PatchPrefix`?**
  _High betweenness centrality (0.230) - this node is a cross-community bridge._
- **Why does `ProceduralLadderBody` connect `ProceduralLadderBody` to `LaddersLoader`, `tarkin.ladders.bep`, `PlayerLadderController`, `ProceduralGrip`?**
  _High betweenness centrality (0.191) - this node is a cross-community bridge._
- **Why does `tarkin.ladders.bep` connect `tarkin.ladders.bep` to `Patch_ObstacleCalculatorModel_DistanceToMainObstacle`, `ProceduralLadderBody`, `PlayerLadderController`, `ProceduralGrip`, `LaddersLoader`, `ModulePatch`, `Patch_Physical_CanClimb`, `Patch_GameWorld_OnGameStarted`?**
  _High betweenness centrality (0.180) - this node is a cross-community bridge._
- **What connects `HasOld`, `IsBarMode`, `Logger` to the rest of the system?**
  _34 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `GameObjectDisablerByPathEditorWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.10606060606060606 - nodes in this community are weakly interconnected._
- **Should `ProceduralLadderBody` be split into smaller, more focused modules?**
  _Cohesion score 0.06028368794326241 - nodes in this community are weakly interconnected._
- **Should `PlayerLadderController` be split into smaller, more focused modules?**
  _Cohesion score 0.07738095238095238 - nodes in this community are weakly interconnected._