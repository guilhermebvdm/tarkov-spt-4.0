# Graph Report - modded  (2026-09-25)

## Corpus Check
- 136 files · ~114,012 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 2128 nodes · 3767 edges · 146 communities (121 shown, 17 thin omitted)
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 138 edges (avg confidence: 0.82)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `5a5549df`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BipedNaming
- PressureSensor
- Baker
- CollisionEventBroadcaster
- BFX_DecalSettings
- PuppetMaster
- Prop
- VisceralCombat.Dismemberment.Classes
- Interp
- Muscle
- BehaviourBase
- VisceralEntry
- BehaviourFall
- BakerTransform
- .AddMuscle
- BipedRagdollReferences
- BehaviourPuppet
- RagdollCreator
- PuppetMasterProp
- JointConverter
- ParticleFloorPainter
- PropMuscle
- ShowIfAttribute
- RagdollClassPatch
- PuppetMasterLite
- DismembermentPacket
- RagdollHelperClass
- MuscleCollision
- GoreObjectPool
- QuaTools
- KillPatch
- VisceralEntry.cs
- PuppetMasterSettings
- BakerHumanoidQT
- SubBehaviourCOM
- SolverManager
- Utils
- GrenadeItemsPatch
- Utils
- LivingDismembermentPacket
- AvatarUtility
- Transform
- .GroundTarget
- .Log
- PuppetMasterHumanoidConfig
- HumanoidBaker
- InterpolationMode
- TargetChild
- RagdollSyncPacket
- BFX_BloodDecalLayers
- MuscleLite
- .Initiate
- .DismemberLimb
- LayerMaskExtensions
- .GetProps
- .GetAxisVectorToDirection
- BakerMuscle
- .Postfix
- .GetFalloff
- BehaviourTemplate
- ParticleCollisionHandler
- .ProcessImpulse
- ShellCasingPatch
- .Awake
- .CreateLimbJoints
- BakerUtilities
- BipedRagdollCreator
- HitEffectPacket
- MuscleCollisionBroadcaster
- RagdollEditor
- MovementContextPatch
- ClipSettings
- BundleLoaderPlugin
- .HandleDeathAudio
- AnimationModifierStack
- .Postfix
- RigidbodyController
- GenericBaker
- V2Tools
- GameStartedPatch
- LimbKillPatch
- CreateBSGRagdollPatch
- VisceralCombat.Ragdolls.Patches
- AnimationModifier
- PhysicalItemsPatch
- Mode
- .Initiate
- LivingDismembermentController
- PlaySoundBankPatch
- SubBehaviourBase
- DefaultPlayPatch
- .Postfix
- VisceralCombat.Ragdolls.Classes.RootMotion
- .Postfix
- VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics
- MonoBehaviour
- VisceralHandshakePacket
- PlayStepSoundPatch
- TriggerEventBroadcaster
- .Log
- MuscleHit
- BipedLimbOrientations
- Mode
- BFX_RenderDepth
- PlayerContactPushPatch
- LayerCollisionData
- .SetIKKeyframes
- LazySingleton
- bundleloader.csproj
- VisceralCombat.csproj
- ConfigurationManagerAttributes
- Vector3
- VolumetricBloodFX.csproj
- BasedUponY
- NormalMode
- State
- Mode
- State
- UpdateMode
- Direction
- DeathInventoryDropPatch
- .GetCharacterRoot
- .V3
- .RealignRagdoll
- HeadDismemberOutcome
- Props
- .OnTeleport
- Actuator
- .TransformPointUnscaled
- WeaponDropOnDeathSkipVanillaFlingPatch
- .Prefix
- .LayerMaskRun
- .Initiate
- ELogType
- .AddCompoundColliders
- Singleton
- .Prefix
- JointType

## God Nodes (most connected - your core abstractions)
1. `PuppetMaster` - 190 edges
2. `Muscle` - 99 edges
3. `VisceralEntry` - 85 edges
4. `BehaviourPuppet` - 66 edges
5. `BehaviourBase` - 62 edges
6. `VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics` - 46 edges
7. `VisceralCombat.Ragdolls.Classes.RootMotion` - 35 edges
8. `KillPatch` - 32 edges
9. `Baker` - 31 edges
10. `Interp` - 31 edges

## Surprising Connections (you probably didn't know these)
- `VisceralEntry` --references--> `EffectContainer`  [EXTRACTED]
  mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs → mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Dismemberment.Classes/EffectContainer.cs
- `BehaviourBase` --references--> `PuppetMaster`  [EXTRACTED]
  mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/BehaviourBase.cs → mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/PuppetMaster.cs
- `BehaviourFall` --inherits--> `BehaviourBase`  [EXTRACTED]
  mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/BehaviourFall.cs → mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/BehaviourBase.cs
- `BehaviourPuppet` --inherits--> `BehaviourBase`  [EXTRACTED]
  mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/BehaviourPuppet.cs → mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/BehaviourBase.cs
- `BehaviourTemplate` --inherits--> `BehaviourBase`  [EXTRACTED]
  mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/BehaviourTemplate.cs → mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/BehaviourBase.cs

## Import Cycles
- None detected.

## Communities (146 total, 17 thin omitted)

### Community 0 - "BipedNaming"
Cohesion: 0.06
Nodes (30): AutoDetectParams, BoneSide, BoneType, Object, SkinnedMeshRenderer, Transform, BipedNaming, BoneSide (+22 more)

### Community 1 - "PressureSensor"
Cohesion: 0.06
Nodes (30): ForceMode, Settings, CapsuleCollider, ConfigurableJoint, Quaternion, Rigidbody, Vector3, PhysXTools (+22 more)

### Community 2 - "Baker"
Cohesion: 0.12
Nodes (8): ClipSettings, AnimationClip, Animator, ContextMenu, Baker, bakingProgress, clipLength, isBaking

### Community 3 - "CollisionEventBroadcaster"
Cohesion: 0.16
Nodes (10): Collision, CollisionEventBroadcaster, Collision, ICollisionEventListener, Collision, LayerMask, Group, enabled (+2 more)

### Community 4 - "BFX_DecalSettings"
Cohesion: 0.07
Nodes (19): _DecalRenderinMode, MeshRenderer, BFX_BloodSettings, _DecalRenderinMode, AverageRayBetwenForwardAndFloor, Floor_XZ, BFX_DecalSettings, AnimationCurve (+11 more)

### Community 5 - "PuppetMaster"
Cohesion: 0.05
Nodes (23): AnimatorUpdateMode, MuscleDelegate, StateSettings, UpdateDelegate, ContextMenu, List, PuppetMaster, autoSimulate (+15 more)

### Community 6 - "Prop"
Cohesion: 0.06
Nodes (24): Group, Arm, Foot, Hand, Head, Hips, Leg, Prop (+16 more)

### Community 7 - "VisceralCombat.Dismemberment.Classes"
Cohesion: 0.12
Nodes (10): VisceralCombat.Dismemberment.Classes, VisceralCombat.Dismemberment.Patches, GameObject, List, EffectContainer, FieldInfo, GameWorld, MethodBase (+2 more)

### Community 9 - "Muscle"
Cohesion: 0.06
Nodes (25): TargetChild, ConfigurableJoint, ConfigurableJointMotion, JointDrive, InternalCollisionIgnoreSettings, Muscle, additionalRigidbody, colliders (+17 more)

### Community 10 - "BehaviourBase"
Cohesion: 0.07
Nodes (7): HitDelegate, Animation, Animator, CollisionDelegate, AnimatorEvent, BehaviourBase, forceActive

### Community 11 - "VisceralEntry"
Cohesion: 0.03
Nodes (62): ConfigEntry, ManualLogSource, AssetBundle, BoxCollider, CollisionDetectionMode, Coroutine, GameObject, GameWorld (+54 more)

### Community 12 - "BehaviourFall"
Cohesion: 0.07
Nodes (11): ContextMenu, DebuggerHidden, IteratorStateMachine, LayerMask, PuppetEvent, _003CSmoothActivate_003Ed__23, Current, BehaviourFall (+3 more)

### Community 13 - "BakerTransform"
Cohesion: 0.22
Nodes (6): AnimationClip, AnimationCurve, Quaternion, Transform, Vector3, BakerTransform

### Community 14 - ".AddMuscle"
Cohesion: 0.15
Nodes (3): JointBreakBroadcaster, ConfigurableJoint, Props

### Community 15 - "BipedRagdollReferences"
Cohesion: 0.15
Nodes (6): BipedReferences, Options, PlayerBones, Animator, Transform, BipedRagdollReferences

### Community 16 - "BehaviourPuppet"
Cohesion: 0.09
Nodes (15): CollisionImpulseDelegate, CollisionResistanceMultiplier, MasterProps, MusclePropsGroup, NormalMode, CollisionDelegate, ContextMenu, PhysicMaterial (+7 more)

### Community 17 - "RagdollCreator"
Cohesion: 0.14
Nodes (13): Direction, Animator, BoxCollider, CapsuleCollider, Collider, Joint, Rigidbody, Transform (+5 more)

### Community 18 - "PuppetMasterProp"
Cohesion: 0.10
Nodes (14): RigidbodyConstraints, RigidbodyInterpolation, Collider, CollisionDetectionMode, PhysicMaterial, Props, Rigidbody, Transform (+6 more)

### Community 19 - "JointConverter"
Cohesion: 0.20
Nodes (12): FixedJoint, HingeJoint, JointLimits, JointSpring, SoftJointLimitSpring, CharacterJoint, ConfigurableJoint, GameObject (+4 more)

### Community 20 - "ParticleFloorPainter"
Cohesion: 0.09
Nodes (22): AmmoItemClass, BallisticsCalculator, GameObject, List, ParticleCollisionEvent, ParticleSystem, ParticleFloorPainter, Collider (+14 more)

### Community 21 - "PropMuscle"
Cohesion: 0.08
Nodes (12): PropDelegate, MuscleDisconnectMode, Explode, Sever, ConfigurableJoint, Rigidbody, Vector3, PropMuscle (+4 more)

### Community 22 - "ShowIfAttribute"
Cohesion: 0.12
Nodes (13): ShowIfAttribute, indent, mode, otherPropValue, propName, propValue, ShowIfMode, Disabled (+5 more)

### Community 23 - "RagdollClassPatch"
Cohesion: 0.24
Nodes (6): IEnumerator, MethodBase, PatchPrefix, RagdollClass, Rigidbody, RagdollClassPatch

### Community 24 - "PuppetMasterLite"
Cohesion: 0.05
Nodes (28): IDisposable, IEnumerator, PuppetMasterLiteDelegate, UpdateMode, DebuggerHidden, IteratorStateMachine, _003CActiveToDisabled_003Ed__174, Current (+20 more)

### Community 25 - "DismembermentPacket"
Cohesion: 0.16
Nodes (11): EBodyPart, NetDataReader, NetDataWriter, Vector3, DismembermentPacket, assetNames, bodyPartType, bone (+3 more)

### Community 26 - "RagdollHelperClass"
Cohesion: 0.15
Nodes (13): Collider, Dictionary, HashSet, IEnumerator, List, Player, Rigidbody, Transform (+5 more)

### Community 27 - "MuscleCollision"
Cohesion: 0.18
Nodes (4): Collision, Collision, MuscleCollision, Collision

### Community 28 - "GoreObjectPool"
Cohesion: 0.21
Nodes (9): Dictionary, GameObject, IEnumerator, Quaternion, Queue, Transform, Vector3, GoreObjectPool (+1 more)

### Community 29 - "QuaTools"
Cohesion: 0.19
Nodes (3): Quaternion, Vector3, QuaTools

### Community 30 - "KillPatch"
Cohesion: 0.17
Nodes (10): HeadDismemberOutcome, InventoryController, Dictionary, EBodyPart, Func, MethodBase, DismemberChances, KillPatch (+2 more)

### Community 31 - "VisceralEntry.cs"
Cohesion: 0.13
Nodes (5): VisceralCombat.Dismemberment.Classes.Packets, VisceralCombat.Ragdolls.Classes.Packets, VisceralCombat.Combined.Classes, VisceralCombat.Combined.Patches, VisceralCombat.Combat.Patches

### Community 32 - "PuppetMasterSettings"
Cohesion: 0.15
Nodes (9): PuppetUpdateLimit, Singleton, List, PuppetMasterSettings, currentlyActivePuppets, currentlyDisabledPuppets, currentlyKinematicPuppets, puppets (+1 more)

### Community 33 - "BakerHumanoidQT"
Cohesion: 0.22
Nodes (5): AnimationClip, AnimationCurve, Animator, AvatarIKGoal, BakerHumanoidQT

### Community 34 - "SubBehaviourCOM"
Cohesion: 0.13
Nodes (15): Quaternion, Vector3, Mode, CenterOfPressure, FeetCentroid, SubBehaviourCOM, angle, centerOfPressure (+7 more)

### Community 35 - "SolverManager"
Cohesion: 0.16
Nodes (6): Animation, Animator, Transform, SolverManager, animatePhysics, isAnimated

### Community 36 - "Utils"
Cohesion: 0.18
Nodes (7): AnimatorOverrideController, AnimationClip, IEnumerable, Transform, Utils, PatchPostfix, Player

### Community 37 - "GrenadeItemsPatch"
Cohesion: 0.20
Nodes (9): Collider, IEnumerator, IExplosiveItem, MethodBase, ObservedLootItem, PatchPostfix, Rigidbody, Vector3 (+1 more)

### Community 38 - "Utils"
Cohesion: 0.20
Nodes (7): Collider, GameObject, IEnumerable, List, Player, Transform, Utils

### Community 39 - "LivingDismembermentPacket"
Cohesion: 0.16
Nodes (11): EBodyPart, NetDataReader, NetDataWriter, Vector3, LivingDismembermentPacket, AssetNames, Bone, CapAssetName (+3 more)

### Community 41 - "AvatarUtility"
Cohesion: 0.38
Nodes (5): Avatar, AvatarIKGoal, HumanBodyBones, Quaternion, AvatarUtility

### Community 42 - "Transform"
Cohesion: 0.13
Nodes (13): CharacterController, Cloth, Color, Comments, Component, Animator, Collider, GameObject (+5 more)

### Community 43 - ".GroundTarget"
Cohesion: 0.29
Nodes (3): LayerMask, LayerMask, CollisionResistanceMultiplier

### Community 44 - ".Log"
Cohesion: 0.12
Nodes (10): VisceralCombat, DismemberChances, QuickLogger, GameObject, PatchPostfix, Player, Task, Dictionary (+2 more)

### Community 45 - "PuppetMasterHumanoidConfig"
Cohesion: 0.22
Nodes (8): HumanoidMuscle, ScriptableObject, State, Animator, HumanBodyBones, Props, HumanoidMuscle, PuppetMasterHumanoidConfig

### Community 46 - "HumanoidBaker"
Cohesion: 0.15
Nodes (8): HumanPose, HumanPoseHandler, AnimationClip, Animator, Quaternion, Transform, Vector3, HumanoidBaker

### Community 47 - "InterpolationMode"
Cohesion: 0.07
Nodes (28): InterpolationMode, BackInCubic, BackInQuartic, InBack, InCubic, InElastic, InElasticBig, InElasticSmall (+20 more)

### Community 48 - "TargetChild"
Cohesion: 0.18
Nodes (5): Quaternion, Vector3, State, Default, TargetChild

### Community 49 - "RagdollSyncPacket"
Cohesion: 0.18
Nodes (7): EBodyPart, NetDataReader, NetDataWriter, RagdollSyncPacket, BodyPart, PlayerID, RandomChance

### Community 50 - "BFX_BloodDecalLayers"
Cohesion: 0.13
Nodes (14): DecalLayersProperty, DepthMode, RenderTexture, BFX_BloodDecalLayers, Camera, DepthTextureMode, LayerMask, DecalLayersProperty (+6 more)

### Community 51 - "MuscleLite"
Cohesion: 0.10
Nodes (15): ConfigurableJoint, JointDrive, Quaternion, Rigidbody, Transform, Vector3, MuscleLite, index (+7 more)

### Community 53 - ".DismemberLimb"
Cohesion: 0.29
Nodes (9): Skin, Collider, GameObject, Joint, ParticleSystem, Player, Rigidbody, Transform (+1 more)

### Community 55 - ".GetProps"
Cohesion: 0.38
Nodes (3): MuscleProps, Group, MusclePropsGroup

### Community 56 - ".GetAxisVectorToDirection"
Cohesion: 0.24
Nodes (8): Axis, X, Y, Z, Quaternion, Transform, Vector3, AxisTools

### Community 57 - "BakerMuscle"
Cohesion: 0.31
Nodes (3): AnimationClip, AnimationCurve, BakerMuscle

### Community 58 - ".Postfix"
Cohesion: 0.25
Nodes (4): AmmoTemplate, DamageInfoStruct, PatchPostfix, EBodyPart

### Community 59 - ".GetFalloff"
Cohesion: 0.28
Nodes (3): ConfigurableJoint, Group, Booster

### Community 60 - "BehaviourTemplate"
Cohesion: 0.13
Nodes (7): AnimatorEvent, UnityEvent, PuppetEvent, switchBehaviour, LayerMask, PuppetEvent, BehaviourTemplate

### Community 62 - "ParticleCollisionHandler"
Cohesion: 0.33
Nodes (5): LayerMask, List, ParticleCollisionEvent, ParticleSystem, ParticleCollisionHandler

### Community 63 - ".ProcessImpulse"
Cohesion: 0.29
Nodes (5): EftBulletClass, ObservedLootItem, PatchPostfix, Player, Rigidbody

### Community 64 - "ShellCasingPatch"
Cohesion: 0.25
Nodes (6): AmmoPoolObject, HashSet, MethodBase, PatchPrefix, Queue, ShellCasingPatch

### Community 65 - ".Awake"
Cohesion: 0.11
Nodes (14): ModulePatch, MethodBase, ProneLockPatch, ProneMoverDoPronePatch, MethodBase, AttachWeaponPatch, MethodBase, BodiesImpulsePatch (+6 more)

### Community 66 - ".CreateLimbJoints"
Cohesion: 0.18
Nodes (12): ColliderType, CreateJointParams, JointType, Limits, Rigidbody, Options, Default, CharacterJoint (+4 more)

### Community 67 - "BakerUtilities"
Cohesion: 0.23
Nodes (4): Keyframe, AnimationCurve, Quaternion, BakerUtilities

### Community 68 - "BipedRagdollCreator"
Cohesion: 0.21
Nodes (9): BoxCollider, CapsuleCollider, Collider, ContextMenu, GameObject, SphereCollider, Transform, Vector3 (+1 more)

### Community 69 - "HitEffectPacket"
Cohesion: 0.20
Nodes (10): INetSerializable, NetDataReader, NetDataWriter, Vector3, HitEffectPacket, colliderName, Direction, HitPoint (+2 more)

### Community 70 - "MuscleCollisionBroadcaster"
Cohesion: 0.23
Nodes (6): Collider, Collision, Vector3, MuscleCollisionBroadcaster, Collider, GameObject

### Community 71 - "RagdollEditor"
Cohesion: 0.22
Nodes (7): Collider, ContextMenu, Rigidbody, Mode, Colliders, Joints, RagdollEditor

### Community 72 - "MovementContextPatch"
Cohesion: 0.25
Nodes (5): MovementContext, FieldInfo, MethodBase, PatchPrefix, MovementContextPatch

### Community 73 - "ClipSettings"
Cohesion: 0.20
Nodes (10): BasedUponRotation, BasedUponXZ, BasedUponY, BasedUponRotation, BodyOrientation, Original, BasedUponXZ, CenterOfMass (+2 more)

### Community 74 - "BundleLoaderPlugin"
Cohesion: 0.16
Nodes (10): AssetBundleCreateRequest, BaseUnityPlugin, AssetBundle, Dictionary, Task, BundleLoaderPlugin, Instance, CancellationToken (+2 more)

### Community 75 - ".HandleDeathAudio"
Cohesion: 0.24
Nodes (8): EPhraseTrigger, EBodyPart, Player, DeathAudioController, EBodyPart, Player, Vector3, VisceralNetworkUtils

### Community 76 - "AnimationModifierStack"
Cohesion: 0.28
Nodes (4): BakerDelegate, AnimationClip, Animator, AnimationModifierStack

### Community 77 - ".Postfix"
Cohesion: 0.33
Nodes (5): EBodyPartColliderType, DamageInfoStruct, EBodyPart, PatchPostfix, Player

### Community 78 - "RigidbodyController"
Cohesion: 0.32
Nodes (5): Quaternion, Rigidbody, Transform, Vector3, RigidbodyController

### Community 80 - "GenericBaker"
Cohesion: 0.29
Nodes (3): AnimationClip, Transform, GenericBaker

### Community 81 - "V2Tools"
Cohesion: 0.33
Nodes (3): Vector2, Vector3, V2Tools

### Community 82 - "GameStartedPatch"
Cohesion: 0.29
Nodes (5): GameWorld, LayerMask, MethodBase, PatchPostfix, GameStartedPatch

### Community 83 - "LimbKillPatch"
Cohesion: 0.13
Nodes (13): BodyPartCollider, TraderControllerClass, EftBulletClass, HashSet, IEnumerator, VisceralShotProcessor, EftBulletClass, HashSet (+5 more)

### Community 84 - "CreateBSGRagdollPatch"
Cohesion: 0.33
Nodes (3): FieldInfo, MethodBase, CreateBSGRagdollPatch

### Community 85 - "VisceralCombat.Ragdolls.Patches"
Cohesion: 0.12
Nodes (11): VisceralCombat.Ragdolls.Classes, Nexus.BundleLoader, VisceralCombat.Ragdolls.Patches, HashSet, MethodBase, Type, CreateCorpsePatch, MethodBase (+3 more)

### Community 86 - "AnimationModifier"
Cohesion: 0.33
Nodes (3): AnimationClip, Animator, AnimationModifier

### Community 87 - "PhysicalItemsPatch"
Cohesion: 0.25
Nodes (5): LootItem, MethodBase, PatchPrefix, Type, PhysicalItemsPatch

### Community 88 - "Mode"
Cohesion: 0.25
Nodes (6): Mode, AnimationCurve, Mode, Curve, Float, Weight

### Community 90 - "LivingDismembermentController"
Cohesion: 0.21
Nodes (7): BotLay, BotMover, BotOwner, EBodyPart, Player, LivingDismembermentController, PatchPrefix

### Community 92 - "PlaySoundBankPatch"
Cohesion: 0.29
Nodes (4): MethodBase, PatchPrefix, Player, PlaySoundBankPatch

### Community 93 - "SubBehaviourBase"
Cohesion: 0.39
Nodes (3): Vector2, Vector3, SubBehaviourBase

### Community 94 - "DefaultPlayPatch"
Cohesion: 0.29
Nodes (4): MethodBase, PatchPrefix, Player, DefaultPlayPatch

### Community 95 - ".Postfix"
Cohesion: 0.40
Nodes (4): IExplosiveItem, PatchPostfix, Rigidbody, Vector3

### Community 96 - "VisceralCombat.Ragdolls.Classes.RootMotion"
Cohesion: 0.14
Nodes (5): VisceralCombat.Ragdolls.Classes.RootMotion, PropertyAttribute, Comments, InspectorComment, LargeHeader

### Community 97 - ".Postfix"
Cohesion: 0.40
Nodes (4): PatchPostfix, RagdollClass, Rigidbody, SpringJoint

### Community 98 - "VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics"
Cohesion: 0.12
Nodes (5): VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics, MuscleRemoveMode, Explode, Numb, Sever

### Community 99 - "MonoBehaviour"
Cohesion: 0.22
Nodes (5): MonoBehaviour, AnimationBlocker, ContextMenu, Transform, FixFootColliders

### Community 100 - "VisceralHandshakePacket"
Cohesion: 0.18
Nodes (6): FikaNetworkManagerCreatedEvent, NetDataReader, NetDataWriter, VisceralHandshakePacket, IsRequest, ResponderNetId

### Community 101 - "PlayStepSoundPatch"
Cohesion: 0.33
Nodes (4): MethodBase, PatchPrefix, Player, PlayStepSoundPatch

### Community 102 - "TriggerEventBroadcaster"
Cohesion: 0.38
Nodes (3): Collider, GameObject, TriggerEventBroadcaster

### Community 103 - ".Log"
Cohesion: 0.40
Nodes (3): Logger, Transform, Warning

### Community 105 - "BipedLimbOrientations"
Cohesion: 0.29
Nodes (6): LimbOrientation, Vector3, BipedLimbOrientations, MaxBiped, UMA, LimbOrientation

### Community 106 - "Mode"
Cohesion: 0.40
Nodes (5): Mode, AnimationClips, AnimationStates, PlayableDirector, Realtime

### Community 107 - "BFX_RenderDepth"
Cohesion: 0.40
Nodes (3): BFX_RenderDepth, Camera, DepthTextureMode

### Community 108 - "PlayerContactPushPatch"
Cohesion: 0.17
Nodes (10): Collider, Coroutine, Dictionary, HashSet, IEnumerator, ObservedLootItem, Player, Rigidbody (+2 more)

### Community 110 - ".SetIKKeyframes"
Cohesion: 0.19
Nodes (7): Avatar, Quaternion, Transform, Vector3, Quaternion, Vector3, TQ

### Community 111 - "LazySingleton"
Cohesion: 0.40
Nodes (3): LazySingleton, hasInstance, instance

### Community 114 - "ConfigurationManagerAttributes"
Cohesion: 0.33
Nodes (5): Action, ConfigEntryBase, CustomHotkeyDrawerFunc, ConfigurationManagerAttributes, Func

### Community 117 - "BasedUponY"
Cohesion: 0.50
Nodes (4): BasedUponY, CenterOfMass, Feet, Original

### Community 121 - "NormalMode"
Cohesion: 0.50
Nodes (4): NormalMode, Active, Kinematic, Unmapped

### Community 122 - "State"
Cohesion: 0.50
Nodes (4): State, GetUp, Puppet, Unpinned

### Community 123 - "Mode"
Cohesion: 0.50
Nodes (4): Mode, Active, Disabled, Kinematic

### Community 124 - "State"
Cohesion: 0.50
Nodes (4): State, Alive, Dead, Frozen

### Community 125 - "UpdateMode"
Cohesion: 0.50
Nodes (4): UpdateMode, AnimatePhysics, FixedUpdate, Normal

### Community 126 - "Direction"
Cohesion: 0.50
Nodes (4): Direction, X, Y, Z

### Community 127 - "DeathInventoryDropPatch"
Cohesion: 0.26
Nodes (7): ActiveHealthController, EDamageType, FieldInfo, MethodBase, PatchPrefix, Player, DeathInventoryDropPatch

### Community 130 - ".RealignRagdoll"
Cohesion: 0.24
Nodes (6): BoxCollider, CapsuleCollider, Rigidbody, SphereCollider, Vector3, PuppetMasterTools

### Community 131 - "HeadDismemberOutcome"
Cohesion: 0.50
Nodes (4): HeadDismemberOutcome, HeadBurst, HeadOff, None

### Community 132 - "Props"
Cohesion: 0.33
Nodes (3): InternalCollisionIgnoreSettings, Props, mapPosition

### Community 134 - "Actuator"
Cohesion: 0.29
Nodes (6): ConfigurableJoint, JointDrive, Quaternion, Rigidbody, Transform, Actuator

### Community 137 - "WeaponDropOnDeathSkipVanillaFlingPatch"
Cohesion: 0.28
Nodes (5): Item, MethodBase, PatchPrefix, Player, WeaponDropOnDeathSkipVanillaFlingPatch

### Community 138 - ".Prefix"
Cohesion: 0.40
Nodes (4): ItemPositionSyncer, LootItem, ObservedLootItem, PatchPrefix

### Community 140 - ".Initiate"
Cohesion: 0.40
Nodes (3): BehaviourDelegate, BehaviourUpdateDelegate, LayerMask

### Community 141 - "ELogType"
Cohesion: 0.40
Nodes (4): ELogType, Error, Log, Warn

### Community 144 - ".Prefix"
Cohesion: 0.50
Nodes (3): Corpse, PlayerBody, PatchPrefix

### Community 145 - "JointType"
Cohesion: 0.67
Nodes (3): JointType, Character, Configurable

## Knowledge Gaps
- **302 isolated node(s):** `Log`, `Warn`, `Error`, `DismemberChances`, `None` (+297 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 758 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **17 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PuppetMaster` connect `PuppetMaster` to `PressureSensor`, `.RealignRagdoll`, `Prop`, `Muscle`, `BehaviourBase`, `.AddMuscle`, `PuppetMasterProp`, `PropMuscle`, `PuppetMasterLite`, `RagdollHelperClass`, `PuppetMasterSettings`, `.FixedUpdate`, `Transform`, `.Log`, `PuppetMasterHumanoidConfig`, `.Initiate`, `.DismemberLimb`, `.Postfix`, `BehaviourTemplate`, `.ReconnectMuscle`, `MuscleCollisionBroadcaster`, `Mode`, `.UpdateInternalCollisions`, `VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics`, `MonoBehaviour`, `Mode`, `State`, `UpdateMode`?**
  _High betweenness centrality (0.394) - this node is a cross-community bridge._
- **Why does `VisceralCombat.Ragdolls.Classes.RootMotion` connect `VisceralCombat.Ragdolls.Classes.RootMotion` to `BipedNaming`, `Baker`, `BakerTransform`, `Singleton`, `ShowIfAttribute`, `QuaTools`, `SolverManager`, `AvatarUtility`, `HumanoidBaker`, `LayerMaskExtensions`, `.GetAxisVectorToDirection`, `BakerMuscle`, `BakerUtilities`, `AnimationModifierStack`, `V2Tools`, `AnimationModifier`, `TriggerEventBroadcaster`, `.Log`, `BipedLimbOrientations`, `.SetIKKeyframes`, `LazySingleton`?**
  _High betweenness centrality (0.204) - this node is a cross-community bridge._
- **Why does `Baker` connect `Baker` to `.GetCharacterRoot`, `MonoBehaviour`, `ClipSettings`, `Mode`, `AnimationModifierStack`, `HumanoidBaker`, `GenericBaker`, `AnimationModifier`, `Mode`?**
  _High betweenness centrality (0.131) - this node is a cross-community bridge._
- **What connects `Log`, `Warn`, `Error` to the rest of the system?**
  _302 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `BipedNaming` be split into smaller, more focused modules?**
  _Cohesion score 0.05700852189244784 - nodes in this community are weakly interconnected._
- **Should `PressureSensor` be split into smaller, more focused modules?**
  _Cohesion score 0.0647307924984876 - nodes in this community are weakly interconnected._
- **Should `Baker` be split into smaller, more focused modules?**
  _Cohesion score 0.12105263157894737 - nodes in this community are weakly interconnected._