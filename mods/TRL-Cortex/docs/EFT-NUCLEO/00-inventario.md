# Inventário — EFT — núcleo do cérebro (Assembly-CSharp)

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **406** · Linhas: **68644**
- Tipos: **500**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `AICoreActionEndStruct.cs` | 19 | AICoreActionEndStruct | A | |
| `AICoreActionResultStruct-2.cs` | 9 | AICoreActionResultStruct<T, U> | A | |
| `AICoreAgentClass-1.cs` | 152 | AICoreAgentClass<T> | A | |
| `AICoreControllerClass.cs` | 90 | AICoreControllerClass | A | |
| `AICoreLayerClass-1.cs` | 159 | AICoreLayerClass<T> | A | |
| `AICoreStrategyAbstractClass-1.cs` | 245 | AICoreStrategyAbstractClass<T> | A | |
| `BaseBrain.cs` | 119 | BaseBrain | A | |
| `BaseLogicLayerAbstractClass.cs` | 762 | BaseLogicLayerAbstractClass | A | |
| `BaseLogicLayerSimpleAbstractClass.cs` | 675 | BaseLogicLayerSimpleAbstractClass | A | |
| `BotActionNodesClass.cs` | 289 | BotActionNodesClass | A | |
| `BotLogicDecision.cs` | 96 | BotLogicDecision | A | |
| `BotNodeAbstractClass.cs` | 13 | BotNodeAbstractClass | A | |
| `GClass176-1.cs` | 18 | GClass176<T> | A | |
| `GClass177-1.cs` | 14 | GClass177<T> | A | |
| `GClass200-1.cs` | 56 | GClass200<T> | A | |
| `GClass26.cs` | 7 | GClass26 | A | |
| `GClass32.cs` | 308 | GClass32 | A | |
| `GClass429.cs` | 14 | GClass429 | A | |
| `StandartBotBrain.cs` | 267 | StandartBotBrain | A | |
| `EFT/BotOwner.cs` | 1195 | BotOwner | E | |
| `EFT/BotSpawner.cs` | 1046 | BotSpawner, Class1163, Class1164, Class1165, Class1166, Class1167, Class1168, Class1169 | E | |
| `BotZone.cs` | 230 | BotZone, Class267 | E | |
| `BotsClass.cs` | 299 | BotsClass, Class348, Class349 | E | |
| `EFT/BotsController.cs` | 836 | BotsController, Class1152, Class1153 | E | |
| `BotsGroup.cs` | 1297 | BotsGroup, BotCurrentTactic, Class272, Class273, Class274, Class275 | E | |
| `AimingManager.cs` | 44 | AimingManager | F | |
| `ArtilleryDangerPlace.cs` | 186 | ArtilleryDangerPlace, Class277 | F | |
| `BotBoss.cs` | 336 | BotBoss | F | |
| `BotDifficultySettingsClass.cs` | 681 | BotDifficultySettingsClass | F | |
| `BotDogFight.cs` | 175 | BotDogFight | F | |
| `BotDoorOpener.cs` | 866 | BotDoorOpener, Class184 | F | |
| `BotFriendChecker.cs` | 113 | BotFriendChecker | F | |
| `BotGrenadeToPortal.cs` | 141 | BotGrenadeToPortal, Struct10 | F | |
| `BotHeadData.cs` | 191 | BotHeadData, EHeadState, EBotHeadDirection | F | |
| `BotMedecine.cs` | 108 | BotMedecine | F | |
| `BotMemoryClass.cs` | 1155 | BotMemoryClass, Class1095, Class1096 | F | |
| `BotMover.cs` | 1027 | BotMover | F | |
| `BotNearDoorData.cs` | 58 | BotNearDoorData | F | |
| `BotNightVisionData.cs` | 254 | BotNightVisionData, Class243 | F | |
| `BotRequestController.cs` | 276 | BotRequestController | F | |
| `BotStandBy.cs` | 199 | BotStandBy | F | |
| `BotSteering.cs` | 282 | BotSteering | F | |
| `BotSuppressShoot.cs` | 103 | BotSuppressShoot | F | |
| `BotTacticData.cs` | 102 | BotTacticData | F | |
| `BotTalk.cs` | 239 | BotTalk | F | |
| `BotTilt.cs` | 52 | BotTilt | F | |
| `BotUnityEditorRunChecker.cs` | 37 | BotUnityEditorRunChecker | F | |
| `BotWarnData.cs` | 46 | BotWarnData | F | |
| `BotWeaponManager.cs` | 488 | BotWeaponManager | F | |
| `LookSensor.cs` | 435 | LookSensor | F | |
| `RecoilData.cs` | 82 | RecoilData | F | |
| `ShootData.cs` | 344 | ShootData | F | |
| `AITaskManager.cs` | 315 | AITaskManager, GClass607, Class284, Class285 | F2 | |
| `BewareArtillery.cs` | 97 | BewareArtillery | F2 | |
| `BotAmbushData.cs` | 72 | BotAmbushData | F2 | |
| `BotAssaultBuildingData.cs` | 95 | BotAssaultBuildingData | F2 | |
| `BotAssaultDangerArea.cs` | 73 | BotAssaultDangerArea | F2 | |
| `BotAttackManager.cs` | 151 | BotAttackManager | F2 | |
| `BotAvoidDangerPlaces.cs` | 76 | BotAvoidDangerPlaces | F2 | |
| `BotBewareBTR.cs` | 80 | BotBewareBTR | F2 | |
| `BotBewareGrenade.cs` | 328 | BotBewareGrenade, Class160, Class161, Class162 | F2 | |
| `BotBewarePlantedMine.cs` | 201 | BotBewarePlantedMine | F2 | |
| `BotBtrData.cs` | 70 | BotBtrData | F2 | |
| `BotCalcGoal.cs` | 257 | BotCalcGoal, Class240 | F2 | |
| `BotCallForHelp.cs` | 185 | BotCallForHelp | F2 | |
| `BotCalledData.cs` | 207 | BotCalledData | F2 | |
| `BotCoverSearchInfo.cs` | 124 | BotCoverSearchInfo | F2 | |
| `BotCoversData.cs` | 568 | BotCoversData, Class178, Struct9, Class179, Class180, Class181, Class182 | F2 | |
| `BotDangerArea.cs` | 83 | BotDangerArea | F2 | |
| `BotDangerPointsData.cs` | 125 | BotDangerPointsData | F2 | |
| `BotDeadBodyWork.cs` | 572 | BotDeadBodyWork, ELookState, Class183 | F2 | |
| `BotEatDrinkData.cs` | 195 | BotEatDrinkData, Class260 | F2 | |
| `BotEnemiesController.cs` | 251 | BotEnemiesController, Class238 | F2 | |
| `BotEnemyChooser.cs` | 205 | BotEnemyChooser | F2 | |
| `BotEnemyLookData.cs` | 74 | BotEnemyLookData | F2 | |
| `BotExfiltrationData.cs` | 62 | BotExfiltrationData | F2 | |
| `BotExternalItemsController.cs` | 48 | BotExternalItemsController | F2 | |
| `BotFlashGrenade.cs` | 179 | BotFlashGrenade | F2 | |
| `BotFollower.cs` | 262 | BotFollower | F2 | |
| `BotFriendlyTilt.cs` | 189 | BotFriendlyTilt, Class261 | F2 | |
| `BotGameEventsData.cs` | 18 | BotGameEventsData | F2 | |
| `BotGesture.cs` | 152 | BotGesture, Class262 | F2 | |
| `BotGiftData.cs` | 169 | BotGiftData | F2 | |
| `BotGoToPointData.cs` | 103 | BotGoToPointData | F2 | |
| `BotHealAnotherTarget.cs` | 84 | BotHealAnotherTarget | F2 | |
| `BotHealingBySomebody.cs` | 36 | BotHealingBySomebody | F2 | |
| `BotHearingSensor.cs` | 264 | BotHearingSensor, Class286 | F2 | |
| `BotItemDropper.cs` | 111 | BotItemDropper | F2 | |
| `BotItemTaker.cs` | 463 | BotItemTaker, Class264, Class265 | F2 | |
| `BotLay.cs` | 280 | BotLay | F2 | |
| `BotLeaveData.cs` | 176 | BotLeaveData | F2 | |
| `BotLight.cs` | 193 | BotLight | F2 | |
| `BotLootOpener.cs` | 53 | BotLootOpener | F2 | |
| `BotLoyaltyData.cs` | 49 | BotLoyaltyData | F2 | |
| `BotMagazineChecker.cs` | 23 | BotMagazineChecker | F2 | |
| `BotMinesData.cs` | 390 | BotMinesData, Class186, Class187, Class188 | F2 | |
| `BotMinesRealtimePlaceFinder.cs` | 73 | BotMinesRealtimePlaceFinder | F2 | |
| `BotMoveToEnemyData.cs` | 138 | BotMoveToEnemyData | F2 | |
| `BotNavMeshCutterController.cs` | 30 | BotNavMeshCutterController | F2 | |
| `BotNeutralsCheskData.cs` | 84 | BotNeutralsCheskData | F2 | |
| `BotPathFinderClass.cs` | 666 | BotPathFinderClass, Struct15, Struct16 | F2 | |
| `BotPeaceHardAim.cs` | 133 | BotPeaceHardAim | F2 | |
| `BotPeaceLook.cs` | 104 | BotPeaceLook | F2 | |
| `BotPeacefulActions.cs` | 236 | BotPeacefulActions, Class263 | F2 | |
| `BotPersonalStats.cs` | 394 | BotPersonalStats | F2 | |
| `BotPlanDropItem.cs` | 139 | BotPlanDropItem, Class266 | F2 | |
| `BotPlayerFollowData.cs` | 235 | BotPlayerFollowData | F2 | |
| `BotPriorityAxeTarget.cs` | 212 | BotPriorityAxeTarget, Class250 | F2 | |
| `BotRandomPlanItemDropper.cs` | 100 | BotRandomPlanItemDropper | F2 | |
| `BotReceiver.cs` | 322 | BotReceiver | F2 | |
| `BotRun.cs` | 299 | BotRun, Class189 | F2 | |
| `BotSearchData.cs` | 242 | BotSearchData | F2 | |
| `BotSecondWeaponData.cs` | 161 | BotSecondWeaponData | F2 | |
| `BotShootFromPlace.cs` | 35 | BotShootFromPlace | F2 | |
| `BotSmokeGrenade.cs` | 143 | BotSmokeGrenade | F2 | |
| `BotSuppressGrenade.cs` | 76 | BotSuppressGrenade | F2 | |
| `BotSuppressStationary.cs` | 98 | BotSuppressStationary | F2 | |
| `BotTurnAwayLight.cs` | 110 | BotTurnAwayLight, Class244 | F2 | |
| `BotVoxelesPersonalData.cs` | 132 | BotVoxelesPersonalData | F2 | |
| `CoverPointMaster.cs` | 266 | CoverPointMaster, GStruct10, Class110 | F2 | |
| `DeadBodyData.cs` | 76 | DeadBodyData | F2 | |
| `DecisionQueue.cs` | 41 | DecisionQueue | F2 | |
| `EnemyInfo.cs` | 1035 | EnemyInfo | F2 | |
| `LookData.cs` | 248 | LookData | F2 | |
| `BossKnightBrainClass.cs` | 81 | BossKnightBrainClass | B | |
| `BossKojaniyBrainClass.cs` | 79 | BossKojaniyBrainClass | B | |
| `ExUsecBrainClass.cs` | 461 | ExUsecBrainClass, Class233, Class234 | B | |
| `GClass310.cs` | 93 | GClass310 | B | |
| `GClass311.cs` | 94 | GClass311 | B | |
| `GClass312.cs` | 46 | GClass312 | B | |
| `GClass313.cs` | 44 | GClass313 | B | |
| `GClass314.cs` | 56 | GClass314 | B | |
| `GClass315.cs` | 101 | GClass315 | B | |
| `GClass316.cs` | 138 | GClass316, Class231 | B | |
| `GClass317.cs` | 80 | GClass317 | B | |
| `GClass318.cs` | 72 | GClass318 | B | |
| `GClass319.cs` | 61 | GClass319 | B | |
| `GClass320.cs` | 36 | GClass320 | B | |
| `GClass321.cs` | 56 | GClass321 | B | |
| `GClass322.cs` | 83 | GClass322 | B | |
| `GClass324.cs` | 204 | GClass324, Class232 | B | |
| `GClass325.cs` | 39 | GClass325 | B | |
| `GClass329.cs` | 61 | GClass329 | B | |
| `GClass330.cs` | 71 | GClass330 | B | |
| `GClass331.cs` | 79 | GClass331 | B | |
| `GClass332.cs` | 71 | GClass332 | B | |
| `GClass333.cs` | 95 | GClass333 | B | |
| `GClass334.cs` | 66 | GClass334 | B | |
| `GClass335.cs` | 56 | GClass335 | B | |
| `GClass336.cs` | 117 | GClass336 | B | |
| `GClass338.cs` | 59 | GClass338 | B | |
| `GClass339.cs` | 120 | GClass339 | B | |
| `GClass340.cs` | 103 | GClass340 | B | |
| `GClass341.cs` | 202 | GClass341 | B | |
| `GClass342.cs` | 49 | GClass342 | B | |
| `GClass343.cs` | 134 | GClass343, Class235 | B | |
| `GClass344.cs` | 122 | GClass344 | B | |
| `GClass345.cs` | 95 | GClass345 | B | |
| `GClass346.cs` | 46 | GClass346 | B | |
| `GClass347.cs` | 76 | GClass347 | B | |
| `GClass348.cs` | 120 | GClass348 | B | |
| `GClass349.cs` | 106 | GClass349 | B | |
| `GClass350.cs` | 120 | GClass350 | B | |
| `GClass351.cs` | 45 | GClass351 | B | |
| `GClass352.cs` | 71 | GClass352 | B | |
| `GClass353.cs` | 49 | GClass353 | B | |
| `GClass354.cs` | 101 | GClass354 | B | |
| `GClass355.cs` | 128 | GClass355 | B | |
| `GClass357.cs` | 67 | GClass357 | B | |
| `GClass360.cs` | 354 | GClass360, Class237 | B | |
| `GClass361.cs` | 133 | GClass361 | B | |
| `GClass362.cs` | 172 | GClass362, Class236 | B | |
| `GClass363.cs` | 65 | GClass363 | B | |
| `GClass364.cs` | 60 | GClass364 | B | |
| `Class100.cs` | 137 | Class100 | C | |
| `Class101.cs` | 183 | Class101 | C | |
| `Class102.cs` | 101 | Class102 | C | |
| `Class103.cs` | 104 | Class103 | C | |
| `Class105.cs` | 93 | Class105 | C | |
| `Class99.cs` | 119 | Class99 | C | |
| `GClass100.cs` | 66 | GClass100 | C | |
| `GClass101.cs` | 25 | GClass101 | C | |
| `GClass104.cs` | 87 | GClass104 | C | |
| `GClass105.cs` | 101 | GClass105 | C | |
| `GClass106.cs` | 56 | GClass106 | C | |
| `GClass110.cs` | 410 | GClass110 | C | |
| `GClass111.cs` | 176 | GClass111 | C | |
| `GClass112.cs` | 393 | GClass112 | C | |
| `GClass113.cs` | 28 | GClass113 | C | |
| `GClass114.cs` | 151 | GClass114 | C | |
| `GClass115.cs` | 226 | GClass115 | C | |
| `GClass116.cs` | 91 | GClass116 | C | |
| `GClass117.cs` | 612 | GClass117, Class221 | C | |
| `GClass118.cs` | 153 | GClass118 | C | |
| `GClass119.cs` | 47 | GClass119 | C | |
| `GClass121.cs` | 137 | GClass121 | C | |
| `GClass123.cs` | 260 | GClass123, Class223 | C | |
| `GClass124.cs` | 214 | GClass124, Class224 | C | |
| `GClass126.cs` | 133 | GClass126 | C | |
| `GClass127.cs` | 377 | GClass127, Class222 | C | |
| `GClass128.cs` | 200 | GClass128 | C | |
| `GClass129.cs` | 234 | GClass129 | C | |
| `GClass130.cs` | 338 | GClass130 | C | |
| `GClass131.cs` | 201 | GClass131 | C | |
| `GClass132.cs` | 75 | GClass132 | C | |
| `GClass133.cs` | 330 | GClass133 | C | |
| `GClass135.cs` | 331 | GClass135 | C | |
| `GClass136.cs` | 120 | GClass136 | C | |
| `GClass138.cs` | 103 | GClass138 | C | |
| `GClass139.cs` | 240 | GClass139 | C | |
| `GClass140.cs` | 25 | GClass140 | C | |
| `GClass141.cs` | 495 | GClass141 | C | |
| `GClass142.cs` | 534 | GClass142 | C | |
| `GClass143.cs` | 31 | GClass143 | C | |
| `GClass144.cs` | 157 | GClass144 | C | |
| `GClass145.cs` | 495 | GClass145 | C | |
| `GClass147.cs` | 84 | GClass147 | C | |
| `GClass148.cs` | 83 | GClass148 | C | |
| `GClass149.cs` | 93 | GClass149 | C | |
| `GClass151.cs` | 156 | GClass151 | C | |
| `GClass152.cs` | 273 | GClass152 | C | |
| `GClass153.cs` | 556 | GClass153 | C | |
| `GClass154.cs` | 135 | GClass154 | C | |
| `GClass155.cs` | 277 | GClass155 | C | |
| `GClass156.cs` | 459 | GClass156 | C | |
| `GClass159.cs` | 543 | GClass159 | C | |
| `GClass160.cs` | 185 | GClass160 | C | |
| `GClass161.cs` | 919 | GClass161, Class226 | C | |
| `GClass162.cs` | 957 | GClass162, ETagillaBattleLogic, Class227 | C | |
| `GClass163.cs` | 130 | GClass163 | C | |
| `GClass164.cs` | 60 | GClass164 | C | |
| `GClass165.cs` | 60 | GClass165 | C | |
| `GClass166.cs` | 35 | GClass166 | C | |
| `GClass169.cs` | 79 | GClass169 | C | |
| `GClass170.cs` | 278 | GClass170, Class229 | C | |
| `GClass171.cs` | 104 | GClass171 | C | |
| `GClass172.cs` | 216 | GClass172, Class230 | C | |
| `GClass173.cs` | 112 | GClass173 | C | |
| `GClass174.cs` | 34 | GClass174 | C | |
| `GClass39.cs` | 343 | GClass39 | C | |
| `GClass40.cs` | 125 | GClass40 | C | |
| `GClass41.cs` | 199 | GClass41 | C | |
| `GClass42.cs` | 81 | GClass42 | C | |
| `GClass43.cs` | 310 | GClass43 | C | |
| `GClass45.cs` | 115 | GClass45 | C | |
| `GClass46.cs` | 206 | GClass46 | C | |
| `GClass47.cs` | 19 | GClass47 | C | |
| `GClass48.cs` | 621 | GClass48 | C | |
| `GClass49.cs` | 76 | GClass49, Class211 | C | |
| `GClass52.cs` | 145 | GClass52 | C | |
| `GClass53.cs` | 154 | GClass53 | C | |
| `GClass54.cs` | 15 | GClass54 | C | |
| `GClass56.cs` | 173 | GClass56 | C | |
| `GClass57.cs` | 148 | GClass57 | C | |
| `GClass58.cs` | 212 | GClass58 | C | |
| `GClass59.cs` | 51 | GClass59 | C | |
| `GClass60.cs` | 71 | GClass60 | C | |
| `GClass61.cs` | 26 | GClass61 | C | |
| `GClass62.cs` | 704 | GClass62, Class213 | C | |
| `GClass63.cs` | 302 | GClass63 | C | |
| `GClass64.cs` | 34 | GClass64 | C | |
| `GClass66.cs` | 141 | GClass66 | C | |
| `GClass67.cs` | 266 | GClass67 | C | |
| `GClass68.cs` | 39 | GClass68 | C | |
| `GClass69.cs` | 50 | GClass69 | C | |
| `GClass71.cs` | 260 | GClass71 | C | |
| `GClass72.cs` | 87 | GClass72 | C | |
| `GClass73.cs` | 60 | GClass73 | C | |
| `GClass74.cs` | 134 | GClass74, Class214 | C | |
| `GClass75.cs` | 90 | GClass75 | C | |
| `GClass77.cs` | 331 | GClass77 | C | |
| `GClass78.cs` | 236 | GClass78 | C | |
| `GClass79.cs` | 358 | GClass79, Class215 | C | |
| `GClass80.cs` | 1561 | GClass80 | C | |
| `GClass81.cs` | 171 | GClass81 | C | |
| `GClass82.cs` | 164 | GClass82, Class212 | C | |
| `GClass83.cs` | 99 | GClass83 | C | |
| `GClass84.cs` | 266 | GClass84 | C | |
| `GClass85.cs` | 25 | GClass85 | C | |
| `GClass86.cs` | 137 | GClass86 | C | |
| `GClass87.cs` | 511 | GClass87 | C | |
| `GClass88.cs` | 28 | GClass88 | C | |
| `GClass89.cs` | 64 | GClass89 | C | |
| `GClass90.cs` | 137 | GClass90 | C | |
| `GClass91.cs` | 92 | GClass91 | C | |
| `GClass92.cs` | 25 | GClass92 | C | |
| `GClass93.cs` | 134 | GClass93, Class217 | C | |
| `GClass94.cs` | 267 | GClass94, Class218 | C | |
| `GClass96.cs` | 75 | GClass96 | C | |
| `GClass97.cs` | 99 | GClass97, Class219 | C | |
| `GClass98.cs` | 292 | GClass98, EZombieMode | C | |
| `GClass99.cs` | 90 | GClass99 | C | |
| `GClass185.cs` | 18 | GClass185 | D | |
| `GClass188.cs` | 96 | GClass188 | D | |
| `GClass191.cs` | 70 | GClass191 | D | |
| `GClass192.cs` | 132 | GClass192, Class114 | D | |
| `GClass193.cs` | 36 | GClass193 | D | |
| `GClass194.cs` | 15 | GClass194 | D | |
| `GClass195.cs` | 15 | GClass195 | D | |
| `GClass196.cs` | 15 | GClass196 | D | |
| `GClass197.cs` | 37 | GClass197 | D | |
| `GClass198.cs` | 100 | GClass198 | D | |
| `GClass201.cs` | 83 | GClass201 | D | |
| `GClass202.cs` | 16 | GClass202 | D | |
| `GClass203.cs` | 49 | GClass203 | D | |
| `GClass204.cs` | 16 | GClass204 | D | |
| `GClass205.cs` | 181 | GClass205, Class115, Class116 | D | |
| `GClass206.cs` | 37 | GClass206 | D | |
| `GClass207.cs` | 46 | GClass207 | D | |
| `GClass209.cs` | 38 | GClass209 | D | |
| `GClass210.cs` | 16 | GClass210 | D | |
| `GClass212.cs` | 87 | GClass212 | D | |
| `GClass215.cs` | 69 | GClass215 | D | |
| `GClass219.cs` | 21 | GClass219 | D | |
| `GClass223.cs` | 74 | GClass223 | D | |
| `GClass225.cs` | 37 | GClass225 | D | |
| `GClass226.cs` | 38 | GClass226 | D | |
| `GClass227.cs` | 38 | GClass227 | D | |
| `GClass228.cs` | 53 | GClass228 | D | |
| `GClass229.cs` | 12 | GClass229 | D | |
| `GClass230.cs` | 16 | GClass230 | D | |
| `GClass231.cs` | 16 | GClass231 | D | |
| `GClass232.cs` | 16 | GClass232 | D | |
| `GClass234.cs` | 35 | GClass234 | D | |
| `GClass235.cs` | 16 | GClass235 | D | |
| `GClass238.cs` | 50 | GClass238 | D | |
| `GClass239.cs` | 48 | GClass239 | D | |
| `GClass240.cs` | 145 | GClass240 | D | |
| `GClass241.cs` | 68 | GClass241 | D | |
| `GClass242.cs` | 18 | GClass242 | D | |
| `GClass243.cs` | 17 | GClass243 | D | |
| `GClass244.cs` | 64 | GClass244 | D | |
| `GClass245.cs` | 46 | GClass245 | D | |
| `GClass246.cs` | 16 | GClass246 | D | |
| `GClass247.cs` | 77 | GClass247 | D | |
| `GClass248.cs` | 30 | GClass248 | D | |
| `GClass250.cs` | 27 | GClass250 | D | |
| `GClass252.cs` | 45 | GClass252 | D | |
| `GClass253.cs` | 176 | GClass253 | D | |
| `GClass254.cs` | 75 | GClass254 | D | |
| `GClass255.cs` | 92 | GClass255 | D | |
| `GClass256.cs` | 77 | GClass256 | D | |
| `GClass257.cs` | 90 | GClass257 | D | |
| `GClass258.cs` | 23 | GClass258 | D | |
| `GClass259.cs` | 29 | GClass259 | D | |
| `GClass260.cs` | 26 | GClass260 | D | |
| `GClass261.cs` | 15 | GClass261 | D | |
| `GClass262.cs` | 15 | GClass262 | D | |
| `GClass263.cs` | 26 | GClass263 | D | |
| `GClass264.cs` | 15 | GClass264 | D | |
| `GClass265.cs` | 15 | GClass265 | D | |
| `GClass266.cs` | 15 | GClass266 | D | |
| `GClass267.cs` | 15 | GClass267 | D | |
| `GClass268.cs` | 15 | GClass268 | D | |
| `GClass271.cs` | 15 | GClass271 | D | |
| `GClass272.cs` | 27 | GClass272 | D | |
| `GClass273.cs` | 15 | GClass273 | D | |
| `GClass276.cs` | 207 | GClass276 | D | |
| `GClass277.cs` | 346 | GClass277 | D | |
| `GClass278.cs` | 128 | GClass278 | D | |
| `GClass280.cs` | 40 | GClass280 | D | |
| `GClass281.cs` | 231 | GClass281 | D | |
| `GClass282.cs` | 15 | GClass282 | D | |
| `GClass283.cs` | 18 | GClass283 | D | |
| `GClass284.cs` | 31 | GClass284 | D | |
| `GClass286.cs` | 69 | GClass286 | D | |
| `GClass287.cs` | 105 | GClass287 | D | |
| `GClass288.cs` | 18 | GClass288 | D | |
| `GClass289.cs` | 71 | GClass289 | D | |
| `GClass291.cs` | 31 | GClass291 | D | |
| `GClass292.cs` | 15 | GClass292 | D | |
| `GClass295.cs` | 43 | GClass295 | D | |
| `GClass296.cs` | 173 | GClass296, Class119 | D | |
| `GClass297.cs` | 54 | GClass297 | D | |
| `GClass298.cs` | 53 | GClass298 | D | |
| `GClass299.cs` | 128 | GClass299, Class120 | D | |
| `GClass300.cs` | 22 | GClass300 | D | |
| `GClass301.cs` | 36 | GClass301 | D | |
| `GClass302.cs` | 16 | GClass302 | D | |
| `GClass304.cs` | 105 | GClass304 | D | |
| `GClass305.cs` | 160 | GClass305 | D | |
| `GClass306.cs` | 26 | GClass306 | D | |
| `GClass307.cs` | 25 | GClass307 | D | |
| `GClass308.cs` | 79 | GClass308, Class1007 | D | |
| `GClass102.cs` | 118 | GClass102 | C0 | |
| `GClass103.cs` | 484 | GClass103 | C0 | |
| `GClass108.cs` | 90 | GClass108 | C0 | |
| `GClass109.cs` | 133 | GClass109 | C0 | |
| `GClass125.cs` | 71 | GClass125 | C0 | |
| `GClass146.cs` | 1018 | GClass146 | C0 | |
| `GClass150.cs` | 42 | GClass150 | C0 | |
| `GClass157.cs` | 64 | GClass157 | C0 | |
| `GClass167.cs` | 31 | GClass167 | C0 | |
| `GClass168.cs` | 226 | GClass168, Class228 | C0 | |
| `GClass178.cs` | 111 | GClass178 | C0 | |
| `GClass208.cs` | 216 | GClass208, Class117 | C0 | |
| `GClass222.cs` | 51 | GClass222 | C0 | |
| `GClass224.cs` | 50 | GClass224 | C0 | |
| `GClass236.cs` | 598 | GClass236, Class118 | C0 | |
| `GClass38.cs` | 44 | GClass38 | C0 | |
| `GClass50.cs` | 73 | GClass50, Class210 | C0 | |
| `GClass51.cs` | 210 | GClass51 | C0 | |
| `GClass55.cs` | 81 | GClass55 | C0 | |
| `GClass65.cs` | 55 | GClass65 | C0 | |
| `GClass76.cs` | 183 | GClass76 | C0 | |
| `GClass95.cs` | 35 | GClass95 | C0 | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `AICoreActionEndStruct.cs:2` | struct | `AICoreActionEndStruct` | public |  | |
| `AICoreActionResultStruct-2.cs:2` | struct | `AICoreActionResultStruct<T, U>` | public |  | |
| `AICoreAgentClass-1.cs:6` | class | `AICoreAgentClass<T>` | public | GClass32 | |
| `AICoreControllerClass.cs:5` | class | `AICoreControllerClass` | public |  | |
| `AICoreLayerClass-1.cs:6` | class | `AICoreLayerClass<T>` | public abstract |  | |
| `AICoreStrategyAbstractClass-1.cs:8` | class | `AICoreStrategyAbstractClass<T>` | public abstract |  | |
| `BaseBrain.cs:5` | class | `BaseBrain` | public abstract | global::AICoreStrategyAbstractClass<BotLogicDecision> | |
| `BaseLogicLayerAbstractClass.cs:6` | class | `BaseLogicLayerAbstractClass` | public abstract | global::AICoreLayerClass<BotLogicDecision> | |
| `BaseLogicLayerSimpleAbstractClass.cs:7` | class | `BaseLogicLayerSimpleAbstractClass` | public abstract | BaseLogicLayerAbstractClass | |
| `BotActionNodesClass.cs:7` | class | `BotActionNodesClass` | public |  | |
| `BotLogicDecision.cs:1` | enum | `BotLogicDecision` | public |  | |
| `BotNodeAbstractClass.cs:2` | class | `BotNodeAbstractClass` | public abstract |  | |
| `GClass176-1.cs:2` | class | `GClass176<T>` | public abstract | BotNodeAbstractClass | |
| `GClass177-1.cs:5` | class | `GClass177<T>` | public abstract | GClass176<T> | |
| `GClass200-1.cs:5` | class | `GClass200<T>` | public abstract | GClass177<T> | |
| `GClass26.cs:2` | class | `GClass26` | public abstract |  | |
| `GClass32.cs:6` | class | `GClass32` | public abstract |  | |
| `GClass429.cs:5` | class | `GClass429` | public abstract |  | |
| `StandartBotBrain.cs:5` | class | `StandartBotBrain` | public | GClass429 | |
| `EFT/BotOwner.cs:14` | class | `BotOwner` | public | MonoBehaviour, IPlayer | |
| `EFT/BotSpawner.cs:16` | class | `BotSpawner` | public abstract | GInterface22 | |
| `EFT/BotSpawner.cs:20` | class | `Class1163` | public |  | |
| `EFT/BotSpawner.cs:33` | class | `Class1164` | public |  | |
| `EFT/BotSpawner.cs:52` | class | `Class1165` | public |  | |
| `EFT/BotSpawner.cs:67` | class | `Class1166` | public |  | |
| `EFT/BotSpawner.cs:83` | class | `Class1167` | public |  | |
| `EFT/BotSpawner.cs:94` | class | `Class1168` | public |  | |
| `EFT/BotSpawner.cs:105` | class | `Class1169` | public |  | |
| `BotZone.cs:11` | class | `BotZone` | public | MonoBehaviour | |
| `BotZone.cs:15` | class | `Class267` | public |  | |
| `BotsClass.cs:9` | class | `BotsClass` | public |  | |
| `BotsClass.cs:12` | class | `Class348` | public |  | |
| `BotsClass.cs:23` | class | `Class349` | public |  | |
| `EFT/BotsController.cs:16` | class | `BotsController` | public | IZones | |
| `EFT/BotsController.cs:20` | class | `Class1152` | public |  | |
| `EFT/BotsController.cs:40` | class | `Class1153` | public |  | |
| `BotsGroup.cs:14` | class | `BotsGroup` | public |  | |
| `BotsGroup.cs:16` | enum | `BotCurrentTactic` | public |  | |
| `BotsGroup.cs:25` | class | `Class272` | public |  | |
| `BotsGroup.cs:84` | class | `Class273` | public |  | |
| `BotsGroup.cs:97` | class | `Class274` | public |  | |
| `BotsGroup.cs:115` | class | `Class275` | public |  | |
| `AimingManager.cs:6` | class | `AimingManager` | public | GClass429 | |
| `ArtilleryDangerPlace.cs:8` | class | `ArtilleryDangerPlace` | public | GClass429 | |
| `ArtilleryDangerPlace.cs:12` | class | `Class277` | public |  | |
| `BotBoss.cs:7` | class | `BotBoss` | public | GClass429, IBossToFollow | |
| `BotDifficultySettingsClass.cs:10` | class | `BotDifficultySettingsClass` | public |  | |
| `BotDogFight.cs:7` | class | `BotDogFight` | public | GClass429 | |
| `BotDoorOpener.cs:8` | class | `BotDoorOpener` | public |  | |
| `BotDoorOpener.cs:11` | class | `Class184` | public |  | |
| `BotFriendChecker.cs:6` | class | `BotFriendChecker` | public | GClass429 | |
| `BotGrenadeToPortal.cs:8` | class | `BotGrenadeToPortal` | public | GClass429(owner) | |
| `BotGrenadeToPortal.cs:12` | struct | `Struct10` | public |  | |
| `BotHeadData.cs:6` | class | `BotHeadData` | public | GClass429 | |
| `BotHeadData.cs:8` | enum | `EHeadState` | public |  | |
| `BotHeadData.cs:15` | enum | `EBotHeadDirection` | public |  | |
| `BotMedecine.cs:6` | class | `BotMedecine` | public | GClass429 | |
| `BotMemoryClass.cs:13` | class | `BotMemoryClass` | public |  | |
| `BotMemoryClass.cs:16` | class | `Class1095` | public |  | |
| `BotMemoryClass.cs:29` | class | `Class1096` | public |  | |
| `BotMover.cs:8` | class | `BotMover` | public abstract | GClass429 | |
| `BotNearDoorData.cs:7` | class | `BotNearDoorData` | public | GClass429(owner) | |
| `BotNightVisionData.cs:12` | class | `BotNightVisionData` | public | GClass429 | |
| `BotNightVisionData.cs:15` | class | `Class243` | public |  | |
| `BotRequestController.cs:9` | class | `BotRequestController` | public |  | |
| `BotStandBy.cs:7` | class | `BotStandBy` | public | GClass429 | |
| `BotSteering.cs:6` | class | `BotSteering` | public | GClass429 | |
| `BotSuppressShoot.cs:7` | class | `BotSuppressShoot` | public | GClass519 | |
| `BotTacticData.cs:5` | class | `BotTacticData` | public | GClass429 | |
| `BotTalk.cs:6` | class | `BotTalk` | public | GClass429 | |
| `BotTilt.cs:5` | class | `BotTilt` | public | GClass429 | |
| `BotUnityEditorRunChecker.cs:7` | class | `BotUnityEditorRunChecker` | public | GClass429(owner) | |
| `BotWarnData.cs:5` | class | `BotWarnData` | public | GClass429 | |
| `BotWeaponManager.cs:10` | class | `BotWeaponManager` | public | GClass429 | |
| `LookSensor.cs:8` | class | `LookSensor` | public | GInterface13 | |
| `RecoilData.cs:5` | class | `RecoilData` | public |  | |
| `ShootData.cs:7` | class | `ShootData` | public |  | |
| `AITaskManager.cs:6` | class | `AITaskManager` | public |  | |
| `AITaskManager.cs:8` | class | `GClass607` | public |  | |
| `AITaskManager.cs:41` | class | `Class284` | public |  | |
| `AITaskManager.cs:43` | class | `Class285` | public |  | |
| `BewareArtillery.cs:6` | class | `BewareArtillery` | public | GClass429 | |
| `BotAmbushData.cs:5` | class | `BotAmbushData` | public | GClass429 | |
| `BotAssaultBuildingData.cs:5` | class | `BotAssaultBuildingData` | public | GClass429(owner) | |
| `BotAssaultDangerArea.cs:5` | class | `BotAssaultDangerArea` | public | GClass429 | |
| `BotAttackManager.cs:6` | class | `BotAttackManager` | public |  | |
| `BotAvoidDangerPlaces.cs:6` | class | `BotAvoidDangerPlaces` | public | GClass429 | |
| `BotBewareBTR.cs:6` | class | `BotBewareBTR` | public | GClass429 | |
| `BotBewareGrenade.cs:7` | class | `BotBewareGrenade` | public | GClass429(owner) | |
| `BotBewareGrenade.cs:10` | class | `Class160` | public |  | |
| `BotBewareGrenade.cs:29` | class | `Class161` | public |  | |
| `BotBewareGrenade.cs:44` | class | `Class162` | public |  | |
| `BotBewarePlantedMine.cs:8` | class | `BotBewarePlantedMine` | public | GClass429 | |
| `BotBtrData.cs:5` | class | `BotBtrData` | public | GClass429 | |
| `BotCalcGoal.cs:8` | class | `BotCalcGoal` | public | GClass429 | |
| `BotCalcGoal.cs:11` | class | `Class240` | public |  | |
| `BotCallForHelp.cs:5` | class | `BotCallForHelp` | public | GClass429 | |
| `BotCalledData.cs:5` | class | `BotCalledData` | public | GClass429 | |
| `BotCoverSearchInfo.cs:6` | class | `BotCoverSearchInfo` | public | GClass429, IBot | |
| `BotCoversData.cs:9` | class | `BotCoversData` | public | GClass429, ICoversData | |
| `BotCoversData.cs:12` | class | `Class178` | public |  | |
| `BotCoversData.cs:35` | struct | `Struct9` | public |  | |
| `BotCoversData.cs:47` | class | `Class179` | public |  | |
| `BotCoversData.cs:92` | class | `Class180` | public |  | |
| `BotCoversData.cs:137` | class | `Class181` | public |  | |
| `BotCoversData.cs:170` | class | `Class182` | public |  | |
| `BotDangerArea.cs:6` | class | `BotDangerArea` | public | GClass429(owner) | |
| `BotDangerPointsData.cs:6` | class | `BotDangerPointsData` | public | GClass429 | |
| `BotDeadBodyWork.cs:11` | class | `BotDeadBodyWork` | public | GClass429 | |
| `BotDeadBodyWork.cs:13` | enum | `ELookState` | public |  | |
| `BotDeadBodyWork.cs:27` | class | `Class183` | public |  | |
| `BotEatDrinkData.cs:9` | class | `BotEatDrinkData` | public | GClass429 | |
| `BotEatDrinkData.cs:12` | class | `Class260` | public |  | |
| `BotEnemiesController.cs:9` | class | `BotEnemiesController` | public | GClass429 | |
| `BotEnemiesController.cs:13` | class | `Class238` | public |  | |
| `BotEnemyChooser.cs:7` | class | `BotEnemyChooser` | public | GClass429 | |
| `BotEnemyLookData.cs:5` | class | `BotEnemyLookData` | public | GClass429 | |
| `BotExfiltrationData.cs:5` | class | `BotExfiltrationData` | public | GClass429 | |
| `BotExternalItemsController.cs:6` | class | `BotExternalItemsController` | public | GClass429(owner) | |
| `BotFlashGrenade.cs:5` | class | `BotFlashGrenade` | public | GClass429 | |
| `BotFollower.cs:7` | class | `BotFollower` | public | GClass429 | |
| `BotFriendlyTilt.cs:7` | class | `BotFriendlyTilt` | public | GClass429(owner) | |
| `BotFriendlyTilt.cs:9` | class | `Class261` | public |  | |
| `BotGameEventsData.cs:4` | class | `BotGameEventsData` | public | GClass429 | |
| `BotGesture.cs:8` | class | `BotGesture` | public | GClass429(owner) | |
| `BotGesture.cs:11` | class | `Class262` | public |  | |
| `BotGiftData.cs:8` | class | `BotGiftData` | public | GClass429 | |
| `BotGoToPointData.cs:6` | class | `BotGoToPointData` | public | GClass429 | |
| `BotHealAnotherTarget.cs:6` | class | `BotHealAnotherTarget` | public | GClass429 | |
| `BotHealingBySomebody.cs:5` | class | `BotHealingBySomebody` | public | GClass429 | |
| `BotHearingSensor.cs:7` | class | `BotHearingSensor` | public |  | |
| `BotHearingSensor.cs:10` | class | `Class286` | public |  | |
| `BotItemDropper.cs:9` | class | `BotItemDropper` | public | GClass429 | |
| `BotItemTaker.cs:12` | class | `BotItemTaker` | public | GClass429 | |
| `BotItemTaker.cs:15` | class | `Class264` | public |  | |
| `BotItemTaker.cs:70` | class | `Class265` | public |  | |
| `BotLay.cs:6` | class | `BotLay` | public | GClass429 | |
| `BotLeaveData.cs:7` | class | `BotLeaveData` | public | GClass429 | |
| `BotLight.cs:8` | class | `BotLight` | public | GClass429 | |
| `BotLootOpener.cs:6` | class | `BotLootOpener` | public | GClass429 | |
| `BotLoyaltyData.cs:5` | class | `BotLoyaltyData` | public | GClass429(owner) | |
| `BotMagazineChecker.cs:5` | class | `BotMagazineChecker` | public | GClass429 | |
| `BotMinesData.cs:11` | class | `BotMinesData` | public | GClass429 | |
| `BotMinesData.cs:15` | class | `Class186` | public |  | |
| `BotMinesData.cs:27` | class | `Class187` | public |  | |
| `BotMinesData.cs:44` | class | `Class188` | public |  | |
| `BotMinesRealtimePlaceFinder.cs:8` | class | `BotMinesRealtimePlaceFinder` | public | GClass429 | |
| `BotMoveToEnemyData.cs:7` | class | `BotMoveToEnemyData` | public | GClass429(owner) | |
| `BotNavMeshCutterController.cs:4` | class | `BotNavMeshCutterController` | public | GClass429 | |
| `BotNeutralsCheskData.cs:6` | class | `BotNeutralsCheskData` | public | GClass429 | |
| `BotPathFinderClass.cs:11` | class | `BotPathFinderClass` | public | GClass429 | |
| `BotPathFinderClass.cs:15` | struct | `Struct15` | public |  | |
| `BotPathFinderClass.cs:24` | struct | `Struct16` | public |  | |
| `BotPeaceHardAim.cs:5` | class | `BotPeaceHardAim` | public | GClass429 | |
| `BotPeaceLook.cs:5` | class | `BotPeaceLook` | public | GClass429 | |
| `BotPeacefulActions.cs:7` | class | `BotPeacefulActions` | public | GClass429 | |
| `BotPeacefulActions.cs:10` | class | `Class263` | public |  | |
| `BotPersonalStats.cs:8` | class | `BotPersonalStats` | public |  | |
| `BotPlanDropItem.cs:8` | class | `BotPlanDropItem` | public | GClass429 | |
| `BotPlanDropItem.cs:12` | class | `Class266` | public |  | |
| `BotPlayerFollowData.cs:7` | class | `BotPlayerFollowData` | public | GClass429 | |
| `BotPriorityAxeTarget.cs:7` | class | `BotPriorityAxeTarget` | public | GClass429 | |
| `BotPriorityAxeTarget.cs:10` | class | `Class250` | public |  | |
| `BotRandomPlanItemDropper.cs:7` | class | `BotRandomPlanItemDropper` | public | GClass429(owner) | |
| `BotReceiver.cs:6` | class | `BotReceiver` | public | GClass429 | |
| `BotRun.cs:8` | class | `BotRun` | public | GClass429 | |
| `BotRun.cs:11` | class | `Class189` | public |  | |
| `BotSearchData.cs:7` | class | `BotSearchData` | public | GClass429 | |
| `BotSecondWeaponData.cs:7` | class | `BotSecondWeaponData` | public | GClass429 | |
| `BotShootFromPlace.cs:5` | class | `BotShootFromPlace` | public | GClass429 | |
| `BotSmokeGrenade.cs:6` | class | `BotSmokeGrenade` | public | GClass429 | |
| `BotSuppressGrenade.cs:7` | class | `BotSuppressGrenade` | public | GClass519 | |
| `BotSuppressStationary.cs:6` | class | `BotSuppressStationary` | public | GClass429 | |
| `BotTurnAwayLight.cs:7` | class | `BotTurnAwayLight` | public | GClass429 | |
| `BotTurnAwayLight.cs:10` | class | `Class244` | public |  | |
| `BotVoxelesPersonalData.cs:7` | class | `BotVoxelesPersonalData` | public | GClass429 | |
| `CoverPointMaster.cs:9` | class | `CoverPointMaster` | public |  | |
| `CoverPointMaster.cs:11` | struct | `GStruct10` | public |  | |
| `CoverPointMaster.cs:19` | class | `Class110` | public |  | |
| `DeadBodyData.cs:6` | class | `DeadBodyData` | public | GClass429 | |
| `DecisionQueue.cs:5` | class | `DecisionQueue` | public | GClass429 | |
| `EnemyInfo.cs:12` | class | `EnemyInfo` | public |  | |
| `LookData.cs:5` | class | `LookData` | public | GClass429 | |
| `BossKnightBrainClass.cs:5` | class | `BossKnightBrainClass` | public | GClass326 | |
| `BossKojaniyBrainClass.cs:6` | class | `BossKojaniyBrainClass` | public | GClass356 | |
| `ExUsecBrainClass.cs:9` | class | `ExUsecBrainClass` | public | GClass326 | |
| `ExUsecBrainClass.cs:12` | class | `Class233` | public |  | |
| `ExUsecBrainClass.cs:23` | class | `Class234` | public |  | |
| `GClass310.cs:6` | class | `GClass310` | public | BaseBrain | |
| `GClass311.cs:5` | class | `GClass311` | public | BaseBrain | |
| `GClass312.cs:5` | class | `GClass312` | public | BaseBrain | |
| `GClass313.cs:5` | class | `GClass313` | public | BaseBrain | |
| `GClass314.cs:5` | class | `GClass314` | public | BaseBrain | |
| `GClass315.cs:8` | class | `GClass315` | public | BaseBrain | |
| `GClass316.cs:7` | class | `GClass316` | public | BaseBrain | |
| `GClass316.cs:11` | class | `Class231` | public |  | |
| `GClass317.cs:5` | class | `GClass317` | public | BaseBrain | |
| `GClass318.cs:5` | class | `GClass318` | public | BaseBrain | |
| `GClass319.cs:5` | class | `GClass319` | public | BaseBrain | |
| `GClass320.cs:5` | class | `GClass320` | public | BaseBrain | |
| `GClass321.cs:5` | class | `GClass321` | public | BaseBrain | |
| `GClass322.cs:5` | class | `GClass322` | public | BaseBrain | |
| `GClass324.cs:11` | class | `GClass324` | public | BaseBrain | |
| `GClass324.cs:14` | class | `Class232` | public |  | |
| `GClass325.cs:5` | class | `GClass325` | public | BaseBrain | |
| `GClass329.cs:5` | class | `GClass329` | public | BaseBrain | |
| `GClass330.cs:5` | class | `GClass330` | public | BaseBrain | |
| `GClass331.cs:5` | class | `GClass331` | public | BaseBrain | |
| `GClass332.cs:5` | class | `GClass332` | public | BaseBrain | |
| `GClass333.cs:5` | class | `GClass333` | public | BaseBrain | |
| `GClass334.cs:5` | class | `GClass334` | public | BaseBrain | |
| `GClass335.cs:5` | class | `GClass335` | public | BaseBrain | |
| `GClass336.cs:8` | class | `GClass336` | public | BaseBrain | |
| `GClass338.cs:5` | class | `GClass338` | public | GClass337 | |
| `GClass339.cs:5` | class | `GClass339` | public | GClass337 | |
| `GClass340.cs:5` | class | `GClass340` | public | GClass337 | |
| `GClass341.cs:7` | class | `GClass341` | public | GClass337 | |
| `GClass342.cs:5` | class | `GClass342` | public | BaseBrain | |
| `GClass343.cs:6` | class | `GClass343` | public | BaseBrain | |
| `GClass343.cs:9` | class | `Class235` | public |  | |
| `GClass344.cs:5` | class | `GClass344` | public | BaseBrain | |
| `GClass345.cs:5` | class | `GClass345` | public | BaseBrain | |
| `GClass346.cs:5` | class | `GClass346` | public | BaseBrain | |
| `GClass347.cs:7` | class | `GClass347` | public | BaseBrain | |
| `GClass348.cs:6` | class | `GClass348` | public | BaseBrain | |
| `GClass349.cs:6` | class | `GClass349` | public | BaseBrain | |
| `GClass350.cs:6` | class | `GClass350` | public | BaseBrain | |
| `GClass351.cs:5` | class | `GClass351` | public | BaseBrain | |
| `GClass352.cs:6` | class | `GClass352` | public | BaseBrain | |
| `GClass353.cs:5` | class | `GClass353` | public | BaseBrain | |
| `GClass354.cs:9` | class | `GClass354` | public | BaseBrain | |
| `GClass355.cs:5` | class | `GClass355` | public | BaseBrain | |
| `GClass357.cs:6` | class | `GClass357` | public | GClass356 | |
| `GClass360.cs:7` | class | `GClass360` | public | GClass359 | |
| `GClass360.cs:11` | class | `Class237` | public |  | |
| `GClass361.cs:7` | class | `GClass361` | public | GClass356 | |
| `GClass362.cs:8` | class | `GClass362` | public | GClass356 | |
| `GClass362.cs:12` | class | `Class236` | public |  | |
| `GClass363.cs:6` | class | `GClass363` | public | GClass356 | |
| `GClass364.cs:5` | class | `GClass364` | public | BaseBrain | |
| `Class100.cs:6` | class | `Class100` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | |
| `Class101.cs:6` | class | `Class101` | public | BaseLogicLayerSimpleAbstractClass | |
| `Class102.cs:6` | class | `Class102` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | |
| `Class103.cs:8` | class | `Class103` | public | BaseLogicLayerSimpleAbstractClass | |
| `Class105.cs:5` | class | `Class105` | public | BaseLogicLayerSimpleAbstractClass | |
| `Class99.cs:6` | class | `Class99` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass100.cs:5` | class | `GClass100` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass101.cs:5` | class | `GClass101` | public | GClass100 | |
| `GClass104.cs:6` | class | `GClass104` | public | GClass103 | |
| `GClass105.cs:7` | class | `GClass105` | public | GClass103 | |
| `GClass106.cs:4` | class | `GClass106` | public | GClass102 | |
| `GClass110.cs:8` | class | `GClass110` | public | GClass109 | |
| `GClass111.cs:6` | class | `GClass111` | public | GClass109 | |
| `GClass112.cs:8` | class | `GClass112` | public | GClass108 | |
| `GClass113.cs:5` | class | `GClass113` | public | GClass112(bot, priority) | |
| `GClass114.cs:6` | class | `GClass114` | public | GClass108 | |
| `GClass115.cs:6` | class | `GClass115` | public | GClass108 | |
| `GClass116.cs:7` | class | `GClass116` | public | GClass108 | |
| `GClass117.cs:10` | class | `GClass117` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass117.cs:14` | class | `Class221` | public |  | |
| `GClass118.cs:6` | class | `GClass118` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass119.cs:4` | class | `GClass119` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass121.cs:6` | class | `GClass121` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass123.cs:7` | class | `GClass123` | public | GClass122(bot, priority, avoidLayerToCheck) | |
| `GClass123.cs:10` | class | `Class223` | public |  | |
| `GClass124.cs:8` | class | `GClass124` | public | GClass122(bot, priority, avoidLayerToCheck) | |
| `GClass124.cs:11` | class | `Class224` | public |  | |
| `GClass126.cs:6` | class | `GClass126` | public | GClass125 | |
| `GClass127.cs:9` | class | `GClass127` | public | GClass125 | |
| `GClass127.cs:12` | class | `Class222` | public |  | |
| `GClass128.cs:6` | class | `GClass128` | public | GClass125 | |
| `GClass129.cs:8` | class | `GClass129` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass130.cs:7` | class | `GClass130` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass131.cs:7` | class | `GClass131` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass132.cs:4` | class | `GClass132` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass133.cs:8` | class | `GClass133` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass135.cs:6` | class | `GClass135` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass136.cs:6` | class | `GClass136` | public | GClass135 | |
| `GClass138.cs:6` | class | `GClass138` | public | GClass135(bot, priority, canUseGreenPoints) | |
| `GClass139.cs:4` | class | `GClass139` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass140.cs:5` | class | `GClass140` | public | GClass139 | |
| `GClass141.cs:8` | class | `GClass141` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass142.cs:8` | class | `GClass142` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass143.cs:5` | class | `GClass143` | public | GClass142 | |
| `GClass144.cs:6` | class | `GClass144` | public | GClass142 | |
| `GClass145.cs:8` | class | `GClass145` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass147.cs:5` | class | `GClass147` | public | GClass146 | |
| `GClass148.cs:6` | class | `GClass148` | public | GClass146 | |
| `GClass149.cs:6` | class | `GClass149` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | |
| `GClass151.cs:6` | class | `GClass151` | public | GClass150 | |
| `GClass152.cs:8` | class | `GClass152` | public | GClass150(bot, priority) | |
| `GClass153.cs:9` | class | `GClass153` | public | GClass150 | |
| `GClass154.cs:8` | class | `GClass154` | public | GClass150 | |
| `GClass155.cs:7` | class | `GClass155` | public | GClass150 | |
| `GClass156.cs:8` | class | `GClass156` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass159.cs:8` | class | `GClass159` | public | GClass157 | |
| `GClass160.cs:7` | class | `GClass160` | public | GClass157(bot, priority) | |
| `GClass161.cs:11` | class | `GClass161` | public | GClass157 | |
| `GClass161.cs:14` | class | `Class226` | public |  | |
| `GClass162.cs:10` | class | `GClass162` | public | GClass157 | |
| `GClass162.cs:12` | enum | `ETagillaBattleLogic` | public |  | |
| `GClass162.cs:20` | class | `Class227` | public |  | |
| `GClass163.cs:5` | class | `GClass163` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass164.cs:6` | class | `GClass164` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass165.cs:6` | class | `GClass165` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass166.cs:4` | class | `GClass166` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass169.cs:4` | class | `GClass169` | public | GClass168 | |
| `GClass170.cs:8` | class | `GClass170` | public | GClass168 | |
| `GClass170.cs:11` | class | `Class229` | public |  | |
| `GClass171.cs:6` | class | `GClass171` | public | GClass168 | |
| `GClass172.cs:8` | class | `GClass172` | public | GClass168 | |
| `GClass172.cs:12` | class | `Class230` | public |  | |
| `GClass173.cs:7` | class | `GClass173` | public | GClass167(bot, priority) | |
| `GClass174.cs:4` | class | `GClass174` | public | BaseLogicLayerAbstractClass | |
| `GClass39.cs:8` | class | `GClass39` | public | GClass38(bot, priority) | |
| `GClass40.cs:6` | class | `GClass40` | public | GClass38 | |
| `GClass41.cs:6` | class | `GClass41` | public | GClass38 | |
| `GClass42.cs:4` | class | `GClass42` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass43.cs:6` | class | `GClass43` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass45.cs:6` | class | `GClass45` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | |
| `GClass46.cs:6` | class | `GClass46` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass47.cs:4` | class | `GClass47` | public | GClass46 | |
| `GClass48.cs:7` | class | `GClass48` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass49.cs:9` | class | `GClass49` | public | GClass48 | |
| `GClass49.cs:13` | class | `Class211` | public |  | |
| `GClass52.cs:8` | class | `GClass52` | public | GClass51 | |
| `GClass53.cs:8` | class | `GClass53` | public | GClass51 | |
| `GClass54.cs:4` | class | `GClass54` | public | GClass53 | |
| `GClass56.cs:6` | class | `GClass56` | public | GClass55 | |
| `GClass57.cs:6` | class | `GClass57` | public | GClass55 | |
| `GClass58.cs:6` | class | `GClass58` | public | GClass55 | |
| `GClass59.cs:4` | class | `GClass59` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass60.cs:5` | class | `GClass60` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass61.cs:4` | class | `GClass61` | public | GClass60 | |
| `GClass62.cs:11` | class | `GClass62` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass62.cs:14` | class | `Class213` | public |  | |
| `GClass63.cs:12` | class | `GClass63` | public | GClass62 | |
| `GClass64.cs:6` | class | `GClass64` | public | GClass62 | |
| `GClass66.cs:5` | class | `GClass66` | public | GClass65 | |
| `GClass67.cs:7` | class | `GClass67` | public | GClass65 | |
| `GClass68.cs:6` | class | `GClass68` | public | GClass65 | |
| `GClass69.cs:4` | class | `GClass69` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass71.cs:5` | class | `GClass71` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass72.cs:8` | class | `GClass72` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | |
| `GClass73.cs:4` | class | `GClass73` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass74.cs:7` | class | `GClass74` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass74.cs:11` | class | `Class214` | public |  | |
| `GClass75.cs:6` | class | `GClass75` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | |
| `GClass77.cs:6` | class | `GClass77` | public | GClass76 | |
| `GClass78.cs:7` | class | `GClass78` | public | GClass76 | |
| `GClass79.cs:9` | class | `GClass79` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass79.cs:12` | class | `Class215` | public |  | |
| `GClass80.cs:10` | class | `GClass80` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass81.cs:6` | class | `GClass81` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass82.cs:7` | class | `GClass82` | public | GClass81 | |
| `GClass82.cs:10` | class | `Class212` | public |  | |
| `GClass83.cs:4` | class | `GClass83` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass84.cs:5` | class | `GClass84` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass85.cs:5` | class | `GClass85` | public | GClass84 | |
| `GClass86.cs:6` | class | `GClass86` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass87.cs:8` | class | `GClass87` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass88.cs:4` | class | `GClass88` | public | GClass87 | |
| `GClass89.cs:4` | class | `GClass89` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass90.cs:7` | class | `GClass90` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass91.cs:6` | class | `GClass91` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass92.cs:5` | class | `GClass92` | public | GClass91 | |
| `GClass93.cs:7` | class | `GClass93` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass93.cs:11` | class | `Class217` | public |  | |
| `GClass94.cs:9` | class | `GClass94` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | |
| `GClass94.cs:12` | class | `Class218` | public |  | |
| `GClass96.cs:5` | class | `GClass96` | public | GClass95 | |
| `GClass97.cs:7` | class | `GClass97` | public | GClass95 | |
| `GClass97.cs:11` | class | `Class219` | public |  | |
| `GClass98.cs:6` | class | `GClass98` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass98.cs:8` | enum | `EZombieMode` | public |  | |
| `GClass99.cs:6` | class | `GClass99` | public | BaseLogicLayerSimpleAbstractClass | |
| `GClass185.cs:5` | class | `GClass185` | public | GClass178 | |
| `GClass188.cs:6` | class | `GClass188` | public | GClass178 | |
| `GClass191.cs:7` | class | `GClass191` | public | GClass177<GClass26> | |
| `GClass192.cs:11` | class | `GClass192` | public | GClass177<GClass26>(bot) | |
| `GClass192.cs:15` | class | `Class114` | public |  | |
| `GClass193.cs:6` | class | `GClass193` | public | GClass177<GClass26> | |
| `GClass194.cs:4` | class | `GClass194` | public | GClass177<GClass26> | |
| `GClass195.cs:4` | class | `GClass195` | public | GClass177<GClass26> | |
| `GClass196.cs:4` | class | `GClass196` | public | GClass177<GClass26> | |
| `GClass197.cs:4` | class | `GClass197` | public | GClass177<GClass26> | |
| `GClass198.cs:6` | class | `GClass198` | public | GClass177<GClass26> | |
| `GClass201.cs:6` | class | `GClass201` | public | GClass200<GClass26> | |
| `GClass202.cs:4` | class | `GClass202` | public | GClass200<GClass26> | |
| `GClass203.cs:5` | class | `GClass203` | public | GClass200<GClass26> | |
| `GClass204.cs:4` | class | `GClass204` | public | GClass200<GClass26> | |
| `GClass205.cs:7` | class | `GClass205` | public | GClass200<GClass26> | |
| `GClass205.cs:11` | class | `Class115` | public |  | |
| `GClass205.cs:23` | class | `Class116` | public |  | |
| `GClass206.cs:6` | class | `GClass206` | public | GClass205 | |
| `GClass207.cs:6` | class | `GClass207` | public | GClass200<GClass26> | |
| `GClass209.cs:5` | class | `GClass209` | public | GClass208 | |
| `GClass210.cs:4` | class | `GClass210` | public | GClass208 | |
| `GClass212.cs:6` | class | `GClass212` | public | GClass200<GClass31>(bot) | |
| `GClass215.cs:6` | class | `GClass215` | public | GClass200<GClass26>(bot) | |
| `GClass219.cs:4` | class | `GClass219` | public | GClass200<GClass30> | |
| `GClass223.cs:6` | class | `GClass223` | public | GClass222 | |
| `GClass225.cs:4` | class | `GClass225` | public | GClass224 | |
| `GClass226.cs:4` | class | `GClass226` | public | GClass224 | |
| `GClass227.cs:4` | class | `GClass227` | public | GClass222 | |
| `GClass228.cs:4` | class | `GClass228` | public | GClass200<GClass31> | |
| `GClass229.cs:4` | class | `GClass229` | public | GClass228 | |
| `GClass230.cs:4` | class | `GClass230` | public | GClass228 | |
| `GClass231.cs:4` | class | `GClass231` | public | GClass228 | |
| `GClass232.cs:4` | class | `GClass232` | public | GClass228 | |
| `GClass234.cs:6` | class | `GClass234` | public | GClass200<GClass26> | |
| `GClass235.cs:4` | class | `GClass235` | public | GClass200<GClass26> | |
| `GClass238.cs:5` | class | `GClass238` | public | GClass236 | |
| `GClass239.cs:5` | class | `GClass239` | public | GClass236 | |
| `GClass240.cs:6` | class | `GClass240` | public | GClass239 | |
| `GClass241.cs:6` | class | `GClass241` | public | GClass236 | |
| `GClass242.cs:4` | class | `GClass242` | public | GClass200<GClass26> | |
| `GClass243.cs:4` | class | `GClass243` | public | GClass200<GClass26> | |
| `GClass244.cs:6` | class | `GClass244` | public | GClass200<GClass26> | |
| `GClass245.cs:6` | class | `GClass245` | public | GClass200<GClass26> | |
| `GClass246.cs:4` | class | `GClass246` | public | GClass200<GClass26> | |
| `GClass247.cs:5` | class | `GClass247` | public | GClass200<GClass26> | |
| `GClass248.cs:4` | class | `GClass248` | public | GClass200<GClass26> | |
| `GClass250.cs:5` | class | `GClass250` | public | GClass200<GClass26>(bot) | |
| `GClass252.cs:6` | class | `GClass252` | public | GClass200<GClass26> | |
| `GClass253.cs:6` | class | `GClass253` | public | GClass200<GClass26> | |
| `GClass254.cs:6` | class | `GClass254` | public | GClass200<GClass26>(bot) | |
| `GClass255.cs:10` | class | `GClass255` | public | GClass200<GClass26> | |
| `GClass256.cs:7` | class | `GClass256` | public | GClass200<GClass26>(bot) | |
| `GClass257.cs:7` | class | `GClass257` | public | GClass200<GClass26>(bot) | |
| `GClass258.cs:4` | class | `GClass258` | public | GClass177<GClass26> | |
| `GClass259.cs:5` | class | `GClass259` | public | GClass177<GClass26> | |
| `GClass260.cs:4` | class | `GClass260` | public | GClass177<GClass26> | |
| `GClass261.cs:4` | class | `GClass261` | public | GClass177<GClass26> | |
| `GClass262.cs:4` | class | `GClass262` | public | GClass177<GClass26> | |
| `GClass263.cs:5` | class | `GClass263` | public | GClass177<GClass26>(bot) | |
| `GClass264.cs:4` | class | `GClass264` | public | GClass177<GClass26> | |
| `GClass265.cs:4` | class | `GClass265` | public | GClass177<GClass26> | |
| `GClass266.cs:4` | class | `GClass266` | public | GClass177<GClass26> | |
| `GClass267.cs:4` | class | `GClass267` | public | GClass177<GClass26> | |
| `GClass268.cs:4` | class | `GClass268` | public | GClass177<GClass26> | |
| `GClass271.cs:4` | class | `GClass271` | public | GClass177<GClass26> | |
| `GClass272.cs:5` | class | `GClass272` | public | GClass177<GClass26> | |
| `GClass273.cs:4` | class | `GClass273` | public | GClass177<GClass26> | |
| `GClass276.cs:7` | class | `GClass276` | public | GClass177<GClass28> | |
| `GClass277.cs:6` | class | `GClass277` | public | GClass276 | |
| `GClass278.cs:6` | class | `GClass278` | public | GClass277 | |
| `GClass280.cs:5` | class | `GClass280` | public | GClass177<GClass26> | |
| `GClass281.cs:6` | class | `GClass281` | public | GClass177<GClass27> | |
| `GClass282.cs:4` | class | `GClass282` | public | GClass177<GClass26> | |
| `GClass283.cs:4` | class | `GClass283` | public | GClass177<GClass26> | |
| `GClass284.cs:5` | class | `GClass284` | public | GClass177<GClass26> | |
| `GClass286.cs:7` | class | `GClass286` | public | GClass177<GClass26> | |
| `GClass287.cs:8` | class | `GClass287` | public | GClass177<GClass26> | |
| `GClass288.cs:4` | class | `GClass288` | public | GClass177<GClass26> | |
| `GClass289.cs:5` | class | `GClass289` | public | GClass177<GClass26> | |
| `GClass291.cs:6` | class | `GClass291` | public | GClass177<GClass26> | |
| `GClass292.cs:4` | class | `GClass292` | public | GClass177<GClass26> | |
| `GClass295.cs:6` | class | `GClass295` | public | GClass177<GClass26> | |
| `GClass296.cs:8` | class | `GClass296` | public | GClass177<GClass26>(bot) | |
| `GClass296.cs:11` | class | `Class119` | public |  | |
| `GClass297.cs:6` | class | `GClass297` | public | GClass177<GClass26> | |
| `GClass298.cs:6` | class | `GClass298` | public | GClass177<GClass26> | |
| `GClass299.cs:7` | class | `GClass299` | public | GClass177<GClass26> | |
| `GClass299.cs:10` | class | `Class120` | public |  | |
| `GClass300.cs:5` | class | `GClass300` | public | GClass177<GClass26>(bot) | |
| `GClass301.cs:6` | class | `GClass301` | public | GClass177<GClass26>(bot) | |
| `GClass302.cs:4` | class | `GClass302` | public | GClass301 | |
| `GClass304.cs:7` | class | `GClass304` | public | GClass177<GClass26> | |
| `GClass305.cs:6` | class | `GClass305` | public | GClass177<GClass26> | |
| `GClass306.cs:4` | class | `GClass306` | public | GClass305 | |
| `GClass307.cs:6` | class | `GClass307` | public | GClass177<GClass26> | |
| `GClass308.cs:8` | class | `GClass308` | public | GClass177<GClass27> | |
| `GClass308.cs:12` | class | `Class1007` | public |  | |
| `GClass102.cs:8` | class | `GClass102` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass103.cs:8` | class | `GClass103` | public abstract | GClass102 | |
| `GClass108.cs:6` | class | `GClass108` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass109.cs:7` | class | `GClass109` | public abstract | GClass108 | |
| `GClass125.cs:6` | class | `GClass125` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass146.cs:8` | class | `GClass146` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass150.cs:4` | class | `GClass150` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass157.cs:7` | class | `GClass157` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass167.cs:5` | class | `GClass167` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass168.cs:12` | class | `GClass168` | public abstract | GClass167 | |
| `GClass168.cs:16` | class | `Class228` | public |  | |
| `GClass178.cs:6` | class | `GClass178` | public abstract | GClass177<GClass27> | |
| `GClass208.cs:8` | class | `GClass208` | public abstract | GClass200<GClass29> | |
| `GClass208.cs:11` | class | `Class117` | public |  | |
| `GClass222.cs:6` | class | `GClass222` | public abstract | GClass200<GClass26> | |
| `GClass224.cs:6` | class | `GClass224` | public abstract | GClass222 | |
| `GClass236.cs:9` | class | `GClass236` | public abstract | GClass200<GClass26> | |
| `GClass236.cs:13` | class | `Class118` | public |  | |
| `GClass38.cs:6` | class | `GClass38` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass50.cs:9` | class | `GClass50` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass50.cs:12` | class | `Class210` | public |  | |
| `GClass51.cs:6` | class | `GClass51` | public abstract | GClass50 | |
| `GClass55.cs:6` | class | `GClass55` | public abstract | GClass50 | |
| `GClass65.cs:8` | class | `GClass65` | public abstract | GClass62 | |
| `GClass76.cs:6` | class | `GClass76` | public abstract | BaseLogicLayerSimpleAbstractClass | |
| `GClass95.cs:5` | class | `GClass95` | public abstract | BaseLogicLayerSimpleAbstractClass | |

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
