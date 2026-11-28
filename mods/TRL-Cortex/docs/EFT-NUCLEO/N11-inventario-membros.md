# Inventário — EFT núcleo — N11 Subsistemas de combate e reações (catálogo)

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **27** · Linhas: **3799**
- Tipos: **33**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `BewareArtillery.cs` | 97 | BewareArtiller| N11 | N11 §doc |
| `BotAmbushData.cs` | 72 | BotAmbushDat| N11 | N11 §doc |
| `BotAssaultBuildingData.cs` | 95 | BotAssaultBuildingDat| N11 | N11 §doc |
| `BotAssaultDangerArea.cs` | 73 | BotAssaultDangerAre| N11 | N11 §doc |
| `BotAttackManager.cs` | 151 | BotAttackManage| N11 | N11 §doc |
| `BotBewareBTR.cs` | 80 | BotBewareBT| N11 | N11 §doc |
| `BotBewarePlantedMine.cs` | 201 | BotBewarePlantedMin| N11 | N11 §doc |
| `BotBtrData.cs` | 70 | BotBtrDat| N11 | N11 §doc |
| `BotCalcGoal.cs` | 257 | BotCalcGoal, Class24| N11 | N11 §doc |
| `BotCallForHelp.cs` | 185 | BotCallForHel| N11 | N11 §doc |
| `BotCalledData.cs` | 207 | BotCalledDat| N11 | N11 §doc |
| `BotFlashGrenade.cs` | 179 | BotFlashGrenad| N11 | N11 §doc |
| `BotFriendlyTilt.cs` | 189 | BotFriendlyTilt, Class26| N11 | N11 §doc |
| `BotMinesData.cs` | 390 | BotMinesData, Class186, Class187, Class18| N11 | N11 §doc |
| `BotMinesRealtimePlaceFinder.cs` | 73 | BotMinesRealtimePlaceFinde| N11 | N11 §doc |
| `BotSecondWeaponData.cs` | 161 | BotSecondWeaponDat| N11 | N11 §doc |
| `BotShootFromPlace.cs` | 35 | BotShootFromPlac| N11 | N11 §doc |
| `BotSmokeGrenade.cs` | 143 | BotSmokeGrenad| N11 | N11 §doc |
| `BotSuppressGrenade.cs` | 76 | BotSuppressGrenad| N11 | N11 §doc |
| `BotSuppressStationary.cs` | 98 | BotSuppressStationar| N11 | N11 §doc |
| `BotTurnAwayLight.cs` | 110 | BotTurnAwayLight, Class24| N11 | N11 §doc |
| `BotNeutralsCheskData.cs` | 84 | BotNeutralsCheskDat| N11 | N11 §doc |
| `LookData.cs` | 248 | LookDat| N11 | N11 §doc |
| `DecisionQueue.cs` | 41 | DecisionQueu| N11 | N11 §doc |
| `BotVoxelesPersonalData.cs` | 132 | BotVoxelesPersonalDat| N11 | N11 §doc |
| `BotNavMeshCutterController.cs` | 30 | BotNavMeshCutterControlle| N11 | N11 §doc |
| `BotReceiver.cs` | 322 | BotReceive| N11 | N11 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `BewareArtillery.cs:6` | class | `BewareArtillery` | public | GClass429 | N11 §doc |
| `BotAmbushData.cs:5` | class | `BotAmbushData` | public | GClass429 | N11 §doc |
| `BotAssaultBuildingData.cs:5` | class | `BotAssaultBuildingData` | public | GClass429(owner) | N11 §doc |
| `BotAssaultDangerArea.cs:5` | class | `BotAssaultDangerArea` | public | GClass429 | N11 §doc |
| `BotAttackManager.cs:6` | class | `BotAttackManager` | public |  | N11 §doc |
| `BotBewareBTR.cs:6` | class | `BotBewareBTR` | public | GClass429 | N11 §doc |
| `BotBewarePlantedMine.cs:8` | class | `BotBewarePlantedMine` | public | GClass429 | N11 §doc |
| `BotBtrData.cs:5` | class | `BotBtrData` | public | GClass429 | N11 §doc |
| `BotCalcGoal.cs:8` | class | `BotCalcGoal` | public | GClass429 | N11 §doc |
| `BotCalcGoal.cs:11` | class | `Class240` | public |  | N11 §doc |
| `BotCallForHelp.cs:5` | class | `BotCallForHelp` | public | GClass429 | N11 §doc |
| `BotCalledData.cs:5` | class | `BotCalledData` | public | GClass429 | N11 §doc |
| `BotFlashGrenade.cs:5` | class | `BotFlashGrenade` | public | GClass429 | N11 §doc |
| `BotFriendlyTilt.cs:7` | class | `BotFriendlyTilt` | public | GClass429(owner) | N11 §doc |
| `BotFriendlyTilt.cs:9` | class | `Class261` | public |  | N11 §doc |
| `BotMinesData.cs:11` | class | `BotMinesData` | public | GClass429 | N11 §doc |
| `BotMinesData.cs:15` | class | `Class186` | public |  | N11 §doc |
| `BotMinesData.cs:27` | class | `Class187` | public |  | N11 §doc |
| `BotMinesData.cs:44` | class | `Class188` | public |  | N11 §doc |
| `BotMinesRealtimePlaceFinder.cs:8` | class | `BotMinesRealtimePlaceFinder` | public | GClass429 | N11 §doc |
| `BotSecondWeaponData.cs:7` | class | `BotSecondWeaponData` | public | GClass429 | N11 §doc |
| `BotShootFromPlace.cs:5` | class | `BotShootFromPlace` | public | GClass429 | N11 §doc |
| `BotSmokeGrenade.cs:6` | class | `BotSmokeGrenade` | public | GClass429 | N11 §doc |
| `BotSuppressGrenade.cs:7` | class | `BotSuppressGrenade` | public | GClass519 | N11 §doc |
| `BotSuppressStationary.cs:6` | class | `BotSuppressStationary` | public | GClass429 | N11 §doc |
| `BotTurnAwayLight.cs:7` | class | `BotTurnAwayLight` | public | GClass429 | N11 §doc |
| `BotTurnAwayLight.cs:10` | class | `Class244` | public |  | N11 §doc |
| `BotNeutralsCheskData.cs:6` | class | `BotNeutralsCheskData` | public | GClass429 | N11 §doc |
| `LookData.cs:5` | class | `LookData` | public | GClass429 | N11 §doc |
| `DecisionQueue.cs:5` | class | `DecisionQueue` | public | GClass429 | N11 §doc |
| `BotVoxelesPersonalData.cs:7` | class | `BotVoxelesPersonalData` | public | GClass429 | N11 §doc |
| `BotNavMeshCutterController.cs:4` | class | `BotNavMeshCutterController` | public | GClass429 | N11 §doc |
| `BotReceiver.cs:6` | class | `BotReceiver` | public | GClass429 | N11 §doc |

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
| `BewareArtillery.cs:12` | `BewareArtillery` | campo | `LastSafeResult` | public | N11 §doc |
| `BewareArtillery.cs:15` | `BewareArtillery` | campo | `CoverSaveAndHasPathLastCheckTime` | public | N11 §doc |
| `BewareArtillery.cs:18` | `BewareArtillery` | campo | `LastFindNewCoverTime` | public | N11 §doc |
| `BewareArtillery.cs:20` | `BewareArtillery` | construtor | `BewareArtillery` |  | N11 §doc |
| `BewareArtillery.cs:25` | `BewareArtillery` | método | `UpdateByNode` | public | N11 §doc |
| `BewareArtillery.cs:31` | `BewareArtillery` | método | `method_0` | public | N11 §doc |
| `BewareArtillery.cs:77` | `BewareArtillery` | método | `IsCoverSafe` | public | N11 §doc |
| `BotAmbushData.cs:8` | `BotAmbushData` | campo | `MAX_AMBUSH_DANGER_LEVEL` | public const | |
| `BotAmbushData.cs:11` | `BotAmbushData` | campo | `CoverInMiddle` | public | N11 §doc |
| `BotAmbushData.cs:13` | `BotAmbushData` | construtor | `BotAmbushData` |  | N11 §doc |
| `BotAmbushData.cs:18` | `BotAmbushData` | método | `TryGetAmbushPoint` | public | N11 §doc |
| `BotAmbushData.cs:35` | `BotAmbushData` | método | `SetCoverAtMiddle` | public | N11 §doc |
| `BotAmbushData.cs:40` | `BotAmbushData` | método | `GetCoverSearchData` | public | N11 §doc |
| `BotAmbushData.cs:68` | `BotAmbushData` | método | `HaveCover` | public | N11 §doc |
| `BotAssaultBuildingData.cs:8` | `BotAssaultBuildingData` | campo | `IsActive_1` | public | N11 §doc |
| `BotAssaultBuildingData.cs:11` | `BotAssaultBuildingData` | campo | `Timer` | public | N11 §doc |
| `BotAssaultBuildingData.cs:14` | `BotAssaultBuildingData` | campo | `TaskId` | public | N11 §doc |
| `BotAssaultBuildingData.cs:17` | `BotAssaultBuildingData` | campo | `WantAssault` | public | N11 §doc |
| `BotAssaultBuildingData.cs:20` | `BotAssaultBuildingData` | campo | `ATTACK_PERIOD` | public const | |
| `BotAssaultBuildingData.cs:23` | `BotAssaultBuildingData` | campo | `SDIST_TO_START_ATTACK` | public const | |
| `BotAssaultBuildingData.cs:25` | `BotAssaultBuildingData` | propriedade | `IsActive` | public | N11 §doc |
| `BotAssaultBuildingData.cs:27` | `BotAssaultBuildingData` | método | `StartFor` | public | N11 §doc |
| `BotAssaultBuildingData.cs:37` | `BotAssaultBuildingData` | método | `PeriodCheckStart` | public | N11 §doc |
| `BotAssaultBuildingData.cs:73` | `BotAssaultBuildingData` | método | `method_0` | public | N11 §doc |
| `BotAssaultBuildingData.cs:81` | `BotAssaultBuildingData` | método | `Stop` | public | N11 §doc |
| `BotAssaultBuildingData.cs:87` | `BotAssaultBuildingData` | método | `method_1` | public | N11 §doc |
| `BotAssaultBuildingData.cs:92` | `BotAssaultBuildingData` | método | `Dispose` | public | N11 §doc |
| `BotAssaultDangerArea.cs:8` | `BotAssaultDangerArea` | campo | `DIST_TO_COME_CLOSE` | public const | |
| `BotAssaultDangerArea.cs:11` | `BotAssaultDangerArea` | campo | `PointToBeClose` | public | N11 §doc |
| `BotAssaultDangerArea.cs:14` | `BotAssaultDangerArea` | campo | `LastEndHoldPos` | public | N11 §doc |
| `BotAssaultDangerArea.cs:17` | `BotAssaultDangerArea` | campo | `LastCHeckHoldPoint` | public | N11 §doc |
| `BotAssaultDangerArea.cs:20` | `BotAssaultDangerArea` | propriedade | `AssaultGroup` | public | N11 §doc |
| `BotAssaultDangerArea.cs:22` | `BotAssaultDangerArea` | propriedade | `HaveTarget` | public | N11 §doc |
| `BotAssaultDangerArea.cs:24` | `BotAssaultDangerArea` | propriedade | `ShallAssault` | public | N11 §doc |
| `BotAssaultDangerArea.cs:26` | `BotAssaultDangerArea` | construtor | `BotAssaultDangerArea` |  | N11 §doc |
| `BotAssaultDangerArea.cs:31` | `BotAssaultDangerArea` | método | `AreaCompleted` | public | N11 §doc |
| `BotAssaultDangerArea.cs:36` | `BotAssaultDangerArea` | método | `FindCover` | public | N11 §doc |
| `BotAssaultDangerArea.cs:44` | `BotAssaultDangerArea` | método | `Activate` | public | N11 §doc |
| `BotAssaultDangerArea.cs:49` | `BotAssaultDangerArea` | método | `SetActivaArea` | public | N11 §doc |
| `BotAssaultDangerArea.cs:54` | `BotAssaultDangerArea` | método | `ShallEndHoldPosition` | public | N11 §doc |
| `BotAssaultDangerArea.cs:64` | `BotAssaultDangerArea` | método | `GetCloseCover` | public | N11 §doc |
| `BotAttackManager.cs:9` | `BotAttackManager` | campo | `UPDATE_TIME` | public const | |
| `BotAttackManager.cs:12` | `BotAttackManager` | campo | `Owner` | public | N11 §doc |
| `BotAttackManager.cs:15` | `BotAttackManager` | campo | `UpdatePointTimer` | public | N11 §doc |
| `BotAttackManager.cs:18` | `BotAttackManager` | propriedade | `LastFailSearch` | public | N11 §doc |
| `BotAttackManager.cs:20` | `BotAttackManager` | construtor | `BotAttackManager` |  | N11 §doc |
| `BotAttackManager.cs:25` | `BotAttackManager` | método | `TryPointGetting` | public | N11 §doc |
| `BotAttackManager.cs:31` | `BotAttackManager` | método | `TryPointGetting` | public | N11 §doc |
| `BotAttackManager.cs:36` | `BotAttackManager` | método | `TryPointGetting` | public | N11 §doc |
| `BotAttackManager.cs:42` | `BotAttackManager` | método | `TryPointGetting` | public | N11 §doc |
| `BotAttackManager.cs:59` | `BotAttackManager` | método | `TryPointGetting` | public | N11 §doc |
| `BotAttackManager.cs:77` | `BotAttackManager` | método | `PointAndPathDetecting` | public | N11 §doc |
| `BotAttackManager.cs:82` | `BotAttackManager` | método | `UpdateNextTick` | public | N11 §doc |
| `BotAttackManager.cs:88` | `BotAttackManager` | método | `PointToGo` | public | N11 §doc |
| `BotAttackManager.cs:138` | `BotAttackManager` | método | `CheckDestinations` | public | N11 §doc |
| `BotBewareBTR.cs:8` | `BotBewareBTR` | campo | `OnBewareGrenade` | public | N11 §doc |
| `BotBewareBTR.cs:11` | `BotBewareBTR` | campo | `EndPeriodOfIgnore` | public | N11 §doc |
| `BotBewareBTR.cs:14` | `BotBewareBTR` | campo | `NextPossibleRunTime` | public | N11 §doc |
| `BotBewareBTR.cs:17` | `BotBewareBTR` | campo | `DELTA_CALC_TIME` | public | N11 §doc |
| `BotBewareBTR.cs:20` | `BotBewareBTR` | campo | `DeltaGoCheck` | public | N11 §doc |
| `BotBewareBTR.cs:34` | `BotBewareBTR` | construtor | `BotBewareBTR` |  | N11 §doc |
| `BotBewareBTR.cs:39` | `BotBewareBTR` | método | `ShallRunAway` | public | N11 §doc |
| `BotBewareBTR.cs:52` | `BotBewareBTR` | método | `UpdateByNode` | public | N11 §doc |
| `BotBewareBTR.cs:58` | `BotBewareBTR` | método | `method_0` | public | N11 §doc |
| `BotBewareBTR.cs:76` | `BotBewareBTR` | método | `method_1` | public | N11 §doc |
| `BotBewarePlantedMine.cs:11` | `BotBewarePlantedMine` | campo | `NextCheck` | public | N11 §doc |
| `BotBewarePlantedMine.cs:14` | `BotBewarePlantedMine` | campo | `Deactivating` | public | N11 §doc |
| `BotBewarePlantedMine.cs:17` | `BotBewarePlantedMine` | campo | `NextChance` | public | N11 §doc |
| `BotBewarePlantedMine.cs:20` | `BotBewarePlantedMine` | campo | `IsAtProcessDeactivating` | public | N11 §doc |
| `BotBewarePlantedMine.cs:23` | `BotBewarePlantedMine` | campo | `DeativateFinish` | public | N11 §doc |
| `BotBewarePlantedMine.cs:26` | `BotBewarePlantedMine` | campo | `DistCheck` | public | N11 §doc |
| `BotBewarePlantedMine.cs:29` | `BotBewarePlantedMine` | campo | `LastDistCheck` | public | N11 §doc |
| `BotBewarePlantedMine.cs:32` | `BotBewarePlantedMine` | campo | `POSSIBLE_TIME_ENEMY_TO_DEAC` | public | N11 §doc |
| `BotBewarePlantedMine.cs:35` | `BotBewarePlantedMine` | campo | `SDITS_TO_WORK_WITH` | public const | |
| `BotBewarePlantedMine.cs:37` | `BotBewarePlantedMine` | propriedade | `DeactivatingPlace` | public | N11 §doc |
| `BotBewarePlantedMine.cs:39` | `BotBewarePlantedMine` | construtor | `BotBewarePlantedMine` |  | N11 §doc |
| `BotBewarePlantedMine.cs:44` | `BotBewarePlantedMine` | método | `Activate` | public | N11 §doc |
| `BotBewarePlantedMine.cs:49` | `BotBewarePlantedMine` | método | `SetMineToDeactivate` | public | N11 §doc |
| `BotBewarePlantedMine.cs:67` | `BotBewarePlantedMine` | método | `method_0` | public | N11 §doc |
| `BotBewarePlantedMine.cs:72` | `BotBewarePlantedMine` | método | `method_1` | public | N11 §doc |
| `BotBewarePlantedMine.cs:77` | `BotBewarePlantedMine` | método | `Dispose` | public | N11 §doc |
| `BotBewarePlantedMine.cs:87` | `BotBewarePlantedMine` | método | `Update` | public | N11 §doc |
| `BotBewarePlantedMine.cs:151` | `BotBewarePlantedMine` | método | `CanDeactivate` | public | N11 §doc |
| `BotBewarePlantedMine.cs:180` | `BotBewarePlantedMine` | método | `DoDeactivateCurrent` | public | N11 §doc |
| `BotBtrData.cs:7` | `BotBtrData` | propriedade | `Single_0` | public | N11 §doc |
| `BotBtrData.cs:9` | `BotBtrData` | propriedade | `Single_1` | public | N11 §doc |
| `BotBtrData.cs:11` | `BotBtrData` | propriedade | `TurretMachineGunShootPoint` | public | N11 §doc |
| `BotBtrData.cs:13` | `BotBtrData` | construtor | `BotBtrData` |  | N11 §doc |
| `BotBtrData.cs:22` | `BotBtrData` | método | `SyncBotRotation` | public | N11 §doc |
| `BotBtrData.cs:61` | `BotBtrData` | método | `CanShoot` | public | N11 §doc |
| `BotCalcGoal.cs:13` | `Class240` | campo | `bot` | public | N11 §doc |
| `BotCalcGoal.cs:15` | `Class240` | método | `method_0` | public | N11 §doc |
| `BotCalcGoal.cs:24` | `Class240` | método | `method_1` | public | N11 §doc |
| `BotCalcGoal.cs:33` | `Class240` | método | `method_2` | public | N11 §doc |
| `BotCalcGoal.cs:44` | `BotCalcGoal` | campo | `NextCheckGoalIfHaveEnemy` | public | N11 §doc |
| `BotCalcGoal.cs:46` | `BotCalcGoal` | propriedade | `PlacesForCheck` | public | N11 §doc |
| `BotCalcGoal.cs:48` | `BotCalcGoal` | construtor | `BotCalcGoal` |  | N11 §doc |
| `BotCalcGoal.cs:53` | `BotCalcGoal` | método | `CalcGoalForBot` | public | N11 §doc |
| `BotCalcGoal.cs:78` | `BotCalcGoal` | método | `method_0` | public | N11 §doc |
| `BotCalcGoal.cs:107` | `BotCalcGoal` | método | `method_1` | public | N11 §doc |
| `BotCalcGoal.cs:163` | `BotCalcGoal` | método | `method_2` | public | N11 §doc |
| `BotCalcGoal.cs:168` | `BotCalcGoal` | método | `method_3` | public | N11 §doc |
| `BotCalcGoal.cs:181` | `BotCalcGoal` | método | `method_4` | public | N11 §doc |
| `BotCalcGoal.cs:210` | `BotCalcGoal` | método | `method_5` | public | N11 §doc |
| `BotCalcGoal.cs:226` | `BotCalcGoal` | método | `method_6` | public | N11 §doc |
| `BotCalcGoal.cs:248` | `BotCalcGoal` | método | `method_7` | public | N11 §doc |
| `BotCallForHelp.cs:8` | `BotCallForHelp` | campo | `COMPUTE_PATH_LENGTH_PERIOD` | public const | |
| `BotCallForHelp.cs:11` | `BotCallForHelp` | campo | `SAVAGE_CALL_PERIOD` | public const | |
| `BotCallForHelp.cs:14` | `BotCallForHelp` | campo | `OriginalPanicType` | public | N11 §doc |
| `BotCallForHelp.cs:17` | `BotCallForHelp` | campo | `PathToEnemyLength` | public | N11 §doc |
| `BotCallForHelp.cs:20` | `BotCallForHelp` | campo | `PrevComputePathLengthTime` | public | N11 §doc |
| `BotCallForHelp.cs:23` | `BotCallForHelp` | campo | `LastSavageCallTime` | public | N11 §doc |
| `BotCallForHelp.cs:26` | `BotCallForHelp` | campo | `SavagesCalled` | public | N11 §doc |
| `BotCallForHelp.cs:29` | `BotCallForHelp` | campo | `PrevTarget` | public | N11 §doc |
| `BotCallForHelp.cs:31` | `BotCallForHelp` | propriedade | `BotGlobalsBossSettings_0` | public | N11 §doc |
| `BotCallForHelp.cs:33` | `BotCallForHelp` | construtor | `BotCallForHelp` |  | N11 §doc |
| `BotCallForHelp.cs:38` | `BotCallForHelp` | método | `FreeSavages` | public | N11 §doc |
| `BotCallForHelp.cs:55` | `BotCallForHelp` | método | `method_0` | public | N11 §doc |
| `BotCallForHelp.cs:68` | `BotCallForHelp` | método | `WantCallForSavages` | public | N11 §doc |
| `BotCallForHelp.cs:88` | `BotCallForHelp` | método | `CallForSavages` | public | N11 §doc |
| `BotCallForHelp.cs:106` | `BotCallForHelp` | método | `method_1` | public | N11 §doc |
| `BotCallForHelp.cs:122` | `BotCallForHelp` | método | `method_2` | public | N11 §doc |
| `BotCallForHelp.cs:159` | `BotCallForHelp` | método | `method_3` | public | N11 §doc |
| `BotCallForHelp.cs:180` | `BotCallForHelp` | método | `method_4` | public | N11 §doc |
| `BotCalledData.cs:8` | `BotCalledData` | campo | `Called` | public | N11 §doc |
| `BotCalledData.cs:11` | `BotCalledData` | campo | `Caller` | public | N11 §doc |
| `BotCalledData.cs:14` | `BotCalledData` | campo | `HelpOnlyWithEnemy` | public | N11 §doc |
| `BotCalledData.cs:17` | `BotCalledData` | propriedade | `Target` | public | N11 §doc |
| `BotCalledData.cs:19` | `BotCalledData` | propriedade | `CallerPosition` | public | N11 §doc |
| `BotCalledData.cs:21` | `BotCalledData` | propriedade | `TargetEnvId` | public | N11 §doc |
| `BotCalledData.cs:65` | `BotCalledData` | método | `ShouldComeNeartarget` | public | N11 §doc |
| `BotCalledData.cs:82` | `BotCalledData` | método | `TryGetPriorityEnemyPosition` | public | N11 §doc |
| `BotCalledData.cs:113` | `BotCalledData` | construtor | `BotCalledData` |  | N11 §doc |
| `BotCalledData.cs:118` | `BotCalledData` | método | `TryCall` | public | N11 §doc |
| `BotCalledData.cs:153` | `BotCalledData` | método | `method_0` | public | N11 §doc |
| `BotCalledData.cs:175` | `BotCalledData` | método | `SetOff` | public | N11 §doc |
| `BotCalledData.cs:190` | `BotCalledData` | método | `method_1` | public | N11 §doc |
| `BotCalledData.cs:198` | `BotCalledData` | método | `method_2` | public | N11 §doc |
| `BotCalledData.cs:203` | `BotCalledData` | método | `Dispose` | public | N11 §doc |
| `BotFlashGrenade.cs:8` | `BotFlashGrenade` | campo | `FlashEndTimne` | public | N11 §doc |
| `BotFlashGrenade.cs:11` | `BotFlashGrenade` | campo | `ShootInFlashEndTime` | public | N11 §doc |
| `BotFlashGrenade.cs:14` | `BotFlashGrenade` | campo | `IsFlashed_1` | public | N11 §doc |
| `BotFlashGrenade.cs:17` | `BotFlashGrenade` | campo | `ShallRun` | public | N11 §doc |
| `BotFlashGrenade.cs:20` | `BotFlashGrenade` | campo | `LastTargetToShoot` | public | N11 §doc |
| `BotFlashGrenade.cs:23` | `BotFlashGrenade` | campo | `LastBlindEffectModif` | public | N11 §doc |
| `BotFlashGrenade.cs:26` | `BotFlashGrenade` | campo | `LastBlindEffectModif2` | public | N11 §doc |
| `BotFlashGrenade.cs:29` | `BotFlashGrenade` | campo | `LastSoundEffectModif` | public | N11 §doc |
| `BotFlashGrenade.cs:64` | `BotFlashGrenade` | construtor | `BotFlashGrenade` |  | N11 §doc |
| `BotFlashGrenade.cs:69` | `BotFlashGrenade` | método | `Activate` | public | N11 §doc |
| `BotFlashGrenade.cs:74` | `BotFlashGrenade` | método | `ShallShoot` | public | N11 §doc |
| `BotFlashGrenade.cs:104` | `BotFlashGrenade` | método | `AddSoundEffect` | public | N11 §doc |
| `BotFlashGrenade.cs:115` | `BotFlashGrenade` | método | `AddBlindEffect` | public | N11 §doc |
| `BotFlashGrenade.cs:149` | `BotFlashGrenade` | método | `method_0` | public | N11 §doc |
| `BotFlashGrenade.cs:163` | `BotFlashGrenade` | método | `method_1` | public | N11 §doc |
| `BotFlashGrenade.cs:167` | `BotFlashGrenade` | método | `method_2` | public | N11 §doc |
| `BotFlashGrenade.cs:171` | `BotFlashGrenade` | método | `method_3` | public | N11 §doc |
| `BotFlashGrenade.cs:176` | `BotFlashGrenade` | método | `Dispose` | public | N11 §doc |
| `BotFriendlyTilt.cs:11` | `Class261` | campo | `Times` | public | N11 §doc |
| `BotFriendlyTilt.cs:13` | `Class261` | campo | `LastTime` | public | N11 §doc |
| `BotFriendlyTilt.cs:17` | `BotFriendlyTilt` | campo | `CHANCE_MUMBLE_TILT` | public const | |
| `BotFriendlyTilt.cs:20` | `BotFriendlyTilt` | campo | `PLAYER_ANSWER_PERIOD_AFTER_MAX` | public const | |
| `BotFriendlyTilt.cs:23` | `BotFriendlyTilt` | campo | `PLAYER_ANSWER_TIMES_MAX` | public const | |
| `BotFriendlyTilt.cs:26` | `BotFriendlyTilt` | campo | `SIDE_TILT_PERIOD` | public const | |
| `BotFriendlyTilt.cs:29` | `BotFriendlyTilt` | campo | `TILT_LENGHT` | public const | |
| `BotFriendlyTilt.cs:32` | `BotFriendlyTilt` | campo | `Times` | public | N11 §doc |
| `BotFriendlyTilt.cs:35` | `BotFriendlyTilt` | campo | `PrevTiltSide` | public | N11 §doc |
| `BotFriendlyTilt.cs:38` | `BotFriendlyTilt` | campo | `TiltIndex` | public | N11 §doc |
| `BotFriendlyTilt.cs:41` | `BotFriendlyTilt` | campo | `Tilting` | public | N11 §doc |
| `BotFriendlyTilt.cs:44` | `BotFriendlyTilt` | campo | `LookTo` | public | N11 §doc |
| `BotFriendlyTilt.cs:47` | `BotFriendlyTilt` | campo | `TimesRequests` | public | N11 §doc |
| `BotFriendlyTilt.cs:49` | `BotFriendlyTilt` | método | `StartTilt` | public | N11 §doc |
| `BotFriendlyTilt.cs:54` | `BotFriendlyTilt` | método | `StartTilt` | public | N11 §doc |
| `BotFriendlyTilt.cs:78` | `BotFriendlyTilt` | método | `Activate` | public | N11 §doc |
| `BotFriendlyTilt.cs:83` | `BotFriendlyTilt` | método | `ManualUpdate` | public | N11 §doc |
| `BotFriendlyTilt.cs:114` | `BotFriendlyTilt` | método | `EndTilt` | public | N11 §doc |
| `BotFriendlyTilt.cs:122` | `BotFriendlyTilt` | método | `HaveActions` | public | N11 §doc |
| `BotFriendlyTilt.cs:127` | `BotFriendlyTilt` | método | `TryAddRequest` | public | N11 §doc |
| `BotFriendlyTilt.cs:144` | `BotFriendlyTilt` | método | `method_0` | public | N11 §doc |
| `BotFriendlyTilt.cs:149` | `BotFriendlyTilt` | método | `method_1` | public | N11 §doc |
| `BotFriendlyTilt.cs:157` | `BotFriendlyTilt` | método | `method_2` | public | N11 §doc |
| `BotFriendlyTilt.cs:169` | `BotFriendlyTilt` | método | `method_3` | public | N11 §doc |
| `BotFriendlyTilt.cs:181` | `BotFriendlyTilt` | método | `Dispose` | public | N11 §doc |
| `BotMinesData.cs:17` | `Class186` | campo | `class186_0` | public static readonly | N11 §doc |
| `BotMinesData.cs:19` | `Class186` | campo | `callback_0` | public static | N11 §doc |
| `BotMinesData.cs:21` | `Class186` | método | `method_0` | public | N11 §doc |
| `BotMinesData.cs:29` | `Class187` | campo | `botMinesData_0` | public | N11 §doc |
| `BotMinesData.cs:31` | `Class187` | campo | `place` | public | N11 §doc |
| `BotMinesData.cs:33` | `Class187` | campo | `aiMinePoint` | public | N11 §doc |
| `BotMinesData.cs:35` | `Class187` | método | `method_0` | public | N11 §doc |
| `BotMinesData.cs:46` | `Class188` | campo | `botMinesData_0` | public | N11 §doc |
| `BotMinesData.cs:48` | `Class188` | campo | `place` | public | N11 §doc |
| `BotMinesData.cs:50` | `Class188` | método | `method_0` | public | N11 §doc |
| `BotMinesData.cs:56` | `BotMinesData` | campo | `MinesRealtimePlaceFinder` | public | N11 §doc |
| `BotMinesData.cs:59` | `BotMinesData` | campo | `PlacesMineSetted` | public | N11 §doc |
| `BotMinesData.cs:62` | `BotMinesData` | campo | `PlacesMineInfo` | public | N11 §doc |
| `BotMinesData.cs:65` | `BotMinesData` | campo | `PlacedMinesInfo` | public | N11 §doc |
| `BotMinesData.cs:68` | `BotMinesData` | campo | `MaxMinesPerCach` | public | N11 §doc |
| `BotMinesData.cs:71` | `BotMinesData` | campo | `DIST_BETWEEN_MINES` | public const | |
| `BotMinesData.cs:74` | `BotMinesData` | campo | `SDIST_BETWEEN_MINES` | public const | |
| `BotMinesData.cs:77` | `BotMinesData` | campo | `DIST_NOT_CLOSE_TO_ENEMY` | public const | |
| `BotMinesData.cs:80` | `BotMinesData` | campo | `SDIST_NOT_CLOSE_TO_ENEMY` | public const | |
| `BotMinesData.cs:82` | `BotMinesData` | campo | `SCLOSE_TO_MINE` | public const | |
| `BotMinesData.cs:85` | `BotMinesData` | campo | `HaveUnplanted_1` | public | N11 §doc |
| `BotMinesData.cs:87` | `BotMinesData` | campo | `_lastPlantTime` | public | N11 §doc |
| `BotMinesData.cs:90` | `BotMinesData` | campo | `StartPlaneTime` | public | N11 §doc |
| `BotMinesData.cs:93` | `BotMinesData` | propriedade | `LastCacheCenter` | public | N11 §doc |
| `BotMinesData.cs:96` | `BotMinesData` | propriedade | `Planting` | public | N11 §doc |
| `BotMinesData.cs:98` | `BotMinesData` | propriedade | `HaveUnplanted` | public | N11 §doc |
| `BotMinesData.cs:101` | `BotMinesData` | propriedade | `LastPlanted` | public | N11 §doc |
| `BotMinesData.cs:104` | `BotMinesData` | propriedade | `CurrentActive` | public | N11 §doc |
| `BotMinesData.cs:106` | `BotMinesData` | propriedade | `LastPlantTime` | public | N11 §doc |
| `BotMinesData.cs:108` | `BotMinesData` | campo | `OnMinesStartCache` | public | N11 §doc |
| `BotMinesData.cs:110` | `BotMinesData` | campo | `OnMinesCacheCompleted` | public | N11 §doc |
| `BotMinesData.cs:112` | `BotMinesData` | construtor | `BotMinesData` |  | N11 §doc |
| `BotMinesData.cs:118` | `BotMinesData` | método | `Activate` | public | N11 §doc |
| `BotMinesData.cs:124` | `BotMinesData` | método | `MinePlantedComplete` | public | N11 §doc |
| `BotMinesData.cs:146` | `BotMinesData` | método | `FindClosestsUnplanted` | public | N11 §doc |
| `BotMinesData.cs:168` | `BotMinesData` | método | `GetClosestsPlanted` | public | N11 §doc |
| `BotMinesData.cs:184` | `BotMinesData` | método | `CacheAllInRadius` | public | N11 §doc |
| `BotMinesData.cs:228` | `BotMinesData` | método | `method_0` | public | N11 §doc |
| `BotMinesData.cs:241` | `BotMinesData` | método | `Dispose` | public | N11 §doc |
| `BotMinesData.cs:245` | `BotMinesData` | método | `HaveAtCache` | public | N11 §doc |
| `BotMinesData.cs:250` | `BotMinesData` | método | `GetClosestsFromCache` | public | N11 §doc |
| `BotMinesData.cs:283` | `BotMinesData` | método | `SetActive` | public | N11 §doc |
| `BotMinesData.cs:288` | `BotMinesData` | método | `ClearCache` | public | N11 §doc |
| `BotMinesData.cs:294` | `BotMinesData` | método | `ManualUpdate` | public | N11 §doc |
| `BotMinesData.cs:307` | `BotMinesData` | método | `IsPlanted` | public | N11 §doc |
| `BotMinesData.cs:312` | `BotMinesData` | método | `StartPlant` | public | N11 §doc |
| `BotMinesData.cs:324` | `BotMinesData` | método | `GetFirstFragGrenade` | public | N11 §doc |
| `BotMinesData.cs:338` | `BotMinesData` | método | `method_1` | public | N11 §doc |
| `BotMinesData.cs:365` | `BotMinesData` | método | `PlantHereNow` | public | N11 §doc |
| `BotMinesData.cs:379` | `BotMinesData` | método | `PlantHereNow` | public | N11 §doc |
| `BotMinesRealtimePlaceFinder.cs:11` | `BotMinesRealtimePlaceFinder` | campo | `NextPossibleFind` | public | N11 §doc |
| `BotMinesRealtimePlaceFinder.cs:14` | `BotMinesRealtimePlaceFinder` | campo | `LastPlaced` | public | N11 §doc |
| `BotMinesRealtimePlaceFinder.cs:17` | `BotMinesRealtimePlaceFinder` | campo | `SDIST_TOO_CLOSE_TO_PREV` | public const | |
| `BotMinesRealtimePlaceFinder.cs:20` | `BotMinesRealtimePlaceFinder` | campo | `SDIST__BY_POINT_ON_WAY` | public const | |
| `BotMinesRealtimePlaceFinder.cs:22` | `BotMinesRealtimePlaceFinder` | construtor | `BotMinesRealtimePlaceFinder` |  | N11 §doc |
| `BotMinesRealtimePlaceFinder.cs:27` | `BotMinesRealtimePlaceFinder` | método | `TryFindAndPlant` | public | N11 §doc |
| `BotSecondWeaponData.cs:10` | `BotSecondWeaponData` | campo | `START_TIME_OFFSET` | public const | |
| `BotSecondWeaponData.cs:13` | `BotSecondWeaponData` | campo | `DELAY_BEFORE_ACTION` | public const | |
| `BotSecondWeaponData.cs:16` | `BotSecondWeaponData` | campo | `DELAY_ACTION_TIME` | public const | |
| `BotSecondWeaponData.cs:19` | `BotSecondWeaponData` | campo | `NextPossibleUseTime` | public | N11 §doc |
| `BotSecondWeaponData.cs:22` | `BotSecondWeaponData` | campo | `ShallStart` | public | N11 §doc |
| `BotSecondWeaponData.cs:25` | `BotSecondWeaponData` | campo | `AmmoActionTime` | public | N11 §doc |
| `BotSecondWeaponData.cs:28` | `BotSecondWeaponData` | campo | `ReturnToMainTime` | public | N11 §doc |
| `BotSecondWeaponData.cs:31` | `BotSecondWeaponData` | campo | `LookTo` | public | N11 §doc |
| `BotSecondWeaponData.cs:34` | `BotSecondWeaponData` | campo | `CanUse` | public | N11 §doc |
| `BotSecondWeaponData.cs:48` | `BotSecondWeaponData` | construtor | `BotSecondWeaponData` |  | N11 §doc |
| `BotSecondWeaponData.cs:54` | `BotSecondWeaponData` | método | `StartDo` | public | N11 §doc |
| `BotSecondWeaponData.cs:67` | `BotSecondWeaponData` | método | `HaveActions` | public | N11 §doc |
| `BotSecondWeaponData.cs:72` | `BotSecondWeaponData` | método | `ManualUpdate` | public | N11 §doc |
| `BotSecondWeaponData.cs:123` | `BotSecondWeaponData` | método | `Activate` | public | N11 §doc |
| `BotSecondWeaponData.cs:128` | `BotSecondWeaponData` | método | `method_0` | public | N11 §doc |
| `BotSecondWeaponData.cs:133` | `BotSecondWeaponData` | método | `Apply` | public | N11 §doc |
| `BotSecondWeaponData.cs:154` | `BotSecondWeaponData` | método | `method_1` | public | N11 §doc |
| `BotShootFromPlace.cs:8` | `BotShootFromPlace` | campo | `NextPosibleCheck` | public | N11 §doc |
| `BotShootFromPlace.cs:11` | `BotShootFromPlace` | propriedade | `CanShootSit` | public | N11 §doc |
| `BotShootFromPlace.cs:14` | `BotShootFromPlace` | propriedade | `CanShootLay` | public | N11 §doc |
| `BotShootFromPlace.cs:16` | `BotShootFromPlace` | construtor | `BotShootFromPlace` |  | N11 §doc |
| `BotShootFromPlace.cs:21` | `BotShootFromPlace` | método | `CheckTarget` | public | N11 §doc |
| `BotSmokeGrenade.cs:9` | `BotSmokeGrenade` | campo | `AffectedSmokes` | public | N11 §doc |
| `BotSmokeGrenade.cs:12` | `BotSmokeGrenade` | campo | `SmokeModif` | public | N11 §doc |
| `BotSmokeGrenade.cs:15` | `BotSmokeGrenade` | campo | `LastPlace` | public | N11 §doc |
| `BotSmokeGrenade.cs:18` | `BotSmokeGrenade` | campo | `WillShootToSmoke` | public | N11 §doc |
| `BotSmokeGrenade.cs:21` | `BotSmokeGrenade` | campo | `NextCheckTime` | public | N11 §doc |
| `BotSmokeGrenade.cs:24` | `BotSmokeGrenade` | campo | `SmokeEndTime` | public | N11 §doc |
| `BotSmokeGrenade.cs:27` | `BotSmokeGrenade` | propriedade | `IsInSmoke` | public | N11 §doc |
| `BotSmokeGrenade.cs:29` | `BotSmokeGrenade` | propriedade | `PlaceToShoot` | public | N11 §doc |
| `BotSmokeGrenade.cs:31` | `BotSmokeGrenade` | construtor | `BotSmokeGrenade` |  | N11 §doc |
| `BotSmokeGrenade.cs:36` | `BotSmokeGrenade` | método | `SmokeEnter` | public | N11 §doc |
| `BotSmokeGrenade.cs:42` | `BotSmokeGrenade` | método | `SmokeExit` | public | N11 §doc |
| `BotSmokeGrenade.cs:48` | `BotSmokeGrenade` | método | `ShallShoot` | public | N11 §doc |
| `BotSmokeGrenade.cs:100` | `BotSmokeGrenade` | método | `AddSmokeGrenadeData` | public | N11 §doc |
| `BotSmokeGrenade.cs:121` | `BotSmokeGrenade` | método | `method_0` | public | N11 §doc |
| `BotSuppressGrenade.cs:9` | `BotSuppressGrenade` | campo | `OnSupressComplete` | public | N11 §doc |
| `BotSuppressGrenade.cs:11` | `BotSuppressGrenade` | construtor | `BotSuppressGrenade` |  | N11 §doc |
| `BotSuppressGrenade.cs:16` | `BotSuppressGrenade` | método | `Init` | public | N11 §doc |
| `BotSuppressGrenade.cs:26` | `BotSuppressGrenade` | método | `Init` | public | N11 §doc |
| `BotSuppressGrenade.cs:43` | `BotSuppressGrenade` | método | `Init` | public | N11 §doc |
| `BotSuppressGrenade.cs:54` | `BotSuppressGrenade` | método | `Activate` | public override | N11 §doc |
| `BotSuppressGrenade.cs:59` | `BotSuppressGrenade` | método | `method_3` | public | N11 §doc |
| `BotSuppressGrenade.cs:72` | `BotSuppressGrenade` | método | `Dispose` | public override | N11 §doc |
| `BotSuppressStationary.cs:9` | `BotSuppressStationary` | campo | `NoSupress` | public | N11 §doc |
| `BotSuppressStationary.cs:12` | `BotSuppressStationary` | campo | `MgSuppress` | public | N11 §doc |
| `BotSuppressStationary.cs:15` | `BotSuppressStationary` | campo | `ArtillerySuppress` | public | N11 §doc |
| `BotSuppressStationary.cs:18` | `BotSuppressStationary` | campo | `EnemyInfo` | public | N11 §doc |
| `BotSuppressStationary.cs:21` | `BotSuppressStationary` | propriedade | `PointToArtSuppress` | public | N11 §doc |
| `BotSuppressStationary.cs:24` | `BotSuppressStationary` | propriedade | `CurUsingLogic` | public | N11 §doc |
| `BotSuppressStationary.cs:27` | `BotSuppressStationary` | propriedade | `LastHitTargetTime` | public | N11 §doc |
| `BotSuppressStationary.cs:29` | `BotSuppressStationary` | construtor | `BotSuppressStationary` |  | N11 §doc |
| `BotSuppressStationary.cs:38` | `BotSuppressStationary` | método | `Activate` | public | N11 §doc |
| `BotSuppressStationary.cs:43` | `BotSuppressStationary` | método | `method_0` | public | N11 §doc |
| `BotSuppressStationary.cs:59` | `BotSuppressStationary` | método | `SetTargetGetter` | public | N11 §doc |
| `BotSuppressStationary.cs:66` | `BotSuppressStationary` | método | `SetTargetGetter` | public | N11 §doc |
| `BotSuppressStationary.cs:73` | `BotSuppressStationary` | método | `method_1` | public | N11 §doc |
| `BotSuppressStationary.cs:81` | `BotSuppressStationary` | método | `Dispose` | public | N11 §doc |
| `BotSuppressStationary.cs:86` | `BotSuppressStationary` | método | `method_2` | public | N11 §doc |
| `BotSuppressStationary.cs:94` | `BotSuppressStationary` | método | `HaveEnemy` | public | N11 §doc |
| `BotTurnAwayLight.cs:12` | `Class244` | campo | `botTurnAwayLight_0` | public | N11 §doc |
| `BotTurnAwayLight.cs:14` | `Class244` | campo | `posToTurnAway` | public | N11 §doc |
| `BotTurnAwayLight.cs:16` | `Class244` | método | `method_0` | public | N11 §doc |
| `BotTurnAwayLight.cs:30` | `BotTurnAwayLight` | campo | `MAX_TURN_AWAY_TIME` | public const | |
| `BotTurnAwayLight.cs:33` | `BotTurnAwayLight` | campo | `IsActive_1` | public | N11 §doc |
| `BotTurnAwayLight.cs:36` | `BotTurnAwayLight` | campo | `StartTime` | public | N11 §doc |
| `BotTurnAwayLight.cs:39` | `BotTurnAwayLight` | campo | `PosToTurnAway` | public | N11 §doc |
| `BotTurnAwayLight.cs:42` | `BotTurnAwayLight` | campo | `Timer` | public | N11 §doc |
| `BotTurnAwayLight.cs:56` | `BotTurnAwayLight` | construtor | `BotTurnAwayLight` |  | N11 §doc |
| `BotTurnAwayLight.cs:61` | `BotTurnAwayLight` | método | `Update` | public | N11 §doc |
| `BotTurnAwayLight.cs:83` | `BotTurnAwayLight` | método | `Activate` | public | N11 §doc |
| `BotNeutralsCheskData.cs:9` | `BotNeutralsCheskData` | campo | `ClosestsVisible_1` | public | N11 §doc |
| `BotNeutralsCheskData.cs:12` | `BotNeutralsCheskData` | campo | `PeriodUpdate` | public | N11 §doc |
| `BotNeutralsCheskData.cs:15` | `BotNeutralsCheskData` | campo | `SettedTime` | public | N11 §doc |
| `BotNeutralsCheskData.cs:18` | `BotNeutralsCheskData` | campo | `PERIOD_CHECK` | public const | |
| `BotNeutralsCheskData.cs:20` | `BotNeutralsCheskData` | propriedade | `ClosestsVisible` | public | N11 §doc |
| `BotNeutralsCheskData.cs:22` | `BotNeutralsCheskData` | construtor | `BotNeutralsCheskData` |  | N11 §doc |
| `BotNeutralsCheskData.cs:27` | `BotNeutralsCheskData` | método | `ManualUpdate` | public | N11 §doc |
| `BotNeutralsCheskData.cs:47` | `BotNeutralsCheskData` | método | `CanSeeNeautral` | public | N11 §doc |
| `BotNeutralsCheskData.cs:53` | `BotNeutralsCheskData` | método | `method_0` | public | N11 §doc |
| `BotNeutralsCheskData.cs:67` | `BotNeutralsCheskData` | método | `method_1` | public | N11 §doc |
| `BotNeutralsCheskData.cs:72` | `BotNeutralsCheskData` | método | `Dispose` | public | N11 §doc |
| `BotNeutralsCheskData.cs:80` | `BotNeutralsCheskData` | método | `IsInPeriod` | public | N11 §doc |
| `LookData.cs:8` | `LookData` | campo | `LastSideSign` | public | N11 §doc |
| `LookData.cs:11` | `LookData` | campo | `NextCheckTimeSetLookAnotherSide` | public | N11 §doc |
| `LookData.cs:14` | `LookData` | campo | `LOOK_TO_ENEMY_TIME` | public | N11 §doc |
| `LookData.cs:17` | `LookData` | campo | `NextCheckTimeSetLookHearing` | public | N11 §doc |
| `LookData.cs:19` | `LookData` | método | `Create` | public static | N11 §doc |
| `LookData.cs:28` | `LookData` | construtor | `LookData` |  | N11 §doc |
| `LookData.cs:34` | `LookData` | método | `ResetUpdateTime` | public | N11 §doc |
| `LookData.cs:42` | `LookData` | método | `IsLookPointExistAndValid` | public virtual | N11 §doc |
| `LookData.cs:47` | `LookData` | método | `SetLookPointByHearing` | public virtual | N11 §doc |
| `LookData.cs:222` | `LookData` | método | `RotateWallBySide` | public | N11 §doc |
| `LookData.cs:235` | `LookData` | método | `UsePlaceForCheck` | public | N11 §doc |
| `DecisionQueue.cs:8` | `DecisionQueue` | campo | `DecisionQueue` | public | N11 §doc |
| `DecisionQueue.cs:10` | `DecisionQueue` | propriedade | `Count` | public | N11 §doc |
| `DecisionQueue.cs:12` | `DecisionQueue` | construtor | `DecisionQueue` |  | N11 §doc |
| `DecisionQueue.cs:17` | `DecisionQueue` | método | `Clear` | public | N11 §doc |
| `DecisionQueue.cs:22` | `DecisionQueue` | método | `Enqueue` | public | N11 §doc |
| `DecisionQueue.cs:27` | `DecisionQueue` | método | `Peek` | public | N11 §doc |
| `DecisionQueue.cs:32` | `DecisionQueue` | método | `Dequeue` | public | N11 §doc |
| `DecisionQueue.cs:37` | `DecisionQueue` | método | `HaveDeferredDecisions` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:10` | `BotVoxelesPersonalData` | campo | `AllPoints` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:13` | `BotVoxelesPersonalData` | campo | `Data` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:15` | `BotVoxelesPersonalData` | propriedade | `MaxX` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:17` | `BotVoxelesPersonalData` | propriedade | `MaxY` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:19` | `BotVoxelesPersonalData` | propriedade | `MaxZ` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:21` | `BotVoxelesPersonalData` | propriedade | `_min` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:24` | `BotVoxelesPersonalData` | propriedade | `CurVoxel` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:26` | `BotVoxelesPersonalData` | campo | `OnVoxelChange` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:28` | `BotVoxelesPersonalData` | construtor | `BotVoxelesPersonalData` |  | N11 §doc |
| `BotVoxelesPersonalData.cs:33` | `BotVoxelesPersonalData` | método | `Points` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:38` | `BotVoxelesPersonalData` | método | `Activate` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:45` | `BotVoxelesPersonalData` | método | `GetLastConnectionId` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:54` | `BotVoxelesPersonalData` | método | `GetVoxelSafe` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:94` | `BotVoxelesPersonalData` | método | `GetVoxelesExtended` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:105` | `BotVoxelesPersonalData` | método | `GetClosestsPointVoxelesExtended` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:116` | `BotVoxelesPersonalData` | método | `SetCurrectVoxel` | public | N11 §doc |
| `BotVoxelesPersonalData.cs:125` | `BotVoxelesPersonalData` | método | `GetVoxelSafeByIndex` | public | N11 §doc |
| `BotNavMeshCutterController.cs:6` | `BotNavMeshCutterController` | construtor | `BotNavMeshCutterController` |  | N11 §doc |
| `BotNavMeshCutterController.cs:11` | `BotNavMeshCutterController` | método | `Activate` | public | N11 §doc |
| `BotNavMeshCutterController.cs:17` | `BotNavMeshCutterController` | método | `method_0` | public | N11 §doc |
| `BotNavMeshCutterController.cs:25` | `BotNavMeshCutterController` | método | `Dispose` | public | N11 §doc |
| `BotReceiver.cs:9` | `BotReceiver` | campo | `BIG_SDIST` | public const | |
| `BotReceiver.cs:12` | `BotReceiver` | campo | `DELAY_FollowMe` | public const | |
| `BotReceiver.cs:15` | `BotReceiver` | campo | `DELAY_GetInCover` | public const | |
| `BotReceiver.cs:18` | `BotReceiver` | campo | `DELAY_NeedHelp` | public const | |
| `BotReceiver.cs:21` | `BotReceiver` | campo | `DELAY_Silence` | public const | |
| `BotReceiver.cs:24` | `BotReceiver` | campo | `DELAY_Spreadout` | public const | |
| `BotReceiver.cs:27` | `BotReceiver` | campo | `DELAY_Stop` | public const | |
| `BotReceiver.cs:30` | `BotReceiver` | campo | `MED_SDIST` | public const | |
| `BotReceiver.cs:33` | `BotReceiver` | campo | `SMALL_SDIST` | public const | |
| `BotReceiver.cs:36` | `BotReceiver` | campo | `STANDART_DELAY` | public const | |
| `BotReceiver.cs:39` | `BotReceiver` | campo | `TALK_DELAY` | public const | |
| `BotReceiver.cs:42` | `BotReceiver` | campo | `NextPossibleUse` | public | N11 §doc |
| `BotReceiver.cs:45` | `BotReceiver` | campo | `ForeverBlock` | public | N11 §doc |
| `BotReceiver.cs:47` | `BotReceiver` | método | `CanReceiveFromPoint` | public static | N11 §doc |
| `BotReceiver.cs:57` | `BotReceiver` | construtor | `BotReceiver` |  | N11 §doc |
| `BotReceiver.cs:62` | `BotReceiver` | método | `Init` | public | N11 §doc |
| `BotReceiver.cs:71` | `BotReceiver` | método | `method_0` | public | N11 §doc |
| `BotReceiver.cs:162` | `BotReceiver` | método | `method_1` | public | N11 §doc |
| `BotReceiver.cs:174` | `BotReceiver` | método | `method_2` | public | N11 §doc |
| `BotReceiver.cs:192` | `BotReceiver` | método | `method_3` | public | N11 §doc |
| `BotReceiver.cs:200` | `BotReceiver` | método | `method_4` | public | N11 §doc |
| `BotReceiver.cs:208` | `BotReceiver` | método | `method_5` | public | N11 §doc |
| `BotReceiver.cs:249` | `BotReceiver` | método | `method_6` | public | N11 §doc |
| `BotReceiver.cs:290` | `BotReceiver` | método | `method_7` | public | N11 §doc |
| `BotReceiver.cs:303` | `BotReceiver` | método | `method_8` | public | N11 §doc |
| `BotReceiver.cs:315` | `BotReceiver` | método | `Dispose` | public | N11 §doc |
