# Graph Report - modded  (2026-11-29)

## Corpus Check
- 53 files · ~11,720 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 4 file(s) not represented in the graph (top: (none) 3, .jsonc 1)

## Summary
- 592 nodes · 1271 edges · 29 communities (16 shown, 13 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 81 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `a60cacb3`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- eft
- MethodBase
- BotHuntManager
- FactionService
- Mod.cs
- CustomWildSpawnType
- ZoneDebugComponent
- HuntManager
- MoreBotsCustomBotTypeService
- List
- DifficultyCategoriesReplace
- Faction
- ModMetadata
- BotTypeConfig
- MoreBotsServer
- Plugin.csproj
- Prepatch.csproj
- Plugin.Awake
- StandartBotBrainActivatePatch.PatchPrefix
- FikaInterop
- PatchPostfix
- TarkovInitPatch.PatchPostfix
- FactionRaidEndPatch.PatchPostfix
- MoreBotsPrepatch

## God Nodes (most connected - your core abstractions)
1. `MoreBotsCustomBotTypeService` - 36 edges
2. `FactionService` - 33 edges
3. `DifficultyCategoriesReplace` - 32 edges
4. `CustomWildSpawnType` - 27 edges
5. `BotTypeReplace` - 25 edges
6. `HuntManager` - 23 edges
7. `BotHuntManager` - 23 edges
8. `FactionManager` - 20 edges
9. `ZoneDebugComponent` - 19 edges
10. `LoadoutService` - 19 edges

## Surprising Connections (you probably didn't know these)
- `BotHuntManager` --references--> `HuntManager`  [EXTRACTED]
  mods/MoreBotsAPI/modded/Plugin/Components/BotHuntManager.cs → mods/MoreBotsAPI/modded/Plugin/Components/HuntManager.cs
- `MoreBotsFactionGetRevengesRouter` --references--> `FactionService`  [EXTRACTED]
  mods/MoreBotsAPI/modded/Server/Mod.cs → mods/MoreBotsAPI/modded/Server/Services/FactionService.cs
- `MoreBotsFactionUpdateRevengeRouter` --references--> `FactionService`  [EXTRACTED]
  mods/MoreBotsAPI/modded/Server/Mod.cs → mods/MoreBotsAPI/modded/Server/Services/FactionService.cs
- `MoreBotsGetFactionsRouter` --references--> `FactionService`  [EXTRACTED]
  mods/MoreBotsAPI/modded/Server/Mod.cs → mods/MoreBotsAPI/modded/Server/Services/FactionService.cs
- `MoreBotsSettingsRouter` --references--> `MoreBotsCustomBotTypeService`  [EXTRACTED]
  mods/MoreBotsAPI/modded/Server/Mod.cs → mods/MoreBotsAPI/modded/Server/Services/CustomBotTypeService.cs

## Import Cycles
- None detected.

## Communities (29 total, 13 thin omitted)

### Community 0 - "eft"
Cohesion: 0.08
Nodes (9): MoreBotsAPI.Patches, MoreBotsAPI.Behavior.Actions, MoreBotsAPI.Models, MoreBotsAPI.Interop, MoreBotsAPI.Components, MoreBotsAPI, MoreBotsAPI.Prepatch, MoreBotsAPI.Behavior.Layers (+1 more)

### Community 1 - "MethodBase"
Cohesion: 0.21
Nodes (5): BotsControllerInitPatch, BotsGroupIsPlayerEnemyPatch, FenceLoyaltyWarnPatch, TarkovInitPatch, NewGamePatch

### Community 2 - "BotHuntManager"
Cohesion: 0.06
Nodes (6): GoToCustomAction, HuntRegroupAction, HuntTargetAction, SearchForTargetAction, HuntTargetLayer, BotHuntManager

### Community 3 - "FactionService"
Cohesion: 0.10
Nodes (9): MoreBotsLogger, Faction, BotTypes, Name, RevengeAfterRaids, RevengeRaidAmount, SubFactions, FactionService (+1 more)

### Community 4 - "Mod.cs"
Cohesion: 0.10
Nodes (8): MoreBotsServer, MoreBotsServer.Models, MoreBotsServer.Services, MainConfig, enableDebugLogs, increaseBotCapAmount, MoreBotsLoadOrder, ConfigService

### Community 5 - "CustomWildSpawnType"
Cohesion: 0.07
Nodes (21): UpdateRevengeRequest, RevengeUpdate, WildSpawnTypeExtensions, CustomWildSpawnType, BaseBrain, CountAsBossForStatistics, ExcludedDifficulties, IsBoss (+13 more)

### Community 7 - "HuntManager"
Cohesion: 0.08
Nodes (8): FactionManager, HuntManager, Faction, BotTypes, Name, RevengeAfterRaids, RevengeRaidAmount, SubFactions

### Community 8 - "MoreBotsCustomBotTypeService"
Cohesion: 0.07
Nodes (16): MoreBotsAPI, BotTypeReplace, BotAppearance, BotChances, BotDifficulty, BotExperience, BotGeneration, BotHealth (+8 more)

### Community 9 - "List"
Cohesion: 0.12
Nodes (14): LoadoutInfo, Categories, Equipment, Weapons, LoadoutItem, Chance, Children, Id (+6 more)

### Community 10 - "DifficultyCategoriesReplace"
Cohesion: 0.07
Nodes (15): DifficultyCategoriesReplace, Aiming, Boss, Change, Core, Cover, Grenade, Hearing (+7 more)

### Community 11 - "Faction"
Cohesion: 0.18
Nodes (4): MoreBotsFactionGetRevengesRouter, MoreBotsFactionUpdateRevengeRouter, MoreBotsGetFactionsRouter, MoreBotsSettingsRouter

### Community 12 - "ModMetadata"
Cohesion: 0.13
Nodes (12): ModMetadata, Author, Contributors, Incompatibilities, IsBundleMod, License, ModDependencies, ModGuid (+4 more)

### Community 13 - "BotTypeConfig"
Cohesion: 0.17
Nodes (9): BotTypeConfig, BotType, CurrencyStackSize, Durability, EquipmentFilters, IsBoss, ItemSpawnLimits, MustHaveUniqueName (+1 more)

### Community 14 - "MoreBotsServer"
Cohesion: 0.25
Nodes (8): net9.0, fastJSON5 (1.0.4), SPTarkov.Common (4.0.0), SPTarkov.DI (4.0.0), SPTarkov.Reflection (4.0.0), SPTarkov.Server.Core (4.0.0), Microsoft.NET.Sdk.Web, MoreBotsServer

### Community 21 - "Plugin.Awake"
Cohesion: 0.22
Nodes (4): Plugin, WildSpawnTypeFromIntConverter, CanRead, CanWrite

### Community 23 - "FikaInterop"
Cohesion: 0.20
Nodes (5): FikaInterop, FikaAssembly, FikaBackendUtils, IsClientProperty, IsServerProperty

## Knowledge Gaps
- **98 isolated node(s):** `net471`, `Microsoft.NET.Sdk`, `net471`, `Microsoft.NET.Sdk`, `CanRead` (+93 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 215 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **13 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BotHuntManager` connect `BotHuntManager` to `eft`, `CustomWildSpawnType`, `ZoneDebugComponent`, `HuntManager`, `StandartBotBrainActivatePatch.PatchPrefix`?**
  _High betweenness centrality (0.126) - this node is a cross-community bridge._
- **What connects `net471`, `Microsoft.NET.Sdk`, `net471` to the rest of the system?**
  _98 weakly-connected nodes found - possible missing edges._
- **Should `eft` be split into smaller, more focused modules?**
  _Cohesion score 0.0777489818585709 - nodes in this community are weakly interconnected._
- **Why does `BotTypeReplace` connect `MoreBotsCustomBotTypeService` to `FactionService`, `Mod.cs`, `CustomWildSpawnType`, `List`, `DifficultyCategoriesReplace`?**
  _High betweenness centrality (0.114) - this node is a cross-community bridge._
- **Should `BotHuntManager` be split into smaller, more focused modules?**
  _Cohesion score 0.05639097744360902 - nodes in this community are weakly interconnected._
- **Why does `MoreBotsCustomBotTypeService` connect `MoreBotsCustomBotTypeService` to `FactionService`, `Mod.cs`, `CustomWildSpawnType`, `List`, `Faction`?**
  _High betweenness centrality (0.096) - this node is a cross-community bridge._
- **Should `FactionService` be split into smaller, more focused modules?**
  _Cohesion score 0.09745293466223699 - nodes in this community are weakly interconnected._