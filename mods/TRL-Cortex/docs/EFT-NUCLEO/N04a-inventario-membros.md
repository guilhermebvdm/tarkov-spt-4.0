# Inventário — EFT núcleo — N04a Visão, sentidos e agendador de tarefas

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **7** · Linhas: **2041**
- Tipos: **13**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `LookSensor.cs` | 435 | LookSenso| N04a | N04a §doc |
| `BotHeadData.cs` | 191 | BotHeadData, EHeadState, EBotHeadDirectio| N04a | N04a §doc |
| `BotNightVisionData.cs` | 254 | BotNightVisionData, Class24| N04a | N04a §doc |
| `BotFriendChecker.cs` | 113 | BotFriendChecke| N04a | N04a §doc |
| `BotTilt.cs` | 52 | BotTil| N04a | N04a §doc |
| `BotDifficultySettingsClass.cs` | 681 | BotDifficultySettingsClas| N04a | N04a §doc |
| `AITaskManager.cs` | 315 | AITaskManager, GClass607, Class284, Class28| N04a | N04a §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `LookSensor.cs:8` | class | `LookSensor` | public | GInterface13 | N04a §doc |
| `BotHeadData.cs:6` | class | `BotHeadData` | public | GClass429 | N04a §doc |
| `BotHeadData.cs:8` | enum | `EHeadState` | public |  | N04a §doc |
| `BotHeadData.cs:15` | enum | `EBotHeadDirection` | public |  | N04a §doc |
| `BotNightVisionData.cs:12` | class | `BotNightVisionData` | public | GClass429 | N04a §doc |
| `BotNightVisionData.cs:15` | class | `Class243` | public |  | N04a §doc |
| `BotFriendChecker.cs:6` | class | `BotFriendChecker` | public | GClass429 | N04a §doc |
| `BotTilt.cs:5` | class | `BotTilt` | public | GClass429 | N04a §doc |
| `BotDifficultySettingsClass.cs:10` | class | `BotDifficultySettingsClass` | public |  | N04a §doc |
| `AITaskManager.cs:6` | class | `AITaskManager` | public |  | N04a §doc |
| `AITaskManager.cs:8` | class | `GClass607` | public |  | N04a §doc |
| `AITaskManager.cs:41` | class | `Class284` | public |  | N04a §doc |
| `AITaskManager.cs:43` | class | `Class285` | public |  | N04a §doc |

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
| `LookSensor.cs:10` | `LookSensor` | campo | `VISIBLE_ANGLE` | public readonly | N04a §doc |
| `LookSensor.cs:12` | `LookSensor` | campo | `VISIBLE_ANGLE_LIGHT` | public readonly | N04a §doc |
| `LookSensor.cs:14` | `LookSensor` | campo | `VISIBLE_ANGLE_NIGHTVISION` | public readonly | N04a §doc |
| `LookSensor.cs:17` | `LookSensor` | campo | `BotOwner` | public | N04a §doc |
| `LookSensor.cs:20` | `LookSensor` | campo | `WeaponRootTransform` | public | N04a §doc |
| `LookSensor.cs:23` | `LookSensor` | campo | `OwnerTransform` | public | N04a §doc |
| `LookSensor.cs:26` | `LookSensor` | campo | `WeaponRootPoint` | public | N04a §doc |
| `LookSensor.cs:29` | `LookSensor` | campo | `LookSensorShootPosition` | public | N04a §doc |
| `LookSensor.cs:31` | `LookSensor` | campo | `HeadPoint` | public | N04a §doc |
| `LookSensor.cs:34` | `LookSensor` | campo | `UpdateTimer` | public | N04a §doc |
| `LookSensor.cs:37` | `LookSensor` | campo | `LookCount` | public | N04a §doc |
| `LookSensor.cs:40` | `LookSensor` | campo | `VisionCurve` | public | N04a §doc |
| `LookSensor.cs:43` | `LookSensor` | campo | `IsTaskCompleted` | public | N04a §doc |
| `LookSensor.cs:46` | `LookSensor` | campo | `BotSettings` | public | N04a §doc |
| `LookSensor.cs:49` | `LookSensor` | campo | `WeaponShootDistMaxSqr` | public | N04a §doc |
| `LookSensor.cs:52` | `LookSensor` | campo | `PreferedFireDist` | public | N04a §doc |
| `LookSensor.cs:55` | `LookSensor` | campo | `NextUpdateVisibleDist` | public | N04a §doc |
| `LookSensor.cs:58` | `LookSensor` | campo | `IsBossOrFollower` | public | N04a §doc |
| `LookSensor.cs:61` | `LookSensor` | campo | `TaskMaxWaitPeriod` | public | N04a §doc |
| `LookSensor.cs:64` | `LookSensor` | campo | `CacheToLookEnemyInfos` | public | N04a §doc |
| `LookSensor.cs:67` | `LookSensor` | campo | `TimeAddTask` | public | N04a §doc |
| `LookSensor.cs:70` | `LookSensor` | campo | `CanLookThroughGrassBySettings` | public | N04a §doc |
| `LookSensor.cs:73` | `LookSensor` | campo | `CheckEnemiesLookAllData` | public | N04a §doc |
| `LookSensor.cs:76` | `LookSensor` | campo | `LookingThroughGrassTemporary` | public | N04a §doc |
| `LookSensor.cs:79` | `LookSensor` | campo | `EndLookingThroughGrassTemporary` | public | N04a §doc |
| `LookSensor.cs:82` | `LookSensor` | campo | `TaskManager` | public | N04a §doc |
| `LookSensor.cs:84` | `LookSensor` | campo | `ShootFromEyes` | public | N04a §doc |
| `LookSensor.cs:87` | `LookSensor` | campo | `IsFullSectorView_1` | public | N04a §doc |
| `LookSensor.cs:90` | `LookSensor` | campo | `LookObstaclesBuffer` | public | N04a §doc |
| `LookSensor.cs:92` | `LookSensor` | propriedade | `ShootStartPos` | public | N04a §doc |
| `LookSensor.cs:95` | `LookSensor` | propriedade | `Mask` | public | N04a §doc |
| `LookSensor.cs:110` | `LookSensor` | propriedade | `MaxShootDist` | public | N04a §doc |
| `LookSensor.cs:113` | `LookSensor` | propriedade | `VisibleDist` | public | N04a §doc |
| `LookSensor.cs:116` | `LookSensor` | propriedade | `ClearVisibleDist` | public | N04a §doc |
| `LookSensor.cs:119` | `LookSensor` | propriedade | `HourServer` | public | N04a §doc |
| `LookSensor.cs:122` | `LookSensor` | propriedade | `CurLookThroughGrass` | public | N04a §doc |
| `LookSensor.cs:124` | `LookSensor` | propriedade | `IsFullSectorView` | public | N04a §doc |
| `LookSensor.cs:126` | `LookSensor` | construtor | `LookSensor` |  | N04a §doc |
| `LookSensor.cs:157` | `LookSensor` | método | `UpdateZoneValue` | public | N04a §doc |
| `LookSensor.cs:162` | `LookSensor` | método | `Activate` | public | N04a §doc |
| `LookSensor.cs:170` | `LookSensor` | método | `Init` | public | N04a §doc |
| `LookSensor.cs:210` | `LookSensor` | método | `UpdateGroupsValue` | public | N04a §doc |
| `LookSensor.cs:215` | `LookSensor` | método | `ManualUpdate` | public | N04a §doc |
| `LookSensor.cs:224` | `LookSensor` | método | `CheckLookSimple` | public | N04a §doc |
| `LookSensor.cs:233` | `LookSensor` | método | `EnoughDistToShoot` | public | N04a §doc |
| `LookSensor.cs:245` | `LookSensor` | método | `DrawGizmosSelected` | public | N04a §doc |
| `LookSensor.cs:254` | `LookSensor` | método | `method_0` | public | N04a §doc |
| `LookSensor.cs:264` | `LookSensor` | método | `method_1` | public | N04a §doc |
| `LookSensor.cs:277` | `LookSensor` | método | `method_2` | public | N04a §doc |
| `LookSensor.cs:303` | `LookSensor` | método | `AIPeriodicUpdate` | public | N04a §doc |
| `LookSensor.cs:314` | `LookSensor` | método | `method_3` | public | N04a §doc |
| `LookSensor.cs:347` | `LookSensor` | método | `CheckAllEnemies` | public | N04a §doc |
| `LookSensor.cs:379` | `LookSensor` | método | `IsPointInVisibleSector` | public | N04a §doc |
| `LookSensor.cs:389` | `LookSensor` | método | `Dispose` | public | N04a §doc |
| `LookSensor.cs:396` | `LookSensor` | método | `method_4` | public | N04a §doc |
| `LookSensor.cs:409` | `LookSensor` | método | `method_5` | public | N04a §doc |
| `LookSensor.cs:422` | `LookSensor` | método | `WeatherVisibilityK` | public | N04a §doc |
| `LookSensor.cs:431` | `LookSensor` | método | `HardToSeeFor` | public | N04a §doc |
| `BotHeadData.cs:22` | `BotHeadData` | campo | `RotationSpeed` | public | N04a §doc |
| `BotHeadData.cs:25` | `BotHeadData` | campo | `TargetHorizontalRotation` | public | N04a §doc |
| `BotHeadData.cs:28` | `BotHeadData` | campo | `DirType` | public | N04a §doc |
| `BotHeadData.cs:31` | `BotHeadData` | campo | `NextHeadChange` | public | N04a §doc |
| `BotHeadData.cs:34` | `BotHeadData` | campo | `UpdatePointTimer` | public | N04a §doc |
| `BotHeadData.cs:37` | `BotHeadData` | propriedade | `EHeadState_0` | public | N04a §doc |
| `BotHeadData.cs:39` | `BotHeadData` | propriedade | `BotGlobalPatrolSettings_0` | public | N04a §doc |
| `BotHeadData.cs:41` | `BotHeadData` | propriedade | `Single_0` | public | N04a §doc |
| `BotHeadData.cs:43` | `BotHeadData` | construtor | `BotHeadData` |  | N04a §doc |
| `BotHeadData.cs:49` | `BotHeadData` | método | `ManualUpdate` | public | N04a §doc |
| `BotHeadData.cs:55` | `BotHeadData` | método | `method_0` | public | N04a §doc |
| `BotHeadData.cs:61` | `BotHeadData` | método | `method_1` | public | N04a §doc |
| `BotHeadData.cs:77` | `BotHeadData` | método | `method_2` | public | N04a §doc |
| `BotHeadData.cs:96` | `BotHeadData` | método | `method_3` | public | N04a §doc |
| `BotHeadData.cs:107` | `BotHeadData` | método | `method_4` | public | N04a §doc |
| `BotHeadData.cs:123` | `BotHeadData` | método | `method_5` | public | N04a §doc |
| `BotHeadData.cs:128` | `BotHeadData` | método | `method_6` | public | N04a §doc |
| `BotHeadData.cs:142` | `BotHeadData` | método | `method_7` | public | N04a §doc |
| `BotHeadData.cs:149` | `BotHeadData` | método | `method_8` | public | N04a §doc |
| `BotNightVisionData.cs:17` | `Class243` | campo | `completion` | public | N04a §doc |
| `BotNightVisionData.cs:19` | `Class243` | método | `method_0` | public | N04a §doc |
| `BotNightVisionData.cs:26` | `BotNightVisionData` | campo | `CHECK_PERIOD_SEC` | public const | N04a §doc |
| `BotNightVisionData.cs:28` | `BotNightVisionData` | campo | `NightVisionItem` | public | N04a §doc |
| `BotNightVisionData.cs:30` | `BotNightVisionData` | campo | `TradableItem` | public | N04a §doc |
| `BotNightVisionData.cs:33` | `BotNightVisionData` | campo | `NightVisionAtPocket` | public | N04a §doc |
| `BotNightVisionData.cs:36` | `BotNightVisionData` | campo | `NextTimeCheck` | public | N04a §doc |
| `BotNightVisionData.cs:39` | `BotNightVisionData` | campo | `SlotHeadwear` | public | N04a §doc |
| `BotNightVisionData.cs:42` | `BotNightVisionData` | campo | `StopTryingMove` | public | N04a §doc |
| `BotNightVisionData.cs:45` | `BotNightVisionData` | propriedade | `HaveNightVision` | public | N04a §doc |
| `BotNightVisionData.cs:48` | `BotNightVisionData` | propriedade | `UsingNow` | public | N04a §doc |
| `BotNightVisionData.cs:50` | `BotNightVisionData` | construtor | `BotNightVisionData` |  | N04a §doc |
| `BotNightVisionData.cs:55` | `BotNightVisionData` | método | `Activate` | public async | N04a §doc |
| `BotNightVisionData.cs:87` | `BotNightVisionData` | método | `UpdateVision` | public | N04a §doc |
| `BotNightVisionData.cs:96` | `BotNightVisionData` | método | `ManualUpdate` | public | N04a §doc |
| `BotNightVisionData.cs:106` | `BotNightVisionData` | método | `method_0` | public | N04a §doc |
| `BotNightVisionData.cs:130` | `BotNightVisionData` | método | `method_1` | public | N04a §doc |
| `BotNightVisionData.cs:145` | `BotNightVisionData` | método | `method_2` | public async | N04a §doc |
| `BotNightVisionData.cs:170` | `BotNightVisionData` | método | `method_3` | public | N04a §doc |
| `BotNightVisionData.cs:180` | `BotNightVisionData` | método | `method_4` | public | N04a §doc |
| `BotNightVisionData.cs:186` | `BotNightVisionData` | método | `method_5` | public | N04a §doc |
| `BotNightVisionData.cs:195` | `BotNightVisionData` | método | `method_6` | public | N04a §doc |
| `BotNightVisionData.cs:232` | `BotNightVisionData` | método | `method_7` | public | N04a §doc |
| `BotFriendChecker.cs:9` | `BotFriendChecker` | campo | `DIST_TO_AIM` | public const | N04a §doc |
| `BotFriendChecker.cs:12` | `BotFriendChecker` | campo | `DIST_TO_LOOK` | public const | N04a §doc |
| `BotFriendChecker.cs:15` | `BotFriendChecker` | campo | `DIST_TO_EAT` | public const | N04a §doc |
| `BotFriendChecker.cs:18` | `BotFriendChecker` | campo | `DIST_TO_GESTUS` | public const | N04a §doc |
| `BotFriendChecker.cs:21` | `BotFriendChecker` | campo | `DIST_TO_TILT` | public const | N04a §doc |
| `BotFriendChecker.cs:24` | `BotFriendChecker` | campo | `DIST_TO_WATCH_WEAPON` | public const | N04a §doc |
| `BotFriendChecker.cs:27` | `BotFriendChecker` | campo | `DistToBeClose` | public | N04a §doc |
| `BotFriendChecker.cs:30` | `BotFriendChecker` | campo | `BotsConnections` | public | N04a §doc |
| `BotFriendChecker.cs:33` | `BotFriendChecker` | campo | `NextTimeCheck` | public | N04a §doc |
| `BotFriendChecker.cs:36` | `BotFriendChecker` | campo | `ChancesNoEat` | public | N04a §doc |
| `BotFriendChecker.cs:39` | `BotFriendChecker` | campo | `ChancesTotal` | public | N04a §doc |
| `BotFriendChecker.cs:41` | `BotFriendChecker` | construtor | `BotFriendChecker` |  | N04a §doc |
| `BotFriendChecker.cs:49` | `BotFriendChecker` | método | `ManualUpdate` | public | N04a §doc |
| `BotTilt.cs:8` | `BotTilt` | campo | `CoreTilt` | public | N04a §doc |
| `BotTilt.cs:11` | `BotTilt` | campo | `CanITilt` | public | N04a §doc |
| `BotTilt.cs:14` | `BotTilt` | campo | `TiltOff` | public | N04a §doc |
| `BotTilt.cs:17` | `BotTilt` | campo | `CurTilt` | public | N04a §doc |
| `BotTilt.cs:20` | `BotTilt` | campo | `BotTiltType` | public | N04a §doc |
| `BotTilt.cs:22` | `BotTilt` | construtor | `BotTilt` |  | N04a §doc |
| `BotTilt.cs:28` | `BotTilt` | método | `ManualUpdate` | public | N04a §doc |
| `BotTilt.cs:36` | `BotTilt` | método | `Stop` | public | N04a §doc |
| `BotTilt.cs:42` | `BotTilt` | método | `Set` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:13` | `BotDifficultySettingsClass` | campo | `BotDifficulty_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:16` | `BotDifficultySettingsClass` | campo | `WildSpawnType_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:19` | `BotDifficultySettingsClass` | campo | `List_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:22` | `BotDifficultySettingsClass` | campo | `List_1` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:25` | `BotDifficultySettingsClass` | campo | `List_2` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:28` | `BotDifficultySettingsClass` | campo | `List_3` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:31` | `BotDifficultySettingsClass` | campo | `List_4` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:34` | `BotDifficultySettingsClass` | campo | `List_5` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:37` | `BotDifficultySettingsClass` | campo | `List_6` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:40` | `BotDifficultySettingsClass` | campo | `List_7` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:44` | `BotDifficultySettingsClass` | campo | `BotCurvSettings_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:48` | `BotDifficultySettingsClass` | campo | `Gclass615_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:52` | `BotDifficultySettingsClass` | campo | `BotSettingsComponents_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:56` | `BotDifficultySettingsClass` | campo | `ScatteringSettingsClass` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:60` | `BotDifficultySettingsClass` | campo | `Bool_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:127` | `BotDifficultySettingsClass` | construtor | `BotDifficultySettingsClass` |  | N04a §doc |
| `BotDifficultySettingsClass.cs:137` | `BotDifficultySettingsClass` | método | `Copy` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:145` | `BotDifficultySettingsClass` | método | `ApplyPresetLocation` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:163` | `BotDifficultySettingsClass` | método | `ApplyPreset` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:207` | `BotDifficultySettingsClass` | método | `Activate` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:217` | `BotDifficultySettingsClass` | método | `DebugUpdateSettingsExternal` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:223` | `BotDifficultySettingsClass` | método | `SetAttribute` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:246` | `BotDifficultySettingsClass` | método | `GetAttribute` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:251` | `BotDifficultySettingsClass` | método | `DebugChangeParameter` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:265` | `BotDifficultySettingsClass` | método | `UpdateManual` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:269` | `BotDifficultySettingsClass` | método | `method_0` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:274` | `BotDifficultySettingsClass` | método | `IgnoreBackendHostility` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:283` | `BotDifficultySettingsClass` | método | `GetAlwaysFriendlyBotTypes` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:309` | `BotDifficultySettingsClass` | método | `GetFriendlyBotTypes` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:336` | `BotDifficultySettingsClass` | método | `GetFriendNoWarnBotTypes` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:358` | `BotDifficultySettingsClass` | método | `GetWarnBotTypes` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:394` | `BotDifficultySettingsClass` | método | `GetEnemyBotTypes` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:435` | `BotDifficultySettingsClass` | método | `GetPotentialByChanceEnemyBotTypes` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:462` | `BotDifficultySettingsClass` | método | `IsEnemyByChance` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:501` | `BotDifficultySettingsClass` | método | `IsPlayerEnemy` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:578` | `BotDifficultySettingsClass` | método | `IsPlayerWarn` | public | N04a §doc |
| `BotDifficultySettingsClass.cs:643` | `BotDifficultySettingsClass` | método | `IsPlayerAlwaysFriends` | public | N04a §doc |
| `AITaskManager.cs:10` | `GClass607` | campo | `Id` | public | N04a §doc |
| `AITaskManager.cs:12` | `GClass607` | campo | `Task` | public | N04a §doc |
| `AITaskManager.cs:14` | `GClass607` | campo | `Delay` | public | N04a §doc |
| `AITaskManager.cs:16` | `GClass607` | campo | `StartTime` | public | N04a §doc |
| `AITaskManager.cs:18` | `GClass607` | campo | `IsCancelRequested` | public | N04a §doc |
| `AITaskManager.cs:20` | `GClass607` | campo | `Bot` | public | N04a §doc |
| `AITaskManager.cs:22` | `GClass607` | método | `Init` | public | N04a §doc |
| `AITaskManager.cs:31` | `GClass607` | método | `Dispose` | public | N04a §doc |
| `AITaskManager.cs:45` | `Class285` | campo | `Id` | public | N04a §doc |
| `AITaskManager.cs:47` | `Class285` | campo | `Updatable` | public | N04a §doc |
| `AITaskManager.cs:49` | `Class285` | campo | `LastUpdateTime` | public | N04a §doc |
| `AITaskManager.cs:51` | `Class285` | campo | `RemoveRequested` | public | N04a §doc |
| `AITaskManager.cs:54` | `Class284` | campo | `DefaultUpdatePeriod` | public readonly | N04a §doc |
| `AITaskManager.cs:56` | `Class284` | campo | `AverageTaskCount` | public readonly | N04a §doc |
| `AITaskManager.cs:58` | `Class284` | campo | `MaxUpdatePeriod` | public readonly | N04a §doc |
| `AITaskManager.cs:60` | `Class284` | campo | `Datas` | public readonly | N04a §doc |
| `AITaskManager.cs:62` | `Class284` | campo | `DataById` | public readonly | N04a §doc |
| `AITaskManager.cs:65` | `Class284` | campo | `Int_0` | public | N04a §doc |
| `AITaskManager.cs:68` | `Class284` | campo | `Int_1` | public | N04a §doc |
| `AITaskManager.cs:70` | `Class284` | construtor | `Class284` |  | N04a §doc |
| `AITaskManager.cs:79` | `Class284` | método | `AddNewTask` | public | N04a §doc |
| `AITaskManager.cs:94` | `Class284` | método | `RemoveTask` | public | N04a §doc |
| `AITaskManager.cs:99` | `Class284` | método | `UpdateGroup` | public | N04a §doc |
| `AITaskManager.cs:150` | `Class284` | método | `Dispose` | public | N04a §doc |
| `AITaskManager.cs:158` | `AITaskManager` | campo | `SimpleTasks` | public | N04a §doc |
| `AITaskManager.cs:161` | `AITaskManager` | campo | `SimpleTaskById` | public | N04a §doc |
| `AITaskManager.cs:164` | `AITaskManager` | campo | `SimpleTasksIdCounter` | public | N04a §doc |
| `AITaskManager.cs:167` | `AITaskManager` | campo | `RegularTasks` | public | N04a §doc |
| `AITaskManager.cs:173` | `AITaskManager` | campo | `SimpleTaskDataPool` | public | N04a §doc |
| `AITaskManager.cs:175` | `AITaskManager` | construtor | `AITaskManager` |  | N04a §doc |
| `AITaskManager.cs:188` | `AITaskManager` | método | `Update` | public | N04a §doc |
| `AITaskManager.cs:194` | `AITaskManager` | método | `RegisterDelayedTask` | public | N04a §doc |
| `AITaskManager.cs:202` | `AITaskManager` | método | `RegisterDelayedTask` | public | N04a §doc |
| `AITaskManager.cs:210` | `AITaskManager` | método | `CancelDelayedTask` | public | N04a §doc |
| `AITaskManager.cs:218` | `AITaskManager` | método | `RegisterRegularTask` | public | N04a §doc |
| `AITaskManager.cs:224` | `AITaskManager` | método | `UnregisterRegularTask` | public | N04a §doc |
| `AITaskManager.cs:233` | `AITaskManager` | método | `Dispose` | public | N04a §doc |
| `AITaskManager.cs:250` | `AITaskManager` | método | `method_0` | public | N04a §doc |
| `AITaskManager.cs:295` | `AITaskManager` | método | `method_1` | public | N04a §doc |
| `AITaskManager.cs:303` | `AITaskManager` | método | `method_2` | public | N04a §doc |
| `AITaskManager.cs:310` | `AITaskManager` | método | `method_3` | public | N04a §doc |
