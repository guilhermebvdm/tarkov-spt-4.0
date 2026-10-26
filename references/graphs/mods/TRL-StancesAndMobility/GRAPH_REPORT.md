# Graph Report - modded  (2026-10-26)

## Corpus Check
- 50 files · ~100,135 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 850 nodes · 1676 edges · 52 communities (42 shown, 9 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 94 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `a5bed4d8`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StanceManager
- ApplyComplexRotationPatch
- ManualChamberingPatches.cs
- PassiveMountUI
- FikaSyncManager
- HoldBreathPatch
- StaminaScenario
- ProneRunSpeedDriverPatch
- CameraRotationMod.Patches
- PatchPostfix
- Plugin
- PatchPrefix
- .EnableEverything
- Weapon
- GenericFireOperationClass
- Player
- ModulePatch
- .StartActionStance
- ManualChamberingComponent
- FirearmController
- ManualRevolverHammer
- AdsSpeedCompressionPatch
- ApplySimpleRotationPatch
- .Postfix
- CrouchRunMaxSpeedPatch
- MovementContextSpeedPatch
- PassiveRecoilPatch
- CameraRotationMod
- .BindStance
- .Postfix
- HandsConsumeNeutralizePatch
- MonoBehaviour
- .Prefix
- ConfigurationManagerAttributes
- OxygenUI
- .BindAllConfig
- SpeedLimitDebugUI
- BlockActiveMountPatch
- PlayerSpringPatch
- GameWorldOnDestroyPatch
- ThrottledLog
- .Postfix
- .Prefix
- SpringMath
- Plugin.cs
- StaminaDebugUI
- CameraRotationMod.csproj
- .OnStanceConfigChanged
- .Prefix
- .SafeEnable
- .InitFikaSync

## God Nodes (most connected - your core abstractions)
1. `StanceManager` - 60 edges
2. `Plugin` - 46 edges
3. `CameraRotationMod.Patches` - 27 edges
4. `Stance` - 24 edges
5. `ApplyComplexRotationPatch` - 23 edges
6. `StaminaScenario` - 21 edges
7. `CameraRotationMod` - 19 edges
8. `HoldOpenReload` - 17 edges
9. `FikaSyncManager` - 15 edges
10. `AdsSpeedCompressionPatch` - 15 edges

## Surprising Connections (you probably didn't know these)
- `Plugin` --references--> `AdsWaypoint`  [EXTRACTED]
  mods/TRL-StancesAndMobility/modded/Plugin.cs → mods/TRL-StancesAndMobility/modded/AdsWaypoint.cs
- `Plugin` --references--> `StanceConfig`  [EXTRACTED]
  mods/TRL-StancesAndMobility/modded/Plugin.cs → mods/TRL-StancesAndMobility/modded/StanceConfig.cs
- `Plugin` --references--> `Stance`  [EXTRACTED]
  mods/TRL-StancesAndMobility/modded/Plugin.cs → mods/TRL-StancesAndMobility/modded/StanceManager.cs

## Import Cycles
- None detected.

## Communities (52 total, 9 thin omitted)

### Community 0 - "StanceManager"
Cohesion: 0.06
Nodes (25): GameWorld, Player, SnapFireTriggerPatch, FirearmController, MethodBase, PatchPrefix, Stance, Default (+17 more)

### Community 1 - "ApplyComplexRotationPatch"
Cohesion: 0.06
Nodes (27): AdsWaypoint, Active, Channel, ObservedStanceAnimator, AdsWaypoint, PlayerBones, TransitionMetrics, TransitionSpeedTracker (+19 more)

### Community 2 - "ManualChamberingPatches.cs"
Cohesion: 0.05
Nodes (28): ChamberCheckModelCleanupPatch, CheckChamberArmPatch, DryFireFeedbackPatch, HoldOpenInstallMagInsertedPatch, HoldOpenReloadMagInsertedPatch, InstallMagChamberPatch, InstallMagInsertedPatch, InstallMagResetPatch (+20 more)

### Community 3 - "PassiveMountUI"
Cohesion: 0.06
Nodes (26): EBracingDir, GameObject, Image, EBracingDir, Left, None, Right, Top (+18 more)

### Community 4 - "FikaSyncManager"
Cohesion: 0.10
Nodes (15): CameraRotationMod.Networking, FikaNetworkManagerCreatedEvent, IFikaNetworkManager, INetSerializable, FikaSyncManager, Exception, ManualLogSource, ProneRunSpeedSyncPacket (+7 more)

### Community 5 - "HoldBreathPatch"
Cohesion: 0.08
Nodes (17): AudioClip, AudioSource, Coroutine, HoldBreathPatch, Action, IEnumerator, MethodBase, PatchPostfix (+9 more)

### Community 6 - "StaminaScenario"
Cohesion: 0.08
Nodes (25): StaminaController, ControllingHands, Current, CurrentLabel, StaminaScenario, ActiveAds, ActiveHoldBreath, ActiveStance0 (+17 more)

### Community 7 - "ProneRunSpeedDriverPatch"
Cohesion: 0.11
Nodes (11): ProneRunMaxSpeedPatch, ProneRunSpeedDriverPatch, ProneRunSprintIntent, Action, BasePhysicalClass, MethodBase, MovementContext, PatchPostfix (+3 more)

### Community 8 - "CameraRotationMod.Patches"
Cohesion: 0.08
Nodes (13): CameraRotationMod.Patches, ChamberCheckAmmoPatch, MethodBase, LocaleClassReloadPatch, MethodBase, ObservedStanceShiftPatch, MethodBase, PhysicalInertiaPatch (+5 more)

### Community 9 - "PatchPostfix"
Cohesion: 0.16
Nodes (6): GClass2013, InstallMagOperationClass, InstallMagResultClass, Callback, PatchPostfix, ReloadWeaponClass

### Community 10 - "Plugin"
Cohesion: 0.10
Nodes (19): BaseUnityPlugin, Plugin, ConfigReady, FirearmControllerSetTrigger, Instance, IsFikaInstalled, KeepSlideOpenOn, ManualBoltOn (+11 more)

### Community 11 - "PatchPrefix"
Cohesion: 0.10
Nodes (8): ChamberWeaponClass, FirearmsAnimator, DeferChamberFeedScopePatch, ManualBoltHideAllowCyclePatch, Action, PatchPrefix, RechamberOperationClass, RevolverFireOperationClass

### Community 12 - ".EnableEverything"
Cohesion: 0.10
Nodes (12): OxygenUI, ForceMalfunctionPatch, MethodBase, ChamberUnloadModelCleanupPatch, DeferChamberFeedPopPatch, IdleStartEventPatch, ManualRevolverCamoraHoldDryPatch, PayFeedOnNaturalFireEnd2Patch (+4 more)

### Community 13 - "Weapon"
Cohesion: 0.13
Nodes (12): GClass3411, GClass3424, GInterface424, GStruct154, GStruct156, InventoryController, ItemAddress, MagazineItemClass (+4 more)

### Community 14 - "GenericFireOperationClass"
Cohesion: 0.13
Nodes (11): AmmoItemClass, GenericFireOperationClass, FirearmController, PatchPostfix, Player, DeferredMalfunction, ManualChamberingState, PayFeedOnNaturalFireEndPatch (+3 more)

### Community 15 - "Player"
Cohesion: 0.18
Nodes (7): ClientBoltOpClass, DefaultWeaponOpClass, MalfunctionDeferral, ManualBoltHoldReleasePatch, ManualChamberingPatches, FieldInfo, Player

### Community 16 - "ModulePatch"
Cohesion: 0.19
Nodes (10): ModulePatch, ActionStanceCheckChamberPatch, ActionStanceCheckFireModePatch, ActionStanceExamineWeaponPatch, ActionStanceOnIdlePatch, ActionStancePatch, ActionStanceReloadPatch, ActionStanceUnloadChamberPatch (+2 more)

### Community 17 - ".StartActionStance"
Cohesion: 0.22
Nodes (9): GClass2015, GClass2050, Callback, FirearmController, MagazineItemClass, PatchPostfix, PatchPrefix, Player (+1 more)

### Community 18 - "ManualChamberingComponent"
Cohesion: 0.23
Nodes (6): DeferredMalfunction, ECommand, GamePlayerOwner, GClass2049, ManualChamberingComponent, WeaponManagerClass

### Community 19 - "FirearmController"
Cohesion: 0.29
Nodes (3): HoldOpenReload, FirearmController, Func

### Community 21 - "AdsSpeedCompressionPatch"
Cohesion: 0.20
Nodes (8): AdsSpeedCompressionPatch, LastCompressed, LastNative, FieldInfo, MethodBase, PatchPostfix, ProceduralWeaponAnimation, PropertyInfo

### Community 22 - "ApplySimpleRotationPatch"
Cohesion: 0.19
Nodes (9): ApplySimpleRotationPatch, FieldInfo, MethodBase, PatchPostfix, Player, ProceduralWeaponAnimation, Quaternion, TransitionSpeedTracker (+1 more)

### Community 23 - ".Postfix"
Cohesion: 0.18
Nodes (6): ConfigFile, LocaleUtils, Dictionary, PatchPostfix, Task, TranslationUpdater

### Community 24 - "CrouchRunMaxSpeedPatch"
Cohesion: 0.22
Nodes (5): CrouchRunEnableSprintPatch, CrouchRunMaxSpeedPatch, SprintStateEnableSprintSyncPatch, Action, MethodBase

### Community 25 - "MovementContextSpeedPatch"
Cohesion: 0.24
Nodes (5): MovementContextSpeedPatch, MovementContextSprintSpeedPatch, PlayerChangeSpeedPatch, MethodBase, PatchPostfix

### Community 26 - "PassiveRecoilPatch"
Cohesion: 0.20
Nodes (6): PassiveRecoilPatch, PassiveSwayPatch, MethodBase, PatchPostfix, PatchPrefix, ProceduralWeaponAnimation

### Community 27 - "CameraRotationMod"
Cohesion: 0.22
Nodes (4): AdsSpeedDebugUI, GUIStyle, CameraRotationMod, HandsStateGuard

### Community 28 - ".BindStance"
Cohesion: 0.20
Nodes (8): ApplyProne, ModSpeed, Multiplier, Section, SnapOnFire, StaminaMultiplier, StanceConfig, ConfigEntry

### Community 29 - ".Postfix"
Cohesion: 0.22
Nodes (6): EMalfunctionSource, ForcedMalfunctionDebug, EMalfunctionState, FirearmController, PatchPostfix, Player

### Community 30 - "HandsConsumeNeutralizePatch"
Cohesion: 0.27
Nodes (5): HandsConsumeNeutralizePatch, HandsStaminaNeutralizePatch, GClass774, MethodBase, PatchPrefix

### Community 31 - "MonoBehaviour"
Cohesion: 0.28
Nodes (6): MonoBehaviour, ProneRunDebugUI, GUIStyle, MovementContext, Player, StringBuilder

### Community 32 - ".Prefix"
Cohesion: 0.25
Nodes (6): MovementContext, PatchPostfix, PatchPrefix, Player, RunStateClass, SprintStateClass

### Community 33 - "ConfigurationManagerAttributes"
Cohesion: 0.29
Nodes (5): ConfigEntryBase&gt;, CustomHotkeyDrawerFunc, ConfigEntry, ConfigurationManagerAttributes, Func

### Community 34 - "OxygenUI"
Cohesion: 0.32
Nodes (4): CameraRotationMod.UI, Texture2D, OxygenUI, GUIStyle

### Community 36 - "SpeedLimitDebugUI"
Cohesion: 0.36
Nodes (5): SpeedLimitDebugUI, ESpeedLimit, GUIStyle, MovementContext, StringBuilder

### Community 37 - "BlockActiveMountPatch"
Cohesion: 0.29
Nodes (4): BlockActiveMountPatch, MethodBase, PatchPrefix, Player

### Community 38 - "PlayerSpringPatch"
Cohesion: 0.29
Nodes (4): PlayerSpringPatch, MethodBase, PatchPostfix, PlayerSpring

### Community 39 - "GameWorldOnDestroyPatch"
Cohesion: 0.40
Nodes (3): GameWorldOnDestroyPatch, GameWorldOnGameStartedPatch, MethodBase

### Community 40 - "ThrottledLog"
Cohesion: 0.33
Nodes (4): ThrottledLog, Exception, HashSet, Type

### Community 41 - ".Postfix"
Cohesion: 0.40
Nodes (4): EPointOfView, ObservedStanceAnimator, PatchPostfix, PlayerBones

### Community 42 - ".Prefix"
Cohesion: 0.40
Nodes (4): MovementState, PatchPrefix, Player, Vector3

### Community 44 - "Plugin.cs"
Cohesion: 0.50
Nodes (3): ScrollMode, Cycle, Linear

## Knowledge Gaps
- **51 isolated node(s):** `Active`, `netstandard2.1`, `Microsoft.NET.Sdk`, `None`, `Top` (+46 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 219 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **9 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Plugin` connect `Plugin` to `StanceManager`, `ApplyComplexRotationPatch`, `ConfigurationManagerAttributes`, `.BindAllConfig`, `HoldBreathPatch`, `Plugin.cs`, `.EnableEverything`, `.OnStanceConfigChanged`, `.SafeEnable`, `.InitFikaSync`, `.BindStance`?**
  _High betweenness centrality (0.164) - this node is a cross-community bridge._
- **Why does `CameraRotationMod.Patches` connect `CameraRotationMod.Patches` to `StanceManager`, `ApplyComplexRotationPatch`, `ManualChamberingPatches.cs`, `PassiveMountUI`, `FikaSyncManager`, `HoldBreathPatch`, `.EnableEverything`, `ModulePatch`, `ApplySimpleRotationPatch`, `CrouchRunMaxSpeedPatch`, `MovementContextSpeedPatch`, `PassiveRecoilPatch`, `CameraRotationMod`, `.Postfix`, `HandsConsumeNeutralizePatch`, `BlockActiveMountPatch`, `PlayerSpringPatch`, `GameWorldOnDestroyPatch`, `Plugin.cs`?**
  _High betweenness centrality (0.097) - this node is a cross-community bridge._
- **Why does `StanceManager` connect `StanceManager` to `.BindAllConfig`, `HoldBreathPatch`, `.OnStanceConfigChanged`, `.StartActionStance`, `CameraRotationMod`?**
  _High betweenness centrality (0.095) - this node is a cross-community bridge._
- **What connects `Active`, `netstandard2.1`, `Microsoft.NET.Sdk` to the rest of the system?**
  _51 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StanceManager` be split into smaller, more focused modules?**
  _Cohesion score 0.056049213943950786 - nodes in this community are weakly interconnected._
- **Should `ApplyComplexRotationPatch` be split into smaller, more focused modules?**
  _Cohesion score 0.05827067669172932 - nodes in this community are weakly interconnected._
- **Should `ManualChamberingPatches.cs` be split into smaller, more focused modules?**
  _Cohesion score 0.05137844611528822 - nodes in this community are weakly interconnected._