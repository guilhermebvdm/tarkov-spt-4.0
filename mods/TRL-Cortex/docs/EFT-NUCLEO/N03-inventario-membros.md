# Inventário — EFT núcleo — N03 Ciclo de vida e grupo

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **6** · Linhas: **4903**
- Tipos: **23**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `EFT/BotOwner.cs` | 1195 | BotOwne| N03 | N03 §doc |
| `EFT/BotSpawner.cs` | 1046 | BotSpawner, Class1163, Class1164, Class1165, Class1166, Class1167, Class1168, Class116| N03 | N03 §doc |
| `BotZone.cs` | 230 | BotZone, Class26| N03 | N03 §doc |
| `BotsClass.cs` | 299 | BotsClass, Class348, Class34| N03 | N03 §doc |
| `EFT/BotsController.cs` | 836 | BotsController, Class1152, Class115| N03 | N03 §doc |
| `BotsGroup.cs` | 1297 | BotsGroup, BotCurrentTactic, Class272, Class273, Class274, Class27| N03 | N03 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `EFT/BotOwner.cs:14` | class | `BotOwner` | public | MonoBehaviour, IPlayer | N03 §doc |
| `EFT/BotSpawner.cs:16` | class | `BotSpawner` | public abstract | GInterface22 | N03 §doc |
| `EFT/BotSpawner.cs:20` | class | `Class1163` | public |  | N03 §doc |
| `EFT/BotSpawner.cs:33` | class | `Class1164` | public |  | N03 §doc |
| `EFT/BotSpawner.cs:52` | class | `Class1165` | public |  | N03 §doc |
| `EFT/BotSpawner.cs:67` | class | `Class1166` | public |  | N03 §doc |
| `EFT/BotSpawner.cs:83` | class | `Class1167` | public |  | N03 §doc |
| `EFT/BotSpawner.cs:94` | class | `Class1168` | public |  | N03 §doc |
| `EFT/BotSpawner.cs:105` | class | `Class1169` | public |  | N03 §doc |
| `BotZone.cs:11` | class | `BotZone` | public | MonoBehaviour | N03 §doc |
| `BotZone.cs:15` | class | `Class267` | public |  | N03 §doc |
| `BotsClass.cs:9` | class | `BotsClass` | public |  | N03 §doc |
| `BotsClass.cs:12` | class | `Class348` | public |  | N03 §doc |
| `BotsClass.cs:23` | class | `Class349` | public |  | N03 §doc |
| `EFT/BotsController.cs:16` | class | `BotsController` | public | IZones | N03 §doc |
| `EFT/BotsController.cs:20` | class | `Class1152` | public |  | N03 §doc |
| `EFT/BotsController.cs:40` | class | `Class1153` | public |  | N03 §doc |
| `BotsGroup.cs:14` | class | `BotsGroup` | public |  | N03 §doc |
| `BotsGroup.cs:16` | enum | `BotCurrentTactic` | public |  | N03 §doc |
| `BotsGroup.cs:25` | class | `Class272` | public |  | N03 §doc |
| `BotsGroup.cs:84` | class | `Class273` | public |  | N03 §doc |
| `BotsGroup.cs:97` | class | `Class274` | public |  | N03 §doc |
| `BotsGroup.cs:115` | class | `Class275` | public |  | N03 §doc |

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
| `EFT/BotOwner.cs:16` | `BotOwner` | campo | `DIST_CHECK_NAVMESH` | public const | N03 §doc |
| `EFT/BotOwner.cs:18` | `BotOwner` | campo | `STAY_HEIGHT` | public static readonly | N03 §doc |
| `EFT/BotOwner.cs:20` | `BotOwner` | campo | `SIT_HEIGHT` | public static readonly | N03 §doc |
| `EFT/BotOwner.cs:22` | `BotOwner` | campo | `PATH_TO_AI` | public const | N03 §doc |
| `EFT/BotOwner.cs:24` | `BotOwner` | campo | `PATH_TO_AI_DEBUG` | public const | N03 §doc |
| `EFT/BotOwner.cs:26` | `BotOwner` | campo | `BotCount` | public static | N03 §doc |
| `EFT/BotOwner.cs:28` | `BotOwner` | campo | `_botDiedCallback` | private | N03 §doc |
| `EFT/BotOwner.cs:30` | `BotOwner` | campo | `_botState` | private | N03 §doc |
| `EFT/BotOwner.cs:32` | `BotOwner` | campo | `_lastHitEvent` | private | N03 §doc |
| `EFT/BotOwner.cs:34` | `BotOwner` | campo | `_nextGetGoalTime` | private | N03 §doc |
| `EFT/BotOwner.cs:36` | `BotOwner` | campo | `_preActivateTime` | private | N03 §doc |
| `EFT/BotOwner.cs:38` | `BotOwner` | campo | `_activateTime` | private | N03 §doc |
| `EFT/BotOwner.cs:40` | `BotOwner` | campo | `_nextTimeCheckBorn` | private | N03 §doc |
| `EFT/BotOwner.cs:42` | `BotOwner` | campo | `DecisionProxy` | public | N03 §doc |
| `EFT/BotOwner.cs:44` | `BotOwner` | campo | `DebugMemory` | public | N03 §doc |
| `EFT/BotOwner.cs:46` | `BotOwner` | campo | `LookedTransform` | public | N03 §doc |
| `EFT/BotOwner.cs:48` | `BotOwner` | campo | `Memory` | public | N03 §doc |
| `EFT/BotOwner.cs:50` | `BotOwner` | campo | `Settings` | public | N03 §doc |
| `EFT/BotOwner.cs:52` | `BotOwner` | campo | `_isLocalGame` | private | N03 §doc |
| `EFT/BotOwner.cs:54` | `BotOwner` | campo | `InertiaonDownSpeedTEMP` | public | N03 §doc |
| `EFT/BotOwner.cs:56` | `BotOwner` | campo | `CollectedAngDownSpeedTEMP` | public | N03 §doc |
| `EFT/BotOwner.cs:58` | `BotOwner` | propriedade | `KeepZoneOnSpawn` | public | N03 §doc |
| `EFT/BotOwner.cs:60` | `BotOwner` | propriedade | `Brain` | public | N03 §doc |
| `EFT/BotOwner.cs:62` | `BotOwner` | propriedade | `ENEMY_LOOK_AT_ME` | public | N03 §doc |
| `EFT/BotOwner.cs:64` | `BotOwner` | propriedade | `ActivateTime` | public | N03 §doc |
| `EFT/BotOwner.cs:66` | `BotOwner` | propriedade | `LookSensor` | public | N03 §doc |
| `EFT/BotOwner.cs:68` | `BotOwner` | propriedade | `DeadBodyData` | public | N03 §doc |
| `EFT/BotOwner.cs:70` | `BotOwner` | propriedade | `BotLay` | public | N03 §doc |
| `EFT/BotOwner.cs:72` | `BotOwner` | propriedade | `Tilt` | public | N03 §doc |
| `EFT/BotOwner.cs:74` | `BotOwner` | propriedade | `Exfiltration` | public | N03 §doc |
| `EFT/BotOwner.cs:76` | `BotOwner` | propriedade | `GoalCulculator` | public | N03 §doc |
| `EFT/BotOwner.cs:78` | `BotOwner` | propriedade | `GoToSomePointData` | public | N03 §doc |
| `EFT/BotOwner.cs:80` | `BotOwner` | propriedade | `LookData` | public | N03 §doc |
| `EFT/BotOwner.cs:82` | `BotOwner` | propriedade | `BotLight` | public | N03 §doc |
| `EFT/BotOwner.cs:84` | `BotOwner` | propriedade | `BotTurnAwayLight` | public | N03 §doc |
| `EFT/BotOwner.cs:86` | `BotOwner` | propriedade | `CoverSearchInfo` | public | N03 §doc |
| `EFT/BotOwner.cs:88` | `BotOwner` | propriedade | `Boss` | public | N03 §doc |
| `EFT/BotOwner.cs:90` | `BotOwner` | propriedade | `LeaveData` | public | N03 §doc |
| `EFT/BotOwner.cs:92` | `BotOwner` | propriedade | `BotFollower` | public | N03 §doc |
| `EFT/BotOwner.cs:94` | `BotOwner` | propriedade | `NeutralsCheskData` | public | N03 §doc |
| `EFT/BotOwner.cs:96` | `BotOwner` | propriedade | `NightVision` | public | N03 §doc |
| `EFT/BotOwner.cs:98` | `BotOwner` | propriedade | `LoyaltyData` | public | N03 §doc |
| `EFT/BotOwner.cs:100` | `BotOwner` | propriedade | `MinesData` | public | N03 §doc |
| `EFT/BotOwner.cs:102` | `BotOwner` | propriedade | `MinesRealtimePlaceFinder` | public | N03 §doc |
| `EFT/BotOwner.cs:104` | `BotOwner` | propriedade | `VoxelesPersonalData` | public | N03 §doc |
| `EFT/BotOwner.cs:106` | `BotOwner` | propriedade | `AssaultBuildingData` | public | N03 §doc |
| `EFT/BotOwner.cs:108` | `BotOwner` | propriedade | `BotRun` | public | N03 §doc |
| `EFT/BotOwner.cs:110` | `BotOwner` | propriedade | `Steering` | public | N03 §doc |
| `EFT/BotOwner.cs:112` | `BotOwner` | propriedade | `EnemyLookData` | public | N03 §doc |
| `EFT/BotOwner.cs:114` | `BotOwner` | propriedade | `GrenadeToPortal` | public | N03 §doc |
| `EFT/BotOwner.cs:116` | `BotOwner` | propriedade | `FindPlaceToShoot` | public | N03 §doc |
| `EFT/BotOwner.cs:118` | `BotOwner` | propriedade | `HealAnotherTarget` | public | N03 §doc |
| `EFT/BotOwner.cs:120` | `BotOwner` | propriedade | `NearDoorData` | public | N03 §doc |
| `EFT/BotOwner.cs:122` | `BotOwner` | propriedade | `RandomPlanItemDropper` | public | N03 §doc |
| `EFT/BotOwner.cs:124` | `BotOwner` | propriedade | `PeaceHardAim` | public | N03 §doc |
| `EFT/BotOwner.cs:126` | `BotOwner` | propriedade | `PeaceLook` | public | N03 §doc |
| `EFT/BotOwner.cs:128` | `BotOwner` | propriedade | `UnityEditorRunChecker` | public | N03 §doc |
| `EFT/BotOwner.cs:130` | `BotOwner` | propriedade | `DogFight` | public | N03 §doc |
| `EFT/BotOwner.cs:132` | `BotOwner` | propriedade | `PriorityAxeTarget` | public | N03 §doc |
| `EFT/BotOwner.cs:134` | `BotOwner` | propriedade | `FriendChecker` | public | N03 §doc |
| `EFT/BotOwner.cs:136` | `BotOwner` | propriedade | `NavMeshCutterController` | public | N03 §doc |
| `EFT/BotOwner.cs:138` | `BotOwner` | propriedade | `BotAvoidDangerPlaces` | public | N03 §doc |
| `EFT/BotOwner.cs:140` | `BotOwner` | propriedade | `BewarePlantedMine` | public | N03 §doc |
| `EFT/BotOwner.cs:142` | `BotOwner` | propriedade | `BewareGrenade` | public | N03 §doc |
| `EFT/BotOwner.cs:144` | `BotOwner` | propriedade | `BewareBTR` | public | N03 §doc |
| `EFT/BotOwner.cs:146` | `BotOwner` | propriedade | `PlayerFollowData` | public | N03 §doc |
| `EFT/BotOwner.cs:148` | `BotOwner` | propriedade | `MoveToEnemyData` | public | N03 §doc |
| `EFT/BotOwner.cs:150` | `BotOwner` | propriedade | `ArtilleryDangerPlace` | public | N03 §doc |
| `EFT/BotOwner.cs:152` | `BotOwner` | propriedade | `BewareArtillery` | public | N03 §doc |
| `EFT/BotOwner.cs:154` | `BotOwner` | propriedade | `FlashGrenade` | public | N03 §doc |
| `EFT/BotOwner.cs:156` | `BotOwner` | propriedade | `GrenadeSuicide` | public | N03 §doc |
| `EFT/BotOwner.cs:158` | `BotOwner` | propriedade | `HealingBySomebody` | public | N03 §doc |
| `EFT/BotOwner.cs:160` | `BotOwner` | propriedade | `PeacefulActions` | public | N03 §doc |
| `EFT/BotOwner.cs:162` | `BotOwner` | propriedade | `DeadBodyWork` | public | N03 §doc |
| `EFT/BotOwner.cs:164` | `BotOwner` | propriedade | `MagazineChecker` | public | N03 §doc |
| `EFT/BotOwner.cs:166` | `BotOwner` | propriedade | `SmokeGrenade` | public | N03 §doc |
| `EFT/BotOwner.cs:168` | `BotOwner` | propriedade | `SuppressShoot` | public | N03 §doc |
| `EFT/BotOwner.cs:170` | `BotOwner` | propriedade | `SuppressStationary` | public | N03 §doc |
| `EFT/BotOwner.cs:172` | `BotOwner` | propriedade | `EnemyChooser` | public | N03 §doc |
| `EFT/BotOwner.cs:174` | `BotOwner` | propriedade | `GiftData` | public | N03 §doc |
| `EFT/BotOwner.cs:176` | `BotOwner` | propriedade | `DangerPointsData` | public | N03 §doc |
| `EFT/BotOwner.cs:178` | `BotOwner` | propriedade | `SuppressGrenade` | public | N03 §doc |
| `EFT/BotOwner.cs:180` | `BotOwner` | propriedade | `BotBtrData` | public | N03 §doc |
| `EFT/BotOwner.cs:182` | `BotOwner` | propriedade | `ShootData` | public | N03 §doc |
| `EFT/BotOwner.cs:184` | `BotOwner` | propriedade | `EnemiesController` | public | N03 §doc |
| `EFT/BotOwner.cs:186` | `BotOwner` | propriedade | `AimingManager` | public | N03 §doc |
| `EFT/BotOwner.cs:188` | `BotOwner` | propriedade | `PlanDropItem` | public | N03 §doc |
| `EFT/BotOwner.cs:190` | `BotOwner` | propriedade | `StandBy` | public | N03 §doc |
| `EFT/BotOwner.cs:192` | `BotOwner` | propriedade | `HeadData` | public | N03 §doc |
| `EFT/BotOwner.cs:194` | `BotOwner` | propriedade | `EatDrinkData` | public | N03 §doc |
| `EFT/BotOwner.cs:196` | `BotOwner` | propriedade | `SecondWeaponData` | public | N03 §doc |
| `EFT/BotOwner.cs:198` | `BotOwner` | propriedade | `Medecine` | public | N03 §doc |
| `EFT/BotOwner.cs:200` | `BotOwner` | propriedade | `RecoilData` | public | N03 §doc |
| `EFT/BotOwner.cs:202` | `BotOwner` | propriedade | `CallForHelp` | public | N03 §doc |
| `EFT/BotOwner.cs:204` | `BotOwner` | propriedade | `CalledData` | public | N03 §doc |
| `EFT/BotOwner.cs:206` | `BotOwner` | propriedade | `Ambush` | public | N03 §doc |
| `EFT/BotOwner.cs:208` | `BotOwner` | propriedade | `FriendlyTilt` | public | N03 §doc |
| `EFT/BotOwner.cs:210` | `BotOwner` | propriedade | `LootOpener` | public | N03 §doc |
| `EFT/BotOwner.cs:212` | `BotOwner` | propriedade | `Covers` | public | N03 §doc |
| `EFT/BotOwner.cs:214` | `BotOwner` | propriedade | `WeaponManager` | public | N03 §doc |
| `EFT/BotOwner.cs:216` | `BotOwner` | propriedade | `Tactic` | public | N03 §doc |
| `EFT/BotOwner.cs:218` | `BotOwner` | propriedade | `DoorOpener` | public | N03 §doc |
| `EFT/BotOwner.cs:220` | `BotOwner` | propriedade | `Gesture` | public | N03 §doc |
| `EFT/BotOwner.cs:222` | `BotOwner` | propriedade | `DangerArea` | public | N03 §doc |
| `EFT/BotOwner.cs:224` | `BotOwner` | propriedade | `AssaultDangerArea` | public | N03 §doc |
| `EFT/BotOwner.cs:226` | `BotOwner` | propriedade | `Receiver` | public | N03 §doc |
| `EFT/BotOwner.cs:228` | `BotOwner` | propriedade | `ItemTaker` | public | N03 §doc |
| `EFT/BotOwner.cs:230` | `BotOwner` | propriedade | `ExternalItemsController` | public | N03 §doc |
| `EFT/BotOwner.cs:232` | `BotOwner` | propriedade | `ItemDropper` | public | N03 §doc |
| `EFT/BotOwner.cs:234` | `BotOwner` | propriedade | `SearchData` | public | N03 §doc |
| `EFT/BotOwner.cs:236` | `BotOwner` | propriedade | `BotPersonalStats` | public | N03 §doc |
| `EFT/BotOwner.cs:238` | `BotOwner` | propriedade | `ShootFromPlace` | public | N03 §doc |
| `EFT/BotOwner.cs:240` | `BotOwner` | propriedade | `WarnData` | public | N03 §doc |
| `EFT/BotOwner.cs:242` | `BotOwner` | propriedade | `HearingSensor` | public | N03 §doc |
| `EFT/BotOwner.cs:244` | `BotOwner` | propriedade | `BotRequestController` | public | N03 §doc |
| `EFT/BotOwner.cs:246` | `BotOwner` | propriedade | `BotsController` | public | N03 §doc |
| `EFT/BotOwner.cs:248` | `BotOwner` | propriedade | `MyHead` | public | N03 §doc |
| `EFT/BotOwner.cs:250` | `BotOwner` | propriedade | `DecisionQueue` | public | N03 §doc |
| `EFT/BotOwner.cs:252` | `BotOwner` | propriedade | `GameEventsData` | public | N03 §doc |
| `EFT/BotOwner.cs:254` | `BotOwner` | propriedade | `StartCorePoint` | public | N03 §doc |
| `EFT/BotOwner.cs:256` | `BotOwner` | propriedade | `GameDateTime` | public | N03 §doc |
| `EFT/BotOwner.cs:258` | `BotOwner` | propriedade | `Lean` | public | N03 §doc |
| `EFT/BotOwner.cs:260` | `BotOwner` | propriedade | `Destination` | public | N03 §doc |
| `EFT/BotOwner.cs:262` | `BotOwner` | propriedade | `BotAttackManager` | public | N03 §doc |
| `EFT/BotOwner.cs:264` | `BotOwner` | propriedade | `Mover` | public | N03 §doc |
| `EFT/BotOwner.cs:266` | `BotOwner` | propriedade | `BotTalk` | public | N03 §doc |
| `EFT/BotOwner.cs:268` | `BotOwner` | propriedade | `SpawnProfileData` | public | N03 §doc |
| `EFT/BotOwner.cs:270` | `BotOwner` | propriedade | `AITaskManager` | public | N03 §doc |
| `EFT/BotOwner.cs:272` | `BotOwner` | propriedade | `BotsGroup` | public | N03 §doc |
| `EFT/BotOwner.cs:306` | `BotOwner` | propriedade | `CanSprintPlayer` | public | N03 §doc |
| `EFT/BotOwner.cs:309` | `BotOwner` | propriedade | `transform` | public new | N03 §doc |
| `EFT/BotOwner.cs:311` | `BotOwner` | propriedade | `PatrollingData` | public | N03 §doc |
| `EFT/BotOwner.cs:313` | `BotOwner` | propriedade | `Position` | public | N03 §doc |
| `EFT/BotOwner.cs:315` | `BotOwner` | propriedade | `GroupId` | public | N03 §doc |
| `EFT/BotOwner.cs:317` | `BotOwner` | propriedade | `TeamId` | public | N03 §doc |
| `EFT/BotOwner.cs:319` | `BotOwner` | propriedade | `Infiltration` | public | N03 §doc |
| `EFT/BotOwner.cs:321` | `BotOwner` | propriedade | `AccountId` | public | N03 §doc |
| `EFT/BotOwner.cs:323` | `BotOwner` | propriedade | `ProfileId` | public | N03 §doc |
| `EFT/BotOwner.cs:325` | `BotOwner` | propriedade | `Id` | public | N03 §doc |
| `EFT/BotOwner.cs:327` | `BotOwner` | propriedade | `Side` | public | N03 §doc |
| `EFT/BotOwner.cs:329` | `BotOwner` | propriedade | `Transform` | public | N03 §doc |
| `EFT/BotOwner.cs:331` | `BotOwner` | propriedade | `WeaponRoot` | public | N03 §doc |
| `EFT/BotOwner.cs:333` | `BotOwner` | propriedade | `HealthController` | public | N03 §doc |
| `EFT/BotOwner.cs:335` | `BotOwner` | propriedade | `PlayerBones` | public | N03 §doc |
| `EFT/BotOwner.cs:337` | `BotOwner` | propriedade | `Profile` | public | N03 §doc |
| `EFT/BotOwner.cs:339` | `BotOwner` | propriedade | `InventoryController` | public | N03 §doc |
| `EFT/BotOwner.cs:341` | `BotOwner` | propriedade | `SearchController` | public | N03 §doc |
| `EFT/BotOwner.cs:343` | `BotOwner` | propriedade | `SpawnBotZone` | public | N03 §doc |
| `EFT/BotOwner.cs:345` | `BotOwner` | propriedade | `GetPlayer` | public | N03 §doc |
| `EFT/BotOwner.cs:347` | `BotOwner` | propriedade | `AIData` | public | N03 §doc |
| `EFT/BotOwner.cs:361` | `BotOwner` | propriedade | `IsInBufferZone` | public | N03 §doc |
| `EFT/BotOwner.cs:363` | `BotOwner` | propriedade | `BtrState` | public | N03 §doc |
| `EFT/BotOwner.cs:365` | `BotOwner` | propriedade | `StateIsSuitableForHandInput` | public | N03 §doc |
| `EFT/BotOwner.cs:367` | `BotOwner` | propriedade | `Rotation` | public | N03 §doc |
| `EFT/BotOwner.cs:369` | `BotOwner` | propriedade | `Velocity` | public | N03 §doc |
| `EFT/BotOwner.cs:371` | `BotOwner` | propriedade | `ChannelIndex` | public | N03 §doc |
| `EFT/BotOwner.cs:373` | `BotOwner` | propriedade | `IsYourPlayer` | public | N03 §doc |
| `EFT/BotOwner.cs:375` | `BotOwner` | propriedade | `CharacterController` | public | N03 §doc |
| `EFT/BotOwner.cs:377` | `BotOwner` | propriedade | `PlayerBody` | public | N03 §doc |
| `EFT/BotOwner.cs:379` | `BotOwner` | propriedade | `Loyalty` | public | N03 §doc |
| `EFT/BotOwner.cs:381` | `BotOwner` | propriedade | `MainParts` | public | N03 §doc |
| `EFT/BotOwner.cs:383` | `BotOwner` | propriedade | `LookDirection` | public | N03 §doc |
| `EFT/BotOwner.cs:385` | `BotOwner` | propriedade | `IsDead` | public | N03 §doc |
| `EFT/BotOwner.cs:387` | `BotOwner` | propriedade | `HasPathAndNotComplete` | public | N03 §doc |
| `EFT/BotOwner.cs:389` | `BotOwner` | propriedade | `ArmsUpdateMode` | public | N03 §doc |
| `EFT/BotOwner.cs:391` | `BotOwner` | propriedade | `ArmsUpdateQueue` | public | N03 §doc |
| `EFT/BotOwner.cs:393` | `BotOwner` | propriedade | `VisibleToCameraType` | public | N03 §doc |
| `EFT/BotOwner.cs:395` | `BotOwner` | propriedade | `IsVisibleToCamera` | public | N03 §doc |
| `EFT/BotOwner.cs:397` | `BotOwner` | campo | `OnBotStateChange` | public | N03 §doc |
| `EFT/BotOwner.cs:399` | `BotOwner` | campo | `OnIPlayerDeadOrUnspawn` | public | N03 §doc |
| `EFT/BotOwner.cs:401` | `BotOwner` | método | `OnDeserializeFromServer` | public | N03 §doc |
| `EFT/BotOwner.cs:405` | `BotOwner` | método | `FindRadioTransmitter` | public | N03 §doc |
| `EFT/BotOwner.cs:410` | `BotOwner` | método | `FindCultistAmulet` | public | N03 §doc |
| `EFT/BotOwner.cs:415` | `BotOwner` | método | `HasMarkOfUnknown` | public | N03 §doc |
| `EFT/BotOwner.cs:421` | `BotOwner` | método | `SetInteractInHands` | public | N03 §doc |
| `EFT/BotOwner.cs:426` | `BotOwner` | método | `PlantItemLocalOnly` | public | N03 §doc |
| `EFT/BotOwner.cs:431` | `BotOwner` | método | `UpdateInteractionCast` | public | N03 §doc |
| `EFT/BotOwner.cs:436` | `BotOwner` | método | `HandleFlareSuccessEvent` | public | N03 §doc |
| `EFT/BotOwner.cs:440` | `BotOwner` | método | `PlayerColliderPointOnCenterAxis` | public | N03 §doc |
| `EFT/BotOwner.cs:445` | `BotOwner` | método | `SayGroupAboutEnemy` | public | N03 §doc |
| `EFT/BotOwner.cs:449` | `BotOwner` | método | `GoToPoint` | public | N03 §doc |
| `EFT/BotOwner.cs:454` | `BotOwner` | método | `Create` | public static | N03 §doc |
| `EFT/BotOwner.cs:589` | `BotOwner` | método | `PreActivate` | public | N03 §doc |
| `EFT/BotOwner.cs:611` | `BotOwner` | método | `PostActivate` | public | N03 §doc |
| `EFT/BotOwner.cs:619` | `BotOwner` | método | `method_0` | public | N03 §doc |
| `EFT/BotOwner.cs:629` | `BotOwner` | método | `CurrentEnemyTargetPosition` | public | N03 §doc |
| `EFT/BotOwner.cs:639` | `BotOwner` | método | `method_1` | public | N03 §doc |
| `EFT/BotOwner.cs:648` | `BotOwner` | método | `Sprint` | public | N03 §doc |
| `EFT/BotOwner.cs:658` | `BotOwner` | método | `method_2` | public | N03 §doc |
| `EFT/BotOwner.cs:664` | `BotOwner` | método | `method_3` | public | N03 §doc |
| `EFT/BotOwner.cs:673` | `BotOwner` | método | `method_4` | public | N03 §doc |
| `EFT/BotOwner.cs:683` | `BotOwner` | método | `method_5` | public | N03 §doc |
| `EFT/BotOwner.cs:695` | `BotOwner` | método | `method_6` | public | N03 §doc |
| `EFT/BotOwner.cs:721` | `BotOwner` | método | `Dispose` | public | N03 §doc |
| `EFT/BotOwner.cs:849` | `BotOwner` | método | `IsRole` | public | N03 §doc |
| `EFT/BotOwner.cs:858` | `BotOwner` | método | `IsFollower` | public | N03 §doc |
| `EFT/BotOwner.cs:867` | `BotOwner` | método | `DistTo` | public | N03 §doc |
| `EFT/BotOwner.cs:872` | `BotOwner` | método | `SDistTo` | public | N03 §doc |
| `EFT/BotOwner.cs:877` | `BotOwner` | método | `method_7` | public | N03 §doc |
| `EFT/BotOwner.cs:882` | `BotOwner` | método | `IsEnemyLookingAtMe` | public | N03 §doc |
| `EFT/BotOwner.cs:891` | `BotOwner` | método | `IsEnemyLookingAtMe` | public | N03 §doc |
| `EFT/BotOwner.cs:898` | `BotOwner` | método | `method_8` | public | N03 §doc |
| `EFT/BotOwner.cs:911` | `BotOwner` | método | `method_9` | public | N03 §doc |
| `EFT/BotOwner.cs:938` | `BotOwner` | método | `method_10` | public | N03 §doc |
| `EFT/BotOwner.cs:1000` | `BotOwner` | método | `method_11` | public | N03 §doc |
| `EFT/BotOwner.cs:1016` | `BotOwner` | método | `Disable` | public | N03 §doc |
| `EFT/BotOwner.cs:1021` | `BotOwner` | método | `UpdateManual` | public | N03 §doc |
| `EFT/BotOwner.cs:1080` | `BotOwner` | método | `Deactivate` | public | N03 §doc |
| `EFT/BotOwner.cs:1085` | `BotOwner` | método | `CalcGoal` | public | N03 §doc |
| `EFT/BotOwner.cs:1091` | `BotOwner` | método | `FixedUpdate` | public | N03 §doc |
| `EFT/BotOwner.cs:1100` | `BotOwner` | método | `SetLean` | public | N03 §doc |
| `EFT/BotOwner.cs:1105` | `BotOwner` | método | `StopMove` | public | N03 §doc |
| `EFT/BotOwner.cs:1110` | `BotOwner` | método | `SetTargetMoveSpeed` | public | N03 §doc |
| `EFT/BotOwner.cs:1115` | `BotOwner` | método | `MovementResume` | public | N03 §doc |
| `EFT/BotOwner.cs:1120` | `BotOwner` | método | `SetPose` | public | N03 §doc |
| `EFT/BotOwner.cs:1125` | `BotOwner` | método | `MovementPause` | public | N03 §doc |
| `EFT/BotOwner.cs:1130` | `BotOwner` | método | `SetDieCallback` | public | N03 §doc |
| `EFT/BotOwner.cs:1135` | `BotOwner` | método | `GoToByWay` | public | N03 §doc |
| `EFT/BotOwner.cs:1144` | `BotOwner` | método | `GoToPoint` | public | N03 §doc |
| `EFT/BotOwner.cs:1153` | `BotOwner` | método | `OnDrawGizmos` | public | N03 §doc |
| `EFT/BotOwner.cs:1157` | `BotOwner` | método | `OnDrawGizmosSelected` | public | N03 §doc |
| `EFT/BotOwner.cs:1162` | `BotOwner` | método | `SetHandle` | public | N03 §doc |
| `EFT/BotOwner.cs:1166` | `BotOwner` | método | `CarePositions` | public | N03 §doc |
| `EFT/BotOwner.cs:1171` | `BotOwner` | método | `GetArmsAnimatorCommon` | public | N03 §doc |
| `EFT/BotOwner.cs:1176` | `BotOwner` | método | `SetArmsAnimatorCommon` | public | N03 §doc |
| `EFT/BotOwner.cs:1181` | `BotOwner` | método | `FindItemById` | public | N03 §doc |
| `EFT/BotOwner.cs:1186` | `BotOwner` | método | `SqrDistHorizontal` | public | N03 §doc |
| `EFT/BotOwner.cs:1191` | `BotOwner` | método | `ShouldApplyDamage` | public | N03 §doc |
| `EFT/BotSpawner.cs:22` | `Class1163` | campo | `class1163_0` | public static readonly | N03 §doc |
| `EFT/BotSpawner.cs:24` | `Class1163` | campo | `func_0` | public static | N03 §doc |
| `EFT/BotSpawner.cs:26` | `Class1163` | método | `method_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:35` | `Class1164` | campo | `botSpawner_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:37` | `Class1164` | campo | `data` | public | N03 §doc |
| `EFT/BotSpawner.cs:39` | `Class1164` | campo | `callback` | public | N03 §doc |
| `EFT/BotSpawner.cs:41` | `Class1164` | campo | `shallBeGroup` | public | N03 §doc |
| `EFT/BotSpawner.cs:43` | `Class1164` | campo | `stopWatch` | public | N03 §doc |
| `EFT/BotSpawner.cs:45` | `Class1164` | método | `method_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:54` | `Class1165` | campo | `canBeSnipe` | public | N03 §doc |
| `EFT/BotSpawner.cs:56` | `Class1165` | método | `method_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:69` | `Class1166` | campo | `profileId` | public | N03 §doc |
| `EFT/BotSpawner.cs:71` | `Class1166` | método | `method_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:76` | `Class1166` | método | `method_1` | public | N03 §doc |
| `EFT/BotSpawner.cs:85` | `Class1167` | campo | `wave` | public | N03 §doc |
| `EFT/BotSpawner.cs:87` | `Class1167` | método | `method_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:96` | `Class1168` | campo | `name` | public | N03 §doc |
| `EFT/BotSpawner.cs:98` | `Class1168` | método | `method_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:107` | `Class1169` | campo | `canBeSnipe` | public | N03 §doc |
| `EFT/BotSpawner.cs:109` | `Class1169` | método | `method_0` | public | N03 §doc |
| `EFT/BotSpawner.cs:119` | `BotSpawner` | campo | `BossSpawner` | public readonly | N03 §doc |
| `EFT/BotSpawner.cs:122` | `BotSpawner` | campo | `Bots` | public | N03 §doc |
| `EFT/BotSpawner.cs:125` | `BotSpawner` | campo | `AllBotZones` | public | N03 §doc |
| `EFT/BotSpawner.cs:128` | `BotSpawner` | campo | `OpenedZones` | public | N03 §doc |
| `EFT/BotSpawner.cs:131` | `BotSpawner` | campo | `ZonesPatrols` | public | N03 §doc |
| `EFT/BotSpawner.cs:134` | `BotSpawner` | campo | `ZonesPatrolsSnipe` | public | N03 §doc |
| `EFT/BotSpawner.cs:137` | `BotSpawner` | campo | `SpawnDelaysService` | public | N03 §doc |
| `EFT/BotSpawner.cs:140` | `BotSpawner` | campo | `AllPlayers` | public | N03 §doc |
| `EFT/BotSpawner.cs:143` | `BotSpawner` | campo | `GameEnd` | public | N03 §doc |
| `EFT/BotSpawner.cs:146` | `BotSpawner` | campo | `FreeForAll` | public | N03 §doc |
| `EFT/BotSpawner.cs:149` | `BotSpawner` | campo | `BotCreator` | public | N03 §doc |
| `EFT/BotSpawner.cs:152` | `BotSpawner` | campo | `DeadBodiesController` | public | N03 §doc |
| `EFT/BotSpawner.cs:155` | `BotSpawner` | campo | `SpawnSystem` | public | N03 §doc |
| `EFT/BotSpawner.cs:158` | `BotSpawner` | campo | `AllBotsCount` | public | N03 §doc |
| `EFT/BotSpawner.cs:161` | `BotSpawner` | campo | `FollowersBotsCount` | public | N03 §doc |
| `EFT/BotSpawner.cs:164` | `BotSpawner` | campo | `BossBotsCount` | public | N03 §doc |
| `EFT/BotSpawner.cs:167` | `BotSpawner` | campo | `InSpawnProcess` | public | N03 §doc |
| `EFT/BotSpawner.cs:170` | `BotSpawner` | campo | `DeletedPlayers` | public | N03 §doc |
| `EFT/BotSpawner.cs:173` | `BotSpawner` | campo | `AddedPlayers` | public | N03 §doc |
| `EFT/BotSpawner.cs:176` | `BotSpawner` | campo | `BlockedRoles` | public | N03 §doc |
| `EFT/BotSpawner.cs:179` | `BotSpawner` | campo | `CancellationTokenSource` | public | N03 §doc |
| `EFT/BotSpawner.cs:182` | `BotSpawner` | propriedade | `MaxBots` | public | N03 §doc |
| `EFT/BotSpawner.cs:185` | `BotSpawner` | propriedade | `Groups` | public | N03 §doc |
| `EFT/BotSpawner.cs:188` | `BotSpawner` | propriedade | `BotGame` | public | N03 §doc |
| `EFT/BotSpawner.cs:190` | `BotSpawner` | propriedade | `IsProfilesLoaded` | public | N03 §doc |
| `EFT/BotSpawner.cs:192` | `BotSpawner` | propriedade | `AllBotsWithLoaded` | public | N03 §doc |
| `EFT/BotSpawner.cs:194` | `BotSpawner` | propriedade | `AliveAndLoadingBotsCount` | public | N03 §doc |
| `EFT/BotSpawner.cs:196` | `BotSpawner` | propriedade | `AllBotsWithDelayed` | public | N03 §doc |
| `EFT/BotSpawner.cs:198` | `BotSpawner` | propriedade | `BotsDelayed` | public | N03 §doc |
| `EFT/BotSpawner.cs:200` | `BotSpawner` | propriedade | `PlayersCount` | public | N03 §doc |
| `EFT/BotSpawner.cs:202` | `BotSpawner` | campo | `OnBotCreated` | public | N03 §doc |
| `EFT/BotSpawner.cs:204` | `BotSpawner` | campo | `OnBotRemoved` | public | N03 §doc |
| `EFT/BotSpawner.cs:206` | `BotSpawner` | campo | `OnSpawnedWave` | public | N03 §doc |
| `EFT/BotSpawner.cs:208` | `BotSpawner` | construtor | `BotSpawner` |  | N03 §doc |
| `EFT/BotSpawner.cs:237` | `BotSpawner` | método | `CanSpawnRole` | public | N03 §doc |
| `EFT/BotSpawner.cs:257` | `BotSpawner` | método | `SetBlockedRoles` | public | N03 §doc |
| `EFT/BotSpawner.cs:273` | `BotSpawner` | método | `GetAllBossPLayers` | public | N03 §doc |
| `EFT/BotSpawner.cs:278` | `BotSpawner` | método | `GetPlayer` | public | N03 §doc |
| `EFT/BotSpawner.cs:283` | `BotSpawner` | método | `GetRandomBotZone` | public | N03 §doc |
| `EFT/BotSpawner.cs:293` | `BotSpawner` | método | `GetBotDebugData` | public | N03 §doc |
| `EFT/BotSpawner.cs:312` | `BotSpawner` | método | `GetDebugSpawnsData` | public | N03 §doc |
| `EFT/BotSpawner.cs:318` | `BotSpawner` | método | `GetGroupAndSetEnemies` | public | N03 §doc |
| `EFT/BotSpawner.cs:367` | `BotSpawner` | método | `ActivateBotsByWave` | public | N03 §doc |
| `EFT/BotSpawner.cs:375` | `BotSpawner` | método | `ActivateBotsWithoutWave` | public async | N03 §doc |
| `EFT/BotSpawner.cs:380` | `BotSpawner` | método | `ActivateBotsByWave` | public async | N03 §doc |
| `EFT/BotSpawner.cs:421` | `BotSpawner` | método | `CheckOnMax` | public | N03 §doc |
| `EFT/BotSpawner.cs:445` | `BotSpawner` | método | `GetClosestZone` | public | N03 §doc |
| `EFT/BotSpawner.cs:450` | `BotSpawner` | método | `SpawnBotBTR` | public async | N03 §doc |
| `EFT/BotSpawner.cs:461` | `BotSpawner` | método | `SpawnBotByTypeForce` | public async | N03 §doc |
| `EFT/BotSpawner.cs:467` | `BotSpawner` | método | `TryToSpawnInZoneInner` | public | N03 §doc |
| `EFT/BotSpawner.cs:562` | `BotSpawner` | método | `TryToSpawnInZoneAndDelay` | public | N03 §doc |
| `EFT/BotSpawner.cs:574` | `BotSpawner` | método | `SpawnBotsInZoneOnPositions` | public | N03 §doc |
| `EFT/BotSpawner.cs:579` | `BotSpawner` | método | `DebugSpawnAnyway` | public async | N03 §doc |
| `EFT/BotSpawner.cs:595` | `BotSpawner` | método | `GetAllBotsNearTarget` | public | N03 §doc |
| `EFT/BotSpawner.cs:610` | `BotSpawner` | método | `ClosestBotToPoint` | public | N03 §doc |
| `EFT/BotSpawner.cs:626` | `BotSpawner` | método | `Stop` | public | N03 §doc |
| `EFT/BotSpawner.cs:642` | `BotSpawner` | método | `GetZoneByName` | public | N03 §doc |
| `EFT/BotSpawner.cs:647` | `BotSpawner` | método | `GetPmcZones` | public | N03 §doc |
| `EFT/BotSpawner.cs:652` | `BotSpawner` | método | `SpawnZones` | public | N03 §doc |
| `EFT/BotSpawner.cs:657` | `BotSpawner` | método | `BotDied` | public | N03 §doc |
| `EFT/BotSpawner.cs:679` | `BotSpawner` | método | `DeletePlayer` | public | N03 §doc |
| `EFT/BotSpawner.cs:694` | `BotSpawner` | método | `AddPlayer` | public | N03 §doc |
| `EFT/BotSpawner.cs:706` | `BotSpawner` | método | `SetMaxBots` | public | N03 §doc |
| `EFT/BotSpawner.cs:711` | `BotSpawner` | método | `SetAllPlayersPursuitDebug` | public | N03 §doc |
| `EFT/BotSpawner.cs:719` | `BotSpawner` | método | `DebugLogsAboultRemoveEnemies` | public | N03 §doc |
| `EFT/BotSpawner.cs:734` | `BotSpawner` | método | `GetCancelToken` | public | N03 §doc |
| `EFT/BotSpawner.cs:739` | `BotSpawner` | método | `FillProfilesData` | public | N03 §doc |
| `EFT/BotSpawner.cs:744` | `BotSpawner` | método | `FullBotsCountInfo` | public | N03 §doc |
| `EFT/BotSpawner.cs:749` | `BotSpawner` | método | `TrySpawnFreeInner` | public abstract | N03 §doc |
| `EFT/BotSpawner.cs:751` | `BotSpawner` | método | `TrySpawnFreeAndDelay` | public | N03 §doc |
| `EFT/BotSpawner.cs:760` | `BotSpawner` | método | `GetClosestZone` | public | N03 §doc |
| `EFT/BotSpawner.cs:777` | `BotSpawner` | método | `method_0` | public async | N03 §doc |
| `EFT/BotSpawner.cs:797` | `BotSpawner` | método | `method_1` | public async | N03 §doc |
| `EFT/BotSpawner.cs:801` | `BotSpawner` | método | `method_2` | public async | N03 §doc |
| `EFT/BotSpawner.cs:828` | `BotSpawner` | método | `method_3` | public | N03 §doc |
| `EFT/BotSpawner.cs:861` | `BotSpawner` | método | `method_4` | public | N03 §doc |
| `EFT/BotSpawner.cs:879` | `BotSpawner` | método | `method_5` | public | N03 §doc |
| `EFT/BotSpawner.cs:888` | `BotSpawner` | método | `method_6` | public | N03 §doc |
| `EFT/BotSpawner.cs:896` | `BotSpawner` | método | `method_7` | public async | N03 §doc |
| `EFT/BotSpawner.cs:917` | `BotSpawner` | método | `method_8` | public | N03 §doc |
| `EFT/BotSpawner.cs:934` | `BotSpawner` | método | `method_9` | public | N03 §doc |
| `EFT/BotSpawner.cs:955` | `BotSpawner` | método | `method_10` | public | N03 §doc |
| `EFT/BotSpawner.cs:979` | `BotSpawner` | método | `method_11` | public | N03 §doc |
| `EFT/BotSpawner.cs:1019` | `BotSpawner` | método | `method_12` | public | N03 §doc |
| `EFT/BotSpawner.cs:1034` | `BotSpawner` | método | `method_13` | public | N03 §doc |
| `EFT/BotSpawner.cs:1042` | `BotSpawner` | método | `AddToTargetBackup` | public | N03 §doc |
| `BotZone.cs:17` | `Class267` | campo | `class267_0` | public static readonly | N03 §doc |
| `BotZone.cs:19` | `Class267` | campo | `func_0` | public static | N03 §doc |
| `BotZone.cs:21` | `Class267` | método | `method_0` | public | N03 §doc |
| `BotZone.cs:27` | `BotZone` | campo | `DistanceCoef` | public | N03 §doc |
| `BotZone.cs:29` | `BotZone` | campo | `Id` | public | N03 §doc |
| `BotZone.cs:31` | `BotZone` | campo | `NORMAL_SNIPERS_COUNT_PER_ZONE` | private const | N03 §doc |
| `BotZone.cs:35` | `BotZone` | campo | `_maxPersons` | private | N03 §doc |
| `BotZone.cs:37` | `BotZone` | campo | `CanSpawnBoss` | public | N03 §doc |
| `BotZone.cs:39` | `BotZone` | campo | `SnipeZone` | public | N03 §doc |
| `BotZone.cs:41` | `BotZone` | campo | `PatrolWays` | public | N03 §doc |
| `BotZone.cs:43` | `BotZone` | campo | `SpawnPointMarkers` | public | N03 §doc |
| `BotZone.cs:45` | `BotZone` | campo | `UnSpawnPoints` | public | N03 §doc |
| `BotZone.cs:47` | `BotZone` | campo | `_spawnPoints` | private | N03 §doc |
| `BotZone.cs:50` | `BotZone` | campo | `HasPmcBotSpawns` | public | N03 §doc |
| `BotZone.cs:52` | `BotZone` | campo | `Modifier` | public | N03 §doc |
| `BotZone.cs:54` | `BotZone` | campo | `_botsController` | private | N03 §doc |
| `BotZone.cs:56` | `BotZone` | campo | `ZoneNavMeshCutters` | public | N03 §doc |
| `BotZone.cs:59` | `BotZone` | campo | `CoverPointCreatorPresetName` | public | N03 §doc |
| `BotZone.cs:61` | `BotZone` | campo | `NORMAL_BOT_COUNT` | public const | N03 §doc |
| `BotZone.cs:63` | `BotZone` | propriedade | `MaxPersons` | public | N03 §doc |
| `BotZone.cs:65` | `BotZone` | propriedade | `CenterOfSpawnPoints` | public | N03 §doc |
| `BotZone.cs:102` | `BotZone` | propriedade | `NameZone` | public | N03 §doc |
| `BotZone.cs:104` | `BotZone` | propriedade | `ZoneDangerAreas` | public | N03 §doc |
| `BotZone.cs:106` | `BotZone` | propriedade | `ShortName` | public | N03 §doc |
| `BotZone.cs:108` | `BotZone` | método | `Awake` | public | N03 §doc |
| `BotZone.cs:113` | `BotZone` | método | `Init` | public | N03 §doc |
| `BotZone.cs:173` | `BotZone` | método | `smethod_0` | public static | N03 §doc |
| `BotZone.cs:179` | `BotZone` | método | `method_0` | public | N03 §doc |
| `BotZone.cs:191` | `BotZone` | método | `method_1` | public | N03 §doc |
| `BotZone.cs:200` | `BotZone` | método | `IsValid` | public | N03 §doc |
| `BotZone.cs:209` | `BotZone` | método | `OnDrawGizmosSelected` | public | N03 §doc |
| `BotZone.cs:217` | `BotZone` | método | `ClearPools` | public | N03 §doc |
| `BotZone.cs:221` | `BotZone` | método | `HaveFreeSpace` | public | N03 §doc |
| `BotsClass.cs:14` | `Class348` | campo | `side` | public | N03 §doc |
| `BotsClass.cs:16` | `Class348` | método | `method_0` | public | N03 §doc |
| `BotsClass.cs:25` | `Class349` | campo | `BotsClass` | public | N03 §doc |
| `BotsClass.cs:27` | `Class349` | campo | `owner` | public | N03 §doc |
| `BotsClass.cs:29` | `Class349` | método | `method_0` | public | N03 §doc |
| `BotsClass.cs:36` | `BotsClass` | campo | `HashSet_0` | public | N03 §doc |
| `BotsClass.cs:39` | `BotsClass` | campo | `Gclass412_0` | public | N03 §doc |
| `BotsClass.cs:42` | `BotsClass` | campo | `HashSet_1` | public | N03 §doc |
| `BotsClass.cs:45` | `BotsClass` | campo | `action_0` | private | N03 §doc |
| `BotsClass.cs:48` | `BotsClass` | campo | `action_1` | private | N03 §doc |
| `BotsClass.cs:51` | `BotsClass` | campo | `action_2` | private | N03 §doc |
| `BotsClass.cs:54` | `BotsClass` | campo | `List_0` | public | N03 §doc |
| `BotsClass.cs:56` | `BotsClass` | propriedade | `Count` | public | N03 §doc |
| `BotsClass.cs:58` | `BotsClass` | propriedade | `BotOwners` | public | N03 §doc |
| `BotsClass.cs:150` | `BotsClass` | construtor | `BotsClass` |  | N03 §doc |
| `BotsClass.cs:155` | `BotsClass` | método | `GetListByZone` | public | N03 §doc |
| `BotsClass.cs:168` | `BotsClass` | método | `GetOtherSideRule` | public | N03 §doc |
| `BotsClass.cs:173` | `BotsClass` | método | `GetEnemies` | public | N03 §doc |
| `BotsClass.cs:178` | `BotsClass` | método | `method_0` | public | N03 §doc |
| `BotsClass.cs:198` | `BotsClass` | método | `AddFromList` | public | N03 §doc |
| `BotsClass.cs:213` | `BotsClass` | método | `Add` | public | N03 §doc |
| `BotsClass.cs:218` | `BotsClass` | método | `Remove` | public | N03 §doc |
| `BotsClass.cs:235` | `BotsClass` | método | `RemovePlayer` | public | N03 §doc |
| `BotsClass.cs:241` | `BotsClass` | método | `Clear` | public | N03 §doc |
| `BotsClass.cs:246` | `BotsClass` | método | `CheckActivation` | public | N03 §doc |
| `BotsClass.cs:254` | `BotsClass` | método | `FirstOrDefault` | public | N03 §doc |
| `BotsClass.cs:259` | `BotsClass` | método | `GetConnector` | public | N03 §doc |
| `BotsClass.cs:264` | `BotsClass` | método | `AddPlayer` | public | N03 §doc |
| `BotsClass.cs:272` | `BotsClass` | método | `UpdateByUnity` | public | N03 §doc |
| `BotsClass.cs:291` | `BotsClass` | método | `Stop` | public | N03 §doc |
| `EFT/BotsController.cs:22` | `Class1152` | campo | `class1152_0` | public static readonly | N03 §doc |
| `EFT/BotsController.cs:24` | `Class1152` | campo | `func_0` | public static | N03 §doc |
| `EFT/BotsController.cs:26` | `Class1152` | campo | `func_1` | public static | N03 §doc |
| `EFT/BotsController.cs:28` | `Class1152` | método | `method_0` | public | N03 §doc |
| `EFT/BotsController.cs:33` | `Class1152` | método | `method_1` | public | N03 §doc |
| `EFT/BotsController.cs:42` | `Class1153` | campo | `requestedPosition` | public | N03 §doc |
| `EFT/BotsController.cs:44` | `Class1153` | campo | `closetsGroupPoint` | public | N03 §doc |
| `EFT/BotsController.cs:46` | `Class1153` | campo | `botsWithSameCG` | public | N03 §doc |
| `EFT/BotsController.cs:48` | `Class1153` | método | `method_0` | public | N03 §doc |
| `EFT/BotsController.cs:53` | `Class1153` | método | `method_1` | public | N03 §doc |
| `EFT/BotsController.cs:59` | `BotsController` | campo | `OnlineDependenceSettings` | public | N03 §doc |
| `EFT/BotsController.cs:62` | `BotsController` | campo | `AllTypes_1` | public static | N03 §doc |
| `EFT/BotsController.cs:64` | `BotsController` | campo | `Bots` | public readonly | N03 §doc |
| `EFT/BotsController.cs:67` | `BotsController` | campo | `CanSpawn` | public | N03 §doc |
| `EFT/BotsController.cs:70` | `BotsController` | campo | `BotSpawner_1` | public | N03 §doc |
| `EFT/BotsController.cs:72` | `BotsController` | campo | `AICoreController` | public | N03 §doc |
| `EFT/BotsController.cs:74` | `BotsController` | campo | `StationaryWeapons` | public | N03 §doc |
| `EFT/BotsController.cs:77` | `BotsController` | campo | `Connections` | public | N03 §doc |
| `EFT/BotsController.cs:80` | `BotsController` | campo | `CoversData_1` | public | N03 §doc |
| `EFT/BotsController.cs:82` | `BotsController` | campo | `ZonesLeaveController` | public | N03 §doc |
| `EFT/BotsController.cs:84` | `BotsController` | campo | `ArtilleryZonesController` | public | N03 §doc |
| `EFT/BotsController.cs:86` | `BotsController` | campo | `AILayerLookObstaclesCache` | public readonly | N03 §doc |
| `EFT/BotsController.cs:89` | `BotsController` | campo | `MaxCount` | public | N03 §doc |
| `EFT/BotsController.cs:91` | `BotsController` | campo | `BotLocationModifier` | public | N03 §doc |
| `EFT/BotsController.cs:93` | `BotsController` | campo | `CutController` | public | N03 §doc |
| `EFT/BotsController.cs:96` | `BotsController` | campo | `SpawnControlScenario` | public | N03 §doc |
| `EFT/BotsController.cs:99` | `BotsController` | campo | `BotPresets` | public | N03 §doc |
| `EFT/BotsController.cs:102` | `BotsController` | campo | `BotScatterings` | public | N03 §doc |
| `EFT/BotsController.cs:105` | `BotsController` | campo | `BotTradersServices_1` | public | N03 §doc |
| `EFT/BotsController.cs:107` | `BotsController` | propriedade | `AllTypes` | public static | N03 §doc |
| `EFT/BotsController.cs:110` | `BotsController` | propriedade | `AiTaskManager` | public | N03 §doc |
| `EFT/BotsController.cs:113` | `BotsController` | propriedade | `EventsController` | public | N03 §doc |
| `EFT/BotsController.cs:116` | `BotsController` | propriedade | `BotGame` | public | N03 §doc |
| `EFT/BotsController.cs:118` | `BotsController` | propriedade | `CoversData` | public | N03 §doc |
| `EFT/BotsController.cs:120` | `BotsController` | propriedade | `GameDateTime` | public | N03 §doc |
| `EFT/BotsController.cs:122` | `BotsController` | propriedade | `IsEnable` | public | N03 §doc |
| `EFT/BotsController.cs:124` | `BotsController` | propriedade | `AliveAndLoadingBotsCount` | public | N03 §doc |
| `EFT/BotsController.cs:126` | `BotsController` | propriedade | `AliveLoadingDelayedBotsCount` | public | N03 §doc |
| `EFT/BotsController.cs:128` | `BotsController` | propriedade | `BotSpawner` | public | N03 §doc |
| `EFT/BotsController.cs:131` | `BotsController` | propriedade | `Players` | public | N03 §doc |
| `EFT/BotsController.cs:134` | `BotsController` | propriedade | `PlantedMines` | public | N03 §doc |
| `EFT/BotsController.cs:136` | `BotsController` | propriedade | `BotTradersServices` | public | N03 §doc |
| `EFT/BotsController.cs:139` | `BotsController` | propriedade | `BotSpawnLimiter` | public | N03 §doc |
| `EFT/BotsController.cs:142` | `BotsController` | propriedade | `BotSmokesVisionSystem` | public | N03 §doc |
| `EFT/BotsController.cs:156` | `BotsController` | construtor | `BotsController` |  | N03 §doc |
| `EFT/BotsController.cs:165` | `BotsController` | método | `Init` | public | N03 §doc |
| `EFT/BotsController.cs:283` | `BotsController` | método | `smethod_0` | public static | N03 §doc |
| `EFT/BotsController.cs:295` | `BotsController` | método | `Disable` | public | N03 §doc |
| `EFT/BotsController.cs:300` | `BotsController` | método | `DebugSpawnErrorCase` | public | N03 §doc |
| `EFT/BotsController.cs:304` | `BotsController` | método | `method_0` | public | N03 §doc |
| `EFT/BotsController.cs:314` | `BotsController` | método | `Groups` | public | N03 §doc |
| `EFT/BotsController.cs:319` | `BotsController` | método | `method_1` | public | N03 §doc |
| `EFT/BotsController.cs:336` | `BotsController` | método | `method_2` | public | N03 §doc |
| `EFT/BotsController.cs:346` | `BotsController` | método | `method_3` | public | N03 §doc |
| `EFT/BotsController.cs:375` | `BotsController` | método | `method_4` | public | N03 §doc |
| `EFT/BotsController.cs:389` | `BotsController` | método | `method_5` | public | N03 §doc |
| `EFT/BotsController.cs:398` | `BotsController` | método | `method_6` | public | N03 §doc |
| `EFT/BotsController.cs:403` | `BotsController` | método | `method_7` | public | N03 §doc |
| `EFT/BotsController.cs:408` | `BotsController` | método | `method_8` | public | N03 §doc |
| `EFT/BotsController.cs:413` | `BotsController` | método | `method_9` | public | N03 §doc |
| `EFT/BotsController.cs:418` | `BotsController` | método | `method_10` | public | N03 §doc |
| `EFT/BotsController.cs:423` | `BotsController` | método | `GetBossPosition` | public | N03 §doc |
| `EFT/BotsController.cs:473` | `BotsController` | método | `ZoneSpawnPoints` | public | N03 §doc |
| `EFT/BotsController.cs:493` | `BotsController` | método | `ZoneNames` | public | N03 §doc |
| `EFT/BotsController.cs:509` | `BotsController` | método | `AllZonesSpawnPoints` | public | N03 §doc |
| `EFT/BotsController.cs:520` | `BotsController` | método | `ActivateBotsByWave` | public async | N03 §doc |
| `EFT/BotsController.cs:528` | `BotsController` | método | `ActivateBotsByWave` | public | N03 §doc |
| `EFT/BotsController.cs:536` | `BotsController` | método | `ActivateBotsWithoutWave` | public | N03 §doc |
| `EFT/BotsController.cs:544` | `BotsController` | método | `method_11` | public | N03 §doc |
| `EFT/BotsController.cs:583` | `BotsController` | método | `method_12` | public | N03 §doc |
| `EFT/BotsController.cs:608` | `BotsController` | método | `AddEnemyToAllGroupsInBotZone` | public | N03 §doc |
| `EFT/BotsController.cs:631` | `BotsController` | método | `AddEnemyToAllGroups` | public | N03 §doc |
| `EFT/BotsController.cs:645` | `BotsController` | método | `GetClosestZone` | public | N03 §doc |
| `EFT/BotsController.cs:650` | `BotsController` | método | `StopGettingInfo` | public | N03 §doc |
| `EFT/BotsController.cs:671` | `BotsController` | método | `DestroyInfo` | public | N03 §doc |
| `EFT/BotsController.cs:680` | `BotsController` | método | `AddActivePLayer` | public | N03 §doc |
| `EFT/BotsController.cs:689` | `BotsController` | método | `ClosestBotToPoint` | public | N03 §doc |
| `EFT/BotsController.cs:694` | `BotsController` | método | `SetSettings` | public | N03 §doc |
| `EFT/BotsController.cs:713` | `BotsController` | método | `FindBotControllerEditorOnly` | public static | N03 §doc |
| `EFT/BotsController.cs:718` | `BotsController` | método | `DebugUpdateSettingsToAllBots` | public | N03 §doc |
| `EFT/BotsController.cs:732` | `BotsController` | método | `DebugChangeParameter` | public | N03 §doc |
| `EFT/BotsController.cs:744` | `BotsController` | método | `SpawnBossDebug` | public | N03 §doc |
| `EFT/BotsController.cs:752` | `BotsController` | método | `ResetGameDateTime` | public | N03 §doc |
| `EFT/BotsController.cs:759` | `BotsController` | método | `GetAllBossPlayers` | public | N03 §doc |
| `EFT/BotsController.cs:764` | `BotsController` | método | `BotDied` | public | N03 §doc |
| `EFT/BotsController.cs:772` | `BotsController` | método | `DebugSpawnServerAnyway` | public | N03 §doc |
| `EFT/BotsController.cs:777` | `BotsController` | método | `SetAllPlayersPursuitDebug` | public | N03 §doc |
| `EFT/BotsController.cs:782` | `BotsController` | método | `DebugLogsAboultRemoveEnemies` | public | N03 §doc |
| `EFT/BotsController.cs:787` | `BotsController` | método | `FullBotsCountInfo` | public | N03 §doc |
| `EFT/BotsController.cs:792` | `BotsController` | método | `GetSpawner` | public | N03 §doc |
| `EFT/BotsController.cs:797` | `BotsController` | método | `DevelopmentTeleportBot` | public | N03 §doc |
| `EFT/BotsController.cs:827` | `BotsController` | método | `DevelopmentTeleportBot` | public | N03 §doc |
| `BotsGroup.cs:27` | `Class272` | campo | `class272_0` | public static readonly | N03 §doc |
| `BotsGroup.cs:29` | `Class272` | campo | `func_0` | public static | N03 §doc |
| `BotsGroup.cs:31` | `Class272` | campo | `func_1` | public static | N03 §doc |
| `BotsGroup.cs:33` | `Class272` | campo | `func_2` | public static | N03 §doc |
| `BotsGroup.cs:35` | `Class272` | campo | `predicate_0` | public static | N03 §doc |
| `BotsGroup.cs:37` | `Class272` | campo | `func_3` | public static | N03 §doc |
| `BotsGroup.cs:39` | `Class272` | campo | `func_4` | public static | N03 §doc |
| `BotsGroup.cs:41` | `Class272` | campo | `func_5` | public static | N03 §doc |
| `BotsGroup.cs:43` | `Class272` | método | `method_0` | public | N03 §doc |
| `BotsGroup.cs:48` | `Class272` | método | `method_1` | public | N03 §doc |
| `BotsGroup.cs:53` | `Class272` | método | `method_2` | public | N03 §doc |
| `BotsGroup.cs:58` | `Class272` | método | `method_3` | public | N03 §doc |
| `BotsGroup.cs:63` | `Class272` | método | `method_4` | public | N03 §doc |
| `BotsGroup.cs:72` | `Class272` | método | `method_5` | public | N03 §doc |
| `BotsGroup.cs:77` | `Class272` | método | `method_6` | public | N03 §doc |
| `BotsGroup.cs:86` | `Class273` | campo | `botsGroup_0` | public | N03 §doc |
| `BotsGroup.cs:88` | `Class273` | campo | `place` | public | N03 §doc |
| `BotsGroup.cs:90` | `Class273` | método | `method_0` | public | N03 §doc |
| `BotsGroup.cs:99` | `Class274` | campo | `botsGroup_0` | public | N03 §doc |
| `BotsGroup.cs:101` | `Class274` | campo | `enemy` | public | N03 §doc |
| `BotsGroup.cs:103` | `Class274` | método | `method_0` | public | N03 §doc |
| `BotsGroup.cs:117` | `Class275` | campo | `place` | public | N03 §doc |
| `BotsGroup.cs:119` | `Class275` | método | `method_0` | public | N03 §doc |
| `BotsGroup.cs:125` | `BotsGroup` | campo | `BotGame` | public readonly | N03 §doc |
| `BotsGroup.cs:127` | `BotsGroup` | campo | `Enemies` | public | N03 §doc |
| `BotsGroup.cs:129` | `BotsGroup` | campo | `Neutrals` | public | N03 §doc |
| `BotsGroup.cs:131` | `BotsGroup` | campo | `Side` | public | N03 §doc |
| `BotsGroup.cs:133` | `BotsGroup` | campo | `CurrentEnemies` | public | N03 §doc |
| `BotsGroup.cs:136` | `BotsGroup` | campo | `Members` | public | N03 §doc |
| `BotsGroup.cs:139` | `BotsGroup` | campo | `GrenadeSmokePlaces` | public | N03 §doc |
| `BotsGroup.cs:142` | `BotsGroup` | campo | `NextGetGoalTime` | public | N03 §doc |
| `BotsGroup.cs:145` | `BotsGroup` | campo | `NextCheckDestination` | public | N03 §doc |
| `BotsGroup.cs:148` | `BotsGroup` | campo | `GroupDangerAreas` | public | N03 §doc |
| `BotsGroup.cs:151` | `BotsGroup` | campo | `DefWildSpawnType` | public | N03 §doc |
| `BotsGroup.cs:154` | `BotsGroup` | campo | `InitialBotMindSettings_1` | public | N03 §doc |
| `BotsGroup.cs:157` | `BotsGroup` | campo | `EnemyPlayerGroups` | public | N03 §doc |
| `BotsGroup.cs:160` | `BotsGroup` | campo | `EnemyByGroupsPmcPlayers` | public | N03 §doc |
| `BotsGroup.cs:163` | `BotsGroup` | campo | `EnemyByGroupsSavagePlayers` | public | N03 §doc |
| `BotsGroup.cs:166` | `BotsGroup` | campo | `InitialBot` | public | N03 §doc |
| `BotsGroup.cs:169` | `BotsGroup` | campo | `IsFirstMemberAdded` | public | N03 §doc |
| `BotsGroup.cs:172` | `BotsGroup` | campo | `RecheckPersonsAfterInit` | public | N03 §doc |
| `BotsGroup.cs:175` | `BotsGroup` | campo | `GroupsIds` | public static | N03 §doc |
| `BotsGroup.cs:178` | `BotsGroup` | propriedade | `Locked` | public | N03 §doc |
| `BotsGroup.cs:180` | `BotsGroup` | propriedade | `InitialBotMindSettings` | public | N03 §doc |
| `BotsGroup.cs:183` | `BotsGroup` | propriedade | `InitialBotType` | public | N03 §doc |
| `BotsGroup.cs:186` | `BotsGroup` | propriedade | `InitialBotDifficulty` | public | N03 §doc |
| `BotsGroup.cs:189` | `BotsGroup` | propriedade | `InitialFileSettings` | public | N03 §doc |
| `BotsGroup.cs:192` | `BotsGroup` | propriedade | `Allies` | public | N03 §doc |
| `BotsGroup.cs:195` | `BotsGroup` | propriedade | `BossGroup` | public | N03 §doc |
| `BotsGroup.cs:197` | `BotsGroup` | propriedade | `DangerAreasCount` | public | N03 §doc |
| `BotsGroup.cs:199` | `BotsGroup` | propriedade | `AssaultGroupsCount` | public | N03 §doc |
| `BotsGroup.cs:202` | `BotsGroup` | propriedade | `EnemyLastSeenTimeSence` | public | N03 §doc |
| `BotsGroup.cs:205` | `BotsGroup` | propriedade | `EnemyLastSeenTimeReal` | public | N03 §doc |
| `BotsGroup.cs:208` | `BotsGroup` | propriedade | `GroupMarkOfUnknown` | public | N03 §doc |
| `BotsGroup.cs:211` | `BotsGroup` | propriedade | `GroupGrenade` | public | N03 §doc |
| `BotsGroup.cs:214` | `BotsGroup` | propriedade | `GroupLaying` | public | N03 §doc |
| `BotsGroup.cs:217` | `BotsGroup` | propriedade | `GroupTalk` | public | N03 §doc |
| `BotsGroup.cs:220` | `BotsGroup` | propriedade | `EnemyLastSeenPositionReal` | public | N03 §doc |
| `BotsGroup.cs:223` | `BotsGroup` | propriedade | `EnemyLastSeenPositionSence` | public | N03 §doc |
| `BotsGroup.cs:226` | `BotsGroup` | propriedade | `LastSoundsController` | public | N03 §doc |
| `BotsGroup.cs:229` | `BotsGroup` | propriedade | `CoverPointMaster` | public | N03 §doc |
| `BotsGroup.cs:232` | `BotsGroup` | propriedade | `BotZone` | public | N03 §doc |
| `BotsGroup.cs:235` | `BotsGroup` | propriedade | `DeadBodiesController` | public | N03 §doc |
| `BotsGroup.cs:238` | `BotsGroup` | propriedade | `BotGroupWarnData` | public | N03 §doc |
| `BotsGroup.cs:241` | `BotsGroup` | propriedade | `Name` | public | N03 §doc |
| `BotsGroup.cs:244` | `BotsGroup` | propriedade | `Id` | public | N03 §doc |
| `BotsGroup.cs:247` | `BotsGroup` | propriedade | `IsLastPositionOld` | public | N03 §doc |
| `BotsGroup.cs:250` | `BotsGroup` | propriedade | `RequestsController` | public | N03 §doc |
| `BotsGroup.cs:253` | `BotsGroup` | propriedade | `ForcedAggressiveForNewPlayers` | public | N03 §doc |
| `BotsGroup.cs:268` | `BotsGroup` | propriedade | `Single_0` | public | N03 §doc |
| `BotsGroup.cs:270` | `BotsGroup` | propriedade | `MembersCount` | public | N03 §doc |
| `BotsGroup.cs:272` | `BotsGroup` | propriedade | `AllyCount` | public | N03 §doc |
| `BotsGroup.cs:275` | `BotsGroup` | propriedade | `PlacesForCheck` | public | N03 §doc |
| `BotsGroup.cs:278` | `BotsGroup` | propriedade | `AnyBodyShootImmediately` | public | N03 §doc |
| `BotsGroup.cs:281` | `BotsGroup` | propriedade | `TargetMembersCount` | public | N03 §doc |
| `BotsGroup.cs:284` | `BotsGroup` | propriedade | `IsFull` | public | N03 §doc |
| `BotsGroup.cs:286` | `BotsGroup` | campo | `OnEnemyAdd` | public | N03 §doc |
| `BotsGroup.cs:288` | `BotsGroup` | campo | `OnEnemyRemove` | public | N03 §doc |
| `BotsGroup.cs:290` | `BotsGroup` | campo | `OnAddNeutral` | public | N03 §doc |
| `BotsGroup.cs:292` | `BotsGroup` | campo | `OnReportEnemy` | public | N03 §doc |
| `BotsGroup.cs:294` | `BotsGroup` | campo | `OnBossSetted` | public | N03 §doc |
| `BotsGroup.cs:296` | `BotsGroup` | campo | `OnMemberRemove` | public | N03 §doc |
| `BotsGroup.cs:298` | `BotsGroup` | campo | `OnMemberAdd` | public | N03 §doc |
| `BotsGroup.cs:300` | `BotsGroup` | construtor | `BotsGroup` |  | N03 §doc |
| `BotsGroup.cs:350` | `BotsGroup` | método | `Lock` | public | N03 §doc |
| `BotsGroup.cs:355` | `BotsGroup` | método | `IsPlayerEnemy` | public | N03 §doc |
| `BotsGroup.cs:406` | `BotsGroup` | método | `IsAlly` | public | N03 §doc |
| `BotsGroup.cs:411` | `BotsGroup` | método | `SetAggressiveToAllNewPlayers` | public | N03 §doc |
| `BotsGroup.cs:416` | `BotsGroup` | método | `HaveMemberWithRole` | public | N03 §doc |
| `BotsGroup.cs:428` | `BotsGroup` | método | `AddEnemyGroupIfAllowed` | public | N03 §doc |
| `BotsGroup.cs:446` | `BotsGroup` | método | `Member` | public | N03 §doc |
| `BotsGroup.cs:451` | `BotsGroup` | método | `Contains` | public | N03 §doc |
| `BotsGroup.cs:456` | `BotsGroup` | método | `CalcGoalForBot` | public | N03 §doc |
| `BotsGroup.cs:462` | `BotsGroup` | método | `YoungestFastPlace` | public | N03 §doc |
| `BotsGroup.cs:478` | `BotsGroup` | método | `YoungestPlace` | public | N03 §doc |
| `BotsGroup.cs:503` | `BotsGroup` | método | `AddAlly` | public | N03 §doc |
| `BotsGroup.cs:511` | `BotsGroup` | método | `RemoveAlly` | public | N03 §doc |
| `BotsGroup.cs:548` | `BotsGroup` | método | `ReportAboutEnemy` | public | N03 §doc |
| `BotsGroup.cs:554` | `BotsGroup` | método | `IsInSmoke` | public | N03 §doc |
| `BotsGroup.cs:574` | `BotsGroup` | método | `AddSmokePlace` | public | N03 §doc |
| `BotsGroup.cs:594` | `BotsGroup` | método | `AddPointToSearch` | public | N03 §doc |
| `BotsGroup.cs:629` | `BotsGroup` | método | `RemoveInfo` | public | N03 §doc |
| `BotsGroup.cs:634` | `BotsGroup` | método | `AddEnemy` | public | N03 §doc |
| `BotsGroup.cs:717` | `BotsGroup` | método | `method_0` | public | N03 §doc |
| `BotsGroup.cs:728` | `BotsGroup` | método | `PlaceChecked` | public | N03 §doc |
| `BotsGroup.cs:733` | `BotsGroup` | método | `RemoveEnemy` | public | N03 §doc |
| `BotsGroup.cs:749` | `BotsGroup` | método | `DeletePlayerCauseDead` | public | N03 §doc |
| `BotsGroup.cs:755` | `BotsGroup` | método | `PointChecked` | public | N03 §doc |
| `BotsGroup.cs:761` | `BotsGroup` | método | `LoseVision` | public | N03 §doc |
| `BotsGroup.cs:771` | `BotsGroup` | método | `GetVision` | public | N03 §doc |
| `BotsGroup.cs:776` | `BotsGroup` | método | `MessageInfoWide` | public | N03 §doc |
| `BotsGroup.cs:786` | `BotsGroup` | método | `MessageInfo` | public | N03 §doc |
| `BotsGroup.cs:791` | `BotsGroup` | método | `CheckAndAddEnemy` | public | N03 §doc |
| `BotsGroup.cs:823` | `BotsGroup` | método | `AddNeutral` | public | N03 §doc |
| `BotsGroup.cs:832` | `BotsGroup` | método | `IsEnemy` | public | N03 §doc |
| `BotsGroup.cs:848` | `BotsGroup` | método | `SetLastVisionEnemyTimeSence` | public | N03 §doc |
| `BotsGroup.cs:854` | `BotsGroup` | método | `SetLastVisionEnemyTimeReal` | public | N03 §doc |
| `BotsGroup.cs:860` | `BotsGroup` | método | `BossAppear` | public | N03 §doc |
| `BotsGroup.cs:869` | `BotsGroup` | método | `ContainsEnemy` | public | N03 §doc |
| `BotsGroup.cs:874` | `BotsGroup` | método | `IsSuitable` | public | N03 §doc |
| `BotsGroup.cs:879` | `BotsGroup` | método | `SetEnemyPos` | public | N03 §doc |
| `BotsGroup.cs:893` | `BotsGroup` | método | `ClosestMemberToPoint` | public | N03 §doc |
| `BotsGroup.cs:914` | `BotsGroup` | método | `method_1` | public | N03 §doc |
| `BotsGroup.cs:935` | `BotsGroup` | método | `method_2` | public | N03 §doc |
| `BotsGroup.cs:953` | `BotsGroup` | método | `AddMember` | public | N03 §doc |
| `BotsGroup.cs:970` | `BotsGroup` | método | `method_3` | public | N03 §doc |
| `BotsGroup.cs:977` | `BotsGroup` | método | `method_4` | public | N03 §doc |
| `BotsGroup.cs:998` | `BotsGroup` | método | `method_5` | public | N03 §doc |
| `BotsGroup.cs:1008` | `BotsGroup` | método | `method_6` | public | N03 §doc |
| `BotsGroup.cs:1036` | `BotsGroup` | método | `method_7` | public | N03 §doc |
| `BotsGroup.cs:1047` | `BotsGroup` | método | `method_8` | public | N03 §doc |
| `BotsGroup.cs:1055` | `BotsGroup` | método | `method_9` | public | N03 §doc |
| `BotsGroup.cs:1063` | `BotsGroup` | método | `method_10` | public | N03 §doc |
| `BotsGroup.cs:1118` | `BotsGroup` | método | `method_11` | public | N03 §doc |
| `BotsGroup.cs:1131` | `BotsGroup` | método | `method_12` | public | N03 §doc |
| `BotsGroup.cs:1136` | `BotsGroup` | método | `method_13` | public | N03 §doc |
| `BotsGroup.cs:1167` | `BotsGroup` | método | `method_14` | public | N03 §doc |
| `BotsGroup.cs:1181` | `BotsGroup` | método | `GetLastSeenPositions` | public | N03 §doc |
| `BotsGroup.cs:1188` | `BotsGroup` | método | `method_15` | public | N03 §doc |
| `BotsGroup.cs:1200` | `BotsGroup` | método | `method_16` | public | N03 §doc |
| `BotsGroup.cs:1218` | `BotsGroup` | método | `method_17` | public | N03 §doc |
| `BotsGroup.cs:1226` | `BotsGroup` | método | `Dispose` | public | N03 §doc |
| `BotsGroup.cs:1245` | `BotsGroup` | método | `ShallRevengeFor` | public | N03 §doc |
| `BotsGroup.cs:1262` | `BotsGroup` | método | `HaveBoss` | public | N03 §doc |
| `BotsGroup.cs:1273` | `BotsGroup` | método | `HaveFollowTarget` | public | N03 §doc |
| `BotsGroup.cs:1285` | `BotsGroup` | método | `GetRandomMember` | public | N03 §doc |
| `BotsGroup.cs:1291` | `BotsGroup` | método | `method_18` | public | N03 §doc |
