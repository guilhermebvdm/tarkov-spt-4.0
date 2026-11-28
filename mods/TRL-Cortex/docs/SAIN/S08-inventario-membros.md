# Inventário — SAIN 4.4.3 — S08

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **28** · Linhas: **5603**
- Tipos: **46**
- Ocorrências de patch (atributos + alvos): **25**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/Doors/DoorData.cs` | 77 | DoorDataStruc| S08 | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs` | 411 | DoorOpene| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs` | 207 | BlindFireControlle| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs` | 33 | BotPathCorner, CornerMoveDat| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs` | 815 | IBotPathFinder, BotPathDataManual, Uti| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs` | 238 | EDogFightStatus, DogFigh| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotCornerStatus.cs` | 8 | EBotCornerStatu| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotCornerType.cs` | 12 | EBotCornerTyp| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotMoveStatus.cs` | 11 | EBotMoveStatu| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotSprintStatus.cs` | 12 | EBotSprintStatu| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/ESprintUrgency.cs` | 9 | ESprintUrgenc| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs` | 69 | IBotPathDat| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs` | 372 | LeanClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs` | 200 | PoseClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs` | 121 | ProneClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs` | 658 | SAINMoverClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs` | 225 | SAINVaultClass, SAINVaultPoin| S08 | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs` | 30 | SmoothDampenedFloa| S08 | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs` | 380 | SAINBotUnstuckClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs` | 191 | SoundStruct, HeardSoundSteeringClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs` | 102 | RandomLookClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs` | 247 | SAINSteeringClas| S08 | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs` | 190 | SteerPriorityClas| S08 | S08 §doc |
| `SAIN/Classes/Player/PlayerLocationClass.cs` | 22 | PlayerLocationClas| S08 | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs` | 426 | PlayerMovementController, Uti| S08 | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs` | 149 | DoorHandle| S08 | S08 §doc |
| `SAIN/Helpers/NavMeshHelpers.cs` | 76 | NavMeshHelper| S08 | S08 §doc |
| `SAIN/Patches/MovementPatches.cs` | 312 | SprintLookDirPatch, PlayerSetPosePatch, MovementContextIsAIPatch, CanBeSnappedPatch, GlobalShootSettingsPatch, StopShootCauseAnimatorPatch, PoseStaminaPatch, BotMoverManualUpdatePatch, BotMoverManualFixedUpdatePatch, AimStaminaPatch, CrawlPatch, EncumberedPatc| S08 | S08 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/Doors/DoorData.cs:6` | struct | `DoorDataStruct` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:10` | class | `DoorOpener` | public | BotComponentClassBase | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:11` | class | `BlindFireController` | public | BotBase, IBotClass | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:7` | struct | `BotPathCorner` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:25` | struct | `CornerMoveData` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:12` | interface | `IBotPathFinder` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:40` | class | `BotPathDataManual` | public | IBotPathData | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:724` | class | `Util` | private static |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:10` | enum | `EDogFightStatus` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:18` | class | `DogFight` | public | BotBase | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotCornerStatus.cs:3` | enum | `EBotCornerStatus` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotCornerType.cs:3` | enum | `EBotCornerType` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotMoveStatus.cs:3` | enum | `EBotMoveStatus` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/EBotSprintStatus.cs:3` | enum | `EBotSprintStatus` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/ESprintUrgency.cs:3` | enum | `ESprintUrgency` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:8` | interface | `IBotPathData` | public | IDisposable | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:11` | class | `LeanClass` | public | BotBase | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:11` | class | `PoseClass` | public | BotBase | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:10` | class | `ProneClass` | public | BotBase | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:11` | class | `SAINMoverClass` | public | BotComponentClassBase, IBotPathFinder | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:10` | class | `SAINVaultClass` | public | BotComponentClassBase | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:210` | class | `SAINVaultPoint` | public sealed |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:5` | class | `SmoothDampenedFloat` | public |  | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:12` | class | `SAINBotUnstuckClass` | public | BotComponentClassBase | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:6` | struct | `SoundStruct` | public |  | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:47` | class | `HeardSoundSteeringClass` | public | BotSubClass<SAINSteeringClass>, IBotClass | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:7` | class | `RandomLookClass` | public | BotSubClass<SAINSteeringClass> | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:10` | class | `SAINSteeringClass` | public | BotComponentClassBase | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:8` | class | `SteerPriorityClass` | public | BotSubClass<SAINSteeringClass>(steering) | S08 §doc |
| `SAIN/Classes/Player/PlayerLocationClass.cs:5` | class | `PlayerLocationClass` | public | AIDataBase | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:14` | class | `PlayerMovementController` | public |  | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:354` | class | `Util` | public static |  | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:10` | class | `DoorHandler` | public | GameWorldBase, IGameWorldClass | S08 §doc |
| `SAIN/Helpers/NavMeshHelpers.cs:9` | class | `NavMeshHelpers` | public static |  | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:13` | class | `SprintLookDirPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:64` | class | `PlayerSetPosePatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:98` | class | `MovementContextIsAIPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:116` | class | `CanBeSnappedPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:131` | class | `GlobalShootSettingsPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:146` | class | `StopShootCauseAnimatorPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:161` | class | `PoseStaminaPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:182` | class | `BotMoverManualUpdatePatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:210` | class | `BotMoverManualFixedUpdatePatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:224` | class | `AimStaminaPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:242` | class | `CrawlPatch` | public | ModulePatch | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:261` | class | `EncumberedPatch` | public | ModulePatch | S08 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Patches/MovementPatches.cs:17` | `SprintLookDirPatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.Sprint))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:20` | `SprintLookDirPatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:66` | `PlayerSetPosePatch` | alvo | `AccessTools.Field(typeof(MovementContext), "_player")` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:70` | `PlayerSetPosePatch` | alvo | `AccessTools.Method(typeof(RunStateClass), nameof(RunStateClass.ChangePose))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:73` | `PlayerSetPosePatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:102` | `MovementContextIsAIPatch` | alvo | `AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.IsAI))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:105` | `MovementContextIsAIPatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:120` | `CanBeSnappedPatch` | alvo | `AccessTools.PropertyGetter(typeof(Player), nameof(Player.CanBeSnapped))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:123` | `CanBeSnappedPatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:135` | `GlobalShootSettingsPatch` | alvo | `AccessTools.Method(typeof(BotGlobalShootData), nameof(BotGlobalShootData.Update))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:138` | `GlobalShootSettingsPatch` | atributo | `[PatchPostfix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:150` | `StopShootCauseAnimatorPatch` | alvo | `AccessTools.Method(typeof(ShootData), nameof(ShootData.method_1))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:153` | `StopShootCauseAnimatorPatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:165` | `PoseStaminaPatch` | alvo | `AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.ConsumePoseLevelChange))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:168` | `PoseStaminaPatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:186` | `BotMoverManualUpdatePatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.ManualUpdate))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:189` | `BotMoverManualUpdatePatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:214` | `BotMoverManualFixedUpdatePatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.ManualFixedUpdate))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:217` | `BotMoverManualFixedUpdatePatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:228` | `AimStaminaPatch` | alvo | `AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.Aim))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:231` | `AimStaminaPatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:246` | `CrawlPatch` | alvo | `AccessTools.Method(typeof(BotPathFinderClass), nameof(BotPathFinderClass.method_0))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:249` | `CrawlPatch` | atributo | `[PatchPrefix]` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:265` | `EncumberedPatch` | alvo | `AccessTools.Method(typeof(BasePhysicalClass), nameof(BasePhysicalClass.UpdateWeightLimits))` | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:268` | `EncumberedPatch` | atributo | `[PatchPrefix]` | S08 §doc |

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
| `SAIN/Classes/Bot/Doors/DoorData.cs:8` | `DoorDataStruct` | campo | `DOORS_POSSIBLE_OPEN_DISTANCE_SQR` | private const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:9` | `DoorDataStruct` | campo | `DOORS_POSSIBLE_CLOSE_DISTANCE_SQR` | private const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:10` | `DoorDataStruct` | campo | `DOOR_INTERACTION_INTERVAL` | private const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:11` | `DoorDataStruct` | campo | `DOOR_OPEN_INTERVAL` | private const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:12` | `DoorDataStruct` | campo | `DOOR_CLOSE_INTERVAL` | private const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:14` | `DoorDataStruct` | método | `CanInteractByTime` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:31` | `DoorDataStruct` | método | `OnInteract` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:50` | `DoorDataStruct` | campo | `LastInteractTime` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:51` | `DoorDataStruct` | campo | `LastOpenTime` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:52` | `DoorDataStruct` | campo | `LastCloseTime` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:53` | `DoorDataStruct` | campo | `Link` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:54` | `DoorDataStruct` | campo | `Door` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:55` | `DoorDataStruct` | campo | `CurrentSqrMagnitude` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:56` | `DoorDataStruct` | campo | `Direction` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:57` | `DoorDataStruct` | campo | `DirectionNormal` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:59` | `DoorDataStruct` | método | `ManualUpdate` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorData.cs:67` | `DoorDataStruct` | método | `InRangeToInteract` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:12` | `DoorOpener` | propriedade | `Interacting` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:14` | `DoorOpener` | propriedade | `InteractionType` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:16` | `DoorOpener` | construtor | `DoorOpener` |  | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:22` | `DoorOpener` | campo | `DOOR_UPDATE_INTERVAL` | private const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:24` | `DoorOpener` | propriedade | `_interactionDoors` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:25` | `DoorOpener` | propriedade | `_allDoors` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:26` | `DoorOpener` | propriedade | `CurrentVoxel` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:28` | `DoorOpener` | método | `TryInteractWithDoor` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:47` | `DoorOpener` | método | `GetActiveDoor` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:56` | `DoorOpener` | método | `SelectDoor` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:58` | `DoorOpener` | campo | `RAY_LENGTH` | const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:105` | `DoorOpener` | método | `Clear` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:115` | `DoorOpener` | campo | `_interactionDoorIndex` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:117` | `DoorOpener` | método | `SearchForDoors` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:158` | `DoorOpener` | método | `FindDoorFromCollider` | private static | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:183` | `DoorOpener` | método | `RaycastToDoors` | private static | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:192` | `DoorOpener` | campo | `SPHERECAST_RADIUS` | const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:193` | `DoorOpener` | campo | `SPHERECAST_DISTANCE` | const | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:285` | `DoorOpener` | método | `IsDoorOpenable` | private static | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:300` | `DoorOpener` | campo | `_nextDoorUpdateTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:302` | `DoorOpener` | método | `CanInteract` | private static | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:315` | `DoorOpener` | método | `InteractWithDoor` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:356` | `DoorOpener` | método | `ShallKickOpen` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:370` | `DoorOpener` | método | `WantToKick` | private | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:399` | `DoorOpener` | método | `IsDoorPullOpen` | public static | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:409` | `DoorOpener` | campo | `ActiveDoor` | public | S08 §doc |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:410` | `DoorOpener` | campo | `_doorInteractionEndTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:13` | `BlindFireController` | construtor | `BlindFireController` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:16` | `BlindFireController` | método | `CheckAllowBlindFire` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:58` | `BlindFireController` | método | `ManualUpdate` | public override | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:130` | `BlindFireController` | método | `TryShoot` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:138` | `BlindFireController` | campo | `_nextUpdateAimTargetTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:139` | `BlindFireController` | campo | `_nextBlindFireCheck` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:140` | `BlindFireController` | campo | `_blindFire` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:142` | `BlindFireController` | campo | `_manualShooting` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:144` | `BlindFireController` | método | `ResetBlindFire` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:159` | `BlindFireController` | campo | `BlindFireTargetPos` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:171` | `BlindFireController` | campo | `_changeBlindFireTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:173` | `BlindFireController` | método | `checkBlindFire` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:200` | `BlindFireController` | método | `SetBlindFire` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:9` | `BotPathCorner` | método | `GetPercentageOfCornerComplete` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:15` | `BotPathCorner` | campo | `Status` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:16` | `BotPathCorner` | campo | `Type` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:17` | `BotPathCorner` | campo | `Index` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:18` | `BotPathCorner` | campo | `Position` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:19` | `BotPathCorner` | campo | `DirectionFromPrevious` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:20` | `BotPathCorner` | campo | `DirectionToNext` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:21` | `BotPathCorner` | campo | `TimeStarted` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:22` | `BotPathCorner` | campo | `TimeComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:27` | `CornerMoveData` | campo | `CornerDirectionFromBot` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:28` | `CornerMoveData` | campo | `CornerDirectionFromBotNormal` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:29` | `CornerMoveData` | campo | `Dot` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:30` | `CornerMoveData` | campo | `SqrMagnitude` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:31` | `CornerMoveData` | campo | `PercentageComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:32` | `CornerMoveData` | campo | `Magnitude` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:14` | `IBotPathFinder` | propriedade | `ActivePath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:15` | `IBotPathFinder` | propriedade | `Moving` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:16` | `IBotPathFinder` | propriedade | `Running` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:17` | `IBotPathFinder` | propriedade | `Crawling` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:19` | `IBotPathFinder` | campo | `OnPathComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:21` | `IBotPathFinder` | método | `PathComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:26` | `IBotPathFinder` | campo | `OnPathCornerSet` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:28` | `IBotPathFinder` | método | `PathCornerSet` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:33` | `IBotPathFinder` | campo | `OnPathCornerComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:35` | `IBotPathFinder` | método | `PathCornerComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:37` | `IBotPathFinder` | método | `PathSteeringTicked` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:42` | `BotPathDataManual` | propriedade | `PathFinder` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:44` | `BotPathDataManual` | método | `TickPath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:131` | `BotPathDataManual` | método | `CheckCornerComplete` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:149` | `BotPathDataManual` | método | `CanProceedWithPath` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:164` | `BotPathDataManual` | método | `UpdateSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:169` | `BotPathDataManual` | método | `RequestStartSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:176` | `BotPathDataManual` | método | `RequestEndSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:182` | `BotPathDataManual` | propriedade | `SprintReason` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:184` | `BotPathDataManual` | propriedade | `Crawling` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:186` | `BotPathDataManual` | método | `RequestStartCrawl` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:191` | `BotPathDataManual` | método | `RequestEndCrawl` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:213` | `BotPathDataManual` | propriedade | `CurrentIndex` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:214` | `BotPathDataManual` | propriedade | `CurrentCornerMoveData` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:216` | `BotPathDataManual` | propriedade | `Status` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:217` | `BotPathDataManual` | propriedade | `DestinationReachDistance` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:218` | `BotPathDataManual` | propriedade | `Destination` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:219` | `BotPathDataManual` | propriedade | `NavMeshPath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:221` | `BotPathDataManual` | propriedade | `PathCorners` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:222` | `BotPathDataManual` | propriedade | `PathPoints` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:224` | `BotPathDataManual` | propriedade | `CurrentSprintStatus` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:225` | `BotPathDataManual` | propriedade | `SprintUrgency` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:226` | `BotPathDataManual` | propriedade | `WantToSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:228` | `BotPathDataManual` | propriedade | `PathRecalcRequested` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:230` | `BotPathDataManual` | propriedade | `TimeStarted` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:232` | `BotPathDataManual` | propriedade | `PathLength` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:234` | `BotPathDataManual` | propriedade | `StartPosition` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:236` | `BotPathDataManual` | propriedade | `PausedRequested` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:237` | `BotPathDataManual` | propriedade | `CancelRequested` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:254` | `BotPathDataManual` | propriedade | `PathStatus` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:256` | `BotPathDataManual` | propriedade | `Id` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:261` | `BotPathDataManual` | método | `Initialize` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:282` | `BotPathDataManual` | campo | `_lastCheckStuckTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:283` | `BotPathDataManual` | campo | `_timeNotMoving` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:284` | `BotPathDataManual` | campo | `_lastCheckedMoveData` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:285` | `BotPathDataManual` | campo | `_unpauseTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:286` | `BotPathDataManual` | campo | `_pauseStartTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:287` | `BotPathDataManual` | campo | `_cancelTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:288` | `BotPathDataManual` | campo | `_moveID` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:290` | `BotPathDataManual` | campo | `Bot` | protected readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:292` | `BotPathDataManual` | método | `CreatePath` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:310` | `BotPathDataManual` | método | `TryUpdatePath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:314` | `BotPathDataManual` | campo | `MIN_DIST_CHANGE_DESTINATION` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:324` | `BotPathDataManual` | método | `RecalcPath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:329` | `BotPathDataManual` | método | `GetCurrentCorner` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:334` | `BotPathDataManual` | método | `GetLastCorner` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:339` | `BotPathDataManual` | método | `Pause` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:355` | `BotPathDataManual` | método | `UnPause` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:368` | `BotPathDataManual` | método | `Cancel` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:378` | `BotPathDataManual` | método | `Start` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:387` | `BotPathDataManual` | método | `Stop` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:395` | `BotPathDataManual` | método | `ClearCachedData` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:422` | `BotPathDataManual` | método | `Dispose` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:427` | `BotPathDataManual` | método | `InteractWithDoor` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:464` | `BotPathDataManual` | método | `CheckPaused` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:483` | `BotPathDataManual` | método | `CheckStuck` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:550` | `BotPathDataManual` | método | `CheckObjectInWay` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:577` | `BotPathDataManual` | método | `BotPosition` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:584` | `BotPathDataManual` | método | `CornerReachDist` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:591` | `BotPathDataManual` | método | `StartCorner` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:601` | `BotPathDataManual` | método | `CompleteCorner` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:610` | `BotPathDataManual` | método | `SetSprint` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:615` | `BotPathDataManual` | método | `CalculateMoveData` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:635` | `BotPathDataManual` | campo | `START_SPRINT_CORNER_MIN_DIST` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:640` | `BotPathDataManual` | campo | `SPRINT_CORNER_DIR_ANGLE_MAX` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:642` | `BotPathDataManual` | método | `GetSprintStatus` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:691` | `BotPathDataManual` | método | `CheckSprintSteering` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:719` | `BotPathDataManual` | método | `SetDestinationReachDistance` | internal | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:726` | `Util` | método | `PrepareBot` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:743` | `Util` | método | `FindCornerType` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:759` | `Util` | método | `StopVanillaMover` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:775` | `Util` | método | `DrawMoverDebug` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:783` | `Util` | método | `FindStartSprintStamina` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:794` | `Util` | método | `FindEndSprintStamina` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:805` | `Util` | método | `ShallPauseSprintStamina` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:810` | `Util` | método | `ShallStartSprintStamina` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:20` | `DogFight` | propriedade | `Status` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:22` | `DogFight` | construtor | `DogFight` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:25` | `DogFight` | método | `ResetDogFightStatus` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:33` | `DogFight` | método | `DogFightMove` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:119` | `DogFight` | método | `BackUpFromEnemy` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:142` | `DogFight` | campo | `_updateDogFightTimer` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:144` | `DogFight` | método | `findBackupTarget` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:162` | `DogFight` | método | `canMoveToEnemy` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:167` | `DogFight` | campo | `_enemyTimeSinceSeenThreshold` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:169` | `DogFight` | método | `findStrafePoint` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:180` | `DogFight` | campo | `MaxIterations` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:203` | `DogFight` | método | `findStrafePoint2` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/DogFight.cs:237` | `DogFight` | campo | `dogFightPath` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:10` | `IBotPathData` | propriedade | `Moving` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:11` | `IBotPathData` | propriedade | `Running` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:13` | `IBotPathData` | propriedade | `PathFinder` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:18` | `IBotPathData` | propriedade | `CurrentSprintStatus` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:23` | `IBotPathData` | propriedade | `SprintUrgency` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:29` | `IBotPathData` | método | `UpdateSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:34` | `IBotPathData` | propriedade | `WantToSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:36` | `IBotPathData` | método | `RequestStartSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:37` | `IBotPathData` | método | `RequestEndSprint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:39` | `IBotPathData` | propriedade | `SprintReason` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:41` | `IBotPathData` | propriedade | `Crawling` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:42` | `IBotPathData` | método | `RequestStartCrawl` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:43` | `IBotPathData` | método | `RequestEndCrawl` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:45` | `IBotPathData` | propriedade | `CurrentIndex` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:46` | `IBotPathData` | propriedade | `CurrentCornerMoveData` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:47` | `IBotPathData` | propriedade | `Status` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:48` | `IBotPathData` | propriedade | `StartPosition` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:49` | `IBotPathData` | propriedade | `Destination` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:50` | `IBotPathData` | propriedade | `PathCorners` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:51` | `IBotPathData` | propriedade | `PathPoints` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:52` | `IBotPathData` | propriedade | `TimeStarted` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:53` | `IBotPathData` | propriedade | `PathLength` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:54` | `IBotPathData` | propriedade | `OnLastCorner` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:55` | `IBotPathData` | propriedade | `CurrentCornerDistanceSqr` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:56` | `IBotPathData` | propriedade | `DestinationReachDistance` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:58` | `IBotPathData` | propriedade | `PathStatus` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:59` | `IBotPathData` | propriedade | `NavMeshPath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:61` | `IBotPathData` | método | `Start` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:62` | `IBotPathData` | método | `Pause` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:63` | `IBotPathData` | método | `UnPause` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:64` | `IBotPathData` | método | `Cancel` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:65` | `IBotPathData` | método | `RecalcPath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:67` | `IBotPathData` | método | `GetCurrentCorner` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:68` | `IBotPathData` | método | `GetLastCorner` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:13` | `LeanClass` | campo | `LEAN_UPDATE_FOUND_FREQ` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:14` | `LeanClass` | campo | `LEAN_UPDATE_NOT_FOUND_FREQ` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:15` | `LeanClass` | campo | `LEAN_RAYCAST_OFFSET_DIST` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:16` | `LeanClass` | campo | `LEAN_MAX_RAYCAST_DIST` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:17` | `LeanClass` | campo | `RESET_LEAN_AFTER_TIME` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:18` | `LeanClass` | campo | `MAX_CORNER_DISTANCE_LEAN` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:19` | `LeanClass` | campo | `MAX_CORNER_DISTANCE_LEAN_SQR` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:21` | `LeanClass` | propriedade | `LeanDirection` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:22` | `LeanClass` | propriedade | `LastLeanDirection` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:23` | `LeanClass` | propriedade | `CanLeanByState` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:24` | `LeanClass` | propriedade | `IsRaycastLeaning` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:25` | `LeanClass` | propriedade | `LeanAngleValue` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:27` | `LeanClass` | construtor | `LeanClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:33` | `LeanClass` | campo | `DontLean` | private static readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:35` | `LeanClass` | método | `ManualUpdate` | public override | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:42` | `LeanClass` | método | `SetTilt` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:64` | `LeanClass` | método | `FastLean` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:78` | `LeanClass` | método | `UpdateLeanSetting` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:101` | `LeanClass` | método | `CheckCanLeanByState` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:143` | `LeanClass` | método | `FindLean` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:174` | `LeanClass` | método | `FindLeanFromBlindCornerAngle` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:204` | `LeanClass` | campo | `_stopHoldLeanTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:211` | `LeanClass` | método | `HoldLean` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:219` | `LeanClass` | método | `ResetHoldLean` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:224` | `LeanClass` | campo | `_leanTimer` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:226` | `LeanClass` | método | `ResetLean` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:231` | `LeanClass` | método | `FindLeanDirectionRayCast` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:280` | `LeanClass` | método | `GetSettingFromResults` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:305` | `LeanClass` | método | `CheckOffSetRay` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:337` | `LeanClass` | método | `LineOfSight` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:344` | `LeanClass` | método | `FindOffset` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:357` | `LeanClass` | propriedade | `DirectLineOfSight` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:359` | `LeanClass` | propriedade | `LeftLos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:360` | `LeanClass` | propriedade | `LeftLosPos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:362` | `LeanClass` | propriedade | `LeftHalfLos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:363` | `LeanClass` | propriedade | `LeftHalfLosPos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:365` | `LeanClass` | propriedade | `RightLos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:366` | `LeanClass` | propriedade | `RightLosPos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:368` | `LeanClass` | propriedade | `RightHalfLos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:369` | `LeanClass` | propriedade | `RightHalfLosPos` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:371` | `LeanClass` | campo | `_timeLastLeaned` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:13` | `PoseClass` | construtor | `PoseClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:16` | `PoseClass` | método | `ManualUpdate` | public override | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:36` | `PoseClass` | método | `SetPlayerPoseLevel` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:43` | `PoseClass` | campo | `poseChangeSpeedCoef` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:51` | `PoseClass` | método | `SetTargetSpeed` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:56` | `PoseClass` | método | `SetPlayerSpeed` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:58` | `PoseClass` | campo | `SPEED_CHANGE_SPEED_COEF` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:67` | `PoseClass` | método | `SetPoseToCover` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:81` | `PoseClass` | método | `SetTargetPose` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:87` | `PoseClass` | método | `canChangePose` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:92` | `PoseClass` | campo | `_stopSprintAndPoseChangeTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:94` | `PoseClass` | método | `SetTargetPose` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:104` | `PoseClass` | propriedade | `ObjectTargetPoseCover` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:106` | `PoseClass` | método | `FindObjectsInFront` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:123` | `PoseClass` | propriedade | `UpdateFindObjectTimer` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:124` | `PoseClass` | propriedade | `UpdateFindObjectInCoverTimer` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:126` | `PoseClass` | método | `FindCrouchFromCover` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:145` | `PoseClass` | método | `FindCrouchHeightRaycast` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:147` | `PoseClass` | campo | `StartHeight` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:148` | `PoseClass` | campo | `max` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:149` | `PoseClass` | campo | `heightStep` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:173` | `PoseClass` | método | `FindCrouchHeightColliderSphereCast` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:192` | `PoseClass` | método | `FindCrouchHeight` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:194` | `PoseClass` | campo | `min` | const | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:198` | `PoseClass` | propriedade | `PoseValue` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:199` | `PoseClass` | propriedade | `SpeedValue` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:12` | `ProneClass` | propriedade | `_nextChangeProneTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:13` | `ProneClass` | propriedade | `_canshoot` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:14` | `ProneClass` | propriedade | `_nextCheckShootTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:16` | `ProneClass` | construtor | `ProneClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:19` | `ProneClass` | método | `SetProne` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:24` | `ProneClass` | método | `ShallProne` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:49` | `ProneClass` | método | `ShallProneHide` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:98` | `ProneClass` | método | `CheckShootProne` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:110` | `ProneClass` | método | `CanShootFromProne` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:33` | `SAINMoverClass` | campo | `OnPathComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:35` | `SAINMoverClass` | campo | `OnPathCornerSet` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:37` | `SAINMoverClass` | campo | `OnPathCornerComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:39` | `SAINMoverClass` | construtor | `SAINMoverClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:52` | `SAINMoverClass` | método | `ManualUpdate` | public override | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:77` | `SAINMoverClass` | método | `CheckTickPath` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:99` | `SAINMoverClass` | propriedade | `DogFight` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:101` | `SAINMoverClass` | método | `PathComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:138` | `SAINMoverClass` | campo | `_activePath` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:139` | `SAINMoverClass` | campo | `_preparedPath1` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:140` | `SAINMoverClass` | campo | `_preparedPath2` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:142` | `SAINMoverClass` | método | `RunToPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:185` | `SAINMoverClass` | método | `RunToPointByWay` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:245` | `SAINMoverClass` | campo | `BASE_DESTINATION_REACH_DIST` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:247` | `SAINMoverClass` | método | `WalkToPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:283` | `SAINMoverClass` | método | `WalkToPointByWay` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:336` | `SAINMoverClass` | método | `TryUpdatePath` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:341` | `SAINMoverClass` | método | `TriggerNewMove` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:361` | `SAINMoverClass` | método | `TriggerRecalcPath` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:376` | `SAINMoverClass` | método | `WantsPatrolStance` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:384` | `SAINMoverClass` | método | `CanSetPatrol` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:412` | `SAINMoverClass` | método | `Dispose` | public override | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:420` | `SAINMoverClass` | campo | `_disposing` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:422` | `SAINMoverClass` | propriedade | `BlindFire` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:423` | `SAINMoverClass` | propriedade | `Lean` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:424` | `SAINMoverClass` | propriedade | `Pose` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:425` | `SAINMoverClass` | propriedade | `Prone` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:427` | `SAINMoverClass` | método | `CrawlToPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:432` | `SAINMoverClass` | método | `CanGoToPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:456` | `SAINMoverClass` | método | `GoToCoverPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:474` | `SAINMoverClass` | método | `CanGoToCoverPoint` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:493` | `SAINMoverClass` | método | `TryRecalcCoverPointPath` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:509` | `SAINMoverClass` | método | `SetTargetPose` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:514` | `SAINMoverClass` | método | `SetTargetMoveSpeed` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:519` | `SAINMoverClass` | método | `Stop` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:525` | `SAINMoverClass` | método | `PauseMovement` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:530` | `SAINMoverClass` | método | `RecalcPath` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:538` | `SAINMoverClass` | método | `TryJump` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:550` | `SAINMoverClass` | método | `TryVault` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:560` | `SAINMoverClass` | propriedade | `TimeLastJumped` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:561` | `SAINMoverClass` | propriedade | `TimeLastVaulted` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:563` | `SAINMoverClass` | método | `UpdateStance` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:594` | `SAINMoverClass` | método | `CheckSetBotToNavMesh` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:629` | `SAINMoverClass` | método | `PathCornerSet` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:634` | `SAINMoverClass` | método | `PathCornerComplete` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:639` | `SAINMoverClass` | método | `PathSteeringTicked` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:645` | `SAINMoverClass` | campo | `_ungroundedTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:646` | `SAINMoverClass` | campo | `_movingTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:648` | `SAINMoverClass` | campo | `_timeAfterJumpVaultReset` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:654` | `SAINMoverClass` | campo | `_nextJumpTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:656` | `SAINMoverClass` | campo | `CHANGE_STANCE_INTERVAL` | private const | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:657` | `SAINMoverClass` | campo | `_nextChangeStanceTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:12` | `SAINVaultClass` | construtor | `SAINVaultClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:18` | `SAINVaultClass` | campo | `GlobalVaultPoints` | public static readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:20` | `SAINVaultClass` | método | `DebugCheckObstacles` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:25` | `SAINVaultClass` | método | `DebugVaultPointCount` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:34` | `SAINVaultClass` | campo | `DebugTimer` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:36` | `SAINVaultClass` | campo | `CurrentVaultPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:37` | `SAINVaultClass` | campo | `VaultPointHistory` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:39` | `SAINVaultClass` | método | `FindVaultPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:50` | `SAINVaultClass` | método | `FindVaultPoint` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:96` | `SAINVaultClass` | método | `SpherecastCheck` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:125` | `SAINVaultClass` | método | `CheckObstacleForVault` | public static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:148` | `SAINVaultClass` | método | `TryVaulting` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:173` | `SAINVaultClass` | método | `CanVault` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:212` | `SAINVaultPoint` | campo | `PointCount` | private static | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:214` | `SAINVaultPoint` | construtor | `SAINVaultPoint` |  | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:222` | `SAINVaultPoint` | campo | `Position` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:223` | `SAINVaultPoint` | campo | `TimeCreated` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:224` | `SAINVaultPoint` | campo | `ID` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:7` | `SmoothDampenedFloat` | propriedade | `LastSmoothedValue` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:8` | `SmoothDampenedFloat` | propriedade | `TargetValue` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:10` | `SmoothDampenedFloat` | método | `Get` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:22` | `SmoothDampenedFloat` | método | `Set` | public | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:27` | `SmoothDampenedFloat` | campo | `_smoothingValue` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:28` | `SmoothDampenedFloat` | campo | `_maxVelocity` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:29` | `SmoothDampenedFloat` | campo | `_velocity` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:14` | `SAINBotUnstuckClass` | construtor | `SAINBotUnstuckClass` |  | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:20` | `SAINBotUnstuckClass` | método | `Init` | public override | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:27` | `SAINBotUnstuckClass` | método | `CheckIfPositionChanged` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:35` | `SAINBotUnstuckClass` | campo | `DistThreshold` | const | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:51` | `SAINBotUnstuckClass` | método | `Teleport` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:66` | `SAINBotUnstuckClass` | método | `IsHumanVisible` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:71` | `SAINBotUnstuckClass` | método | `IsHumanClose` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:90` | `SAINBotUnstuckClass` | campo | `_botStuckAfterVault` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:92` | `SAINBotUnstuckClass` | método | `TryVault` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:106` | `SAINBotUnstuckClass` | campo | `_nextVaultCheckTime` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:107` | `SAINBotUnstuckClass` | campo | `DontUnstuckMe` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:109` | `SAINBotUnstuckClass` | campo | `DontUnstuckTheseTypes` | private static readonly | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:111` | `SAINBotUnstuckClass` | método | `checkResetPathFromVault` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:120` | `SAINBotUnstuckClass` | campo | `_botVaulted` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:121` | `SAINBotUnstuckClass` | campo | `_botVaultedTime` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:123` | `SAINBotUnstuckClass` | método | `TryAutoVault` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:147` | `SAINBotUnstuckClass` | método | `ManualUpdate` | public override | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:160` | `SAINBotUnstuckClass` | método | `StartCoroutine` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:168` | `SAINBotUnstuckClass` | campo | `_botUnstuckCoroutine` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:170` | `SAINBotUnstuckClass` | método | `BotUnstuck` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:184` | `SAINBotUnstuckClass` | campo | `_minDistance` | private const | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:185` | `SAINBotUnstuckClass` | campo | `_maxDistance` | private const | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:186` | `SAINBotUnstuckClass` | campo | `_pathLengthCoef` | private const | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:187` | `SAINBotUnstuckClass` | campo | `_minDistancePathLength` | private const | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:191` | `SAINBotUnstuckClass` | método | `CheckIfTeleport` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:198` | `SAINBotUnstuckClass` | campo | `minTeleDist` | const | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:274` | `SAINBotUnstuckClass` | campo | `IsTeleporting` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:276` | `SAINBotUnstuckClass` | método | `ShallCheckPlayer` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:285` | `SAINBotUnstuckClass` | método | `TeleportWithLimit` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:294` | `SAINBotUnstuckClass` | campo | `teleportTimer` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:296` | `SAINBotUnstuckClass` | propriedade | `PathController` | public | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:298` | `SAINBotUnstuckClass` | método | `CalcPath` | private static | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:317` | `SAINBotUnstuckClass` | método | `CheckPathLength` | private static | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:340` | `SAINBotUnstuckClass` | método | `GetHumanPlayers` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:357` | `SAINBotUnstuckClass` | campo | `_pathToPlayer` | private static | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:358` | `SAINBotUnstuckClass` | campo | `_humanPlayers` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:364` | `SAINBotUnstuckClass` | propriedade | `TimeStuck` | public | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:366` | `SAINBotUnstuckClass` | campo | `_checkPositionTimer` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:368` | `SAINBotUnstuckClass` | campo | `_lastPos` | private | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:375` | `SAINBotUnstuckClass` | propriedade | `TimeStartedChangingPosition` | public | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:377` | `SAINBotUnstuckClass` | propriedade | `BotIsStuck` | public | S08 §doc |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:379` | `SAINBotUnstuckClass` | propriedade | `BotHasChangedPosition` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:8` | `SoundStruct` | campo | `TIME_TO_LOOK` | private const | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:9` | `SoundStruct` | campo | `TIME_TO_CLEAR` | private const | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:11` | `SoundStruct` | construtor | `SoundStruct` |  | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:17` | `SoundStruct` | campo | `Enemy` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:19` | `SoundStruct` | campo | `Place` | public readonly | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:49` | `HeardSoundSteeringClass` | propriedade | `LastHeardDanger` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:50` | `HeardSoundSteeringClass` | propriedade | `LastHeardVisibleDanger` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:52` | `HeardSoundSteeringClass` | construtor | `HeardSoundSteeringClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:55` | `HeardSoundSteeringClass` | método | `Init` | public override | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:61` | `HeardSoundSteeringClass` | método | `ManualUpdate` | public override | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:67` | `HeardSoundSteeringClass` | método | `checkClearPlaces` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:83` | `HeardSoundSteeringClass` | campo | `_nextCheckClearTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:84` | `HeardSoundSteeringClass` | campo | `CHECK_CLEAR_FREQ` | private const | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:86` | `HeardSoundSteeringClass` | método | `clearPlace` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:104` | `HeardSoundSteeringClass` | método | `Dispose` | public override | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:110` | `HeardSoundSteeringClass` | método | `LookToHeardPosition` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:147` | `HeardSoundSteeringClass` | método | `enemyHeard` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:178` | `HeardSoundSteeringClass` | método | `setLastVisSound` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:9` | `RandomLookClass` | construtor | `RandomLookClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:12` | `RandomLookClass` | método | `UpdateRandomLook` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:31` | `RandomLookClass` | método | `FindRandomLookPos` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:68` | `RandomLookClass` | método | `GenerateRandomLookPos` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:70` | `RandomLookClass` | campo | `MaxIterations` | const | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:71` | `RandomLookClass` | campo | `RaycastDistance` | const | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:99` | `RandomLookClass` | campo | `_randomLookPoint` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:100` | `RandomLookClass` | campo | `_randomLookTime` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:101` | `RandomLookClass` | campo | `_lookRandomToggle` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:12` | `SAINSteeringClass` | construtor | `SAINSteeringClass` |  | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:31` | `SAINSteeringClass` | propriedade | `EnemySteerDir` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:38` | `SAINSteeringClass` | método | `SteerByPriority` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:88` | `SAINSteeringClass` | método | `LookToLastKnownEnemyPosition` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:98` | `SAINSteeringClass` | método | `LookToMovingDirection` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:117` | `SAINSteeringClass` | método | `LookToPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:126` | `SAINSteeringClass` | método | `LookToFloorPoint` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:131` | `SAINSteeringClass` | método | `LookToEnemy` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:139` | `SAINSteeringClass` | método | `LookToRandomPosition` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:148` | `SAINSteeringClass` | método | `AngleToPointFromLookDir` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:154` | `SAINSteeringClass` | método | `AngleToDirectionFromLookDir` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:159` | `SAINSteeringClass` | método | `Init` | public override | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:165` | `SAINSteeringClass` | método | `ManualUpdate` | public override | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:171` | `SAINSteeringClass` | método | `Dispose` | public override | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:177` | `SAINSteeringClass` | método | `FindLastKnownTarget` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:196` | `SAINSteeringClass` | método | `LookToUnderFirePos` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:205` | `SAINSteeringClass` | método | `LookToLastHitPos` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:224` | `SAINSteeringClass` | método | `IsLookingAtPoint` | internal | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:232` | `SAINSteeringClass` | método | `TickPlayerSteering` | internal | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:237` | `SAINSteeringClass` | campo | `_targetLookDirection` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:239` | `SAINSteeringClass` | propriedade | `HeardSoundSteering` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:240` | `SAINSteeringClass` | campo | `_randomLook` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:241` | `SAINSteeringClass` | campo | `_steerPriorityClass` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:10` | `SteerPriorityClass` | propriedade | `CurrentSteerPriority` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:11` | `SteerPriorityClass` | propriedade | `LastSteerPriority` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:12` | `SteerPriorityClass` | propriedade | `EnemyWhoLastShotMe` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:17` | `SteerPriorityClass` | campo | `Steer_TimeSinceLocationKnown_Threshold` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:22` | `SteerPriorityClass` | campo | `Steer_TimeSinceSeen_Long` | private readonly | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:24` | `SteerPriorityClass` | método | `GetCurrentSteerPriority` | public | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:37` | `SteerPriorityClass` | método | `FindSteerPriority` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:67` | `SteerPriorityClass` | método | `StrickChecks` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:90` | `SteerPriorityClass` | método | `ReactiveSteering` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:106` | `SteerPriorityClass` | método | `SenseSteering` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:128` | `SteerPriorityClass` | método | `HeardThreat` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:145` | `SteerPriorityClass` | método | `EnemyShotMe` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:164` | `SteerPriorityClass` | método | `LookToAimTarget` | private | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:169` | `SteerPriorityClass` | método | `CanSeeAndShoot` | private static | S08 §doc |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:174` | `SteerPriorityClass` | método | `EnemyVisible` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerLocationClass.cs:7` | `PlayerLocationClass` | propriedade | `BunkerDepth` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerLocationClass.cs:8` | `PlayerLocationClass` | propriedade | `InBunker` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerLocationClass.cs:10` | `PlayerLocationClass` | construtor | `PlayerLocationClass` |  | S08 §doc |
| `SAIN/Classes/Player/PlayerLocationClass.cs:13` | `PlayerLocationClass` | método | `UpdateEnvironment` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:21` | `PlayerMovementController` | propriedade | `TurnData` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:23` | `PlayerMovementController` | método | `UpdateTurnSettings` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:33` | `PlayerMovementController` | método | `UpdateBotTurnData` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:38` | `PlayerMovementController` | método | `RotatePlayer` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:50` | `PlayerMovementController` | método | `UpdateRandomSway` | private | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:67` | `PlayerMovementController` | método | `SetPlayerSpeed` | private | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:69` | `PlayerMovementController` | campo | `SLOW_COEF` | const | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:86` | `PlayerMovementController` | método | `ChangeSpeed` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:94` | `PlayerMovementController` | método | `CheckCanSprintByDistanceRemaining` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:112` | `PlayerMovementController` | método | `SetWantToSprint` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:117` | `PlayerMovementController` | campo | `_wantToSprint` | private | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:122` | `PlayerMovementController` | método | `SetTargetMoveSpeed` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:127` | `PlayerMovementController` | campo | `_targetMoveSpeed` | private | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:129` | `PlayerMovementController` | campo | `RandomSwayOffset` | private | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:131` | `PlayerMovementController` | método | `CalcRandomSway` | private | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:152` | `PlayerMovementController` | campo | `loopTime` | private | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:154` | `PlayerMovementController` | método | `SetTargetLookDirection` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:161` | `PlayerMovementController` | método | `SetXAngle` | public virtual | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:182` | `PlayerMovementController` | método | `SetYAngle` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:190` | `PlayerMovementController` | método | `CalcYByDir` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:199` | `PlayerMovementController` | método | `SetTargetMoveDirection` | public | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:236` | `PlayerMovementController` | método | `CalcRandomSwayModifier` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:297` | `PlayerMovementController` | método | `FindMoveDirection` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:303` | `PlayerMovementController` | campo | `AIM_COMPLETE_SETTINGS` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:305` | `PlayerMovementController` | método | `GetTurnSettings` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:356` | `Util` | método | `CalculateBallisticOffset` | public static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:378` | `Util` | método | `CalculateSimpleBallisticOffset` | private static | S08 §doc |
| `SAIN/Classes/Player/PlayerMovementController.cs:399` | `Util` | método | `CalculateTimeOfFlight` | private static | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:12` | `DoorHandler` | campo | `OnDoorStateChanged` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:14` | `DoorHandler` | campo | `OnDoorsDisabled` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:16` | `DoorHandler` | construtor | `DoorHandler` |  | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:19` | `DoorHandler` | método | `Init` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:21` | `DoorHandler` | método | `ManualUpdate` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:26` | `DoorHandler` | método | `Dispose` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:40` | `DoorHandler` | método | `ChangeDoorState` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:56` | `DoorHandler` | método | `HostDisabledDoors` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:61` | `DoorHandler` | método | `checkDoors` | private | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:86` | `DoorHandler` | método | `DisableDoor` | public | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:112` | `DoorHandler` | método | `disableDoors` | private | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:130` | `DoorHandler` | método | `enableDoors` | private | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:144` | `DoorHandler` | campo | `_doorsDisabled` | private | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:145` | `DoorHandler` | campo | `_disabledDoors` | private readonly | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:146` | `DoorHandler` | campo | `_doorsWithTriggers` | private readonly | S08 §doc |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:148` | `DoorHandler` | campo | `_doorsDisabledByHost` | private | S08 §doc |
| `SAIN/Helpers/NavMeshHelpers.cs:11` | `NavMeshHelpers` | método | `DoesCompletePathExist` | public static | S08 §doc |
| `SAIN/Helpers/NavMeshHelpers.cs:17` | `NavMeshHelpers` | método | `GetNearbyNavMeshPoint` | public static | S08 §doc |
| `SAIN/Helpers/NavMeshHelpers.cs:27` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | S08 §doc |
| `SAIN/Helpers/NavMeshHelpers.cs:36` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:15` | `SprintLookDirPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:21` | `SprintLookDirPatch` | método | `Patch` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:66` | `PlayerSetPosePatch` | campo | `playerField` | private static readonly | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:68` | `PlayerSetPosePatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:74` | `PlayerSetPosePatch` | método | `Patch` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:100` | `MovementContextIsAIPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:106` | `MovementContextIsAIPatch` | método | `Patch` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:118` | `CanBeSnappedPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:124` | `CanBeSnappedPatch` | método | `Patch` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:133` | `GlobalShootSettingsPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:139` | `GlobalShootSettingsPatch` | método | `PatchPrefix` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:148` | `StopShootCauseAnimatorPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:154` | `StopShootCauseAnimatorPatch` | método | `PatchPostfix` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:163` | `PoseStaminaPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:169` | `PoseStaminaPatch` | método | `PatchPrefix` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:184` | `BotMoverManualUpdatePatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:190` | `BotMoverManualUpdatePatch` | método | `PatchPrefix` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:212` | `BotMoverManualFixedUpdatePatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:218` | `BotMoverManualFixedUpdatePatch` | método | `PatchPrefix` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:226` | `AimStaminaPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:232` | `AimStaminaPatch` | método | `PatchPrefix` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:244` | `CrawlPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:250` | `CrawlPatch` | método | `PatchPrefix` | public static | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:263` | `EncumberedPatch` | método | `GetTargetMethod` | protected override | S08 §doc |
| `SAIN/Patches/MovementPatches.cs:269` | `EncumberedPatch` | método | `PatchPrefix` | public static | S08 §doc |
