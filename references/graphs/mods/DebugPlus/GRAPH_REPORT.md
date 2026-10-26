# Graph Report - modded  (2026-09-24)

## Corpus Check
- 26 files · ~5,232 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 243 nodes · 400 edges · 15 communities (13 shown, 2 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 24 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `5a5549df`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Awake
- DebugPlusConfig
- Plugin
- DebugPlus.Config
- SpawnPointDebug
- LogInfoPatches.cs
- PlayerComponent
- .CheckEftVersion
- LogExceptionPatches.cs
- OverlayProvider
- DebugPlus.Patches
- JsonLocationEntry
- JsonHelper
- .SingleDebug
- DebugPlus.csproj

## God Nodes (most connected - your core abstractions)
1. `DebugPlusConfig` - 27 edges
2. `SpawnPointDebug` - 15 edges
3. `DebugPlus.Config` - 13 edges
4. `OverlayProvider` - 13 edges
5. `PlayerComponent` - 12 edges
6. `DebugPlus.Utils` - 10 edges
7. `DoorDebug` - 9 edges
8. `ConfigurationManagerAttributes` - 9 edges
9. `DebugPlus.Patches` - 8 edges
10. `OverlayContentBuilder` - 8 edges

## Surprising Connections (you probably didn't know these)
- `PlayerComponent` --references--> `WeaponAnimEventsQueueDebug`  [EXTRACTED]
  mods/DebugPlus/modded/DebugPlus/Components/PlayerComponent.cs → mods/DebugPlus/modded/DebugPlus/Config/DebugPlusConfig.cs
- `LocationsJson` --references--> `JsonLocationEntry`  [EXTRACTED]
  mods/DebugPlus/modded/DebugPlus/Utils/Json/LocationsJson.cs → mods/DebugPlus/modded/DebugPlus/Utils/Json/JsonLocationEntry.cs

## Import Cycles
- None detected.

## Communities (15 total, 2 thin omitted)

### Community 0 - ".Awake"
Cohesion: 0.08
Nodes (21): MethodBase, PatchPostfix, AfterApplicationLoadedPatch, MethodBase, Object, PatchPostfix, LogErrorFormatObjPatch, LogErrorFormatPatch (+13 more)

### Community 1 - "DebugPlusConfig"
Cohesion: 0.10
Nodes (23): ConfigEntry, CustomHotkeyDrawerFunc, Func, ConfigurationManagerAttributes, ConfigEntryBase, ConfigFile, List, DebugPlusConfig (+15 more)

### Community 2 - "Plugin"
Cohesion: 0.08
Nodes (19): AsyncCommand, BaseUnityPlugin, DebugPlus.ConsoleCommands, DrakiaXYZ.VersionChecker, DebugPlus, Task, ReloadFromServerAsync, ArgumentsValue (+11 more)

### Community 3 - "DebugPlus.Config"
Cohesion: 0.13
Nodes (9): DebugPlus.Config, DebugPlus.Components, DebugPlus.Utils, List, DoorDebug, Color, OverlayContentBuilder, StringBuilder (+1 more)

### Community 4 - "SpawnPointDebug"
Cohesion: 0.20
Nodes (10): BotZone, Color, List, SpawnPointDebug, SpawnPointInfo, EventArgs, GameObject, ISpawnPoint (+2 more)

### Community 5 - "LogInfoPatches.cs"
Cohesion: 0.18
Nodes (7): MethodBase, Object, PatchPostfix, LogFormatObjPatch, LogFormatPatch, LogObjPatch, LogPatch

### Community 6 - "PlayerComponent"
Cohesion: 0.21
Nodes (9): PlayerComponent, WeaponAnimEventsQueueDebug, PatchPrefix, GameWorld, MalfunctionDebug, MonoBehaviour, Player, WeaponDurabilityDebug (+1 more)

### Community 7 - ".CheckEftVersion"
Cohesion: 0.18
Nodes (10): Attribute, ConfigEntryBase&gt;, ConfigEntryBase, ConfigFile, CustomHotkeyDrawerFunc, Func, ManualLogSource, ConfigurationManagerAttributes (+2 more)

### Community 8 - "LogExceptionPatches.cs"
Cohesion: 0.24
Nodes (6): MethodBase, Object, PatchPostfix, LogExceptionContextPatch, LogExceptionPatch, Exception

### Community 9 - "OverlayProvider"
Cohesion: 0.25
Nodes (6): Func, Vector3, OverlayProvider, GUIContent, GUIStyle, Rect

### Community 10 - "DebugPlus.Patches"
Cohesion: 0.20
Nodes (6): ActiveHealthController, DebugPlus.Patches, MethodBase, PatchPrefix, GodModePatch, FieldInfo

### Community 11 - "JsonLocationEntry"
Cohesion: 0.25
Nodes (6): Color, Vector3, JsonLocationEntry, LocationsJson, Dictionary, PrimitiveType

### Community 13 - ".SingleDebug"
Cohesion: 0.40
Nodes (3): Func, Utils, IEnumerable

## Knowledge Gaps
- **23 isolated node(s):** `UnityInfoLogging`, `UnityWarningLogging`, `UnityErrorLogging`, `UnityExceptionLogging`, `GodMode` (+18 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 78 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **2 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `DebugPlus.Config` connect `DebugPlus.Config` to `.Awake`, `Plugin`, `LogInfoPatches.cs`, `LogExceptionPatches.cs`, `DebugPlus.Patches`?**
  _High betweenness centrality (0.173) - this node is a cross-community bridge._
- **Why does `DebugPlusConfig` connect `DebugPlusConfig` to `DebugPlus.Config`, `PlayerComponent`?**
  _High betweenness centrality (0.153) - this node is a cross-community bridge._
- **Why does `SpawnPointDebug` connect `SpawnPointDebug` to `DebugPlus.Config`, `PlayerComponent`?**
  _High betweenness centrality (0.119) - this node is a cross-community bridge._
- **What connects `UnityInfoLogging`, `UnityWarningLogging`, `UnityErrorLogging` to the rest of the system?**
  _23 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `.Awake` be split into smaller, more focused modules?**
  _Cohesion score 0.08181818181818182 - nodes in this community are weakly interconnected._
- **Should `DebugPlusConfig` be split into smaller, more focused modules?**
  _Cohesion score 0.10114942528735632 - nodes in this community are weakly interconnected._
- **Should `Plugin` be split into smaller, more focused modules?**
  _Cohesion score 0.0812807881773399 - nodes in this community are weakly interconnected._