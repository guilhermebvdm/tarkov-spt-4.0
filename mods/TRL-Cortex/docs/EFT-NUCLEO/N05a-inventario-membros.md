# Inventário — EFT núcleo — N05a Movimento, giro e portas

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **18** · Linhas: **3124**
- Tipos: **20**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `BotMover.cs` | 1027 | BotMove| N05a | N05a §doc |
| `GClass494.cs` | 198 | GClass49| N05a | N05a §doc |
| `GClass493.cs` | 61 | GClass49| N05a | N05a §doc |
| `GClass548.cs` | 71 | GClass54| N05a | N05a §doc |
| `GClass547.cs` | 72 | GClass54| N05a | N05a §doc |
| `GClass545.cs` | 21 | GClass54| N05a | N05a §doc |
| `GClass497.cs` | 146 | GClass49| N05a | N05a §doc |
| `GClass492.cs` | 130 | GClass49| N05a | N05a §doc |
| `GClass496.cs` | 113 | GClass496, Struct1| N05a | N05a §doc |
| `EBotMoverState.cs` | 5 | EBotMoverStat| N05a | N05a §doc |
| `EBotLinkResult.cs` | 7 | EBotLinkResul| N05a | N05a §doc |
| `BotSteering.cs` | 282 | BotSteerin| N05a | N05a §doc |
| `GClass498.cs` | 47 | GClass49| N05a | N05a §doc |
| `EFT/EBotSteering.cs` | 9 | EBotSteerin| N05a | N05a §doc |
| `BotDoorOpener.cs` | 866 | BotDoorOpener, Class18| N05a | N05a §doc |
| `DoorInteractionStatus.cs` | 5 | DoorInteractionStatu| N05a | N05a §doc |
| `DoorActionType.cs` | 6 | DoorActionTyp| N05a | N05a §doc |
| `BotNearDoorData.cs` | 58 | BotNearDoorDat| N05a | N05a §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `BotMover.cs:8` | class | `BotMover` | public abstract | GClass429 | N05a §doc |
| `GClass494.cs:7` | class | `GClass494` | public | BotMover | N05a §doc |
| `GClass493.cs:6` | class | `GClass493` | public | BotMover | N05a §doc |
| `GClass548.cs:7` | class | `GClass548` | public |  | N05a §doc |
| `GClass547.cs:7` | class | `GClass547` | public |  | N05a §doc |
| `GClass545.cs:4` | class | `GClass545` | public |  | N05a §doc |
| `GClass497.cs:6` | class | `GClass497` | public | GClass429 | N05a §doc |
| `GClass492.cs:6` | class | `GClass492` | public | GClass429 | N05a §doc |
| `GClass496.cs:7` | class | `GClass496` | public | GClass429(owner) | N05a §doc |
| `GClass496.cs:9` | struct | `Struct14` | public |  | N05a §doc |
| `EBotMoverState.cs:1` | enum | `EBotMoverState` | public |  | N05a §doc |
| `EBotLinkResult.cs:1` | enum | `EBotLinkResult` | public |  | N05a §doc |
| `BotSteering.cs:6` | class | `BotSteering` | public | GClass429 | N05a §doc |
| `GClass498.cs:6` | class | `GClass498` | public | BotSteering | N05a §doc |
| `EFT/EBotSteering.cs:3` | enum | `EBotSteering` | public |  | N05a §doc |
| `BotDoorOpener.cs:8` | class | `BotDoorOpener` | public |  | N05a §doc |
| `BotDoorOpener.cs:11` | class | `Class184` | public |  | N05a §doc |
| `DoorInteractionStatus.cs:1` | enum | `DoorInteractionStatus` | public |  | N05a §doc |
| `DoorActionType.cs:1` | enum | `DoorActionType` | public |  | N05a §doc |
| `BotNearDoorData.cs:7` | class | `BotNearDoorData` | public | GClass429(owner) | N05a §doc |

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
| `BotMover.cs:10` | `BotMover` | campo | `MaxSprintSpeed` | public const | N05a §doc |
| `BotMover.cs:12` | `BotMover` | campo | `SlowEndDist` | public const | N05a §doc |
| `BotMover.cs:14` | `BotMover` | campo | `SlowPeriod` | public const | N05a §doc |
| `BotMover.cs:17` | `BotMover` | campo | `MAX_DIST_OUT_OF_NAVMESH` | public const | N05a §doc |
| `BotMover.cs:20` | `BotMover` | campo | `MAX_Y_DELTA_PER_STEP` | public const | N05a §doc |
| `BotMover.cs:22` | `BotMover` | campo | `LocalAvoidance` | public | N05a §doc |
| `BotMover.cs:25` | `BotMover` | campo | `Player` | public | N05a §doc |
| `BotMover.cs:28` | `BotMover` | campo | `PositionOnWay_1` | public | N05a §doc |
| `BotMover.cs:31` | `BotMover` | campo | `LastError` | public | N05a §doc |
| `BotMover.cs:34` | `BotMover` | campo | `LastTimePosChanged` | public | N05a §doc |
| `BotMover.cs:37` | `BotMover` | campo | `LastPos` | public | N05a §doc |
| `BotMover.cs:40` | `BotMover` | campo | `DirCurPoint_1` | public | N05a §doc |
| `BotMover.cs:43` | `BotMover` | campo | `CurrentTargetPoint` | public | N05a §doc |
| `BotMover.cs:46` | `BotMover` | campo | `EndSlowTime` | public | N05a §doc |
| `BotMover.cs:49` | `BotMover` | campo | `StartSlowActivated` | public | N05a §doc |
| `BotMover.cs:52` | `BotMover` | campo | `FirstTurnComplete_1` | public | N05a §doc |
| `BotMover.cs:55` | `BotMover` | campo | `FirstTurnBigSpeed_1` | public | N05a §doc |
| `BotMover.cs:58` | `BotMover` | campo | `MoverStateMachine` | public | N05a §doc |
| `BotMover.cs:61` | `BotMover` | campo | `DebugerWay` | public | N05a §doc |
| `BotMover.cs:64` | `BotMover` | campo | `Debuger` | public | N05a §doc |
| `BotMover.cs:67` | `BotMover` | campo | `OffsetCastUp` | public | N05a §doc |
| `BotMover.cs:70` | `BotMover` | campo | `PoseSpeedChangeFactor` | public | N05a §doc |
| `BotMover.cs:73` | `BotMover` | campo | `PauseEndTime` | public | N05a §doc |
| `BotMover.cs:76` | `BotMover` | campo | `SprintStopEnd` | public | N05a §doc |
| `BotMover.cs:79` | `BotMover` | campo | `NextCheckVoxel` | public | N05a §doc |
| `BotMover.cs:82` | `BotMover` | campo | `LinkedToNavmeshInitially` | public | N05a §doc |
| `BotMover.cs:85` | `BotMover` | campo | `PrevSuccessLinkedFrom_1` | public | N05a §doc |
| `BotMover.cs:88` | `BotMover` | campo | `PrevPosLinkedTime_1` | public | N05a §doc |
| `BotMover.cs:91` | `BotMover` | campo | `PathFinder` | public | N05a §doc |
| `BotMover.cs:94` | `BotMover` | campo | `PrevSuccsesLinkedFrom` | public | N05a §doc |
| `BotMover.cs:97` | `BotMover` | campo | `PrevLinkPos` | public | N05a §doc |
| `BotMover.cs:100` | `BotMover` | campo | `DebugHolder` | public | N05a §doc |
| `BotMover.cs:103` | `BotMover` | campo | `LastGoodCastPoint` | public | N05a §doc |
| `BotMover.cs:106` | `BotMover` | campo | `LastGoodCastPointTime` | public | N05a §doc |
| `BotMover.cs:109` | `BotMover` | campo | `LastVoxel` | public | N05a §doc |
| `BotMover.cs:112` | `BotMover` | campo | `PositionOnWayCasted` | public | N05a §doc |
| `BotMover.cs:115` | `BotMover` | campo | `PrevFramePos` | public | N05a §doc |
| `BotMover.cs:118` | `BotMover` | campo | `PrevFrameTime` | public | N05a §doc |
| `BotMover.cs:121` | `BotMover` | campo | `LastTimeCheckNeedMove` | public | N05a §doc |
| `BotMover.cs:124` | `BotMover` | campo | `PrevOffsetGoodCasted` | public | N05a §doc |
| `BotMover.cs:127` | `BotMover` | campo | `PrevOffsetGoodCastedTime` | public | N05a §doc |
| `BotMover.cs:130` | `BotMover` | campo | `RELINK_SDIST` | public const | N05a §doc |
| `BotMover.cs:133` | `BotMover` | campo | `Next` | public | N05a §doc |
| `BotMover.cs:136` | `BotMover` | campo | `AllowTeleport` | public | N05a §doc |
| `BotMover.cs:138` | `BotMover` | propriedade | `ActualPathController` | public | N05a §doc |
| `BotMover.cs:140` | `BotMover` | propriedade | `ActualPathFinder` | public | N05a §doc |
| `BotMover.cs:142` | `BotMover` | propriedade | `CurrentState` | public | N05a §doc |
| `BotMover.cs:144` | `BotMover` | propriedade | `CallstackPathComeFrom` | public | N05a §doc |
| `BotMover.cs:146` | `BotMover` | propriedade | `PrevSuccessLinkedFrom` | public | N05a §doc |
| `BotMover.cs:148` | `BotMover` | propriedade | `PrevPosLinkedTime` | public | N05a §doc |
| `BotMover.cs:150` | `BotMover` | propriedade | `String_0` | public | N05a §doc |
| `BotMover.cs:153` | `BotMover` | propriedade | `Sprinting` | public | N05a §doc |
| `BotMover.cs:156` | `BotMover` | propriedade | `TargetPose` | public | N05a §doc |
| `BotMover.cs:159` | `BotMover` | propriedade | `IsMoving` | public | N05a §doc |
| `BotMover.cs:161` | `BotMover` | propriedade | `TargetPoint` | public | N05a §doc |
| `BotMover.cs:163` | `BotMover` | propriedade | `HasPathAndNoComplete` | public | N05a §doc |
| `BotMover.cs:177` | `BotMover` | propriedade | `DirCurPoint` | public | N05a §doc |
| `BotMover.cs:179` | `BotMover` | propriedade | `PositionOnWay` | public | N05a §doc |
| `BotMover.cs:181` | `BotMover` | propriedade | `DistDestination` | public | N05a §doc |
| `BotMover.cs:184` | `BotMover` | propriedade | `SDistDestination` | public | N05a §doc |
| `BotMover.cs:187` | `BotMover` | propriedade | `NormDirCurPoint` | public | N05a §doc |
| `BotMover.cs:189` | `BotMover` | propriedade | `RealDestPoint` | public | N05a §doc |
| `BotMover.cs:192` | `BotMover` | propriedade | `Pause` | public | N05a §doc |
| `BotMover.cs:194` | `BotMover` | propriedade | `RemainPause` | public | N05a §doc |
| `BotMover.cs:197` | `BotMover` | propriedade | `DestMoveSpeed` | public | N05a §doc |
| `BotMover.cs:199` | `BotMover` | propriedade | `IsImpostorWorks` | public virtual | N05a §doc |
| `BotMover.cs:201` | `BotMover` | propriedade | `Blocked` | public virtual | N05a §doc |
| `BotMover.cs:203` | `BotMover` | propriedade | `NoSprint` | public | N05a §doc |
| `BotMover.cs:205` | `BotMover` | propriedade | `CurrentCornerPoint` | public | N05a §doc |
| `BotMover.cs:207` | `BotMover` | propriedade | `ShallSlowAtStart` | public | N05a §doc |
| `BotMover.cs:209` | `BotMover` | propriedade | `FirstTurnComplete` | public | N05a §doc |
| `BotMover.cs:211` | `BotMover` | propriedade | `FirstTurnBigSpeed` | public | N05a §doc |
| `BotMover.cs:213` | `BotMover` | propriedade | `LastPathSetTime` | public | N05a §doc |
| `BotMover.cs:215` | `BotMover` | propriedade | `LastEndPathTime` | public | N05a §doc |
| `BotMover.cs:229` | `BotMover` | campo | `OnPoseChange` | public | N05a §doc |
| `BotMover.cs:231` | `BotMover` | campo | `OnWayChanged` | public | N05a §doc |
| `BotMover.cs:233` | `BotMover` | método | `Create` | public static | N05a §doc |
| `BotMover.cs:243` | `BotMover` | construtor | `BotMover` |  | N05a §doc |
| `BotMover.cs:255` | `BotMover` | método | `WayChanged` | public virtual | N05a §doc |
| `BotMover.cs:260` | `BotMover` | método | `LastDestination` | public | N05a §doc |
| `BotMover.cs:265` | `BotMover` | método | `SetReachDist` | public | N05a §doc |
| `BotMover.cs:270` | `BotMover` | método | `IsComeTo` | public | N05a §doc |
| `BotMover.cs:290` | `BotMover` | método | `IsPointOnCurrentWay` | public | N05a §doc |
| `BotMover.cs:295` | `BotMover` | método | `Activate` | public virtual | N05a §doc |
| `BotMover.cs:302` | `BotMover` | método | `ManualUpdate` | public virtual | N05a §doc |
| `BotMover.cs:314` | `BotMover` | método | `method_0` | public | N05a §doc |
| `BotMover.cs:318` | `BotMover` | método | `method_1` | public | N05a §doc |
| `BotMover.cs:322` | `BotMover` | método | `method_2` | public | N05a §doc |
| `BotMover.cs:337` | `BotMover` | método | `ManualFixedUpdate` | public | N05a §doc |
| `BotMover.cs:343` | `BotMover` | método | `method_3` | public | N05a §doc |
| `BotMover.cs:358` | `BotMover` | método | `LateFixedUpdate` | public | N05a §doc |
| `BotMover.cs:362` | `BotMover` | método | `ModifVectorByWallSide` | public | N05a §doc |
| `BotMover.cs:372` | `BotMover` | método | `GoToPointNoWay` | public | N05a §doc |
| `BotMover.cs:378` | `BotMover` | método | `GoToByWay` | public virtual | N05a §doc |
| `BotMover.cs:383` | `BotMover` | método | `DoProne` | public | N05a §doc |
| `BotMover.cs:392` | `BotMover` | método | `MovementPause` | public | N05a §doc |
| `BotMover.cs:401` | `BotMover` | método | `MovementResume` | public | N05a §doc |
| `BotMover.cs:406` | `BotMover` | método | `Stop` | public | N05a §doc |
| `BotMover.cs:412` | `BotMover` | método | `SprintPause` | public | N05a §doc |
| `BotMover.cs:417` | `BotMover` | método | `ComputePathLengthToPoint` | public | N05a §doc |
| `BotMover.cs:427` | `BotMover` | método | `SetPose` | public virtual | N05a §doc |
| `BotMover.cs:432` | `BotMover` | método | `Sprint` | public virtual | N05a §doc |
| `BotMover.cs:452` | `BotMover` | método | `SetTargetMoveSpeed` | public | N05a §doc |
| `BotMover.cs:457` | `BotMover` | método | `CalcPath` | public | N05a §doc |
| `BotMover.cs:476` | `BotMover` | método | `OnDrawGizmosPrevWay` | public virtual | N05a §doc |
| `BotMover.cs:485` | `BotMover` | método | `DrawVisionLines` | public | N05a §doc |
| `BotMover.cs:491` | `BotMover` | método | `GoToPoint` | public | N05a §doc |
| `BotMover.cs:496` | `BotMover` | método | `GoToPoint` | public | N05a §doc |
| `BotMover.cs:501` | `BotMover` | método | `CurrentStateGoToPoint` | public | N05a §doc |
| `BotMover.cs:506` | `BotMover` | método | `SetMoverState` | public | N05a §doc |
| `BotMover.cs:511` | `BotMover` | método | `LastTargetPoint` | public | N05a §doc |
| `BotMover.cs:516` | `BotMover` | método | `PrevCorner` | public | N05a §doc |
| `BotMover.cs:521` | `BotMover` | método | `DrawSelectedGizmosWay` | public | N05a §doc |
| `BotMover.cs:529` | `BotMover` | método | `DebugDrawLastPath` | public | N05a §doc |
| `BotMover.cs:534` | `BotMover` | método | `RecalcWay` | public | N05a §doc |
| `BotMover.cs:543` | `BotMover` | método | `CantFindWayErrorTraceLog` | public virtual | N05a §doc |
| `BotMover.cs:549` | `BotMover` | método | `CheckCornerIndexByReachDist` | public abstract | N05a §doc |
| `BotMover.cs:551` | `BotMover` | método | `SetLastContex` | public abstract | N05a §doc |
| `BotMover.cs:553` | `BotMover` | método | `CheckIsOnPoint` | public abstract | N05a §doc |
| `BotMover.cs:555` | `BotMover` | método | `SetPlayerToNavMesh` | public | N05a §doc |
| `BotMover.cs:631` | `BotMover` | método | `method_4` | public | N05a §doc |
| `BotMover.cs:667` | `BotMover` | método | `InertionOffset` | public virtual | N05a §doc |
| `BotMover.cs:672` | `BotMover` | método | `UseFuncAcceleration` | public | N05a §doc |
| `BotMover.cs:677` | `BotMover` | método | `method_5` | public | N05a §doc |
| `BotMover.cs:681` | `BotMover` | método | `method_6` | public | N05a §doc |
| `BotMover.cs:694` | `BotMover` | método | `method_7` | public | N05a §doc |
| `BotMover.cs:699` | `BotMover` | método | `method_8` | public | N05a §doc |
| `BotMover.cs:711` | `BotMover` | método | `method_9` | public | N05a §doc |
| `BotMover.cs:752` | `BotMover` | método | `InertionUpdateOnCoef` | public virtual | N05a §doc |
| `BotMover.cs:756` | `BotMover` | método | `method_10` | public | N05a §doc |
| `BotMover.cs:780` | `BotMover` | método | `method_11` | public | N05a §doc |
| `BotMover.cs:786` | `BotMover` | método | `AllowTeleport` | public | N05a §doc |
| `BotMover.cs:791` | `BotMover` | método | `method_12` | public | N05a §doc |
| `BotMover.cs:828` | `BotMover` | método | `method_13` | public | N05a §doc |
| `BotMover.cs:833` | `BotMover` | método | `method_14` | public | N05a §doc |
| `BotMover.cs:841` | `BotMover` | método | `method_15` | public | N05a §doc |
| `BotMover.cs:846` | `BotMover` | método | `method_16` | public | N05a §doc |
| `BotMover.cs:951` | `BotMover` | método | `CheckForRecalcPath` | public virtual | N05a §doc |
| `BotMover.cs:955` | `BotMover` | método | `method_17` | public | N05a §doc |
| `BotMover.cs:963` | `BotMover` | método | `method_18` | public | N05a §doc |
| `BotMover.cs:976` | `BotMover` | método | `method_19` | public | N05a §doc |
| `BotMover.cs:989` | `BotMover` | método | `Dispose` | public virtual | N05a §doc |
| `BotMover.cs:996` | `BotMover` | método | `SetPointOnWay` | public | N05a §doc |
| `BotMover.cs:1001` | `BotMover` | método | `GetWayPoints` | public | N05a §doc |
| `BotMover.cs:1006` | `BotMover` | método | `TryRelacePathAround` | public | N05a §doc |
| `BotMover.cs:1011` | `BotMover` | método | `FindPointFarThan` | public | N05a §doc |
| `BotMover.cs:1016` | `BotMover` | método | `GetCornersFromIndex` | public | N05a §doc |
| `BotMover.cs:1021` | `BotMover` | método | `Teleport` | public | N05a §doc |
| `GClass494.cs:10` | `GClass494` | campo | `Gclass545_0` | public | N05a §doc |
| `GClass494.cs:13` | `GClass494` | campo | `Bool_0` | public | N05a §doc |
| `GClass494.cs:16` | `GClass494` | campo | `CollisionFlags_0` | public | N05a §doc |
| `GClass494.cs:19` | `GClass494` | campo | `Gclass497_0` | public | N05a §doc |
| `GClass494.cs:22` | `GClass494` | campo | `Float_0` | public const | N05a §doc |
| `GClass494.cs:24` | `GClass494` | propriedade | `IsImpostorWorks` | public override | N05a §doc |
| `GClass494.cs:26` | `GClass494` | propriedade | `Blocked` | public override | N05a §doc |
| `GClass494.cs:28` | `GClass494` | construtor | `GClass494` |  | N05a §doc |
| `GClass494.cs:39` | `GClass494` | método | `InertionUpdateOnCoef` | public override | N05a §doc |
| `GClass494.cs:44` | `GClass494` | método | `Activate` | public override | N05a §doc |
| `GClass494.cs:52` | `GClass494` | método | `method_20` | public | N05a §doc |
| `GClass494.cs:60` | `GClass494` | método | `OnDrawGizmosPrevWay` | public override | N05a §doc |
| `GClass494.cs:65` | `GClass494` | método | `CheckCornerIndexByReachDist` | public override | N05a §doc |
| `GClass494.cs:70` | `GClass494` | método | `SetLastContex` | public override | N05a §doc |
| `GClass494.cs:88` | `GClass494` | método | `CheckIsOnPoint` | public override | N05a §doc |
| `GClass494.cs:103` | `GClass494` | método | `method_21` | public | N05a §doc |
| `GClass494.cs:176` | `GClass494` | método | `InertionOffset` | public override | N05a §doc |
| `GClass494.cs:185` | `GClass494` | método | `Dispose` | public override | N05a §doc |
| `GClass494.cs:194` | `GClass494` | método | `method_22` | public | N05a §doc |
| `GClass493.cs:8` | `GClass493` | construtor | `GClass493` |  | N05a §doc |
| `GClass493.cs:13` | `GClass493` | método | `CheckCornerIndexByReachDist` | public override | N05a §doc |
| `GClass493.cs:18` | `GClass493` | método | `SetLastContex` | public override | N05a §doc |
| `GClass493.cs:22` | `GClass493` | método | `SetPose` | public override | N05a §doc |
| `GClass493.cs:26` | `GClass493` | método | `Sprint` | public override | N05a §doc |
| `GClass493.cs:30` | `GClass493` | método | `GoToByWay` | public override | N05a §doc |
| `GClass493.cs:34` | `GClass493` | método | `ManualUpdate` | public override | N05a §doc |
| `GClass493.cs:57` | `GClass493` | método | `CheckIsOnPoint` | public override | N05a §doc |
| `GClass548.cs:10` | `GClass548` | campo | `BotOwner_0` | public | N05a §doc |
| `GClass548.cs:14` | `GClass548` | campo | `Gclass547_0` | public | N05a §doc |
| `GClass548.cs:17` | `GClass548` | campo | `Dictionary_0` | public | N05a §doc |
| `GClass548.cs:19` | `GClass548` | campo | `OnStateChanged` | public | N05a §doc |
| `GClass548.cs:35` | `GClass548` | propriedade | `DefaultMoverState` | public | N05a §doc |
| `GClass548.cs:37` | `GClass548` | construtor | `GClass548` |  | N05a §doc |
| `GClass548.cs:45` | `GClass548` | método | `method_0` | public | N05a §doc |
| `GClass548.cs:50` | `GClass548` | método | `SetState` | public | N05a §doc |
| `GClass547.cs:11` | `GClass547` | campo | `PathControllerClass` | public | N05a §doc |
| `GClass547.cs:15` | `GClass547` | campo | `EbotMoverState_0` | public | N05a §doc |
| `GClass547.cs:19` | `GClass547` | campo | `BotPathFinderClass` | public | N05a §doc |
| `GClass547.cs:23` | `GClass547` | campo | `Nullable_0` | public | N05a §doc |
| `GClass547.cs:66` | `GClass547` | construtor | `GClass547` |  | N05a §doc |
| `GClass545.cs:6` | `GClass545` | campo | `PrevPosPlayer` | public | N05a §doc |
| `GClass545.cs:8` | `GClass545` | campo | `PrevPosWay` | public | N05a §doc |
| `GClass545.cs:10` | `GClass545` | campo | `TargetPos` | public | N05a §doc |
| `GClass545.cs:12` | `GClass545` | campo | `DirectionMove` | public | N05a §doc |
| `GClass545.cs:14` | `GClass545` | campo | `NextTargetPath` | public | N05a §doc |
| `GClass545.cs:16` | `GClass545` | campo | `RemainDist` | public | N05a §doc |
| `GClass545.cs:18` | `GClass545` | campo | `FrameIndex` | public | N05a §doc |
| `GClass545.cs:20` | `GClass545` | campo | `Used` | public | N05a §doc |
| `GClass497.cs:8` | `GClass497` | campo | `MAX_INERTION` | public const | N05a §doc |
| `GClass497.cs:10` | `GClass497` | campo | `CLAMP_ANG` | public const | N05a §doc |
| `GClass497.cs:13` | `GClass497` | campo | `Vector3_0` | public | N05a §doc |
| `GClass497.cs:16` | `GClass497` | campo | `PathControllerClass` | public | N05a §doc |
| `GClass497.cs:19` | `GClass497` | campo | `Float_0` | public | N05a §doc |
| `GClass497.cs:22` | `GClass497` | campo | `Vector3_1` | public | N05a §doc |
| `GClass497.cs:24` | `GClass497` | propriedade | `InertiaonDownSpeed` | public | N05a §doc |
| `GClass497.cs:26` | `GClass497` | propriedade | `_collectedAngDownSpeed` | public | N05a §doc |
| `GClass497.cs:28` | `GClass497` | construtor | `GClass497` |  | N05a §doc |
| `GClass497.cs:33` | `GClass497` | método | `Activate` | public | N05a §doc |
| `GClass497.cs:43` | `GClass497` | método | `DropOffset` | public | N05a §doc |
| `GClass497.cs:49` | `GClass497` | método | `AddToInertion` | public | N05a §doc |
| `GClass497.cs:93` | `GClass497` | método | `GetOffset` | public | N05a §doc |
| `GClass497.cs:98` | `GClass497` | método | `method_0` | public | N05a §doc |
| `GClass497.cs:103` | `GClass497` | método | `method_1` | public | N05a §doc |
| `GClass497.cs:124` | `GClass497` | método | `method_2` | public | N05a §doc |
| `GClass497.cs:137` | `GClass497` | método | `Dispose` | public | N05a §doc |
| `GClass497.cs:142` | `GClass497` | método | `UpdateOnCoef` | public | N05a §doc |
| `GClass492.cs:9` | `GClass492` | campo | `Vector3_0` | public | N05a §doc |
| `GClass492.cs:12` | `GClass492` | campo | `Vector3_1` | public | N05a §doc |
| `GClass492.cs:15` | `GClass492` | campo | `Bool_0` | public | N05a §doc |
| `GClass492.cs:18` | `GClass492` | campo | `Float_0` | public | N05a §doc |
| `GClass492.cs:21` | `GClass492` | campo | `Float_1` | public const | N05a §doc |
| `GClass492.cs:24` | `GClass492` | campo | `Float_2` | public const | N05a §doc |
| `GClass492.cs:27` | `GClass492` | campo | `Float_3` | public const | N05a §doc |
| `GClass492.cs:30` | `GClass492` | campo | `Float_4` | public const | N05a §doc |
| `GClass492.cs:33` | `GClass492` | campo | `Float_5` | public const | N05a §doc |
| `GClass492.cs:36` | `GClass492` | campo | `Bool_1` | public | N05a §doc |
| `GClass492.cs:38` | `GClass492` | propriedade | `TotalOffset` | public | N05a §doc |
| `GClass492.cs:40` | `GClass492` | propriedade | `NotLinkedOffset` | public | N05a §doc |
| `GClass492.cs:42` | `GClass492` | construtor | `GClass492` |  | N05a §doc |
| `GClass492.cs:48` | `GClass492` | método | `ManualUpdate` | public | N05a §doc |
| `GClass492.cs:94` | `GClass492` | método | `method_0` | public | N05a §doc |
| `GClass492.cs:108` | `GClass492` | método | `method_1` | public | N05a §doc |
| `GClass492.cs:120` | `GClass492` | método | `UpdateTotal` | public | N05a §doc |
| `GClass492.cs:125` | `GClass492` | método | `DropOffset` | public | N05a §doc |
| `GClass496.cs:11` | `Struct14` | campo | `WayPos` | public | N05a §doc |
| `GClass496.cs:13` | `Struct14` | campo | `Pos` | public | N05a §doc |
| `GClass496.cs:15` | `Struct14` | campo | `StartPos` | public | N05a §doc |
| `GClass496.cs:17` | `Struct14` | campo | `Type` | public | N05a §doc |
| `GClass496.cs:21` | `GClass496` | campo | `Int_0` | public const | N05a §doc |
| `GClass496.cs:24` | `GClass496` | campo | `Int_1` | public | N05a §doc |
| `GClass496.cs:27` | `GClass496` | campo | `Struct14_0` | public | N05a §doc |
| `GClass496.cs:29` | `GClass496` | método | `OnDrawGizmosPrevWay` | public | N05a §doc |
| `GClass496.cs:59` | `GClass496` | método | `CantFindWayErrorTraceLog` | public | N05a §doc |
| `GClass496.cs:77` | `GClass496` | método | `AddDebugPos` | public | N05a §doc |
| `GClass496.cs:93` | `GClass496` | método | `method_0` | public | N05a §doc |
| `BotSteering.cs:8` | `BotSteering` | campo | `FirstTurnSpeed` | public | N05a §doc |
| `BotSteering.cs:10` | `BotSteering` | campo | `FirstTurnBigSpeed` | public | N05a §doc |
| `BotSteering.cs:12` | `BotSteering` | campo | `TurnSpeedSprint` | public | N05a §doc |
| `BotSteering.cs:15` | `BotSteering` | campo | `LookDirection_1` | public | N05a §doc |
| `BotSteering.cs:18` | `BotSteering` | campo | `Player` | public | N05a §doc |
| `BotSteering.cs:21` | `BotSteering` | campo | `CustomPoint` | public | N05a §doc |
| `BotSteering.cs:24` | `BotSteering` | campo | `CustomDirection` | public | N05a §doc |
| `BotSteering.cs:27` | `BotSteering` | campo | `OwnerTransform` | public | N05a §doc |
| `BotSteering.cs:30` | `BotSteering` | campo | `BlockSteering` | public | N05a §doc |
| `BotSteering.cs:33` | `BotSteering` | campo | `IsErrorLogged` | public | N05a §doc |
| `BotSteering.cs:36` | `BotSteering` | campo | `IsErrorDirectionLog` | public | N05a §doc |
| `BotSteering.cs:39` | `BotSteering` | propriedade | `Speed` | public | N05a §doc |
| `BotSteering.cs:41` | `BotSteering` | propriedade | `LookDirection` | public | N05a §doc |
| `BotSteering.cs:44` | `BotSteering` | propriedade | `SteeringMode` | public | N05a §doc |
| `BotSteering.cs:46` | `BotSteering` | método | `Create` | public static | N05a §doc |
| `BotSteering.cs:55` | `BotSteering` | construtor | `BotSteering` |  | N05a §doc |
| `BotSteering.cs:63` | `BotSteering` | método | `Activate` | public | N05a §doc |
| `BotSteering.cs:70` | `BotSteering` | método | `ManualFixedUpdate` | public | N05a §doc |
| `BotSteering.cs:75` | `BotSteering` | método | `SetYAngle` | public | N05a §doc |
| `BotSteering.cs:85` | `BotSteering` | método | `LookToPoint` | public | N05a §doc |
| `BotSteering.cs:90` | `BotSteering` | método | `LookToPathDestPoint` | public | N05a §doc |
| `BotSteering.cs:95` | `BotSteering` | método | `LookToMovingDirection` | public | N05a §doc |
| `BotSteering.cs:100` | `BotSteering` | método | `LookToPoint` | public | N05a §doc |
| `BotSteering.cs:107` | `BotSteering` | método | `LookToMovingDirection` | public | N05a §doc |
| `BotSteering.cs:113` | `BotSteering` | método | `LookToDirection` | public | N05a §doc |
| `BotSteering.cs:118` | `BotSteering` | método | `LookToDirection` | public | N05a §doc |
| `BotSteering.cs:128` | `BotSteering` | método | `LookToPathDestPoint` | public | N05a §doc |
| `BotSteering.cs:134` | `BotSteering` | método | `SetYByDir` | public | N05a §doc |
| `BotSteering.cs:139` | `BotSteering` | método | `CalcYByDir` | public | N05a §doc |
| `BotSteering.cs:148` | `BotSteering` | método | `method_0` | public | N05a §doc |
| `BotSteering.cs:153` | `BotSteering` | método | `SetXAngle` | public virtual | N05a §doc |
| `BotSteering.cs:179` | `BotSteering` | método | `Steering` | public virtual | N05a §doc |
| `BotSteering.cs:278` | `BotSteering` | método | `CanSteerToMovingDirection` | public virtual | N05a §doc |
| `GClass498.cs:8` | `GClass498` | construtor | `GClass498` |  | N05a §doc |
| `GClass498.cs:13` | `GClass498` | método | `SetXAngle` | public override | N05a §doc |
| `GClass498.cs:43` | `GClass498` | método | `CanSteerToMovingDirection` | public override | N05a §doc |
| `BotDoorOpener.cs:13` | `Class184` | campo | `botDoorOpener_0` | public | N05a §doc |
| `BotDoorOpener.cs:15` | `Class184` | campo | `pointLookForward` | public | N05a §doc |
| `BotDoorOpener.cs:17` | `Class184` | campo | `pointAfterDoor` | public | N05a §doc |
| `BotDoorOpener.cs:19` | `Class184` | campo | `firstLookDirection` | public | N05a §doc |
| `BotDoorOpener.cs:21` | `Class184` | campo | `magnitude` | public | N05a §doc |
| `BotDoorOpener.cs:23` | `Class184` | campo | `secondLookDirection` | public | N05a §doc |
| `BotDoorOpener.cs:25` | `Class184` | campo | `action_0` | public | N05a §doc |
| `BotDoorOpener.cs:27` | `Class184` | campo | `action_1` | public | N05a §doc |
| `BotDoorOpener.cs:29` | `Class184` | campo | `action_2` | public | N05a §doc |
| `BotDoorOpener.cs:31` | `Class184` | método | `method_0` | public | N05a §doc |
| `BotDoorOpener.cs:104` | `Class184` | método | `method_1` | public | N05a §doc |
| `BotDoorOpener.cs:165` | `Class184` | método | `method_2` | public | N05a §doc |
| `BotDoorOpener.cs:200` | `Class184` | método | `method_3` | public | N05a §doc |
| `BotDoorOpener.cs:211` | `BotDoorOpener` | campo | `DIR_SIDE_MAX_SQRT` | public const | N05a §doc |
| `BotDoorOpener.cs:213` | `BotDoorOpener` | campo | `MAX_DIST_SQR` | public const | N05a §doc |
| `BotDoorOpener.cs:216` | `BotDoorOpener` | campo | `CHECK_RUN_DIST_SQR` | public const | N05a §doc |
| `BotDoorOpener.cs:219` | `BotDoorOpener` | campo | `INTERACT_PERIOD_BREACH` | public const | N05a §doc |
| `BotDoorOpener.cs:222` | `BotDoorOpener` | campo | `OPEN_DIST_SQR` | public const | N05a §doc |
| `BotDoorOpener.cs:225` | `BotDoorOpener` | campo | `PERIOD_DOOR_OPEN` | public const | N05a §doc |
| `BotDoorOpener.cs:228` | `BotDoorOpener` | campo | `PERIOD_FOR_DOOR_FORCED_STAY_OPENED_AFTER_OPEN_BY_BOT` | public const | N05a §doc |
| `BotDoorOpener.cs:231` | `BotDoorOpener` | campo | `STOP_SPRINT_DIST_SQR` | public const | N05a §doc |
| `BotDoorOpener.cs:234` | `BotDoorOpener` | campo | `STOP_SPRINT_PERIOD` | public const | N05a §doc |
| `BotDoorOpener.cs:237` | `BotDoorOpener` | campo | `DIST_TO_INTERACT` | public const | N05a §doc |
| `BotDoorOpener.cs:240` | `BotDoorOpener` | campo | `DIST_SQR_TO_INTERACT` | public const | N05a §doc |
| `BotDoorOpener.cs:242` | `BotDoorOpener` | campo | `NearDoor` | public | N05a §doc |
| `BotDoorOpener.cs:244` | `BotDoorOpener` | campo | `_lastFrameDoorInteractionStatus` | public | N05a §doc |
| `BotDoorOpener.cs:247` | `BotDoorOpener` | campo | `CurrentDoorLink` | public | N05a §doc |
| `BotDoorOpener.cs:250` | `BotDoorOpener` | campo | `Owner` | public | N05a §doc |
| `BotDoorOpener.cs:253` | `BotDoorOpener` | campo | `TraversingEnd` | public | N05a §doc |
| `BotDoorOpener.cs:256` | `BotDoorOpener` | campo | `SearchCloseDoorTime` | public | N05a §doc |
| `BotDoorOpener.cs:259` | `BotDoorOpener` | campo | `ComeToDoorLast` | public | N05a §doc |
| `BotDoorOpener.cs:262` | `BotDoorOpener` | campo | `NextWaitInteractedDoor` | public | N05a §doc |
| `BotDoorOpener.cs:265` | `BotDoorOpener` | campo | `ShallStartInteract` | public | N05a §doc |
| `BotDoorOpener.cs:268` | `BotDoorOpener` | campo | `NextStartStop` | public | N05a §doc |
| `BotDoorOpener.cs:271` | `BotDoorOpener` | campo | `RefreshWayPeriod` | public | N05a §doc |
| `BotDoorOpener.cs:274` | `BotDoorOpener` | campo | `DoBreach` | public | N05a §doc |
| `BotDoorOpener.cs:277` | `BotDoorOpener` | campo | `BreachRolledForCurrentDoor` | public | N05a §doc |
| `BotDoorOpener.cs:280` | `BotDoorOpener` | campo | `InteractPosition` | public | N05a §doc |
| `BotDoorOpener.cs:283` | `BotDoorOpener` | campo | `EnteringDoorSequence` | public | N05a §doc |
| `BotDoorOpener.cs:286` | `BotDoorOpener` | campo | `LastInteractingDoor` | public | N05a §doc |
| `BotDoorOpener.cs:289` | `BotDoorOpener` | campo | `LastInteractingDoorState` | public | N05a §doc |
| `BotDoorOpener.cs:292` | `BotDoorOpener` | campo | `PrevFrameSDistToDoorInteractionPoint` | public | N05a §doc |
| `BotDoorOpener.cs:295` | `BotDoorOpener` | campo | `LastSDistToDoorInteractPointUpdateTime` | public | N05a §doc |
| `BotDoorOpener.cs:298` | `BotDoorOpener` | campo | `NextWantPassCheck` | public | N05a §doc |
| `BotDoorOpener.cs:309` | `BotDoorOpener` | propriedade | `HaveDoorToOpen` | public | N05a §doc |
| `BotDoorOpener.cs:311` | `BotDoorOpener` | propriedade | `Single_0` | public | N05a §doc |
| `BotDoorOpener.cs:314` | `BotDoorOpener` | propriedade | `Interacting` | public | N05a §doc |
| `BotDoorOpener.cs:316` | `BotDoorOpener` | campo | `OnEndInteract` | public | N05a §doc |
| `BotDoorOpener.cs:318` | `BotDoorOpener` | construtor | `BotDoorOpener` |  | N05a §doc |
| `BotDoorOpener.cs:323` | `BotDoorOpener` | método | `ManualUpdate` | public | N05a §doc |
| `BotDoorOpener.cs:375` | `BotDoorOpener` | método | `UpdateDoorInteractionStatus` | public | N05a §doc |
| `BotDoorOpener.cs:407` | `BotDoorOpener` | método | `DogFightHaveNearestDoor` | public | N05a §doc |
| `BotDoorOpener.cs:428` | `BotDoorOpener` | método | `method_0` | public | N05a §doc |
| `BotDoorOpener.cs:437` | `BotDoorOpener` | método | `method_1` | public | N05a §doc |
| `BotDoorOpener.cs:455` | `BotDoorOpener` | método | `method_2` | public | N05a §doc |
| `BotDoorOpener.cs:485` | `BotDoorOpener` | método | `method_3` | public | N05a §doc |
| `BotDoorOpener.cs:528` | `BotDoorOpener` | método | `TraverseDoorLink` | public | N05a §doc |
| `BotDoorOpener.cs:534` | `BotDoorOpener` | método | `Interact` | public | N05a §doc |
| `BotDoorOpener.cs:568` | `BotDoorOpener` | método | `method_4` | public | N05a §doc |
| `BotDoorOpener.cs:574` | `BotDoorOpener` | método | `method_5` | public | N05a §doc |
| `BotDoorOpener.cs:593` | `BotDoorOpener` | método | `method_6` | public | N05a §doc |
| `BotDoorOpener.cs:626` | `BotDoorOpener` | método | `method_7` | public | N05a §doc |
| `BotDoorOpener.cs:737` | `BotDoorOpener` | método | `method_8` | public | N05a §doc |
| `BotDoorOpener.cs:782` | `BotDoorOpener` | método | `method_9` | public | N05a §doc |
| `BotDoorOpener.cs:791` | `BotDoorOpener` | método | `method_10` | public | N05a §doc |
| `BotNearDoorData.cs:9` | `BotNearDoorData` | campo | `RecentlyClosedDoorCheckTime` | public | N05a §doc |
| `BotNearDoorData.cs:12` | `BotNearDoorData` | campo | `StubLinks` | public | N05a §doc |
| `BotNearDoorData.cs:14` | `BotNearDoorData` | método | `Activate` | public | N05a §doc |
| `BotNearDoorData.cs:19` | `BotNearDoorData` | método | `Update` | public | N05a §doc |
| `BotNearDoorData.cs:23` | `BotNearDoorData` | método | `CurrentDoorLinks` | public | N05a §doc |
| `BotNearDoorData.cs:32` | `BotNearDoorData` | método | `GetNearestDoor` | public | N05a §doc |
| `BotNearDoorData.cs:50` | `BotNearDoorData` | método | `DrawGizmosSelected` | public | N05a §doc |
