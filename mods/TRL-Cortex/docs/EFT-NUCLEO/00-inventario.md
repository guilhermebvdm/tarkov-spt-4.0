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
| `AICoreActionEndStruct.cs` | 19 | AICoreActionEndStruct | A | N01 |
| `AICoreActionResultStruct-2.cs` | 9 | AICoreActionResultStruct<T, U> | A | N01 |
| `AICoreAgentClass-1.cs` | 152 | AICoreAgentClass<T> | A | N01 |
| `AICoreControllerClass.cs` | 90 | AICoreControllerClass | A | N01 |
| `AICoreLayerClass-1.cs` | 159 | AICoreLayerClass<T> | A | N01 |
| `AICoreStrategyAbstractClass-1.cs` | 245 | AICoreStrategyAbstractClass<T> | A | N01 |
| `BaseBrain.cs` | 119 | BaseBrain | A | N01 |
| `BaseLogicLayerAbstractClass.cs` | 762 | BaseLogicLayerAbstractClass | A | N01 |
| `BaseLogicLayerSimpleAbstractClass.cs` | 675 | BaseLogicLayerSimpleAbstractClass | A | N01 |
| `BotActionNodesClass.cs` | 289 | BotActionNodesClass | A | N01 |
| `BotLogicDecision.cs` | 96 | BotLogicDecision | A | N01 |
| `BotNodeAbstractClass.cs` | 13 | BotNodeAbstractClass | A | N01 |
| `GClass176-1.cs` | 18 | GClass176<T> | A | N01 |
| `GClass177-1.cs` | 14 | GClass177<T> | A | N01 |
| `GClass200-1.cs` | 56 | GClass200<T> | A | N01 |
| `GClass26.cs` | 7 | GClass26 | A | N01 |
| `GClass32.cs` | 308 | GClass32 | A | N01 |
| `GClass429.cs` | 14 | GClass429 | A | N01 |
| `StandartBotBrain.cs` | 267 | StandartBotBrain | A | N01 |
| `EFT/BotOwner.cs` | 1195 | BotOwner | E | N03 |
| `EFT/BotSpawner.cs` | 1046 | BotSpawner, Class1163, Class1164, Class1165, Class1166, Class1167, Class1168, Class1169 | E | N03 |
| `BotZone.cs` | 230 | BotZone, Class267 | E | N03 |
| `BotsClass.cs` | 299 | BotsClass, Class348, Class349 | E | N03 |
| `EFT/BotsController.cs` | 836 | BotsController, Class1152, Class1153 | E | N03 |
| `BotsGroup.cs` | 1297 | BotsGroup, BotCurrentTactic, Class272, Class273, Class274, Class275 | E | N03 |
| `AimingManager.cs` | 44 | AimingManager | F | N04b |
| `ArtilleryDangerPlace.cs` | 186 | ArtilleryDangerPlace, Class277 | F | N05b |
| `BotBoss.cs` | 336 | BotBoss | F | N05b |
| `BotDifficultySettingsClass.cs` | 681 | BotDifficultySettingsClass | F | N04a |
| `BotDogFight.cs` | 175 | BotDogFight | F | N04b |
| `BotDoorOpener.cs` | 866 | BotDoorOpener, Class184 | F | N05a |
| `BotFriendChecker.cs` | 113 | BotFriendChecker | F | N04a |
| `BotGrenadeToPortal.cs` | 141 | BotGrenadeToPortal, Struct10 | F | N05b |
| `BotHeadData.cs` | 191 | BotHeadData, EHeadState, EBotHeadDirection | F | N04a |
| `BotMedecine.cs` | 108 | BotMedecine | F | N05b |
| `BotMemoryClass.cs` | 1155 | BotMemoryClass, Class1095, Class1096 | F | N05b |
| `BotMover.cs` | 1027 | BotMover | F | N05a |
| `BotNearDoorData.cs` | 58 | BotNearDoorData | F | N05a |
| `BotNightVisionData.cs` | 254 | BotNightVisionData, Class243 | F | N04a |
| `BotRequestController.cs` | 276 | BotRequestController | F | N05b |
| `BotStandBy.cs` | 199 | BotStandBy | F | N05b |
| `BotSteering.cs` | 282 | BotSteering | F | N05a |
| `BotSuppressShoot.cs` | 103 | BotSuppressShoot | F | N04b |
| `BotTacticData.cs` | 102 | BotTacticData | F | N05b |
| `BotTalk.cs` | 239 | BotTalk | F | N05b |
| `BotTilt.cs` | 52 | BotTilt | F | N04a |
| `BotUnityEditorRunChecker.cs` | 37 | BotUnityEditorRunChecker | F | N05b |
| `BotWarnData.cs` | 46 | BotWarnData | F | N05b |
| `BotWeaponManager.cs` | 488 | BotWeaponManager | F | N04b |
| `LookSensor.cs` | 435 | LookSensor | F | N04a |
| `RecoilData.cs` | 82 | RecoilData | F | N04b |
| `ShootData.cs` | 344 | ShootData | F | N04b |
| `AITaskManager.cs` | 315 | AITaskManager, GClass607, Class284, Class285 | F2 | N04a |
| `BewareArtillery.cs` | 97 | BewareArtillery | F2 | N11 |
| `BotAmbushData.cs` | 72 | BotAmbushData | F2 | N11 |
| `BotAssaultBuildingData.cs` | 95 | BotAssaultBuildingData | F2 | N11 |
| `BotAssaultDangerArea.cs` | 73 | BotAssaultDangerArea | F2 | N11 |
| `BotAttackManager.cs` | 151 | BotAttackManager | F2 | N11 |
| `BotAvoidDangerPlaces.cs` | 76 | BotAvoidDangerPlaces | F2 | N06d |
| `BotBewareBTR.cs` | 80 | BotBewareBTR | F2 | N11 |
| `BotBewareGrenade.cs` | 328 | BotBewareGrenade, Class160, Class161, Class162 | F2 | N06d |
| `BotBewarePlantedMine.cs` | 201 | BotBewarePlantedMine | F2 | N11 |
| `BotBtrData.cs` | 70 | BotBtrData | F2 | N11 |
| `BotCalcGoal.cs` | 257 | BotCalcGoal, Class240 | F2 | N11 |
| `BotCallForHelp.cs` | 185 | BotCallForHelp | F2 | N11 |
| `BotCalledData.cs` | 207 | BotCalledData | F2 | N11 |
| `BotCoverSearchInfo.cs` | 124 | BotCoverSearchInfo | F2 | N06b |
| `BotCoversData.cs` | 568 | BotCoversData, Class178, Struct9, Class179, Class180, Class181, Class182 | F2 | N06b |
| `BotDangerArea.cs` | 83 | BotDangerArea | F2 | N06d |
| `BotDangerPointsData.cs` | 125 | BotDangerPointsData | F2 | N06d |
| `BotDeadBodyWork.cs` | 572 | BotDeadBodyWork, ELookState, Class183 | F2 | N12 |
| `BotEatDrinkData.cs` | 195 | BotEatDrinkData, Class260 | F2 | N12 |
| `BotEnemiesController.cs` | 251 | BotEnemiesController, Class238 | F2 | N06a |
| `BotEnemyChooser.cs` | 205 | BotEnemyChooser | F2 | N06a |
| `BotEnemyLookData.cs` | 74 | BotEnemyLookData | F2 | N06a |
| `BotExfiltrationData.cs` | 62 | BotExfiltrationData | F2 | N12 |
| `BotExternalItemsController.cs` | 48 | BotExternalItemsController | F2 | N12 |
| `BotFlashGrenade.cs` | 179 | BotFlashGrenade | F2 | N11 |
| `BotFollower.cs` | 262 | BotFollower | F2 | N12 |
| `BotFriendlyTilt.cs` | 189 | BotFriendlyTilt, Class261 | F2 | N11 |
| `BotGameEventsData.cs` | 18 | BotGameEventsData | F2 | N12 |
| `BotGesture.cs` | 152 | BotGesture, Class262 | F2 | N12 |
| `BotGiftData.cs` | 169 | BotGiftData | F2 | N12 |
| `BotGoToPointData.cs` | 103 | BotGoToPointData | F2 | N12 |
| `BotHealAnotherTarget.cs` | 84 | BotHealAnotherTarget | F2 | N12 |
| `BotHealingBySomebody.cs` | 36 | BotHealingBySomebody | F2 | N12 |
| `BotHearingSensor.cs` | 264 | BotHearingSensor, Class286 | F2 | N06a |
| `BotItemDropper.cs` | 111 | BotItemDropper | F2 | N12 |
| `BotItemTaker.cs` | 463 | BotItemTaker, Class264, Class265 | F2 | N12 |
| `BotLay.cs` | 280 | BotLay | F2 | N06d |
| `BotLeaveData.cs` | 176 | BotLeaveData | F2 | N12 |
| `BotLight.cs` | 193 | BotLight | F2 | N04b |
| `BotLootOpener.cs` | 53 | BotLootOpener | F2 | N12 |
| `BotLoyaltyData.cs` | 49 | BotLoyaltyData | F2 | N12 |
| `BotMagazineChecker.cs` | 23 | BotMagazineChecker | F2 | N12 |
| `BotMinesData.cs` | 390 | BotMinesData, Class186, Class187, Class188 | F2 | N11 |
| `BotMinesRealtimePlaceFinder.cs` | 73 | BotMinesRealtimePlaceFinder | F2 | N11 |
| `BotMoveToEnemyData.cs` | 138 | BotMoveToEnemyData | F2 | N06d |
| `BotNavMeshCutterController.cs` | 30 | BotNavMeshCutterController | F2 | N11 |
| `BotNeutralsCheskData.cs` | 84 | BotNeutralsCheskData | F2 | N11 |
| `BotPathFinderClass.cs` | 666 | BotPathFinderClass, Struct15, Struct16 | F2 | N06c |
| `BotPeaceHardAim.cs` | 133 | BotPeaceHardAim | F2 | N12 |
| `BotPeaceLook.cs` | 104 | BotPeaceLook | F2 | N12 |
| `BotPeacefulActions.cs` | 236 | BotPeacefulActions, Class263 | F2 | N12 |
| `BotPersonalStats.cs` | 394 | BotPersonalStats | F2 | N12 |
| `BotPlanDropItem.cs` | 139 | BotPlanDropItem, Class266 | F2 | N12 |
| `BotPlayerFollowData.cs` | 235 | BotPlayerFollowData | F2 | N12 |
| `BotPriorityAxeTarget.cs` | 212 | BotPriorityAxeTarget, Class250 | F2 | N12 |
| `BotRandomPlanItemDropper.cs` | 100 | BotRandomPlanItemDropper | F2 | N12 |
| `BotReceiver.cs` | 322 | BotReceiver | F2 | N11 |
| `BotRun.cs` | 299 | BotRun, Class189 | F2 | N06d |
| `BotSearchData.cs` | 242 | BotSearchData | F2 | N06d |
| `BotSecondWeaponData.cs` | 161 | BotSecondWeaponData | F2 | N11 |
| `BotShootFromPlace.cs` | 35 | BotShootFromPlace | F2 | N11 |
| `BotSmokeGrenade.cs` | 143 | BotSmokeGrenade | F2 | N11 |
| `BotSuppressGrenade.cs` | 76 | BotSuppressGrenade | F2 | N11 |
| `BotSuppressStationary.cs` | 98 | BotSuppressStationary | F2 | N11 |
| `BotTurnAwayLight.cs` | 110 | BotTurnAwayLight, Class244 | F2 | N11 |
| `BotVoxelesPersonalData.cs` | 132 | BotVoxelesPersonalData | F2 | N11 |
| `CoverPointMaster.cs` | 266 | CoverPointMaster, GStruct10, Class110 | F2 | N06b |
| `DeadBodyData.cs` | 76 | DeadBodyData | F2 | N12 |
| `DecisionQueue.cs` | 41 | DecisionQueue | F2 | N11 |
| `EnemyInfo.cs` | 1035 | EnemyInfo | F2 | N06a |
| `LookData.cs` | 248 | LookData | F2 | N11 |
| `BossKnightBrainClass.cs` | 81 | BossKnightBrainClass | B | N09 |
| `BossKojaniyBrainClass.cs` | 79 | BossKojaniyBrainClass | B | N09 |
| `ExUsecBrainClass.cs` | 461 | ExUsecBrainClass, Class233, Class234 | B | N09 |
| `GClass310.cs` | 93 | GClass310 | B | N09 |
| `GClass311.cs` | 94 | GClass311 | B | N09 |
| `GClass312.cs` | 46 | GClass312 | B | N09 |
| `GClass313.cs` | 44 | GClass313 | B | N09 |
| `GClass314.cs` | 56 | GClass314 | B | N09 |
| `GClass315.cs` | 101 | GClass315 | B | N09 |
| `GClass316.cs` | 138 | GClass316, Class231 | B | N09 |
| `GClass317.cs` | 80 | GClass317 | B | N09 |
| `GClass318.cs` | 72 | GClass318 | B | N09 |
| `GClass319.cs` | 61 | GClass319 | B | N09 |
| `GClass320.cs` | 36 | GClass320 | B | N09 |
| `GClass321.cs` | 56 | GClass321 | B | N09 |
| `GClass322.cs` | 83 | GClass322 | B | N09 |
| `GClass324.cs` | 204 | GClass324, Class232 | B | N09 |
| `GClass325.cs` | 39 | GClass325 | B | N09 |
| `GClass329.cs` | 61 | GClass329 | B | N09 |
| `GClass330.cs` | 71 | GClass330 | B | N09 |
| `GClass331.cs` | 79 | GClass331 | B | N09 |
| `GClass332.cs` | 71 | GClass332 | B | N09 |
| `GClass333.cs` | 95 | GClass333 | B | N09 |
| `GClass334.cs` | 66 | GClass334 | B | N09 |
| `GClass335.cs` | 56 | GClass335 | B | N09 |
| `GClass336.cs` | 117 | GClass336 | B | N09 |
| `GClass338.cs` | 59 | GClass338 | B | N09 |
| `GClass339.cs` | 120 | GClass339 | B | N09 |
| `GClass340.cs` | 103 | GClass340 | B | N09 |
| `GClass341.cs` | 202 | GClass341 | B | N09 |
| `GClass342.cs` | 49 | GClass342 | B | N09 |
| `GClass343.cs` | 134 | GClass343, Class235 | B | N09 |
| `GClass344.cs` | 122 | GClass344 | B | N09 |
| `GClass345.cs` | 95 | GClass345 | B | N09 |
| `GClass346.cs` | 46 | GClass346 | B | N09 |
| `GClass347.cs` | 76 | GClass347 | B | N09 |
| `GClass348.cs` | 120 | GClass348 | B | N09 |
| `GClass349.cs` | 106 | GClass349 | B | N09 |
| `GClass350.cs` | 120 | GClass350 | B | N09 |
| `GClass351.cs` | 45 | GClass351 | B | N09 |
| `GClass352.cs` | 71 | GClass352 | B | N09 |
| `GClass353.cs` | 49 | GClass353 | B | N09 |
| `GClass354.cs` | 101 | GClass354 | B | N09 |
| `GClass355.cs` | 128 | GClass355 | B | N09 |
| `GClass357.cs` | 67 | GClass357 | B | N09 |
| `GClass360.cs` | 354 | GClass360, Class237 | B | N09 |
| `GClass361.cs` | 133 | GClass361 | B | N09 |
| `GClass362.cs` | 172 | GClass362, Class236 | B | N09 |
| `GClass363.cs` | 65 | GClass363 | B | N09 |
| `GClass364.cs` | 60 | GClass364 | B | N09 |
| `Class100.cs` | 137 | Class100 | C | N16 |
| `Class101.cs` | 183 | Class101 | C | N16 |
| `Class102.cs` | 101 | Class102 | C | N16 |
| `Class103.cs` | 104 | Class103 | C | N08 |
| `Class105.cs` | 93 | Class105 | C | N07b |
| `Class99.cs` | 119 | Class99 | C | N08 |
| `GClass100.cs` | 66 | GClass100 | C | N14 |
| `GClass101.cs` | 25 | GClass101 | C | N14 |
| `GClass104.cs` | 87 | GClass104 | C | N14 |
| `GClass105.cs` | 101 | GClass105 | C | N14 |
| `GClass106.cs` | 56 | GClass106 | C | N14 |
| `GClass110.cs` | 410 | GClass110 | C | N15 |
| `GClass111.cs` | 176 | GClass111 | C | N15 |
| `GClass112.cs` | 393 | GClass112 | C | N15 |
| `GClass113.cs` | 28 | GClass113 | C | N15 |
| `GClass114.cs` | 151 | GClass114 | C | N15 |
| `GClass115.cs` | 226 | GClass115 | C | N15 |
| `GClass116.cs` | 91 | GClass116 | C | N15 |
| `GClass117.cs` | 612 | GClass117, Class221 | C | N08 |
| `GClass118.cs` | 153 | GClass118 | C | N07b |
| `GClass119.cs` | 47 | GClass119 | C | N08 |
| `GClass121.cs` | 137 | GClass121 | C | N14 |
| `GClass123.cs` | 260 | GClass123, Class223 | C | N14 |
| `GClass124.cs` | 214 | GClass124, Class224 | C | N14 |
| `GClass126.cs` | 133 | GClass126 | C | N14 |
| `GClass127.cs` | 377 | GClass127, Class222 | C | N14 |
| `GClass128.cs` | 200 | GClass128 | C | N14 |
| `GClass129.cs` | 234 | GClass129 | C | N14 |
| `GClass130.cs` | 338 | GClass130 | C | N14 |
| `GClass131.cs` | 201 | GClass131 | C | N14 |
| `GClass132.cs` | 75 | GClass132 | C | N08 |
| `GClass133.cs` | 330 | GClass133 | C | N08 |
| `GClass135.cs` | 331 | GClass135 | C | N14 |
| `GClass136.cs` | 120 | GClass136 | C | N16 |
| `GClass138.cs` | 103 | GClass138 | C | N16 |
| `GClass139.cs` | 240 | GClass139 | C | N08 |
| `GClass140.cs` | 25 | GClass140 | C | N16 |
| `GClass141.cs` | 495 | GClass141 | C | N07a |
| `GClass142.cs` | 534 | GClass142 | C | N07a |
| `GClass143.cs` | 31 | GClass143 | C | N14 |
| `GClass144.cs` | 157 | GClass144 | C | N14 |
| `GClass145.cs` | 495 | GClass145 | C | N07a |
| `GClass147.cs` | 84 | GClass147 | C | N14 |
| `GClass148.cs` | 83 | GClass148 | C | N14 |
| `GClass149.cs` | 93 | GClass149 | C | N14 |
| `GClass151.cs` | 156 | GClass151 | C | N16 |
| `GClass152.cs` | 273 | GClass152 | C | N16 |
| `GClass153.cs` | 556 | GClass153 | C | N16 |
| `GClass154.cs` | 135 | GClass154 | C | N16 |
| `GClass155.cs` | 277 | GClass155 | C | N16 |
| `GClass156.cs` | 459 | GClass156 | C | N13 |
| `GClass159.cs` | 543 | GClass159 | C | N13 |
| `GClass160.cs` | 185 | GClass160 | C | N13 |
| `GClass161.cs` | 919 | GClass161, Class226 | C | N13 |
| `GClass162.cs` | 957 | GClass162, ETagillaBattleLogic, Class227 | C | N13 |
| `GClass163.cs` | 130 | GClass163 | C | N13 |
| `GClass164.cs` | 60 | GClass164 | C | N16 |
| `GClass165.cs` | 60 | GClass165 | C | N16 |
| `GClass166.cs` | 35 | GClass166 | C | N08 |
| `GClass169.cs` | 79 | GClass169 | C | N15 |
| `GClass170.cs` | 278 | GClass170, Class229 | C | N15 |
| `GClass171.cs` | 104 | GClass171 | C | N15 |
| `GClass172.cs` | 216 | GClass172, Class230 | C | N15 |
| `GClass173.cs` | 112 | GClass173 | C | N15 |
| `GClass174.cs` | 34 | GClass174 | C | N08 |
| `GClass39.cs` | 343 | GClass39 | C | N07a |
| `GClass40.cs` | 125 | GClass40 | C | N07b |
| `GClass41.cs` | 199 | GClass41 | C | N07a |
| `GClass42.cs` | 81 | GClass42 | C | N13 |
| `GClass43.cs` | 310 | GClass43 | C | N13 |
| `GClass45.cs` | 115 | GClass45 | C | N07a |
| `GClass46.cs` | 206 | GClass46 | C | N08 |
| `GClass47.cs` | 19 | GClass47 | C | N13 |
| `GClass48.cs` | 621 | GClass48 | C | N07b |
| `GClass49.cs` | 76 | GClass49, Class211 | C | N14 |
| `GClass52.cs` | 145 | GClass52 | C | N16 |
| `GClass53.cs` | 154 | GClass53 | C | N16 |
| `GClass54.cs` | 15 | GClass54 | C | N14 |
| `GClass56.cs` | 173 | GClass56 | C | N14 |
| `GClass57.cs` | 148 | GClass57 | C | N14 |
| `GClass58.cs` | 212 | GClass58 | C | N16 |
| `GClass59.cs` | 51 | GClass59 | C | N14 |
| `GClass60.cs` | 71 | GClass60 | C | N14 |
| `GClass61.cs` | 26 | GClass61 | C | N16 |
| `GClass62.cs` | 704 | GClass62, Class213 | C | N13 |
| `GClass63.cs` | 302 | GClass63 | C | N13 |
| `GClass64.cs` | 34 | GClass64 | C | N14 |
| `GClass66.cs` | 141 | GClass66 | C | N14 |
| `GClass67.cs` | 266 | GClass67 | C | N14 |
| `GClass68.cs` | 39 | GClass68 | C | N14 |
| `GClass69.cs` | 50 | GClass69 | C | N16 |
| `GClass71.cs` | 260 | GClass71 | C | N16 |
| `GClass72.cs` | 87 | GClass72 | C | N16 |
| `GClass73.cs` | 60 | GClass73 | C | N16 |
| `GClass74.cs` | 134 | GClass74, Class214 | C | N16 |
| `GClass75.cs` | 90 | GClass75 | C | N08 |
| `GClass77.cs` | 331 | GClass77 | C | N13 |
| `GClass78.cs` | 236 | GClass78 | C | N13 |
| `GClass79.cs` | 358 | GClass79, Class215 | C | N13 |
| `GClass80.cs` | 1561 | GClass80 | C | N13 |
| `GClass81.cs` | 171 | GClass81 | C | N07b |
| `GClass82.cs` | 164 | GClass82, Class212 | C | N16 |
| `GClass83.cs` | 99 | GClass83 | C | N08 |
| `GClass84.cs` | 266 | GClass84 | C | N07b |
| `GClass85.cs` | 25 | GClass85 | C | N16 |
| `GClass86.cs` | 137 | GClass86 | C | N08 |
| `GClass87.cs` | 511 | GClass87 | C | N07b |
| `GClass88.cs` | 28 | GClass88 | C | N07b |
| `GClass89.cs` | 64 | GClass89 | C | N15 |
| `GClass90.cs` | 137 | GClass90 | C | N14 |
| `GClass91.cs` | 92 | GClass91 | C | N14 |
| `GClass92.cs` | 25 | GClass92 | C | N15 |
| `GClass93.cs` | 134 | GClass93, Class217 | C | N15 |
| `GClass94.cs` | 267 | GClass94, Class218 | C | N15 |
| `GClass96.cs` | 75 | GClass96 | C | N16 |
| `GClass97.cs` | 99 | GClass97, Class219 | C | N16 |
| `GClass98.cs` | 292 | GClass98, EZombieMode | C | N16 |
| `GClass99.cs` | 90 | GClass99 | C | N16 |
| `GClass185.cs` | 18 | GClass185 | D | N10 |
| `GClass188.cs` | 96 | GClass188 | D | N10 |
| `GClass191.cs` | 70 | GClass191 | D | N10 |
| `GClass192.cs` | 132 | GClass192, Class114 | D | N10 |
| `GClass193.cs` | 36 | GClass193 | D | N10 |
| `GClass194.cs` | 15 | GClass194 | D | N10 |
| `GClass195.cs` | 15 | GClass195 | D | N10 |
| `GClass196.cs` | 15 | GClass196 | D | N10 |
| `GClass197.cs` | 37 | GClass197 | D | N10 |
| `GClass198.cs` | 100 | GClass198 | D | N10 |
| `GClass201.cs` | 83 | GClass201 | D | N10 |
| `GClass202.cs` | 16 | GClass202 | D | N10 |
| `GClass203.cs` | 49 | GClass203 | D | N10 |
| `GClass204.cs` | 16 | GClass204 | D | N10 |
| `GClass205.cs` | 181 | GClass205, Class115, Class116 | D | N10 |
| `GClass206.cs` | 37 | GClass206 | D | N10 |
| `GClass207.cs` | 46 | GClass207 | D | N10 |
| `GClass209.cs` | 38 | GClass209 | D | N10 |
| `GClass210.cs` | 16 | GClass210 | D | N10 |
| `GClass212.cs` | 87 | GClass212 | D | N10 |
| `GClass215.cs` | 69 | GClass215 | D | N10 |
| `GClass219.cs` | 21 | GClass219 | D | N10 |
| `GClass223.cs` | 74 | GClass223 | D | N10 |
| `GClass225.cs` | 37 | GClass225 | D | N10 |
| `GClass226.cs` | 38 | GClass226 | D | N10 |
| `GClass227.cs` | 38 | GClass227 | D | N10 |
| `GClass228.cs` | 53 | GClass228 | D | N10 |
| `GClass229.cs` | 12 | GClass229 | D | N10 |
| `GClass230.cs` | 16 | GClass230 | D | N10 |
| `GClass231.cs` | 16 | GClass231 | D | N10 |
| `GClass232.cs` | 16 | GClass232 | D | N10 |
| `GClass234.cs` | 35 | GClass234 | D | N10 |
| `GClass235.cs` | 16 | GClass235 | D | N10 |
| `GClass238.cs` | 50 | GClass238 | D | N10 |
| `GClass239.cs` | 48 | GClass239 | D | N10 |
| `GClass240.cs` | 145 | GClass240 | D | N10 |
| `GClass241.cs` | 68 | GClass241 | D | N10 |
| `GClass242.cs` | 18 | GClass242 | D | N10 |
| `GClass243.cs` | 17 | GClass243 | D | N10 |
| `GClass244.cs` | 64 | GClass244 | D | N10 |
| `GClass245.cs` | 46 | GClass245 | D | N10 |
| `GClass246.cs` | 16 | GClass246 | D | N10 |
| `GClass247.cs` | 77 | GClass247 | D | N10 |
| `GClass248.cs` | 30 | GClass248 | D | N10 |
| `GClass250.cs` | 27 | GClass250 | D | N10 |
| `GClass252.cs` | 45 | GClass252 | D | N10 |
| `GClass253.cs` | 176 | GClass253 | D | N10 |
| `GClass254.cs` | 75 | GClass254 | D | N10 |
| `GClass255.cs` | 92 | GClass255 | D | N10 |
| `GClass256.cs` | 77 | GClass256 | D | N10 |
| `GClass257.cs` | 90 | GClass257 | D | N10 |
| `GClass258.cs` | 23 | GClass258 | D | N10 |
| `GClass259.cs` | 29 | GClass259 | D | N10 |
| `GClass260.cs` | 26 | GClass260 | D | N10 |
| `GClass261.cs` | 15 | GClass261 | D | N10 |
| `GClass262.cs` | 15 | GClass262 | D | N10 |
| `GClass263.cs` | 26 | GClass263 | D | N10 |
| `GClass264.cs` | 15 | GClass264 | D | N10 |
| `GClass265.cs` | 15 | GClass265 | D | N10 |
| `GClass266.cs` | 15 | GClass266 | D | N10 |
| `GClass267.cs` | 15 | GClass267 | D | N10 |
| `GClass268.cs` | 15 | GClass268 | D | N10 |
| `GClass271.cs` | 15 | GClass271 | D | N10 |
| `GClass272.cs` | 27 | GClass272 | D | N10 |
| `GClass273.cs` | 15 | GClass273 | D | N10 |
| `GClass276.cs` | 207 | GClass276 | D | N10 |
| `GClass277.cs` | 346 | GClass277 | D | N10 |
| `GClass278.cs` | 128 | GClass278 | D | N10 |
| `GClass280.cs` | 40 | GClass280 | D | N10 |
| `GClass281.cs` | 231 | GClass281 | D | N10 |
| `GClass282.cs` | 15 | GClass282 | D | N10 |
| `GClass283.cs` | 18 | GClass283 | D | N10 |
| `GClass284.cs` | 31 | GClass284 | D | N10 |
| `GClass286.cs` | 69 | GClass286 | D | N10 |
| `GClass287.cs` | 105 | GClass287 | D | N10 |
| `GClass288.cs` | 18 | GClass288 | D | N10 |
| `GClass289.cs` | 71 | GClass289 | D | N10 |
| `GClass291.cs` | 31 | GClass291 | D | N10 |
| `GClass292.cs` | 15 | GClass292 | D | N10 |
| `GClass295.cs` | 43 | GClass295 | D | N10 |
| `GClass296.cs` | 173 | GClass296, Class119 | D | N10 |
| `GClass297.cs` | 54 | GClass297 | D | N10 |
| `GClass298.cs` | 53 | GClass298 | D | N10 |
| `GClass299.cs` | 128 | GClass299, Class120 | D | N10 |
| `GClass300.cs` | 22 | GClass300 | D | N10 |
| `GClass301.cs` | 36 | GClass301 | D | N10 |
| `GClass302.cs` | 16 | GClass302 | D | N10 |
| `GClass304.cs` | 105 | GClass304 | D | N10 |
| `GClass305.cs` | 160 | GClass305 | D | N10 |
| `GClass306.cs` | 26 | GClass306 | D | N10 |
| `GClass307.cs` | 25 | GClass307 | D | N10 |
| `GClass308.cs` | 79 | GClass308, Class1007 | D | N10 |
| `GClass102.cs` | 118 | GClass102 | C0 | N17 |
| `GClass103.cs` | 484 | GClass103 | C0 | N17 |
| `GClass108.cs` | 90 | GClass108 | C0 | N17 |
| `GClass109.cs` | 133 | GClass109 | C0 | N17 |
| `GClass125.cs` | 71 | GClass125 | C0 | N17 |
| `GClass146.cs` | 1018 | GClass146 | C0 | N17 |
| `GClass150.cs` | 42 | GClass150 | C0 | N17 |
| `GClass157.cs` | 64 | GClass157 | C0 | N17 |
| `GClass167.cs` | 31 | GClass167 | C0 | N17 |
| `GClass168.cs` | 226 | GClass168, Class228 | C0 | N17 |
| `GClass178.cs` | 111 | GClass178 | C0 | N02 |
| `GClass208.cs` | 216 | GClass208, Class117 | C0 | N02 |
| `GClass222.cs` | 51 | GClass222 | C0 | N02 |
| `GClass224.cs` | 50 | GClass224 | C0 | N02 |
| `GClass236.cs` | 598 | GClass236, Class118 | C0 | N02 |
| `GClass38.cs` | 44 | GClass38 | C0 | N02 |
| `GClass50.cs` | 73 | GClass50, Class210 | C0 | N17 |
| `GClass51.cs` | 210 | GClass51 | C0 | N17 |
| `GClass55.cs` | 81 | GClass55 | C0 | N17 |
| `GClass65.cs` | 55 | GClass65 | C0 | N17 |
| `GClass76.cs` | 183 | GClass76 | C0 | N17 |
| `GClass95.cs` | 35 | GClass95 | C0 | N17 |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `AICoreActionEndStruct.cs:2` | struct | `AICoreActionEndStruct` | public |  | N01 |
| `AICoreActionResultStruct-2.cs:2` | struct | `AICoreActionResultStruct<T, U>` | public |  | N01 |
| `AICoreAgentClass-1.cs:6` | class | `AICoreAgentClass<T>` | public | GClass32 | N01 |
| `AICoreControllerClass.cs:5` | class | `AICoreControllerClass` | public |  | N01 |
| `AICoreLayerClass-1.cs:6` | class | `AICoreLayerClass<T>` | public abstract |  | N01 |
| `AICoreStrategyAbstractClass-1.cs:8` | class | `AICoreStrategyAbstractClass<T>` | public abstract |  | N01 |
| `BaseBrain.cs:5` | class | `BaseBrain` | public abstract | global::AICoreStrategyAbstractClass<BotLogicDecision> | N01 |
| `BaseLogicLayerAbstractClass.cs:6` | class | `BaseLogicLayerAbstractClass` | public abstract | global::AICoreLayerClass<BotLogicDecision> | N01 |
| `BaseLogicLayerSimpleAbstractClass.cs:7` | class | `BaseLogicLayerSimpleAbstractClass` | public abstract | BaseLogicLayerAbstractClass | N01 |
| `BotActionNodesClass.cs:7` | class | `BotActionNodesClass` | public |  | N01 |
| `BotLogicDecision.cs:1` | enum | `BotLogicDecision` | public |  | N01 |
| `BotNodeAbstractClass.cs:2` | class | `BotNodeAbstractClass` | public abstract |  | N01 |
| `GClass176-1.cs:2` | class | `GClass176<T>` | public abstract | BotNodeAbstractClass | N01 |
| `GClass177-1.cs:5` | class | `GClass177<T>` | public abstract | GClass176<T> | N01 |
| `GClass200-1.cs:5` | class | `GClass200<T>` | public abstract | GClass177<T> | N01 |
| `GClass26.cs:2` | class | `GClass26` | public abstract |  | N01 |
| `GClass32.cs:6` | class | `GClass32` | public abstract |  | N01 |
| `GClass429.cs:5` | class | `GClass429` | public abstract |  | N01 |
| `StandartBotBrain.cs:5` | class | `StandartBotBrain` | public | GClass429 | N01 |
| `EFT/BotOwner.cs:14` | class | `BotOwner` | public | MonoBehaviour, IPlayer | N03 |
| `EFT/BotSpawner.cs:16` | class | `BotSpawner` | public abstract | GInterface22 | N03 |
| `EFT/BotSpawner.cs:20` | class | `Class1163` | public |  | N03 |
| `EFT/BotSpawner.cs:33` | class | `Class1164` | public |  | N03 |
| `EFT/BotSpawner.cs:52` | class | `Class1165` | public |  | N03 |
| `EFT/BotSpawner.cs:67` | class | `Class1166` | public |  | N03 |
| `EFT/BotSpawner.cs:83` | class | `Class1167` | public |  | N03 |
| `EFT/BotSpawner.cs:94` | class | `Class1168` | public |  | N03 |
| `EFT/BotSpawner.cs:105` | class | `Class1169` | public |  | N03 |
| `BotZone.cs:11` | class | `BotZone` | public | MonoBehaviour | N03 |
| `BotZone.cs:15` | class | `Class267` | public |  | N03 |
| `BotsClass.cs:9` | class | `BotsClass` | public |  | N03 |
| `BotsClass.cs:12` | class | `Class348` | public |  | N03 |
| `BotsClass.cs:23` | class | `Class349` | public |  | N03 |
| `EFT/BotsController.cs:16` | class | `BotsController` | public | IZones | N03 |
| `EFT/BotsController.cs:20` | class | `Class1152` | public |  | N03 |
| `EFT/BotsController.cs:40` | class | `Class1153` | public |  | N03 |
| `BotsGroup.cs:14` | class | `BotsGroup` | public |  | N03 |
| `BotsGroup.cs:16` | enum | `BotCurrentTactic` | public |  | N03 |
| `BotsGroup.cs:25` | class | `Class272` | public |  | N03 |
| `BotsGroup.cs:84` | class | `Class273` | public |  | N03 |
| `BotsGroup.cs:97` | class | `Class274` | public |  | N03 |
| `BotsGroup.cs:115` | class | `Class275` | public |  | N03 |
| `AimingManager.cs:6` | class | `AimingManager` | public | GClass429 | N04b |
| `ArtilleryDangerPlace.cs:8` | class | `ArtilleryDangerPlace` | public | GClass429 | N05b |
| `ArtilleryDangerPlace.cs:12` | class | `Class277` | public |  | N05b |
| `BotBoss.cs:7` | class | `BotBoss` | public | GClass429, IBossToFollow | N05b |
| `BotDifficultySettingsClass.cs:10` | class | `BotDifficultySettingsClass` | public |  | N04a |
| `BotDogFight.cs:7` | class | `BotDogFight` | public | GClass429 | N04b |
| `BotDoorOpener.cs:8` | class | `BotDoorOpener` | public |  | N05a |
| `BotDoorOpener.cs:11` | class | `Class184` | public |  | N05a |
| `BotFriendChecker.cs:6` | class | `BotFriendChecker` | public | GClass429 | N04a |
| `BotGrenadeToPortal.cs:8` | class | `BotGrenadeToPortal` | public | GClass429(owner) | N05b |
| `BotGrenadeToPortal.cs:12` | struct | `Struct10` | public |  | N05b |
| `BotHeadData.cs:6` | class | `BotHeadData` | public | GClass429 | N04a |
| `BotHeadData.cs:8` | enum | `EHeadState` | public |  | N04a |
| `BotHeadData.cs:15` | enum | `EBotHeadDirection` | public |  | N04a |
| `BotMedecine.cs:6` | class | `BotMedecine` | public | GClass429 | N05b |
| `BotMemoryClass.cs:13` | class | `BotMemoryClass` | public |  | N05b |
| `BotMemoryClass.cs:16` | class | `Class1095` | public |  | N05b |
| `BotMemoryClass.cs:29` | class | `Class1096` | public |  | N05b |
| `BotMover.cs:8` | class | `BotMover` | public abstract | GClass429 | N05a |
| `BotNearDoorData.cs:7` | class | `BotNearDoorData` | public | GClass429(owner) | N05a |
| `BotNightVisionData.cs:12` | class | `BotNightVisionData` | public | GClass429 | N04a |
| `BotNightVisionData.cs:15` | class | `Class243` | public |  | N04a |
| `BotRequestController.cs:9` | class | `BotRequestController` | public |  | N05b |
| `BotStandBy.cs:7` | class | `BotStandBy` | public | GClass429 | N05b |
| `BotSteering.cs:6` | class | `BotSteering` | public | GClass429 | N05a |
| `BotSuppressShoot.cs:7` | class | `BotSuppressShoot` | public | GClass519 | N04b |
| `BotTacticData.cs:5` | class | `BotTacticData` | public | GClass429 | N05b |
| `BotTalk.cs:6` | class | `BotTalk` | public | GClass429 | N05b |
| `BotTilt.cs:5` | class | `BotTilt` | public | GClass429 | N04a |
| `BotUnityEditorRunChecker.cs:7` | class | `BotUnityEditorRunChecker` | public | GClass429(owner) | N05b |
| `BotWarnData.cs:5` | class | `BotWarnData` | public | GClass429 | N05b |
| `BotWeaponManager.cs:10` | class | `BotWeaponManager` | public | GClass429 | N04b |
| `LookSensor.cs:8` | class | `LookSensor` | public | GInterface13 | N04a |
| `RecoilData.cs:5` | class | `RecoilData` | public |  | N04b |
| `ShootData.cs:7` | class | `ShootData` | public |  | N04b |
| `AITaskManager.cs:6` | class | `AITaskManager` | public |  | N04a |
| `AITaskManager.cs:8` | class | `GClass607` | public |  | N04a |
| `AITaskManager.cs:41` | class | `Class284` | public |  | N04a |
| `AITaskManager.cs:43` | class | `Class285` | public |  | N04a |
| `BewareArtillery.cs:6` | class | `BewareArtillery` | public | GClass429 | N11 |
| `BotAmbushData.cs:5` | class | `BotAmbushData` | public | GClass429 | N11 |
| `BotAssaultBuildingData.cs:5` | class | `BotAssaultBuildingData` | public | GClass429(owner) | N11 |
| `BotAssaultDangerArea.cs:5` | class | `BotAssaultDangerArea` | public | GClass429 | N11 |
| `BotAttackManager.cs:6` | class | `BotAttackManager` | public |  | N11 |
| `BotAvoidDangerPlaces.cs:6` | class | `BotAvoidDangerPlaces` | public | GClass429 | N06d |
| `BotBewareBTR.cs:6` | class | `BotBewareBTR` | public | GClass429 | N11 |
| `BotBewareGrenade.cs:7` | class | `BotBewareGrenade` | public | GClass429(owner) | N06d |
| `BotBewareGrenade.cs:10` | class | `Class160` | public |  | N06d |
| `BotBewareGrenade.cs:29` | class | `Class161` | public |  | N06d |
| `BotBewareGrenade.cs:44` | class | `Class162` | public |  | N06d |
| `BotBewarePlantedMine.cs:8` | class | `BotBewarePlantedMine` | public | GClass429 | N11 |
| `BotBtrData.cs:5` | class | `BotBtrData` | public | GClass429 | N11 |
| `BotCalcGoal.cs:8` | class | `BotCalcGoal` | public | GClass429 | N11 |
| `BotCalcGoal.cs:11` | class | `Class240` | public |  | N11 |
| `BotCallForHelp.cs:5` | class | `BotCallForHelp` | public | GClass429 | N11 |
| `BotCalledData.cs:5` | class | `BotCalledData` | public | GClass429 | N11 |
| `BotCoverSearchInfo.cs:6` | class | `BotCoverSearchInfo` | public | GClass429, IBot | N06b |
| `BotCoversData.cs:9` | class | `BotCoversData` | public | GClass429, ICoversData | N06b |
| `BotCoversData.cs:12` | class | `Class178` | public |  | N06b |
| `BotCoversData.cs:35` | struct | `Struct9` | public |  | N06b |
| `BotCoversData.cs:47` | class | `Class179` | public |  | N06b |
| `BotCoversData.cs:92` | class | `Class180` | public |  | N06b |
| `BotCoversData.cs:137` | class | `Class181` | public |  | N06b |
| `BotCoversData.cs:170` | class | `Class182` | public |  | N06b |
| `BotDangerArea.cs:6` | class | `BotDangerArea` | public | GClass429(owner) | N06d |
| `BotDangerPointsData.cs:6` | class | `BotDangerPointsData` | public | GClass429 | N06d |
| `BotDeadBodyWork.cs:11` | class | `BotDeadBodyWork` | public | GClass429 | N12 |
| `BotDeadBodyWork.cs:13` | enum | `ELookState` | public |  | N12 |
| `BotDeadBodyWork.cs:27` | class | `Class183` | public |  | N12 |
| `BotEatDrinkData.cs:9` | class | `BotEatDrinkData` | public | GClass429 | N12 |
| `BotEatDrinkData.cs:12` | class | `Class260` | public |  | N12 |
| `BotEnemiesController.cs:9` | class | `BotEnemiesController` | public | GClass429 | N06a |
| `BotEnemiesController.cs:13` | class | `Class238` | public |  | N06a |
| `BotEnemyChooser.cs:7` | class | `BotEnemyChooser` | public | GClass429 | N06a |
| `BotEnemyLookData.cs:5` | class | `BotEnemyLookData` | public | GClass429 | N06a |
| `BotExfiltrationData.cs:5` | class | `BotExfiltrationData` | public | GClass429 | N12 |
| `BotExternalItemsController.cs:6` | class | `BotExternalItemsController` | public | GClass429(owner) | N12 |
| `BotFlashGrenade.cs:5` | class | `BotFlashGrenade` | public | GClass429 | N11 |
| `BotFollower.cs:7` | class | `BotFollower` | public | GClass429 | N12 |
| `BotFriendlyTilt.cs:7` | class | `BotFriendlyTilt` | public | GClass429(owner) | N11 |
| `BotFriendlyTilt.cs:9` | class | `Class261` | public |  | N11 |
| `BotGameEventsData.cs:4` | class | `BotGameEventsData` | public | GClass429 | N12 |
| `BotGesture.cs:8` | class | `BotGesture` | public | GClass429(owner) | N12 |
| `BotGesture.cs:11` | class | `Class262` | public |  | N12 |
| `BotGiftData.cs:8` | class | `BotGiftData` | public | GClass429 | N12 |
| `BotGoToPointData.cs:6` | class | `BotGoToPointData` | public | GClass429 | N12 |
| `BotHealAnotherTarget.cs:6` | class | `BotHealAnotherTarget` | public | GClass429 | N12 |
| `BotHealingBySomebody.cs:5` | class | `BotHealingBySomebody` | public | GClass429 | N12 |
| `BotHearingSensor.cs:7` | class | `BotHearingSensor` | public |  | N06a |
| `BotHearingSensor.cs:10` | class | `Class286` | public |  | N06a |
| `BotItemDropper.cs:9` | class | `BotItemDropper` | public | GClass429 | N12 |
| `BotItemTaker.cs:12` | class | `BotItemTaker` | public | GClass429 | N12 |
| `BotItemTaker.cs:15` | class | `Class264` | public |  | N12 |
| `BotItemTaker.cs:70` | class | `Class265` | public |  | N12 |
| `BotLay.cs:6` | class | `BotLay` | public | GClass429 | N06d |
| `BotLeaveData.cs:7` | class | `BotLeaveData` | public | GClass429 | N12 |
| `BotLight.cs:8` | class | `BotLight` | public | GClass429 | N04b |
| `BotLootOpener.cs:6` | class | `BotLootOpener` | public | GClass429 | N12 |
| `BotLoyaltyData.cs:5` | class | `BotLoyaltyData` | public | GClass429(owner) | N12 |
| `BotMagazineChecker.cs:5` | class | `BotMagazineChecker` | public | GClass429 | N12 |
| `BotMinesData.cs:11` | class | `BotMinesData` | public | GClass429 | N11 |
| `BotMinesData.cs:15` | class | `Class186` | public |  | N11 |
| `BotMinesData.cs:27` | class | `Class187` | public |  | N11 |
| `BotMinesData.cs:44` | class | `Class188` | public |  | N11 |
| `BotMinesRealtimePlaceFinder.cs:8` | class | `BotMinesRealtimePlaceFinder` | public | GClass429 | N11 |
| `BotMoveToEnemyData.cs:7` | class | `BotMoveToEnemyData` | public | GClass429(owner) | N06d |
| `BotNavMeshCutterController.cs:4` | class | `BotNavMeshCutterController` | public | GClass429 | N11 |
| `BotNeutralsCheskData.cs:6` | class | `BotNeutralsCheskData` | public | GClass429 | N11 |
| `BotPathFinderClass.cs:11` | class | `BotPathFinderClass` | public | GClass429 | N06c |
| `BotPathFinderClass.cs:15` | struct | `Struct15` | public |  | N06c |
| `BotPathFinderClass.cs:24` | struct | `Struct16` | public |  | N06c |
| `BotPeaceHardAim.cs:5` | class | `BotPeaceHardAim` | public | GClass429 | N12 |
| `BotPeaceLook.cs:5` | class | `BotPeaceLook` | public | GClass429 | N12 |
| `BotPeacefulActions.cs:7` | class | `BotPeacefulActions` | public | GClass429 | N12 |
| `BotPeacefulActions.cs:10` | class | `Class263` | public |  | N12 |
| `BotPersonalStats.cs:8` | class | `BotPersonalStats` | public |  | N12 |
| `BotPlanDropItem.cs:8` | class | `BotPlanDropItem` | public | GClass429 | N12 |
| `BotPlanDropItem.cs:12` | class | `Class266` | public |  | N12 |
| `BotPlayerFollowData.cs:7` | class | `BotPlayerFollowData` | public | GClass429 | N12 |
| `BotPriorityAxeTarget.cs:7` | class | `BotPriorityAxeTarget` | public | GClass429 | N12 |
| `BotPriorityAxeTarget.cs:10` | class | `Class250` | public |  | N12 |
| `BotRandomPlanItemDropper.cs:7` | class | `BotRandomPlanItemDropper` | public | GClass429(owner) | N12 |
| `BotReceiver.cs:6` | class | `BotReceiver` | public | GClass429 | N11 |
| `BotRun.cs:8` | class | `BotRun` | public | GClass429 | N06d |
| `BotRun.cs:11` | class | `Class189` | public |  | N06d |
| `BotSearchData.cs:7` | class | `BotSearchData` | public | GClass429 | N06d |
| `BotSecondWeaponData.cs:7` | class | `BotSecondWeaponData` | public | GClass429 | N11 |
| `BotShootFromPlace.cs:5` | class | `BotShootFromPlace` | public | GClass429 | N11 |
| `BotSmokeGrenade.cs:6` | class | `BotSmokeGrenade` | public | GClass429 | N11 |
| `BotSuppressGrenade.cs:7` | class | `BotSuppressGrenade` | public | GClass519 | N11 |
| `BotSuppressStationary.cs:6` | class | `BotSuppressStationary` | public | GClass429 | N11 |
| `BotTurnAwayLight.cs:7` | class | `BotTurnAwayLight` | public | GClass429 | N11 |
| `BotTurnAwayLight.cs:10` | class | `Class244` | public |  | N11 |
| `BotVoxelesPersonalData.cs:7` | class | `BotVoxelesPersonalData` | public | GClass429 | N11 |
| `CoverPointMaster.cs:9` | class | `CoverPointMaster` | public |  | N06b |
| `CoverPointMaster.cs:11` | struct | `GStruct10` | public |  | N06b |
| `CoverPointMaster.cs:19` | class | `Class110` | public |  | N06b |
| `DeadBodyData.cs:6` | class | `DeadBodyData` | public | GClass429 | N12 |
| `DecisionQueue.cs:5` | class | `DecisionQueue` | public | GClass429 | N11 |
| `EnemyInfo.cs:12` | class | `EnemyInfo` | public |  | N06a |
| `LookData.cs:5` | class | `LookData` | public | GClass429 | N11 |
| `BossKnightBrainClass.cs:5` | class | `BossKnightBrainClass` | public | GClass326 | N09 |
| `BossKojaniyBrainClass.cs:6` | class | `BossKojaniyBrainClass` | public | GClass356 | N09 |
| `ExUsecBrainClass.cs:9` | class | `ExUsecBrainClass` | public | GClass326 | N09 |
| `ExUsecBrainClass.cs:12` | class | `Class233` | public |  | N09 |
| `ExUsecBrainClass.cs:23` | class | `Class234` | public |  | N09 |
| `GClass310.cs:6` | class | `GClass310` | public | BaseBrain | N09 |
| `GClass311.cs:5` | class | `GClass311` | public | BaseBrain | N09 |
| `GClass312.cs:5` | class | `GClass312` | public | BaseBrain | N09 |
| `GClass313.cs:5` | class | `GClass313` | public | BaseBrain | N09 |
| `GClass314.cs:5` | class | `GClass314` | public | BaseBrain | N09 |
| `GClass315.cs:8` | class | `GClass315` | public | BaseBrain | N09 |
| `GClass316.cs:7` | class | `GClass316` | public | BaseBrain | N09 |
| `GClass316.cs:11` | class | `Class231` | public |  | N09 |
| `GClass317.cs:5` | class | `GClass317` | public | BaseBrain | N09 |
| `GClass318.cs:5` | class | `GClass318` | public | BaseBrain | N09 |
| `GClass319.cs:5` | class | `GClass319` | public | BaseBrain | N09 |
| `GClass320.cs:5` | class | `GClass320` | public | BaseBrain | N09 |
| `GClass321.cs:5` | class | `GClass321` | public | BaseBrain | N09 |
| `GClass322.cs:5` | class | `GClass322` | public | BaseBrain | N09 |
| `GClass324.cs:11` | class | `GClass324` | public | BaseBrain | N09 |
| `GClass324.cs:14` | class | `Class232` | public |  | N09 |
| `GClass325.cs:5` | class | `GClass325` | public | BaseBrain | N09 |
| `GClass329.cs:5` | class | `GClass329` | public | BaseBrain | N09 |
| `GClass330.cs:5` | class | `GClass330` | public | BaseBrain | N09 |
| `GClass331.cs:5` | class | `GClass331` | public | BaseBrain | N09 |
| `GClass332.cs:5` | class | `GClass332` | public | BaseBrain | N09 |
| `GClass333.cs:5` | class | `GClass333` | public | BaseBrain | N09 |
| `GClass334.cs:5` | class | `GClass334` | public | BaseBrain | N09 |
| `GClass335.cs:5` | class | `GClass335` | public | BaseBrain | N09 |
| `GClass336.cs:8` | class | `GClass336` | public | BaseBrain | N09 |
| `GClass338.cs:5` | class | `GClass338` | public | GClass337 | N09 |
| `GClass339.cs:5` | class | `GClass339` | public | GClass337 | N09 |
| `GClass340.cs:5` | class | `GClass340` | public | GClass337 | N09 |
| `GClass341.cs:7` | class | `GClass341` | public | GClass337 | N09 |
| `GClass342.cs:5` | class | `GClass342` | public | BaseBrain | N09 |
| `GClass343.cs:6` | class | `GClass343` | public | BaseBrain | N09 |
| `GClass343.cs:9` | class | `Class235` | public |  | N09 |
| `GClass344.cs:5` | class | `GClass344` | public | BaseBrain | N09 |
| `GClass345.cs:5` | class | `GClass345` | public | BaseBrain | N09 |
| `GClass346.cs:5` | class | `GClass346` | public | BaseBrain | N09 |
| `GClass347.cs:7` | class | `GClass347` | public | BaseBrain | N09 |
| `GClass348.cs:6` | class | `GClass348` | public | BaseBrain | N09 |
| `GClass349.cs:6` | class | `GClass349` | public | BaseBrain | N09 |
| `GClass350.cs:6` | class | `GClass350` | public | BaseBrain | N09 |
| `GClass351.cs:5` | class | `GClass351` | public | BaseBrain | N09 |
| `GClass352.cs:6` | class | `GClass352` | public | BaseBrain | N09 |
| `GClass353.cs:5` | class | `GClass353` | public | BaseBrain | N09 |
| `GClass354.cs:9` | class | `GClass354` | public | BaseBrain | N09 |
| `GClass355.cs:5` | class | `GClass355` | public | BaseBrain | N09 |
| `GClass357.cs:6` | class | `GClass357` | public | GClass356 | N09 |
| `GClass360.cs:7` | class | `GClass360` | public | GClass359 | N09 |
| `GClass360.cs:11` | class | `Class237` | public |  | N09 |
| `GClass361.cs:7` | class | `GClass361` | public | GClass356 | N09 |
| `GClass362.cs:8` | class | `GClass362` | public | GClass356 | N09 |
| `GClass362.cs:12` | class | `Class236` | public |  | N09 |
| `GClass363.cs:6` | class | `GClass363` | public | GClass356 | N09 |
| `GClass364.cs:5` | class | `GClass364` | public | BaseBrain | N09 |
| `Class100.cs:6` | class | `Class100` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | N16 |
| `Class101.cs:6` | class | `Class101` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `Class102.cs:6` | class | `Class102` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | N16 |
| `Class103.cs:8` | class | `Class103` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `Class105.cs:5` | class | `Class105` | public | BaseLogicLayerSimpleAbstractClass | N07b |
| `Class99.cs:6` | class | `Class99` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass100.cs:5` | class | `GClass100` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass101.cs:5` | class | `GClass101` | public | GClass100 | N14 |
| `GClass104.cs:6` | class | `GClass104` | public | GClass103 | N14 |
| `GClass105.cs:7` | class | `GClass105` | public | GClass103 | N14 |
| `GClass106.cs:4` | class | `GClass106` | public | GClass102 | N14 |
| `GClass110.cs:8` | class | `GClass110` | public | GClass109 | N15 |
| `GClass111.cs:6` | class | `GClass111` | public | GClass109 | N15 |
| `GClass112.cs:8` | class | `GClass112` | public | GClass108 | N15 |
| `GClass113.cs:5` | class | `GClass113` | public | GClass112(bot, priority) | N15 |
| `GClass114.cs:6` | class | `GClass114` | public | GClass108 | N15 |
| `GClass115.cs:6` | class | `GClass115` | public | GClass108 | N15 |
| `GClass116.cs:7` | class | `GClass116` | public | GClass108 | N15 |
| `GClass117.cs:10` | class | `GClass117` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass117.cs:14` | class | `Class221` | public |  | N08 |
| `GClass118.cs:6` | class | `GClass118` | public | BaseLogicLayerSimpleAbstractClass | N07b |
| `GClass119.cs:4` | class | `GClass119` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass121.cs:6` | class | `GClass121` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass123.cs:7` | class | `GClass123` | public | GClass122(bot, priority, avoidLayerToCheck) | N14 |
| `GClass123.cs:10` | class | `Class223` | public |  | N14 |
| `GClass124.cs:8` | class | `GClass124` | public | GClass122(bot, priority, avoidLayerToCheck) | N14 |
| `GClass124.cs:11` | class | `Class224` | public |  | N14 |
| `GClass126.cs:6` | class | `GClass126` | public | GClass125 | N14 |
| `GClass127.cs:9` | class | `GClass127` | public | GClass125 | N14 |
| `GClass127.cs:12` | class | `Class222` | public |  | N14 |
| `GClass128.cs:6` | class | `GClass128` | public | GClass125 | N14 |
| `GClass129.cs:8` | class | `GClass129` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass130.cs:7` | class | `GClass130` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass131.cs:7` | class | `GClass131` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass132.cs:4` | class | `GClass132` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass133.cs:8` | class | `GClass133` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass135.cs:6` | class | `GClass135` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass136.cs:6` | class | `GClass136` | public | GClass135 | N16 |
| `GClass138.cs:6` | class | `GClass138` | public | GClass135(bot, priority, canUseGreenPoints) | N16 |
| `GClass139.cs:4` | class | `GClass139` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass140.cs:5` | class | `GClass140` | public | GClass139 | N16 |
| `GClass141.cs:8` | class | `GClass141` | public | BaseLogicLayerSimpleAbstractClass | N07a |
| `GClass142.cs:8` | class | `GClass142` | public | BaseLogicLayerSimpleAbstractClass | N07a |
| `GClass143.cs:5` | class | `GClass143` | public | GClass142 | N14 |
| `GClass144.cs:6` | class | `GClass144` | public | GClass142 | N14 |
| `GClass145.cs:8` | class | `GClass145` | public | BaseLogicLayerSimpleAbstractClass | N07a |
| `GClass147.cs:5` | class | `GClass147` | public | GClass146 | N14 |
| `GClass148.cs:6` | class | `GClass148` | public | GClass146 | N14 |
| `GClass149.cs:6` | class | `GClass149` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | N14 |
| `GClass151.cs:6` | class | `GClass151` | public | GClass150 | N16 |
| `GClass152.cs:8` | class | `GClass152` | public | GClass150(bot, priority) | N16 |
| `GClass153.cs:9` | class | `GClass153` | public | GClass150 | N16 |
| `GClass154.cs:8` | class | `GClass154` | public | GClass150 | N16 |
| `GClass155.cs:7` | class | `GClass155` | public | GClass150 | N16 |
| `GClass156.cs:8` | class | `GClass156` | public | BaseLogicLayerSimpleAbstractClass | N13 |
| `GClass159.cs:8` | class | `GClass159` | public | GClass157 | N13 |
| `GClass160.cs:7` | class | `GClass160` | public | GClass157(bot, priority) | N13 |
| `GClass161.cs:11` | class | `GClass161` | public | GClass157 | N13 |
| `GClass161.cs:14` | class | `Class226` | public |  | N13 |
| `GClass162.cs:10` | class | `GClass162` | public | GClass157 | N13 |
| `GClass162.cs:12` | enum | `ETagillaBattleLogic` | public |  | N13 |
| `GClass162.cs:20` | class | `Class227` | public |  | N13 |
| `GClass163.cs:5` | class | `GClass163` | public | BaseLogicLayerSimpleAbstractClass | N13 |
| `GClass164.cs:6` | class | `GClass164` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass165.cs:6` | class | `GClass165` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass166.cs:4` | class | `GClass166` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass169.cs:4` | class | `GClass169` | public | GClass168 | N15 |
| `GClass170.cs:8` | class | `GClass170` | public | GClass168 | N15 |
| `GClass170.cs:11` | class | `Class229` | public |  | N15 |
| `GClass171.cs:6` | class | `GClass171` | public | GClass168 | N15 |
| `GClass172.cs:8` | class | `GClass172` | public | GClass168 | N15 |
| `GClass172.cs:12` | class | `Class230` | public |  | N15 |
| `GClass173.cs:7` | class | `GClass173` | public | GClass167(bot, priority) | N15 |
| `GClass174.cs:4` | class | `GClass174` | public | BaseLogicLayerAbstractClass | N08 |
| `GClass39.cs:8` | class | `GClass39` | public | GClass38(bot, priority) | N07a |
| `GClass40.cs:6` | class | `GClass40` | public | GClass38 | N07b |
| `GClass41.cs:6` | class | `GClass41` | public | GClass38 | N07a |
| `GClass42.cs:4` | class | `GClass42` | public | BaseLogicLayerSimpleAbstractClass | N13 |
| `GClass43.cs:6` | class | `GClass43` | public | BaseLogicLayerSimpleAbstractClass | N13 |
| `GClass45.cs:6` | class | `GClass45` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | N07a |
| `GClass46.cs:6` | class | `GClass46` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass47.cs:4` | class | `GClass47` | public | GClass46 | N13 |
| `GClass48.cs:7` | class | `GClass48` | public | BaseLogicLayerSimpleAbstractClass | N07b |
| `GClass49.cs:9` | class | `GClass49` | public | GClass48 | N14 |
| `GClass49.cs:13` | class | `Class211` | public |  | N14 |
| `GClass52.cs:8` | class | `GClass52` | public | GClass51 | N16 |
| `GClass53.cs:8` | class | `GClass53` | public | GClass51 | N16 |
| `GClass54.cs:4` | class | `GClass54` | public | GClass53 | N14 |
| `GClass56.cs:6` | class | `GClass56` | public | GClass55 | N14 |
| `GClass57.cs:6` | class | `GClass57` | public | GClass55 | N14 |
| `GClass58.cs:6` | class | `GClass58` | public | GClass55 | N16 |
| `GClass59.cs:4` | class | `GClass59` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass60.cs:5` | class | `GClass60` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass61.cs:4` | class | `GClass61` | public | GClass60 | N16 |
| `GClass62.cs:11` | class | `GClass62` | public | BaseLogicLayerSimpleAbstractClass | N13 |
| `GClass62.cs:14` | class | `Class213` | public |  | N13 |
| `GClass63.cs:12` | class | `GClass63` | public | GClass62 | N13 |
| `GClass64.cs:6` | class | `GClass64` | public | GClass62 | N14 |
| `GClass66.cs:5` | class | `GClass66` | public | GClass65 | N14 |
| `GClass67.cs:7` | class | `GClass67` | public | GClass65 | N14 |
| `GClass68.cs:6` | class | `GClass68` | public | GClass65 | N14 |
| `GClass69.cs:4` | class | `GClass69` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass71.cs:5` | class | `GClass71` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass72.cs:8` | class | `GClass72` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | N16 |
| `GClass73.cs:4` | class | `GClass73` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass74.cs:7` | class | `GClass74` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass74.cs:11` | class | `Class214` | public |  | N16 |
| `GClass75.cs:6` | class | `GClass75` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | N08 |
| `GClass77.cs:6` | class | `GClass77` | public | GClass76 | N13 |
| `GClass78.cs:7` | class | `GClass78` | public | GClass76 | N13 |
| `GClass79.cs:9` | class | `GClass79` | public | BaseLogicLayerSimpleAbstractClass | N13 |
| `GClass79.cs:12` | class | `Class215` | public |  | N13 |
| `GClass80.cs:10` | class | `GClass80` | public | BaseLogicLayerSimpleAbstractClass | N13 |
| `GClass81.cs:6` | class | `GClass81` | public | BaseLogicLayerSimpleAbstractClass | N07b |
| `GClass82.cs:7` | class | `GClass82` | public | GClass81 | N16 |
| `GClass82.cs:10` | class | `Class212` | public |  | N16 |
| `GClass83.cs:4` | class | `GClass83` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass84.cs:5` | class | `GClass84` | public | BaseLogicLayerSimpleAbstractClass | N07b |
| `GClass85.cs:5` | class | `GClass85` | public | GClass84 | N16 |
| `GClass86.cs:6` | class | `GClass86` | public | BaseLogicLayerSimpleAbstractClass | N08 |
| `GClass87.cs:8` | class | `GClass87` | public | BaseLogicLayerSimpleAbstractClass | N07b |
| `GClass88.cs:4` | class | `GClass88` | public | GClass87 | N07b |
| `GClass89.cs:4` | class | `GClass89` | public | BaseLogicLayerSimpleAbstractClass | N15 |
| `GClass90.cs:7` | class | `GClass90` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass91.cs:6` | class | `GClass91` | public | BaseLogicLayerSimpleAbstractClass | N14 |
| `GClass92.cs:5` | class | `GClass92` | public | GClass91 | N15 |
| `GClass93.cs:7` | class | `GClass93` | public | BaseLogicLayerSimpleAbstractClass | N15 |
| `GClass93.cs:11` | class | `Class217` | public |  | N15 |
| `GClass94.cs:9` | class | `GClass94` | public | BaseLogicLayerSimpleAbstractClass(bot, priority) | N15 |
| `GClass94.cs:12` | class | `Class218` | public |  | N15 |
| `GClass96.cs:5` | class | `GClass96` | public | GClass95 | N16 |
| `GClass97.cs:7` | class | `GClass97` | public | GClass95 | N16 |
| `GClass97.cs:11` | class | `Class219` | public |  | N16 |
| `GClass98.cs:6` | class | `GClass98` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass98.cs:8` | enum | `EZombieMode` | public |  | N16 |
| `GClass99.cs:6` | class | `GClass99` | public | BaseLogicLayerSimpleAbstractClass | N16 |
| `GClass185.cs:5` | class | `GClass185` | public | GClass178 | N10 |
| `GClass188.cs:6` | class | `GClass188` | public | GClass178 | N10 |
| `GClass191.cs:7` | class | `GClass191` | public | GClass177<GClass26> | N10 |
| `GClass192.cs:11` | class | `GClass192` | public | GClass177<GClass26>(bot) | N10 |
| `GClass192.cs:15` | class | `Class114` | public |  | N10 |
| `GClass193.cs:6` | class | `GClass193` | public | GClass177<GClass26> | N10 |
| `GClass194.cs:4` | class | `GClass194` | public | GClass177<GClass26> | N10 |
| `GClass195.cs:4` | class | `GClass195` | public | GClass177<GClass26> | N10 |
| `GClass196.cs:4` | class | `GClass196` | public | GClass177<GClass26> | N10 |
| `GClass197.cs:4` | class | `GClass197` | public | GClass177<GClass26> | N10 |
| `GClass198.cs:6` | class | `GClass198` | public | GClass177<GClass26> | N10 |
| `GClass201.cs:6` | class | `GClass201` | public | GClass200<GClass26> | N10 |
| `GClass202.cs:4` | class | `GClass202` | public | GClass200<GClass26> | N10 |
| `GClass203.cs:5` | class | `GClass203` | public | GClass200<GClass26> | N10 |
| `GClass204.cs:4` | class | `GClass204` | public | GClass200<GClass26> | N10 |
| `GClass205.cs:7` | class | `GClass205` | public | GClass200<GClass26> | N10 |
| `GClass205.cs:11` | class | `Class115` | public |  | N10 |
| `GClass205.cs:23` | class | `Class116` | public |  | N10 |
| `GClass206.cs:6` | class | `GClass206` | public | GClass205 | N10 |
| `GClass207.cs:6` | class | `GClass207` | public | GClass200<GClass26> | N10 |
| `GClass209.cs:5` | class | `GClass209` | public | GClass208 | N10 |
| `GClass210.cs:4` | class | `GClass210` | public | GClass208 | N10 |
| `GClass212.cs:6` | class | `GClass212` | public | GClass200<GClass31>(bot) | N10 |
| `GClass215.cs:6` | class | `GClass215` | public | GClass200<GClass26>(bot) | N10 |
| `GClass219.cs:4` | class | `GClass219` | public | GClass200<GClass30> | N10 |
| `GClass223.cs:6` | class | `GClass223` | public | GClass222 | N10 |
| `GClass225.cs:4` | class | `GClass225` | public | GClass224 | N10 |
| `GClass226.cs:4` | class | `GClass226` | public | GClass224 | N10 |
| `GClass227.cs:4` | class | `GClass227` | public | GClass222 | N10 |
| `GClass228.cs:4` | class | `GClass228` | public | GClass200<GClass31> | N10 |
| `GClass229.cs:4` | class | `GClass229` | public | GClass228 | N10 |
| `GClass230.cs:4` | class | `GClass230` | public | GClass228 | N10 |
| `GClass231.cs:4` | class | `GClass231` | public | GClass228 | N10 |
| `GClass232.cs:4` | class | `GClass232` | public | GClass228 | N10 |
| `GClass234.cs:6` | class | `GClass234` | public | GClass200<GClass26> | N10 |
| `GClass235.cs:4` | class | `GClass235` | public | GClass200<GClass26> | N10 |
| `GClass238.cs:5` | class | `GClass238` | public | GClass236 | N10 |
| `GClass239.cs:5` | class | `GClass239` | public | GClass236 | N10 |
| `GClass240.cs:6` | class | `GClass240` | public | GClass239 | N10 |
| `GClass241.cs:6` | class | `GClass241` | public | GClass236 | N10 |
| `GClass242.cs:4` | class | `GClass242` | public | GClass200<GClass26> | N10 |
| `GClass243.cs:4` | class | `GClass243` | public | GClass200<GClass26> | N10 |
| `GClass244.cs:6` | class | `GClass244` | public | GClass200<GClass26> | N10 |
| `GClass245.cs:6` | class | `GClass245` | public | GClass200<GClass26> | N10 |
| `GClass246.cs:4` | class | `GClass246` | public | GClass200<GClass26> | N10 |
| `GClass247.cs:5` | class | `GClass247` | public | GClass200<GClass26> | N10 |
| `GClass248.cs:4` | class | `GClass248` | public | GClass200<GClass26> | N10 |
| `GClass250.cs:5` | class | `GClass250` | public | GClass200<GClass26>(bot) | N10 |
| `GClass252.cs:6` | class | `GClass252` | public | GClass200<GClass26> | N10 |
| `GClass253.cs:6` | class | `GClass253` | public | GClass200<GClass26> | N10 |
| `GClass254.cs:6` | class | `GClass254` | public | GClass200<GClass26>(bot) | N10 |
| `GClass255.cs:10` | class | `GClass255` | public | GClass200<GClass26> | N10 |
| `GClass256.cs:7` | class | `GClass256` | public | GClass200<GClass26>(bot) | N10 |
| `GClass257.cs:7` | class | `GClass257` | public | GClass200<GClass26>(bot) | N10 |
| `GClass258.cs:4` | class | `GClass258` | public | GClass177<GClass26> | N10 |
| `GClass259.cs:5` | class | `GClass259` | public | GClass177<GClass26> | N10 |
| `GClass260.cs:4` | class | `GClass260` | public | GClass177<GClass26> | N10 |
| `GClass261.cs:4` | class | `GClass261` | public | GClass177<GClass26> | N10 |
| `GClass262.cs:4` | class | `GClass262` | public | GClass177<GClass26> | N10 |
| `GClass263.cs:5` | class | `GClass263` | public | GClass177<GClass26>(bot) | N10 |
| `GClass264.cs:4` | class | `GClass264` | public | GClass177<GClass26> | N10 |
| `GClass265.cs:4` | class | `GClass265` | public | GClass177<GClass26> | N10 |
| `GClass266.cs:4` | class | `GClass266` | public | GClass177<GClass26> | N10 |
| `GClass267.cs:4` | class | `GClass267` | public | GClass177<GClass26> | N10 |
| `GClass268.cs:4` | class | `GClass268` | public | GClass177<GClass26> | N10 |
| `GClass271.cs:4` | class | `GClass271` | public | GClass177<GClass26> | N10 |
| `GClass272.cs:5` | class | `GClass272` | public | GClass177<GClass26> | N10 |
| `GClass273.cs:4` | class | `GClass273` | public | GClass177<GClass26> | N10 |
| `GClass276.cs:7` | class | `GClass276` | public | GClass177<GClass28> | N10 |
| `GClass277.cs:6` | class | `GClass277` | public | GClass276 | N10 |
| `GClass278.cs:6` | class | `GClass278` | public | GClass277 | N10 |
| `GClass280.cs:5` | class | `GClass280` | public | GClass177<GClass26> | N10 |
| `GClass281.cs:6` | class | `GClass281` | public | GClass177<GClass27> | N10 |
| `GClass282.cs:4` | class | `GClass282` | public | GClass177<GClass26> | N10 |
| `GClass283.cs:4` | class | `GClass283` | public | GClass177<GClass26> | N10 |
| `GClass284.cs:5` | class | `GClass284` | public | GClass177<GClass26> | N10 |
| `GClass286.cs:7` | class | `GClass286` | public | GClass177<GClass26> | N10 |
| `GClass287.cs:8` | class | `GClass287` | public | GClass177<GClass26> | N10 |
| `GClass288.cs:4` | class | `GClass288` | public | GClass177<GClass26> | N10 |
| `GClass289.cs:5` | class | `GClass289` | public | GClass177<GClass26> | N10 |
| `GClass291.cs:6` | class | `GClass291` | public | GClass177<GClass26> | N10 |
| `GClass292.cs:4` | class | `GClass292` | public | GClass177<GClass26> | N10 |
| `GClass295.cs:6` | class | `GClass295` | public | GClass177<GClass26> | N10 |
| `GClass296.cs:8` | class | `GClass296` | public | GClass177<GClass26>(bot) | N10 |
| `GClass296.cs:11` | class | `Class119` | public |  | N10 |
| `GClass297.cs:6` | class | `GClass297` | public | GClass177<GClass26> | N10 |
| `GClass298.cs:6` | class | `GClass298` | public | GClass177<GClass26> | N10 |
| `GClass299.cs:7` | class | `GClass299` | public | GClass177<GClass26> | N10 |
| `GClass299.cs:10` | class | `Class120` | public |  | N10 |
| `GClass300.cs:5` | class | `GClass300` | public | GClass177<GClass26>(bot) | N10 |
| `GClass301.cs:6` | class | `GClass301` | public | GClass177<GClass26>(bot) | N10 |
| `GClass302.cs:4` | class | `GClass302` | public | GClass301 | N10 |
| `GClass304.cs:7` | class | `GClass304` | public | GClass177<GClass26> | N10 |
| `GClass305.cs:6` | class | `GClass305` | public | GClass177<GClass26> | N10 |
| `GClass306.cs:4` | class | `GClass306` | public | GClass305 | N10 |
| `GClass307.cs:6` | class | `GClass307` | public | GClass177<GClass26> | N10 |
| `GClass308.cs:8` | class | `GClass308` | public | GClass177<GClass27> | N10 |
| `GClass308.cs:12` | class | `Class1007` | public |  | N10 |
| `GClass102.cs:8` | class | `GClass102` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass103.cs:8` | class | `GClass103` | public abstract | GClass102 | N17 |
| `GClass108.cs:6` | class | `GClass108` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass109.cs:7` | class | `GClass109` | public abstract | GClass108 | N17 |
| `GClass125.cs:6` | class | `GClass125` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass146.cs:8` | class | `GClass146` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass150.cs:4` | class | `GClass150` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass157.cs:7` | class | `GClass157` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass167.cs:5` | class | `GClass167` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass168.cs:12` | class | `GClass168` | public abstract | GClass167 | N17 |
| `GClass168.cs:16` | class | `Class228` | public |  | N17 |
| `GClass178.cs:6` | class | `GClass178` | public abstract | GClass177<GClass27> | N02 |
| `GClass208.cs:8` | class | `GClass208` | public abstract | GClass200<GClass29> | N02 |
| `GClass208.cs:11` | class | `Class117` | public |  | N02 |
| `GClass222.cs:6` | class | `GClass222` | public abstract | GClass200<GClass26> | N02 |
| `GClass224.cs:6` | class | `GClass224` | public abstract | GClass222 | N02 |
| `GClass236.cs:9` | class | `GClass236` | public abstract | GClass200<GClass26> | N02 |
| `GClass236.cs:13` | class | `Class118` | public |  | N02 |
| `GClass38.cs:6` | class | `GClass38` | public abstract | BaseLogicLayerSimpleAbstractClass | N02 |
| `GClass50.cs:9` | class | `GClass50` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass50.cs:12` | class | `Class210` | public |  | N17 |
| `GClass51.cs:6` | class | `GClass51` | public abstract | GClass50 | N17 |
| `GClass55.cs:6` | class | `GClass55` | public abstract | GClass50 | N17 |
| `GClass65.cs:8` | class | `GClass65` | public abstract | GClass62 | N17 |
| `GClass76.cs:6` | class | `GClass76` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |
| `GClass95.cs:5` | class | `GClass95` | public abstract | BaseLogicLayerSimpleAbstractClass | N17 |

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
