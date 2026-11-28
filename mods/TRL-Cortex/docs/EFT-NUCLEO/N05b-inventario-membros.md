# Inventário — EFT núcleo — N05b Memória, tática e demais subsistemas

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **11** · Linhas: **2825**
- Tipos: **15**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `BotMemoryClass.cs` | 1155 | BotMemoryClass, Class1095, Class109| N05b | N05b §doc |
| `BotTacticData.cs` | 102 | BotTacticDat| N05b | N05b §doc |
| `BotStandBy.cs` | 199 | BotStandB| N05b | N05b §doc |
| `BotMedecine.cs` | 108 | BotMedecin| N05b | N05b §doc |
| `BotBoss.cs` | 336 | BotBos| N05b | N05b §doc |
| `BotTalk.cs` | 239 | BotTal| N05b | N05b §doc |
| `BotRequestController.cs` | 276 | BotRequestControlle| N05b | N05b §doc |
| `BotGrenadeToPortal.cs` | 141 | BotGrenadeToPortal, Struct1| N05b | N05b §doc |
| `BotWarnData.cs` | 46 | BotWarnDat| N05b | N05b §doc |
| `ArtilleryDangerPlace.cs` | 186 | ArtilleryDangerPlace, Class27| N05b | N05b §doc |
| `BotUnityEditorRunChecker.cs` | 37 | BotUnityEditorRunChecke| N05b | N05b §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `BotMemoryClass.cs:13` | class | `BotMemoryClass` | public |  | N05b §doc |
| `BotMemoryClass.cs:16` | class | `Class1095` | public |  | N05b §doc |
| `BotMemoryClass.cs:29` | class | `Class1096` | public |  | N05b §doc |
| `BotTacticData.cs:5` | class | `BotTacticData` | public | GClass429 | N05b §doc |
| `BotStandBy.cs:7` | class | `BotStandBy` | public | GClass429 | N05b §doc |
| `BotMedecine.cs:6` | class | `BotMedecine` | public | GClass429 | N05b §doc |
| `BotBoss.cs:7` | class | `BotBoss` | public | GClass429, IBossToFollow | N05b §doc |
| `BotTalk.cs:6` | class | `BotTalk` | public | GClass429 | N05b §doc |
| `BotRequestController.cs:9` | class | `BotRequestController` | public |  | N05b §doc |
| `BotGrenadeToPortal.cs:8` | class | `BotGrenadeToPortal` | public | GClass429(owner) | N05b §doc |
| `BotGrenadeToPortal.cs:12` | struct | `Struct10` | public |  | N05b §doc |
| `BotWarnData.cs:5` | class | `BotWarnData` | public | GClass429 | N05b §doc |
| `ArtilleryDangerPlace.cs:8` | class | `ArtilleryDangerPlace` | public | GClass429 | N05b §doc |
| `ArtilleryDangerPlace.cs:12` | class | `Class277` | public |  | N05b §doc |
| `BotUnityEditorRunChecker.cs:7` | class | `BotUnityEditorRunChecker` | public | GClass429(owner) | N05b §doc |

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
| `BotMemoryClass.cs:18` | `Class1095` | campo | `BotMemoryClass` | public | N05b §doc |
| `BotMemoryClass.cs:20` | `Class1095` | campo | `enemy` | public | N05b §doc |
| `BotMemoryClass.cs:22` | `Class1095` | método | `method_0` | public | N05b §doc |
| `BotMemoryClass.cs:31` | `Class1096` | campo | `BotMemoryClass` | public | N05b §doc |
| `BotMemoryClass.cs:33` | `Class1096` | campo | `damageInfo` | public | N05b §doc |
| `BotMemoryClass.cs:35` | `Class1096` | método | `method_0` | public | N05b §doc |
| `BotMemoryClass.cs:44` | `BotMemoryClass` | campo | `SDIST_TO_AFFECT_CLOSE_ENEMY` | public const | N05b §doc |
| `BotMemoryClass.cs:46` | `BotMemoryClass` | campo | `SDIST_CLOSE_COVER` | public const | N05b §doc |
| `BotMemoryClass.cs:48` | `BotMemoryClass` | campo | `CurrentPlaceForCheck` | public | N05b §doc |
| `BotMemoryClass.cs:50` | `BotMemoryClass` | campo | `DangerData` | public | N05b §doc |
| `BotMemoryClass.cs:52` | `BotMemoryClass` | campo | `BotCurrentCoverInfo` | public | N05b §doc |
| `BotMemoryClass.cs:54` | `BotMemoryClass` | campo | `ActivatedPos` | public | N05b §doc |
| `BotMemoryClass.cs:56` | `BotMemoryClass` | campo | `botObserveData` | public | N05b §doc |
| `BotMemoryClass.cs:58` | `BotMemoryClass` | campo | `GoalTarget` | public | N05b §doc |
| `BotMemoryClass.cs:61` | `BotMemoryClass` | campo | `BotsGroup_0` | public | N05b §doc |
| `BotMemoryClass.cs:64` | `BotMemoryClass` | campo | `BotOwner_0` | public | N05b §doc |
| `BotMemoryClass.cs:67` | `BotMemoryClass` | campo | `Bool_0` | public | N05b §doc |
| `BotMemoryClass.cs:70` | `BotMemoryClass` | campo | `EnemyInfo_0` | public | N05b §doc |
| `BotMemoryClass.cs:73` | `BotMemoryClass` | campo | `PlaceForCheck_0` | public | N05b §doc |
| `BotMemoryClass.cs:76` | `BotMemoryClass` | campo | `Float_0` | public | N05b §doc |
| `BotMemoryClass.cs:79` | `BotMemoryClass` | campo | `Float_1` | public | N05b §doc |
| `BotMemoryClass.cs:82` | `BotMemoryClass` | campo | `Float_2` | public | N05b §doc |
| `BotMemoryClass.cs:85` | `BotMemoryClass` | campo | `Float_3` | public | N05b §doc |
| `BotMemoryClass.cs:88` | `BotMemoryClass` | campo | `Bool_1` | public | N05b §doc |
| `BotMemoryClass.cs:91` | `BotMemoryClass` | campo | `BotLastBlindEffectModifierClass` | public | N05b §doc |
| `BotMemoryClass.cs:94` | `BotMemoryClass` | campo | `Float_4` | public | N05b §doc |
| `BotMemoryClass.cs:97` | `BotMemoryClass` | campo | `Float_5` | public | N05b §doc |
| `BotMemoryClass.cs:100` | `BotMemoryClass` | campo | `action_0` | private | N05b §doc |
| `BotMemoryClass.cs:103` | `BotMemoryClass` | campo | `action_1` | private | N05b §doc |
| `BotMemoryClass.cs:106` | `BotMemoryClass` | campo | `action_2` | private | N05b §doc |
| `BotMemoryClass.cs:109` | `BotMemoryClass` | campo | `action_3` | private | N05b §doc |
| `BotMemoryClass.cs:112` | `BotMemoryClass` | campo | `action_4` | private | N05b §doc |
| `BotMemoryClass.cs:115` | `BotMemoryClass` | campo | `action_5` | private | N05b §doc |
| `BotMemoryClass.cs:117` | `BotMemoryClass` | campo | `nextTryMoveToEnemyLogTime` | public | N05b §doc |
| `BotMemoryClass.cs:121` | `BotMemoryClass` | campo | `Gclass579_0` | public | N05b §doc |
| `BotMemoryClass.cs:125` | `BotMemoryClass` | campo | `Float_6` | public | N05b §doc |
| `BotMemoryClass.cs:129` | `BotMemoryClass` | campo | `Float_7` | public | N05b §doc |
| `BotMemoryClass.cs:133` | `BotMemoryClass` | campo | `Vector3_0` | public | N05b §doc |
| `BotMemoryClass.cs:137` | `BotMemoryClass` | campo | `Float_8` | public | N05b §doc |
| `BotMemoryClass.cs:141` | `BotMemoryClass` | campo | `Bool_2` | public | N05b §doc |
| `BotMemoryClass.cs:145` | `BotMemoryClass` | campo | `EnemyInfo_1` | public | N05b §doc |
| `BotMemoryClass.cs:149` | `BotMemoryClass` | campo | `Float_9` | public | N05b §doc |
| `BotMemoryClass.cs:153` | `BotMemoryClass` | campo | `Bool_3` | public | N05b §doc |
| `BotMemoryClass.cs:157` | `BotMemoryClass` | campo | `Bool_4` | public | N05b §doc |
| `BotMemoryClass.cs:161` | `BotMemoryClass` | campo | `Float_10` | public | N05b §doc |
| `BotMemoryClass.cs:163` | `BotMemoryClass` | propriedade | `CurCustomCoverPoint` | public | N05b §doc |
| `BotMemoryClass.cs:191` | `BotMemoryClass` | propriedade | `IsDamaged` | public | N05b §doc |
| `BotMemoryClass.cs:207` | `BotMemoryClass` | propriedade | `LeaveCoverTime` | public | N05b §doc |
| `BotMemoryClass.cs:265` | `BotMemoryClass` | propriedade | `ShallChangeCoverToFindEnemy` | public | N05b §doc |
| `BotMemoryClass.cs:428` | `BotMemoryClass` | propriedade | `IsUnderFire` | public | N05b §doc |
| `BotMemoryClass.cs:430` | `BotMemoryClass` | propriedade | `HaveEnemy` | public | N05b §doc |
| `BotMemoryClass.cs:432` | `BotMemoryClass` | propriedade | `HaveGoal` | public | N05b §doc |
| `BotMemoryClass.cs:614` | `BotMemoryClass` | método | `method_0` | public | N05b §doc |
| `BotMemoryClass.cs:629` | `BotMemoryClass` | construtor | `BotMemoryClass` |  | N05b §doc |
| `BotMemoryClass.cs:640` | `BotMemoryClass` | método | `method_1` | public | N05b §doc |
| `BotMemoryClass.cs:658` | `BotMemoryClass` | método | `Spotted` | public | N05b §doc |
| `BotMemoryClass.cs:685` | `BotMemoryClass` | método | `LastEnemyVisionOld` | public | N05b §doc |
| `BotMemoryClass.cs:690` | `BotMemoryClass` | método | `SetCoverPoints` | public | N05b §doc |
| `BotMemoryClass.cs:704` | `BotMemoryClass` | método | `LoseVisionCurrentEnemy` | public | N05b §doc |
| `BotMemoryClass.cs:709` | `BotMemoryClass` | método | `CheckIsInCover2` | public | N05b §doc |
| `BotMemoryClass.cs:722` | `BotMemoryClass` | método | `ManualUpdate` | public | N05b §doc |
| `BotMemoryClass.cs:728` | `BotMemoryClass` | método | `method_2` | public | N05b §doc |
| `BotMemoryClass.cs:737` | `BotMemoryClass` | método | `DeleteInfoAboutEnemy` | public | N05b §doc |
| `BotMemoryClass.cs:768` | `BotMemoryClass` | método | `AddEnemy` | public | N05b §doc |
| `BotMemoryClass.cs:800` | `BotMemoryClass` | método | `MessageInfo` | public | N05b §doc |
| `BotMemoryClass.cs:814` | `BotMemoryClass` | método | `SetLastTimeSeeEnemy` | public | N05b §doc |
| `BotMemoryClass.cs:819` | `BotMemoryClass` | método | `RemovePlaceForCheck` | public | N05b §doc |
| `BotMemoryClass.cs:827` | `BotMemoryClass` | método | `Activate` | public | N05b §doc |
| `BotMemoryClass.cs:836` | `BotMemoryClass` | método | `ComeToPoint` | public | N05b §doc |
| `BotMemoryClass.cs:842` | `BotMemoryClass` | método | `GetHit` | public | N05b §doc |
| `BotMemoryClass.cs:866` | `BotMemoryClass` | método | `SetPanicPoint` | public | N05b §doc |
| `BotMemoryClass.cs:888` | `BotMemoryClass` | método | `TryGetInCoverSay` | public | N05b §doc |
| `BotMemoryClass.cs:897` | `BotMemoryClass` | método | `BodyFound` | public | N05b §doc |
| `BotMemoryClass.cs:913` | `BotMemoryClass` | método | `CheckIsPeace` | public | N05b §doc |
| `BotMemoryClass.cs:932` | `BotMemoryClass` | método | `SetUnderFire` | public | N05b §doc |
| `BotMemoryClass.cs:946` | `BotMemoryClass` | método | `UseDogFightOut` | public | N05b §doc |
| `BotMemoryClass.cs:951` | `BotMemoryClass` | método | `method_3` | public | N05b §doc |
| `BotMemoryClass.cs:966` | `BotMemoryClass` | método | `method_4` | public | N05b §doc |
| `BotMemoryClass.cs:974` | `BotMemoryClass` | método | `method_5` | public | N05b §doc |
| `BotMemoryClass.cs:982` | `BotMemoryClass` | método | `method_6` | public | N05b §doc |
| `BotMemoryClass.cs:1007` | `BotMemoryClass` | método | `method_7` | public | N05b §doc |
| `BotMemoryClass.cs:1022` | `BotMemoryClass` | método | `method_8` | public | N05b §doc |
| `BotMemoryClass.cs:1149` | `BotMemoryClass` | método | `Dispose` | public | N05b §doc |
| `BotTacticData.cs:7` | `BotTacticData` | campo | `AggressionCoef` | public | N05b §doc |
| `BotTacticData.cs:10` | `BotTacticData` | campo | `ShallReturnToAttack` | public | N05b §doc |
| `BotTacticData.cs:13` | `BotTacticData` | campo | `ReturnToAttackTime` | public | N05b §doc |
| `BotTacticData.cs:15` | `BotTacticData` | propriedade | `Tactic` | public | N05b §doc |
| `BotTacticData.cs:18` | `BotTacticData` | propriedade | `SubTactic` | public | N05b §doc |
| `BotTacticData.cs:20` | `BotTacticData` | construtor | `BotTacticData` |  | N05b §doc |
| `BotTacticData.cs:25` | `BotTacticData` | método | `IsCurTactic` | public | N05b §doc |
| `BotTacticData.cs:30` | `BotTacticData` | método | `Activate` | public | N05b §doc |
| `BotTacticData.cs:63` | `BotTacticData` | método | `AggressionChange` | public | N05b §doc |
| `BotTacticData.cs:68` | `BotTacticData` | método | `SetTactic` | public | N05b §doc |
| `BotTacticData.cs:84` | `BotTacticData` | método | `UpdateChangeTactics` | public | N05b §doc |
| `BotTacticData.cs:93` | `BotTacticData` | método | `method_0` | public | N05b §doc |
| `BotTacticData.cs:98` | `BotTacticData` | método | `Dispose` | public | N05b §doc |
| `BotStandBy.cs:10` | `BotStandBy` | campo | `DIST_TO_SLEEP` | public | N05b §doc |
| `BotStandBy.cs:13` | `BotStandBy` | campo | `DIST_TO_ACTIVATE` | public | N05b §doc |
| `BotStandBy.cs:16` | `BotStandBy` | campo | `MIN_TIME_AFTER_HIT` | public | N05b §doc |
| `BotStandBy.cs:19` | `BotStandBy` | campo | `NextCheckTime` | public | N05b §doc |
| `BotStandBy.cs:22` | `BotStandBy` | campo | `NextTimePosibleGoTo` | public | N05b §doc |
| `BotStandBy.cs:25` | `BotStandBy` | campo | `StandByType_1` | public | N05b §doc |
| `BotStandBy.cs:28` | `BotStandBy` | campo | `CurPoint` | public | N05b §doc |
| `BotStandBy.cs:44` | `BotStandBy` | propriedade | `CanDoStandBy` | public | N05b §doc |
| `BotStandBy.cs:46` | `BotStandBy` | construtor | `BotStandBy` |  | N05b §doc |
| `BotStandBy.cs:51` | `BotStandBy` | método | `InitPoints` | public | N05b §doc |
| `BotStandBy.cs:77` | `BotStandBy` | método | `Update` | public | N05b §doc |
| `BotStandBy.cs:126` | `BotStandBy` | método | `Activate` | public | N05b §doc |
| `BotStandBy.cs:136` | `BotStandBy` | método | `UpdateNode` | public | N05b §doc |
| `BotStandBy.cs:165` | `BotStandBy` | método | `GetHit` | public | N05b §doc |
| `BotStandBy.cs:171` | `BotStandBy` | método | `DebugActivate` | public | N05b §doc |
| `BotStandBy.cs:175` | `BotStandBy` | método | `DistancesInfo` | public | N05b §doc |
| `BotStandBy.cs:180` | `BotStandBy` | método | `method_0` | public | N05b §doc |
| `BotStandBy.cs:189` | `BotStandBy` | método | `method_1` | public | N05b §doc |
| `BotMedecine.cs:8` | `BotMedecine` | campo | `secureSlots` | public static readonly | N05b §doc |
| `BotMedecine.cs:10` | `BotMedecine` | campo | `anySlots` | public static readonly | N05b §doc |
| `BotMedecine.cs:21` | `BotMedecine` | campo | `pockets` | public static readonly | N05b §doc |
| `BotMedecine.cs:23` | `BotMedecine` | campo | `allVisible` | public static readonly | N05b §doc |
| `BotMedecine.cs:30` | `BotMedecine` | campo | `FirstAid` | public | N05b §doc |
| `BotMedecine.cs:32` | `BotMedecine` | campo | `Stimulators` | public | N05b §doc |
| `BotMedecine.cs:34` | `BotMedecine` | campo | `SurgicalKit` | public | N05b §doc |
| `BotMedecine.cs:37` | `BotMedecine` | campo | `RecheckPeriod` | public | N05b §doc |
| `BotMedecine.cs:40` | `BotMedecine` | propriedade | `Using` | public | N05b §doc |
| `BotMedecine.cs:42` | `BotMedecine` | construtor | `BotMedecine` |  | N05b §doc |
| `BotMedecine.cs:65` | `BotMedecine` | método | `Activate` | public | N05b §doc |
| `BotMedecine.cs:72` | `BotMedecine` | método | `ManualUpdate` | public | N05b §doc |
| `BotMedecine.cs:84` | `BotMedecine` | método | `RefreshCurMeds` | public | N05b §doc |
| `BotMedecine.cs:91` | `BotMedecine` | método | `GetDamaged` | public | N05b §doc |
| `BotMedecine.cs:97` | `BotMedecine` | método | `method_0` | public | N05b §doc |
| `BotMedecine.cs:102` | `BotMedecine` | método | `Dispose` | public | N05b §doc |
| `BotBoss.cs:10` | `BotBoss` | campo | `Followers_1` | public | N05b §doc |
| `BotBoss.cs:13` | `BotBoss` | campo | `PatrolMove` | public | N05b §doc |
| `BotBoss.cs:16` | `BotBoss` | propriedade | `IamBoss` | public | N05b §doc |
| `BotBoss.cs:18` | `BotBoss` | propriedade | `AllowRequestSelf` | public | N05b §doc |
| `BotBoss.cs:21` | `BotBoss` | propriedade | `BossLogic` | public | N05b §doc |
| `BotBoss.cs:24` | `BotBoss` | propriedade | `NeedProtection` | public | N05b §doc |
| `BotBoss.cs:26` | `BotBoss` | propriedade | `PatrollingData` | public | N05b §doc |
| `BotBoss.cs:28` | `BotBoss` | propriedade | `IsAI` | public | N05b §doc |
| `BotBoss.cs:30` | `BotBoss` | propriedade | `Owner` | public | N05b §doc |
| `BotBoss.cs:56` | `BotBoss` | propriedade | `Position` | public | N05b §doc |
| `BotBoss.cs:58` | `BotBoss` | propriedade | `MoveSpeed` | public | N05b §doc |
| `BotBoss.cs:60` | `BotBoss` | propriedade | `DebugInfoFollower` | public | N05b §doc |
| `BotBoss.cs:62` | `BotBoss` | propriedade | `Followers` | public | N05b §doc |
| `BotBoss.cs:64` | `BotBoss` | propriedade | `FollowersTargetCount` | public | N05b §doc |
| `BotBoss.cs:66` | `BotBoss` | propriedade | `IsAlive` | public | N05b §doc |
| `BotBoss.cs:68` | `BotBoss` | propriedade | `Id` | public | N05b §doc |
| `BotBoss.cs:70` | `BotBoss` | propriedade | `TargetFollowersCount` | public | N05b §doc |
| `BotBoss.cs:72` | `BotBoss` | campo | `OnBossDead` | public | N05b §doc |
| `BotBoss.cs:74` | `BotBoss` | campo | `OnBecomeBoss` | public | N05b §doc |
| `BotBoss.cs:76` | `BotBoss` | campo | `OnFollowerStatusChange` | public | N05b §doc |
| `BotBoss.cs:78` | `BotBoss` | método | `IsFollowerSuitableForBoss` | public static | N05b §doc |
| `BotBoss.cs:83` | `BotBoss` | construtor | `BotBoss` |  | N05b §doc |
| `BotBoss.cs:97` | `BotBoss` | método | `GetPatrolPosByIndex` | public | N05b §doc |
| `BotBoss.cs:106` | `BotBoss` | método | `GetBossLogic` | public | N05b §doc |
| `BotBoss.cs:111` | `BotBoss` | método | `ManualUpdate` | public | N05b §doc |
| `BotBoss.cs:120` | `BotBoss` | método | `Player` | public | N05b §doc |
| `BotBoss.cs:125` | `BotBoss` | método | `CurEnemy` | public | N05b §doc |
| `BotBoss.cs:130` | `BotBoss` | método | `GetFirstFollower` | public | N05b §doc |
| `BotBoss.cs:151` | `BotBoss` | método | `SetBoss` | public | N05b §doc |
| `BotBoss.cs:161` | `BotBoss` | método | `HaveFollowers` | public | N05b §doc |
| `BotBoss.cs:166` | `BotBoss` | método | `RemoveFollower` | public | N05b §doc |
| `BotBoss.cs:172` | `BotBoss` | método | `IsMe` | public | N05b §doc |
| `BotBoss.cs:177` | `BotBoss` | método | `DeletePlayer` | public | N05b §doc |
| `BotBoss.cs:185` | `BotBoss` | método | `OfferSelf` | public | N05b §doc |
| `BotBoss.cs:204` | `BotBoss` | método | `method_0` | public | N05b §doc |
| `BotBoss.cs:312` | `BotBoss` | método | `method_1` | public | N05b §doc |
| `BotBoss.cs:317` | `BotBoss` | método | `Dispose` | public | N05b §doc |
| `BotTalk.cs:9` | `BotTalk` | campo | `QUERY_WAIT_TIME` | public const | N05b §doc |
| `BotTalk.cs:12` | `BotTalk` | campo | `NextCanSayTime` | public | N05b §doc |
| `BotTalk.cs:15` | `BotTalk` | campo | `HaveSomeThingToSay` | public | N05b §doc |
| `BotTalk.cs:18` | `BotTalk` | campo | `CanSay` | public | N05b §doc |
| `BotTalk.cs:21` | `BotTalk` | campo | `EndWaitQueryTime` | public | N05b §doc |
| `BotTalk.cs:24` | `BotTalk` | campo | `TryToTalk` | public | N05b §doc |
| `BotTalk.cs:27` | `BotTalk` | campo | `Priority` | public | N05b §doc |
| `BotTalk.cs:30` | `BotTalk` | campo | `IsSilence` | public | N05b §doc |
| `BotTalk.cs:33` | `BotTalk` | campo | `SilenceEnds` | public | N05b §doc |
| `BotTalk.cs:47` | `BotTalk` | construtor | `BotTalk` |  | N05b §doc |
| `BotTalk.cs:54` | `BotTalk` | método | `Say` | public | N05b §doc |
| `BotTalk.cs:71` | `BotTalk` | método | `DropNextSayPeriod` | public | N05b §doc |
| `BotTalk.cs:76` | `BotTalk` | método | `ManualUpdate` | public | N05b §doc |
| `BotTalk.cs:81` | `BotTalk` | método | `TrySay` | public | N05b §doc |
| `BotTalk.cs:86` | `BotTalk` | método | `TrySay` | public | N05b §doc |
| `BotTalk.cs:91` | `BotTalk` | método | `TrySay` | public | N05b §doc |
| `BotTalk.cs:107` | `BotTalk` | método | `Activate` | public | N05b §doc |
| `BotTalk.cs:112` | `BotTalk` | método | `method_0` | public | N05b §doc |
| `BotTalk.cs:149` | `BotTalk` | método | `method_1` | public | N05b §doc |
| `BotTalk.cs:179` | `BotTalk` | método | `method_2` | public | N05b §doc |
| `BotTalk.cs:190` | `BotTalk` | método | `method_3` | public | N05b §doc |
| `BotTalk.cs:209` | `BotTalk` | método | `method_4` | public | N05b §doc |
| `BotTalk.cs:228` | `BotTalk` | método | `method_5` | public | N05b §doc |
| `BotTalk.cs:234` | `BotTalk` | método | `SetSilence` | public | N05b §doc |
| `BotRequestController.cs:11` | `BotRequestController` | campo | `PHRASE_DIST_SQRT` | public const | N05b §doc |
| `BotRequestController.cs:14` | `BotRequestController` | campo | `DELTA_TIME_ACTIVATE_REQUEST_SEC` | public const | N05b §doc |
| `BotRequestController.cs:17` | `BotRequestController` | campo | `DELTA_TIME_SEARCH_REQUEST_FO_SELF` | public const | N05b §doc |
| `BotRequestController.cs:19` | `BotRequestController` | campo | `CurRequest` | public | N05b §doc |
| `BotRequestController.cs:22` | `BotRequestController` | campo | `Owner` | public | N05b §doc |
| `BotRequestController.cs:25` | `BotRequestController` | campo | `NextFindTime` | public | N05b §doc |
| `BotRequestController.cs:28` | `BotRequestController` | campo | `NextRequestTime` | public | N05b §doc |
| `BotRequestController.cs:31` | `BotRequestController` | campo | `NextGoToPointRequestTime` | public | N05b §doc |
| `BotRequestController.cs:34` | `BotRequestController` | campo | `NextThrowGrenadeRequestTime` | public | N05b §doc |
| `BotRequestController.cs:37` | `BotRequestController` | campo | `GroupRequestController_1` | public | N05b §doc |
| `BotRequestController.cs:40` | `BotRequestController` | campo | `BlockUntil` | public | N05b §doc |
| `BotRequestController.cs:43` | `BotRequestController` | campo | `LastSetRequestTime_1` | public | N05b §doc |
| `BotRequestController.cs:45` | `BotRequestController` | propriedade | `LastSetRequestTime` | public | N05b §doc |
| `BotRequestController.cs:60` | `BotRequestController` | método | `GetRequestsCount` | public | N05b §doc |
| `BotRequestController.cs:69` | `BotRequestController` | método | `method_0` | public | N05b §doc |
| `BotRequestController.cs:76` | `BotRequestController` | construtor | `BotRequestController` |  | N05b §doc |
| `BotRequestController.cs:85` | `BotRequestController` | método | `TryThrowSuppressionRequest` | public | N05b §doc |
| `BotRequestController.cs:99` | `BotRequestController` | método | `TryActivateGoToPointRequest` | public | N05b §doc |
| `BotRequestController.cs:108` | `BotRequestController` | método | `TryActivateThrowGrenadeRequest` | public | N05b §doc |
| `BotRequestController.cs:118` | `BotRequestController` | método | `TryActivateOpenDoorRequest` | public | N05b §doc |
| `BotRequestController.cs:127` | `BotRequestController` | método | `TryActivateThrowGrenadeRequestToPlace` | public | N05b §doc |
| `BotRequestController.cs:137` | `BotRequestController` | método | `TryActivateThrowGrenadeRequest` | public | N05b §doc |
| `BotRequestController.cs:161` | `BotRequestController` | método | `TrySayNegative` | public | N05b §doc |
| `BotRequestController.cs:170` | `BotRequestController` | método | `Update` | public | N05b §doc |
| `BotRequestController.cs:176` | `BotRequestController` | método | `TryToFind` | public | N05b §doc |
| `BotRequestController.cs:185` | `BotRequestController` | método | `SetCurrentRequest` | public | N05b §doc |
| `BotRequestController.cs:191` | `BotRequestController` | método | `CompleteRequest` | public | N05b §doc |
| `BotRequestController.cs:201` | `BotRequestController` | método | `ResetTimer` | public | N05b §doc |
| `BotRequestController.cs:206` | `BotRequestController` | método | `RemoveAllRequestByRequester` | public | N05b §doc |
| `BotRequestController.cs:214` | `BotRequestController` | método | `HaveActivatedRequests` | public | N05b §doc |
| `BotRequestController.cs:219` | `BotRequestController` | método | `TryStopCurrent` | public | N05b §doc |
| `BotRequestController.cs:244` | `BotRequestController` | método | `DoNotAcceptRequests` | public | N05b §doc |
| `BotRequestController.cs:249` | `BotRequestController` | método | `IsAvailableByTime` | public | N05b §doc |
| `BotRequestController.cs:254` | `BotRequestController` | método | `method_1` | public | N05b §doc |
| `BotRequestController.cs:263` | `BotRequestController` | método | `method_2` | public | N05b §doc |
| `BotRequestController.cs:268` | `BotRequestController` | método | `Dispose` | public | N05b §doc |
| `BotGrenadeToPortal.cs:14` | `Struct10` | campo | `d` | public | N05b §doc |
| `BotGrenadeToPortal.cs:18` | `BotGrenadeToPortal` | campo | `NextCheck` | public | N05b §doc |
| `BotGrenadeToPortal.cs:21` | `BotGrenadeToPortal` | campo | `IndexAng` | public | N05b §doc |
| `BotGrenadeToPortal.cs:24` | `BotGrenadeToPortal` | campo | `MaxThrowSDist` | public const | N05b §doc |
| `BotGrenadeToPortal.cs:27` | `BotGrenadeToPortal` | campo | `MaxEnemyToPortalSDist` | public const | N05b §doc |
| `BotGrenadeToPortal.cs:30` | `BotGrenadeToPortal` | campo | `PERIOD_GRENADE_TO_PORTALS` | public const | N05b §doc |
| `BotGrenadeToPortal.cs:33` | `BotGrenadeToPortal` | campo | `ListOfPossibleAng` | public static | N05b §doc |
| `BotGrenadeToPortal.cs:52` | `BotGrenadeToPortal` | método | `ManualUpdate` | public | N05b §doc |
| `BotGrenadeToPortal.cs:61` | `BotGrenadeToPortal` | método | `method_0` | public | N05b §doc |
| `BotGrenadeToPortal.cs:101` | `BotGrenadeToPortal` | método | `method_1` | public | N05b §doc |
| `BotGrenadeToPortal.cs:128` | `BotGrenadeToPortal` | método | `method_2` | public | N05b §doc |
| `BotGrenadeToPortal.cs:137` | `BotGrenadeToPortal` | método | `smethod_0` | public static | N05b §doc |
| `BotWarnData.cs:8` | `BotWarnData` | campo | `WarnPlayerRequest_1` | public | N05b §doc |
| `BotWarnData.cs:10` | `BotWarnData` | propriedade | `WarnPlayerRequest` | public | N05b §doc |
| `BotWarnData.cs:12` | `BotWarnData` | construtor | `BotWarnData` |  | N05b §doc |
| `BotWarnData.cs:17` | `BotWarnData` | método | `ThrowWarnPlayerRequest` | public | N05b §doc |
| `BotWarnData.cs:27` | `BotWarnData` | método | `ManualUpdate` | public | N05b §doc |
| `BotWarnData.cs:36` | `BotWarnData` | método | `StopWarn` | public | N05b §doc |
| `BotWarnData.cs:42` | `BotWarnData` | método | `Dispose` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:14` | `Class277` | campo | `class277_0` | public static readonly | N05b §doc |
| `ArtilleryDangerPlace.cs:16` | `Class277` | campo | `func_0` | public static | N05b §doc |
| `ArtilleryDangerPlace.cs:18` | `Class277` | método | `method_0` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:24` | `ArtilleryDangerPlace` | campo | `ActiveZonesSpottedCovers` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:27` | `ArtilleryDangerPlace` | campo | `LastCheckTime` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:30` | `ArtilleryDangerPlace` | campo | `ZonesToRemove` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:33` | `ArtilleryDangerPlace` | campo | `MaxActiveZoneRadius` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:35` | `ArtilleryDangerPlace` | propriedade | `IsActive` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:37` | `ArtilleryDangerPlace` | propriedade | `MaxDangerRadius` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:39` | `ArtilleryDangerPlace` | construtor | `ArtilleryDangerPlace` |  | N05b §doc |
| `ArtilleryDangerPlace.cs:44` | `ArtilleryDangerPlace` | método | `ShallEnd` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:49` | `ArtilleryDangerPlace` | método | `ShallRunAway` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:54` | `ArtilleryDangerPlace` | método | `ManualUpdate` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:65` | `ArtilleryDangerPlace` | método | `Dispose` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:71` | `ArtilleryDangerPlace` | método | `OnArtilleryEnd` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:77` | `ArtilleryDangerPlace` | método | `GetClosestZone` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:107` | `ArtilleryDangerPlace` | método | `method_0` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:118` | `ArtilleryDangerPlace` | método | `method_1` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:131` | `ArtilleryDangerPlace` | método | `method_2` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:142` | `ArtilleryDangerPlace` | método | `method_3` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:155` | `ArtilleryDangerPlace` | método | `method_4` | public | N05b §doc |
| `ArtilleryDangerPlace.cs:168` | `ArtilleryDangerPlace` | método | `GetAveragePositionOfAllZonesCenters` | public | N05b §doc |
| `BotUnityEditorRunChecker.cs:10` | `BotUnityEditorRunChecker` | campo | `List` | public | N05b §doc |
| `BotUnityEditorRunChecker.cs:12` | `BotUnityEditorRunChecker` | método | `Activate` | public | N05b §doc |
| `BotUnityEditorRunChecker.cs:16` | `BotUnityEditorRunChecker` | método | `ManualLateUpdate` | public | N05b §doc |
| `BotUnityEditorRunChecker.cs:20` | `BotUnityEditorRunChecker` | método | `method_0` | public | N05b §doc |
| `BotUnityEditorRunChecker.cs:34` | `BotUnityEditorRunChecker` | método | `Dispose` | public | N05b §doc |
