# Inventário — FIKA F05a

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **15** · Linhas: **3352**
- Tipos: **26**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedBreachDoorState.cs` | 39 | ObservedBreachDoorState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedDoorInteractionState.cs` | 24 | ObservedDoorInteractionState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleStateClass.cs` | 11 | ObservedIdleStateClass | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleZombieStateClass.cs` | 11 | ObservedIdleZombieStateClass | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedJumpState.cs` | 44 | ObservedJumpState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs` | 407 | ObservedMountedState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMoveZombieStateClass.cs` | 21 | ObservedMoveZombieStateClass | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedProneMoveStateClass.cs` | 21 | ObservedProneMoveStateClass | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs` | 63 | ObservedRunState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs` | 51 | ObservedSprintState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedStationaryState.cs` | 59 | ObservedStationaryState | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedTransit2ProneStateClass.cs` | 16 | ObservedTransit2ProneStateClass | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs` | 85 | ObservedClientBridge | | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs` | 97 | ObservedHostBridge | | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs` | 2403 | ObservedPlayer, ObservedSlotViewHandler, RemoveHandsControllerHandler, CreateHandsControllerHandler, CreateFirearmControllerHandler, CreateGrenadeControllerHandler, CreateMedsControllerHandler, CreateKnifeControllerHandler, CreateQuickGrenadeControllerHandler, CreateQuickKnifeControllerHandler, CreateUsableItemControllerHandler, CreateQuickUseItemControllerHandler | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedBreachDoorState.cs:7` | class | `ObservedBreachDoorState` | public | BreachDoorStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedDoorInteractionState.cs:7` | class | `ObservedDoorInteractionState` | public | DoorInteractionStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleStateClass.cs:5` | class | `ObservedIdleStateClass` | public | IdleStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleZombieStateClass.cs:5` | class | `ObservedIdleZombieStateClass` | public | IdleZombieStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedJumpState.cs:5` | class | `ObservedJumpState` | public | JumpStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:7` | class | `ObservedMountedState` | public | MovementState | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMoveZombieStateClass.cs:5` | class | `ObservedMoveZombieStateClass` | public | MoveZombieStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedProneMoveStateClass.cs:5` | class | `ObservedProneMoveStateClass` | public | ObservedRunState(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:7` | class | `ObservedRunState` | public | RunStateClass | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs:7` | class | `ObservedSprintState` | public | SprintStateClass | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedStationaryState.cs:6` | class | `ObservedStationaryState` | public | StationaryStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedTransit2ProneStateClass.cs:5` | class | `ObservedTransit2ProneStateClass` | internal | ObservedIdleStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:8` | class | `ObservedClientBridge` | public sealed | BodyPartCollider.IPlayerBridge | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:8` | class | `ObservedHostBridge` | public sealed | BodyPartCollider.IPlayerBridge | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:41` | class | `ObservedPlayer` | public sealed | FikaPlayer | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1878` | class | `ObservedSlotViewHandler` | private | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2281` | class | `RemoveHandsControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2296` | class | `CreateHandsControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2311` | class | `CreateFirearmControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2322` | class | `CreateGrenadeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2333` | class | `CreateMedsControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2347` | class | `CreateKnifeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2358` | class | `CreateQuickGrenadeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2369` | class | `CreateQuickKnifeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2380` | class | `CreateUsableItemControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2391` | class | `CreateQuickUseItemControllerHandler` | private |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedBreachDoorState.cs:9` | `ObservedBreachDoorState` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedBreachDoorState.cs:35` | `ObservedBreachDoorState` | método | `ExecuteDoorInteraction` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedDoorInteractionState.cs:9` | `ObservedDoorInteractionState` | método | `Enter` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedDoorInteractionState.cs:15` | `ObservedDoorInteractionState` | método | `ExecuteInteraction` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedDoorInteractionState.cs:20` | `ObservedDoorInteractionState` | método | `ExecuteDoorInteraction` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleStateClass.cs:7` | `ObservedIdleStateClass` | método | `Move` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleZombieStateClass.cs:7` | `ObservedIdleZombieStateClass` | método | `Move` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedJumpState.cs:7` | `ObservedJumpState` | método | `ApplyMovementAndRotation` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedJumpState.cs:16` | `ObservedJumpState` | método | `Exit` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedJumpState.cs:22` | `ObservedJumpState` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:9` | `ObservedMountedState` | construtor | `ObservedMountedState` |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:17` | `ObservedMountedState` | campo | `_player` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:18` | `ObservedMountedState` | campo | `_playerMountingPointData` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:19` | `ObservedMountedState` | campo | `_mountingMovementSettings` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:21` | `ObservedMountedState` | campo | `_quaternion_0` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:22` | `ObservedMountedState` | campo | `_vector2_0` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:23` | `ObservedMountedState` | campo | `_vector3_0` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:25` | `ObservedMountedState` | campo | `_int_0` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:27` | `ObservedMountedState` | campo | `_bool_0` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:28` | `ObservedMountedState` | campo | `_bool_1` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:30` | `ObservedMountedState` | campo | `_float_4` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:31` | `ObservedMountedState` | campo | `_float_5` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:32` | `ObservedMountedState` | campo | `_float_6` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:33` | `ObservedMountedState` | campo | `_float_7` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:34` | `ObservedMountedState` | campo | `_float_8` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:35` | `ObservedMountedState` | campo | `_float_9` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:36` | `ObservedMountedState` | campo | `_float_10` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:37` | `ObservedMountedState` | campo | `_float_11` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:38` | `ObservedMountedState` | campo | `_float_12` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:55` | `ObservedMountedState` | método | `BlindFire` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:60` | `ObservedMountedState` | método | `ChangePose` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:65` | `ObservedMountedState` | método | `ChangeSpeed` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:70` | `ObservedMountedState` | método | `EnableBreath` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:75` | `ObservedMountedState` | método | `EnableSprint` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:80` | `ObservedMountedState` | método | `Enter` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:164` | `ObservedMountedState` | método | `Exit` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:192` | `ObservedMountedState` | método | `Jump` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:197` | `ObservedMountedState` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:225` | `ObservedMountedState` | método | `UpdateState` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:239` | `ObservedMountedState` | método | `SetPose` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:246` | `ObservedMountedState` | método | `UpdateApproach` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:288` | `ObservedMountedState` | método | `SetRotation` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:303` | `ObservedMountedState` | método | `UpdateForward` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:317` | `ObservedMountedState` | método | `Move` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:322` | `ObservedMountedState` | método | `Prone` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:327` | `ObservedMountedState` | método | `Rotate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:365` | `ObservedMountedState` | método | `SetBlindFireAnim` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:370` | `ObservedMountedState` | método | `SetStep` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:375` | `ObservedMountedState` | método | `SetTilt` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:380` | `ObservedMountedState` | método | `StartExiting` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:403` | `ObservedMountedState` | método | `Vaulting` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMoveZombieStateClass.cs:7` | `ObservedMoveZombieStateClass` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMoveZombieStateClass.cs:17` | `ObservedMoveZombieStateClass` | método | `UpdateRotationAndPosition` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedProneMoveStateClass.cs:7` | `ObservedProneMoveStateClass` | método | `Rotate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedProneMoveStateClass.cs:16` | `ObservedProneMoveStateClass` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:9` | `ObservedRunState` | construtor | `ObservedRunState` |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:14` | `ObservedRunState` | método | `HasNoInputForLongTime` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:19` | `ObservedRunState` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:48` | `ObservedRunState` | método | `SetupDirection` | private | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:54` | `ObservedRunState` | método | `UpdatePosition` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:59` | `ObservedRunState` | método | `EnableSprint` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs:9` | `ObservedSprintState` | construtor | `ObservedSprintState` |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs:14` | `ObservedSprintState` | método | `UpdatePosition` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs:22` | `ObservedSprintState` | método | `EnableSprint` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs:27` | `ObservedSprintState` | método | `ChangePose` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs:32` | `ObservedSprintState` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedStationaryState.cs:16` | `ObservedStationaryState` | método | `Enter` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedStationaryState.cs:40` | `ObservedStationaryState` | método | `SetStationaryCallback` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedTransit2ProneStateClass.cs:7` | `ObservedTransit2ProneStateClass` | método | `ManualAnimatorMoveUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedTransit2ProneStateClass.cs:12` | `ObservedTransit2ProneStateClass` | método | `ProcessAnimatorMovement` | public override | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:10` | `ObservedClientBridge` | campo | `_observedPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:36` | `ObservedClientBridge` | método | `ApplyDamageInfo` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:49` | `ObservedClientBridge` | método | `ApplyShot` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:66` | `ObservedClientBridge` | método | `CheckArmorHitByDirection` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:71` | `ObservedClientBridge` | método | `IsShotDeflectedByHeavyArmor` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:76` | `ObservedClientBridge` | método | `SetShotStatus` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:81` | `ObservedClientBridge` | método | `TryGetArmorResistData` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:10` | `ObservedHostBridge` | campo | `_observedPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:36` | `ObservedHostBridge` | método | `ApplyDamageInfo` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:55` | `ObservedHostBridge` | método | `ApplyShot` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:77` | `ObservedHostBridge` | método | `CheckArmorHitByDirection` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:82` | `ObservedHostBridge` | método | `IsShotDeflectedByHeavyArmor` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:87` | `ObservedHostBridge` | método | `SetShotStatus` | public | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:92` | `ObservedHostBridge` | método | `TryGetArmorResistData` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:52` | `ObservedPlayer` | propriedade | `ShouldOverlap` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:71` | `ObservedPlayer` | propriedade | `VoipEftSource` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:170` | `ObservedPlayer` | campo | `TurnOffFbbikAt` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:172` | `ObservedPlayer` | campo | `CurrentPlayerState` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:173` | `ObservedPlayer` | campo | `_lastDistance` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:174` | `ObservedPlayer` | campo | `_cullingHandler` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:175` | `ObservedPlayer` | campo | `_rightHand` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:176` | `ObservedPlayer` | campo | `_leftHand` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:177` | `ObservedPlayer` | campo | `_observedLimbs` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:178` | `ObservedPlayer` | campo | `_observedMarkers` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:179` | `ObservedPlayer` | campo | `_shouldCullController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:180` | `ObservedPlayer` | campo | `_observedSlotViewHandlers` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:181` | `ObservedPlayer` | campo | `_observedCorpseCulling` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:182` | `ObservedPlayer` | campo | `_compassLoaded` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:183` | `ObservedPlayer` | campo | `_followerCullingObject` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:184` | `ObservedPlayer` | campo | `_observedVaultingParameters` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:185` | `ObservedPlayer` | campo | `_leftStancedDisabled` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:186` | `ObservedPlayer` | campo | `_healthBar` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:187` | `ObservedPlayer` | campo | `_waitForStartRoutine` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:188` | `ObservedPlayer` | campo | `_isServer` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:189` | `ObservedPlayer` | campo | `_voiceBroadcastTrigger` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:190` | `ObservedPlayer` | campo | `_soundSettings` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:191` | `ObservedPlayer` | campo | `_reviveInteractable` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:192` | `ObservedPlayer` | campo | `_voipAssigned` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:193` | `ObservedPlayer` | campo | `_frameSkip` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:194` | `ObservedPlayer` | campo | `_isZombie` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:196` | `ObservedPlayer` | campo | `_movementDeadZoneSqr` | private const | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:197` | `ObservedPlayer` | campo | `_velocityDeadZoneSqr` | private const | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:200` | `ObservedPlayer` | método | `CreateObservedPlayer` | public static async | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:320` | `ObservedPlayer` | método | `GetCullingTransform` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:328` | `ObservedPlayer` | método | `DisposeObservers` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:336` | `ObservedPlayer` | método | `InitVoip` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:363` | `ObservedPlayer` | método | `SourceBindingCreated` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:403` | `ObservedPlayer` | método | `SetupVoiceBroadcastTrigger` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:411` | `ObservedPlayer` | método | `ChangeVoipDeviceSensitivity` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:417` | `ObservedPlayer` | método | `CreatePhysical` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:422` | `ObservedPlayer` | método | `Say` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:430` | `ObservedPlayer` | método | `PlayGroundedSound` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:437` | `ObservedPlayer` | método | `OnSkillLevelChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:442` | `ObservedPlayer` | método | `OnWeaponMastered` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:447` | `ObservedPlayer` | método | `StartInflictSelfDamageCoroutine` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:452` | `ObservedPlayer` | método | `AddStateSpeedLimit` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:457` | `ObservedPlayer` | método | `UpdateSpeedLimit` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:462` | `ObservedPlayer` | método | `UpdateSpeedLimitByHealth` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:467` | `ObservedPlayer` | método | `UpdateSpeedLimit` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:472` | `ObservedPlayer` | método | `UpdatePhones` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:477` | `ObservedPlayer` | método | `FaceshieldMarkOperation` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:482` | `ObservedPlayer` | método | `ShotReactions` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:488` | `ObservedPlayer` | método | `ManageAggressor` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:523` | `ObservedPlayer` | método | `UpdateArmsCondition` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:528` | `ObservedPlayer` | método | `ShouldVocalizeDeath` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:533` | `ObservedPlayer` | método | `SendHeadlightsPacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:538` | `ObservedPlayer` | método | `ApplyHitDebuff` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:553` | `ObservedPlayer` | método | `HandleExplosive` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:570` | `ObservedPlayer` | método | `ApplyDamageInfo` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:579` | `ObservedPlayer` | método | `HandleSniperShot` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:604` | `ObservedPlayer` | método | `ApplyShot` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:642` | `ObservedPlayer` | método | `OnItemAddedOrRemoved` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:647` | `ObservedPlayer` | método | `ApplyExplosionDamageToArmor` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:671` | `ObservedPlayer` | método | `ApplyClientShot` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:715` | `ObservedPlayer` | método | `OnMounting` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:720` | `ObservedPlayer` | método | `ApplyCorpseImpulse` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:732` | `ObservedPlayer` | método | `CreateMovementContext` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:738` | `ObservedPlayer` | método | `OnHealthEffectAdded` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:748` | `ObservedPlayer` | método | `OnHealthEffectRemoved` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:753` | `ObservedPlayer` | método | `ConnectSkillManager` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:759` | `ObservedPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:766` | `ObservedPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:774` | `ObservedPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:782` | `ObservedPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:790` | `ObservedPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:798` | `ObservedPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:811` | `ObservedPlayer` | método | `Proceed` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:825` | `ObservedPlayer` | método | `OnFovUpdatedEvent` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:830` | `ObservedPlayer` | método | `ShowHelloNotification` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:835` | `ObservedPlayer` | método | `HealthControllerUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:840` | `ObservedPlayer` | método | `OnPhraseTold` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:848` | `ObservedPlayer` | método | `MouseLook` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:853` | `ObservedPlayer` | método | `CheckSurface` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:872` | `ObservedPlayer` | método | `ManualStateUpdate` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1072` | `ObservedPlayer` | método | `InteractionRaycast` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1096` | `ObservedPlayer` | método | `CreateCorpse` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1117` | `ObservedPlayer` | método | `CreateNestedSource` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1125` | `ObservedPlayer` | método | `CreateSpeechSource` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1133` | `ObservedPlayer` | método | `OnDead` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1189` | `ObservedPlayer` | método | `vmethod_3` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1194` | `ObservedPlayer` | método | `HandleDamagePacket` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1236` | `ObservedPlayer` | método | `OnBeenKilledByAggressor` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1278` | `ObservedPlayer` | método | `ExternalInteraction` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1283` | `ObservedPlayer` | método | `ToggleDowned` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1331` | `ObservedPlayer` | método | `ToggleRevive` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1346` | `ObservedPlayer` | método | `ClearReviveInteractable` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1356` | `ObservedPlayer` | método | `CreateObservedCompass` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1358` | `ObservedPlayer` | campo | `bundlePath` | const | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1373` | `ObservedPlayer` | método | `SetInventory` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1401` | `ObservedPlayer` | método | `RefreshSlotViews` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1477` | `ObservedPlayer` | método | `DoObservedVault` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1508` | `ObservedPlayer` | método | `InitObservedPlayer` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1577` | `ObservedPlayer` | método | `CreateHealthBar` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1602` | `ObservedPlayer` | método | `LateUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1618` | `ObservedPlayer` | método | `UpdateMuffledState` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1623` | `ObservedPlayer` | método | `SendVoiceMuffledState` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1628` | `ObservedPlayer` | método | `SetMuffledState` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1646` | `ObservedPlayer` | método | `LandingAdjustments` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1651` | `ObservedPlayer` | método | `CreateCompass` | public new | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1668` | `ObservedPlayer` | método | `OnAnimatedInteraction` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1680` | `ObservedPlayer` | método | `PauseAllEffectsOnPlayer` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1685` | `ObservedPlayer` | método | `UnpauseAllEffectsOnPlayer` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1690` | `ObservedPlayer` | método | `OnVaulting` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1695` | `ObservedPlayer` | método | `SetControllerInsteadRemovedOne` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1700` | `ObservedPlayer` | método | `ManualUpdate` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1731` | `ObservedPlayer` | método | `InitAudioController` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1740` | `ObservedPlayer` | método | `UpdateSoundRolloff` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1746` | `ObservedPlayer` | método | `UpdateVoiceSoundRolloff` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1751` | `ObservedPlayer` | método | `vmethod_0` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1757` | `ObservedPlayer` | método | `vmethod_1` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1765` | `ObservedPlayer` | método | `UpdateGrenadeAnimatorDuePoV` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1770` | `ObservedPlayer` | método | `FixedUpdateTick` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1775` | `ObservedPlayer` | método | `OnDestroy` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1812` | `ObservedPlayer` | método | `SendHandsInteractionStateChanged` | public override | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1820` | `ObservedPlayer` | método | `HandleProceedPacket` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1880` | `ObservedSlotViewHandler` | campo | `_slot` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1881` | `ObservedSlotViewHandler` | campo | `_observedPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1882` | `ObservedSlotViewHandler` | campo | `_slotType` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1884` | `ObservedSlotViewHandler` | construtor | `ObservedSlotViewHandler` |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1893` | `ObservedSlotViewHandler` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1898` | `ObservedSlotViewHandler` | método | `HandleItemMove` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1915` | `ObservedSlotViewHandler` | método | `ClearSlotView` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1936` | `ObservedPlayer` | método | `ObservedVisualPass` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1958` | `ObservedPlayer` | campo | `num2` | const | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2024` | `ObservedPlayer` | método | `CreateHandsController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2056` | `ObservedPlayer` | método | `SpawnHandsController` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2093` | `ObservedPlayer` | método | `CreateEmptyHandsController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2098` | `ObservedPlayer` | método | `ReturnEmptyHandsController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2103` | `ObservedPlayer` | método | `ProceedEmptyHandsController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2108` | `ObservedPlayer` | método | `CreateFirearmController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2135` | `ObservedPlayer` | método | `CreateGrenadeController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2156` | `ObservedPlayer` | método | `CreateMedsController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2168` | `ObservedPlayer` | método | `CreateKnifeController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2188` | `ObservedPlayer` | método | `CreateQuickGrenadeController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2208` | `ObservedPlayer` | método | `CreateQuickKnifeController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2228` | `ObservedPlayer` | método | `CreateUsableItemController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2240` | `ObservedPlayer` | método | `CreateQuickUseItemController` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2252` | `ObservedPlayer` | método | `SetAggressorData` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2268` | `ObservedPlayer` | método | `ObservedFBBIKUpdate` | private | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2283` | `RemoveHandsControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2284` | `RemoveHandsControllerHandler` | campo | `_callback` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2286` | `RemoveHandsControllerHandler` | método | `Handle` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2298` | `CreateHandsControllerHandler` | campo | `SetInHandsOperation` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2300` | `CreateHandsControllerHandler` | método | `DisposeHandler` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2313` | `CreateFirearmControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2314` | `CreateFirearmControllerHandler` | campo | `item` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2316` | `CreateFirearmControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2324` | `CreateGrenadeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2325` | `CreateGrenadeControllerHandler` | campo | `Item` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2327` | `CreateGrenadeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2335` | `CreateMedsControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2336` | `CreateMedsControllerHandler` | campo | `Item` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2337` | `CreateMedsControllerHandler` | campo | `_bodyParts` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2338` | `CreateMedsControllerHandler` | campo | `_amount` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2339` | `CreateMedsControllerHandler` | campo | `_animationVariant` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2341` | `CreateMedsControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2349` | `CreateKnifeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2350` | `CreateKnifeControllerHandler` | campo | `Knife` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2352` | `CreateKnifeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2360` | `CreateQuickGrenadeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2361` | `CreateQuickGrenadeControllerHandler` | campo | `tem` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2363` | `CreateQuickGrenadeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2371` | `CreateQuickKnifeControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2372` | `CreateQuickKnifeControllerHandler` | campo | `Knife` | public | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2374` | `CreateQuickKnifeControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2382` | `CreateUsableItemControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2383` | `CreateUsableItemControllerHandler` | campo | `Item` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2385` | `CreateUsableItemControllerHandler` | método | `ReturnController` | internal | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2393` | `CreateQuickUseItemControllerHandler` | campo | `_fikaPlayer` | private readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2394` | `CreateQuickUseItemControllerHandler` | campo | `Item` | public readonly | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2396` | `CreateQuickUseItemControllerHandler` | método | `ReturnController` | internal | |
