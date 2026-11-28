# Inventário — SAIN 4.4.3 (original)

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **413** · Linhas: **61053**
- Tipos: **632**
- Ocorrências de patch (atributos + alvos): **237**
- Chamadas BigBrain: **60** · Entradas de configuração (`.Bind`): **2**
- Arquivos vazios (stubs): **4**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/GlobalSuppressions.cs` | 28 | — | | |
| `SAIN/Interfaces.cs` | 37 | ESAINTickState, IBotClass, IBotDecisionClass | | |
| `SAIN/Logger.cs` | 191 | Logger | | |
| `SAIN/SAINEnum.cs` | 211 | ECombatDecision, ESelfActionType, FriendlyFireStatus, EHeardFromPeaceBehavior, EWeaponClass, ECaliber, CoverStatus, LeanSetting, ESquadDecision, SAINSoundType, ELocation, EPathDistance, StyleState, AILimitSetting | | |
| `SAIN/SAINPlugin.cs` | 108 | SAINPlugin | | |
| `SAIN/Classes/ExpirableBool.cs` | 42 | ExpirableBool | | |
| `SAIN/Classes/ExtractPositionFinder.cs` | 403 | ExtractPositionFinder | | |
| `SAIN/Classes/PlayerTransformClass.cs` | 63 | PlayerTransformClass | | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs` | 111 | BotBackpackDropClass | | |
| `SAIN/Classes/Bot/BotBase.cs` | 129 | BotBase, BotComponentClassBase, BotSubClass<T> | | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs` | 200 | BotBusyHandsDetector | | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs` | 41 | BotGlobalEventsClass | | |
| `SAIN/Classes/Bot/BotWeightManagement.cs` | 62 | BotWeightManagement | | |
| `SAIN/Classes/Bot/CurrentTargetClass.cs` | 39 | CurrentTargetClass | | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs` | 137 | GrenadeTrackerClass | | |
| `SAIN/Classes/Bot/OperationResult.cs` | 13 | OperationResult | | |
| `SAIN/Classes/Bot/SAINAILimit.cs` | 73 | SAINAILimit | | |
| `SAIN/Classes/Bot/SAINActivationClass.cs` | 179 | SAINActivationClass | | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs` | 380 | SAINBotUnstuckClass | | |
| `SAIN/Classes/Bot/SAINCoverClass.cs` | 480 | CoverFinderState, ECoverSeekingState, SAINCoverClass | | |
| `SAIN/Classes/Bot/SAINNotLooking.cs` | 73 | SAINNotLooking | | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs` | 316 | BotDecisionManager | | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs` | 139 | DogFightDecisionClass | | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs` | 603 | EnemyDecisionClass | | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs` | 131 | SAINDecisionClass | | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs` | 171 | SAINSelfActionClass | | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs` | 736 | SelfActionDecisionClass | | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs` | 299 | SquadDecisionClass | | |
| `SAIN/Classes/Bot/Doors/DoorData.cs` | 77 | DoorDataStruct | | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs` | 411 | DoorOpener | | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs` | 669 | Enemy | | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs` | 69 | EnemyData, EnemyBase | | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs` | 93 | EnemyKnownChecker | | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs` | 105 | EnemyEvents, EnemyToggleEvent, EnemyToggleEventTimeTracked | | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs` | 150 | EnemyHearing | | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs` | 472 | PathVisibilityConfig, BotVisiblePathNode, SAINEnemyPath | | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs` | 344 | EnemyKnownPlaces | | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs` | 275 | PlaceData, EEnemyPlaceType, EnemyPlace | | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs` | 199 | EnemyAim | | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs` | 291 | SAINEnemyStatus | | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs` | 82 | EnemyAnglesClass | | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs` | 616 | EnemyGainSightClass, SeenSpeedCheck | | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs` | 128 | EnemyPartDataClass | | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs` | 57 | EnemyPartsClass | | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs` | 174 | EnemyVisionClass | | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs` | 155 | EnemyVisionDistanceClass | | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs` | 30 | RaycastResult | | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs` | 109 | EnemyControllerEvents | | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs` | 169 | EnemyList, EBotListSortType | | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs` | 444 | EnemyListController | | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs` | 535 | SAINEnemyController | | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs` | 142 | BotDifficultyClass | | |
| `SAIN/Classes/Bot/Info/BotProfile.cs` | 84 | BotProfile | | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs` | 128 | BotSquadContainer | | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs` | 207 | BotWeaponInfoClass | | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs` | 209 | SAINBotInfoClass | | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs` | 142 | AimHitEffectClass | | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs` | 77 | BodyPartHitEffectClass | | |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs` | 56 | BodyPartStatus | | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs` | 51 | BotHitByEnemyClass | | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs` | 121 | BotSurgery | | |
| `SAIN/Classes/Bot/Medical/EInjurySeverity.cs` | 9 | EInjurySeverity | | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs` | 105 | SAINBotHitReaction | | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs` | 245 | SAINBotMedicalClass | | |
| `SAIN/Classes/Bot/Memory/EExtractReason.cs` | 10 | EExtractReason | | |
| `SAIN/Classes/Bot/Memory/EExtractStatus.cs` | 10 | EExtractStatus | | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs` | 56 | HealthTracker | | |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs` | 35 | LocationTracker | | |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs` | 12 | SAINExtract | | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs` | 87 | SAINMemoryClass | | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs` | 207 | BlindFireController | | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs` | 33 | BotPathCorner, CornerMoveData | | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs` | 815 | IBotPathFinder, BotPathDataManual, Util | | |
| `SAIN/Classes/Bot/Mover/DogFight.cs` | 238 | EDogFightStatus, DogFight | | |
| `SAIN/Classes/Bot/Mover/EBotCornerStatus.cs` | 8 | EBotCornerStatus | | |
| `SAIN/Classes/Bot/Mover/EBotCornerType.cs` | 12 | EBotCornerType | | |
| `SAIN/Classes/Bot/Mover/EBotMoveStatus.cs` | 11 | EBotMoveStatus | | |
| `SAIN/Classes/Bot/Mover/EBotSprintStatus.cs` | 12 | EBotSprintStatus | | |
| `SAIN/Classes/Bot/Mover/ESprintUrgency.cs` | 9 | ESprintUrgency | | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs` | 69 | IBotPathData | | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs` | 372 | LeanClass | | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs` | 200 | PoseClass | | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs` | 121 | ProneClass | | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs` | 658 | SAINMoverClass | | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs` | 225 | SAINVaultClass, SAINVaultPoint | | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs` | 30 | SmoothDampenedFloat | | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs` | 356 | SAINSearchClass | | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs` | 285 | SearchDeciderClass | | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs` | 147 | EPathCalcFailReason, SearchPathFinder | | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs` | 63 | SearchReasonsStruct, ENotSearchReason, WantSearchReasonsStruct, ENotWantToSearchReason, EWantToSearchReason, ECantStartReason | | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs` | 159 | FlashLightDazzleClass | | |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs` | 84 | SAINBotLookClass | | |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs` | 40 | SAINBotSpaceAwareness | | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs` | 119 | SAINFriendlyFireClass | | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs` | 89 | SAINVisionClass | | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs` | 142 | BotSound, SoundInfoData, SoundDispersionData, SoundRangeData, SoundRangeModifiers, SoundResultsData, BulletData | | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs` | 301 | HearingAnalysisClass | | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs` | 223 | HearingDispersionClass | | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs` | 411 | HearingInputClass | | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs` | 120 | SAINHearingSensorClass | | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs` | 191 | SoundStruct, HeardSoundSteeringClass | | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs` | 102 | RandomLookClass | | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs` | 247 | SAINSteeringClass | | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs` | 190 | SteerPriorityClass | | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs` | 636 | EnemyTalk | | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs` | 1179 | GroupTalk | | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs` | 504 | SAINBotTalkClass, BotTalkPackage, PhraseInfo | | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs` | 159 | AimClass | | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs` | 210 | AimDownSightsController, EAimDownSightsStatus | | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs` | 153 | BotLightController | | |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs` | 101 | BotMagazineWeapon | | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs` | 137 | Firemode | | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs` | 75 | Firerate | | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs` | 144 | ManualShootClass | | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs` | 195 | Recoil | | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs` | 532 | SAINBotSuppressClass | | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs` | 358 | SAINShootData | | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs` | 23 | SuppressionConfig | | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionHelpers.cs` | 39 | SuppressionHelpers | | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs` | 45 | BotGrenadeManager | | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs` | 168 | GrenadeVelocityTracker, GrenadeReactionClass | | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs` | 441 | GrenadeThrowDecider | | |
| `SAIN/Classes/BotManager/BotExtractManager.cs` | 404 | BotExtractManager | | |
| `SAIN/Classes/BotManager/BotHearingClass.cs` | 145 | BotHearingClass | | |
| `SAIN/Classes/BotManager/BotManagerBase.cs` | 24 | BotManagerBase | | |
| `SAIN/Classes/BotManager/BotSpawnController.cs` | 250 | BotSpawnController | | |
| `SAIN/Classes/BotManager/BotSquads.cs` | 158 | BotSquads | | |
| `SAIN/Classes/BotManager/MemberInfo.cs` | 83 | MemberInfo | | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs` | 136 | SAINWeatherClass | | |
| `SAIN/Classes/BotManager/Squad.cs` | 792 | Squad, ESearchPointType | | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs` | 142 | SquadPersonalityManager | | |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs` | 8 | SquadPersonalitySettings | | |
| `SAIN/Classes/BotManager/TimeClass.cs` | 121 | TimeClass | | |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs` | 17 | BotJobsClass | | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs` | 167 | PlayerTickData, PlayerTickJob, DirectionDataJob | | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs` | 313 | EnemyPathVisibilityRaycastJob | | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs` | 241 | EnemyPlaceRaycastJob, CalcEnemyPlaceJob | | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs` | 263 | FlashlightRaycastJob | | |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs` | 39 | JobManager | | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs` | 161 | RandomVisiblePointGeneratorJob | | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs` | 228 | VisionRaycastJob | | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs` | 314 | CoverAnalyzer | | |
| `SAIN/Classes/Coverfinder/CoverData.cs` | 21 | CoverData | | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs` | 26 | CoverHitCounts | | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs` | 692 | CoverPointClass, CoverPointBotDataClass, CoverPoint | | |
| `SAIN/Classes/Coverfinder/PathData.cs` | 35 | PathData | | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs` | 58 | SainBotColliderData | | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs` | 174 | SainBotCoverData, BotColliderQueryParams | | |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs` | 26 | SpottedCoverPoint | | |
| `SAIN/Classes/Player/AIDataBase.cs` | 22 | AIDataBase | | |
| `SAIN/Classes/Player/AISoundData.cs` | 59 | AISoundData | | |
| `SAIN/Classes/Player/BodyPartsClass.cs` | 200 | BodyPartsClass, PartToBoneTypes | | |
| `SAIN/Classes/Player/DeviceMode.cs` | 13 | DeviceMode | | |
| `SAIN/Classes/Player/FlashLightClass.cs` | 183 | FlashLightClass | | |
| `SAIN/Classes/Player/LightDetectionClass.cs` | 56 | LightDetectionClass | | |
| `SAIN/Classes/Player/OtherPlayersData.cs` | 97 | OtherPlayersData | | |
| `SAIN/Classes/Player/PartDictionary.cs` | 6 | PartDictionary | | |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs` | 30 | PlayerAISoundPlayer | | |
| `SAIN/Classes/Player/PlayerComponentBase.cs` | 34 | PlayerComponentBase | | |
| `SAIN/Classes/Player/PlayerData.cs` | 164 | OtherPlayerData, OtherPlayerLoSData, BodyColliderLoSData | | |
| `SAIN/Classes/Player/PlayerLocationClass.cs` | 22 | PlayerLocationClass | | |
| `SAIN/Classes/Player/PlayerMovementController.cs` | 426 | PlayerMovementController, Util | | |
| `SAIN/Classes/Player/PlayerSoundController.cs` | 253 | PlayerSoundController | | |
| `SAIN/Classes/Player/SAINAIData.cs` | 27 | SAINAIData | | |
| `SAIN/Classes/Player/SoundEvent.cs` | 42 | — | | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs` | 257 | AIGearModifierClass | | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs` | 178 | SAINEquipmentClass | | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs` | 160 | GearInfo | | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs` | 314 | WeaponInfo, EModType, OpticAIConfig | | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs` | 64 | PersonActiveClass | | |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs` | 11 | GameWorldBase | | |
| `SAIN/Classes/PlayerManager/IGameWorldClass.cs` | 10 | IGameWorldClass | | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs` | 149 | DoorHandler | | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs` | 143 | LocationClass | | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs` | 253 | PlayerSpawnTracker | | |
| `SAIN/Components/BotComponent.cs` | 561 | BotComponent | | |
| `SAIN/Components/BotComponentBase.cs` | 45 | BotComponentBase | | |
| `SAIN/Components/BotManagerComponent.cs` | 148 | BotManagerComponent | | |
| `SAIN/Components/CoverFinderComponent.cs` | 293 | CoverFinderComponent | | |
| `SAIN/Components/ExtractFinderComponent.cs` | 234 | ExtractFinderComponent | | |
| `SAIN/Components/GameWorldComponent.cs` | 339 | GameWorldComponent | | |
| `SAIN/Components/GrenadeController.cs` | 214 | GrenadeController | | |
| `SAIN/Components/ISPlayer.cs` | 11 | ISPlayer | | |
| `SAIN/Components/PlayerComponent.cs` | 429 | PlayerComponent | | |
| `SAIN/Extensions/BotExtensions.cs` | 35 | BotExtensions | | |
| `SAIN/Extensions/PlayerDataExtensions.cs` | 169 | PlayerDataExtensions | | |
| `SAIN/Helpers/ComponentHelpers.cs` | 83 | ComponentHelpers | | |
| `SAIN/Helpers/DebugGizmos.cs` | 393 | DebugLabel, DebugGizmo, DebugGizmos | | |
| `SAIN/Helpers/EnumValues.cs` | 115 | EnumValues, WildSpawn | | |
| `SAIN/Helpers/Extensions.cs` | 140 | Extensions | | |
| `SAIN/Helpers/HelpersGClass.cs` | 155 | HelpersGClass, TemporaryStatModifiers, CoreOverrides, EFTCoreSettings, EFTBotSettings | | |
| `SAIN/Helpers/JsonUtility.cs` | 210 | JsonEnum, JsonUtility, Load | | |
| `SAIN/Helpers/ListHelpers.cs` | 46 | ListHelpers | | |
| `SAIN/Helpers/MathHelpers.cs` | 32 | MathHelpers | | |
| `SAIN/Helpers/NavMeshHelpers.cs` | 76 | NavMeshHelpers | | |
| `SAIN/Helpers/Reflection.cs` | 31 | Reflection | | |
| `SAIN/Helpers/SAINSoundTypeHandler.cs` | 52 | SAINSoundTypeHandler | | |
| `SAIN/Helpers/ShootHelpers.cs` | 47 | Shoot | | |
| `SAIN/Helpers/Vector.cs` | 140 | Vector | | |
| `SAIN/Helpers/Events/ToggleEvent.cs` | 185 | ToggleEventBase, ToggleEventTimeTrackBase, ToggleEventForObjectTimeTracked<T>, ToggleEventForObject<T>, ToggleEvent, ToggleEventTimeTracked, ToggleEvent<A>, ToggleEvent<A, B>, ToggleEvent<A, B, C> | | |
| `SAIN/Interop/SAINExternal.cs` | 277 | SAINExternal, ECombatReason | | |
| `SAIN/Interop/SAINInterop.cs` | 306 | SAINInterop, ExtractionInfo | | |
| `SAIN/Layers/BotAction.cs` | 87 | IBotAction, BotAction | | |
| `SAIN/Layers/DebugOverlay.cs` | 466 | DebugOverlay | | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs` | 82 | SAINAvoidThreatLayer | | |
| `SAIN/Layers/SAINLayer.cs` | 147 | SAINLayer | | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs` | 119 | CombatSoloLayer | | |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs` | 37 | DogFightAction | | |
| `SAIN/Layers/Combat/Solo/FlankAction.cs` | 0 | *(vazio)* | | |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs` | 20 | FreezeAction | | |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs` | 45 | FightZombiesAction, MeleeAttackAction | | |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs` | 120 | MoveToEngageAction | | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs` | 180 | RushEnemyAction | | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs` | 253 | SearchAction | | |
| `SAIN/Layers/Combat/Solo/ShootAction.cs` | 0 | *(vazio)* | | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs` | 85 | StandAndShootAction | | |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs` | 29 | ThrowGrenadeAction | | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs` | 112 | DoSurgeryAction | | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs` | 242 | SeekCoverAction | | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs` | 145 | ShiftCoverAction | | |
| `SAIN/Layers/Combat/Squad/AssaultAction.cs` | 0 | *(vazio)* | | |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs` | 90 | CombatSquadLayer | | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs` | 129 | FollowSearchParty | | |
| `SAIN/Layers/Combat/Squad/HuntAction.cs` | 0 | *(vazio)* | | |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs` | 55 | RegroupAction | | |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs` | 54 | SuppressAction | | |
| `SAIN/Layers/Debug/CrawlAction.cs` | 55 | CrawlAction | | |
| `SAIN/Layers/Debug/DebugLayer.cs` | 67 | DebugLayer | | |
| `SAIN/Layers/Debug/RunningAction.cs` | 66 | RunningAction | | |
| `SAIN/Layers/Extract/ExtractAction.cs` | 296 | ExtractAction | | |
| `SAIN/Layers/Extract/ExtractLayer.cs` | 196 | ExtractLayer | | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs` | 159 | LootingBotsInterop | | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs` | 90 | SAINLootingBotsIntegration | | |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs` | 40 | FlashBangedLayer | | |
| `SAIN/Layers/Peace/PeacefulLayer.cs` | 196 | PeacefulLayer | | |
| `SAIN/Models/Direction/DirectionCache.cs` | 33 | DirectionCache | | |
| `SAIN/Models/Direction/DirectionData.cs` | 44 | DirectionData | | |
| `SAIN/Models/Enums/EBackpackStatus.cs` | 9 | EBackpackStatus | | |
| `SAIN/Models/Enums/ECoverFinderStatus.cs` | 10 | ECoverFinderStatus | | |
| `SAIN/Models/Enums/EEnemyAction.cs` | 12 | EEnemyAction | | |
| `SAIN/Models/Enums/EEnemySteerDir.cs` | 16 | EEnemySteerDir | | |
| `SAIN/Models/Enums/EHitReaction.cs` | 10 | EHitReaction | | |
| `SAIN/Models/Enums/EPeacefulAction.cs` | 8 | EPeacefulAction | | |
| `SAIN/Models/Enums/ERaycastCheck.cs` | 8 | ERaycastCheck | | |
| `SAIN/Models/Enums/ERaycastPart.cs` | 8 | ERaycastPart | | |
| `SAIN/Models/Enums/ESAINLayer.cs` | 12 | ESAINLayer | | |
| `SAIN/Models/Enums/ESearchMove.cs` | 9 | ESearchMove | | |
| `SAIN/Models/Enums/EShootReason.cs` | 10 | EShootReason | | |
| `SAIN/Models/Enums/ESoundDispersionType.cs` | 11 | ESoundDispersionType | | |
| `SAIN/Models/Enums/ESquadPersonality.cs` | 10 | ESquadPersonality | | |
| `SAIN/Models/Enums/ESquadRole.cs` | 10 | ESquadRole | | |
| `SAIN/Models/Enums/ESteerPriority.cs` | 17 | ESteerPriority | | |
| `SAIN/Models/Enums/ESuppressionState.cs` | 10 | ESuppressionState | | |
| `SAIN/Models/Enums/ETimeOfDay.cs` | 9 | ETimeOfDay | | |
| `SAIN/Models/PlayerData/EPlayerNavMeshDistance.cs` | 9 | EPlayerNavMeshDistance | | |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs` | 14 | PlayerDirectionData | | |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs` | 53 | PlayerDistanceData | | |
| `SAIN/Models/PlayerData/PlayerHeadData.cs` | 9 | PlayerHeadData | | |
| `SAIN/Models/PlayerData/PlayerNavData.cs` | 23 | PlayerNavData | | |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs` | 10 | PlayerVelocityData | | |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs` | 31 | PlayerWeaponData | | |
| `SAIN/Models/Preset/Personalities/EPersonality.cs` | 19 | EPersonality | | |
| `SAIN/Models/Preset/Personalities/NicknamesModel.cs` | 20 | NicknamesModel | | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs` | 176 | PersonalityDictionary | | |
| `SAIN/Models/Structs/DispersionValues.cs` | 9 | DispersionValues | | |
| `SAIN/Models/Structs/SAINBodyPart.cs` | 26 | SAINBodyPart, SAINBodyPartRaycast | | |
| `SAIN/Models/Structs/SAINHardCoverData.cs` | 8 | SAINHardCoverData | | |
| `SAIN/Models/Structs/SAINHearingReport.cs` | 13 | SAINHearingReport | | |
| `SAIN/Patches/FixPatches.cs` | 288 | RunToEnemyUpdatePatch, EnableVaultPatch, FightShallReloadFixPatch, FixItemTakerPatch, FixItemTakerPatch2, RotateClampPatch, BotGroupAddEnemyPatch, BotMemoryAddEnemyPatch, StopSetToNavMeshPatch, StopSetToNavMeshPatch2 | | |
| `SAIN/Patches/GenericPatches.cs` | 541 | Helpers, SetInHands_Empty, Proceed_Weapon_Patch, SetInHands_Weapon_Stationary_Patch, SetInHands_Knife_Patch, SetInHands_Grenade_Patch, SetInHands_Food_Patch, SetInHands_Meds_Patch1, SetInHands_Meds_Patch2, SetInHands_QuickUse_Patch1, SetInHands_QuickUse_Patch2, BotOwnerActivatePatch, StopRequestExecutePatch, SetEnvironmentPatch, AddPointToSearchPatch, SetPanicPointPatch, HaveSeenEnemyPatch, TurnDamnLightOffPatch, ShallKnowEnemyPatch, ShallKnowEnemyLatePatch, GrenadeThrownActionPatch, GrenadeExplosionActionPatch, BlockVoiceRequestsPatch, BlockGrenadeThrowRequestsPatch, BlockRequestPatch | | |
| `SAIN/Patches/HearingPatches.cs` | 160 | GrenadeCollisionPatch, GrenadeCollisionPatch2, TryPlayShootSoundPatch, OnWeaponModifiedPatch, SoundClipNameCheckerPatch2, TogglableSetPatch, SpawnInHandsSoundPatch | | |
| `SAIN/Patches/MovementPatches.cs` | 312 | SprintLookDirPatch, PlayerSetPosePatch, MovementContextIsAIPatch, CanBeSnappedPatch, GlobalShootSettingsPatch, StopShootCauseAnimatorPatch, PoseStaminaPatch, BotMoverManualUpdatePatch, BotMoverManualFixedUpdatePatch, AimStaminaPatch, CrawlPatch, EncumberedPatch | | |
| `SAIN/Patches/TalkPatches.cs` | 129 | PlayerHurtPatch, PlayerTalkPatch, BotTalkPatch, BotTalkManualUpdatePatch | | |
| `SAIN/Patches/VisionPatches.cs` | 440 | UpdateLightEnablePatch, UpdateLightEnablePatch2, ToggleNightVisionPatch, DisableLookUpdatePatch, GlobalLookSettingsPatch, NoAIESPPatch, BotLightTurnOnPatch, VisionSpeedPatch, WeatherVisionPatch, IsPointInVisibleSectorCallerPatch, IsPointInVisibleSectorPatch, VisionDistancePatch, CheckFlashlightPatch | | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs` | 68 | BodyPartToShootPatch | | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs` | 176 | TreeSoundPatch, DoorSoundPatch, DoorBreachSoundPatch, DryShotPatch, PlaySwitchHeadlightSoundPatch, LootingSoundPatch, AimSoundPatch | | |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs` | 27 | BulletImpactPatch | | |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs` | 26 | HearingSensorPatch | | |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs` | 29 | OnMakingShotPatch | | |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs` | 25 | RegisterShotPatch | | |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs` | 29 | SoundClipNameCheckerPatch | | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs` | 53 | EnableUsecPmcKhorovodPatch, EnableBearPmcKhorovodPatch | | |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs` | 26 | RemoveSkillIssueController | | |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs` | 29 | ActivateBotComponentPatch | | |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs` | 32 | AddBotComponentPatch | | |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs` | 52 | AddGameWorldPatch | | |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs` | 30 | GetBotControllerPatch | | |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs` | 33 | WorldTickPatch | | |
| `SAIN/Patches/Shoot/AimDataPatches.cs` | 439 | BotAimSteerPatch, HardAimDisablePatch1, HardAimDisablePatch2, PlayerHitReactionDisablePatch, HitAffectApplyPatch, DoHitAffectPatch, AimOffsetPatch, AimTimePatch, SmoothTurnPatch, BotSteeringPitchLimitPatch | | |
| `SAIN/Patches/Shoot/GrenadePatches.cs` | 93 | SetGrenadePatch, ResetGrenadePatch, DisableGrenadesPatch | | |
| `SAIN/Patches/Shoot/RateofFirePatch.cs` | 66 | BotShootPatch | | |
| `SAIN/Patches/UI/VersionLabelPatch.cs` | 27 | VersionLabelPatch | | |
| `SAIN/Plugin/AssemblyInfoClass.cs` | 42 | AssemblyInfoClass | | |
| `SAIN/Plugin/BigBrainHandler.cs` | 511 | BigBrainHandler, BrainAssignment | | |
| `SAIN/Plugin/ConfigEditingTracker.cs` | 96 | ConfigEditingTracker | | |
| `SAIN/Plugin/ModDetection.cs` | 150 | ModDetection, FikaInterop | | |
| `SAIN/Plugin/PresetHandler.cs` | 177 | PresetHandler | | |
| `SAIN/Plugin/SAINDifficulty.cs` | 13 | SAINDifficulty | | |
| `SAIN/Plugin/SAINDifficultyClass.cs` | 869 | SAINDifficultyClass | | |
| `SAIN/Plugin/SAINEnableClass.cs` | 268 | SAINEnableClass | | |
| `SAIN/Preset/BotTypeDefinitions.cs` | 476 | BotType, BotTypeDefinitions | | |
| `SAIN/Preset/DifficultySettings.cs` | 49 | DifficultySettings | | |
| `SAIN/Preset/ISettingsGroup.cs` | 14 | ISettingsGroup | | |
| `SAIN/Preset/SAINPresetClass.cs` | 271 | SAINPresetClass, BasePreset | | |
| `SAIN/Preset/SAINPresetDefinition.cs` | 48 | SAINPresetDefinition | | |
| `SAIN/Preset/SettingsGroupBase.cs` | 66 | SettingsGroupBase<T> | | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs` | 339 | SAINBotSettingsClass | | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs` | 41 | SAINSettingsClass | | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs` | 55 | SAINSettingsGroupClass | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs` | 179 | SAINAimingSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs` | 15 | SAINBossSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINChangeSettings.cs` | 5 | SAINChangeSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs` | 80 | SAINCoreSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs` | 78 | SAINGrenadeSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINHearingSettings.cs` | 5 | SAINHearingSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLaySettings.cs` | 5 | SAINLaySettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs` | 117 | SAINLookSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs` | 91 | SAINMindSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs` | 52 | SAINMoveSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINPatrolSettings.cs` | 5 | SAINPatrolSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs` | 36 | SAINScatterSettings | | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs` | 50 | SAINShootSettings | | |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs` | 52 | BotPersonalityEditor | | |
| `SAIN/Preset/Editor/BotSelectionClass.cs` | 230 | BotSelectionClass | | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs` | 122 | BotSettingsEditor | | |
| `SAIN/Preset/Editor/Category.cs` | 55 | Category | | |
| `SAIN/Preset/Editor/EditTabsClass.cs` | 133 | EditTabsClass, TabClass, EEditorTab | | |
| `SAIN/Preset/Editor/GUITabs.cs` | 254 | GUITabs | | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs` | 92 | PresetEditorDefaults | | |
| `SAIN/Preset/Editor/PresetSelection.cs` | 276 | PresetSelection | | |
| `SAIN/Preset/Editor/SAINEditor.cs` | 219 | SAINEditor | | |
| `SAIN/Preset/Editor/SAINLayout.cs` | 386 | SAINLayout | | |
| `SAIN/Preset/Editor/SettingsContainer.cs` | 40 | SettingsContainer | | |
| `SAIN/Preset/Editor/SettingsContainers.cs` | 18 | SettingsContainers | | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs` | 1377 | AttributesGUI, ConfigParams | | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs` | 189 | NameAndDescriptionAttribute, StringAttribute, NameAttribute, DescriptionAttribute, CategoryAttribute, SectionAttribute, DefaultFloatAttribute, MinMaxAttribute, DifficultyModAttribute, PercentageAttribute, Percentage0to1Attribute, Percentage01to99Attribute, GUIValuesAttribute, DefaultDictionaryAttribute, DefaultListAttribute, AdvancedAttribute, DeveloperOptionAttribute, SimpleValueAttribute, DebugAttribute, ExperimentalAttribute, HiddenAttribute, CopyValueAttribute, BoolAttribute, BaseAttribute, EListType | | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs` | 183 | ConfigInfoClass | | |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs` | 59 | GUIEntryConfig | | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs` | 247 | ApplyToStyle | | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs` | 693 | BuilderClass, SearchParams, GUIParams, EGUIConfig | | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs` | 36 | ButtonsClass | | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs` | 125 | EGraynessLevel, ColorsClass | | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs` | 85 | CursorSettings | | |
| `SAIN/Preset/Editor/Util/EditorEnum.cs` | 51 | ColorNames, Style | | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs` | 243 | ModifyLists | | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs` | 127 | MouseFunctions, MouseDragClass | | |
| `SAIN/Preset/Editor/Util/RectLayout.cs` | 45 | RectLayout | | |
| `SAIN/Preset/Editor/Util/Sounds.cs` | 65 | Sounds | | |
| `SAIN/Preset/Editor/Util/StylesClass.cs` | 321 | StylesClass, DynamicStyle | | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs` | 159 | TexturesClass | | |
| `SAIN/Preset/GearStealthValues/EEquipmentType.cs` | 11 | EEquipmentType | | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs` | 151 | GearStealthValuesClass | | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs` | 13 | ItemStealthValue | | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs` | 87 | GlobalSettingsClass | | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs` | 204 | AimSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs` | 28 | CloneSettingsClass | | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs` | 647 | HearingSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs` | 66 | HitEffectSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/ISAINSettings.cs` | 14 | ISAINSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs` | 63 | LocationSettingsClass | | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs` | 314 | MindSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs` | 117 | MoveSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs` | 351 | PowerCalcSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs` | 34 | SAINSettingsBase<T> | | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs` | 421 | ShootSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs` | 173 | SquadTalkSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs` | 90 | SteeringSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs` | 81 | TalkSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs` | 70 | BotBrains | | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs` | 175 | EBrain, AIBrains | | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs` | 54 | AILimitSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs` | 45 | CoverSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs` | 133 | DebugOverlaySettings, DebugGizmoSettings, DebugLogSettings, DebugSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs` | 26 | DoorSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/ExtractSettings.cs` | 10 | ExtractSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs` | 31 | FlashlightSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs` | 65 | GeneralSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs` | 23 | JokeSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs` | 21 | LayerSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs` | 26 | LootingBotsSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/PerformanceSettings.cs` | 13 | PerformanceSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs` | 38 | VanillaBotSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs` | 34 | LightNVGSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs` | 36 | LookSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs` | 56 | NotLookingSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs` | 170 | TimeSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs` | 15 | VisionDistanceSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs` | 40 | ElevationVisionSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs` | 113 | VisionSpeedSettings, PeripheralVisionSettings, ThirdPartySettings, PartsVisibilitySettings, MovementVisibilitySettings, PoseVisibilitySettings | | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs` | 594 | PersonalityDefaultsClass | | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs` | 76 | PersonalityManagerClass | | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs` | 63 | PersonalitySettingsClass | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs` | 79 | PersonalityAssignmentSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs` | 20 | PersonalityBehaviorSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs` | 35 | PersonalityCoverSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs` | 122 | PersonalityGeneralSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs` | 28 | PersonalityRushSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs` | 52 | PersonalitySearchSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs` | 43 | PersonalityTalkSettings | | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttributes | | |
| `SAIN/Types/PlayerSmoothing.cs` | 221 | PredictivePositionSmoother, SmoothingDebugger | | |
| `SAIN/Types/RotationTypes.cs` | 33 | TurnSettings, EBotLookMode, EBotLookSmoothingMode | | |
| `SAIN/Types/predictivesmooth.cs` | 153 | BotTurnData, SmoothTurnConfig, PredictiveLookSmoothing | | |
| `SAIN/Types/Jobs/JobInterfaces.cs` | 35 | IBotRaycastJobSingleOwner, IBotRaycastJobSingleTarget, IDisposableJobFor, IRaycastJob | | |
| `SAIN/Types/Jobs/RaycastJob.cs` | 228 | RaycastJob, PathVisionJob | | |
| `SAIN/Types/Jobs/SainJobTemplate.cs` | 162 | ISainJob, SainJobTemplate | | |
| `SAIN/Types/Jobs/VectorJobTypes.cs` | 32 | RandomDir | | |
| `SAINServerMod/SAINServermodMetadata.cs` | 20 | SAINServermodMetadata | | |
| `SAINServerMod/Models/Preset/Personalities/EPersonality.cs` | 19 | EPersonality | | |
| `SAINServerMod/Models/Preset/Personalities/NicknamesModel.cs` | 19 | NicknamesModel | | |
| `SAINServerMod/OnLoad/PreSptLoad.cs` | 14 | PreSptLoad | | |
| `SAINServerMod/Routers/Static/SAINStaticRouter.cs` | 21 | SAINStaticRouter | | |
| `SAINServerMod/Services/ConfigService.cs` | 23 | ConfigService | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Interfaces.cs:7` | enum | `ESAINTickState` | public |  | |
| `SAIN/Interfaces.cs:19` | interface | `IBotClass` | public | IDisposable | |
| `SAIN/Interfaces.cs:34` | interface | `IBotDecisionClass` | public |  | |
| `SAIN/Logger.cs:11` | class | `Logger` | internal static |  | |
| `SAIN/SAINEnum.cs:3` | enum | `ECombatDecision` | public |  | |
| `SAIN/SAINEnum.cs:25` | enum | `ESelfActionType` | public |  | |
| `SAIN/SAINEnum.cs:34` | enum | `FriendlyFireStatus` | public |  | |
| `SAIN/SAINEnum.cs:41` | enum | `EHeardFromPeaceBehavior` | public |  | |
| `SAIN/SAINEnum.cs:49` | enum | `EWeaponClass` | public |  | |
| `SAIN/SAINEnum.cs:64` | enum | `ECaliber` | public |  | |
| `SAIN/SAINEnum.cs:101` | enum | `CoverStatus` | public |  | |
| `SAIN/SAINEnum.cs:110` | enum | `LeanSetting` | public |  | |
| `SAIN/SAINEnum.cs:117` | enum | `ESquadDecision` | public |  | |
| `SAIN/SAINEnum.cs:133` | enum | `SAINSoundType` | public |  | |
| `SAIN/SAINEnum.cs:164` | enum | `ELocation` | public |  | |
| `SAIN/SAINEnum.cs:183` | enum | `EPathDistance` | public |  | |
| `SAIN/SAINEnum.cs:193` | enum | `StyleState` | public |  | |
| `SAIN/SAINEnum.cs:205` | enum | `AILimitSetting` | public |  | |
| `SAIN/SAINPlugin.cs:21` | class | `SAINPlugin` | public | BaseUnityPlugin | |
| `SAIN/Classes/ExpirableBool.cs:6` | class | `ExpirableBool` | public |  | |
| `SAIN/Classes/ExtractPositionFinder.cs:13` | class | `ExtractPositionFinder` | public |  | |
| `SAIN/Classes/PlayerTransformClass.cs:8` | class | `PlayerTransformClass` | public sealed |  | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:10` | class | `BotBackpackDropClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/BotBase.cs:15` | class | `BotBase` | public abstract | IBotClass | |
| `SAIN/Classes/Bot/BotBase.cs:77` | class | `BotComponentClassBase` | public abstract | BotBase | |
| `SAIN/Classes/Bot/BotBase.cs:125` | class | `BotSubClass<T>` | public abstract | BotBase(sainClass.Bot) | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:11` | class | `BotBusyHandsDetector` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:6` | class | `BotGlobalEventsClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/BotWeightManagement.cs:10` | class | `BotWeightManagement` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:6` | class | `CurrentTargetClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:7` | class | `GrenadeTrackerClass` | public |  | |
| `SAIN/Classes/Bot/OperationResult.cs:3` | struct | `OperationResult` | public |  | |
| `SAIN/Classes/Bot/SAINAILimit.cs:8` | class | `SAINAILimit` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:12` | class | `SAINActivationClass` | public | BotComponentClassBase(botComponent) | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:12` | class | `SAINBotUnstuckClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:14` | enum | `CoverFinderState` | public |  | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:20` | enum | `ECoverSeekingState` | public |  | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:29` | class | `SAINCoverClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/SAINNotLooking.cs:7` | class | `SAINNotLooking` | public static |  | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:12` | class | `BotDecisionManager` | public | BotSubClass<SAINDecisionClass>(decisionClass), IBotClass | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:7` | class | `DogFightDecisionClass` | public | BotBase | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:12` | class | `EnemyDecisionClass` | public | BotBase | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:5` | class | `SAINDecisionClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:7` | class | `SAINSelfActionClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:13` | class | `SelfActionDecisionClass` | public | BotBase | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:10` | class | `SquadDecisionClass` | public | BotBase | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:6` | struct | `DoorDataStruct` | public |  | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:10` | class | `DoorOpener` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:15` | class | `Enemy` | public | BotBase, ISPlayer | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:11` | struct | `EnemyData` | public readonly |  | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:20` | class | `EnemyBase` | public abstract |  | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:6` | class | `EnemyKnownChecker` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:7` | class | `EnemyEvents` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:94` | class | `EnemyToggleEvent` | public | ToggleEventForObject<Enemy> | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:100` | class | `EnemyToggleEventTimeTracked` | public | ToggleEventForObjectTimeTracked<Enemy> | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:10` | class | `EnemyHearing` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:8` | struct | `PathVisibilityConfig` | public readonly |  | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:35` | struct | `BotVisiblePathNode` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:55` | class | `SAINEnemyPath` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:9` | class | `EnemyKnownPlaces` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:9` | struct | `PlaceData` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:17` | enum | `EEnemyPlaceType` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:25` | class | `EnemyPlace` | public | IDisposable | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:9` | class | `EnemyAim` | public | EnemyBase | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:8` | class | `SAINEnemyStatus` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:6` | class | `EnemyAnglesClass` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:8` | class | `EnemyGainSightClass` | public static |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:226` | enum | `SeenSpeedCheck` | private |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:9` | class | `EnemyPartDataClass` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:6` | class | `EnemyPartsClass` | public |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:6` | class | `EnemyVisionClass` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:7` | class | `EnemyVisionDistanceClass` | public | EnemyBase | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:5` | class | `RaycastResult` | public |  | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:7` | class | `EnemyControllerEvents` | public | BotSubClass<SAINEnemyController>, IBotClass | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:7` | class | `EnemyList` | public | List<Enemy> | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:9` | enum | `EBotListSortType` | public |  | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:10` | class | `EnemyListController` | public | BotSubClass<SAINEnemyController>, IBotClass | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:8` | class | `SAINEnemyController` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:7` | class | `BotDifficultyClass` | public | BotBase | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:8` | class | `BotProfile` | public | BotBase | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:9` | class | `BotSquadContainer` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:14` | class | `BotWeaponInfoClass` | public | BotBase | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:12` | class | `SAINBotInfoClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:9` | class | `AimHitEffectClass` | public | BotBase | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:7` | class | `BodyPartHitEffectClass` | public | BotBase | |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:5` | class | `BodyPartStatus` | public |  | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:6` | class | `BotHitByEnemyClass` | public | BotBase | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:7` | class | `BotSurgery` | public | BotBase | |
| `SAIN/Classes/Bot/Medical/EInjurySeverity.cs:3` | enum | `EInjurySeverity` | public |  | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:10` | class | `SAINBotHitReaction` | public | BotBase | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:13` | class | `SAINBotMedicalClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Memory/EExtractReason.cs:3` | enum | `EExtractReason` | public |  | |
| `SAIN/Classes/Bot/Memory/EExtractStatus.cs:3` | enum | `EExtractStatus` | public |  | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:8` | class | `HealthTracker` | public | BotBase | |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:7` | class | `LocationTracker` | public | BotBase | |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:6` | class | `SAINExtract` | public |  | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:8` | class | `SAINMemoryClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:11` | class | `BlindFireController` | public | BotBase, IBotClass | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:7` | struct | `BotPathCorner` | public |  | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:25` | struct | `CornerMoveData` | public |  | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:12` | interface | `IBotPathFinder` | public |  | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:40` | class | `BotPathDataManual` | public | IBotPathData | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:724` | class | `Util` | private static |  | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:10` | enum | `EDogFightStatus` | public |  | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:18` | class | `DogFight` | public | BotBase | |
| `SAIN/Classes/Bot/Mover/EBotCornerStatus.cs:3` | enum | `EBotCornerStatus` | public |  | |
| `SAIN/Classes/Bot/Mover/EBotCornerType.cs:3` | enum | `EBotCornerType` | public |  | |
| `SAIN/Classes/Bot/Mover/EBotMoveStatus.cs:3` | enum | `EBotMoveStatus` | public |  | |
| `SAIN/Classes/Bot/Mover/EBotSprintStatus.cs:3` | enum | `EBotSprintStatus` | public |  | |
| `SAIN/Classes/Bot/Mover/ESprintUrgency.cs:3` | enum | `ESprintUrgency` | public |  | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:8` | interface | `IBotPathData` | public | IDisposable | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:11` | class | `LeanClass` | public | BotBase | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:11` | class | `PoseClass` | public | BotBase | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:10` | class | `ProneClass` | public | BotBase | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:11` | class | `SAINMoverClass` | public | BotComponentClassBase, IBotPathFinder | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:10` | class | `SAINVaultClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:210` | class | `SAINVaultPoint` | public sealed |  | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:5` | class | `SmoothDampenedFloat` | public |  | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:12` | class | `SAINSearchClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:7` | class | `SearchDeciderClass` | public | BotSubClass<SAINSearchClass> | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:8` | enum | `EPathCalcFailReason` | public |  | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:21` | class | `SearchPathFinder` | public | BotSubClass<SAINSearchClass> | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:3` | struct | `SearchReasonsStruct` | public |  | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:9` | enum | `ENotSearchReason` | public |  | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:17` | struct | `WantSearchReasonsStruct` | public |  | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:24` | enum | `ENotWantToSearchReason` | public |  | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:36` | enum | `EWantToSearchReason` | public |  | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:56` | enum | `ECantStartReason` | public |  | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:9` | class | `FlashLightDazzleClass` | public | BotBase | |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:11` | class | `SAINBotLookClass` | public | BotBase | |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs:7` | class | `SAINBotSpaceAwareness` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:7` | class | `SAINFriendlyFireClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:9` | class | `SAINVisionClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:8` | class | `BotSound` | public |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:31` | struct | `SoundInfoData` | public |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:42` | class | `SoundDispersionData` | public |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:66` | class | `SoundRangeData` | public |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:80` | class | `SoundRangeModifiers` | public |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:106` | class | `SoundResultsData` | public |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:126` | class | `BulletData` | public |  | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:10` | class | `HearingAnalysisClass` | public | BotSubClass<SAINHearingSensorClass>(hearing), IBotClass | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:12` | class | `HearingDispersionClass` | public | BotSubClass<SAINHearingSensorClass>(hearing), IBotClass | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:13` | class | `HearingInputClass` | public | BotSubClass<SAINHearingSensorClass>, IBotClass | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:10` | class | `SAINHearingSensorClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:6` | struct | `SoundStruct` | public |  | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:47` | class | `HeardSoundSteeringClass` | public | BotSubClass<SAINSteeringClass>, IBotClass | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:7` | class | `RandomLookClass` | public | BotSubClass<SAINSteeringClass> | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:10` | class | `SAINSteeringClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:8` | class | `SteerPriorityClass` | public | BotSubClass<SAINSteeringClass>(steering) | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:16` | class | `EnemyTalk` | public | BotBase | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:12` | class | `GroupTalk` | public | BotBase | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:8` | class | `SAINBotTalkClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:477` | struct | `BotTalkPackage` | public |  | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:489` | struct | `PhraseInfo` | public |  | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:10` | class | `AimClass` | public | BotComponentClassBase, IBotClass | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:9` | class | `AimDownSightsController` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:196` | enum | `EAimDownSightsStatus` | public |  | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:8` | class | `BotLightController` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:6` | class | `BotMagazineWeapon` | public |  | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:13` | class | `Firemode` | public |  | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:11` | class | `Firerate` | public |  | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:9` | class | `ManualShootClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:11` | class | `Recoil` | public | BotBase(sain) | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:14` | class | `SAINBotSuppressClass` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:10` | class | `SAINShootData` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:3` | class | `SuppressionConfig` | public |  | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionHelpers.cs:7` | class | `SuppressionHelpers` | public static |  | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:6` | class | `BotGrenadeManager` | public | BotComponentClassBase | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:12` | class | `GrenadeVelocityTracker` | public | MonoBehaviour | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:68` | class | `GrenadeReactionClass` | public | BotSubClass<BotGrenadeManager>, IBotClass | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:9` | class | `GrenadeThrowDecider` | public | BotSubClass<BotGrenadeManager>, IBotDecisionClass | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:14` | class | `BotExtractManager` | public | BotManagerBase(botController) | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:9` | class | `BotHearingClass` | public | BotManagerBase | |
| `SAIN/Classes/BotManager/BotManagerBase.cs:7` | class | `BotManagerBase` | public abstract |  | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:9` | class | `BotSpawnController` | public | BotManagerBase | |
| `SAIN/Classes/BotManager/BotSquads.cs:9` | class | `BotSquads` | public | BotManagerBase(botController) | |
| `SAIN/Classes/BotManager/MemberInfo.cs:7` | class | `MemberInfo` | public |  | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:7` | class | `SAINWeatherClass` | public | BotManagerBase | |
| `SAIN/Classes/BotManager/Squad.cs:17` | class | `Squad` | public |  | |
| `SAIN/Classes/BotManager/Squad.cs:157` | enum | `ESearchPointType` | public |  | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:9` | class | `SquadPersonalityManager` | public |  | |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:3` | class | `SquadPersonalitySettings` | public |  | |
| `SAIN/Classes/BotManager/TimeClass.cs:9` | class | `TimeClass` | public | BotManagerBase | |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:5` | class | `BotJobsClass` | public | BotManagerBase(botController) | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:12` | struct | `PlayerTickData` | public |  | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:62` | struct | `PlayerTickJob` | public | IJobFor | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:91` | class | `DirectionDataJob` | public | BotManagerBase | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:14` | class | `EnemyPathVisibilityRaycastJob` | public | SainJobTemplate, IDisposable | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:10` | class | `EnemyPlaceRaycastJob` | public | BotManagerBase | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:12` | struct | `CalcEnemyPlaceJob` | public | IJobFor | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:12` | class | `FlashlightRaycastJob` | public | SainJobTemplate, IDisposable | |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:8` | class | `JobManager` | public | IDisposable | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:13` | class | `RandomVisiblePointGeneratorJob` | public | SainJobTemplate, IDisposable | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:13` | class | `VisionRaycastJob` | public | BotManagerBase | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:10` | class | `CoverAnalyzer` | public | BotBase(bot) | |
| `SAIN/Classes/Coverfinder/CoverData.cs:7` | class | `CoverData` | public |  | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:3` | class | `CoverHitCounts` | public |  | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:14` | class | `CoverPointClass` | public |  | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:74` | class | `CoverPointBotDataClass` | public |  | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:329` | class | `CoverPoint` | public |  | |
| `SAIN/Classes/Coverfinder/PathData.cs:6` | class | `PathData` | public |  | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:5` | struct | `SainBotColliderData` | public |  | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:6` | class | `SainBotCoverData` | public |  | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:166` | struct | `BotColliderQueryParams` | public |  | |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:5` | class | `SpottedCoverPoint` | public |  | |
| `SAIN/Classes/Player/AIDataBase.cs:5` | class | `AIDataBase` | public abstract |  | |
| `SAIN/Classes/Player/AISoundData.cs:7` | struct | `AISoundData` | public |  | |
| `SAIN/Classes/Player/BodyPartsClass.cs:9` | class | `BodyPartsClass` | public | PlayerComponentBase | |
| `SAIN/Classes/Player/BodyPartsClass.cs:140` | class | `PartToBoneTypes` | private static |  | |
| `SAIN/Classes/Player/DeviceMode.cs:6` | enum | `DeviceMode` | public |  | |
| `SAIN/Classes/Player/FlashLightClass.cs:11` | class | `FlashLightClass` | public | PlayerComponentBase(component) | |
| `SAIN/Classes/Player/LightDetectionClass.cs:8` | class | `LightDetectionClass` | public | PlayerComponentBase(component) | |
| `SAIN/Classes/Player/OtherPlayersData.cs:6` | class | `OtherPlayersData` | public | PlayerComponentBase | |
| `SAIN/Classes/Player/PartDictionary.cs:6` | class | `PartDictionary` | public | Dictionary<EBodyPart, SAINBodyPart> | |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:5` | class | `PlayerAISoundPlayer` | public | AIDataBase | |
| `SAIN/Classes/Player/PlayerComponentBase.cs:9` | class | `PlayerComponentBase` | public abstract | IDisposable | |
| `SAIN/Classes/Player/PlayerData.cs:10` | class | `OtherPlayerData` | public |  | |
| `SAIN/Classes/Player/PlayerData.cs:33` | class | `OtherPlayerLoSData` | public |  | |
| `SAIN/Classes/Player/PlayerData.cs:156` | struct | `BodyColliderLoSData` | public |  | |
| `SAIN/Classes/Player/PlayerLocationClass.cs:5` | class | `PlayerLocationClass` | public | AIDataBase | |
| `SAIN/Classes/Player/PlayerMovementController.cs:14` | class | `PlayerMovementController` | public |  | |
| `SAIN/Classes/Player/PlayerMovementController.cs:354` | class | `Util` | public static |  | |
| `SAIN/Classes/Player/PlayerSoundController.cs:12` | class | `PlayerSoundController` | public sealed | PlayerComponentBase(player) | |
| `SAIN/Classes/Player/SAINAIData.cs:7` | class | `SAINAIData` | public | PlayerComponentBase | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:9` | class | `AIGearModifierClass` | public | AIDataBase(sAINAIData) | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:10` | class | `SAINEquipmentClass` | public | PlayerComponentBase | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:9` | class | `GearInfo` | public |  | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:12` | class | `WeaponInfo` | public |  | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:295` | enum | `EModType` | public |  | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:304` | class | `OpticAIConfig` | public |  | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:6` | class | `PersonActiveClass` | public |  | |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs:3` | class | `GameWorldBase` | public abstract |  | |
| `SAIN/Classes/PlayerManager/IGameWorldClass.cs:3` | interface | `IGameWorldClass` | public |  | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:10` | class | `DoorHandler` | public | GameWorldBase, IGameWorldClass | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:6` | class | `LocationClass` | public | GameWorldBase, IGameWorldClass | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:8` | class | `PlayerSpawnTracker` | public |  | |
| `SAIN/Components/BotComponent.cs:24` | class | `BotComponent` | public | BotComponentBase, ISPlayer | |
| `SAIN/Components/BotComponentBase.cs:9` | class | `BotComponentBase` | public abstract | MonoBehaviour, IDisposable | |
| `SAIN/Components/BotManagerComponent.cs:13` | class | `BotManagerComponent` | public | MonoBehaviour | |
| `SAIN/Components/CoverFinderComponent.cs:15` | class | `CoverFinderComponent` | public | BotComponentBase | |
| `SAIN/Components/ExtractFinderComponent.cs:13` | class | `ExtractFinderComponent` | public | MonoBehaviour | |
| `SAIN/Components/GameWorldComponent.cs:15` | class | `GameWorldComponent` | public | MonoBehaviour | |
| `SAIN/Components/GrenadeController.cs:16` | class | `GrenadeController` | public | BotManagerBase(controller) | |
| `SAIN/Components/ISPlayer.cs:5` | interface | `ISPlayer` | public |  | |
| `SAIN/Components/PlayerComponent.cs:21` | class | `PlayerComponent` | public | MonoBehaviour, IDisposable, ISPlayer | |
| `SAIN/Extensions/BotExtensions.cs:8` | class | `BotExtensions` | public static |  | |
| `SAIN/Extensions/PlayerDataExtensions.cs:10` | class | `PlayerDataExtensions` | public static |  | |
| `SAIN/Helpers/ComponentHelpers.cs:8` | class | `ComponentHelpers` | internal |  | |
| `SAIN/Helpers/DebugGizmos.cs:13` | class | `DebugLabel` | public sealed |  | |
| `SAIN/Helpers/DebugGizmos.cs:23` | struct | `DebugGizmo` | public |  | |
| `SAIN/Helpers/DebugGizmos.cs:30` | class | `DebugGizmos` | public |  | |
| `SAIN/Helpers/EnumValues.cs:9` | class | `EnumValues` | internal static |  | |
| `SAIN/Helpers/EnumValues.cs:11` | class | `WildSpawn` | internal static |  | |
| `SAIN/Helpers/Extensions.cs:15` | class | `Extensions` | public static |  | |
| `SAIN/Helpers/HelpersGClass.cs:10` | class | `HelpersGClass` | internal |  | |
| `SAIN/Helpers/HelpersGClass.cs:28` | class | `TemporaryStatModifiers` | public |  | |
| `SAIN/Helpers/HelpersGClass.cs:55` | class | `CoreOverrides` | public |  | |
| `SAIN/Helpers/HelpersGClass.cs:76` | class | `EFTCoreSettings` | public |  | |
| `SAIN/Helpers/HelpersGClass.cs:132` | class | `EFTBotSettings` | public |  | |
| `SAIN/Helpers/JsonUtility.cs:12` | enum | `JsonEnum` | public |  | |
| `SAIN/Helpers/JsonUtility.cs:18` | class | `JsonUtility` | public static |  | |
| `SAIN/Helpers/JsonUtility.cs:72` | class | `Load` | public static |  | |
| `SAIN/Helpers/ListHelpers.cs:6` | class | `ListHelpers` | internal static |  | |
| `SAIN/Helpers/MathHelpers.cs:6` | class | `MathHelpers` | public static |  | |
| `SAIN/Helpers/NavMeshHelpers.cs:9` | class | `NavMeshHelpers` | public static |  | |
| `SAIN/Helpers/Reflection.cs:6` | class | `Reflection` | internal |  | |
| `SAIN/Helpers/SAINSoundTypeHandler.cs:6` | class | `SAINSoundTypeHandler` | public |  | |
| `SAIN/Helpers/ShootHelpers.cs:6` | class | `Shoot` | public |  | |
| `SAIN/Helpers/Vector.cs:8` | class | `Vector` | public static |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:6` | class | `ToggleEventBase` | public abstract |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:21` | class | `ToggleEventTimeTrackBase` | public abstract | ToggleEventBase | |
| `SAIN/Helpers/Events/ToggleEvent.cs:53` | class | `ToggleEventForObjectTimeTracked<T>` | public | ToggleEventTimeTrackBase | |
| `SAIN/Helpers/Events/ToggleEvent.cs:75` | class | `ToggleEventForObject<T>` | public | ToggleEventBase | |
| `SAIN/Helpers/Events/ToggleEvent.cs:99` | class | `ToggleEvent` | public | ToggleEventBase | |
| `SAIN/Helpers/Events/ToggleEvent.cs:116` | class | `ToggleEventTimeTracked` | public | ToggleEventTimeTrackBase | |
| `SAIN/Helpers/Events/ToggleEvent.cs:133` | class | `ToggleEvent<A>` | public | ToggleEventBase | |
| `SAIN/Helpers/Events/ToggleEvent.cs:153` | class | `ToggleEvent<A, B>` | public | ToggleEventBase | |
| `SAIN/Helpers/Events/ToggleEvent.cs:170` | class | `ToggleEvent<A, B, C>` | public | ToggleEventBase | |
| `SAIN/Interop/SAINExternal.cs:14` | class | `SAINExternal` | public static |  | |
| `SAIN/Interop/SAINExternal.cs:268` | enum | `ECombatReason` | public |  | |
| `SAIN/Interop/SAINInterop.cs:16` | class | `SAINInterop` | internal static |  | |
| `SAIN/Interop/SAINInterop.cs:290` | class | `ExtractionInfo` | public |  | |
| `SAIN/Layers/BotAction.cs:11` | interface | `IBotAction` | public |  | |
| `SAIN/Layers/BotAction.cs:22` | class | `BotAction` | public abstract | CustomLogic(botOwner), IBotAction | |
| `SAIN/Layers/DebugOverlay.cs:13` | class | `DebugOverlay` | public static |  | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:10` | class | `SAINAvoidThreatLayer` | internal | SAINLayer(bot, priority, Name, ESAINLayer.AvoidThreat) | |
| `SAIN/Layers/SAINLayer.cs:12` | class | `SAINLayer` | public abstract | CustomLayer | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:8` | class | `CombatSoloLayer` | internal | SAINLayer(bot, priority, Name, ESAINLayer.Combat) | |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:8` | class | `DogFightAction` | internal | BotAction(bot, "Dog Fight"), IBotAction | |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs:7` | class | `FreezeAction` | internal | BotAction(bot, nameof(FreezeAction)), IBotAction | |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:7` | class | `FightZombiesAction` | internal | BotAction(bot, "Fight Zombies"), IBotAction | |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:31` | class | `MeleeAttackAction` | internal | BotAction | |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:8` | class | `MoveToEngageAction` | internal | BotAction(bot, nameof(MoveToEngageAction)), IBotAction | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:10` | class | `RushEnemyAction` | internal | BotAction(bot, nameof(RushEnemyAction)), IBotAction | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:12` | class | `SearchAction` | internal | BotAction(bot, "Search"), IBotAction | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:11` | class | `StandAndShootAction` | public | BotAction(bot, nameof(StandAndShootAction)), IBotAction | |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:7` | class | `ThrowGrenadeAction` | public | BotAction(bot, nameof(ThrowGrenadeAction)), IBotAction | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:9` | class | `DoSurgeryAction` | internal | BotAction(botOwner, "Surgery"), IBotAction | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:12` | class | `SeekCoverAction` | internal | BotAction(bot, nameof(SeekCoverAction)), IBotAction | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:11` | class | `ShiftCoverAction` | internal | BotAction(bot, nameof(ShiftCoverAction)), IBotAction | |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:10` | class | `CombatSquadLayer` | internal | SAINLayer(botOwner, priority, Name, ESAINLayer.Squad) | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:9` | class | `FollowSearchParty` | internal | BotAction(bot, nameof(FollowSearchParty)), IBotAction | |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:8` | class | `RegroupAction` | internal | BotAction(bot, nameof(RegroupAction)), IBotAction | |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:7` | class | `SuppressAction` | internal | BotAction(bot, nameof(SuppressAction)), IBotAction | |
| `SAIN/Layers/Debug/CrawlAction.cs:9` | class | `CrawlAction` | internal | BotAction(bot, nameof(CrawlAction)), IBotAction | |
| `SAIN/Layers/Debug/DebugLayer.cs:7` | class | `DebugLayer` | internal | SAINLayer | |
| `SAIN/Layers/Debug/RunningAction.cs:9` | class | `RunningAction` | internal | BotAction(bot, nameof(RunningAction)), IBotAction | |
| `SAIN/Layers/Extract/ExtractAction.cs:15` | class | `ExtractAction` | internal | BotAction(bot, "Extract"), IBotAction | |
| `SAIN/Layers/Extract/ExtractLayer.cs:11` | class | `ExtractLayer` | internal | SAINLayer | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:10` | class | `LootingBotsInterop` | internal static |  | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:8` | class | `SAINLootingBotsIntegration` | public |  | |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:7` | class | `FlashBangedLayer` | internal | SAINLayer | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:11` | class | `PeacefulLayer` | internal | SAINLayer | |
| `SAIN/Models/Direction/DirectionCache.cs:8` | class | `DirectionCache` | public sealed |  | |
| `SAIN/Models/Direction/DirectionData.cs:9` | class | `DirectionData` | public sealed |  | |
| `SAIN/Models/Enums/EBackpackStatus.cs:3` | enum | `EBackpackStatus` | public |  | |
| `SAIN/Models/Enums/ECoverFinderStatus.cs:3` | enum | `ECoverFinderStatus` | public |  | |
| `SAIN/Models/Enums/EEnemyAction.cs:3` | enum | `EEnemyAction` | public |  | |
| `SAIN/Models/Enums/EEnemySteerDir.cs:3` | enum | `EEnemySteerDir` | public |  | |
| `SAIN/Models/Enums/EHitReaction.cs:3` | enum | `EHitReaction` | public |  | |
| `SAIN/Models/Enums/EPeacefulAction.cs:3` | enum | `EPeacefulAction` | public |  | |
| `SAIN/Models/Enums/ERaycastCheck.cs:3` | enum | `ERaycastCheck` | public |  | |
| `SAIN/Models/Enums/ERaycastPart.cs:3` | enum | `ERaycastPart` | public |  | |
| `SAIN/Models/Enums/ESAINLayer.cs:3` | enum | `ESAINLayer` | public |  | |
| `SAIN/Models/Enums/ESearchMove.cs:3` | enum | `ESearchMove` | public |  | |
| `SAIN/Models/Enums/EShootReason.cs:3` | enum | `EShootReason` | public |  | |
| `SAIN/Models/Enums/ESoundDispersionType.cs:3` | enum | `ESoundDispersionType` | public |  | |
| `SAIN/Models/Enums/ESquadPersonality.cs:3` | enum | `ESquadPersonality` | public |  | |
| `SAIN/Models/Enums/ESquadRole.cs:3` | enum | `ESquadRole` | public |  | |
| `SAIN/Models/Enums/ESteerPriority.cs:3` | enum | `ESteerPriority` | public |  | |
| `SAIN/Models/Enums/ESuppressionState.cs:3` | enum | `ESuppressionState` | public |  | |
| `SAIN/Models/Enums/ETimeOfDay.cs:3` | enum | `ETimeOfDay` | public |  | |
| `SAIN/Models/PlayerData/EPlayerNavMeshDistance.cs:3` | enum | `EPlayerNavMeshDistance` | public |  | |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:7` | struct | `PlayerDirectionData` | public |  | |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:8` | class | `PlayerDistanceData` | public sealed |  | |
| `SAIN/Models/PlayerData/PlayerHeadData.cs:5` | class | `PlayerHeadData` | public sealed |  | |
| `SAIN/Models/PlayerData/PlayerNavData.cs:6` | class | `PlayerNavData` | public sealed |  | |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:5` | class | `PlayerVelocityData` | public sealed |  | |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:5` | class | `PlayerWeaponData` | public sealed |  | |
| `SAIN/Models/Preset/Personalities/EPersonality.cs:3` | enum | `EPersonality` | public |  | |
| `SAIN/Models/Preset/Personalities/NicknamesModel.cs:5` | class | `NicknamesModel` | public sealed |  | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:14` | class | `PersonalityDictionary` | public sealed | Dictionary<EPersonality, PersonalitySettingsClass> | |
| `SAIN/Models/Structs/DispersionValues.cs:3` | struct | `DispersionValues` | public |  | |
| `SAIN/Models/Structs/SAINBodyPart.cs:7` | struct | `SAINBodyPart` | public |  | |
| `SAIN/Models/Structs/SAINBodyPart.cs:21` | struct | `SAINBodyPartRaycast` | public |  | |
| `SAIN/Models/Structs/SAINHardCoverData.cs:3` | struct | `SAINHardCoverData` | public |  | |
| `SAIN/Models/Structs/SAINHearingReport.cs:6` | struct | `SAINHearingReport` | public |  | |
| `SAIN/Patches/FixPatches.cs:16` | class | `RunToEnemyUpdatePatch` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:129` | class | `EnableVaultPatch` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:148` | class | `FightShallReloadFixPatch` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:168` | class | `FixItemTakerPatch` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:183` | class | `FixItemTakerPatch2` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:197` | class | `RotateClampPatch` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:214` | class | `BotGroupAddEnemyPatch` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:233` | class | `BotMemoryAddEnemyPatch` | internal | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:252` | class | `StopSetToNavMeshPatch` | public | ModulePatch | |
| `SAIN/Patches/FixPatches.cs:272` | class | `StopSetToNavMeshPatch2` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:20` | class | `Helpers` | public static |  | |
| `SAIN/Patches/GenericPatches.cs:31` | class | `SetInHands_Empty` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:48` | class | `Proceed_Weapon_Patch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:63` | class | `SetInHands_Weapon_Stationary_Patch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:77` | class | `SetInHands_Knife_Patch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:92` | class | `SetInHands_Grenade_Patch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:115` | class | `SetInHands_Food_Patch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:144` | class | `SetInHands_Meds_Patch1` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:178` | class | `SetInHands_Meds_Patch2` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:212` | class | `SetInHands_QuickUse_Patch1` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:227` | class | `SetInHands_QuickUse_Patch2` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:246` | class | `BotOwnerActivatePatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:279` | class | `StopRequestExecutePatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:309` | class | `SetEnvironmentPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:323` | class | `AddPointToSearchPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:342` | class | `SetPanicPointPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:356` | class | `HaveSeenEnemyPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:381` | class | `TurnDamnLightOffPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:396` | class | `ShallKnowEnemyPatch` | internal | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:415` | class | `ShallKnowEnemyLatePatch` | internal | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:434` | class | `GrenadeThrownActionPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:456` | class | `GrenadeExplosionActionPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:474` | class | `BlockVoiceRequestsPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:498` | class | `BlockGrenadeThrowRequestsPatch` | public | ModulePatch | |
| `SAIN/Patches/GenericPatches.cs:518` | class | `BlockRequestPatch` | public | ModulePatch | |
| `SAIN/Patches/HearingPatches.cs:16` | class | `GrenadeCollisionPatch` | public | ModulePatch | |
| `SAIN/Patches/HearingPatches.cs:35` | class | `GrenadeCollisionPatch2` | public | ModulePatch | |
| `SAIN/Patches/HearingPatches.cs:49` | class | `TryPlayShootSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/HearingPatches.cs:64` | class | `OnWeaponModifiedPatch` | public | ModulePatch | |
| `SAIN/Patches/HearingPatches.cs:81` | class | `SoundClipNameCheckerPatch2` | public | ModulePatch | |
| `SAIN/Patches/HearingPatches.cs:110` | class | `TogglableSetPatch` | public | ModulePatch | |
| `SAIN/Patches/HearingPatches.cs:145` | class | `SpawnInHandsSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:13` | class | `SprintLookDirPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:64` | class | `PlayerSetPosePatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:98` | class | `MovementContextIsAIPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:116` | class | `CanBeSnappedPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:131` | class | `GlobalShootSettingsPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:146` | class | `StopShootCauseAnimatorPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:161` | class | `PoseStaminaPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:182` | class | `BotMoverManualUpdatePatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:210` | class | `BotMoverManualFixedUpdatePatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:224` | class | `AimStaminaPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:242` | class | `CrawlPatch` | public | ModulePatch | |
| `SAIN/Patches/MovementPatches.cs:261` | class | `EncumberedPatch` | public | ModulePatch | |
| `SAIN/Patches/TalkPatches.cs:9` | class | `PlayerHurtPatch` | public | ModulePatch | |
| `SAIN/Patches/TalkPatches.cs:30` | class | `PlayerTalkPatch` | public | ModulePatch | |
| `SAIN/Patches/TalkPatches.cs:68` | class | `BotTalkPatch` | public | ModulePatch | |
| `SAIN/Patches/TalkPatches.cs:115` | class | `BotTalkManualUpdatePatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:15` | class | `UpdateLightEnablePatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:107` | class | `UpdateLightEnablePatch2` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:132` | class | `ToggleNightVisionPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:178` | class | `DisableLookUpdatePatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:198` | class | `GlobalLookSettingsPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:214` | class | `NoAIESPPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:235` | class | `BotLightTurnOnPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:288` | class | `VisionSpeedPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:312` | class | `WeatherVisionPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:332` | class | `IsPointInVisibleSectorCallerPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:367` | class | `IsPointInVisibleSectorPatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:389` | class | `VisionDistancePatch` | public | ModulePatch | |
| `SAIN/Patches/VisionPatches.cs:410` | class | `CheckFlashlightPatch` | public | ModulePatch | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:11` | class | `BodyPartToShootPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:15` | class | `TreeSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:43` | class | `DoorSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:69` | class | `DoorBreachSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:84` | class | `DryShotPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:105` | class | `PlaySwitchHeadlightSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:131` | class | `LootingSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:157` | class | `AimSoundPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:12` | class | `BulletImpactPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:10` | class | `HearingSensorPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:14` | class | `OnMakingShotPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:13` | class | `RegisterShotPatch` | public | ModulePatch | |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:13` | class | `SoundClipNameCheckerPatch` | public | ModulePatch | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:10` | class | `EnableUsecPmcKhorovodPatch` | public | ModulePatch | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:34` | class | `EnableBearPmcKhorovodPatch` | public | ModulePatch | |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:14` | class | `RemoveSkillIssueController` | public | ModulePatch | |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:12` | class | `ActivateBotComponentPatch` | public | ModulePatch | |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:13` | class | `AddBotComponentPatch` | public | ModulePatch | |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:14` | class | `AddGameWorldPatch` | public | ModulePatch | |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:12` | class | `GetBotControllerPatch` | public | ModulePatch | |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:11` | class | `WorldTickPatch` | public | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:22` | class | `BotAimSteerPatch` | internal | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:45` | class | `HardAimDisablePatch1` | internal | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:68` | class | `HardAimDisablePatch2` | internal | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:99` | class | `PlayerHitReactionDisablePatch` | internal | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:117` | class | `HitAffectApplyPatch` | internal | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:140` | class | `DoHitAffectPatch` | internal | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:162` | class | `AimOffsetPatch` | internal | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:200` | class | `AimTimePatch` | public | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:389` | class | `SmoothTurnPatch` | public | ModulePatch | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:427` | class | `BotSteeringPitchLimitPatch` | public | ModulePatch | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:9` | class | `SetGrenadePatch` | public | ModulePatch | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:32` | class | `ResetGrenadePatch` | public | ModulePatch | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:50` | class | `DisableGrenadesPatch` | public | ModulePatch | |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:12` | class | `BotShootPatch` | public | ModulePatch | |
| `SAIN/Patches/UI/VersionLabelPatch.cs:8` | class | `VersionLabelPatch` | public | ModulePatch | |
| `SAIN/Plugin/AssemblyInfoClass.cs:10` | class | `AssemblyInfoClass` | public static |  | |
| `SAIN/Plugin/BigBrainHandler.cs:15` | class | `BigBrainHandler` | public static |  | |
| `SAIN/Plugin/BigBrainHandler.cs:94` | class | `BrainAssignment` | public static |  | |
| `SAIN/Plugin/ConfigEditingTracker.cs:8` | class | `ConfigEditingTracker` | internal static |  | |
| `SAIN/Plugin/ModDetection.cs:11` | class | `ModDetection` | public static |  | |
| `SAIN/Plugin/ModDetection.cs:33` | class | `FikaInterop` | public static |  | |
| `SAIN/Plugin/PresetHandler.cs:9` | class | `PresetHandler` | internal |  | |
| `SAIN/Plugin/SAINDifficulty.cs:3` | enum | `SAINDifficulty` | public |  | |
| `SAIN/Plugin/SAINDifficultyClass.cs:9` | class | `SAINDifficultyClass` | internal static |  | |
| `SAIN/Plugin/SAINEnableClass.cs:10` | class | `SAINEnableClass` | public static |  | |
| `SAIN/Preset/BotTypeDefinitions.cs:9` | class | `BotType` | public sealed |  | |
| `SAIN/Preset/BotTypeDefinitions.cs:18` | class | `BotTypeDefinitions` | public |  | |
| `SAIN/Preset/DifficultySettings.cs:6` | class | `DifficultySettings` | public | SAINSettingsBase<DifficultySettings>, ISAINSettings | |
| `SAIN/Preset/ISettingsGroup.cs:6` | interface | `ISettingsGroup` | public |  | |
| `SAIN/Preset/SAINPresetClass.cs:12` | class | `SAINPresetClass` | public |  | |
| `SAIN/Preset/SAINPresetClass.cs:261` | class | `BasePreset` | public abstract |  | |
| `SAIN/Preset/SAINPresetDefinition.cs:6` | class | `SAINPresetDefinition` | public sealed |  | |
| `SAIN/Preset/SettingsGroupBase.cs:8` | class | `SettingsGroupBase<T>` | public abstract | ISettingsGroup | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:13` | class | `SAINBotSettingsClass` | public | BasePreset | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:7` | class | `SAINSettingsClass` | public | SettingsGroupBase<SAINSettingsClass> | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:9` | class | `SAINSettingsGroupClass` | public |  | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:7` | class | `SAINAimingSettings` | public | SAINSettingsBase<SAINAimingSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs:6` | class | `SAINBossSettings` | public | SAINSettingsBase<SAINBossSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINChangeSettings.cs:5` | class | `SAINChangeSettings` | public | SAINSettingsBase<SAINChangeSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:7` | class | `SAINCoreSettings` | public | SAINSettingsBase<SAINCoreSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:7` | class | `SAINGrenadeSettings` | public | SAINSettingsBase<SAINGrenadeSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINHearingSettings.cs:5` | class | `SAINHearingSettings` | public | SAINSettingsBase<SAINHearingSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLaySettings.cs:5` | class | `SAINLaySettings` | public | SAINSettingsBase<SAINLaySettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:7` | class | `SAINLookSettings` | public | SAINSettingsBase<SAINLookSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:6` | class | `SAINMindSettings` | public | SAINSettingsBase<SAINMindSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:6` | class | `SAINMoveSettings` | public | SAINSettingsBase<SAINMoveSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINPatrolSettings.cs:5` | class | `SAINPatrolSettings` | public | SAINSettingsBase<SAINPatrolSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:7` | class | `SAINScatterSettings` | public | SAINSettingsBase<SAINScatterSettings>, ISAINSettings | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:6` | class | `SAINShootSettings` | public | SAINSettingsBase<SAINShootSettings>, ISAINSettings | |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:10` | class | `BotPersonalityEditor` | public static |  | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:14` | class | `BotSelectionClass` | public static |  | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:10` | class | `BotSettingsEditor` | public static |  | |
| `SAIN/Preset/Editor/Category.cs:8` | class | `Category` | public sealed |  | |
| `SAIN/Preset/Editor/EditTabsClass.cs:8` | class | `EditTabsClass` | internal |  | |
| `SAIN/Preset/Editor/EditTabsClass.cs:119` | class | `TabClass` | public sealed |  | |
| `SAIN/Preset/Editor/EditTabsClass.cs:126` | enum | `EEditorTab` | public |  | |
| `SAIN/Preset/Editor/GUITabs.cs:12` | class | `GUITabs` | public static |  | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:7` | class | `PresetEditorDefaults` | public | SAINSettingsBase<PresetEditorDefaults>, ISAINSettings | |
| `SAIN/Preset/Editor/PresetSelection.cs:14` | class | `PresetSelection` | public static |  | |
| `SAIN/Preset/Editor/SAINEditor.cs:16` | class | `SAINEditor` | public static |  | |
| `SAIN/Preset/Editor/SAINLayout.cs:6` | class | `SAINLayout` | public static |  | |
| `SAIN/Preset/Editor/SettingsContainer.cs:9` | class | `SettingsContainer` | public sealed |  | |
| `SAIN/Preset/Editor/SettingsContainers.cs:6` | class | `SettingsContainers` | public static |  | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:27` | class | `AttributesGUI` | public |  | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1252` | struct | `ConfigParams` | public |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:6` | class | `NameAndDescriptionAttribute` | public sealed | BaseAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:18` | class | `StringAttribute` | public abstract | BaseAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:28` | class | `NameAttribute` | public sealed | StringAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:34` | class | `DescriptionAttribute` | public sealed | StringAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:40` | class | `CategoryAttribute` | public sealed | StringAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:46` | class | `SectionAttribute` | public sealed | StringAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:52` | class | `DefaultFloatAttribute` | public sealed | BaseAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:62` | class | `MinMaxAttribute` | public | GUIValuesAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:68` | class | `DifficultyModAttribute` | public sealed | MinMaxAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:74` | class | `PercentageAttribute` | public sealed | GUIValuesAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:80` | class | `Percentage0to1Attribute` | public sealed | GUIValuesAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:86` | class | `Percentage01to99Attribute` | public sealed | GUIValuesAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:92` | class | `GUIValuesAttribute` | public abstract | BaseAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:116` | class | `DefaultDictionaryAttribute` | public sealed | StringAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:122` | class | `DefaultListAttribute` | public sealed | StringAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:128` | class | `AdvancedAttribute` | public sealed | BoolAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:134` | class | `DeveloperOptionAttribute` | public sealed | BoolAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:140` | class | `SimpleValueAttribute` | public sealed | BoolAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:146` | class | `DebugAttribute` | public sealed | BoolAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:152` | class | `ExperimentalAttribute` | public sealed | BoolAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:158` | class | `HiddenAttribute` | public sealed | BoolAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:164` | class | `CopyValueAttribute` | public sealed | BoolAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:170` | class | `BoolAttribute` | public abstract | BaseAttribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:181` | class | `BaseAttribute` | public abstract | Attribute | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:183` | enum | `EListType` | public |  | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:9` | class | `ConfigInfoClass` | public sealed |  | |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs:6` | class | `GUIEntryConfig` | public |  | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:6` | class | `ApplyToStyle` | internal |  | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:13` | class | `BuilderClass` | public static |  | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:48` | class | `SearchParams` | public sealed | GUIParams | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:78` | class | `GUIParams` | public |  | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:170` | enum | `EGUIConfig` | public |  | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:6` | class | `ButtonsClass` | public static |  | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:6` | enum | `EGraynessLevel` | public |  | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:19` | class | `ColorsClass` | public static |  | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:7` | class | `CursorSettings` | internal static |  | |
| `SAIN/Preset/Editor/Util/EditorEnum.cs:3` | enum | `ColorNames` | public |  | |
| `SAIN/Preset/Editor/Util/EditorEnum.cs:19` | enum | `Style` | public |  | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:13` | class | `ModifyLists` | public static |  | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:5` | class | `MouseFunctions` | public static |  | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:80` | class | `MouseDragClass` | public static |  | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:6` | class | `RectLayout` | public static |  | |
| `SAIN/Preset/Editor/Util/Sounds.cs:8` | class | `Sounds` | internal |  | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:10` | class | `StylesClass` | public static |  | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:316` | class | `DynamicStyle` | private sealed |  | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:7` | class | `TexturesClass` | public static |  | |
| `SAIN/Preset/GearStealthValues/EEquipmentType.cs:3` | enum | `EEquipmentType` | public |  | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:7` | class | `GearStealthValuesClass` | public |  | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:3` | class | `ItemStealthValue` | public |  | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:10` | class | `GlobalSettingsClass` | public | SettingsGroupBase<GlobalSettingsClass> | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:6` | class | `AimSettings` | public | SAINSettingsBase<AimSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs:6` | class | `CloneSettingsClass` | public static |  | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:24` | class | `HearingSettings` | public | SAINSettingsBase<HearingSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:6` | class | `HitEffectSettings` | public | SAINSettingsBase<HitEffectSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/ISAINSettings.cs:5` | interface | `ISAINSettings` | public |  | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:9` | class | `LocationSettingsClass` | public | SAINSettingsBase<LocationSettingsClass>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:11` | class | `MindSettings` | public | SAINSettingsBase<MindSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:6` | class | `MoveSettings` | public | SAINSettingsBase<MoveSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:11` | class | `PowerCalcSettings` | public | SAINSettingsBase<PowerCalcSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:8` | class | `SAINSettingsBase<T>` | public abstract | ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:8` | class | `ShootSettings` | public | SAINSettingsBase<ShootSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:6` | class | `SquadTalkSettings` | public | SAINSettingsBase<SquadTalkSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:7` | class | `SteeringSettings` | public | SAINSettingsBase<SteeringSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:6` | class | `TalkSettings` | public | SAINSettingsBase<TalkSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:7` | class | `BotBrains` | public |  | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:5` | enum | `EBrain` | public |  | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:58` | class | `AIBrains` | public static |  | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:6` | class | `AILimitSettings` | public | SAINSettingsBase<AILimitSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:5` | class | `CoverSettings` | public | SAINSettingsBase<CoverSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:7` | class | `DebugOverlaySettings` | public | SAINSettingsBase<DebugOverlaySettings> | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:21` | class | `DebugGizmoSettings` | public | SAINSettingsBase<DebugGizmoSettings> | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:72` | class | `DebugLogSettings` | public | SAINSettingsBase<DebugLogSettings> | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:114` | class | `DebugSettings` | public | SAINSettingsBase<DebugSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:5` | class | `DoorSettings` | public | SAINSettingsBase<DoorSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/ExtractSettings.cs:5` | class | `ExtractSettings` | public | SAINSettingsBase<ExtractSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:5` | class | `FlashlightSettings` | public | SAINSettingsBase<FlashlightSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:6` | class | `GeneralSettings` | public | SAINSettingsBase<GeneralSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:5` | class | `JokeSettings` | public | SAINSettingsBase<JokeSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:5` | class | `LayerSettings` | public | SAINSettingsBase<LayerSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:5` | class | `LootingBotsSettings` | public | SAINSettingsBase<LootingBotsSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/PerformanceSettings.cs:5` | class | `PerformanceSettings` | public | SAINSettingsBase<PerformanceSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:5` | class | `VanillaBotSettings` | public | SAINSettingsBase<VanillaBotSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:5` | class | `LightNVGSettings` | public | SAINSettingsBase<LightNVGSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:6` | class | `LookSettings` | public | SAINSettingsBase<LookSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:5` | class | `NotLookingSettings` | public | SAINSettingsBase<NotLookingSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:5` | class | `TimeSettings` | public | SAINSettingsBase<TimeSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs:5` | class | `VisionDistanceSettings` | public | SAINSettingsBase<VisionDistanceSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:5` | class | `ElevationVisionSettings` | public | SAINSettingsBase<ElevationVisionSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:6` | class | `VisionSpeedSettings` | public | SAINSettingsBase<VisionSpeedSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:32` | class | `PeripheralVisionSettings` | public | SAINSettingsBase<PeripheralVisionSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:49` | class | `ThirdPartySettings` | public | SAINSettingsBase<ThirdPartySettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:66` | class | `PartsVisibilitySettings` | public | SAINSettingsBase<PartsVisibilitySettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:83` | class | `MovementVisibilitySettings` | public | SAINSettingsBase<MovementVisibilitySettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:100` | class | `PoseVisibilitySettings` | public | SAINSettingsBase<PoseVisibilitySettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:7` | class | `PersonalityDefaultsClass` | public static |  | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:6` | class | `PersonalityManagerClass` | public | BasePreset | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:8` | class | `PersonalitySettingsClass` | public | SettingsGroupBase<PersonalitySettingsClass> | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:9` | class | `PersonalityAssignmentSettings` | public | SAINSettingsBase<PersonalityAssignmentSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:3` | class | `PersonalityBehaviorSettings` | public | SettingsGroupBase<PersonalityBehaviorSettings>, ISettingsGroup | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:7` | class | `PersonalityCoverSettings` | public | SAINSettingsBase<PersonalityCoverSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:6` | class | `PersonalityGeneralSettings` | public | SAINSettingsBase<PersonalityGeneralSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:6` | class | `PersonalityRushSettings` | public | SAINSettingsBase<PersonalityRushSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:6` | class | `PersonalitySearchSettings` | public | SAINSettingsBase<PersonalitySearchSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:6` | class | `PersonalityTalkSettings` | public | SAINSettingsBase<PersonalityTalkSettings>, ISAINSettings | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `SAIN/Types/PlayerSmoothing.cs:6` | class | `PredictivePositionSmoother` | public |  | |
| `SAIN/Types/PlayerSmoothing.cs:130` | class | `SmoothingDebugger` | public | MonoBehaviour | |
| `SAIN/Types/RotationTypes.cs:5` | struct | `TurnSettings` | public |  | |
| `SAIN/Types/RotationTypes.cs:18` | enum | `EBotLookMode` | public |  | |
| `SAIN/Types/RotationTypes.cs:28` | enum | `EBotLookSmoothingMode` | public |  | |
| `SAIN/Types/predictivesmooth.cs:5` | struct | `BotTurnData` | public |  | |
| `SAIN/Types/predictivesmooth.cs:23` | struct | `SmoothTurnConfig` | public |  | |
| `SAIN/Types/predictivesmooth.cs:31` | class | `PredictiveLookSmoothing` | public static |  | |
| `SAIN/Types/Jobs/JobInterfaces.cs:9` | interface | `IBotRaycastJobSingleOwner` | public |  | |
| `SAIN/Types/Jobs/JobInterfaces.cs:14` | interface | `IBotRaycastJobSingleTarget` | public |  | |
| `SAIN/Types/Jobs/JobInterfaces.cs:19` | interface | `IDisposableJobFor` | public | IJobFor, IDisposable | |
| `SAIN/Types/Jobs/JobInterfaces.cs:21` | interface | `IRaycastJob` | public | IDisposable | |
| `SAIN/Types/Jobs/RaycastJob.cs:10` | struct | `RaycastJob` | public | IRaycastJob, IBotRaycastJobSingleOwner, IBotRaycastJobSingleTarget | |
| `SAIN/Types/Jobs/RaycastJob.cs:178` | struct | `PathVisionJob` | public |  | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:12` | interface | `ISainJob` | public |  | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:19` | class | `SainJobTemplate` | public abstract |  | |
| `SAIN/Types/Jobs/VectorJobTypes.cs:6` | struct | `RandomDir` | public readonly |  | |
| `SAINServerMod/SAINServermodMetadata.cs:7` | record | `SAINServermodMetadata` | public sealed | AbstractModMetadata | |
| `SAINServerMod/Models/Preset/Personalities/EPersonality.cs:3` | enum | `EPersonality` | public |  | |
| `SAINServerMod/Models/Preset/Personalities/NicknamesModel.cs:3` | class | `NicknamesModel` | public sealed |  | |
| `SAINServerMod/OnLoad/PreSptLoad.cs:8` | class | `PreSptLoad` | public sealed | IOnLoad | |
| `SAINServerMod/Routers/Static/SAINStaticRouter.cs:10` | class | `SAINStaticRouter` | public sealed |  | |
| `SAINServerMod/Services/ConfigService.cs:10` | class | `ConfigService` | public sealed |  | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Logger.cs:106` | `Logger` | alvo | `.GetMethod()` | |
| `SAIN/Logger.cs:129` | `Logger` | alvo | `.GetMethod()` | |
| `SAIN/Classes/ExtractPositionFinder.cs:18` | `ExtractPositionFinder` | alvo | `AccessTools.Field(typeof(ExfiltrationPoint), "_collider")` | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:52` | `GrenadeVelocityTracker` | alvo | `AccessTools.Field(typeof(Throwable), "Rigidbody")` | |
| `SAIN/Components/GrenadeController.cs:210` | `GrenadeController` | alvo | `AccessTools.Field(typeof(Throwable), "Rigidbody")` | |
| `SAIN/Helpers/ComponentHelpers.cs:53` | `ComponentHelpers` | alvo | `.GetMethod("Dispose")` | |
| `SAIN/Interop/SAINInterop.cs:69` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "ExtractBot")` | |
| `SAIN/Interop/SAINInterop.cs:70` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TrySetExfilForBot")` | |
| `SAIN/Interop/SAINInterop.cs:71` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IsPathTowardEnemy")` | |
| `SAIN/Interop/SAINInterop.cs:72` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "TimeSinceSenseEnemy")` | |
| `SAIN/Interop/SAINInterop.cs:73` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "CanBotQuest")` | |
| `SAIN/Interop/SAINInterop.cs:74` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractedBots")` | |
| `SAIN/Interop/SAINInterop.cs:75` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetExtractionInfos")` | |
| `SAIN/Interop/SAINInterop.cs:77` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "IgnoreHearing")` | |
| `SAIN/Interop/SAINInterop.cs:78` | `SAINInterop` | alvo | `AccessTools.Method(_SAINExternalType, "GetPersonality")` | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:60` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")` | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:61` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")` | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:62` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "CheckIfInventoryFull")` | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:63` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetNetLootValue")` | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:64` | `LootingBotsInterop` | alvo | `AccessTools.Method(_LootingBotsExternalType, "GetItemPrice")` | |
| `SAIN/Patches/FixPatches.cs:20` | `RunToEnemyUpdatePatch` | alvo | `AccessTools.Method(typeof(BotMeleeWeaponData), nameof(BotMeleeWeaponData.RunToEnemyUpdate))` | |
| `SAIN/Patches/FixPatches.cs:23` | `RunToEnemyUpdatePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:133` | `EnableVaultPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.InitVaultingComponent))` | |
| `SAIN/Patches/FixPatches.cs:136` | `EnableVaultPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:152` | `FightShallReloadFixPatch` | alvo | `AccessTools.Method(typeof(BotReload), nameof(BotReload.FightShallReload))` | |
| `SAIN/Patches/FixPatches.cs:155` | `FightShallReloadFixPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:172` | `FixItemTakerPatch` | alvo | `AccessTools.Method(typeof(BotItemTaker), nameof(BotItemTaker.method_12))` | |
| `SAIN/Patches/FixPatches.cs:175` | `FixItemTakerPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:187` | `FixItemTakerPatch2` | alvo | `AccessTools.Method(typeof(BotItemTaker), nameof(BotItemTaker.RefreshClosestItems))` | |
| `SAIN/Patches/FixPatches.cs:190` | `FixItemTakerPatch2` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:201` | `RotateClampPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.Rotate))` | |
| `SAIN/Patches/FixPatches.cs:204` | `RotateClampPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:218` | `BotGroupAddEnemyPatch` | alvo | `AccessTools.Method(typeof(BotsGroup), nameof(BotsGroup.AddEnemy))` | |
| `SAIN/Patches/FixPatches.cs:221` | `BotGroupAddEnemyPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:237` | `BotMemoryAddEnemyPatch` | alvo | `AccessTools.Method(typeof(BotMemoryClass), nameof(BotMemoryClass.AddEnemy))` | |
| `SAIN/Patches/FixPatches.cs:240` | `BotMemoryAddEnemyPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:256` | `StopSetToNavMeshPatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.method_9))` | |
| `SAIN/Patches/FixPatches.cs:259` | `StopSetToNavMeshPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/FixPatches.cs:276` | `StopSetToNavMeshPatch2` | alvo | `AccessTools.Method(typeof(GClass494), nameof(GClass494.method_21))` | |
| `SAIN/Patches/FixPatches.cs:279` | `StopSetToNavMeshPatch2` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:35` | `SetInHands_Empty` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetEmptyHands))` | |
| `SAIN/Patches/GenericPatches.cs:38` | `SetInHands_Empty` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:53` | `Proceed_Weapon_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.Proceed), Params)` | |
| `SAIN/Patches/GenericPatches.cs:56` | `Proceed_Weapon_Patch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:67` | `SetInHands_Weapon_Stationary_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetStationaryWeapon))` | |
| `SAIN/Patches/GenericPatches.cs:70` | `SetInHands_Weapon_Stationary_Patch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:82` | `SetInHands_Knife_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | |
| `SAIN/Patches/GenericPatches.cs:85` | `SetInHands_Knife_Patch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:97` | `SetInHands_Grenade_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | |
| `SAIN/Patches/GenericPatches.cs:100` | `SetInHands_Grenade_Patch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:126` | `SetInHands_Food_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | |
| `SAIN/Patches/GenericPatches.cs:129` | `SetInHands_Food_Patch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:155` | `SetInHands_Meds_Patch1` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | |
| `SAIN/Patches/GenericPatches.cs:158` | `SetInHands_Meds_Patch1` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:189` | `SetInHands_Meds_Patch2` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | |
| `SAIN/Patches/GenericPatches.cs:192` | `SetInHands_Meds_Patch2` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:217` | `SetInHands_QuickUse_Patch1` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHandsForQuickUse), Params)` | |
| `SAIN/Patches/GenericPatches.cs:220` | `SetInHands_QuickUse_Patch1` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:232` | `SetInHands_QuickUse_Patch2` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHandsForQuickUse), Params)` | |
| `SAIN/Patches/GenericPatches.cs:235` | `SetInHands_QuickUse_Patch2` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:250` | `BotOwnerActivatePatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_11))` | |
| `SAIN/Patches/GenericPatches.cs:253` | `BotOwnerActivatePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:283` | `StopRequestExecutePatch` | alvo | `AccessTools.Method(typeof(GClass84), nameof(GClass84.method_13))` | |
| `SAIN/Patches/GenericPatches.cs:286` | `StopRequestExecutePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:313` | `SetEnvironmentPatch` | alvo | `AccessTools.Method(typeof(GClass591), nameof(GClass591.SetEnvironment))` | |
| `SAIN/Patches/GenericPatches.cs:316` | `SetEnvironmentPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:327` | `AddPointToSearchPatch` | alvo | `AccessTools.Method(typeof(BotsGroup), nameof(BotsGroup.AddPointToSearch))` | |
| `SAIN/Patches/GenericPatches.cs:330` | `AddPointToSearchPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:346` | `SetPanicPointPatch` | alvo | `AccessTools.Method(typeof(BotMemoryClass), nameof(BotMemoryClass.SetPanicPoint))` | |
| `SAIN/Patches/GenericPatches.cs:349` | `SetPanicPointPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:360` | `HaveSeenEnemyPatch` | alvo | `AccessTools.PropertyGetter(typeof(EnemyInfo), nameof(EnemyInfo.HaveSeen))` | |
| `SAIN/Patches/GenericPatches.cs:363` | `HaveSeenEnemyPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:385` | `TurnDamnLightOffPatch` | alvo | `AccessTools.Method(typeof(BotWeaponSelector), nameof(BotWeaponSelector.TryChangeToSlot))` | |
| `SAIN/Patches/GenericPatches.cs:388` | `TurnDamnLightOffPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:400` | `ShallKnowEnemyPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.ShallKnowEnemy))` | |
| `SAIN/Patches/GenericPatches.cs:403` | `ShallKnowEnemyPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:419` | `ShallKnowEnemyLatePatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.ShallKnowEnemyLate))` | |
| `SAIN/Patches/GenericPatches.cs:422` | `ShallKnowEnemyLatePatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GenericPatches.cs:438` | `GrenadeThrownActionPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.method_5))` | |
| `SAIN/Patches/GenericPatches.cs:441` | `GrenadeThrownActionPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:460` | `GrenadeExplosionActionPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.method_3))` | |
| `SAIN/Patches/GenericPatches.cs:463` | `GrenadeExplosionActionPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:478` | `BlockVoiceRequestsPatch` | alvo | `AccessTools.Method(typeof(BotReceiver), nameof(BotReceiver.method_5))` | |
| `SAIN/Patches/GenericPatches.cs:481` | `BlockVoiceRequestsPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:502` | `BlockGrenadeThrowRequestsPatch` | alvo | `AccessTools.Method(typeof(BotRequestController), nameof(BotRequestController.TryActivateThrowGrenadeRequestToPlace))` | |
| `SAIN/Patches/GenericPatches.cs:505` | `BlockGrenadeThrowRequestsPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/GenericPatches.cs:522` | `BlockRequestPatch` | alvo | `AccessTools.Method(typeof(AIDataRequestController), nameof(AIDataRequestController.TryAdd))` | |
| `SAIN/Patches/GenericPatches.cs:525` | `BlockRequestPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/HearingPatches.cs:20` | `GrenadeCollisionPatch` | alvo | `AccessTools.Method(typeof(Grenade), nameof(Grenade.OnCollisionHandler))` | |
| `SAIN/Patches/HearingPatches.cs:23` | `GrenadeCollisionPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/HearingPatches.cs:39` | `GrenadeCollisionPatch2` | alvo | `AccessTools.Method(typeof(Throwable), nameof(Throwable.OnCollisionHandler))` | |
| `SAIN/Patches/HearingPatches.cs:42` | `GrenadeCollisionPatch2` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/HearingPatches.cs:53` | `TryPlayShootSoundPatch` | alvo | `AccessTools.Method(typeof(PlayerAIDataClass), nameof(PlayerAIDataClass.TryPlayShootSound))` | |
| `SAIN/Patches/HearingPatches.cs:56` | `TryPlayShootSoundPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/HearingPatches.cs:68` | `OnWeaponModifiedPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.WeaponModified))` | |
| `SAIN/Patches/HearingPatches.cs:71` | `OnWeaponModifiedPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/HearingPatches.cs:85` | `SoundClipNameCheckerPatch2` | alvo | `AccessTools.Method(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.SoundAtPointEventHandler))` | |
| `SAIN/Patches/HearingPatches.cs:88` | `SoundClipNameCheckerPatch2` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/HearingPatches.cs:118` | `TogglableSetPatch` | alvo | `AccessTools.Method(typeof(TogglableComponent), nameof(TogglableComponent.Set))` | |
| `SAIN/Patches/HearingPatches.cs:121` | `TogglableSetPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/HearingPatches.cs:149` | `SpawnInHandsSoundPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SpawnInHands))` | |
| `SAIN/Patches/HearingPatches.cs:152` | `SpawnInHandsSoundPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/MovementPatches.cs:17` | `SprintLookDirPatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.Sprint))` | |
| `SAIN/Patches/MovementPatches.cs:20` | `SprintLookDirPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:66` | `PlayerSetPosePatch` | alvo | `AccessTools.Field(typeof(MovementContext), "_player")` | |
| `SAIN/Patches/MovementPatches.cs:70` | `PlayerSetPosePatch` | alvo | `AccessTools.Method(typeof(RunStateClass), nameof(RunStateClass.ChangePose))` | |
| `SAIN/Patches/MovementPatches.cs:73` | `PlayerSetPosePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:102` | `MovementContextIsAIPatch` | alvo | `AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.IsAI))` | |
| `SAIN/Patches/MovementPatches.cs:105` | `MovementContextIsAIPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:120` | `CanBeSnappedPatch` | alvo | `AccessTools.PropertyGetter(typeof(Player), nameof(Player.CanBeSnapped))` | |
| `SAIN/Patches/MovementPatches.cs:123` | `CanBeSnappedPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:135` | `GlobalShootSettingsPatch` | alvo | `AccessTools.Method(typeof(BotGlobalShootData), nameof(BotGlobalShootData.Update))` | |
| `SAIN/Patches/MovementPatches.cs:138` | `GlobalShootSettingsPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/MovementPatches.cs:150` | `StopShootCauseAnimatorPatch` | alvo | `AccessTools.Method(typeof(ShootData), nameof(ShootData.method_1))` | |
| `SAIN/Patches/MovementPatches.cs:153` | `StopShootCauseAnimatorPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:165` | `PoseStaminaPatch` | alvo | `AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.ConsumePoseLevelChange))` | |
| `SAIN/Patches/MovementPatches.cs:168` | `PoseStaminaPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:186` | `BotMoverManualUpdatePatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.ManualUpdate))` | |
| `SAIN/Patches/MovementPatches.cs:189` | `BotMoverManualUpdatePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:214` | `BotMoverManualFixedUpdatePatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.ManualFixedUpdate))` | |
| `SAIN/Patches/MovementPatches.cs:217` | `BotMoverManualFixedUpdatePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:228` | `AimStaminaPatch` | alvo | `AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.Aim))` | |
| `SAIN/Patches/MovementPatches.cs:231` | `AimStaminaPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:246` | `CrawlPatch` | alvo | `AccessTools.Method(typeof(BotPathFinderClass), nameof(BotPathFinderClass.method_0))` | |
| `SAIN/Patches/MovementPatches.cs:249` | `CrawlPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/MovementPatches.cs:265` | `EncumberedPatch` | alvo | `AccessTools.Method(typeof(BasePhysicalClass), nameof(BasePhysicalClass.UpdateWeightLimits))` | |
| `SAIN/Patches/MovementPatches.cs:268` | `EncumberedPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/TalkPatches.cs:13` | `PlayerHurtPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.ApplyHitDebuff))` | |
| `SAIN/Patches/TalkPatches.cs:16` | `PlayerHurtPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/TalkPatches.cs:34` | `PlayerTalkPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.Say))` | |
| `SAIN/Patches/TalkPatches.cs:37` | `PlayerTalkPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/TalkPatches.cs:72` | `BotTalkPatch` | alvo | `AccessTools.Method(typeof(BotTalk), nameof(BotTalk.Say))` | |
| `SAIN/Patches/TalkPatches.cs:75` | `BotTalkPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/TalkPatches.cs:119` | `BotTalkManualUpdatePatch` | alvo | `AccessTools.Method(typeof(BotTalk), nameof(BotTalk.ManualUpdate))` | |
| `SAIN/Patches/TalkPatches.cs:122` | `BotTalkManualUpdatePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:19` | `UpdateLightEnablePatch` | alvo | `AccessTools.Method(typeof(BotLight), nameof(BotLight.UpdateLightEnable))` | |
| `SAIN/Patches/VisionPatches.cs:22` | `UpdateLightEnablePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:111` | `UpdateLightEnablePatch2` | alvo | `AccessTools.Method(typeof(BotLight), nameof(BotLight.method_0))` | |
| `SAIN/Patches/VisionPatches.cs:114` | `UpdateLightEnablePatch2` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:136` | `ToggleNightVisionPatch` | alvo | `AccessTools.Method(typeof(BotNightVisionData), nameof(BotNightVisionData.method_0))` | |
| `SAIN/Patches/VisionPatches.cs:139` | `ToggleNightVisionPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:182` | `DisableLookUpdatePatch` | alvo | `AccessTools.Method(typeof(LookSensor), nameof(LookSensor.Activate))` | |
| `SAIN/Patches/VisionPatches.cs:185` | `DisableLookUpdatePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:202` | `GlobalLookSettingsPatch` | alvo | `AccessTools.Method(typeof(BotGlobalLookData), nameof(BotGlobalLookData.Update))` | |
| `SAIN/Patches/VisionPatches.cs:205` | `GlobalLookSettingsPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/VisionPatches.cs:218` | `NoAIESPPatch` | alvo | `typeof(BotOwner).GetMethod(` | |
| `SAIN/Patches/VisionPatches.cs:227` | `NoAIESPPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:239` | `BotLightTurnOnPatch` | alvo | `AccessTools.Method(typeof(BotLight), nameof(BotLight.TurnOn))` | |
| `SAIN/Patches/VisionPatches.cs:242` | `BotLightTurnOnPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:292` | `VisionSpeedPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_9))` | |
| `SAIN/Patches/VisionPatches.cs:295` | `VisionSpeedPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/VisionPatches.cs:316` | `WeatherVisionPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_11))` | |
| `SAIN/Patches/VisionPatches.cs:319` | `WeatherVisionPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:336` | `IsPointInVisibleSectorCallerPatch` | alvo | `AccessTools.Method(typeof(GClass542), nameof(GClass542.method_4))` | |
| `SAIN/Patches/VisionPatches.cs:339` | `IsPointInVisibleSectorCallerPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:371` | `IsPointInVisibleSectorPatch` | alvo | `AccessTools.Method(typeof(LookSensor), nameof(LookSensor.IsPointInVisibleSector))` | |
| `SAIN/Patches/VisionPatches.cs:374` | `IsPointInVisibleSectorPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/VisionPatches.cs:393` | `VisionDistancePatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_4))` | |
| `SAIN/Patches/VisionPatches.cs:396` | `VisionDistancePatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/VisionPatches.cs:414` | `CheckFlashlightPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetLightsState))` | |
| `SAIN/Patches/VisionPatches.cs:417` | `CheckFlashlightPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:30` | `BodyPartToShootPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_8))` | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:33` | `BodyPartToShootPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:19` | `TreeSoundPatch` | alvo | `AccessTools.Method(typeof(TreeInteractive), nameof(TreeInteractive.method_0))` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:22` | `TreeSoundPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:47` | `DoorSoundPatch` | alvo | `AccessTools.Method(typeof(Door), nameof(Door.Interact), [typeof(InteractionResult)])` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:50` | `DoorSoundPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:73` | `DoorBreachSoundPatch` | alvo | `AccessTools.Method(typeof(MovementContext), nameof(MovementContext.PlayBreachSound))` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:76` | `DoorBreachSoundPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:88` | `DryShotPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.DryShot))` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:91` | `DryShotPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:112` | `PlaySwitchHeadlightSoundPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetLightsState))` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:115` | `PlaySwitchHeadlightSoundPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:135` | `LootingSoundPatch` | alvo | `AccessTools.Method(typeof(LootableContainer), nameof(LootableContainer.Interact), [typeof(InteractionResult)])` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:138` | `LootingSoundPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:161` | `AimSoundPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.method_60))` | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:164` | `AimSoundPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:16` | `BulletImpactPatch` | alvo | `AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.PlayHitEffect))` | |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:19` | `BulletImpactPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:14` | `HearingSensorPatch` | alvo | `AccessTools.Method(typeof(BotHearingSensor), nameof(BotHearingSensor.Init))` | |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:17` | `HearingSensorPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:18` | `OnMakingShotPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.OnMakingShot))` | |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:21` | `OnMakingShotPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:17` | `RegisterShotPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.RegisterShot))` | |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:20` | `RegisterShotPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:17` | `SoundClipNameCheckerPatch` | alvo | `AccessTools.Method(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.SoundEventHandler))` | |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:20` | `SoundClipNameCheckerPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:14` | `EnableUsecPmcKhorovodPatch` | alvo | `AccessTools.Method(typeof(GClass350), nameof(GClass350.EventsPriority))` | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:17` | `EnableUsecPmcKhorovodPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:38` | `EnableBearPmcKhorovodPatch` | alvo | `AccessTools.Method(typeof(GClass348), nameof(GClass348.EventsPriority))` | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:41` | `EnableBearPmcKhorovodPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:18` | `RemoveSkillIssueController` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.ShouldApplyDamage))` | |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:21` | `RemoveSkillIssueController` | atributo | `[PatchTranspiler]` | |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:16` | `ActivateBotComponentPatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_10))` | |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:19` | `ActivateBotComponentPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:17` | `AddBotComponentPatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.PreActivate))` | |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:20` | `AddBotComponentPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:18` | `AddGameWorldPatch` | alvo | `AccessTools.Method(typeof(GameWorldUnityTickListener), nameof(GameWorldUnityTickListener.Create))` | |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:21` | `AddGameWorldPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:16` | `GetBotControllerPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:19` | `GetBotControllerPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:15` | `WorldTickPatch` | alvo | `AccessTools.Method(typeof(EFT.GameWorld), nameof(EFT.GameWorld.DoWorldTick))` | |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:18` | `WorldTickPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:26` | `BotAimSteerPatch` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.method_11))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:29` | `BotAimSteerPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:49` | `HardAimDisablePatch1` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.LoseTarget))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:52` | `HardAimDisablePatch1` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:72` | `HardAimDisablePatch2` | alvo | `AccessTools.PropertySetter(typeof(BotAimingClass), nameof(BotAimingClass.Status))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:75` | `HardAimDisablePatch2` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:103` | `PlayerHitReactionDisablePatch` | alvo | `AccessTools.Method(typeof(HitReaction), nameof(HitReaction.Hit))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:106` | `PlayerHitReactionDisablePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:121` | `HitAffectApplyPatch` | alvo | `AccessTools.Method(typeof(BotHitAffectClass), nameof(BotHitAffectClass.Affect))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:124` | `HitAffectApplyPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:144` | `DoHitAffectPatch` | alvo | `AccessTools.Method(typeof(BotHitAffectClass), nameof(BotHitAffectClass.DoAffection))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:147` | `DoHitAffectPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:166` | `AimOffsetPatch` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.method_13))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:169` | `AimOffsetPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:204` | `AimTimePatch` | alvo | `AccessTools.Method(typeof(BotAimingClass), nameof(BotAimingClass.method_7))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:207` | `AimTimePatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:393` | `SmoothTurnPatch` | alvo | `AccessTools.Method(typeof(BotSteering), nameof(BotSteering.Steering))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:396` | `SmoothTurnPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:431` | `BotSteeringPitchLimitPatch` | alvo | `AccessTools.Method(typeof(BotSteering), nameof(BotSteering.SetYAngle))` | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:434` | `BotSteeringPitchLimitPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:13` | `SetGrenadePatch` | alvo | `AccessTools.Method(typeof(BotGrenadeController), nameof(BotGrenadeController.method_3))` | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:16` | `SetGrenadePatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:36` | `ResetGrenadePatch` | alvo | `AccessTools.Method(typeof(BotGrenadeController), nameof(BotGrenadeController.method_2))` | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:39` | `ResetGrenadePatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:54` | `DisableGrenadesPatch` | alvo | `AccessTools.PropertyGetter(typeof(BotGrenadeController), nameof(BotGrenadeController.HaveGrenade))` | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:57` | `DisableGrenadesPatch` | atributo | `[PatchPostfix]` | |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:16` | `BotShootPatch` | alvo | `AccessTools.Method(typeof(ShootData), nameof(ShootData.Shoot))` | |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:19` | `BotShootPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Patches/UI/VersionLabelPatch.cs:14` | `VersionLabelPatch` | alvo | `AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.method_6))` | |
| `SAIN/Patches/UI/VersionLabelPatch.cs:17` | `VersionLabelPatch` | atributo | `[PatchPrefix]` | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:55` | `CursorSettings` | alvo | `typeof(Screen).GetProperty("lockCursor", BindingFlags.Static \| BindingFlags.Public)` | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:56` | `CursorSettings` | alvo | `typeof(Screen).GetProperty("showCursor", BindingFlags.Static \| BindingFlags.Public)` | |
| `SAIN/Preset/Editor/Util/Sounds.cs:20` | `Sounds` | alvo | `AccessTools.Field(typeof(GUISounds), "uisoundsWrapper_0").GetValue(GUISounds) as UISoundsWrapper` | |
| `SAIN/Preset/Editor/Util/Sounds.cs:21` | `Sounds` | alvo | `AccessTools.Field(typeof(GUISounds), "audioSource_0").GetValue(GUISounds) as AudioSource` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `SAIN/Plugin/BigBrainHandler.cs:308` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:309` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:310` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:311` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:315` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:323` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:324` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:325` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:326` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:330` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:338` | `BrainAssignment` | `BrainManager.RemoveLayers(SAINLayerNames, brainNames);` | |
| `SAIN/Plugin/BigBrainHandler.cs:339` | `BrainAssignment` | `BrainManager.RestoreLayers(layerNames, brainNames);` | |
| `SAIN/Plugin/BigBrainHandler.cs:345` | `BrainAssignment` | `BrainManager.RestoreLayers(SAINLayerNames, brainNames);` | |
| `SAIN/Plugin/BigBrainHandler.cs:346` | `BrainAssignment` | `BrainManager.RemoveLayers(layerNames, brainNames);` | |
| `SAIN/Plugin/BigBrainHandler.cs:359` | `BrainAssignment` | `BrainManager.RemoveLayers(SAINLayerNames, brainNames, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:360` | `BrainAssignment` | `BrainManager.RestoreLayers(layerNames, brainNames, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:366` | `BrainAssignment` | `BrainManager.RestoreLayers(SAINLayerNames, brainNames, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:367` | `BrainAssignment` | `BrainManager.RemoveLayers(layerNames, brainNames, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:376` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), pmcBrain, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:377` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), pmcBrain, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:378` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), pmcBrain, settings.SAINExtractLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:379` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), pmcBrain, settings.SAINCombatSquadLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:380` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), pmcBrain, settings.SAINCombatSoloLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:394` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:395` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:396` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:397` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:398` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:408` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), raiderBrain, 99, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:409` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), raiderBrain, 80, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:410` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), raiderBrain, settings.SAINExtractLayerPriority, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:411` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), raiderBrain, settings.SAINCombatSquadLayerPriority, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:412` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), raiderBrain, settings.SAINCombatSoloLayerPriority, roles);` | |
| `SAIN/Plugin/BigBrainHandler.cs:421` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:422` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:423` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:424` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:425` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:434` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:435` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:436` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:437` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:438` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:447` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:448` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:449` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(ExtractLayer), brainList, settings.SAINExtractLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:450` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, settings.SAINCombatSquadLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:451` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, settings.SAINCombatSoloLayerPriority);` | |
| `SAIN/Plugin/BigBrainHandler.cs:460` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:461` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:462` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 70);` | |
| `SAIN/Plugin/BigBrainHandler.cs:463` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 69);` | |
| `SAIN/Plugin/BigBrainHandler.cs:472` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:473` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:474` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 70);` | |
| `SAIN/Plugin/BigBrainHandler.cs:475` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 69);` | |
| `SAIN/Plugin/BigBrainHandler.cs:482` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(DebugLayer), brainList, 99);` | |
| `SAIN/Plugin/BigBrainHandler.cs:483` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(SAINAvoidThreatLayer), brainList, 80);` | |
| `SAIN/Plugin/BigBrainHandler.cs:484` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSquadLayer), brainList, 64);` | |
| `SAIN/Plugin/BigBrainHandler.cs:485` | `BrainAssignment` | `BrainManager.AddCustomLayer(typeof(CombatSoloLayer), brainList, 62);` | |

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `SAIN/SAINPlugin.cs:69` | `SAINPlugin` | `OpenEditorButton = Config.Bind(category, "Open Editor", false, "Opens the Editor on press");` | |
| `SAIN/SAINPlugin.cs:70` | `SAINPlugin` | `OpenEditorConfigEntry = Config.Bind(` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `SAIN/SAINPlugin.cs:15` | `[BepInPlugin(SAINGUID, SAINName, SAINVersion)]` | |
| `SAIN/SAINPlugin.cs:16` | `[BepInDependency(BigBrainGUID, BigBrainVersion)]` | |
| `SAIN/SAINPlugin.cs:18` | `[BepInProcess(EscapeFromTarkov)]` | |
| `SAIN/SAINPlugin.cs:19` | `[BepInIncompatibility("com.dvize.BushNoESP")]` | |
| `SAIN/SAINPlugin.cs:20` | `[BepInIncompatibility("com.dvize.NoGrenadeESP")]` | |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Logger.cs:13` | `Logger` | método | `LogInfo` | public static | |
| `SAIN/Logger.cs:20` | `Logger` | método | `LogDebug` | public static | |
| `SAIN/Logger.cs:27` | `Logger` | método | `LogWarning` | public static | |
| `SAIN/Logger.cs:32` | `Logger` | método | `LogError` | public static | |
| `SAIN/Logger.cs:37` | `Logger` | método | `NotifyInfo` | public static | |
| `SAIN/Logger.cs:42` | `Logger` | método | `NotifyDebug` | public static | |
| `SAIN/Logger.cs:47` | `Logger` | método | `NotifyWarning` | public static | |
| `SAIN/Logger.cs:52` | `Logger` | método | `NotifyError` | public static | |
| `SAIN/Logger.cs:57` | `Logger` | método | `LogAndNotifyInfo` | public static | |
| `SAIN/Logger.cs:63` | `Logger` | método | `LogAndNotifyDebug` | public static | |
| `SAIN/Logger.cs:69` | `Logger` | método | `LogAndNotifyWarning` | public static | |
| `SAIN/Logger.cs:75` | `Logger` | método | `LogAndNotifyError` | public static | |
| `SAIN/Logger.cs:82` | `Logger` | método | `NotifyMessage` | public static | |
| `SAIN/Logger.cs:100` | `Logger` | método | `CreateErrorMessage` | private static | |
| `SAIN/Logger.cs:117` | `Logger` | método | `Log` | private static | |
| `SAIN/Logger.cs:169` | `Logger` | campo | `_nextNotification` | private static | |
| `SAIN/Logger.cs:172` | `Logger` | método | `GetMaxFrames` | private static | |
| `SAIN/Logger.cs:190` | `Logger` | campo | `SAINLogger` | private static | |
| `SAIN/SAINPlugin.cs:23` | `SAINPlugin` | campo | `_patchManager` | private | |
| `SAIN/SAINPlugin.cs:50` | `SAINPlugin` | campo | `ForceSoloDecision` | public static | |
| `SAIN/SAINPlugin.cs:52` | `SAINPlugin` | campo | `ForceSquadDecision` | public static | |
| `SAIN/SAINPlugin.cs:54` | `SAINPlugin` | campo | `ForceSelfDecision` | public static | |
| `SAIN/SAINPlugin.cs:56` | `SAINPlugin` | método | `Awake` | public | |
| `SAIN/SAINPlugin.cs:66` | `SAINPlugin` | método | `BindConfigs` | private | |
| `SAIN/SAINPlugin.cs:78` | `SAINPlugin` | propriedade | `OpenEditorButton` | public static | |
| `SAIN/SAINPlugin.cs:80` | `SAINPlugin` | propriedade | `OpenEditorConfigEntry` | public static | |
| `SAIN/SAINPlugin.cs:87` | `SAINPlugin` | método | `Update` | public | |
| `SAIN/SAINPlugin.cs:94` | `SAINPlugin` | método | `Start` | public | |
| `SAIN/SAINPlugin.cs:99` | `SAINPlugin` | método | `LateUpdate` | public | |
| `SAIN/SAINPlugin.cs:104` | `SAINPlugin` | método | `OnGUI` | public | |
| `SAIN/Classes/ExpirableBool.cs:8` | `ExpirableBool` | construtor | `ExpirableBool` |  | |
| `SAIN/Classes/ExpirableBool.cs:36` | `ExpirableBool` | campo | `TimeSet` | public | |
| `SAIN/Classes/ExpirableBool.cs:37` | `ExpirableBool` | campo | `_value` | private | |
| `SAIN/Classes/ExpirableBool.cs:38` | `ExpirableBool` | campo | `_resetTime` | private | |
| `SAIN/Classes/ExpirableBool.cs:39` | `ExpirableBool` | campo | `_expireTime` | private readonly | |
| `SAIN/Classes/ExpirableBool.cs:40` | `ExpirableBool` | campo | `_randomMin` | private readonly | |
| `SAIN/Classes/ExpirableBool.cs:41` | `ExpirableBool` | campo | `_randomMax` | private readonly | |
| `SAIN/Classes/ExtractPositionFinder.cs:15` | `ExtractPositionFinder` | propriedade | `ValidPathFound` | public | |
| `SAIN/Classes/ExtractPositionFinder.cs:16` | `ExtractPositionFinder` | propriedade | `ExtractPosition` | public | |
| `SAIN/Classes/ExtractPositionFinder.cs:18` | `ExtractPositionFinder` | campo | `colliderField` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:22` | `ExtractPositionFinder` | campo | `initialColliderTestPointDensityFactor` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:24` | `ExtractPositionFinder` | campo | `minColliderTestPointDensityFactor` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:25` | `ExtractPositionFinder` | campo | `maxColliderTestPoints` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:29` | `ExtractPositionFinder` | campo | `defaultExtractNavMeshSearchRadius` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:31` | `ExtractPositionFinder` | campo | `maxExtractNavMeshSearchRadius` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:36` | `ExtractPositionFinder` | campo | `finalExtractNavMeshSearchRadiusAddition` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:42` | `ExtractPositionFinder` | campo | `pathEndpointHeightDeprioritizationFactor` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:45` | `ExtractPositionFinder` | campo | `minDistanceBetweenPathEndpoints` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:48` | `ExtractPositionFinder` | campo | `maxPathEndpoints` | private static | |
| `SAIN/Classes/ExtractPositionFinder.cs:50` | `ExtractPositionFinder` | campo | `ex` | private | |
| `SAIN/Classes/ExtractPositionFinder.cs:51` | `ExtractPositionFinder` | campo | `pathEndpoints` | private readonly | |
| `SAIN/Classes/ExtractPositionFinder.cs:52` | `ExtractPositionFinder` | campo | `sortedNavMeshPoints` | private readonly | |
| `SAIN/Classes/ExtractPositionFinder.cs:53` | `ExtractPositionFinder` | campo | `navMeshTestPoints` | private readonly | |
| `SAIN/Classes/ExtractPositionFinder.cs:60` | `ExtractPositionFinder` | construtor | `ExtractPositionFinder` |  | |
| `SAIN/Classes/ExtractPositionFinder.cs:65` | `ExtractPositionFinder` | método | `SearchForExfilPosition` | public | |
| `SAIN/Classes/ExtractPositionFinder.cs:157` | `ExtractPositionFinder` | método | `GetColliderTestPointSearchRadius` | private | |
| `SAIN/Classes/ExtractPositionFinder.cs:179` | `ExtractPositionFinder` | método | `FindExtractPositionsOnNavMesh` | private | |
| `SAIN/Classes/ExtractPositionFinder.cs:233` | `ExtractPositionFinder` | método | `CreateNavMeshTestPointStack` | private | |
| `SAIN/Classes/ExtractPositionFinder.cs:248` | `ExtractPositionFinder` | método | `GetColliderTestPoints` | private | |
| `SAIN/Classes/ExtractPositionFinder.cs:303` | `ExtractPositionFinder` | método | `GetColliderTestPointsOnNavMesh` | private | |
| `SAIN/Classes/ExtractPositionFinder.cs:337` | `ExtractPositionFinder` | método | `FindPathEndPoints` | private | |
| `SAIN/Classes/PlayerTransformClass.cs:10` | `PlayerTransformClass` | propriedade | `Position` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:11` | `PlayerTransformClass` | propriedade | `EyePosition` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:12` | `PlayerTransformClass` | propriedade | `BodyPosition` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:13` | `PlayerTransformClass` | propriedade | `LookDirection` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:15` | `PlayerTransformClass` | propriedade | `HeadData` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:16` | `PlayerTransformClass` | propriedade | `NavData` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:17` | `PlayerTransformClass` | propriedade | `VelocityData` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:18` | `PlayerTransformClass` | propriedade | `WeaponData` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:25` | `PlayerTransformClass` | método | `Right` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:30` | `PlayerTransformClass` | método | `Left` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:35` | `PlayerTransformClass` | método | `AngledLookDirection` | public | |
| `SAIN/Classes/PlayerTransformClass.cs:40` | `PlayerTransformClass` | método | `ManualUpdate` | public | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:12` | `BotBackpackDropClass` | construtor | `BotBackpackDropClass` |  | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:18` | `BotBackpackDropClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:37` | `BotBackpackDropClass` | método | `DropBackpack` | public | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:57` | `BotBackpackDropClass` | método | `ExecuteDrop` | private | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:66` | `BotBackpackDropClass` | campo | `_dropCoroutine` | private | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:68` | `BotBackpackDropClass` | método | `ExecuteBackpackDrop` | private | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:91` | `BotBackpackDropClass` | propriedade | `BackpackStatus` | public | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:98` | `BotBackpackDropClass` | método | `RetreiveBackpack` | public | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:108` | `BotBackpackDropClass` | propriedade | `DroppedBackpack` | public | |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:110` | `BotBackpackDropClass` | propriedade | `BackpackDropPosition` | public | |
| `SAIN/Classes/Bot/BotBase.cs:17` | `BotBase` | propriedade | `Bot` | public | |
| `SAIN/Classes/Bot/BotBase.cs:38` | `BotBase` | método | `Init` | public virtual | |
| `SAIN/Classes/Bot/BotBase.cs:46` | `BotBase` | método | `ShallTick` | public virtual | |
| `SAIN/Classes/Bot/BotBase.cs:59` | `BotBase` | método | `ManualUpdate` | public virtual | |
| `SAIN/Classes/Bot/BotBase.cs:61` | `BotBase` | método | `UpdatePresetSettings` | protected virtual | |
| `SAIN/Classes/Bot/BotBase.cs:63` | `BotBase` | método | `Dispose` | public virtual | |
| `SAIN/Classes/Bot/BotBase.cs:68` | `BotBase` | propriedade | `TickRequirement` | public | |
| `SAIN/Classes/Bot/BotBase.cs:69` | `BotBase` | propriedade | `CanEverTick` | public | |
| `SAIN/Classes/Bot/BotBase.cs:70` | `BotBase` | propriedade | `TickInterval` | public | |
| `SAIN/Classes/Bot/BotBase.cs:71` | `BotBase` | propriedade | `LastTickTime` | public | |
| `SAIN/Classes/Bot/BotBase.cs:79` | `BotComponentClassBase` | construtor | `BotComponentClassBase` |  | |
| `SAIN/Classes/Bot/BotBase.cs:85` | `BotComponentClassBase` | método | `Init` | public override | |
| `SAIN/Classes/Bot/BotBase.cs:96` | `BotComponentClassBase` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/BotBase.cs:107` | `BotComponentClassBase` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/BotBase.cs:117` | `BotComponentClassBase` | método | `AddSubClass` | protected | |
| `SAIN/Classes/Bot/BotBase.cs:122` | `BotComponentClassBase` | campo | `SubClasses` | protected readonly | |
| `SAIN/Classes/Bot/BotBase.cs:128` | `BotSubClass` | propriedade | `BaseClass` | protected | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:13` | `BotBusyHandsDetector` | campo | `CHECK_FREQ` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:14` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_GENERIC` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:15` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_HEAL_FIRSTAID` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:16` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_HEAL_STIMS` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:17` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_HEAL_SURGERY` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:18` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_WEAPONS_RELOAD` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:19` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_WEAPONS_SWAP` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:20` | `BotBusyHandsDetector` | campo | `TIME_TO_RESET_WEAPONS_GRENADE` | private const | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:22` | `BotBusyHandsDetector` | construtor | `BotBusyHandsDetector` |  | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:28` | `BotBusyHandsDetector` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:34` | `BotBusyHandsDetector` | método | `CheckShallFix` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:44` | `BotBusyHandsDetector` | método | `CheckBusyHands` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:72` | `BotBusyHandsDetector` | método | `CheckBusyTooLong` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:85` | `BotBusyHandsDetector` | método | `BotHasBusyHands` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:111` | `BotBusyHandsDetector` | método | `ResetHands` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:119` | `BotBusyHandsDetector` | campo | `_ongoingEvents` | private readonly | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:120` | `BotBusyHandsDetector` | campo | `_eventsToRemove` | private readonly | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:121` | `BotBusyHandsDetector` | campo | `_events` | private readonly | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:124` | `BotBusyHandsDetector` | método | `ResetHandsController` | private static | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:196` | `BotBusyHandsDetector` | campo | `_timeStartInteraction` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:197` | `BotBusyHandsDetector` | campo | `_isInInteraction` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:198` | `BotBusyHandsDetector` | campo | `_isInInteractionStrictCheck` | private | |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs:199` | `BotBusyHandsDetector` | campo | `_nextCheckTime` | private | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:8` | `BotGlobalEventsClass` | campo | `OnEnterPeace` | public | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:10` | `BotGlobalEventsClass` | campo | `OnExitPeace` | public | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:12` | `BotGlobalEventsClass` | construtor | `BotGlobalEventsClass` |  | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:18` | `BotGlobalEventsClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:24` | `BotGlobalEventsClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/BotGlobalEventsClass.cs:30` | `BotGlobalEventsClass` | método | `PeaceChanged` | public | |
| `SAIN/Classes/Bot/BotWeightManagement.cs:12` | `BotWeightManagement` | construtor | `BotWeightManagement` |  | |
| `SAIN/Classes/Bot/BotWeightManagement.cs:18` | `BotWeightManagement` | método | `Init` | public override | |
| `SAIN/Classes/Bot/BotWeightManagement.cs:29` | `BotWeightManagement` | método | `GetSlots` | private | |
| `SAIN/Classes/Bot/BotWeightManagement.cs:38` | `BotWeightManagement` | método | `GetBotTotalWeight` | private | |
| `SAIN/Classes/Bot/BotWeightManagement.cs:46` | `BotWeightManagement` | campo | `_slots` | private readonly | |
| `SAIN/Classes/Bot/BotWeightManagement.cs:48` | `BotWeightManagement` | campo | `_botEquipmentSlots` | public static readonly | |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:8` | `CurrentTargetClass` | construtor | `CurrentTargetClass` |  | |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:14` | `CurrentTargetClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:19` | `CurrentTargetClass` | método | `UpdateGoalTarget` | private | |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:38` | `CurrentTargetClass` | campo | `_updateGoalTargetTime` | private | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:9` | `GrenadeTrackerClass` | construtor | `GrenadeTrackerClass` |  | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:21` | `GrenadeTrackerClass` | método | `CheckHeardGrenadeCollision` | public | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:34` | `GrenadeTrackerClass` | campo | `_bot` | private readonly | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:40` | `GrenadeTrackerClass` | propriedade | `GrenadeDistance` | public | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:42` | `GrenadeTrackerClass` | método | `Update` | public | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:84` | `GrenadeTrackerClass` | campo | `_sentToBot` | private | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:86` | `GrenadeTrackerClass` | método | `SetSpotted` | private | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:95` | `GrenadeTrackerClass` | método | `CheckVisibility` | private | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:109` | `GrenadeTrackerClass` | método | `UpdateGrenadeDanger` | public | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:119` | `GrenadeTrackerClass` | campo | `_updated` | private | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:121` | `GrenadeTrackerClass` | propriedade | `TimeSpotted` | private | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:127` | `GrenadeTrackerClass` | propriedade | `Grenade` | public | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:128` | `GrenadeTrackerClass` | propriedade | `DangerPoint` | public | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:129` | `GrenadeTrackerClass` | propriedade | `Spotted` | private | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:135` | `GrenadeTrackerClass` | campo | `_reactionTime` | private readonly | |
| `SAIN/Classes/Bot/GrenadeTrackerClass.cs:136` | `GrenadeTrackerClass` | campo | `_nextCheckRaycastTime` | private | |
| `SAIN/Classes/Bot/OperationResult.cs:5` | `OperationResult` | campo | `Success` | public | |
| `SAIN/Classes/Bot/OperationResult.cs:6` | `OperationResult` | campo | `Error` | public | |
| `SAIN/Classes/Bot/OperationResult.cs:8` | `OperationResult` | construtor | `OperationResult` |  | |
| `SAIN/Classes/Bot/SAINAILimit.cs:10` | `SAINAILimit` | campo | `OnAILimitChanged` | public | |
| `SAIN/Classes/Bot/SAINAILimit.cs:11` | `SAINAILimit` | propriedade | `CurrentAILimit` | public | |
| `SAIN/Classes/Bot/SAINAILimit.cs:12` | `SAINAILimit` | propriedade | `ClosestPlayerDistanceSqr` | public | |
| `SAIN/Classes/Bot/SAINAILimit.cs:14` | `SAINAILimit` | construtor | `SAINAILimit` |  | |
| `SAIN/Classes/Bot/SAINAILimit.cs:20` | `SAINAILimit` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/SAINAILimit.cs:26` | `SAINAILimit` | método | `CheckAILimit` | private | |
| `SAIN/Classes/Bot/SAINAILimit.cs:54` | `SAINAILimit` | método | `CheckDistances` | private | |
| `SAIN/Classes/Bot/SAINAILimit.cs:72` | `SAINAILimit` | campo | `_checkDistanceTime` | private | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:14` | `SAINActivationClass` | campo | `_activate_standby_human` | private const | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:15` | `SAINActivationClass` | campo | `_activate_standby_ai` | private const | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:16` | `SAINActivationClass` | campo | `_activate_standby_check_freq` | private const | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:18` | `SAINActivationClass` | propriedade | `ActiveLayer` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:19` | `SAINActivationClass` | propriedade | `CurrentAction` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:21` | `SAINActivationClass` | método | `SetCurrentAction` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:31` | `SAINActivationClass` | propriedade | `BotActiveToggle` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:37` | `SAINActivationClass` | propriedade | `BotStandByToggle` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:43` | `SAINActivationClass` | propriedade | `GameEndingToggle` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:49` | `SAINActivationClass` | propriedade | `SAINLayersActiveToggle` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:55` | `SAINActivationClass` | propriedade | `BotInCombatToggle` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:57` | `SAINActivationClass` | método | `SetActive` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:73` | `SAINActivationClass` | método | `SetInCombat` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:78` | `SAINActivationClass` | método | `SetActiveLayer` | public | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:83` | `SAINActivationClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:100` | `SAINActivationClass` | método | `CheckBotActive` | private | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:120` | `SAINActivationClass` | método | `CheckStandBy` | private | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:132` | `SAINActivationClass` | método | `CheckAllEnemies` | private | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:159` | `SAINActivationClass` | método | `CheckGameEnding` | private | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:166` | `SAINActivationClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:172` | `SAINActivationClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/SAINActivationClass.cs:178` | `SAINActivationClass` | campo | `_nextCheckEnemiesTime` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:14` | `SAINBotUnstuckClass` | construtor | `SAINBotUnstuckClass` |  | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:20` | `SAINBotUnstuckClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:27` | `SAINBotUnstuckClass` | método | `CheckIfPositionChanged` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:35` | `SAINBotUnstuckClass` | campo | `DistThreshold` | const | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:51` | `SAINBotUnstuckClass` | método | `Teleport` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:66` | `SAINBotUnstuckClass` | método | `IsHumanVisible` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:71` | `SAINBotUnstuckClass` | método | `IsHumanClose` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:90` | `SAINBotUnstuckClass` | campo | `_botStuckAfterVault` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:92` | `SAINBotUnstuckClass` | método | `TryVault` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:106` | `SAINBotUnstuckClass` | campo | `_nextVaultCheckTime` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:107` | `SAINBotUnstuckClass` | campo | `DontUnstuckMe` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:109` | `SAINBotUnstuckClass` | campo | `DontUnstuckTheseTypes` | private static readonly | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:111` | `SAINBotUnstuckClass` | método | `checkResetPathFromVault` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:120` | `SAINBotUnstuckClass` | campo | `_botVaulted` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:121` | `SAINBotUnstuckClass` | campo | `_botVaultedTime` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:123` | `SAINBotUnstuckClass` | método | `TryAutoVault` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:147` | `SAINBotUnstuckClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:160` | `SAINBotUnstuckClass` | método | `StartCoroutine` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:168` | `SAINBotUnstuckClass` | campo | `_botUnstuckCoroutine` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:170` | `SAINBotUnstuckClass` | método | `BotUnstuck` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:184` | `SAINBotUnstuckClass` | campo | `_minDistance` | private const | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:185` | `SAINBotUnstuckClass` | campo | `_maxDistance` | private const | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:186` | `SAINBotUnstuckClass` | campo | `_pathLengthCoef` | private const | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:187` | `SAINBotUnstuckClass` | campo | `_minDistancePathLength` | private const | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:191` | `SAINBotUnstuckClass` | método | `CheckIfTeleport` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:198` | `SAINBotUnstuckClass` | campo | `minTeleDist` | const | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:274` | `SAINBotUnstuckClass` | campo | `IsTeleporting` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:276` | `SAINBotUnstuckClass` | método | `ShallCheckPlayer` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:285` | `SAINBotUnstuckClass` | método | `TeleportWithLimit` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:294` | `SAINBotUnstuckClass` | campo | `teleportTimer` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:296` | `SAINBotUnstuckClass` | propriedade | `PathController` | public | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:298` | `SAINBotUnstuckClass` | método | `CalcPath` | private static | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:317` | `SAINBotUnstuckClass` | método | `CheckPathLength` | private static | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:340` | `SAINBotUnstuckClass` | método | `GetHumanPlayers` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:357` | `SAINBotUnstuckClass` | campo | `_pathToPlayer` | private static | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:358` | `SAINBotUnstuckClass` | campo | `_humanPlayers` | private readonly | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:364` | `SAINBotUnstuckClass` | propriedade | `TimeStuck` | public | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:366` | `SAINBotUnstuckClass` | campo | `_checkPositionTimer` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:368` | `SAINBotUnstuckClass` | campo | `_lastPos` | private | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:375` | `SAINBotUnstuckClass` | propriedade | `TimeStartedChangingPosition` | public | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:377` | `SAINBotUnstuckClass` | propriedade | `BotIsStuck` | public | |
| `SAIN/Classes/Bot/SAINBotUnstuckClass.cs:379` | `SAINBotUnstuckClass` | propriedade | `BotHasChangedPosition` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:31` | `SAINCoverClass` | propriedade | `CoverSeekingState` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:33` | `SAINCoverClass` | campo | `OnSpottedInCover` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:35` | `SAINCoverClass` | propriedade | `CoverInUse` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:37` | `SAINCoverClass` | campo | `_spottedTime` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:48` | `SAINCoverClass` | propriedade | `CurrentCoverFinderState` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:54` | `SAINCoverClass` | propriedade | `CoverFinder` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:55` | `SAINCoverClass` | propriedade | `LastHitInCoverTime` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:61` | `SAINCoverClass` | construtor | `SAINCoverClass` |  | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:68` | `SAINCoverClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:74` | `SAINCoverClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:85` | `SAINCoverClass` | campo | `_coverPoints` | private readonly | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:87` | `SAINCoverClass` | método | `FindCoverPoint` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:116` | `SAINCoverClass` | método | `GetGoodCover` | private static | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:131` | `SAINCoverClass` | método | `CheckStartRun` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:178` | `SAINCoverClass` | campo | `_shallSprint` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:180` | `SAINCoverClass` | método | `UpdateCover` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:239` | `SAINCoverClass` | campo | `AGGRESSIVE_NO_COVER` | const | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:251` | `SAINCoverClass` | método | `GetInterval` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:268` | `SAINCoverClass` | campo | `_timeLastUpdate` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:270` | `SAINCoverClass` | método | `SetCoverSeekingState` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:298` | `SAINCoverClass` | método | `StopSeekingCover` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:303` | `SAINCoverClass` | método | `OnStartMoveToCover` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:308` | `SAINCoverClass` | campo | `_runToCoverTime` | private const | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:309` | `SAINCoverClass` | campo | `_runToCoverTimeRandomMin` | private const | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:310` | `SAINCoverClass` | campo | `_runToCoverTimeRandomMax` | private const | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:311` | `SAINCoverClass` | campo | `_startRunCoverTimer` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:313` | `SAINCoverClass` | propriedade | `CoverPoint_MovingTo` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:315` | `SAINCoverClass` | método | `CheckMoveToCover` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:324` | `SAINCoverClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:339` | `SAINCoverClass` | método | `FindPointInDirection` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:362` | `SAINCoverClass` | método | `createDebug` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:373` | `SAINCoverClass` | método | `GetHit` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:388` | `SAINCoverClass` | método | `ActivateCoverFinder` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:421` | `SAINCoverClass` | método | `SortPointsByPathDist` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:426` | `SAINCoverClass` | método | `TrySetProneConditional` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:455` | `SAINCoverClass` | método | `CheckLimbsForCover` | public | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:458` | `SAINCoverClass` | campo | `rayDistance` | const | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:472` | `SAINCoverClass` | método | `CheckLimbForCover` | private | |
| `SAIN/Classes/Bot/SAINCoverClass.cs:479` | `SAINCoverClass` | campo | `_debugCoverObject` | private | |
| `SAIN/Classes/Bot/SAINNotLooking.cs:14` | `SAINNotLooking` | método | `GetSpreadIncrease` | public static | |
| `SAIN/Classes/Bot/SAINNotLooking.cs:23` | `SAINNotLooking` | método | `GetVisionSpeedDecrease` | public static | |
| `SAIN/Classes/Bot/SAINNotLooking.cs:32` | `SAINNotLooking` | método | `CheckIfPlayerNotLooking` | private static | |
| `SAIN/Classes/Bot/SAINNotLooking.cs:45` | `SAINNotLooking` | método | `CheckIfPlayerNotLooking` | private static | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:14` | `BotDecisionManager` | campo | `DECISION_FREQUENCY` | private const | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:16` | `BotDecisionManager` | campo | `OnDecisionMade` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:18` | `BotDecisionManager` | propriedade | `HasDecisionToggle` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:20` | `BotDecisionManager` | propriedade | `CurrentCombatDecision` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:21` | `BotDecisionManager` | propriedade | `PreviousCombatDecision` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:22` | `BotDecisionManager` | propriedade | `CurrentSquadDecision` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:23` | `BotDecisionManager` | propriedade | `PreviousSquadDecision` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:24` | `BotDecisionManager` | propriedade | `CurrentSelfDecision` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:25` | `BotDecisionManager` | propriedade | `PreviousSelfDecision` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:32` | `BotDecisionManager` | propriedade | `ChangeDecisionTime` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:38` | `BotDecisionManager` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:44` | `BotDecisionManager` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:53` | `BotDecisionManager` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:59` | `BotDecisionManager` | método | `shallTagillaHammerAttack` | private | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:105` | `BotDecisionManager` | método | `getDecision` | private | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:181` | `BotDecisionManager` | método | `SetDecisions` | private | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:216` | `BotDecisionManager` | método | `checkForNewDecision` | private | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:255` | `BotDecisionManager` | campo | `_lastDecisionEnemy` | private | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:257` | `BotDecisionManager` | método | `ResetDecisions` | public | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:267` | `BotDecisionManager` | método | `resetDecisions` | private | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:275` | `BotDecisionManager` | método | `ContinueMoveToCover` | private | |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:315` | `BotDecisionManager` | campo | `_nextGetDecisionTime` | private | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:14` | `DogFightDecisionClass` | construtor | `DogFightDecisionClass` |  | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:20` | `DogFightDecisionClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:26` | `DogFightDecisionClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:32` | `DogFightDecisionClass` | método | `CheckShallDogFight` | public | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:102` | `DogFightDecisionClass` | método | `ShallDogfightEnemy` | private | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:113` | `DogFightDecisionClass` | método | `shallClearDogfightTarget` | private | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:128` | `DogFightDecisionClass` | campo | `_changeDFTargetTime` | private | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:130` | `DogFightDecisionClass` | campo | `_lastDogFightTarget` | private | |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:132` | `DogFightDecisionClass` | método | `checkClear` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:14` | `EnemyDecisionClass` | campo | `RushEnemyMaxPathDistance` | private static readonly | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:15` | `EnemyDecisionClass` | campo | `RushEnemyMaxPathDistanceSprint` | private static readonly | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:16` | `EnemyDecisionClass` | campo | `RushEnemyLowAmmoRatio` | private static readonly | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:17` | `EnemyDecisionClass` | campo | `FREEZE_MAX_DISTANCE` | private const | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:18` | `EnemyDecisionClass` | campo | `FREEZE_MIN_TIMESINCESEEN` | private const | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:19` | `EnemyDecisionClass` | campo | `FREEZE_MAX_TIMESINCEHEARD` | private const | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:21` | `EnemyDecisionClass` | propriedade | `DebugSearchReasons` | public | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:22` | `EnemyDecisionClass` | propriedade | `FrozenDuration` | public | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:23` | `EnemyDecisionClass` | propriedade | `TimeToUnfreeze` | public | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:24` | `EnemyDecisionClass` | propriedade | `DecisionReasons` | public | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:25` | `EnemyDecisionClass` | propriedade | `ShiftCoverComplete` | public | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:26` | `EnemyDecisionClass` | propriedade | `DebugShallSearch` | public | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:28` | `EnemyDecisionClass` | construtor | `EnemyDecisionClass` |  | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:34` | `EnemyDecisionClass` | método | `GetDecision` | public | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:182` | `EnemyDecisionClass` | método | `CanBeAggressive` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:203` | `EnemyDecisionClass` | método | `shallFreezeAndWait` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:252` | `EnemyDecisionClass` | método | `shallThrowGrenade` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:257` | `EnemyDecisionClass` | método | `shallRushEnemy` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:314` | `EnemyDecisionClass` | método | `checkInRangeForRush` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:329` | `EnemyDecisionClass` | método | `shallShiftCover` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:386` | `EnemyDecisionClass` | método | `ContinueShiftCover` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:408` | `EnemyDecisionClass` | método | `shallMoveToEngage` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:442` | `EnemyDecisionClass` | método | `shallShootDistantEnemy` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:471` | `EnemyDecisionClass` | método | `shallSearch` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:487` | `EnemyDecisionClass` | método | `shallStandAndShoot` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:599` | `EnemyDecisionClass` | campo | `_nextShootDistTargetTime` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:600` | `EnemyDecisionClass` | campo | `_endShootDistTargetTime` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:601` | `EnemyDecisionClass` | campo | `TimeForNewShift` | private | |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:602` | `EnemyDecisionClass` | campo | `ShiftResetTimer` | private | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:80` | `SAINDecisionClass` | propriedade | `DecisionManager` | public | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:81` | `SAINDecisionClass` | propriedade | `DogFightDecision` | public | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:82` | `SAINDecisionClass` | propriedade | `SelfActionDecisions` | public | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:83` | `SAINDecisionClass` | propriedade | `EnemyDecisions` | public | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:84` | `SAINDecisionClass` | propriedade | `SquadDecisions` | public | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:86` | `SAINDecisionClass` | construtor | `SAINDecisionClass` |  | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:97` | `SAINDecisionClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:107` | `SAINDecisionClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:117` | `SAINDecisionClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:127` | `SAINDecisionClass` | método | `ResetDecisions` | public | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:9` | `SAINSelfActionClass` | construtor | `SAINSelfActionClass` |  | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:15` | `SAINSelfActionClass` | campo | `_handsBusyTimer` | private | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:16` | `SAINSelfActionClass` | campo | `_nextCheckTime` | private | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:19` | `SAINSelfActionClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:99` | `SAINSelfActionClass` | método | `DoFirstAid` | public | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:115` | `SAINSelfActionClass` | campo | `_firstAidTimer` | private | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:117` | `SAINSelfActionClass` | método | `DoSurgery` | public | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:133` | `SAINSelfActionClass` | campo | `_trySurgeryTime` | private | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:135` | `SAINSelfActionClass` | método | `DoStims` | public | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:155` | `SAINSelfActionClass` | campo | `_stimTimer` | private | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:157` | `SAINSelfActionClass` | método | `HaveStimsToHelp` | private | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:162` | `SAINSelfActionClass` | método | `BotCancelReload` | public | |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:170` | `SAINSelfActionClass` | campo | `_nextHealTime` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:15` | `SelfActionDecisionClass` | construtor | `SelfActionDecisionClass` |  | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:26` | `SelfActionDecisionClass` | método | `GetDecision` | public | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:57` | `SelfActionDecisionClass` | campo | `_lastReloadTime` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:59` | `SelfActionDecisionClass` | método | `CheckDoReload` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:61` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MIN_PEACE` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:62` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MAX` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:165` | `SelfActionDecisionClass` | método | `TryReload` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:186` | `SelfActionDecisionClass` | método | `CheckReloadRatiosCanReload` | private static | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:236` | `SelfActionDecisionClass` | método | `StartBotHeal` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:240` | `SelfActionDecisionClass` | campo | `TimeSinceShotToBlockHeal` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:272` | `SelfActionDecisionClass` | campo | `_nextCheckHealTime` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:274` | `SelfActionDecisionClass` | método | `CheckContinueSelfAction` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:303` | `SelfActionDecisionClass` | método | `checkContinueReload` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:350` | `SelfActionDecisionClass` | método | `checkContinueSurgery` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:369` | `SelfActionDecisionClass` | método | `checkContinueFirstAid` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:387` | `SelfActionDecisionClass` | método | `checkContinueStims` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:410` | `SelfActionDecisionClass` | método | `checkDecisionTooLong` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:415` | `SelfActionDecisionClass` | método | `GetCanUseStims` | public | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:426` | `SelfActionDecisionClass` | método | `startUseStims` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:455` | `SelfActionDecisionClass` | método | `startFirstAid` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:476` | `SelfActionDecisionClass` | método | `ShallUseStimsCheckEnemy` | private static | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:508` | `SelfActionDecisionClass` | método | `ShallFirstAidCheckEnemy` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:562` | `SelfActionDecisionClass` | método | `CheckReloadByAmmoRemaining` | private static | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:564` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_UPPER` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:569` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_UPPER_DIST_ENEMY_Far` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:570` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_UPPER_DIST_ENEMY_VeryFar` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:572` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:576` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID_DIST_ENEMY_Mid` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:577` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID_DIST_ENEMY_Far` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:578` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID_DIST_ENEMY_VeryFar` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:580` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:583` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Close` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:584` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Mid` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:585` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Far` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:586` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_VeryFar` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:588` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MINIMUM_TIMESINCESEEN` | const | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:697` | `SelfActionDecisionClass` | método | `LowOnAmmo` | public | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:715` | `SelfActionDecisionClass` | método | `getAmmoRatio` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:734` | `SelfActionDecisionClass` | campo | `_ammoRatio` | private | |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:735` | `SelfActionDecisionClass` | campo | `_nextGetRatioTime` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:12` | `SquadDecisionClass` | construtor | `SquadDecisionClass` |  | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:23` | `SquadDecisionClass` | método | `GetDecision` | public | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:48` | `SquadDecisionClass` | método | `EnemyDecision` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:102` | `SquadDecisionClass` | campo | `PushSuppressedEnemyMaxPathDistance` | private static readonly | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:103` | `SquadDecisionClass` | campo | `PushSuppressedEnemyMaxPathDistanceSprint` | private static readonly | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:104` | `SquadDecisionClass` | campo | `PushSuppressedEnemyLowAmmoRatio` | private static readonly | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:106` | `SquadDecisionClass` | método | `shallPushSuppressedEnemy` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:159` | `SquadDecisionClass` | método | `shallSuppressEnemy` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:184` | `SquadDecisionClass` | método | `shallGroupSearch` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:196` | `SquadDecisionClass` | método | `shallGroupSearch` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:213` | `SquadDecisionClass` | método | `doesMemberShareEnemy` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:227` | `SquadDecisionClass` | método | `shallHelp` | private | |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:246` | `SquadDecisionClass` | método | `shallRegroup` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:8` | `DoorDataStruct` | campo | `DOORS_POSSIBLE_OPEN_DISTANCE_SQR` | private const | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:9` | `DoorDataStruct` | campo | `DOORS_POSSIBLE_CLOSE_DISTANCE_SQR` | private const | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:10` | `DoorDataStruct` | campo | `DOOR_INTERACTION_INTERVAL` | private const | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:11` | `DoorDataStruct` | campo | `DOOR_OPEN_INTERVAL` | private const | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:12` | `DoorDataStruct` | campo | `DOOR_CLOSE_INTERVAL` | private const | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:14` | `DoorDataStruct` | método | `CanInteractByTime` | public readonly | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:31` | `DoorDataStruct` | método | `OnInteract` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:50` | `DoorDataStruct` | campo | `LastInteractTime` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:51` | `DoorDataStruct` | campo | `LastOpenTime` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:52` | `DoorDataStruct` | campo | `LastCloseTime` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:53` | `DoorDataStruct` | campo | `Link` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:54` | `DoorDataStruct` | campo | `Door` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:55` | `DoorDataStruct` | campo | `CurrentSqrMagnitude` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:56` | `DoorDataStruct` | campo | `Direction` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:57` | `DoorDataStruct` | campo | `DirectionNormal` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:59` | `DoorDataStruct` | método | `ManualUpdate` | public | |
| `SAIN/Classes/Bot/Doors/DoorData.cs:67` | `DoorDataStruct` | método | `InRangeToInteract` | public readonly | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:12` | `DoorOpener` | propriedade | `Interacting` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:14` | `DoorOpener` | propriedade | `InteractionType` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:16` | `DoorOpener` | construtor | `DoorOpener` |  | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:22` | `DoorOpener` | campo | `DOOR_UPDATE_INTERVAL` | private const | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:24` | `DoorOpener` | propriedade | `_interactionDoors` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:25` | `DoorOpener` | propriedade | `_allDoors` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:26` | `DoorOpener` | propriedade | `CurrentVoxel` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:28` | `DoorOpener` | método | `TryInteractWithDoor` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:47` | `DoorOpener` | método | `GetActiveDoor` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:56` | `DoorOpener` | método | `SelectDoor` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:58` | `DoorOpener` | campo | `RAY_LENGTH` | const | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:105` | `DoorOpener` | método | `Clear` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:115` | `DoorOpener` | campo | `_interactionDoorIndex` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:117` | `DoorOpener` | método | `SearchForDoors` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:158` | `DoorOpener` | método | `FindDoorFromCollider` | private static | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:183` | `DoorOpener` | método | `RaycastToDoors` | private static | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:192` | `DoorOpener` | campo | `SPHERECAST_RADIUS` | const | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:193` | `DoorOpener` | campo | `SPHERECAST_DISTANCE` | const | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:285` | `DoorOpener` | método | `IsDoorOpenable` | private static | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:300` | `DoorOpener` | campo | `_nextDoorUpdateTime` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:302` | `DoorOpener` | método | `CanInteract` | private static | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:315` | `DoorOpener` | método | `InteractWithDoor` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:356` | `DoorOpener` | método | `ShallKickOpen` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:370` | `DoorOpener` | método | `WantToKick` | private | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:399` | `DoorOpener` | método | `IsDoorPullOpen` | public static | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:409` | `DoorOpener` | campo | `ActiveDoor` | public | |
| `SAIN/Classes/Bot/Doors/DoorOpener.cs:410` | `DoorOpener` | campo | `_doorInteractionEndTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:17` | `Enemy` | propriedade | `PositionSmoother` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:19` | `Enemy` | método | `ShallCheckLook` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:36` | `Enemy` | método | `ShallCheckLoS` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:51` | `Enemy` | método | `LookUpdateInterval` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:81` | `Enemy` | campo | `_nextCheckLookTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:82` | `Enemy` | campo | `_nextCheckLoSTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:92` | `Enemy` | método | `GetDistanceToPlayer` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:100` | `Enemy` | método | `IsPlayerInRange` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:106` | `Enemy` | método | `TickEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:129` | `Enemy` | campo | `OnEnemyDisposed` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:131` | `Enemy` | propriedade | `EnemyName` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:132` | `Enemy` | propriedade | `EnemyProfileId` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:133` | `Enemy` | propriedade | `EnemyPlayerComponent` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:134` | `Enemy` | propriedade | `EnemyPlayer` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:135` | `Enemy` | propriedade | `EnemyTransform` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:136` | `Enemy` | propriedade | `EnemyPlayerData` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:151` | `Enemy` | método | `IsShooter` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:156` | `Enemy` | método | `IsSamePlayer` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:161` | `Enemy` | propriedade | `Events` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:162` | `Enemy` | propriedade | `KnownPlaces` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:163` | `Enemy` | propriedade | `Status` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:164` | `Enemy` | propriedade | `Vision` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:165` | `Enemy` | propriedade | `Path` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:166` | `Enemy` | propriedade | `EnemyInfo` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:167` | `Enemy` | propriedade | `Aim` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:168` | `Enemy` | propriedade | `Hearing` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:175` | `Enemy` | propriedade | `RealDistance` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:176` | `Enemy` | propriedade | `IsSniper` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:177` | `Enemy` | propriedade | `VisiblePathPoint` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:178` | `Enemy` | propriedade | `VisiblePathPointDistanceToBot` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:179` | `Enemy` | propriedade | `VisiblePathPointDistanceToEnemyLastKnown` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:180` | `Enemy` | propriedade | `VisiblePathPointSignedAngle` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:213` | `Enemy` | propriedade | `WasValid` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:225` | `Enemy` | propriedade | `FirstContactReported` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:242` | `Enemy` | propriedade | `EnemyDirection` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:243` | `Enemy` | propriedade | `EnemyDirectionNormal` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:290` | `Enemy` | campo | `SQUADREPORT_SIGHT_INTERVAL` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:292` | `Enemy` | método | `IsEnemyActive` | public static | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:325` | `Enemy` | construtor | `Enemy` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:353` | `Enemy` | campo | `OwnerProfileId` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:355` | `Enemy` | método | `Init` | public override | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:367` | `Enemy` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:381` | `Enemy` | método | `OnEnemyKnownChanged` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:391` | `Enemy` | método | `UpdateVisiblePathPointDist` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:398` | `Enemy` | método | `TryUpdateVisPathDist` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:420` | `Enemy` | método | `GetVisibilePathPoint` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:435` | `Enemy` | método | `ClearVisiblePathPoint` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:444` | `Enemy` | método | `SetLastVisiblePathPoint` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:474` | `Enemy` | método | `SetLastCornerAsVisiblePathPoint` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:482` | `Enemy` | método | `FindLookPoint` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:522` | `Enemy` | método | `CheckValid` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:533` | `Enemy` | método | `IsEnemyValid` | public static | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:573` | `Enemy` | método | `IsTargetInSuppRange` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:596` | `Enemy` | método | `UpdateDistAndDirection` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:612` | `Enemy` | método | `FindCenterMass` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:620` | `Enemy` | método | `UpdateLastSeenPosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:633` | `Enemy` | método | `UpdateCurrentEnemyPos` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:643` | `Enemy` | método | `EnemyPositionReported` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:655` | `Enemy` | método | `SetEnemyAsSniper` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:664` | `Enemy` | propriedade | `KnownChecker` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:666` | `Enemy` | campo | `_visPathPointIsCorner` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:667` | `Enemy` | campo | `NextCheckFlashLightTime` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:668` | `Enemy` | campo | `_nextReportSightTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:13` | `EnemyData` | campo | `Enemy` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:14` | `EnemyData` | campo | `EnemyInfo` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:15` | `EnemyData` | campo | `EnemyTransform` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:16` | `EnemyData` | campo | `EnemyPlayerComponent` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:17` | `EnemyData` | campo | `EnemyPlayer` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:22` | `EnemyBase` | construtor | `EnemyBase` |  | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:36` | `EnemyBase` | propriedade | `Enemy` | protected | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:37` | `EnemyBase` | propriedade | `EnemyInfo` | protected | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:38` | `EnemyBase` | propriedade | `EnemyTransform` | protected | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:39` | `EnemyBase` | propriedade | `EnemyPlayerComponent` | protected | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:40` | `EnemyBase` | propriedade | `EnemyPlayer` | protected | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:42` | `EnemyBase` | propriedade | `Bot` | public | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:43` | `EnemyBase` | propriedade | `PlayerComponent` | public | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:44` | `EnemyBase` | propriedade | `BotOwner` | public | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:45` | `EnemyBase` | propriedade | `Player` | public | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:47` | `EnemyBase` | método | `Init` | public virtual | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:54` | `EnemyBase` | método | `OnEnemyKnownChanged` | protected virtual | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:56` | `EnemyBase` | método | `UpdatePresetSettings` | protected virtual | |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:58` | `EnemyBase` | método | `Dispose` | public virtual | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:8` | `EnemyKnownChecker` | campo | `Enemy` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:10` | `EnemyKnownChecker` | método | `Init` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:15` | `EnemyKnownChecker` | método | `TickEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:21` | `EnemyKnownChecker` | método | `Dispose` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:26` | `EnemyKnownChecker` | método | `BotStateChanged` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:34` | `EnemyKnownChecker` | método | `SetEnemyKnown` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:39` | `EnemyKnownChecker` | método | `ShallKnowEnemy` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:83` | `EnemyKnownChecker` | campo | `LAST_KNOWN_TIME_UPDATE_UPPER_LIMIT` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:85` | `EnemyKnownChecker` | método | `BotIsSearchingForMe` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:9` | `EnemyEvents` | propriedade | `OnEnemyLineOfSightChanged` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:10` | `EnemyEvents` | propriedade | `OnEnemyKnownChanged` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:11` | `EnemyEvents` | propriedade | `OnActiveThreatChanged` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:12` | `EnemyEvents` | propriedade | `OnVisionChange` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:13` | `EnemyEvents` | propriedade | `OnSearch` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:14` | `EnemyEvents` | propriedade | `OnEnemyCanShootChanged` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:16` | `EnemyEvents` | campo | `OnEnemyLocationsSearched` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:17` | `EnemyEvents` | campo | `OnFirstSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:18` | `EnemyEvents` | campo | `OnEnemyShot` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:19` | `EnemyEvents` | campo | `OnBeingShotByEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:20` | `EnemyEvents` | campo | `OnPositionUpdated` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:21` | `EnemyEvents` | campo | `OnEnemyHeard` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:22` | `EnemyEvents` | campo | `OnHealthStatusChanged` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:24` | `EnemyEvents` | construtor | `EnemyEvents` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:35` | `EnemyEvents` | campo | `Enemy` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:37` | `EnemyEvents` | método | `Init` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:42` | `EnemyEvents` | método | `Dispose` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:50` | `EnemyEvents` | método | `EnemyLocationsSearched` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:55` | `EnemyEvents` | método | `LastKnownUpdated` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:61` | `EnemyEvents` | método | `ShotByEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:66` | `EnemyEvents` | método | `HealthStatusChanged` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:71` | `EnemyEvents` | método | `EnemyFirstSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:76` | `EnemyEvents` | método | `EnemyHeard` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:81` | `EnemyEvents` | método | `enemyHit` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:96` | `EnemyToggleEvent` | construtor | `EnemyToggleEvent` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:102` | `EnemyToggleEventTimeTracked` | construtor | `EnemyToggleEventTimeTracked` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:12` | `EnemyHearing` | propriedade | `Heard` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:13` | `EnemyHearing` | propriedade | `EnemyHeardFromPeace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:19` | `EnemyHearing` | propriedade | `LastSoundHeard` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:20` | `EnemyHearing` | propriedade | `LastHeardPosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:22` | `EnemyHearing` | campo | `REPORT_HEARD_FREQUENCY` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:24` | `EnemyHearing` | método | `Init` | public override | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:30` | `EnemyHearing` | método | `TickEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:38` | `EnemyHearing` | método | `resetHeardFromPeace` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:43` | `EnemyHearing` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:49` | `EnemyHearing` | método | `OnEnemyKnownChanged` | protected override | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:61` | `EnemyHearing` | método | `SetHeard` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:98` | `EnemyHearing` | método | `updateEnemyAction` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:137` | `EnemyHearing` | método | `UpdateHeardPosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:148` | `EnemyHearing` | campo | `_nextReportHeardTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs:149` | `EnemyHearing` | campo | `_timeLastHeard` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:10` | `PathVisibilityConfig` | construtor | `PathVisibilityConfig` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:24` | `PathVisibilityConfig` | campo | `characterHeight` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:25` | `PathVisibilityConfig` | campo | `startHeight` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:26` | `PathVisibilityConfig` | campo | `startHeightOffset` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:27` | `PathVisibilityConfig` | campo | `maxPathLength` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:28` | `PathVisibilityConfig` | campo | `stackHeight` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:29` | `PathVisibilityConfig` | campo | `height` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:30` | `PathVisibilityConfig` | campo | `spacing` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:31` | `PathVisibilityConfig` | campo | `heightStep` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:32` | `PathVisibilityConfig` | campo | `distanceBetweenPoints` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:37` | `BotVisiblePathNode` | construtor | `BotVisiblePathNode` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:44` | `BotVisiblePathNode` | construtor | `BotVisiblePathNode` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:49` | `BotVisiblePathNode` | campo | `Point` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:50` | `BotVisiblePathNode` | campo | `Visible` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:51` | `BotVisiblePathNode` | campo | `CornerStartIndex` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:52` | `BotVisiblePathNode` | campo | `CornerEndIndex` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:82` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_VERYCLOSE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:83` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_CLOSE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:84` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_MID` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:85` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_FAR` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:87` | `SAINEnemyPath` | propriedade | `PathLength` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:89` | `SAINEnemyPath` | propriedade | `DistanceToEnemyPositionFromLastCorner` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:91` | `SAINEnemyPath` | propriedade | `PathToEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:102` | `SAINEnemyPath` | propriedade | `AllPathNodes` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:104` | `SAINEnemyPath` | propriedade | `VisibleNodes` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:106` | `SAINEnemyPath` | propriedade | `AllPathNodeCount` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:108` | `SAINEnemyPath` | método | `OnEnemyKnownChanged` | protected override | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:116` | `SAINEnemyPath` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:122` | `SAINEnemyPath` | método | `CheckCalcPath` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:144` | `SAINEnemyPath` | método | `ShallCheckPathVision` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:185` | `SAINEnemyPath` | campo | `_newPath` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:186` | `SAINEnemyPath` | campo | `_lastBotHeadPos` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:187` | `SAINEnemyPath` | campo | `_nextPathVisionCheck` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:189` | `SAINEnemyPath` | método | `ShallCalcNewPath` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:222` | `SAINEnemyPath` | método | `CalcPathLengthCreateVisionNodes` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:336` | `SAINEnemyPath` | método | `GeneratePoints` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:363` | `SAINEnemyPath` | método | `Clear` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:371` | `SAINEnemyPath` | método | `calcDelayOnDistance` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:431` | `SAINEnemyPath` | campo | `MAX_FREQ_CALCPATH` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:432` | `SAINEnemyPath` | campo | `MAX_FREQ_CALCPATH_AI` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:433` | `SAINEnemyPath` | campo | `MAX_FREQ_CALCPATH_DISTANCE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:435` | `SAINEnemyPath` | campo | `MIN_FREQ_CALCPATH` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:436` | `SAINEnemyPath` | campo | `MIN_FREQ_CALCPATH_AI` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:437` | `SAINEnemyPath` | campo | `MIN_FREQ_CALCPATH_DISTANCE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:439` | `SAINEnemyPath` | campo | `DISTANCE_DIFFERENCE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:440` | `SAINEnemyPath` | campo | `PERFORMANCE_MODE_COEF` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:441` | `SAINEnemyPath` | campo | `CURRENTENEMY_COEF` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:443` | `SAINEnemyPath` | método | `isEnemyInRange` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:448` | `SAINEnemyPath` | campo | `MAX_CALCPATH_RANGE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:449` | `SAINEnemyPath` | campo | `MAX_CALCPATH_RANGE_AI` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:451` | `SAINEnemyPath` | método | `checkPositionsChanged` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:469` | `SAINEnemyPath` | campo | `_enemyLastPosChecked` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:470` | `SAINEnemyPath` | campo | `_botLastPosChecked` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:471` | `SAINEnemyPath` | campo | `_calcPathTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:11` | `EnemyKnownPlaces` | propriedade | `LastKnownPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:12` | `EnemyKnownPlaces` | propriedade | `LastSeenPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:13` | `EnemyKnownPlaces` | propriedade | `LastHeardPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:14` | `EnemyKnownPlaces` | propriedade | `LastSquadSeenPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:15` | `EnemyKnownPlaces` | propriedade | `LastSquadHeardPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:74` | `EnemyKnownPlaces` | propriedade | `SearchedAllKnownLocations` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:76` | `EnemyKnownPlaces` | método | `checkSearched` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:98` | `EnemyKnownPlaces` | propriedade | `AllEnemyPlaces` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:100` | `EnemyKnownPlaces` | construtor | `EnemyKnownPlaces` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:112` | `EnemyKnownPlaces` | campo | `Enemy` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:114` | `EnemyKnownPlaces` | método | `Init` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:119` | `EnemyKnownPlaces` | método | `TickEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:132` | `EnemyKnownPlaces` | método | `Dispose` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:145` | `EnemyKnownPlaces` | método | `OnEnemyKnownChanged` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:153` | `EnemyKnownPlaces` | método | `clearAllPlaces` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:164` | `EnemyKnownPlaces` | método | `createDebug` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:188` | `EnemyKnownPlaces` | método | `tryTalk` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:199` | `EnemyKnownPlaces` | método | `SetPlaceAsSearched` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:212` | `EnemyKnownPlaces` | método | `updateDebugString` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:240` | `EnemyKnownPlaces` | método | `UpdateSeenPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:255` | `EnemyKnownPlaces` | método | `UpdateSquadSeenPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:276` | `EnemyKnownPlaces` | método | `UpdatePersonalHeardPosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:293` | `EnemyKnownPlaces` | método | `UpdateSquadHeardPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:320` | `EnemyKnownPlaces` | método | `SetLastKnown` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:335` | `EnemyKnownPlaces` | propriedade | `TimeLastKnownUpdated` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:337` | `EnemyKnownPlaces` | campo | `_placeData` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:338` | `EnemyKnownPlaces` | campo | `_nextTalkClearTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:339` | `EnemyKnownPlaces` | campo | `_nextCheckSearchTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:341` | `EnemyKnownPlaces` | campo | `debugLastKnown` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:343` | `EnemyKnownPlaces` | campo | `_guiObjects` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:11` | `PlaceData` | campo | `IsAI` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:12` | `PlaceData` | campo | `OwnerEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:13` | `PlaceData` | campo | `Owner` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:14` | `PlaceData` | campo | `OwnerID` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:27` | `EnemyPlace` | campo | `OnDispose` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:29` | `EnemyPlace` | propriedade | `PlaceData` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:30` | `EnemyPlace` | propriedade | `PlaceType` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:31` | `EnemyPlace` | propriedade | `SoundType` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:33` | `EnemyPlace` | propriedade | `Visible` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:34` | `EnemyPlace` | propriedade | `IsDanger` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:36` | `EnemyPlace` | propriedade | `BotPositionWhenUpdated` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:37` | `EnemyPlace` | propriedade | `EnemyRealPositionWhenUpdated` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:39` | `EnemyPlace` | propriedade | `BodyPartPositions` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:41` | `EnemyPlace` | método | `EnemyHeadAtPosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:74` | `EnemyPlace` | método | `SetDistances` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:91` | `EnemyPlace` | método | `SetVisibilityOfPlace` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:107` | `EnemyPlace` | campo | `ENEMY_DIST_TO_PLACE_CHECK_FREQ` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:108` | `EnemyPlace` | campo | `ENEMY_DIST_TO_PLACE_FOR_LEAVE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:109` | `EnemyPlace` | campo | `ENEMY_DIST_TO_PLACE_FOR_LEAVE_AI` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:111` | `EnemyPlace` | construtor | `EnemyPlace` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:121` | `EnemyPlace` | construtor | `EnemyPlace` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:131` | `EnemyPlace` | método | `SetPosition` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:141` | `EnemyPlace` | método | `SetLastKnownPartPositions` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:153` | `EnemyPlace` | método | `Dispose` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:163` | `EnemyPlace` | método | `UpdatePosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:177` | `EnemyPlace` | método | `checkNewValue` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:185` | `EnemyPlace` | campo | `ENEMY_DIST_RECHECK_MIN_SQRMAG` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:192` | `EnemyPlace` | propriedade | `DistanceToBot` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:193` | `EnemyPlace` | propriedade | `DistanceToEnemyRealPosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:195` | `EnemyPlace` | método | `updateDistancesNow` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:201` | `EnemyPlace` | método | `Distance` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:206` | `EnemyPlace` | método | `DistanceSqr` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:264` | `EnemyPlace` | campo | `_position` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:265` | `EnemyPlace` | campo | `_nextCheckLeaveTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:266` | `EnemyPlace` | campo | `_timeLastUpdated` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:267` | `EnemyPlace` | campo | `_hasArrivedPers` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:268` | `EnemyPlace` | campo | `_timeArrivedPers` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:269` | `EnemyPlace` | campo | `_hasArrivedSquad` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:270` | `EnemyPlace` | campo | `_timeArrivedSquad` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:271` | `EnemyPlace` | campo | `_hasSeenPers` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:272` | `EnemyPlace` | campo | `_timeSeenPers` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:273` | `EnemyPlace` | campo | `_hasSquadSeen` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:274` | `EnemyPlace` | campo | `_timeSquadSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:11` | `EnemyAim` | campo | `CALC_SCATTER_FREQ` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:12` | `EnemyAim` | campo | `CALC_SCATTER_FREQ_AI` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:14` | `EnemyAim` | construtor | `EnemyAim` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:30` | `EnemyAim` | campo | `_modifier` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:31` | `EnemyAim` | campo | `_getModTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:155` | `EnemyAim` | método | `CalcVisFactor` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:196` | `EnemyAim` | campo | `_visFactor` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:197` | `EnemyAim` | campo | `_checkVisTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:198` | `EnemyAim` | campo | `_checkVisFreq` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:10` | `SAINEnemyStatus` | campo | `OnEnemyShotAtMe` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:12` | `SAINEnemyStatus` | propriedade | `EnemyHealthStatus` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:13` | `SAINEnemyStatus` | propriedade | `VulnerableAction` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:15` | `SAINEnemyStatus` | método | `TickEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:19` | `SAINEnemyStatus` | campo | `DOT_THRESHOLD_LOOK_AT_ME` | const | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:20` | `SAINEnemyStatus` | campo | `DOT_THRESHOLD_POINTWEAPON_AT_ME` | const | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:37` | `SAINEnemyStatus` | método | `updateHealthStatus` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:53` | `SAINEnemyStatus` | método | `OnEnemyKnownChanged` | protected override | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:61` | `SAINEnemyStatus` | método | `CheckVulnerableAction` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:86` | `SAINEnemyStatus` | método | `UpdateVulnerableState` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:91` | `SAINEnemyStatus` | método | `SetVulnerableAction` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:128` | `SAINEnemyStatus` | método | `ResetActions` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:170` | `SAINEnemyStatus` | método | `UpdateShotStatus` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:179` | `SAINEnemyStatus` | método | `UpdateShotPos` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:199` | `SAINEnemyStatus` | propriedade | `SearchingBecauseLooting` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:237` | `SAINEnemyStatus` | propriedade | `NumberOfSearchesStarted` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:239` | `SAINEnemyStatus` | método | `GetHit` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:255` | `SAINEnemyStatus` | propriedade | `ShotMe` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:256` | `SAINEnemyStatus` | propriedade | `TimeFirstShot` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:257` | `SAINEnemyStatus` | propriedade | `TimeLastShotMe` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:258` | `SAINEnemyStatus` | propriedade | `LastShotPosition` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:260` | `SAINEnemyStatus` | propriedade | `ShotAtMe` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:261` | `SAINEnemyStatus` | propriedade | `TimeFirstShotAtMe` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:262` | `SAINEnemyStatus` | propriedade | `TimeLastShotAtMe` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:264` | `SAINEnemyStatus` | método | `RegisterEnemyFlyBy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:277` | `SAINEnemyStatus` | campo | `_heardRecently` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:278` | `SAINEnemyStatus` | campo | `_enemyIsReloading` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:279` | `SAINEnemyStatus` | campo | `_enemyHasGrenade` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:280` | `SAINEnemyStatus` | campo | `_enemyIsHealing` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:281` | `SAINEnemyStatus` | campo | `_enemyShotAtMe` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:282` | `SAINEnemyStatus` | campo | `_enemyIsSuppressed` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:283` | `SAINEnemyStatus` | campo | `_enemyLooting` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:284` | `SAINEnemyStatus` | campo | `_enemySurgery` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:285` | `SAINEnemyStatus` | campo | `_shotByEnemy` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:286` | `SAINEnemyStatus` | campo | `_lookAtMe` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:287` | `SAINEnemyStatus` | campo | `_pointWeaponAtMe` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:288` | `SAINEnemyStatus` | campo | `_nextCheckEnemyLookTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:289` | `SAINEnemyStatus` | campo | `_maxDistFromPosFlareEnabled` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:290` | `SAINEnemyStatus` | campo | `_nextCheckHealthTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:8` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:9` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ_AI` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:10` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ_KNOWN` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:11` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ_KNOWN_AI` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:12` | `EnemyAnglesClass` | campo | `CALC_ANGLE_CURRENT_COEF` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:14` | `EnemyAnglesClass` | propriedade | `CanBeSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:15` | `EnemyAnglesClass` | propriedade | `MaxVisionAngle` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:16` | `EnemyAnglesClass` | propriedade | `AngleToEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:17` | `EnemyAnglesClass` | propriedade | `AngleToEnemyHorizontal` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:18` | `EnemyAnglesClass` | propriedade | `AngleToEnemyHorizontalSigned` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:19` | `EnemyAnglesClass` | propriedade | `AngleToEnemyVertical` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:20` | `EnemyAnglesClass` | propriedade | `AngleToEnemyVerticalSigned` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:22` | `EnemyAnglesClass` | método | `CalcAngles` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:61` | `EnemyAnglesClass` | método | `CalcVerticalAngle` | public static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:73` | `EnemyAnglesClass` | método | `CalcHorizontalAngle` | public static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:81` | `EnemyAnglesClass` | campo | `_calcAngleTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:10` | `EnemyGainSightClass` | método | `GetGainSightModifier` | public static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:15` | `EnemyGainSightClass` | campo | `UNDER_FIRE_FROM_ME_COEF` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:17` | `EnemyGainSightClass` | campo | `DIST_SEEN_MIN_COEF` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:18` | `EnemyGainSightClass` | campo | `DIST_SEEN_MIN_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:19` | `EnemyGainSightClass` | campo | `DIST_SEEN_MAX_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:21` | `EnemyGainSightClass` | campo | `DIST_HEARD_MIN_COEF` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:22` | `EnemyGainSightClass` | campo | `DIST_HEARD_MIN_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:23` | `EnemyGainSightClass` | campo | `DIST_HEARD_MAX_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:25` | `EnemyGainSightClass` | campo | `TIME_MAX_DIST_CLAMP` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:26` | `EnemyGainSightClass` | campo | `TIME_MAX_DIST_CLAMP_NVGS` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:27` | `EnemyGainSightClass` | campo | `TIME_MIN_DIST_CLAMP` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:28` | `EnemyGainSightClass` | campo | `TIME_MIN_DIST_CLAMP_NVGS` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:30` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_WHITELIGHT_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:31` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_LASER_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:32` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_NVGS_IR_LASER_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:33` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_NVGS_IR_LIGHT_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:35` | `EnemyGainSightClass` | campo | `PARTS_VISIBLE_MIN_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:36` | `EnemyGainSightClass` | campo | `PARTS_VISIBLE_MAX_PARTS` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:37` | `EnemyGainSightClass` | campo | `PARTS_VISIBLE_MIN_PARTS` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:49` | `EnemyGainSightClass` | campo | `ELEVATION_LASTKNOWN_MAX_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:50` | `EnemyGainSightClass` | campo | `ELEVATION_MIN_ANGLE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:62` | `EnemyGainSightClass` | campo | `THIRDPARTY_VISION_MAX_DIST_LASTKNOWN` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:74` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_DIRECT_FRONT_ANGLE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:75` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_DIRECT_FRONT_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:76` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_CLOSE_FRONT_ANGLE` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:77` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_CLOSE_FRONT_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:78` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_CLOSE_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:79` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_CLOSE_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:80` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_VERYCLOSE_DIST` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:81` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_VERYCLOSE_MOD` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:93` | `EnemyGainSightClass` | campo | `UNKNOWN_ENEMY_HAS_ENEMY_COEF` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:95` | `EnemyGainSightClass` | método | `CalcUnknownMod` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:108` | `EnemyGainSightClass` | método | `CalcModifier` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:180` | `EnemyGainSightClass` | método | `PoseModifier` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:198` | `EnemyGainSightClass` | método | `CalcRepeatSeenCoef` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:233` | `EnemyGainSightClass` | método | `CalcVisionSpeedPositional` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:252` | `EnemyGainSightClass` | método | `CalcTimeModifier` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:303` | `EnemyGainSightClass` | método | `EnemyUsingLight` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:334` | `EnemyGainSightClass` | método | `EnemyInRangeOfLight` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:349` | `EnemyGainSightClass` | método | `CalcWeatherMod` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:390` | `EnemyGainSightClass` | método | `BaseWeatherMod` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:399` | `EnemyGainSightClass` | método | `BaseTimeModifier` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:415` | `EnemyGainSightClass` | método | `CalcPartsMod` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:450` | `EnemyGainSightClass` | método | `GetRatioPartsVisible` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:466` | `EnemyGainSightClass` | método | `CalcMoveModifier` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:475` | `EnemyGainSightClass` | método | `IsLastKnownAtSameElev` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:489` | `EnemyGainSightClass` | método | `CalcElevationModifier` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:526` | `EnemyGainSightClass` | método | `CalcThirdPartyMod` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:577` | `EnemyGainSightClass` | método | `CalcAngleMod` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:11` | `EnemyPartDataClass` | propriedade | `RaycastResults` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:12` | `EnemyPartDataClass` | propriedade | `TimeSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:14` | `EnemyPartDataClass` | propriedade | `CanBeSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:15` | `EnemyPartDataClass` | propriedade | `LineOfSight` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:16` | `EnemyPartDataClass` | propriedade | `CanShoot` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:18` | `EnemyPartDataClass` | campo | `_colliderDictionary` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:20` | `EnemyPartDataClass` | construtor | `EnemyPartDataClass` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:40` | `EnemyPartDataClass` | método | `Update` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:42` | `EnemyPartDataClass` | campo | `SUCCESS_PERIOD` | const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:66` | `EnemyPartDataClass` | método | `SetLineOfSight` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:71` | `EnemyPartDataClass` | método | `GetRaycast` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:83` | `EnemyPartDataClass` | campo | `BodyPart` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:84` | `EnemyPartDataClass` | campo | `Colliders` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:85` | `EnemyPartDataClass` | campo | `Transform` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:87` | `EnemyPartDataClass` | método | `GetCollider` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:98` | `EnemyPartDataClass` | campo | `_index` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:99` | `EnemyPartDataClass` | campo | `_indexMax` | private readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:101` | `EnemyPartDataClass` | método | `GetCastPoint` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:110` | `EnemyPartDataClass` | método | `GetColliderMinSize` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:8` | `EnemyPartsClass` | construtor | `EnemyPartsClass` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:14` | `EnemyPartsClass` | propriedade | `CanBeSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:16` | `EnemyPartsClass` | propriedade | `LineOfSight` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:18` | `EnemyPartsClass` | propriedade | `CanShoot` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:20` | `EnemyPartsClass` | propriedade | `Parts` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:22` | `EnemyPartsClass` | propriedade | `PartsArray` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:24` | `EnemyPartsClass` | método | `Update` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:49` | `EnemyPartsClass` | método | `CreatePartDatas` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:8` | `EnemyVisionClass` | campo | `_repeatContactMinSeenTime` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:9` | `EnemyVisionClass` | campo | `_lostContactMinSeenTime` | private const | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:16` | `EnemyVisionClass` | propriedade | `FirstContactOccured` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:17` | `EnemyVisionClass` | propriedade | `ShallReportRepeatContact` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:18` | `EnemyVisionClass` | propriedade | `ShallReportLostVisual` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:19` | `EnemyVisionClass` | propriedade | `IsVisible` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:30` | `EnemyVisionClass` | propriedade | `VisibleStartTime` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:36` | `EnemyVisionClass` | propriedade | `Seen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:37` | `EnemyVisionClass` | propriedade | `TimeFirstSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:38` | `EnemyVisionClass` | propriedade | `TimeLastSeen` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:39` | `EnemyVisionClass` | propriedade | `LastChangeVisionTime` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:40` | `EnemyVisionClass` | propriedade | `LastGainSightResult` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:42` | `EnemyVisionClass` | propriedade | `Angles` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:43` | `EnemyVisionClass` | propriedade | `EnemyParts` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:45` | `EnemyVisionClass` | método | `AIVisionRangeLimit` | public static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:50` | `EnemyVisionClass` | método | `CheckMaxVisionRangeAI` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:73` | `EnemyVisionClass` | método | `GetMaxVisionRange` | private static | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:84` | `EnemyVisionClass` | método | `TickEnemy` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:92` | `EnemyVisionClass` | método | `OnEnemyKnownChanged` | protected override | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:100` | `EnemyVisionClass` | método | `UpdateVisibleState` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:172` | `EnemyVisionClass` | campo | `_visionDistance` | public readonly | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:173` | `EnemyVisionClass` | campo | `_nextReportLostVisualTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:9` | `EnemyVisionDistanceClass` | construtor | `EnemyVisionDistanceClass` |  | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:25` | `EnemyVisionDistanceClass` | método | `IsEnemyAlwaysInVisibleDistance` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:38` | `EnemyVisionDistanceClass` | método | `CalcVisionDistance` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:72` | `EnemyVisionDistanceClass` | método | `CalcMovementMod` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:91` | `EnemyVisionDistanceClass` | método | `CalcAngleMod` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:124` | `EnemyVisionDistanceClass` | método | `CalcGearStealthMod` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:129` | `EnemyVisionDistanceClass` | método | `GetFlare` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:152` | `EnemyVisionDistanceClass` | campo | `_nextCalcTime` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:153` | `EnemyVisionDistanceClass` | campo | `_calcFreq` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:154` | `EnemyVisionDistanceClass` | campo | `_visionDist` | private | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:7` | `RaycastResult` | propriedade | `TimeLastChecked` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:8` | `RaycastResult` | propriedade | `TimeLastSuccess` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:9` | `RaycastResult` | propriedade | `LastRaycastHit` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:10` | `RaycastResult` | propriedade | `LastSuccessBodyPart` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:11` | `RaycastResult` | propriedade | `LastSuccessPoint` | public | |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:13` | `RaycastResult` | método | `Update` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:9` | `EnemyControllerEvents` | propriedade | `OnPeaceChanged` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:10` | `EnemyControllerEvents` | propriedade | `ActiveHumanEnemyEvent` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:11` | `EnemyControllerEvents` | propriedade | `HumanInLineOfSightEvent` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:13` | `EnemyControllerEvents` | campo | `OnEnemyHit` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:15` | `EnemyControllerEvents` | campo | `OnEnemyAdded` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:17` | `EnemyControllerEvents` | campo | `OnEnemyRemoved` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:19` | `EnemyControllerEvents` | campo | `OnEnemyKilled` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:21` | `EnemyControllerEvents` | campo | `OnEnemyHeard` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:23` | `EnemyControllerEvents` | campo | `OnEnemyKnownChanged` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:25` | `EnemyControllerEvents` | campo | `OnEnemyChanged` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:27` | `EnemyControllerEvents` | campo | `OnEnemyHealthChanged` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:29` | `EnemyControllerEvents` | construtor | `EnemyControllerEvents` |  | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:32` | `EnemyControllerEvents` | método | `Init` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:43` | `EnemyControllerEvents` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:51` | `EnemyControllerEvents` | método | `enemyHealthChanged` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:56` | `EnemyControllerEvents` | método | `EnemyChanged` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:61` | `EnemyControllerEvents` | método | `EnemyAdded` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:71` | `EnemyControllerEvents` | método | `EnemyRemoved` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:83` | `EnemyControllerEvents` | método | `enemyKnownChanged` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:88` | `EnemyControllerEvents` | método | `enemyHit` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:93` | `EnemyControllerEvents` | método | `enemyKilled` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:105` | `EnemyControllerEvents` | método | `enemyHeard` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:20` | `EnemyList` | propriedade | `Name` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:22` | `EnemyList` | campo | `OnListEmptyOrGetFirst` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:24` | `EnemyList` | campo | `OnListEmptyOrGetFirstHuman` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:26` | `EnemyList` | método | `Subscribe` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:31` | `EnemyList` | método | `Unsubscribe` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:37` | `EnemyList` | método | `SortBy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:73` | `EnemyList` | método | `AddOrRemoveEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:87` | `EnemyList` | método | `sortByLastUpdated` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:92` | `EnemyList` | método | `First` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:107` | `EnemyList` | método | `AddEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:130` | `EnemyList` | método | `RemoveEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:167` | `EnemyList` | propriedade | `Humans` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:168` | `EnemyList` | propriedade | `Bots` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:12` | `EnemyListController` | propriedade | `Enemies` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:13` | `EnemyListController` | propriedade | `EnemiesArray` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:15` | `EnemyListController` | construtor | `EnemyListController` |  | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:21` | `EnemyListController` | método | `Init` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:34` | `EnemyListController` | método | `RemoveEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:42` | `EnemyListController` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:87` | `EnemyListController` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:110` | `EnemyListController` | método | `GetEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:134` | `EnemyListController` | método | `RemoveEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:139` | `EnemyListController` | método | `RemoveEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:154` | `EnemyListController` | método | `destroyEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:166` | `EnemyListController` | método | `CheckAddEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:171` | `EnemyListController` | método | `enemyAdded` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:176` | `EnemyListController` | método | `enemyAdded` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:181` | `EnemyListController` | método | `IsBotInBotsGroup` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:200` | `EnemyListController` | método | `tryAddEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:257` | `EnemyListController` | método | `getEnemyPlayerComponent` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:279` | `EnemyListController` | método | `getEnemyInfo` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:296` | `EnemyListController` | método | `createEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:310` | `EnemyListController` | método | `IsPlayerAnEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:315` | `EnemyListController` | método | `IsPlayerFriendly` | public | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:361` | `EnemyListController` | método | `removeEnemyInfo` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:390` | `EnemyListController` | método | `compareEnemyLists` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:437` | `EnemyListController` | método | `validateComponents` | private static | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:442` | `EnemyListController` | campo | `_nextCompareListsTime` | private | |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:443` | `EnemyListController` | campo | `COMPARE_ENEMY_LIST_FREQ` | private const | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:10` | `SAINEnemyController` | método | `Init` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:28` | `SAINEnemyController` | propriedade | `KnownEnemies` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:29` | `SAINEnemyController` | propriedade | `EnemiesInLineOfSight` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:30` | `SAINEnemyController` | propriedade | `VisibleEnemies` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:32` | `SAINEnemyController` | propriedade | `Events` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:49` | `SAINEnemyController` | construtor | `SAINEnemyController` |  | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:57` | `SAINEnemyController` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:65` | `SAINEnemyController` | método | `LateUpdate` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:92` | `SAINEnemyController` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:103` | `SAINEnemyController` | método | `GetEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:108` | `SAINEnemyController` | método | `CheckAddEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:113` | `SAINEnemyController` | método | `RemoveEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:118` | `SAINEnemyController` | método | `IsPlayerAnEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:123` | `SAINEnemyController` | método | `IsPlayerFriendly` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:128` | `SAINEnemyController` | método | `IsBotInBotsGroup` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:133` | `SAINEnemyController` | método | `EnemyAdded` | private | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:141` | `SAINEnemyController` | método | `EnemyRemoved` | private | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:160` | `SAINEnemyController` | método | `UpdateEnemies` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:248` | `SAINEnemyController` | propriedade | `LastGoalEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:250` | `SAINEnemyController` | método | `ChooseEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:264` | `SAINEnemyController` | método | `ClearEnemy` | public | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:270` | `SAINEnemyController` | campo | `_preAllocList` | private readonly | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:272` | `SAINEnemyController` | método | `SelectEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:278` | `SAINEnemyController` | campo | `CHANGE_ENEMY_DIST_RATIO_SHOOTER` | const | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:279` | `SAINEnemyController` | campo | `CHANGE_ENEMY_DIST_RATIO_NON_SHOOTER` | const | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:280` | `SAINEnemyController` | campo | `CHANGE_ENEMY_KNOWN_KNOWN_DIST_RATIO` | const | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:281` | `SAINEnemyController` | campo | `CHANGE_ENEMY_KNOWN_SHOT_AT_ME_DIST_RATIO` | const | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:282` | `SAINEnemyController` | campo | `MAX_DISTANCE_NON_ENGAGED_PRIORITIZE_DIST` | const | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:414` | `SAINEnemyController` | método | `SelectVisibleEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:474` | `SAINEnemyController` | método | `setGoalEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:494` | `SAINEnemyController` | método | `checkDiscrepency` | private | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:529` | `SAINEnemyController` | campo | `_goalEnemy` | private | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:531` | `SAINEnemyController` | campo | `_allyIdsToRemove` | private readonly | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:532` | `SAINEnemyController` | campo | `_invalidIdsToRemove` | private readonly | |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:534` | `SAINEnemyController` | campo | `_listController` | private readonly | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:9` | `BotDifficultyClass` | propriedade | `GlobalDifficultyModifiers` | public | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:10` | `BotDifficultyClass` | propriedade | `BotDifficultyModifiers` | public | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:11` | `BotDifficultyClass` | propriedade | `PersonalityDifficultyModifiers` | public | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:12` | `BotDifficultyClass` | propriedade | `LocationDifficultyModifiers` | public | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:14` | `BotDifficultyClass` | propriedade | `AggressionModifier` | public | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:15` | `BotDifficultyClass` | propriedade | `HearingDistanceModifier` | public | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:17` | `BotDifficultyClass` | construtor | `BotDifficultyClass` |  | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:26` | `BotDifficultyClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:32` | `BotDifficultyClass` | método | `UpdateSettings` | public | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:44` | `BotDifficultyClass` | método | `createCustomMods` | private | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:65` | `BotDifficultyClass` | método | `applyGlobal` | private | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:79` | `BotDifficultyClass` | método | `applyBot` | private | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:93` | `BotDifficultyClass` | método | `applyLocation` | private | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:111` | `BotDifficultyClass` | método | `applyPersonality` | private | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:125` | `BotDifficultyClass` | método | `apply` | private | |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:134` | `BotDifficultyClass` | método | `dismiss` | private | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:10` | `BotProfile` | construtor | `BotProfile` |  | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:30` | `BotProfile` | propriedade | `DifficultyModifier` | public | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:31` | `BotProfile` | propriedade | `DifficultyModifierSqrt` | public | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:37` | `BotProfile` | campo | `Name` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:38` | `BotProfile` | campo | `NickName` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:39` | `BotProfile` | campo | `IsBoss` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:40` | `BotProfile` | campo | `IsFollower` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:41` | `BotProfile` | campo | `IsScav` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:42` | `BotProfile` | campo | `IsPMC` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:43` | `BotProfile` | campo | `IsPlayerScav` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:44` | `BotProfile` | campo | `BotDifficulty` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:45` | `BotProfile` | campo | `WildSpawnType` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:46` | `BotProfile` | campo | `Side` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:47` | `BotProfile` | campo | `PlayerLevel` | public readonly | |
| `SAIN/Classes/Bot/Info/BotProfile.cs:49` | `BotProfile` | método | `SetDiffModifier` | private | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:11` | `BotSquadContainer` | campo | `HUMAN_FRIEND_CLOSE_DISTANCE` | public | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:12` | `BotSquadContainer` | campo | `HUMAN_FRIEND_CLOSE_DISTANCE_INTERVAL` | public | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:13` | `BotSquadContainer` | campo | `CHECK_VISIBLE_MEMBERS_INTERVAL` | public | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:14` | `BotSquadContainer` | campo | `CHECK_VISIBLE_MEMBERS_DISTANCE` | public | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:16` | `BotSquadContainer` | construtor | `BotSquadContainer` |  | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:23` | `BotSquadContainer` | método | `RemoveFromSquad` | public | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:29` | `BotSquadContainer` | método | `getSquad` | private | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:34` | `BotSquadContainer` | propriedade | `SquadInfo` | public | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:36` | `BotSquadContainer` | propriedade | `DistanceToSquadLeader` | public | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:38` | `BotSquadContainer` | campo | `VisibleMembers` | public readonly | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:40` | `BotSquadContainer` | campo | `_updateMemberTime` | private | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:75` | `BotSquadContainer` | campo | `_humanFriendclose` | private | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:77` | `BotSquadContainer` | campo | `_nextCheckhumantime` | private | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:79` | `BotSquadContainer` | método | `humanFriendClose` | private | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:96` | `BotSquadContainer` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:112` | `BotSquadContainer` | método | `checkVisibleMembers` | private | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:16` | `BotWeaponInfoClass` | propriedade | `FinalModifier` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:17` | `BotWeaponInfoClass` | propriedade | `EWeaponClass` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:18` | `BotWeaponInfoClass` | propriedade | `ECaliber` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:19` | `BotWeaponInfoClass` | propriedade | `SwapToSemiDist` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:20` | `BotWeaponInfoClass` | propriedade | `SwapToAutoDist` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:22` | `BotWeaponInfoClass` | propriedade | `Recoil` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:23` | `BotWeaponInfoClass` | propriedade | `Firerate` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:24` | `BotWeaponInfoClass` | propriedade | `Firemode` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:26` | `BotWeaponInfoClass` | construtor | `BotWeaponInfoClass` |  | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:34` | `BotWeaponInfoClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:40` | `BotWeaponInfoClass` | método | `UpdatePresetSettings` | protected override | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:45` | `BotWeaponInfoClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:52` | `BotWeaponInfoClass` | método | `checkCalcWeaponInfo` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:75` | `BotWeaponInfoClass` | método | `calculateCurrentWeapon` | private | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:84` | `BotWeaponInfoClass` | método | `getAmmoShootability` | private static | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:93` | `BotWeaponInfoClass` | método | `getWeaponShootability` | private static | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:102` | `BotWeaponInfoClass` | método | `getWeaponSwapToSemiDist` | private static | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:111` | `BotWeaponInfoClass` | método | `getWeaponSwapToFullAutoDist` | private static | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:116` | `BotWeaponInfoClass` | método | `calculateShootModifier` | private | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:142` | `BotWeaponInfoClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:164` | `BotWeaponInfoClass` | método | `IsFireModeSet` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:169` | `BotWeaponInfoClass` | método | `HasFireMode` | public | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:197` | `BotWeaponInfoClass` | campo | `_lastCheckedWeapon` | private | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:198` | `BotWeaponInfoClass` | campo | `_nextRecalcTime` | private | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:199` | `BotWeaponInfoClass` | campo | `_recalcFreq` | private const | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:200` | `BotWeaponInfoClass` | campo | `_nextCheckWeapTime` | private | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:201` | `BotWeaponInfoClass` | campo | `_checkWeapFreq` | private const | |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:202` | `BotWeaponInfoClass` | campo | `_forceNewCheck` | private | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:14` | `SAINBotInfoClass` | construtor | `SAINBotInfoClass` |  | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:25` | `SAINBotInfoClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:33` | `SAINBotInfoClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:39` | `SAINBotInfoClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:58` | `SAINBotInfoClass` | propriedade | `Difficulty` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:59` | `SAINBotInfoClass` | propriedade | `Profile` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:60` | `SAINBotInfoClass` | propriedade | `WeaponInfo` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:61` | `SAINBotInfoClass` | propriedade | `Personality` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:67` | `SAINBotInfoClass` | propriedade | `PersonalitySettingsClass` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:68` | `SAINBotInfoClass` | propriedade | `TimeBeforeSearch` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:69` | `SAINBotInfoClass` | propriedade | `HoldGroundDelay` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:70` | `SAINBotInfoClass` | propriedade | `PercentageBeforeExtract` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:71` | `SAINBotInfoClass` | propriedade | `ForceExtract` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:72` | `SAINBotInfoClass` | propriedade | `ForgetEnemyTime` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:78` | `SAINBotInfoClass` | método | `SetPersonality` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:87` | `SAINBotInfoClass` | método | `ConfigureBot` | private | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:98` | `SAINBotInfoClass` | método | `UpdatePresetSettings` | protected override | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:104` | `SAINBotInfoClass` | método | `CalcHoldGroundDelay` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:114` | `SAINBotInfoClass` | método | `CalcTimeBeforeSearch` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:151` | `SAINBotInfoClass` | método | `UpdateExtractTime` | private | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:186` | `SAINBotInfoClass` | método | `GetPersonality` | public | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:191` | `SAINBotInfoClass` | método | `SetConfigValues` | private | |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:208` | `SAINBotInfoClass` | campo | `_fileSettings` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:11` | `AimHitEffectClass` | campo | `_affectVector` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:12` | `AimHitEffectClass` | campo | `_affectAmount` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:13` | `AimHitEffectClass` | campo | `_finishDelay` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:14` | `AimHitEffectClass` | campo | `_affectActive` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:15` | `AimHitEffectClass` | campo | `_timeFinished` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:62` | `AimHitEffectClass` | construtor | `AimHitEffectClass` |  | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:65` | `AimHitEffectClass` | método | `ApplyEffect` | public | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:78` | `AimHitEffectClass` | método | `calcDamageMod` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:89` | `AimHitEffectClass` | método | `getHitReactionDir` | private | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:103` | `AimHitEffectClass` | método | `GetHit` | public | |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:128` | `AimHitEffectClass` | método | `decayAffect` | public | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:9` | `BodyPartHitEffectClass` | propriedade | `LeftArmInjury` | public | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:10` | `BodyPartHitEffectClass` | propriedade | `RightArmInjury` | public | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:11` | `BodyPartHitEffectClass` | propriedade | `HitReaction` | public | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:13` | `BodyPartHitEffectClass` | construtor | `BodyPartHitEffectClass` |  | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:16` | `BodyPartHitEffectClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:24` | `BodyPartHitEffectClass` | método | `checkArmInjuries` | private | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:31` | `BodyPartHitEffectClass` | método | `GetHit` | public | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:55` | `BodyPartHitEffectClass` | método | `GetHitInLegs` | private | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:60` | `BodyPartHitEffectClass` | método | `GetHitInArms` | private | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:66` | `BodyPartHitEffectClass` | método | `GetHitInCenter` | private | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:71` | `BodyPartHitEffectClass` | método | `GetHitInHead` | private | |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:76` | `BodyPartHitEffectClass` | campo | `_updateHealthTime` | private | |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:7` | `BodyPartStatus` | construtor | `BodyPartStatus` |  | |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:18` | `BodyPartStatus` | campo | `_bodyPart` | private readonly | |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:19` | `BodyPartStatus` | campo | `_hitReaction` | private readonly | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:8` | `BotHitByEnemyClass` | propriedade | `EnemyWhoLastShotMe` | public | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:10` | `BotHitByEnemyClass` | construtor | `BotHitByEnemyClass` |  | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:16` | `BotHitByEnemyClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:22` | `BotHitByEnemyClass` | método | `GetHit` | public | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:38` | `BotHitByEnemyClass` | método | `clearEnemy` | private | |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:46` | `BotHitByEnemyClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:9` | `BotSurgery` | construtor | `BotSurgery` |  | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:28` | `BotSurgery` | método | `StartSurgery` | public | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:30` | `BotSurgery` | propriedade | `SurgeryStartTime` | public | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:32` | `BotSurgery` | campo | `_surgeryStarted` | private | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:34` | `BotSurgery` | propriedade | `AreaClearForSurgery` | public | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:36` | `BotSurgery` | método | `CheckAreaClearForSurgery` | public | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:41` | `BotSurgery` | método | `CheckCanStartUsingKit` | public | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:46` | `BotSurgery` | método | `CheckEnemies` | private | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:51` | `BotSurgery` | campo | `minPathDist` | const | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:52` | `BotSurgery` | campo | `minTimeSinceLastKnown` | const | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:53` | `BotSurgery` | campo | `minTimeSinceSeen` | const | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:84` | `BotSurgery` | método | `checkEnemies` | private | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:99` | `BotSurgery` | método | `checkThisEnemy` | private | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:119` | `BotSurgery` | campo | `_allClear` | private | |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:120` | `BotSurgery` | campo | `_nextCheckEnemiesTime` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:12` | `SAINBotHitReaction` | propriedade | `HitReaction` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:18` | `SAINBotHitReaction` | propriedade | `BodyHitEffect` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:20` | `SAINBotHitReaction` | propriedade | `AimHitEffect` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:22` | `SAINBotHitReaction` | construtor | `SAINBotHitReaction` |  | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:37` | `SAINBotHitReaction` | método | `addPart` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:42` | `SAINBotHitReaction` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:48` | `SAINBotHitReaction` | propriedade | `LeftArmInjury` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:49` | `SAINBotHitReaction` | propriedade | `RightArmInjury` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:56` | `SAINBotHitReaction` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:64` | `SAINBotHitReaction` | método | `GetHit` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:70` | `SAINBotHitReaction` | campo | `StunDamageThreshold` | private const | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:71` | `SAINBotHitReaction` | campo | `BaseStunTime` | private const | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:73` | `SAINBotHitReaction` | campo | `TimeStunHappened` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:74` | `SAINBotHitReaction` | campo | `StunTime` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:97` | `SAINBotHitReaction` | campo | `_isStunned` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:99` | `SAINBotHitReaction` | método | `IsStunnedFromDamage` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:104` | `SAINBotHitReaction` | campo | `BodyParts` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:15` | `SAINBotMedicalClass` | construtor | `SAINBotMedicalClass` |  | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:24` | `SAINBotMedicalClass` | propriedade | `Surgery` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:25` | `SAINBotMedicalClass` | propriedade | `HitReaction` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:26` | `SAINBotMedicalClass` | propriedade | `HitByEnemy` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:28` | `SAINBotMedicalClass` | campo | `allSlots` | private static readonly | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:36` | `SAINBotMedicalClass` | método | `FindHealingItems` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:48` | `SAINBotMedicalClass` | método | `TryUseMedItem` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:77` | `SAINBotMedicalClass` | método | `SelectItemToUse` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:100` | `SAINBotMedicalClass` | método | `FindPainKiller` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:111` | `SAINBotMedicalClass` | método | `OnHealthEffectStarted` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:130` | `SAINBotMedicalClass` | campo | `_fullRefreshFreq` | private const | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:131` | `SAINBotMedicalClass` | campo | `_nextFullRefreshTime` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:133` | `SAINBotMedicalClass` | método | `UpdateAvailableMeds` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:177` | `SAINBotMedicalClass` | propriedade | `Meds` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:179` | `SAINBotMedicalClass` | campo | `_availableHealingItems` | private readonly | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:181` | `SAINBotMedicalClass` | método | `TryCancelHeal` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:192` | `SAINBotMedicalClass` | campo | `_nextCancelTime` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:193` | `SAINBotMedicalClass` | campo | `_cancelFreq` | private | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:195` | `SAINBotMedicalClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:206` | `SAINBotMedicalClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:214` | `SAINBotMedicalClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:232` | `SAINBotMedicalClass` | método | `GetHit` | public | |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:240` | `SAINBotMedicalClass` | propriedade | `TimeLastShot` | public | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:10` | `HealthTracker` | campo | `HealthStatusChanged` | public | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:31` | `HealthTracker` | propriedade | `HealthStatus` | public | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:32` | `HealthTracker` | propriedade | `OnPainKillers` | public | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:34` | `HealthTracker` | construtor | `HealthTracker` |  | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:37` | `HealthTracker` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:55` | `HealthTracker` | campo | `_nextHealthUpdateTime` | private | |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:19` | `LocationTracker` | propriedade | `IsIndoors` | public | |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:21` | `LocationTracker` | construtor | `LocationTracker` |  | |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:24` | `LocationTracker` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:34` | `LocationTracker` | campo | `_checkIndoorsTime` | private | |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:8` | `SAINExtract` | propriedade | `ExfilPosition` | public | |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:9` | `SAINExtract` | propriedade | `ExfilPoint` | public | |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:10` | `SAINExtract` | propriedade | `ExtractReason` | public | |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:11` | `SAINExtract` | propriedade | `ExtractStatus` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:10` | `SAINMemoryClass` | propriedade | `LastUnderFireSource` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:11` | `SAINMemoryClass` | propriedade | `LastUnderFireEnemy` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:12` | `SAINMemoryClass` | propriedade | `UnderFireFromPosition` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:14` | `SAINMemoryClass` | propriedade | `Extract` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:15` | `SAINMemoryClass` | propriedade | `Health` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:16` | `SAINMemoryClass` | propriedade | `Location` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:18` | `SAINMemoryClass` | construtor | `SAINMemoryClass` |  | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:26` | `SAINMemoryClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:32` | `SAINMemoryClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:40` | `SAINMemoryClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:46` | `SAINMemoryClass` | método | `SetUnderFire` | public | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:59` | `SAINMemoryClass` | método | `clearEnemy` | private | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:68` | `SAINMemoryClass` | método | `checkResetUnderFire` | private | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:77` | `SAINMemoryClass` | método | `resetUnderFire` | private | |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:86` | `SAINMemoryClass` | campo | `_nextCheckDeadTime` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:13` | `BlindFireController` | construtor | `BlindFireController` |  | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:16` | `BlindFireController` | método | `CheckAllowBlindFire` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:58` | `BlindFireController` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:130` | `BlindFireController` | método | `TryShoot` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:138` | `BlindFireController` | campo | `_nextUpdateAimTargetTime` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:139` | `BlindFireController` | campo | `_nextBlindFireCheck` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:140` | `BlindFireController` | campo | `_blindFire` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:142` | `BlindFireController` | campo | `_manualShooting` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:144` | `BlindFireController` | método | `ResetBlindFire` | public | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:159` | `BlindFireController` | campo | `BlindFireTargetPos` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:171` | `BlindFireController` | campo | `_changeBlindFireTime` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:173` | `BlindFireController` | método | `checkBlindFire` | private | |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs:200` | `BlindFireController` | método | `SetBlindFire` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:9` | `BotPathCorner` | método | `GetPercentageOfCornerComplete` | public readonly | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:15` | `BotPathCorner` | campo | `Status` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:16` | `BotPathCorner` | campo | `Type` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:17` | `BotPathCorner` | campo | `Index` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:18` | `BotPathCorner` | campo | `Position` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:19` | `BotPathCorner` | campo | `DirectionFromPrevious` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:20` | `BotPathCorner` | campo | `DirectionToNext` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:21` | `BotPathCorner` | campo | `TimeStarted` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:22` | `BotPathCorner` | campo | `TimeComplete` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:27` | `CornerMoveData` | campo | `CornerDirectionFromBot` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:28` | `CornerMoveData` | campo | `CornerDirectionFromBotNormal` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:29` | `CornerMoveData` | campo | `Dot` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:30` | `CornerMoveData` | campo | `SqrMagnitude` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:31` | `CornerMoveData` | campo | `PercentageComplete` | public | |
| `SAIN/Classes/Bot/Mover/BotPathCorner.cs:32` | `CornerMoveData` | campo | `Magnitude` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:14` | `IBotPathFinder` | propriedade | `ActivePath` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:15` | `IBotPathFinder` | propriedade | `Moving` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:16` | `IBotPathFinder` | propriedade | `Running` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:17` | `IBotPathFinder` | propriedade | `Crawling` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:19` | `IBotPathFinder` | campo | `OnPathComplete` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:21` | `IBotPathFinder` | método | `PathComplete` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:26` | `IBotPathFinder` | campo | `OnPathCornerSet` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:28` | `IBotPathFinder` | método | `PathCornerSet` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:33` | `IBotPathFinder` | campo | `OnPathCornerComplete` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:35` | `IBotPathFinder` | método | `PathCornerComplete` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:37` | `IBotPathFinder` | método | `PathSteeringTicked` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:42` | `BotPathDataManual` | propriedade | `PathFinder` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:44` | `BotPathDataManual` | método | `TickPath` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:131` | `BotPathDataManual` | método | `CheckCornerComplete` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:149` | `BotPathDataManual` | método | `CanProceedWithPath` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:164` | `BotPathDataManual` | método | `UpdateSprint` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:169` | `BotPathDataManual` | método | `RequestStartSprint` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:176` | `BotPathDataManual` | método | `RequestEndSprint` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:182` | `BotPathDataManual` | propriedade | `SprintReason` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:184` | `BotPathDataManual` | propriedade | `Crawling` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:186` | `BotPathDataManual` | método | `RequestStartCrawl` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:191` | `BotPathDataManual` | método | `RequestEndCrawl` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:213` | `BotPathDataManual` | propriedade | `CurrentIndex` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:214` | `BotPathDataManual` | propriedade | `CurrentCornerMoveData` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:216` | `BotPathDataManual` | propriedade | `Status` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:217` | `BotPathDataManual` | propriedade | `DestinationReachDistance` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:218` | `BotPathDataManual` | propriedade | `Destination` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:219` | `BotPathDataManual` | propriedade | `NavMeshPath` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:221` | `BotPathDataManual` | propriedade | `PathCorners` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:222` | `BotPathDataManual` | propriedade | `PathPoints` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:224` | `BotPathDataManual` | propriedade | `CurrentSprintStatus` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:225` | `BotPathDataManual` | propriedade | `SprintUrgency` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:226` | `BotPathDataManual` | propriedade | `WantToSprint` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:228` | `BotPathDataManual` | propriedade | `PathRecalcRequested` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:230` | `BotPathDataManual` | propriedade | `TimeStarted` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:232` | `BotPathDataManual` | propriedade | `PathLength` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:234` | `BotPathDataManual` | propriedade | `StartPosition` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:236` | `BotPathDataManual` | propriedade | `PausedRequested` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:237` | `BotPathDataManual` | propriedade | `CancelRequested` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:254` | `BotPathDataManual` | propriedade | `PathStatus` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:256` | `BotPathDataManual` | propriedade | `Id` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:261` | `BotPathDataManual` | método | `Initialize` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:282` | `BotPathDataManual` | campo | `_lastCheckStuckTime` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:283` | `BotPathDataManual` | campo | `_timeNotMoving` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:284` | `BotPathDataManual` | campo | `_lastCheckedMoveData` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:285` | `BotPathDataManual` | campo | `_unpauseTime` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:286` | `BotPathDataManual` | campo | `_pauseStartTime` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:287` | `BotPathDataManual` | campo | `_cancelTime` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:288` | `BotPathDataManual` | campo | `_moveID` | private static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:290` | `BotPathDataManual` | campo | `Bot` | protected readonly | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:292` | `BotPathDataManual` | método | `CreatePath` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:310` | `BotPathDataManual` | método | `TryUpdatePath` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:314` | `BotPathDataManual` | campo | `MIN_DIST_CHANGE_DESTINATION` | const | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:324` | `BotPathDataManual` | método | `RecalcPath` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:329` | `BotPathDataManual` | método | `GetCurrentCorner` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:334` | `BotPathDataManual` | método | `GetLastCorner` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:339` | `BotPathDataManual` | método | `Pause` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:355` | `BotPathDataManual` | método | `UnPause` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:368` | `BotPathDataManual` | método | `Cancel` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:378` | `BotPathDataManual` | método | `Start` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:387` | `BotPathDataManual` | método | `Stop` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:395` | `BotPathDataManual` | método | `ClearCachedData` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:422` | `BotPathDataManual` | método | `Dispose` | public | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:427` | `BotPathDataManual` | método | `InteractWithDoor` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:464` | `BotPathDataManual` | método | `CheckPaused` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:483` | `BotPathDataManual` | método | `CheckStuck` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:550` | `BotPathDataManual` | método | `CheckObjectInWay` | private static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:577` | `BotPathDataManual` | método | `BotPosition` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:584` | `BotPathDataManual` | método | `CornerReachDist` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:591` | `BotPathDataManual` | método | `StartCorner` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:601` | `BotPathDataManual` | método | `CompleteCorner` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:610` | `BotPathDataManual` | método | `SetSprint` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:615` | `BotPathDataManual` | método | `CalculateMoveData` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:635` | `BotPathDataManual` | campo | `START_SPRINT_CORNER_MIN_DIST` | private const | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:640` | `BotPathDataManual` | campo | `SPRINT_CORNER_DIR_ANGLE_MAX` | private const | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:642` | `BotPathDataManual` | método | `GetSprintStatus` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:691` | `BotPathDataManual` | método | `CheckSprintSteering` | private | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:719` | `BotPathDataManual` | método | `SetDestinationReachDistance` | internal | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:726` | `Util` | método | `PrepareBot` | public static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:743` | `Util` | método | `FindCornerType` | public static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:759` | `Util` | método | `StopVanillaMover` | public static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:775` | `Util` | método | `DrawMoverDebug` | public static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:783` | `Util` | método | `FindStartSprintStamina` | private static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:794` | `Util` | método | `FindEndSprintStamina` | private static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:805` | `Util` | método | `ShallPauseSprintStamina` | public static | |
| `SAIN/Classes/Bot/Mover/BotPathData.cs:810` | `Util` | método | `ShallStartSprintStamina` | public static | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:20` | `DogFight` | propriedade | `Status` | public | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:22` | `DogFight` | construtor | `DogFight` |  | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:25` | `DogFight` | método | `ResetDogFightStatus` | public | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:33` | `DogFight` | método | `DogFightMove` | public | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:119` | `DogFight` | método | `BackUpFromEnemy` | public | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:142` | `DogFight` | campo | `_updateDogFightTimer` | private | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:144` | `DogFight` | método | `findBackupTarget` | private | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:162` | `DogFight` | método | `canMoveToEnemy` | private | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:167` | `DogFight` | campo | `_enemyTimeSinceSeenThreshold` | private | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:169` | `DogFight` | método | `findStrafePoint` | private | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:180` | `DogFight` | campo | `MaxIterations` | const | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:203` | `DogFight` | método | `findStrafePoint2` | private | |
| `SAIN/Classes/Bot/Mover/DogFight.cs:237` | `DogFight` | campo | `dogFightPath` | private readonly | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:10` | `IBotPathData` | propriedade | `Moving` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:11` | `IBotPathData` | propriedade | `Running` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:13` | `IBotPathData` | propriedade | `PathFinder` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:18` | `IBotPathData` | propriedade | `CurrentSprintStatus` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:23` | `IBotPathData` | propriedade | `SprintUrgency` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:29` | `IBotPathData` | método | `UpdateSprint` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:34` | `IBotPathData` | propriedade | `WantToSprint` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:36` | `IBotPathData` | método | `RequestStartSprint` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:37` | `IBotPathData` | método | `RequestEndSprint` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:39` | `IBotPathData` | propriedade | `SprintReason` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:41` | `IBotPathData` | propriedade | `Crawling` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:42` | `IBotPathData` | método | `RequestStartCrawl` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:43` | `IBotPathData` | método | `RequestEndCrawl` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:45` | `IBotPathData` | propriedade | `CurrentIndex` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:46` | `IBotPathData` | propriedade | `CurrentCornerMoveData` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:47` | `IBotPathData` | propriedade | `Status` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:48` | `IBotPathData` | propriedade | `StartPosition` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:49` | `IBotPathData` | propriedade | `Destination` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:50` | `IBotPathData` | propriedade | `PathCorners` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:51` | `IBotPathData` | propriedade | `PathPoints` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:52` | `IBotPathData` | propriedade | `TimeStarted` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:53` | `IBotPathData` | propriedade | `PathLength` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:54` | `IBotPathData` | propriedade | `OnLastCorner` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:55` | `IBotPathData` | propriedade | `CurrentCornerDistanceSqr` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:56` | `IBotPathData` | propriedade | `DestinationReachDistance` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:58` | `IBotPathData` | propriedade | `PathStatus` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:59` | `IBotPathData` | propriedade | `NavMeshPath` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:61` | `IBotPathData` | método | `Start` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:62` | `IBotPathData` | método | `Pause` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:63` | `IBotPathData` | método | `UnPause` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:64` | `IBotPathData` | método | `Cancel` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:65` | `IBotPathData` | método | `RecalcPath` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:67` | `IBotPathData` | método | `GetCurrentCorner` | public | |
| `SAIN/Classes/Bot/Mover/IBotPathData.cs:68` | `IBotPathData` | método | `GetLastCorner` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:13` | `LeanClass` | campo | `LEAN_UPDATE_FOUND_FREQ` | private const | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:14` | `LeanClass` | campo | `LEAN_UPDATE_NOT_FOUND_FREQ` | private const | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:15` | `LeanClass` | campo | `LEAN_RAYCAST_OFFSET_DIST` | private const | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:16` | `LeanClass` | campo | `LEAN_MAX_RAYCAST_DIST` | private const | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:17` | `LeanClass` | campo | `RESET_LEAN_AFTER_TIME` | private const | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:18` | `LeanClass` | campo | `MAX_CORNER_DISTANCE_LEAN` | private const | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:19` | `LeanClass` | campo | `MAX_CORNER_DISTANCE_LEAN_SQR` | private const | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:21` | `LeanClass` | propriedade | `LeanDirection` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:22` | `LeanClass` | propriedade | `LastLeanDirection` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:23` | `LeanClass` | propriedade | `CanLeanByState` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:24` | `LeanClass` | propriedade | `IsRaycastLeaning` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:25` | `LeanClass` | propriedade | `LeanAngleValue` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:27` | `LeanClass` | construtor | `LeanClass` |  | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:33` | `LeanClass` | campo | `DontLean` | private static readonly | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:35` | `LeanClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:42` | `LeanClass` | método | `SetTilt` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:64` | `LeanClass` | método | `FastLean` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:78` | `LeanClass` | método | `UpdateLeanSetting` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:101` | `LeanClass` | método | `CheckCanLeanByState` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:143` | `LeanClass` | método | `FindLean` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:174` | `LeanClass` | método | `FindLeanFromBlindCornerAngle` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:204` | `LeanClass` | campo | `_stopHoldLeanTime` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:211` | `LeanClass` | método | `HoldLean` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:219` | `LeanClass` | método | `ResetHoldLean` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:224` | `LeanClass` | campo | `_leanTimer` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:226` | `LeanClass` | método | `ResetLean` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:231` | `LeanClass` | método | `FindLeanDirectionRayCast` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:280` | `LeanClass` | método | `GetSettingFromResults` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:305` | `LeanClass` | método | `CheckOffSetRay` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:337` | `LeanClass` | método | `LineOfSight` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:344` | `LeanClass` | método | `FindOffset` | private | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:357` | `LeanClass` | propriedade | `DirectLineOfSight` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:359` | `LeanClass` | propriedade | `LeftLos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:360` | `LeanClass` | propriedade | `LeftLosPos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:362` | `LeanClass` | propriedade | `LeftHalfLos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:363` | `LeanClass` | propriedade | `LeftHalfLosPos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:365` | `LeanClass` | propriedade | `RightLos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:366` | `LeanClass` | propriedade | `RightLosPos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:368` | `LeanClass` | propriedade | `RightHalfLos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:369` | `LeanClass` | propriedade | `RightHalfLosPos` | public | |
| `SAIN/Classes/Bot/Mover/LeanClass.cs:371` | `LeanClass` | campo | `_timeLastLeaned` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:13` | `PoseClass` | construtor | `PoseClass` |  | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:16` | `PoseClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:36` | `PoseClass` | método | `SetPlayerPoseLevel` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:43` | `PoseClass` | campo | `poseChangeSpeedCoef` | const | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:51` | `PoseClass` | método | `SetTargetSpeed` | public | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:56` | `PoseClass` | método | `SetPlayerSpeed` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:58` | `PoseClass` | campo | `SPEED_CHANGE_SPEED_COEF` | const | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:67` | `PoseClass` | método | `SetPoseToCover` | public | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:81` | `PoseClass` | método | `SetTargetPose` | public | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:87` | `PoseClass` | método | `canChangePose` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:92` | `PoseClass` | campo | `_stopSprintAndPoseChangeTime` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:94` | `PoseClass` | método | `SetTargetPose` | public | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:104` | `PoseClass` | propriedade | `ObjectTargetPoseCover` | public | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:106` | `PoseClass` | método | `FindObjectsInFront` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:123` | `PoseClass` | propriedade | `UpdateFindObjectTimer` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:124` | `PoseClass` | propriedade | `UpdateFindObjectInCoverTimer` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:126` | `PoseClass` | método | `FindCrouchFromCover` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:145` | `PoseClass` | método | `FindCrouchHeightRaycast` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:147` | `PoseClass` | campo | `StartHeight` | const | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:148` | `PoseClass` | campo | `max` | const | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:149` | `PoseClass` | campo | `heightStep` | const | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:173` | `PoseClass` | método | `FindCrouchHeightColliderSphereCast` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:192` | `PoseClass` | método | `FindCrouchHeight` | private | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:194` | `PoseClass` | campo | `min` | const | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:198` | `PoseClass` | propriedade | `PoseValue` | public | |
| `SAIN/Classes/Bot/Mover/PoseClass.cs:199` | `PoseClass` | propriedade | `SpeedValue` | public | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:12` | `ProneClass` | propriedade | `_nextChangeProneTime` | private | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:13` | `ProneClass` | propriedade | `_canshoot` | private | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:14` | `ProneClass` | propriedade | `_nextCheckShootTime` | private | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:16` | `ProneClass` | construtor | `ProneClass` |  | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:19` | `ProneClass` | método | `SetProne` | public | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:24` | `ProneClass` | método | `ShallProne` | public | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:49` | `ProneClass` | método | `ShallProneHide` | public | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:98` | `ProneClass` | método | `CheckShootProne` | private | |
| `SAIN/Classes/Bot/Mover/ProneClass.cs:110` | `ProneClass` | método | `CanShootFromProne` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:33` | `SAINMoverClass` | campo | `OnPathComplete` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:35` | `SAINMoverClass` | campo | `OnPathCornerSet` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:37` | `SAINMoverClass` | campo | `OnPathCornerComplete` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:39` | `SAINMoverClass` | construtor | `SAINMoverClass` |  | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:52` | `SAINMoverClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:77` | `SAINMoverClass` | método | `CheckTickPath` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:99` | `SAINMoverClass` | propriedade | `DogFight` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:101` | `SAINMoverClass` | método | `PathComplete` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:138` | `SAINMoverClass` | campo | `_activePath` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:139` | `SAINMoverClass` | campo | `_preparedPath1` | private readonly | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:140` | `SAINMoverClass` | campo | `_preparedPath2` | private readonly | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:142` | `SAINMoverClass` | método | `RunToPoint` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:185` | `SAINMoverClass` | método | `RunToPointByWay` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:245` | `SAINMoverClass` | campo | `BASE_DESTINATION_REACH_DIST` | private const | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:247` | `SAINMoverClass` | método | `WalkToPoint` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:283` | `SAINMoverClass` | método | `WalkToPointByWay` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:336` | `SAINMoverClass` | método | `TryUpdatePath` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:341` | `SAINMoverClass` | método | `TriggerNewMove` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:361` | `SAINMoverClass` | método | `TriggerRecalcPath` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:376` | `SAINMoverClass` | método | `WantsPatrolStance` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:384` | `SAINMoverClass` | método | `CanSetPatrol` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:412` | `SAINMoverClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:420` | `SAINMoverClass` | campo | `_disposing` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:422` | `SAINMoverClass` | propriedade | `BlindFire` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:423` | `SAINMoverClass` | propriedade | `Lean` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:424` | `SAINMoverClass` | propriedade | `Pose` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:425` | `SAINMoverClass` | propriedade | `Prone` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:427` | `SAINMoverClass` | método | `CrawlToPoint` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:432` | `SAINMoverClass` | método | `CanGoToPoint` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:456` | `SAINMoverClass` | método | `GoToCoverPoint` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:474` | `SAINMoverClass` | método | `CanGoToCoverPoint` | private static | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:493` | `SAINMoverClass` | método | `TryRecalcCoverPointPath` | private static | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:509` | `SAINMoverClass` | método | `SetTargetPose` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:514` | `SAINMoverClass` | método | `SetTargetMoveSpeed` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:519` | `SAINMoverClass` | método | `Stop` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:525` | `SAINMoverClass` | método | `PauseMovement` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:530` | `SAINMoverClass` | método | `RecalcPath` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:538` | `SAINMoverClass` | método | `TryJump` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:550` | `SAINMoverClass` | método | `TryVault` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:560` | `SAINMoverClass` | propriedade | `TimeLastJumped` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:561` | `SAINMoverClass` | propriedade | `TimeLastVaulted` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:563` | `SAINMoverClass` | método | `UpdateStance` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:594` | `SAINMoverClass` | método | `CheckSetBotToNavMesh` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:629` | `SAINMoverClass` | método | `PathCornerSet` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:634` | `SAINMoverClass` | método | `PathCornerComplete` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:639` | `SAINMoverClass` | método | `PathSteeringTicked` | public | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:645` | `SAINMoverClass` | campo | `_ungroundedTime` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:646` | `SAINMoverClass` | campo | `_movingTime` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:648` | `SAINMoverClass` | campo | `_timeAfterJumpVaultReset` | private readonly | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:654` | `SAINMoverClass` | campo | `_nextJumpTime` | private | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:656` | `SAINMoverClass` | campo | `CHANGE_STANCE_INTERVAL` | private const | |
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs:657` | `SAINMoverClass` | campo | `_nextChangeStanceTime` | private | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:12` | `SAINVaultClass` | construtor | `SAINVaultClass` |  | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:18` | `SAINVaultClass` | campo | `GlobalVaultPoints` | public static readonly | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:20` | `SAINVaultClass` | método | `DebugCheckObstacles` | public static | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:25` | `SAINVaultClass` | método | `DebugVaultPointCount` | public static | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:34` | `SAINVaultClass` | campo | `DebugTimer` | private static | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:36` | `SAINVaultClass` | campo | `CurrentVaultPoint` | public | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:37` | `SAINVaultClass` | campo | `VaultPointHistory` | public | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:39` | `SAINVaultClass` | método | `FindVaultPoint` | public | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:50` | `SAINVaultClass` | método | `FindVaultPoint` | public static | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:96` | `SAINVaultClass` | método | `SpherecastCheck` | public static | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:125` | `SAINVaultClass` | método | `CheckObstacleForVault` | public static | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:148` | `SAINVaultClass` | método | `TryVaulting` | public | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:173` | `SAINVaultClass` | método | `CanVault` | public | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:212` | `SAINVaultPoint` | campo | `PointCount` | private static | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:214` | `SAINVaultPoint` | construtor | `SAINVaultPoint` |  | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:222` | `SAINVaultPoint` | campo | `Position` | public readonly | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:223` | `SAINVaultPoint` | campo | `TimeCreated` | public readonly | |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs:224` | `SAINVaultPoint` | campo | `ID` | public readonly | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:7` | `SmoothDampenedFloat` | propriedade | `LastSmoothedValue` | public | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:8` | `SmoothDampenedFloat` | propriedade | `TargetValue` | public | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:10` | `SmoothDampenedFloat` | método | `Get` | public | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:22` | `SmoothDampenedFloat` | método | `Set` | public | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:27` | `SmoothDampenedFloat` | campo | `_smoothingValue` | private readonly | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:28` | `SmoothDampenedFloat` | campo | `_maxVelocity` | private readonly | |
| `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:29` | `SmoothDampenedFloat` | campo | `_velocity` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:14` | `SAINSearchClass` | propriedade | `SearchActive` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:15` | `SAINSearchClass` | propriedade | `SearchTarget` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:17` | `SAINSearchClass` | propriedade | `NextState` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:18` | `SAINSearchClass` | propriedade | `CurrentState` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:19` | `SAINSearchClass` | propriedade | `LastState` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:21` | `SAINSearchClass` | propriedade | `SearchDecider` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:22` | `SAINSearchClass` | propriedade | `PathFinder` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:24` | `SAINSearchClass` | construtor | `SAINSearchClass` |  | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:32` | `SAINSearchClass` | método | `ToggleSearch` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:64` | `SAINSearchClass` | método | `Search` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:70` | `SAINSearchClass` | método | `WaitAtPoint` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:89` | `SAINSearchClass` | método | `MoveToEnemy` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:109` | `SAINSearchClass` | campo | `_timeLastMoved` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:111` | `SAINSearchClass` | método | `HandleLight` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:128` | `SAINSearchClass` | método | `SwitchSearchModes` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:230` | `SAINSearchClass` | método | `CheckEndPeek` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:249` | `SAINSearchClass` | método | `GetSpeedandPose` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:278` | `SAINSearchClass` | método | `GetIndoorsSpeedPose` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:300` | `SAINSearchClass` | método | `CheckShallWaitandReload` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:311` | `SAINSearchClass` | método | `ShallStartPeek` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:316` | `SAINSearchClass` | método | `SetSpeedPose` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:322` | `SAINSearchClass` | método | `Reset` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:328` | `SAINSearchClass` | método | `ResetStates` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:335` | `SAINSearchClass` | método | `BotIsAtPoint` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:340` | `SAINSearchClass` | método | `DistanceToDestination` | public | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:350` | `SAINSearchClass` | campo | `_waitAtPointTimer` | private | |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs:351` | `SAINSearchClass` | campo | `_advanceTime` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:9` | `SearchDeciderClass` | construtor | `SearchDeciderClass` |  | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:15` | `SearchDeciderClass` | método | `ShallStartSearch` | public | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:45` | `SearchDeciderClass` | método | `calcSearchTime` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:54` | `SearchDeciderClass` | método | `WantToSearch` | public | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:92` | `SearchDeciderClass` | método | `shallSearch` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:120` | `SearchDeciderClass` | método | `ShallBeStealthyDuringSearch` | public | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:143` | `SearchDeciderClass` | método | `shallBeginSearchCauseLooting` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:157` | `SearchDeciderClass` | método | `shallBeginSearch` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:201` | `SearchDeciderClass` | método | `canStartSearch` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:224` | `SearchDeciderClass` | método | `shallContinueSearch` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:281` | `SearchDeciderClass` | campo | `_nextRecalcSearchTime` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:282` | `SearchDeciderClass` | campo | `_nextCheckLootTime` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:283` | `SearchDeciderClass` | campo | `_checkLootFreq` | private | |
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs:284` | `SearchDeciderClass` | campo | `_searchLootChance` | private | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:23` | `SearchPathFinder` | propriedade | `TargetPlace` | public | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:29` | `SearchPathFinder` | propriedade | `FinishedPeeking` | public | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:31` | `SearchPathFinder` | construtor | `SearchPathFinder` |  | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:37` | `SearchPathFinder` | método | `HasPathToSearchTarget` | public | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:42` | `SearchPathFinder` | método | `UpdateSearchDestination` | public | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:59` | `SearchPathFinder` | método | `checkFinishedSearch` | private | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:98` | `SearchPathFinder` | método | `Reset` | public | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:104` | `SearchPathFinder` | método | `CheckEnemyPath` | public | |
| `SAIN/Classes/Bot/Search/SearchPathFinder.cs:146` | `SearchPathFinder` | campo | `_nextCheckPosTime` | private | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:5` | `SearchReasonsStruct` | campo | `WantSearchReasons` | public | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:6` | `SearchReasonsStruct` | campo | `NotSearchReason` | public | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:7` | `SearchReasonsStruct` | campo | `PathCalcFailReason` | public | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:19` | `WantSearchReasonsStruct` | campo | `NotWantToSearchReason` | public | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:20` | `WantSearchReasonsStruct` | campo | `WantToSearchReason` | public | |
| `SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:21` | `WantSearchReasonsStruct` | campo | `CantStartReason` | public | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:11` | `FlashLightDazzleClass` | campo | `Modifiers` | private | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:13` | `FlashLightDazzleClass` | construtor | `FlashLightDazzleClass` |  | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:16` | `FlashLightDazzleClass` | método | `CheckIfDazzleApplied` | public | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:43` | `FlashLightDazzleClass` | método | `EnemyWithFlashlight` | private | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:72` | `FlashLightDazzleClass` | método | `EnemyWithLaser` | private | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:107` | `FlashLightDazzleClass` | método | `ApplyDazzle` | public | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:118` | `FlashLightDazzleClass` | método | `FlashlightVisionCheck` | private | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:124` | `FlashLightDazzleClass` | método | `LaserVisionCheck` | private | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:130` | `FlashLightDazzleClass` | método | `EnemyLookAtMe` | private | |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:138` | `FlashLightDazzleClass` | método | `GetDazzleModifier` | private | |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:13` | `SAINBotLookClass` | construtor | `SAINBotLookClass` |  | |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:19` | `SAINBotLookClass` | campo | `LookData` | public readonly | |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:23` | `SAINBotLookClass` | método | `UpdateLook` | public | |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:35` | `SAINBotLookClass` | método | `UpdateLookData` | public | |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:56` | `SAINBotLookClass` | método | `UpdateLookForEnemies` | private static | |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs:9` | `SAINBotSpaceAwareness` | construtor | `SAINBotSpaceAwareness` |  | |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs:15` | `SAINBotSpaceAwareness` | método | `ArePathsDifferent` | public static | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:14` | `SAINFriendlyFireClass` | propriedade | `FriendlyFireStatus` | public | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:16` | `SAINFriendlyFireClass` | construtor | `SAINFriendlyFireClass` |  | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:22` | `SAINFriendlyFireClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:31` | `SAINFriendlyFireClass` | método | `UpdateFriendlyFireStatus` | public | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:37` | `SAINFriendlyFireClass` | método | `UpdateFriendlyFireStatus` | public | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:43` | `SAINFriendlyFireClass` | método | `CheckFriendlyFireStatus` | public static | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:58` | `SAINFriendlyFireClass` | método | `CheckFriendlyFireStatus` | public static | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:73` | `SAINFriendlyFireClass` | método | `CheckFriendlyFire` | public static | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:114` | `SAINFriendlyFireClass` | método | `SphereCastAll` | private static | |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:116` | `SAINFriendlyFireClass` | campo | `sphereCastRadius` | const | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:11` | `SAINVisionClass` | campo | `VISIONDISTANCE_UPDATE_FREQ` | public | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:12` | `SAINVisionClass` | campo | `VISIONDISTANCE_UPDATE_FREQ_FLASHED` | public | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:13` | `SAINVisionClass` | propriedade | `FlashLightDazzle` | public | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:14` | `SAINVisionClass` | propriedade | `BotLook` | public | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:16` | `SAINVisionClass` | construtor | `SAINVisionClass` |  | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:24` | `SAINVisionClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:30` | `SAINVisionClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:37` | `SAINVisionClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:43` | `SAINVisionClass` | método | `UpdateVisionDistance` | private | |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:88` | `SAINVisionClass` | campo | `_nextUpdateVisibleDist` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:10` | `BotSound` | construtor | `BotSound` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:21` | `BotSound` | propriedade | `Enemy` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:22` | `BotSound` | propriedade | `Distance` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:24` | `BotSound` | campo | `Info` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:25` | `BotSound` | campo | `Results` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:26` | `BotSound` | campo | `Range` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:27` | `BotSound` | campo | `Dispersion` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:28` | `BotSound` | campo | `BulletData` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:33` | `SoundInfoData` | campo | `SourcePlayer` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:34` | `SoundInfoData` | campo | `IsAI` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:35` | `SoundInfoData` | campo | `Position` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:36` | `SoundInfoData` | campo | `SoundType` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:37` | `SoundInfoData` | campo | `IsGunShot` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:38` | `SoundInfoData` | campo | `Power` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:39` | `SoundInfoData` | campo | `Volume` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:44` | `SoundDispersionData` | construtor | `SoundDispersionData` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:55` | `SoundDispersionData` | campo | `Dispersion` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:56` | `SoundDispersionData` | campo | `EstimatedPosition` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:59` | `SoundDispersionData` | campo | `DistanceDispersion` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:60` | `SoundDispersionData` | campo | `AngleDispersionX` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:61` | `SoundDispersionData` | campo | `AngleDispersionY` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:62` | `SoundDispersionData` | campo | `DispersionModifier` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:63` | `SoundDispersionData` | campo | `DispersionType` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:68` | `SoundRangeData` | construtor | `SoundRangeData` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:75` | `SoundRangeData` | campo | `FinalRange` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:76` | `SoundRangeData` | campo | `BaseRange` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:77` | `SoundRangeData` | campo | `Modifiers` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:87` | `SoundRangeModifiers` | construtor | `SoundRangeModifiers` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:95` | `SoundRangeModifiers` | método | `CalcFinalModifier` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:100` | `SoundRangeModifiers` | campo | `FinalModifier` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:101` | `SoundRangeModifiers` | campo | `EnvironmentModifier` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:102` | `SoundRangeModifiers` | campo | `ConditionModifier` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:103` | `SoundRangeModifiers` | campo | `OcclusionModifier` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:108` | `SoundResultsData` | construtor | `SoundResultsData` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:118` | `SoundResultsData` | campo | `Heard` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:119` | `SoundResultsData` | campo | `VisibleSource` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:120` | `SoundResultsData` | campo | `LimitedByAI` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:121` | `SoundResultsData` | campo | `SoundFarFromPlayer` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:122` | `SoundResultsData` | campo | `ChanceToHear` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:123` | `SoundResultsData` | campo | `EstimatedPosition` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:128` | `BulletData` | construtor | `BulletData` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:137` | `BulletData` | campo | `BulletFelt` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:138` | `BulletData` | campo | `BulletFiredAtMe` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:139` | `BulletData` | campo | `ProjectionPoint` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:140` | `BulletData` | campo | `ProjectionPointDistance` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/BotSound.cs:141` | `BulletData` | campo | `Suppressed` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:12` | `HearingAnalysisClass` | método | `CheckIfSoundHeard` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:53` | `HearingAnalysisClass` | método | `CalcBunkerVolumeReduction` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:75` | `HearingAnalysisClass` | método | `DoIDetectFootsteps` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:137` | `HearingAnalysisClass` | método | `CalcOcclusionMod` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:166` | `HearingAnalysisClass` | método | `CalcEnvironmentMod` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:179` | `HearingAnalysisClass` | método | `ShallLimitAI` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:229` | `HearingAnalysisClass` | método | `GetMaxRange` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:247` | `HearingAnalysisClass` | método | `CalcConditionMod` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:283` | `HearingAnalysisClass` | método | `updateSettings` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:297` | `HearingAnalysisClass` | campo | `_lastCalcFrame` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:298` | `HearingAnalysisClass` | campo | `_farDistance` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:299` | `HearingAnalysisClass` | campo | `_veryFarDistance` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingAnalysisClass.cs:300` | `HearingAnalysisClass` | campo | `_narniaDistance` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:14` | `HearingDispersionClass` | campo | `MIN_DISTANCE_LAST_KNOWN_NO_RANDOMIZATION` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:15` | `HearingDispersionClass` | campo | `MAX_DISTANCE_LASTKNOWN_REDUCE_RANDOM` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:16` | `HearingDispersionClass` | campo | `MIN_COEF_LASTKNOWN_REDUCE_RANDOM` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:18` | `HearingDispersionClass` | método | `CalcRandomizedPosition` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:76` | `HearingDispersionClass` | método | `GetRandomReachablePointInBoxAroundPlayer` | public static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:126` | `HearingDispersionClass` | método | `GetRandomReachablePointAroundPlayer` | public static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:174` | `HearingDispersionClass` | campo | `_randomPath` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:176` | `HearingDispersionClass` | método | `RandomPointInBox` | public static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:187` | `HearingDispersionClass` | campo | `_preAlocPathList` | private static readonly | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:189` | `HearingDispersionClass` | método | `getBaseDispersion` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:200` | `HearingDispersionClass` | método | `getDispersionModifier` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingDispersionClass.cs:216` | `HearingDispersionClass` | método | `getRandomizedDirection` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:15` | `HearingInputClass` | campo | `BOT_DEAF_TIME_INTERVAL` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:16` | `HearingInputClass` | campo | `DeafenCoef_Gunfire` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:17` | `HearingInputClass` | campo | `DeafenCoef_Suppressed` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:18` | `HearingInputClass` | campo | `DeafenCoef_Convo` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:19` | `HearingInputClass` | campo | `DeafenCoef_Generic` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:21` | `HearingInputClass` | campo | `IMPACT_HEAR_FREQUENCY` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:22` | `HearingInputClass` | campo | `IMPACT_HEAR_FREQUENCY_FAR` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:23` | `HearingInputClass` | campo | `IMPACT_MAX_HEAR_DISTANCE` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:24` | `HearingInputClass` | campo | `IMPACT_DISPERSION` | private const | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:26` | `HearingInputClass` | campo | `IgnoreUnderFire` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:27` | `HearingInputClass` | campo | `IgnoreHearing` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:45` | `HearingInputClass` | construtor | `HearingInputClass` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:48` | `HearingInputClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:56` | `HearingInputClass` | método | `OnBulletFlyBy` | protected | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:70` | `HearingInputClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:76` | `HearingInputClass` | campo | `OnFriendlySoundHeard` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:78` | `HearingInputClass` | campo | `SoundDataToReactTo` | public readonly | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:79` | `HearingInputClass` | campo | `AISoundCachedEvents` | public readonly | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:80` | `HearingInputClass` | campo | `AISoundCachedEvents_Conversations` | public readonly | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:81` | `HearingInputClass` | campo | `AISoundCachedEvents_Gunshots` | public readonly | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:82` | `HearingInputClass` | campo | `AISoundCachedEvents_Gunshots_Suppressed` | public readonly | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:84` | `HearingInputClass` | método | `IsIgnoringSounds` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:101` | `HearingInputClass` | método | `CheckAddSoundToCache` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:136` | `HearingInputClass` | método | `ProcessAISoundCache` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:196` | `HearingInputClass` | método | `TryReactToSound` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:208` | `HearingInputClass` | campo | `_BotDeafedTime` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:210` | `HearingInputClass` | método | `ProcessSounds` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:236` | `HearingInputClass` | método | `ProcessGunshots` | private static | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:268` | `HearingInputClass` | método | `checkResetHearing` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:293` | `HearingInputClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:301` | `HearingInputClass` | método | `bulletImpacted` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:359` | `HearingInputClass` | método | `soundListenerStarted` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:376` | `HearingInputClass` | campo | `_hearingStarted` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:378` | `HearingInputClass` | método | `SetIgnoreHearingExternal` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:409` | `HearingInputClass` | campo | `_nextHearImpactTime` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs:410` | `HearingInputClass` | campo | `_ignoreUntilTime` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:12` | `SAINHearingSensorClass` | campo | `OnEnemySoundHeard` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:14` | `SAINHearingSensorClass` | propriedade | `SoundInput` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:15` | `SAINHearingSensorClass` | propriedade | `Analysis` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:16` | `SAINHearingSensorClass` | propriedade | `Dispersion` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:18` | `SAINHearingSensorClass` | construtor | `SAINHearingSensorClass` |  | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:27` | `SAINHearingSensorClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:35` | `SAINHearingSensorClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:43` | `SAINHearingSensorClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:51` | `SAINHearingSensorClass` | método | `ReactToBulletFlyBy` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:64` | `SAINHearingSensorClass` | método | `ReactToHeardSound` | public | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:80` | `SAINHearingSensorClass` | método | `ShallChaseGunshot` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:94` | `SAINHearingSensorClass` | método | `ReactToBulletFlyBy` | private | |
| `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:109` | `SAINHearingSensorClass` | método | `CheckCalcGoal` | private | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:8` | `SoundStruct` | campo | `TIME_TO_LOOK` | private const | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:9` | `SoundStruct` | campo | `TIME_TO_CLEAR` | private const | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:11` | `SoundStruct` | construtor | `SoundStruct` |  | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:17` | `SoundStruct` | campo | `Enemy` | public readonly | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:19` | `SoundStruct` | campo | `Place` | public readonly | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:49` | `HeardSoundSteeringClass` | propriedade | `LastHeardDanger` | public | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:50` | `HeardSoundSteeringClass` | propriedade | `LastHeardVisibleDanger` | public | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:52` | `HeardSoundSteeringClass` | construtor | `HeardSoundSteeringClass` |  | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:55` | `HeardSoundSteeringClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:61` | `HeardSoundSteeringClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:67` | `HeardSoundSteeringClass` | método | `checkClearPlaces` | private | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:83` | `HeardSoundSteeringClass` | campo | `_nextCheckClearTime` | private | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:84` | `HeardSoundSteeringClass` | campo | `CHECK_CLEAR_FREQ` | private const | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:86` | `HeardSoundSteeringClass` | método | `clearPlace` | private | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:104` | `HeardSoundSteeringClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:110` | `HeardSoundSteeringClass` | método | `LookToHeardPosition` | public | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:147` | `HeardSoundSteeringClass` | método | `enemyHeard` | private | |
| `SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:178` | `HeardSoundSteeringClass` | método | `setLastVisSound` | private | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:9` | `RandomLookClass` | construtor | `RandomLookClass` |  | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:12` | `RandomLookClass` | método | `UpdateRandomLook` | public | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:31` | `RandomLookClass` | método | `FindRandomLookPos` | private | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:68` | `RandomLookClass` | método | `GenerateRandomLookPos` | private | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:70` | `RandomLookClass` | campo | `MaxIterations` | const | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:71` | `RandomLookClass` | campo | `RaycastDistance` | const | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:99` | `RandomLookClass` | campo | `_randomLookPoint` | private | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:100` | `RandomLookClass` | campo | `_randomLookTime` | private | |
| `SAIN/Classes/Bot/Steering/RandomLookClass.cs:101` | `RandomLookClass` | campo | `_lookRandomToggle` | private | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:12` | `SAINSteeringClass` | construtor | `SAINSteeringClass` |  | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:31` | `SAINSteeringClass` | propriedade | `EnemySteerDir` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:38` | `SAINSteeringClass` | método | `SteerByPriority` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:88` | `SAINSteeringClass` | método | `LookToLastKnownEnemyPosition` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:98` | `SAINSteeringClass` | método | `LookToMovingDirection` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:117` | `SAINSteeringClass` | método | `LookToPoint` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:126` | `SAINSteeringClass` | método | `LookToFloorPoint` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:131` | `SAINSteeringClass` | método | `LookToEnemy` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:139` | `SAINSteeringClass` | método | `LookToRandomPosition` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:148` | `SAINSteeringClass` | método | `AngleToPointFromLookDir` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:154` | `SAINSteeringClass` | método | `AngleToDirectionFromLookDir` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:159` | `SAINSteeringClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:165` | `SAINSteeringClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:171` | `SAINSteeringClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:177` | `SAINSteeringClass` | método | `FindLastKnownTarget` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:196` | `SAINSteeringClass` | método | `LookToUnderFirePos` | private | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:205` | `SAINSteeringClass` | método | `LookToLastHitPos` | private | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:224` | `SAINSteeringClass` | método | `IsLookingAtPoint` | internal | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:232` | `SAINSteeringClass` | método | `TickPlayerSteering` | internal | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:237` | `SAINSteeringClass` | campo | `_targetLookDirection` | private | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:239` | `SAINSteeringClass` | propriedade | `HeardSoundSteering` | public | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:240` | `SAINSteeringClass` | campo | `_randomLook` | private readonly | |
| `SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:241` | `SAINSteeringClass` | campo | `_steerPriorityClass` | private readonly | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:10` | `SteerPriorityClass` | propriedade | `CurrentSteerPriority` | public | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:11` | `SteerPriorityClass` | propriedade | `LastSteerPriority` | public | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:12` | `SteerPriorityClass` | propriedade | `EnemyWhoLastShotMe` | public | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:17` | `SteerPriorityClass` | campo | `Steer_TimeSinceLocationKnown_Threshold` | private readonly | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:22` | `SteerPriorityClass` | campo | `Steer_TimeSinceSeen_Long` | private readonly | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:24` | `SteerPriorityClass` | método | `GetCurrentSteerPriority` | public | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:37` | `SteerPriorityClass` | método | `FindSteerPriority` | private | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:67` | `SteerPriorityClass` | método | `StrickChecks` | private | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:90` | `SteerPriorityClass` | método | `ReactiveSteering` | private | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:106` | `SteerPriorityClass` | método | `SenseSteering` | private | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:128` | `SteerPriorityClass` | método | `HeardThreat` | private | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:145` | `SteerPriorityClass` | método | `EnemyShotMe` | private | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:164` | `SteerPriorityClass` | método | `LookToAimTarget` | private | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:169` | `SteerPriorityClass` | método | `CanSeeAndShoot` | private static | |
| `SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:174` | `SteerPriorityClass` | método | `EnemyVisible` | private static | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:18` | `EnemyTalk` | construtor | `EnemyTalk` |  | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:24` | `EnemyTalk` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:35` | `EnemyTalk` | método | `enemyKilled` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:56` | `EnemyTalk` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:92` | `EnemyTalk` | campo | `_nextCheckTime` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:93` | `EnemyTalk` | campo | `_randomizationFactor` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:95` | `EnemyTalk` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:119` | `EnemyTalk` | campo | `FakeDeathChance` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:121` | `EnemyTalk` | método | `UpdatePresetSettings` | protected override | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:148` | `EnemyTalk` | campo | `CanTaunt` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:149` | `EnemyTalk` | campo | `CanFakeDeath` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:150` | `EnemyTalk` | campo | `CanBegForLife` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:151` | `EnemyTalk` | campo | `_canRespondToEnemy` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:152` | `EnemyTalk` | campo | `TauntDist` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:153` | `EnemyTalk` | campo | `TauntFreq` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:155` | `EnemyTalk` | método | `ShallFakeDeath` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:174` | `EnemyTalk` | método | `tryFakeDeathGrenade` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:198` | `EnemyTalk` | método | `ShallBegForLife` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:253` | `EnemyTalk` | método | `TauntEnemy` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:307` | `EnemyTalk` | método | `canTauntEnemy` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:343` | `EnemyTalk` | método | `RespondToFriendly` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:380` | `EnemyTalk` | método | `RespondToEnemy` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:403` | `EnemyTalk` | método | `tauntTrigger` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:423` | `EnemyTalk` | método | `SetEnemyTalk` | public | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:441` | `EnemyTalk` | método | `playerTalked` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:530` | `EnemyTalk` | método | `randomizePos` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:538` | `EnemyTalk` | campo | `_nextGestureTime` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:540` | `EnemyTalk` | método | `ShallBeChatty` | public | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:566` | `EnemyTalk` | método | `SetFriendlyTalked` | public | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:619` | `EnemyTalk` | campo | `_friendlyResponseFrequencyLimit` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:620` | `EnemyTalk` | campo | `_friendlyResponseMinRandom` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:621` | `EnemyTalk` | campo | `_friendlyResponseMaxRandom` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:622` | `EnemyTalk` | campo | `_saySilenceTime` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:623` | `EnemyTalk` | campo | `_beggingTimer` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:624` | `EnemyTalk` | campo | `_isBegging` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:625` | `EnemyTalk` | campo | `_fakeDeathTimer` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:626` | `EnemyTalk` | campo | `_begTimer` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:628` | `EnemyTalk` | campo | `BegPhrases` | private static readonly | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:630` | `EnemyTalk` | campo | `_friendlyResponseDistance` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:631` | `EnemyTalk` | campo | `_friendlyResponseDistanceAI` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:632` | `EnemyTalk` | campo | `_friendlyResponseChance` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:633` | `EnemyTalk` | campo | `_friendlyResponseChanceAI` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:634` | `EnemyTalk` | campo | `_nextResponseTime` | private | |
| `SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:635` | `EnemyTalk` | campo | `_tauntTimer` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:14` | `GroupTalk` | campo | `RANDOM_TALK_INTERVAL_MIN` | public | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:15` | `GroupTalk` | campo | `RANDOM_TALK_INTERVAL_MAX` | public | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:16` | `GroupTalk` | campo | `FRIEND_DISTANCE_INTERVAL` | public | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:18` | `GroupTalk` | construtor | `GroupTalk` |  | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:43` | `GroupTalk` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:77` | `GroupTalk` | método | `CheckGroupTalk` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:110` | `GroupTalk` | método | `randomTalk` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:120` | `GroupTalk` | campo | `_nextRandomTalkTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:122` | `GroupTalk` | método | `OnDecisionMade` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:147` | `GroupTalk` | método | `OnMemberMadeDecision` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:240` | `GroupTalk` | método | `TalkSelfDecision` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:267` | `GroupTalk` | método | `TalkSoloDecision` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:295` | `GroupTalk` | método | `LeaderMadeDecision` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:359` | `GroupTalk` | método | `ShallReportLostVisual` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:380` | `GroupTalk` | método | `EnemyConversation` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:406` | `GroupTalk` | método | `TalkEnemySniper` | public | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:414` | `GroupTalk` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:420` | `GroupTalk` | método | `unsub` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:452` | `GroupTalk` | método | `sub` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:472` | `GroupTalk` | método | `onEnemyHealthChanged` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:505` | `GroupTalk` | método | `CheckEnemyContact` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:531` | `GroupTalk` | método | `OnEnemyDown` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:568` | `GroupTalk` | método | `PersonIsClose` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:573` | `GroupTalk` | método | `PersonIsClose` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:578` | `GroupTalk` | método | `updateFriendClose` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:600` | `GroupTalk` | método | `friendlyDown` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:623` | `GroupTalk` | método | `OnLootBody` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:642` | `GroupTalk` | método | `allMembersSay` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:738` | `GroupTalk` | método | `UpdateLeaderCommand` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:770` | `GroupTalk` | método | `myHealthChanged` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:840` | `GroupTalk` | método | `ShallReportNeedHelp` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:859` | `GroupTalk` | método | `enemyHeard` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:899` | `GroupTalk` | método | `CheckIfLeaderShouldCommand` | public | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:928` | `GroupTalk` | campo | `_nextsayNeedSniperTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:929` | `GroupTalk` | campo | `_needSniperFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:930` | `GroupTalk` | campo | `_needSniperChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:932` | `GroupTalk` | método | `checkLeaderTalk` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:956` | `GroupTalk` | método | `TalkEnemyLocation` | public | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:987` | `GroupTalk` | método | `EnemyDirectionCheck` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1026` | `GroupTalk` | método | `AngleToRadians` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1031` | `GroupTalk` | método | `AngleToDot` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1036` | `GroupTalk` | método | `CheckFriendlyLocation` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1047` | `GroupTalk` | método | `IsEnemyInDirection` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1059` | `GroupTalk` | método | `updateConfigSettings` | public | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1116` | `GroupTalk` | campo | `_groupTalkFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1117` | `GroupTalk` | campo | `LootPhrases` | private readonly | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1124` | `GroupTalk` | campo | `reloadPhrases` | private readonly | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1130` | `GroupTalk` | campo | `_nextReportReloadTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1131` | `GroupTalk` | campo | `_nextCheckEnemyHPTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1132` | `GroupTalk` | campo | `_friendIsClose` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1133` | `GroupTalk` | campo | `_nextCheckFriendsTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1134` | `GroupTalk` | campo | `CheckFriendliesTimer` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1135` | `GroupTalk` | campo | `EnemyPosTimer` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1136` | `GroupTalk` | campo | `_nextCheckTalkRetreatTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1137` | `GroupTalk` | campo | `_underFireNeedHelpTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1138` | `GroupTalk` | campo | `_hearNoiseTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1139` | `GroupTalk` | campo | `_leaderCommandTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1140` | `GroupTalk` | campo | `_leadTime` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1141` | `GroupTalk` | campo | `TalkTimer` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1142` | `GroupTalk` | campo | `HurtTalkTimer` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1143` | `GroupTalk` | campo | `Subscribed` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1145` | `GroupTalk` | campo | `_reportReloadingChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1146` | `GroupTalk` | campo | `_reportReloadingFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1147` | `GroupTalk` | campo | `_reportLostVisualChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1148` | `GroupTalk` | campo | `_reportRatChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1149` | `GroupTalk` | campo | `_reportRatTimeSinceSeen` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1150` | `GroupTalk` | campo | `_reportEnemyConversationChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1151` | `GroupTalk` | campo | `_reportEnemyMaxDist` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1152` | `GroupTalk` | campo | `_reportEnemyHealthChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1153` | `GroupTalk` | campo | `_reportEnemyHealthFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1154` | `GroupTalk` | campo | `_reportEnemyKilledChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1155` | `GroupTalk` | campo | `_reportEnemyKilledSquadLeadChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1156` | `GroupTalk` | campo | `_reportEnemyKilledToxicSquadLeader` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1157` | `GroupTalk` | campo | `_friendCloseDist` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1158` | `GroupTalk` | campo | `_reportFriendKilledChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1159` | `GroupTalk` | campo | `_talkRetreatChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1160` | `GroupTalk` | campo | `_talkRetreatFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1161` | `GroupTalk` | campo | `_talkRetreatTrigger` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1162` | `GroupTalk` | campo | `_talkRetreatMask` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1163` | `GroupTalk` | campo | `_talkRetreatGroupDelay` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1164` | `GroupTalk` | campo | `_underFireNeedHelpChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1165` | `GroupTalk` | campo | `_underFireNeedHelpTrigger` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1166` | `GroupTalk` | campo | `_underFireNeedHelpMask` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1167` | `GroupTalk` | campo | `_underFireNeedHelpGroupDelay` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1168` | `GroupTalk` | campo | `_underFireNeedHelpFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1169` | `GroupTalk` | campo | `_hearNoiseChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1170` | `GroupTalk` | campo | `_hearNoiseMaxDist` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1171` | `GroupTalk` | campo | `_hearNoiseFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1172` | `GroupTalk` | campo | `_enemyLocationTalkChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1173` | `GroupTalk` | campo | `_enemyLocationTalkTimeSinceSeen` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1174` | `GroupTalk` | campo | `_enemyNeedHelpChance` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1175` | `GroupTalk` | campo | `_enemyLocationTalkFreq` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1176` | `GroupTalk` | campo | `_enemyLocationBehindAngle` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1177` | `GroupTalk` | campo | `_enemyLocationSideAngle` | private | |
| `SAIN/Classes/Bot/Talk/GroupTalk.cs:1178` | `GroupTalk` | campo | `_enemyLocationFrontAngle` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:20` | `SAINBotTalkClass` | propriedade | `EnemyTalk` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:21` | `SAINBotTalkClass` | propriedade | `GroupTalk` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:23` | `SAINBotTalkClass` | construtor | `SAINBotTalkClass` |  | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:33` | `SAINBotTalkClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:41` | `SAINBotTalkClass` | método | `GetHit` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:57` | `SAINBotTalkClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:82` | `SAINBotTalkClass` | método | `checkTalk` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:126` | `SAINBotTalkClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:138` | `SAINBotTalkClass` | método | `CanSay` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:176` | `SAINBotTalkClass` | método | `Say` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:212` | `SAINBotTalkClass` | método | `GroupSay` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:223` | `SAINBotTalkClass` | método | `TalkAfterDelay` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:243` | `SAINBotTalkClass` | método | `tellSpeakerToSay` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:248` | `SAINBotTalkClass` | método | `tellSpeakerToSay` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:266` | `SAINBotTalkClass` | método | `SetETagMask` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:325` | `SAINBotTalkClass` | método | `checkDictionaryDelay` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:343` | `SAINBotTalkClass` | método | `CheckPriority` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:362` | `SAINBotTalkClass` | método | `CheckPriority` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:383` | `SAINBotTalkClass` | método | `PhraseObjectsAdd` | private static | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:457` | `SAINBotTalkClass` | método | `AddPhrase` | private static | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:465` | `SAINBotTalkClass` | campo | `_botTalkPackage` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:466` | `SAINBotTalkClass` | campo | `_talkDelayPackage` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:467` | `SAINBotTalkClass` | campo | `_talkCacheActive` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:468` | `SAINBotTalkClass` | campo | `_talkCacheTimer` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:469` | `SAINBotTalkClass` | campo | `_allTalkDelay` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:470` | `SAINBotTalkClass` | campo | `_nextGetHitTime` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:471` | `SAINBotTalkClass` | campo | `_timeCanTalk` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:472` | `SAINBotTalkClass` | campo | `_talkDelayTimer` | private | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:474` | `SAINBotTalkClass` | campo | `_phraseDictionary` | private readonly | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:479` | `BotTalkPackage` | construtor | `BotTalkPackage` |  | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:485` | `BotTalkPackage` | campo | `phraseInfo` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:486` | `BotTalkPackage` | campo | `Mask` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:491` | `PhraseInfo` | construtor | `PhraseInfo` |  | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:499` | `PhraseInfo` | propriedade | `Phrase` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:500` | `PhraseInfo` | propriedade | `Priority` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:501` | `PhraseInfo` | propriedade | `TimeDelay` | public | |
| `SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:503` | `PhraseInfo` | campo | `TimeLastSaid` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:12` | `AimClass` | construtor | `AimClass` |  | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:18` | `AimClass` | campo | `OnAimAllowedOrBlocked` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:20` | `AimClass` | propriedade | `CanAim` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:22` | `AimClass` | propriedade | `LastAimTime` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:48` | `AimClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:55` | `AimClass` | método | `AimAtTarget` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:113` | `AimClass` | campo | `_lastAimEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:115` | `AimClass` | método | `checkCanAim` | private | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:125` | `AimClass` | método | `canAim` | private | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:142` | `AimClass` | método | `LoseAimTarget` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimClass.cs:150` | `AimClass` | método | `CheckLoseTarget` | private | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:11` | `AimDownSightsController` | campo | `ADS_UPDATE_COOLDOWN` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:13` | `AimDownSightsController` | construtor | `AimDownSightsController` |  | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:19` | `AimDownSightsController` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:29` | `AimDownSightsController` | método | `UpdateADSstatus` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:55` | `AimDownSightsController` | campo | `_timeLastCheckedStatus` | private | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:57` | `AimDownSightsController` | propriedade | `AimingDownSights` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:59` | `AimDownSightsController` | método | `ShallAimDownSights` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:120` | `AimDownSightsController` | método | `SetADS` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:139` | `AimDownSightsController` | campo | `_timeLastADSUpdate` | private | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:141` | `AimDownSightsController` | propriedade | `CurrentADSstatus` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:142` | `AimDownSightsController` | propriedade | `LastADSstatus` | public | |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:144` | `AimDownSightsController` | método | `GetADSStatus` | public | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:10` | `BotLightController` | construtor | `BotLightController` |  | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:16` | `BotLightController` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:26` | `BotLightController` | método | `updateLightToggle` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:40` | `BotLightController` | campo | `_nextLightChangeTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:41` | `BotLightController` | campo | `_changelightFreq` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:43` | `BotLightController` | método | `setLight` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:61` | `BotLightController` | método | `ToggleLight` | public | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:66` | `BotLightController` | campo | `wantLightOn` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:68` | `BotLightController` | método | `ToggleLaser` | public | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:70` | `BotLightController` | método | `HandleLightForSearch` | public | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:72` | `BotLightController` | campo | `DISTANCE_TO_CORNER_TURN_LIGHT_ON` | const | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:73` | `BotLightController` | campo | `TURN_LIGHT_OFF_AFTER` | const | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:85` | `BotLightController` | campo | `_timeWithinDistanceSearch` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:87` | `BotLightController` | método | `HandleLightForEnemy` | public | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:148` | `BotLightController` | campo | `_nextRandomTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:149` | `BotLightController` | campo | `_randomFreq` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:150` | `BotLightController` | campo | `_randomTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:151` | `BotLightController` | campo | `_minRandom` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:152` | `BotLightController` | campo | `_maxRandom` | private | |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:8` | `BotMagazineWeapon` | campo | `_preAllocMagList` | private static readonly | |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:10` | `BotMagazineWeapon` | método | `RefillMags` | public static | |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:76` | `BotMagazineWeapon` | método | `CheckMag` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:92` | `BotMagazineWeapon` | método | `GetAmmoRatio` | public static | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:15` | `Firemode` | método | `CheckSwapFireMode` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:47` | `Firemode` | método | `GetModeToSwap` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:98` | `Firemode` | método | `SetFireMode` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:108` | `Firemode` | método | `CanSetMode` | public static | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:113` | `Firemode` | método | `TryCheckWeapon` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:132` | `Firemode` | campo | `CheckMagTimer` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:133` | `Firemode` | campo | `CheckChamberTimer` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:134` | `Firemode` | campo | `NextCheckTimer` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:135` | `Firemode` | campo | `_nextSwapTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Firemode.cs:136` | `Firemode` | campo | `_swapFreq` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:13` | `Firerate` | campo | `WeaponInfo` | private readonly | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:15` | `Firerate` | método | `CalcFirerateInterval` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:25` | `Firerate` | construtor | `Firerate` |  | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:31` | `Firerate` | método | `UpdateSettings` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:41` | `Firerate` | campo | `MIN_FIRE_RATE_INTERVAL` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:42` | `Firerate` | campo | `MAX_FIRE_RATE_INTERVAL` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:43` | `Firerate` | campo | `MAX_FIRE_RATE_COEF_FULLAUTO` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:44` | `Firerate` | campo | `FIRERATE_RANDOMIZATION_COEF` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:45` | `Firerate` | campo | `PERMETER_SETTINGS` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:47` | `Firerate` | método | `SemiAutoROF` | public static | |
| `SAIN/Classes/Bot/WeaponFunction/Firerate.cs:63` | `Firerate` | método | `GetPerMeter` | public static | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:11` | `ManualShootClass` | construtor | `ManualShootClass` |  | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:17` | `ManualShootClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:23` | `ManualShootClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:29` | `ManualShootClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:35` | `ManualShootClass` | campo | `ManualShootEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:37` | `ManualShootClass` | método | `CheckClearEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:45` | `ManualShootClass` | método | `Reset` | public | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:53` | `ManualShootClass` | método | `CheckReset` | private | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:68` | `ManualShootClass` | método | `TryShoot` | public | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:108` | `ManualShootClass` | método | `CanShoot` | public | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:139` | `ManualShootClass` | campo | `_timeStartManualShoot` | private | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:141` | `ManualShootClass` | propriedade | `ShootPosition` | public | |
| `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:143` | `ManualShootClass` | propriedade | `Reason` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:28` | `Recoil` | campo | `_recoilFinished` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:39` | `Recoil` | método | `Init` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:45` | `Recoil` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:51` | `Recoil` | método | `CalcRecoilDecay` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:67` | `Recoil` | método | `WeaponShot` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:77` | `Recoil` | campo | `_currentRecoilHorizAngle` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:78` | `Recoil` | campo | `_currentRecoilVertAngle` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:80` | `Recoil` | método | `ApplyRecoil` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:85` | `Recoil` | método | `calculateRecoil` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:117` | `Recoil` | método | `randomSign` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:122` | `Recoil` | método | `calcModFromInjury` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:140` | `Recoil` | método | `calcRecoilMod` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:169` | `Recoil` | método | `calcRecoilNum` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Recoil.cs:181` | `Recoil` | método | `shootModClamped` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:16` | `SAINBotSuppressClass` | campo | `OnSuppressionStateChanged` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:18` | `SAINBotSuppressClass` | propriedade | `LastSuppressByEnemy` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:20` | `SAINBotSuppressClass` | propriedade | `CurrentState` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:21` | `SAINBotSuppressClass` | propriedade | `LastState` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:22` | `SAINBotSuppressClass` | propriedade | `SuppressionNumber` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:33` | `SAINBotSuppressClass` | construtor | `SAINBotSuppressClass` |  | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:39` | `SAINBotSuppressClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:45` | `SAINBotSuppressClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:53` | `SAINBotSuppressClass` | método | `CheckEndSuppression` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:76` | `SAINBotSuppressClass` | método | `UpdateSuppressionVector` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:93` | `SAINBotSuppressClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:99` | `SAINBotSuppressClass` | campo | `EnemyBeingSuppressed` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:101` | `SAINBotSuppressClass` | método | `TrySuppressAnyEnemy` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:211` | `SAINBotSuppressClass` | campo | `CHANGE_SUPP_TARGET_FREQ` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:212` | `SAINBotSuppressClass` | campo | `_nextChangeSuppTargetTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:214` | `SAINBotSuppressClass` | método | `CalcAmmoRatio` | public static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:248` | `SAINBotSuppressClass` | método | `TrySuppressEnemy` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:265` | `SAINBotSuppressClass` | método | `CanSuppressEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:283` | `SAINBotSuppressClass` | método | `SuppressPosition` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:304` | `SAINBotSuppressClass` | método | `ResetSuppressing` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:320` | `SAINBotSuppressClass` | campo | `LastSuppressedEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:322` | `SAINBotSuppressClass` | campo | `SuppressingTarget` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:323` | `SAINBotSuppressClass` | campo | `_suppressTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:325` | `SAINBotSuppressClass` | método | `CheckAddSuppression` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:353` | `SAINBotSuppressClass` | método | `scaleSuppDist` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:366` | `SAINBotSuppressClass` | método | `getResistance` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:385` | `SAINBotSuppressClass` | método | `getSuppNum` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:387` | `SAINBotSuppressClass` | campo | `defaultNum` | const | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:425` | `SAINBotSuppressClass` | método | `checkState` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:449` | `SAINBotSuppressClass` | método | `decaySuppression` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:458` | `SAINBotSuppressClass` | método | `clampAndUpdateSuppression` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:463` | `SAINBotSuppressClass` | método | `applyNewState` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:479` | `SAINBotSuppressClass` | método | `clearModifiers` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:491` | `SAINBotSuppressClass` | método | `createMods` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:505` | `SAINBotSuppressClass` | método | `calcResistance` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:515` | `SAINBotSuppressClass` | método | `EnemyRemoved` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:529` | `SAINBotSuppressClass` | campo | `_decayTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:530` | `SAINBotSuppressClass` | campo | `_tickTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:531` | `SAINBotSuppressClass` | campo | `_temporaryStatModifiers` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:12` | `SAINShootData` | propriedade | `LastShotEnemy` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:14` | `SAINShootData` | construtor | `SAINShootData` |  | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:20` | `SAINShootData` | método | `Init` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:26` | `SAINShootData` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:32` | `SAINShootData` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:38` | `SAINShootData` | método | `CheckEndShoot` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:63` | `SAINShootData` | método | `CheckClearEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:75` | `SAINShootData` | método | `EndShoot` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:81` | `SAINShootData` | método | `GetEnemyToShoot` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:99` | `SAINShootData` | método | `ShootAnyVisibleEnemies` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:118` | `SAINShootData` | método | `UpdateADS` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:123` | `SAINShootData` | método | `CheckEnemiesForShootableTargets` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:136` | `SAINShootData` | método | `AimAndShootAtEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:184` | `SAINShootData` | método | `ShootWhenAimComplete` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:199` | `SAINShootData` | método | `SelectWeapon` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:213` | `SAINShootData` | método | `TryChangeWeapon` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:242` | `SAINShootData` | método | `FindOptimalWeaponForDistance` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:293` | `SAINShootData` | método | `IsWeaponDurableEnough` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:298` | `SAINShootData` | método | `GetAimTarget` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:317` | `SAINShootData` | método | `CheckYValue` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:328` | `SAINShootData` | método | `FindCenterMassPoint` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:338` | `SAINShootData` | método | `GetEnemyPartToShoot` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:354` | `SAINShootData` | campo | `_shooting` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:355` | `SAINShootData` | campo | `optimalSlot` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:356` | `SAINShootData` | campo | `_nextCheckOptimalTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:357` | `SAINShootData` | campo | `_nextChangeWeaponTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:5` | `SuppressionConfig` | método | `IsActive` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:10` | `SuppressionConfig` | campo | `Threshold` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:12` | `SuppressionConfig` | campo | `PrecisionSpeedCoef` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:14` | `SuppressionConfig` | campo | `AccuracySpeedCoef` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:16` | `SuppressionConfig` | campo | `VisibleDistCoef` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:18` | `SuppressionConfig` | campo | `GainSightCoef` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:20` | `SuppressionConfig` | campo | `ScatteringCoef` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:22` | `SuppressionConfig` | campo | `HearingDistCoef` | public | |
| `SAIN/Classes/Bot/WeaponFunction/SuppressionHelpers.cs:9` | `SuppressionHelpers` | método | `FindActiveState` | public static | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:8` | `BotGrenadeManager` | propriedade | `MyGrenade` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:14` | `BotGrenadeManager` | propriedade | `GrenadeThrowDecider` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:15` | `BotGrenadeManager` | propriedade | `GrenadeReactionClass` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:17` | `BotGrenadeManager` | construtor | `BotGrenadeManager` |  | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:25` | `BotGrenadeManager` | método | `Init` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:32` | `BotGrenadeManager` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:39` | `BotGrenadeManager` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:14` | `GrenadeVelocityTracker` | propriedade | `Velocity` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:15` | `GrenadeVelocityTracker` | propriedade | `VelocityMagnitude` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:17` | `GrenadeVelocityTracker` | campo | `GRENADE_UPDATE_FREQUENCY` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:19` | `GrenadeVelocityTracker` | método | `Awake` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:26` | `GrenadeVelocityTracker` | método | `Update` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:47` | `GrenadeVelocityTracker` | campo | `_rigidBody` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:48` | `GrenadeVelocityTracker` | campo | `_grenade` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:50` | `GrenadeVelocityTracker` | construtor | `GrenadeVelocityTracker` |  | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:55` | `GrenadeVelocityTracker` | método | `GrenadeDestroyed` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:64` | `GrenadeVelocityTracker` | campo | `_rigidBodyField` | private static | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:65` | `GrenadeVelocityTracker` | campo | `_nextUpdateTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:70` | `GrenadeReactionClass` | propriedade | `DangerGrenade` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:76` | `GrenadeReactionClass` | propriedade | `EnemyGrenadesList` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:78` | `GrenadeReactionClass` | construtor | `GrenadeReactionClass` |  | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:81` | `GrenadeReactionClass` | método | `Init` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:90` | `GrenadeReactionClass` | método | `ManualUpdate` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:99` | `GrenadeReactionClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:118` | `GrenadeReactionClass` | método | `EnemyGrenadeThrown` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:134` | `GrenadeReactionClass` | campo | `MAX_ENEMY_GRENADE_DIST_TOCARE` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:136` | `GrenadeReactionClass` | método | `GrenadeCollision` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:144` | `GrenadeReactionClass` | método | `GrenadeDangerUpdated` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:152` | `GrenadeReactionClass` | método | `RemoveGrenade` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:161` | `GrenadeReactionClass` | método | `GetReactionTime` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:11` | `GrenadeThrowDecider` | campo | `MIN_THROW_DISPERSION` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:12` | `GrenadeThrowDecider` | campo | `MAX_THROW_DISPERSION` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:13` | `GrenadeThrowDecider` | campo | `MIN_THROW_DISTANCE_DISPERSION` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:14` | `GrenadeThrowDecider` | campo | `MAX_THROW_DISTANCE_DISPERSION` | private const | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:16` | `GrenadeThrowDecider` | campo | `_nextSayNeedGrenadeTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:17` | `GrenadeThrowDecider` | campo | `_minThrowDistPercent` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:23` | `GrenadeThrowDecider` | campo | `_nextPossibleAttempt` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:25` | `GrenadeThrowDecider` | campo | `_indoorAngles` | private static readonly | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:33` | `GrenadeThrowDecider` | campo | `_outdoorAngles` | private static readonly | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:43` | `GrenadeThrowDecider` | campo | `_validThrowsBuffer` | private readonly | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:45` | `GrenadeThrowDecider` | construtor | `GrenadeThrowDecider` |  | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:51` | `GrenadeThrowDecider` | método | `UpdatePresetSettings` | protected override | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:71` | `GrenadeThrowDecider` | campo | `_grenadesEnabled` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:72` | `GrenadeThrowDecider` | campo | `_canThrowGrenades` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:73` | `GrenadeThrowDecider` | campo | `_canThrowAtVisEnemies` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:74` | `GrenadeThrowDecider` | campo | `_canThrowWhileSprint` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:75` | `GrenadeThrowDecider` | campo | `_timeSinceSeenBeforeThrow` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:76` | `GrenadeThrowDecider` | campo | `_maxTimeSinceUpdatedCanThrow` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:77` | `GrenadeThrowDecider` | campo | `_minEnemyDistToThrow` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:78` | `GrenadeThrowDecider` | campo | `_throwGrenadeFreq` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:79` | `GrenadeThrowDecider` | campo | `_throwGrenadeFreqMax` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:80` | `GrenadeThrowDecider` | campo | `_minFriendlyDistToThrow` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:81` | `GrenadeThrowDecider` | campo | `_minFriendlyDistToThrow_SQR` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:82` | `GrenadeThrowDecider` | campo | `_blindCornerDistToThrow` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:83` | `GrenadeThrowDecider` | campo | `_blindCornerDistToLastKnown_Max_SQR` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:84` | `GrenadeThrowDecider` | campo | `_checkThrowPos_HeightOffset` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:85` | `GrenadeThrowDecider` | campo | `_maxEnemyDistToCheckThrow` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:86` | `GrenadeThrowDecider` | campo | `_friendlyCloseRecheckTime` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:87` | `GrenadeThrowDecider` | campo | `_sayNeedGrenadeFreq` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:88` | `GrenadeThrowDecider` | campo | `_sayNeedGrenadeChance` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:90` | `GrenadeThrowDecider` | método | `GetDecision` | public | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:140` | `GrenadeThrowDecider` | método | `CheckCanThrow` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:176` | `GrenadeThrowDecider` | método | `CanThrowAtEnemy` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:216` | `GrenadeThrowDecider` | método | `FindThrowTarget` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:239` | `GrenadeThrowDecider` | método | `CheckCanThrowBlindCorner` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:263` | `GrenadeThrowDecider` | método | `TryThrowToPos` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:275` | `GrenadeThrowDecider` | método | `GetThrowDispersion` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:295` | `GrenadeThrowDecider` | método | `Randomize` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:304` | `GrenadeThrowDecider` | método | `GetHeightJitter` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:321` | `GrenadeThrowDecider` | método | `TryThrowGrenade` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:342` | `GrenadeThrowDecider` | método | `CanThrowAGrenade` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:418` | `GrenadeThrowDecider` | método | `CheckFriendlyDistances` | private | |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:437` | `GrenadeThrowDecider` | método | `GetThrowBestRange` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:16` | `BotExtractManager` | propriedade | `TotalRaidTime` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:18` | `BotExtractManager` | método | `Update` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:34` | `BotExtractManager` | método | `LogExtractionOfBot` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:41` | `BotExtractManager` | campo | `ExtractedBots` | public readonly | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:42` | `BotExtractManager` | campo | `BotExtractionInfos` | public readonly | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:44` | `BotExtractManager` | campo | `exfilActivationTimes` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:46` | `BotExtractManager` | método | `HasExfilBeenActivated` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:64` | `BotExtractManager` | método | `GetTimeRemainingForExfil` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:74` | `BotExtractManager` | método | `GetExfilTime` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:104` | `BotExtractManager` | campo | `exfilSearchRetryDelay` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:105` | `BotExtractManager` | campo | `botExfilSearchRetryTime` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:107` | `BotExtractManager` | método | `ResetExfilSearchTime` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:119` | `BotExtractManager` | método | `TryFindExfilForBot` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:193` | `BotExtractManager` | método | `IsBotAllowedToExfil` | public static | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:203` | `BotExtractManager` | método | `TryAssignExfilForBot` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:211` | `BotExtractManager` | propriedade | `MinDistanceToExtract` | public static | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:213` | `BotExtractManager` | método | `SelectExfilForBot` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:287` | `BotExtractManager` | método | `CanBotsUseExtract` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:337` | `BotExtractManager` | método | `TryAssignSquadExfil` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:384` | `BotExtractManager` | campo | `CheckRaidProgressTimer` | private | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:385` | `BotExtractManager` | propriedade | `TimeRemaining` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:386` | `BotExtractManager` | propriedade | `PercentageRemaining` | public | |
| `SAIN/Classes/BotManager/BotExtractManager.cs:388` | `BotExtractManager` | método | `CheckTimeRemaining` | private | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:11` | `BotHearingClass` | campo | `PlayerTalk` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:13` | `BotHearingClass` | campo | `AISoundPlayed` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:15` | `BotHearingClass` | campo | `BulletImpact` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:17` | `BotHearingClass` | construtor | `BotHearingClass` |  | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:20` | `BotHearingClass` | método | `BulletImpacted` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:27` | `BotHearingClass` | método | `PlayerTalked` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:52` | `BotHearingClass` | método | `PlayAISound` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:58` | `BotHearingClass` | método | `PlayAISound` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:64` | `BotHearingClass` | método | `PlayAISound` | public | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:104` | `BotHearingClass` | método | `WaitDelayThenPlayDefaultBotEvent` | private | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:120` | `BotHearingClass` | método | `playBotEvent` | private | |
| `SAIN/Classes/BotManager/BotHearingClass.cs:126` | `BotHearingClass` | método | `getBaseSoundType` | private | |
| `SAIN/Classes/BotManager/BotManagerBase.cs:9` | `BotManagerBase` | propriedade | `BotController` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:11` | `BotSpawnController` | campo | `OnBotAdded` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:13` | `BotSpawnController` | campo | `OnBotRemoved` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:15` | `BotSpawnController` | construtor | `BotSpawnController` |  | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:22` | `BotSpawnController` | método | `PlayerRemoved` | private | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:30` | `BotSpawnController` | propriedade | `Instance` | public static | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:32` | `BotSpawnController` | propriedade | `BotDictionary` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:34` | `BotSpawnController` | propriedade | `StrictExclusionList` | public static | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:50` | `BotSpawnController` | método | `ManualUpdate` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:80` | `BotSpawnController` | método | `AddBot` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:127` | `BotSpawnController` | método | `OnBotActivated` | private | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:151` | `BotSpawnController` | propriedade | `BotGroup1` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:152` | `BotSpawnController` | propriedade | `BotGroup2` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:154` | `BotSpawnController` | propriedade | `VanillaBots` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:155` | `BotSpawnController` | propriedade | `SAINBots` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:157` | `BotSpawnController` | método | `Subscribe` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:166` | `BotSpawnController` | método | `UnSubscribe` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:175` | `BotSpawnController` | campo | `Subscribed` | private | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:177` | `BotSpawnController` | método | `GetSAIN` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:182` | `BotSpawnController` | método | `GetSAIN` | public | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:191` | `BotSpawnController` | método | `CheckExisting` | private | |
| `SAIN/Classes/BotManager/BotSpawnController.cs:213` | `BotSpawnController` | método | `RemoveBot` | public | |
| `SAIN/Classes/BotManager/BotSquads.cs:11` | `BotSquads` | propriedade | `Squads` | public | |
| `SAIN/Classes/BotManager/BotSquads.cs:12` | `BotSquads` | propriedade | `SquadArray` | public | |
| `SAIN/Classes/BotManager/BotSquads.cs:14` | `BotSquads` | método | `Update` | public | |
| `SAIN/Classes/BotManager/BotSquads.cs:31` | `BotSquads` | método | `ClearEmptySquads` | private | |
| `SAIN/Classes/BotManager/BotSquads.cs:44` | `BotSquads` | método | `LogDebug` | private | |
| `SAIN/Classes/BotManager/BotSquads.cs:58` | `BotSquads` | método | `LogDebug` | private | |
| `SAIN/Classes/BotManager/BotSquads.cs:79` | `BotSquads` | método | `GetSquad` | public | |
| `SAIN/Classes/BotManager/BotSquads.cs:146` | `BotSquads` | método | `RemoveSquad` | private | |
| `SAIN/Classes/BotManager/BotSquads.cs:156` | `BotSquads` | campo | `_squadsToRemove` | private readonly | |
| `SAIN/Classes/BotManager/BotSquads.cs:157` | `BotSquads` | campo | `DebugTimer` | private | |
| `SAIN/Classes/BotManager/MemberInfo.cs:9` | `MemberInfo` | campo | `_squad` | private readonly | |
| `SAIN/Classes/BotManager/MemberInfo.cs:11` | `MemberInfo` | construtor | `MemberInfo` |  | |
| `SAIN/Classes/BotManager/MemberInfo.cs:28` | `MemberInfo` | método | `removeMe` | private | |
| `SAIN/Classes/BotManager/MemberInfo.cs:33` | `MemberInfo` | método | `UpdateDecisions` | private | |
| `SAIN/Classes/BotManager/MemberInfo.cs:43` | `MemberInfo` | método | `UpdatePowerLevel` | public | |
| `SAIN/Classes/BotManager/MemberInfo.cs:52` | `MemberInfo` | método | `UpdateHealth` | private | |
| `SAIN/Classes/BotManager/MemberInfo.cs:57` | `MemberInfo` | campo | `Bot` | public readonly | |
| `SAIN/Classes/BotManager/MemberInfo.cs:58` | `MemberInfo` | campo | `Player` | public readonly | |
| `SAIN/Classes/BotManager/MemberInfo.cs:59` | `MemberInfo` | campo | `ProfileId` | public readonly | |
| `SAIN/Classes/BotManager/MemberInfo.cs:60` | `MemberInfo` | campo | `Nickname` | public readonly | |
| `SAIN/Classes/BotManager/MemberInfo.cs:67` | `MemberInfo` | campo | `HealthStatus` | public | |
| `SAIN/Classes/BotManager/MemberInfo.cs:69` | `MemberInfo` | propriedade | `SoloDecision` | public | |
| `SAIN/Classes/BotManager/MemberInfo.cs:70` | `MemberInfo` | propriedade | `SquadDecision` | public | |
| `SAIN/Classes/BotManager/MemberInfo.cs:71` | `MemberInfo` | propriedade | `SelfDecision` | public | |
| `SAIN/Classes/BotManager/MemberInfo.cs:72` | `MemberInfo` | propriedade | `PowerLevel` | public | |
| `SAIN/Classes/BotManager/MemberInfo.cs:74` | `MemberInfo` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:9` | `SAINWeatherClass` | campo | `WEATHER_VISION_UPDATE_FREQ` | public readonly | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:10` | `SAINWeatherClass` | campo | `WEATHER_RAINSOUND_UPDATE_FREQ` | public readonly | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:12` | `SAINWeatherClass` | propriedade | `VisionDistanceModifier` | public | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:14` | `SAINWeatherClass` | propriedade | `GainSightModifier` | public | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:16` | `SAINWeatherClass` | propriedade | `RainSoundModifierOutdoor` | public | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:17` | `SAINWeatherClass` | propriedade | `RainSoundModifierIndoor` | public | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:19` | `SAINWeatherClass` | propriedade | `Instance` | public static | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:21` | `SAINWeatherClass` | construtor | `SAINWeatherClass` |  | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:27` | `SAINWeatherClass` | método | `Update` | public | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:51` | `SAINWeatherClass` | método | `CalcWeatherVisibility` | private | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:71` | `SAINWeatherClass` | método | `FogModifier` | private | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:79` | `SAINWeatherClass` | método | `RainModifier` | private | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:107` | `SAINWeatherClass` | método | `CloudsModifier` | private | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:134` | `SAINWeatherClass` | campo | `_rainCheckTime` | private | |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:135` | `SAINWeatherClass` | campo | `_weatherCheckTime` | private | |
| `SAIN/Classes/BotManager/Squad.cs:19` | `Squad` | campo | `OnMemberDecisionMade` | public | |
| `SAIN/Classes/BotManager/Squad.cs:21` | `Squad` | campo | `OnMemberHeardEnemy` | public | |
| `SAIN/Classes/BotManager/Squad.cs:23` | `Squad` | campo | `OnSquadEmpty` | public | |
| `SAIN/Classes/BotManager/Squad.cs:25` | `Squad` | campo | `LeaderKilled` | public | |
| `SAIN/Classes/BotManager/Squad.cs:27` | `Squad` | campo | `OnMemberKilled` | public | |
| `SAIN/Classes/BotManager/Squad.cs:29` | `Squad` | campo | `NewLeaderFound` | public | |
| `SAIN/Classes/BotManager/Squad.cs:31` | `Squad` | propriedade | `Members` | public | |
| `SAIN/Classes/BotManager/Squad.cs:32` | `Squad` | propriedade | `MemberInfos` | public | |
| `SAIN/Classes/BotManager/Squad.cs:33` | `Squad` | propriedade | `Id` | public | |
| `SAIN/Classes/BotManager/Squad.cs:34` | `Squad` | propriedade | `GUID` | public | |
| `SAIN/Classes/BotManager/Squad.cs:35` | `Squad` | propriedade | `SquadReady` | public | |
| `SAIN/Classes/BotManager/Squad.cs:36` | `Squad` | propriedade | `SquadPersonality` | public | |
| `SAIN/Classes/BotManager/Squad.cs:37` | `Squad` | propriedade | `SquadPersonalitySettings` | public | |
| `SAIN/Classes/BotManager/Squad.cs:38` | `Squad` | propriedade | `LeaderComponent` | public | |
| `SAIN/Classes/BotManager/Squad.cs:39` | `Squad` | propriedade | `LeaderId` | public | |
| `SAIN/Classes/BotManager/Squad.cs:40` | `Squad` | propriedade | `LeaderPowerLevel` | public | |
| `SAIN/Classes/BotManager/Squad.cs:46` | `Squad` | propriedade | `TimeThatLeaderDied` | public | |
| `SAIN/Classes/BotManager/Squad.cs:52` | `Squad` | propriedade | `Roles` | public | |
| `SAIN/Classes/BotManager/Squad.cs:53` | `Squad` | propriedade | `PlayerPlaceChecks` | public | |
| `SAIN/Classes/BotManager/Squad.cs:76` | `Squad` | construtor | `Squad` |  | |
| `SAIN/Classes/BotManager/Squad.cs:83` | `Squad` | método | `updateSettings` | private | |
| `SAIN/Classes/BotManager/Squad.cs:88` | `Squad` | método | `ReportEnemyPosition` | public | |
| `SAIN/Classes/BotManager/Squad.cs:130` | `Squad` | método | `GetId` | public | |
| `SAIN/Classes/BotManager/Squad.cs:142` | `Squad` | método | `SquadIsSuppressEnemy` | public | |
| `SAIN/Classes/BotManager/Squad.cs:163` | `Squad` | método | `AddPointToSearch` | public | |
| `SAIN/Classes/BotManager/Squad.cs:168` | `Squad` | método | `CheckSoundIsDanger` | private static | |
| `SAIN/Classes/BotManager/Squad.cs:185` | `Squad` | campo | `SOUND_DIST_ALWAYS_DANGER` | private const | |
| `SAIN/Classes/BotManager/Squad.cs:186` | `Squad` | campo | `SOUND_DIST_GUNSHOT_ALWAYS_DANGER` | private const | |
| `SAIN/Classes/BotManager/Squad.cs:188` | `Squad` | método | `AddPlaceForCheck` | private | |
| `SAIN/Classes/BotManager/Squad.cs:223` | `Squad` | método | `AddPointToSearch` | public | |
| `SAIN/Classes/BotManager/Squad.cs:243` | `Squad` | método | `addNewPlaceForCheck` | private | |
| `SAIN/Classes/BotManager/Squad.cs:245` | `Squad` | campo | `navSampleDist` | const | |
| `SAIN/Classes/BotManager/Squad.cs:246` | `Squad` | campo | `dontLerpDist` | const | |
| `SAIN/Classes/BotManager/Squad.cs:285` | `Squad` | método | `findNavMesh` | private | |
| `SAIN/Classes/BotManager/Squad.cs:296` | `Squad` | método | `canPathToPoint` | private | |
| `SAIN/Classes/BotManager/Squad.cs:303` | `Squad` | método | `calcGoalForBot` | private | |
| `SAIN/Classes/BotManager/Squad.cs:318` | `Squad` | método | `AddOrUpdatePlaceForPlayer` | private | |
| `SAIN/Classes/BotManager/Squad.cs:332` | `Squad` | método | `clearPlayerPlace` | private | |
| `SAIN/Classes/BotManager/Squad.cs:364` | `Squad` | método | `MemberHasDecision` | public | |
| `SAIN/Classes/BotManager/Squad.cs:383` | `Squad` | método | `MemberHasDecision` | public | |
| `SAIN/Classes/BotManager/Squad.cs:402` | `Squad` | método | `MemberHasDecision` | public | |
| `SAIN/Classes/BotManager/Squad.cs:421` | `Squad` | método | `getSquadPersonality` | private | |
| `SAIN/Classes/BotManager/Squad.cs:427` | `Squad` | método | `Update` | public | |
| `SAIN/Classes/BotManager/Squad.cs:476` | `Squad` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Squad.cs:496` | `Squad` | método | `isInCommunicationRange` | private | |
| `SAIN/Classes/BotManager/Squad.cs:512` | `Squad` | método | `UpdateSharedEnemyStatus` | public | |
| `SAIN/Classes/BotManager/Squad.cs:559` | `Squad` | método | `memberWasKilled` | private | |
| `SAIN/Classes/BotManager/Squad.cs:598` | `Squad` | método | `MemberExtracted` | public | |
| `SAIN/Classes/BotManager/Squad.cs:610` | `Squad` | método | `findSquadLeader` | private | |
| `SAIN/Classes/BotManager/Squad.cs:644` | `Squad` | método | `assignSquadLeader` | private | |
| `SAIN/Classes/BotManager/Squad.cs:673` | `Squad` | método | `AddMember` | public | |
| `SAIN/Classes/BotManager/Squad.cs:715` | `Squad` | método | `memberMadeDecision` | private | |
| `SAIN/Classes/BotManager/Squad.cs:720` | `Squad` | método | `RemoveMember` | public | |
| `SAIN/Classes/BotManager/Squad.cs:725` | `Squad` | método | `RemoveMember` | public | |
| `SAIN/Classes/BotManager/Squad.cs:772` | `Squad` | método | `removeMember` | private | |
| `SAIN/Classes/BotManager/Squad.cs:786` | `Squad` | campo | `_botsGroup` | private | |
| `SAIN/Classes/BotManager/Squad.cs:788` | `Squad` | campo | `_recheckSquadTime` | private | |
| `SAIN/Classes/BotManager/Squad.cs:789` | `Squad` | campo | `_checkSquadTime` | private | |
| `SAIN/Classes/BotManager/Squad.cs:790` | `Squad` | campo | `_maxReportActionRangeSqr` | private | |
| `SAIN/Classes/BotManager/Squad.cs:791` | `Squad` | campo | `LEADER_KILL_COOLDOWN` | public const | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:11` | `SquadPersonalityManager` | método | `GetSquadPersonality` | public static | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:20` | `SquadPersonalityManager` | método | `GetMemberPersonalities` | private static | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:51` | `SquadPersonalityManager` | método | `GetMostFrequentPersonality` | private static | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:68` | `SquadPersonalityManager` | método | `PickSquadPersonality` | private static | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:98` | `SquadPersonalityManager` | método | `GetSquadSettings` | private static | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:119` | `SquadPersonalityManager` | método | `CreateSettings` | private static | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:139` | `SquadPersonalityManager` | campo | `MemberPersonalities` | private static readonly | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:140` | `SquadPersonalityManager` | campo | `PersonalityCounts` | private static readonly | |
| `SAIN/Classes/BotManager/SquadPersonalityManager.cs:141` | `SquadPersonalityManager` | campo | `SquadSettings` | private static readonly | |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:5` | `SquadPersonalitySettings` | campo | `VocalizationLevel` | public | |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:6` | `SquadPersonalitySettings` | campo | `CoordinationLevel` | public | |
| `SAIN/Classes/BotManager/SquadPersonalitySettings.cs:7` | `SquadPersonalitySettings` | campo | `AggressionLevel` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:11` | `TimeClass` | campo | `TIME_CALC_FREQ` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:13` | `TimeClass` | campo | `OnTimeUpdated` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:15` | `TimeClass` | propriedade | `VisibilityRatio` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:16` | `TimeClass` | propriedade | `DateTime` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:17` | `TimeClass` | propriedade | `TimeVisionDistanceModifier` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:18` | `TimeClass` | propriedade | `TimeGainSightModifier` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:19` | `TimeClass` | propriedade | `TimeOfDay` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:21` | `TimeClass` | construtor | `TimeClass` |  | |
| `SAIN/Classes/BotManager/TimeClass.cs:24` | `TimeClass` | método | `Update` | public | |
| `SAIN/Classes/BotManager/TimeClass.cs:63` | `TimeClass` | método | `calcTime` | private static | |
| `SAIN/Classes/BotManager/TimeClass.cs:68` | `TimeClass` | método | `getModifier` | private static | |
| `SAIN/Classes/BotManager/TimeClass.cs:102` | `TimeClass` | método | `getTimeEnum` | private static | |
| `SAIN/Classes/BotManager/TimeClass.cs:120` | `TimeClass` | campo | `_visUpdateTime` | private | |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:7` | `BotJobsClass` | propriedade | `PlayerDistancesJob` | public | |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:8` | `BotJobsClass` | propriedade | `VisionJob` | public | |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:9` | `BotJobsClass` | propriedade | `EnemyPlaceJob` | public | |
| `SAIN/Classes/BotManager/Jobs/BotJobsClass.cs:11` | `BotJobsClass` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:14` | `PlayerTickData` | campo | `currentOwner` | public readonly | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:15` | `PlayerTickData` | campo | `OwnerProfileId` | public readonly | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:16` | `PlayerTickData` | campo | `OwnerViewPosition` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:17` | `PlayerTickData` | campo | `OwnerPosition` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:18` | `PlayerTickData` | campo | `OwnerLookDirection` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:20` | `PlayerTickData` | campo | `OtherPlayerData` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:21` | `PlayerTickData` | campo | `OtherPlayerDirectionData` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:23` | `PlayerTickData` | método | `Prepare` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:40` | `PlayerTickData` | método | `Execute` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:51` | `PlayerTickData` | método | `ReadData` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:65` | `PlayerTickJob` | campo | `Input` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:68` | `PlayerTickJob` | campo | `Output` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:70` | `PlayerTickJob` | método | `Execute` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:77` | `PlayerTickJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:93` | `DirectionDataJob` | campo | `_PlayerTickJobHandle` | private | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:94` | `DirectionDataJob` | campo | `_PlayerTickJob` | private | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:95` | `DirectionDataJob` | campo | `_playerTickData` | private readonly | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:97` | `DirectionDataJob` | construtor | `DirectionDataJob` |  | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:103` | `DirectionDataJob` | método | `DirectionDataJobLoop` | private | |
| `SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs:162` | `DirectionDataJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:16` | `EnemyPathVisibilityRaycastJob` | construtor | `EnemyPathVisibilityRaycastJob` |  | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:22` | `EnemyPathVisibilityRaycastJob` | método | `updateSettings` | private static | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:27` | `EnemyPathVisibilityRaycastJob` | campo | `VisionJobs` | protected readonly | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:28` | `EnemyPathVisibilityRaycastJob` | campo | `ShootJobs` | protected readonly | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:29` | `EnemyPathVisibilityRaycastJob` | campo | `queryParams` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:31` | `EnemyPathVisibilityRaycastJob` | campo | `_commandsPerJob` | private static | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:33` | `EnemyPathVisibilityRaycastJob` | construtor | `EnemyPathVisibilityRaycastJob` |  | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:42` | `EnemyPathVisibilityRaycastJob` | método | `PrimaryFunction` | protected override | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:63` | `EnemyPathVisibilityRaycastJob` | método | `ScheduleJobs` | private static | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:73` | `EnemyPathVisibilityRaycastJob` | método | `CreateJobs` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:115` | `EnemyPathVisibilityRaycastJob` | método | `ScheduleShootCommands` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:170` | `EnemyPathVisibilityRaycastJob` | método | `CheckVisionCommandsTest` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:220` | `EnemyPathVisibilityRaycastJob` | método | `ReadResults` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:265` | `EnemyPathVisibilityRaycastJob` | método | `CalcEnemyPaths` | private static | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:281` | `EnemyPathVisibilityRaycastJob` | método | `CanProceed` | protected override | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:287` | `EnemyPathVisibilityRaycastJob` | método | `LoopCondition` | protected override | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:292` | `EnemyPathVisibilityRaycastJob` | método | `Stop` | public override | |
| `SAIN/Classes/BotManager/Jobs/EnemyPathVisibilityRaycastJob.cs:298` | `EnemyPathVisibilityRaycastJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:15` | `CalcEnemyPlaceJob` | campo | `PlacePositions` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:18` | `CalcEnemyPlaceJob` | campo | `BotPositions` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:21` | `CalcEnemyPlaceJob` | campo | `EnemyPositions` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:24` | `CalcEnemyPlaceJob` | campo | `PlaceDistancesToBot` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:27` | `CalcEnemyPlaceJob` | campo | `PlaceDistancesToEnemy` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:29` | `CalcEnemyPlaceJob` | método | `Execute` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:38` | `CalcEnemyPlaceJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:67` | `EnemyPlaceRaycastJob` | construtor | `EnemyPlaceRaycastJob` |  | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:73` | `EnemyPlaceRaycastJob` | campo | `EnemyPlaceJobHandle` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:74` | `EnemyPlaceRaycastJob` | campo | `EnemyPlaceJob` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:75` | `EnemyPlaceRaycastJob` | campo | `PlacesToCheck` | private readonly | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:77` | `EnemyPlaceRaycastJob` | método | `EnemyPlaceJobLoop` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:212` | `EnemyPlaceRaycastJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:236` | `EnemyPlaceRaycastJob` | campo | `_hits` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:237` | `EnemyPlaceRaycastJob` | campo | `_commands` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:238` | `EnemyPlaceRaycastJob` | campo | `RaycastJobHandle` | private | |
| `SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs:240` | `EnemyPlaceRaycastJob` | campo | `Mask` | private readonly | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:14` | `FlashlightRaycastJob` | campo | `LaserTraceDistance` | private const | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:16` | `FlashlightRaycastJob` | campo | `Wide_FlashLightBeamAngle` | private const | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:17` | `FlashlightRaycastJob` | campo | `Wide_FlashlightBeamPointCount` | private const | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:18` | `FlashlightRaycastJob` | campo | `Wide_FlashlightTraceDistance` | private const | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:20` | `FlashlightRaycastJob` | campo | `Tight_FlashLightBeamAngle` | private const | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:21` | `FlashlightRaycastJob` | campo | `Tight_FlashlightBeamPointCount` | private const | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:22` | `FlashlightRaycastJob` | campo | `Tight_FlashlightTraceDistance` | private const | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:24` | `FlashlightRaycastJob` | construtor | `FlashlightRaycastJob` |  | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:31` | `FlashlightRaycastJob` | campo | `RaycastJobs` | protected readonly | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:32` | `FlashlightRaycastJob` | campo | `_rotationsList_Wide` | protected readonly | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:33` | `FlashlightRaycastJob` | campo | `_rotationsList_Tight` | protected readonly | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:35` | `FlashlightRaycastJob` | método | `PrimaryFunction` | protected override | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:58` | `FlashlightRaycastJob` | método | `CreateFlashlightJobs` | private | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:93` | `FlashlightRaycastJob` | método | `ReadFlashlightJobData` | private | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:126` | `FlashlightRaycastJob` | método | `CreateLightDetectionJobs` | private | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:159` | `FlashlightRaycastJob` | método | `ReadLightDetectionJobData` | private | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:185` | `FlashlightRaycastJob` | campo | `_directionsList` | private readonly | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:187` | `FlashlightRaycastJob` | método | `ScheduleJobs` | private | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:202` | `FlashlightRaycastJob` | método | `GenerateRandomYawPitchRotationsNonAlloc` | public static | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:214` | `FlashlightRaycastJob` | método | `CreateFlashlightBeam` | private static | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:227` | `FlashlightRaycastJob` | método | `GenerateRandomDirections` | protected static | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:237` | `FlashlightRaycastJob` | método | `CanProceed` | protected override | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:243` | `FlashlightRaycastJob` | método | `LoopCondition` | protected override | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:248` | `FlashlightRaycastJob` | método | `Stop` | public override | |
| `SAIN/Classes/BotManager/Jobs/FlashlightRaycastJob.cs:254` | `FlashlightRaycastJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:10` | `JobManager` | construtor | `JobManager` |  | |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:17` | `JobManager` | método | `Start` | public | |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:25` | `JobManager` | método | `Stop` | public | |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:30` | `JobManager` | campo | `Jobs` | public readonly | |
| `SAIN/Classes/BotManager/Jobs/JobManager.cs:32` | `JobManager` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:15` | `RandomVisiblePointGeneratorJob` | construtor | `RandomVisiblePointGeneratorJob` |  | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:21` | `RandomVisiblePointGeneratorJob` | campo | `RaycastJobs` | protected readonly | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:23` | `RandomVisiblePointGeneratorJob` | método | `PrimaryFunction` | protected override | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:99` | `RandomVisiblePointGeneratorJob` | método | `ScheduleJobs` | private | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:107` | `RandomVisiblePointGeneratorJob` | método | `GenerateRandomDirections` | protected static | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:117` | `RandomVisiblePointGeneratorJob` | método | `AwaitCompletion` | private | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:121` | `RandomVisiblePointGeneratorJob` | campo | `MaxFramesToWait` | const | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:142` | `RandomVisiblePointGeneratorJob` | método | `CanProceed` | protected override | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:148` | `RandomVisiblePointGeneratorJob` | método | `LoopCondition` | protected override | |
| `SAIN/Classes/BotManager/Jobs/RandomVisiblePointGeneratorJob.cs:153` | `RandomVisiblePointGeneratorJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:15` | `VisionRaycastJob` | campo | `_losParams` | private static readonly | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:16` | `VisionRaycastJob` | campo | `_visParams` | private static readonly | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:17` | `VisionRaycastJob` | campo | `_shootParams` | private static readonly | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:19` | `VisionRaycastJob` | campo | `VISION_UPDATE_INTERVAL` | private const | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:20` | `VisionRaycastJob` | campo | `VISION_JOB_INTERVAL` | private const | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:21` | `VisionRaycastJob` | campo | `RAYCAST_CHECKS` | private const | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:23` | `VisionRaycastJob` | campo | `_disposed` | private | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:24` | `VisionRaycastJob` | campo | `_enemies` | private readonly | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:25` | `VisionRaycastJob` | campo | `_colliderTypes` | private readonly | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:26` | `VisionRaycastJob` | campo | `_castPoints` | private readonly | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:28` | `VisionRaycastJob` | construtor | `VisionRaycastJob` |  | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:35` | `VisionRaycastJob` | método | `EnemyVisionJob` | private | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:71` | `VisionRaycastJob` | método | `UpdateEFTVision` | private | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:104` | `VisionRaycastJob` | método | `Dispose` | public | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:123` | `VisionRaycastJob` | campo | `_handle` | private | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:125` | `VisionRaycastJob` | método | `CreateCommands` | private | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:132` | `VisionRaycastJob` | campo | `MinDist` | const | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:133` | `VisionRaycastJob` | campo | `Padding` | const | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:172` | `VisionRaycastJob` | método | `AnalyzeHits` | private | |
| `SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:210` | `VisionRaycastJob` | método | `FindEnemies` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:12` | `CoverAnalyzer` | método | `CheckCreateNewCoverPoint` | public | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:38` | `CoverAnalyzer` | método | `RecheckCoverPoint` | public | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:60` | `CoverAnalyzer` | método | `FindNavMesh` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:104` | `CoverAnalyzer` | método | `CheckColliderForCover` | private | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:139` | `CoverAnalyzer` | método | `CheckCoverDirectionvsTargetDirection` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:150` | `CoverAnalyzer` | método | `checkDistToTarget` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:155` | `CoverAnalyzer` | método | `CheckPath` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:176` | `CoverAnalyzer` | método | `checkPathToEnemy` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:178` | `CoverAnalyzer` | campo | `PATH_NODE_MIN_DIST_SQR` | const | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:190` | `CoverAnalyzer` | método | `IsPositionNearLineSegment` | public static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:210` | `CoverAnalyzer` | método | `checkPositionVsOtherBots` | private | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:240` | `CoverAnalyzer` | método | `checkIfPlayerCollidersNear` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:282` | `CoverAnalyzer` | campo | `_playerColliderArray` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:284` | `CoverAnalyzer` | método | `isDistanceTooClose` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:286` | `CoverAnalyzer` | campo | `DistanceToBotCoverThresh` | const | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:287` | `CoverAnalyzer` | campo | `distSqr` | const | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:292` | `CoverAnalyzer` | método | `CheckLineOfSightToTarget` | private static | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:294` | `CoverAnalyzer` | campo | `RANDOM_SPHERE_RADIUS` | const | |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:295` | `CoverAnalyzer` | campo | `RAY_MAX_DISTANCE` | const | |
| `SAIN/Classes/Coverfinder/CoverData.cs:9` | `CoverData` | propriedade | `Position` | public | |
| `SAIN/Classes/Coverfinder/CoverData.cs:10` | `CoverData` | propriedade | `TimeLastUpdated` | public | |
| `SAIN/Classes/Coverfinder/CoverData.cs:11` | `CoverData` | propriedade | `ProtectionDirection` | public | |
| `SAIN/Classes/Coverfinder/CoverData.cs:12` | `CoverData` | propriedade | `BotDistance` | public | |
| `SAIN/Classes/Coverfinder/CoverData.cs:13` | `CoverData` | propriedade | `IsBad` | public | |
| `SAIN/Classes/Coverfinder/CoverData.cs:14` | `CoverData` | propriedade | `PathLengthStatus` | public | |
| `SAIN/Classes/Coverfinder/CoverData.cs:15` | `CoverData` | propriedade | `StraightLengthStatus` | public | |
| `SAIN/Classes/Coverfinder/CoverData.cs:16` | `CoverData` | propriedade | `DirectionData` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:5` | `CoverHitCounts` | método | `Reset` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:16` | `CoverHitCounts` | campo | `Spotted` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:17` | `CoverHitCounts` | campo | `TimeSpotted` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:19` | `CoverHitCounts` | campo | `TimeLastHit` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:21` | `CoverHitCounts` | campo | `Total` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:22` | `CoverHitCounts` | campo | `Unknown` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:23` | `CoverHitCounts` | campo | `ThirdParty` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:24` | `CoverHitCounts` | campo | `CantSee` | public | |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:25` | `CoverHitCounts` | campo | `Legs` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:16` | `CoverPointClass` | construtor | `CoverPointClass` |  | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:33` | `CoverPointClass` | campo | `OnPositionUpdated` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:35` | `CoverPointClass` | propriedade | `Collider` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:36` | `CoverPointClass` | propriedade | `ColliderPosition` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:37` | `CoverPointClass` | propriedade | `Id` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:38` | `CoverPointClass` | propriedade | `Height` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:39` | `CoverPointClass` | propriedade | `Value` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:41` | `CoverPointClass` | propriedade | `IsInUse` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:42` | `CoverPointClass` | propriedade | `ProtectionDirection` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:43` | `CoverPointClass` | propriedade | `TimeLastUpdated` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:69` | `CoverPointClass` | campo | `_position` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:71` | `CoverPointClass` | campo | `_count` | private static | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:76` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_TOTAL` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:77` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_THIRDPARTY` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:78` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_CANTSEE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:79` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_LEGS` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:80` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_UNKNOWN` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:81` | `CoverPointBotDataClass` | campo | `HITINCOVER_MAX_DAMAGE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:82` | `CoverPointBotDataClass` | campo | `HITINCOVER_MIN_DAMAGE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:83` | `CoverPointBotDataClass` | campo | `HITINCOVER_DAMAGE_COEF` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:84` | `CoverPointBotDataClass` | campo | `DIST_COVER_INCOVER` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:85` | `CoverPointBotDataClass` | campo | `DIST_COVER_INCOVER_STAY` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:86` | `CoverPointBotDataClass` | campo | `DIST_COVER_CLOSE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:87` | `CoverPointBotDataClass` | campo | `DIST_COVER_MID` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:89` | `CoverPointBotDataClass` | propriedade | `CoverPoint` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:97` | `CoverPointBotDataClass` | propriedade | `BotDistance` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:99` | `CoverPointBotDataClass` | método | `SetInUse` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:146` | `CoverPointBotDataClass` | campo | `_straightDistStatus` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:162` | `CoverPointBotDataClass` | campo | `_pathLengthStatus` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:179` | `CoverPointBotDataClass` | propriedade | `LastHitInCoverTime` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:181` | `CoverPointBotDataClass` | método | `GetHit` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:231` | `CoverPointBotDataClass` | método | `ResetGetHit` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:236` | `CoverPointBotDataClass` | construtor | `CoverPointBotDataClass` |  | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:243` | `CoverPointBotDataClass` | propriedade | `PathData` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:245` | `CoverPointBotDataClass` | propriedade | `_hitsInCover` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:247` | `CoverPointBotDataClass` | método | `CheckStatus` | private static | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:267` | `CoverPointBotDataClass` | método | `CheckSpotted` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:304` | `CoverPointBotDataClass` | método | `CalcHitCount` | private static | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:326` | `CoverPointBotDataClass` | campo | `Bot` | private readonly | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:331` | `CoverPoint` | campo | `OnPositionUpdated` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:333` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_TOTAL` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:334` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_THIRDPARTY` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:335` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_CANTSEE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:336` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_LEGS` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:337` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_UNKNOWN` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:338` | `CoverPoint` | campo | `HITINCOVER_MAX_DAMAGE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:339` | `CoverPoint` | campo | `HITINCOVER_MIN_DAMAGE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:340` | `CoverPoint` | campo | `HITINCOVER_DAMAGE_COEF` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:341` | `CoverPoint` | campo | `CHECKDIST_MAX_DIST` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:342` | `CoverPoint` | campo | `CHECKDIST_MIN_DIST` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:343` | `CoverPoint` | campo | `CHECKDIST_MAX_DELAY` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:344` | `CoverPoint` | campo | `CHECKDIST_MIN_DELAY` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:345` | `CoverPoint` | campo | `DIST_COVER_INCOVER` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:346` | `CoverPoint` | campo | `DIST_COVER_INCOVER_STAY` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:347` | `CoverPoint` | campo | `DIST_COVER_CLOSE` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:348` | `CoverPoint` | campo | `DIST_COVER_MID` | private const | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:350` | `CoverPoint` | propriedade | `CoverData` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:368` | `CoverPoint` | propriedade | `DistanceToBot` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:370` | `CoverPoint` | método | `GetDistance` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:375` | `CoverPoint` | método | `GetDistanceSqr` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:417` | `CoverPoint` | método | `GetStraightDistanceStatus` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:430` | `CoverPoint` | método | `UpdateDist` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:465` | `CoverPoint` | propriedade | `Collider` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:466` | `CoverPoint` | propriedade | `LastHitInCoverTime` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:472` | `CoverPoint` | método | `ShallUpdate` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:491` | `CoverPoint` | campo | `_lastCheckedProfileId` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:502` | `CoverPoint` | método | `GetHit` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:554` | `CoverPoint` | método | `ResetGetHit` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:559` | `CoverPoint` | construtor | `CoverPoint` |  | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:575` | `CoverPoint` | propriedade | `HardData` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:577` | `CoverPoint` | propriedade | `PathData` | public | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:579` | `CoverPoint` | propriedade | `_hitsInCover` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:581` | `CoverPoint` | método | `updateDirAndPos` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:590` | `CoverPoint` | método | `checkStatus` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:610` | `CoverPoint` | método | `checkSpotted` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:647` | `CoverPoint` | método | `calcHitCount` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:669` | `CoverPoint` | método | `calcMagnitudeDelay` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:689` | `CoverPoint` | campo | `_nextGetDistTime` | private | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:690` | `CoverPoint` | campo | `_count` | private static | |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:691` | `CoverPoint` | campo | `Bot` | private readonly | |
| `SAIN/Classes/Coverfinder/PathData.cs:8` | `PathData` | propriedade | `Path` | public | |
| `SAIN/Classes/Coverfinder/PathData.cs:9` | `PathData` | propriedade | `PathLength` | public | |
| `SAIN/Classes/Coverfinder/PathData.cs:10` | `PathData` | propriedade | `RoundedPathLength` | public | |
| `SAIN/Classes/Coverfinder/PathData.cs:16` | `PathData` | propriedade | `TimeLastUpdated` | public | |
| `SAIN/Classes/Coverfinder/PathData.cs:18` | `PathData` | método | `CalcPath` | public | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:7` | `SainBotColliderData` | campo | `Collider` | public | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:8` | `SainBotColliderData` | campo | `CoverPoint` | public | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:9` | `SainBotColliderData` | campo | `SqrMagnitude` | public | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:11` | `SainBotColliderData` | campo | `operator` | public static | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:21` | `SainBotColliderData` | campo | `operator` | public static | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:31` | `SainBotColliderData` | campo | `operator` | public static | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:41` | `SainBotColliderData` | método | `Equals` | public override | |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:54` | `SainBotColliderData` | método | `GetHashCode` | public override | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:8` | `SainBotCoverData` | propriedade | `CoverPoints` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:9` | `SainBotCoverData` | propriedade | `ValidCollidersList` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:11` | `SainBotCoverData` | campo | `PRELLOCATED_SIZE` | private const | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:12` | `SainBotCoverData` | campo | `_preAllocatedColliderArray` | private readonly | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:13` | `SainBotCoverData` | campo | `validCollidersHashSet` | private readonly | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:18` | `SainBotCoverData` | método | `OverlapBoxAndFilter` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:41` | `SainBotCoverData` | método | `HandleLists` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:43` | `SainBotCoverData` | campo | `MIN_COLLIDERS` | const | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:44` | `SainBotCoverData` | campo | `MAX_DISTANCE` | const | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:52` | `SainBotCoverData` | método | `UpdateColliderDistances` | private static | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:69` | `SainBotCoverData` | método | `ClearCollidersOverDistance` | public static | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:88` | `SainBotCoverData` | método | `SortCollidersByDistance` | public static | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:93` | `SainBotCoverData` | método | `ClearColliderArray` | private static | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:101` | `SainBotCoverData` | método | `Filter` | private static | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:147` | `SainBotCoverData` | campo | `_excludedColliderNames` | private static readonly | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:168` | `BotColliderQueryParams` | campo | `halfExtents` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:169` | `BotColliderQueryParams` | campo | `origin` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:170` | `BotColliderQueryParams` | campo | `mask` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:171` | `BotColliderQueryParams` | campo | `minColliderSize` | public | |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:172` | `BotColliderQueryParams` | campo | `maxColliderSize` | public | |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:7` | `SpottedCoverPoint` | campo | `SPOTTED_PERIOD` | public const | |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:9` | `SpottedCoverPoint` | método | `TooClose` | public | |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:14` | `SpottedCoverPoint` | propriedade | `CoverPoint` | public | |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:15` | `SpottedCoverPoint` | propriedade | `TimeCreated` | public | |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:21` | `SpottedCoverPoint` | campo | `ExpireTime` | private readonly | |
| `SAIN/Classes/Player/AIDataBase.cs:7` | `AIDataBase` | construtor | `AIDataBase` |  | |
| `SAIN/Classes/Player/AIDataBase.cs:12` | `AIDataBase` | campo | `AIData` | protected readonly | |
| `SAIN/Classes/Player/AISoundData.cs:9` | `AISoundData` | campo | `Reported` | public | |
| `SAIN/Classes/Player/AISoundData.cs:10` | `AISoundData` | campo | `Sound` | public readonly | |
| `SAIN/Classes/Player/AISoundData.cs:11` | `AISoundData` | campo | `Bot` | public readonly | |
| `SAIN/Classes/Player/AISoundData.cs:12` | `AISoundData` | campo | `Enemy` | public readonly | |
| `SAIN/Classes/Player/AISoundData.cs:13` | `AISoundData` | campo | `PlayerDistance` | public readonly | |
| `SAIN/Classes/Player/AISoundData.cs:14` | `AISoundData` | campo | `SoundTravelTime` | public readonly | |
| `SAIN/Classes/Player/AISoundData.cs:55` | `AISoundData` | método | `CanReport` | public readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:11` | `BodyPartsClass` | propriedade | `Parts` | public | |
| `SAIN/Classes/Player/BodyPartsClass.cs:13` | `BodyPartsClass` | propriedade | `PartsArray` | public | |
| `SAIN/Classes/Player/BodyPartsClass.cs:15` | `BodyPartsClass` | construtor | `BodyPartsClass` |  | |
| `SAIN/Classes/Player/BodyPartsClass.cs:22` | `BodyPartsClass` | método | `createParts` | private | |
| `SAIN/Classes/Player/BodyPartsClass.cs:40` | `BodyPartsClass` | método | `getTransform` | private | |
| `SAIN/Classes/Player/BodyPartsClass.cs:67` | `BodyPartsClass` | método | `createPart` | private | |
| `SAIN/Classes/Player/BodyPartsClass.cs:88` | `BodyPartsClass` | método | `getColliders` | private | |
| `SAIN/Classes/Player/BodyPartsClass.cs:142` | `PartToBoneTypes` | campo | `_headParts` | private static readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:152` | `PartToBoneTypes` | campo | `_upperBodyParts` | private static readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:160` | `PartToBoneTypes` | campo | `_lowerBodyParts` | private static readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:169` | `PartToBoneTypes` | campo | `_leftArmParts` | private static readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:175` | `PartToBoneTypes` | campo | `_rightArmParts` | private static readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:181` | `PartToBoneTypes` | campo | `_leftLegParts` | private static readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:183` | `PartToBoneTypes` | campo | `_rightLegParts` | private static readonly | |
| `SAIN/Classes/Player/BodyPartsClass.cs:189` | `PartToBoneTypes` | campo | `PartsToCollidersTypes` | public static readonly | |
| `SAIN/Classes/Player/FlashLightClass.cs:13` | `FlashLightClass` | campo | `OnLightToggle` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:15` | `FlashLightClass` | campo | `OnLaserToggle` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:17` | `FlashLightClass` | propriedade | `TacticalDevices` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:19` | `FlashLightClass` | propriedade | `UsingLight` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:20` | `FlashLightClass` | propriedade | `UsingLaser` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:52` | `FlashLightClass` | propriedade | `LightDetection` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:54` | `FlashLightClass` | método | `Update` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:56` | `FlashLightClass` | método | `CheckDevice` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:75` | `FlashLightClass` | método | `CheckUsingLightModes` | private | |
| `SAIN/Classes/Player/FlashLightClass.cs:179` | `FlashLightClass` | propriedade | `ActiveModes` | public | |
| `SAIN/Classes/Player/FlashLightClass.cs:181` | `FlashLightClass` | campo | `_tacticalModesField` | private static readonly | |
| `SAIN/Classes/Player/LightDetectionClass.cs:10` | `LightDetectionClass` | propriedade | `LightPoints` | public | |
| `SAIN/Classes/Player/LightDetectionClass.cs:12` | `LightDetectionClass` | método | `CheckIsBeamVisible` | public | |
| `SAIN/Classes/Player/LightDetectionClass.cs:26` | `LightDetectionClass` | método | `TryToInvestigate` | public | |
| `SAIN/Classes/Player/LightDetectionClass.cs:47` | `LightDetectionClass` | método | `EstimatePosition` | public static | |
| `SAIN/Classes/Player/OtherPlayersData.cs:8` | `OtherPlayersData` | propriedade | `DataDictionary` | public | |
| `SAIN/Classes/Player/OtherPlayersData.cs:9` | `OtherPlayersData` | propriedade | `DataHashSet` | public | |
| `SAIN/Classes/Player/OtherPlayersData.cs:10` | `OtherPlayersData` | propriedade | `DataList` | public | |
| `SAIN/Classes/Player/OtherPlayersData.cs:12` | `OtherPlayersData` | construtor | `OtherPlayersData` |  | |
| `SAIN/Classes/Player/OtherPlayersData.cs:33` | `OtherPlayersData` | método | `Dispose` | public override | |
| `SAIN/Classes/Player/OtherPlayersData.cs:51` | `OtherPlayersData` | método | `PlayerAdded` | private | |
| `SAIN/Classes/Player/OtherPlayersData.cs:87` | `OtherPlayersData` | método | `PlayerRemoved` | private | |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:7` | `PlayerAISoundPlayer` | propriedade | `SoundMakerStarted` | public | |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:9` | `PlayerAISoundPlayer` | construtor | `PlayerAISoundPlayer` |  | |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:16` | `PlayerAISoundPlayer` | campo | `_startPlaySoundsTime` | private | |
| `SAIN/Classes/Player/PlayerAISoundPlayer.cs:18` | `PlayerAISoundPlayer` | método | `ShallPlayAISound` | public | |
| `SAIN/Classes/Player/PlayerComponentBase.cs:11` | `PlayerComponentBase` | propriedade | `PlayerComponent` | public | |
| `SAIN/Classes/Player/PlayerComponentBase.cs:33` | `PlayerComponentBase` | método | `Dispose` | public virtual | |
| `SAIN/Classes/Player/PlayerData.cs:12` | `OtherPlayerData` | campo | `ProfileId` | public readonly | |
| `SAIN/Classes/Player/PlayerData.cs:13` | `OtherPlayerData` | campo | `OtherPlayerComponent` | public readonly | |
| `SAIN/Classes/Player/PlayerData.cs:14` | `OtherPlayerData` | propriedade | `DistanceData` | public | |
| `SAIN/Classes/Player/PlayerData.cs:15` | `OtherPlayerData` | propriedade | `LoSData` | public | |
| `SAIN/Classes/Player/PlayerData.cs:27` | `OtherPlayerData` | método | `Dispose` | public | |
| `SAIN/Classes/Player/PlayerData.cs:35` | `OtherPlayerLoSData` | propriedade | `RaycastCommands` | public | |
| `SAIN/Classes/Player/PlayerData.cs:36` | `OtherPlayerLoSData` | propriedade | `RaycastHits` | public | |
| `SAIN/Classes/Player/PlayerData.cs:37` | `OtherPlayerLoSData` | propriedade | `RaycastArray` | public | |
| `SAIN/Classes/Player/PlayerData.cs:38` | `OtherPlayerLoSData` | propriedade | `BodyPartColliders` | public | |
| `SAIN/Classes/Player/PlayerData.cs:40` | `OtherPlayerLoSData` | construtor | `OtherPlayerLoSData` |  | |
| `SAIN/Classes/Player/PlayerData.cs:80` | `OtherPlayerLoSData` | método | `ScheduleRaycasts` | public | |
| `SAIN/Classes/Player/PlayerData.cs:95` | `OtherPlayerLoSData` | método | `ReadLoSRaycastResults` | public | |
| `SAIN/Classes/Player/PlayerData.cs:110` | `OtherPlayerLoSData` | método | `ReadVisionRaycastResults` | public | |
| `SAIN/Classes/Player/PlayerData.cs:125` | `OtherPlayerLoSData` | método | `ReadShootRaycastResults` | public | |
| `SAIN/Classes/Player/PlayerData.cs:140` | `OtherPlayerLoSData` | método | `Dispose` | public | |
| `SAIN/Classes/Player/PlayerData.cs:152` | `OtherPlayerLoSData` | campo | `_bodyPartColliders` | private static | |
| `SAIN/Classes/Player/PlayerData.cs:153` | `OtherPlayerLoSData` | campo | `_bodyPartColliderTypes` | private static | |
| `SAIN/Classes/Player/PlayerData.cs:158` | `BodyColliderLoSData` | campo | `BodyPartColliderType` | public | |
| `SAIN/Classes/Player/PlayerData.cs:159` | `BodyColliderLoSData` | campo | `PartType` | public | |
| `SAIN/Classes/Player/PlayerData.cs:160` | `BodyColliderLoSData` | campo | `TimeLastLineofSightSuccess` | public | |
| `SAIN/Classes/Player/PlayerData.cs:161` | `BodyColliderLoSData` | campo | `TimeLastVisibleSuccess` | public | |
| `SAIN/Classes/Player/PlayerData.cs:162` | `BodyColliderLoSData` | campo | `TimeLastCanShootSuccess` | public | |
| `SAIN/Classes/Player/PlayerData.cs:163` | `BodyColliderLoSData` | campo | `LastSuccessCastPoint` | public | |
| `SAIN/Classes/Player/PlayerLocationClass.cs:7` | `PlayerLocationClass` | propriedade | `BunkerDepth` | public | |
| `SAIN/Classes/Player/PlayerLocationClass.cs:8` | `PlayerLocationClass` | propriedade | `InBunker` | public | |
| `SAIN/Classes/Player/PlayerLocationClass.cs:10` | `PlayerLocationClass` | construtor | `PlayerLocationClass` |  | |
| `SAIN/Classes/Player/PlayerLocationClass.cs:13` | `PlayerLocationClass` | método | `UpdateEnvironment` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:21` | `PlayerMovementController` | propriedade | `TurnData` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:23` | `PlayerMovementController` | método | `UpdateTurnSettings` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:33` | `PlayerMovementController` | método | `UpdateBotTurnData` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:38` | `PlayerMovementController` | método | `RotatePlayer` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:50` | `PlayerMovementController` | método | `UpdateRandomSway` | private | |
| `SAIN/Classes/Player/PlayerMovementController.cs:67` | `PlayerMovementController` | método | `SetPlayerSpeed` | private | |
| `SAIN/Classes/Player/PlayerMovementController.cs:69` | `PlayerMovementController` | campo | `SLOW_COEF` | const | |
| `SAIN/Classes/Player/PlayerMovementController.cs:86` | `PlayerMovementController` | método | `ChangeSpeed` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:94` | `PlayerMovementController` | método | `CheckCanSprintByDistanceRemaining` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:112` | `PlayerMovementController` | método | `SetWantToSprint` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:117` | `PlayerMovementController` | campo | `_wantToSprint` | private | |
| `SAIN/Classes/Player/PlayerMovementController.cs:122` | `PlayerMovementController` | método | `SetTargetMoveSpeed` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:127` | `PlayerMovementController` | campo | `_targetMoveSpeed` | private | |
| `SAIN/Classes/Player/PlayerMovementController.cs:129` | `PlayerMovementController` | campo | `RandomSwayOffset` | private | |
| `SAIN/Classes/Player/PlayerMovementController.cs:131` | `PlayerMovementController` | método | `CalcRandomSway` | private | |
| `SAIN/Classes/Player/PlayerMovementController.cs:152` | `PlayerMovementController` | campo | `loopTime` | private | |
| `SAIN/Classes/Player/PlayerMovementController.cs:154` | `PlayerMovementController` | método | `SetTargetLookDirection` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:161` | `PlayerMovementController` | método | `SetXAngle` | public virtual | |
| `SAIN/Classes/Player/PlayerMovementController.cs:182` | `PlayerMovementController` | método | `SetYAngle` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:190` | `PlayerMovementController` | método | `CalcYByDir` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:199` | `PlayerMovementController` | método | `SetTargetMoveDirection` | public | |
| `SAIN/Classes/Player/PlayerMovementController.cs:236` | `PlayerMovementController` | método | `CalcRandomSwayModifier` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:297` | `PlayerMovementController` | método | `FindMoveDirection` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:303` | `PlayerMovementController` | campo | `AIM_COMPLETE_SETTINGS` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:305` | `PlayerMovementController` | método | `GetTurnSettings` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:356` | `Util` | método | `CalculateBallisticOffset` | public static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:378` | `Util` | método | `CalculateSimpleBallisticOffset` | private static | |
| `SAIN/Classes/Player/PlayerMovementController.cs:399` | `Util` | método | `CalculateTimeOfFlight` | private static | |
| `SAIN/Classes/Player/PlayerSoundController.cs:14` | `PlayerSoundController` | campo | `RunSurfaceRange` | private const | |
| `SAIN/Classes/Player/PlayerSoundController.cs:15` | `PlayerSoundController` | campo | `SprintSurfaceRange` | private const | |
| `SAIN/Classes/Player/PlayerSoundController.cs:17` | `PlayerSoundController` | campo | `_runCoroutine` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:18` | `PlayerSoundController` | campo | `_sprintCoroutine` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:20` | `PlayerSoundController` | campo | `_lastStepTime` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:21` | `PlayerSoundController` | campo | `_playedAtLeastOneStep` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:22` | `PlayerSoundController` | campo | `_lastAnimatorSign` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:24` | `PlayerSoundController` | método | `HandleMovementState` | public | |
| `SAIN/Classes/Player/PlayerSoundController.cs:166` | `PlayerSoundController` | método | `CalculateStepVolume` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:179` | `PlayerSoundController` | método | `StartRunCoroutine` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:209` | `PlayerSoundController` | método | `StartSprintCoroutine` | private | |
| `SAIN/Classes/Player/PlayerSoundController.cs:239` | `PlayerSoundController` | método | `Dispose` | public override | |
| `SAIN/Classes/Player/SAINAIData.cs:14` | `SAINAIData` | propriedade | `AIGearModifier` | public | |
| `SAIN/Classes/Player/SAINAIData.cs:16` | `SAINAIData` | propriedade | `PlayerLocation` | public | |
| `SAIN/Classes/Player/SAINAIData.cs:18` | `SAINAIData` | propriedade | `AISoundPlayer` | public | |
| `SAIN/Classes/Player/SAINAIData.cs:20` | `SAINAIData` | construtor | `SAINAIData` |  | |
| `SAIN/Classes/Player/SoundEvent.cs:7` | `None` | método | `SoundEvent` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:18` | `None` | campo | `SoundType` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:19` | `None` | campo | `Phrase` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:20` | `None` | campo | `TagStatus` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:21` | `None` | campo | `Position` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:22` | `None` | campo | `SoundSpeed` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:23` | `None` | campo | `Range` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:24` | `None` | campo | `Volume` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:25` | `None` | campo | `BaseRangeWithVolume` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:26` | `None` | campo | `PlayerComponent` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:27` | `None` | campo | `TimeCreated` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:28` | `None` | campo | `IsGunShot` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:29` | `None` | campo | `ProfileId` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:30` | `None` | campo | `IsAI` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:31` | `None` | campo | `EnvironmentId` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:33` | `None` | método | `IsValid` | public readonly | |
| `SAIN/Classes/Player/SoundEvent.cs:38` | `None` | método | `GetPlayer` | public readonly | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:11` | `AIGearModifierClass` | método | `StealthModifier` | public | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:58` | `AIGearModifierClass` | campo | `_nextLogTime` | private static | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:61` | `AIGearModifierClass` | método | `calcGearEffects` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:143` | `AIGearModifierClass` | método | `calcEffect` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:155` | `AIGearModifierClass` | campo | `_gearStealthModifier` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:157` | `AIGearModifierClass` | campo | `_calcGearTime` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:159` | `AIGearModifierClass` | método | `getSightMod` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:183` | `AIGearModifierClass` | método | `getBackpackMod` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:203` | `AIGearModifierClass` | método | `getHeadWearMod` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:235` | `AIGearModifierClass` | método | `getFaceCoverMod` | private | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:249` | `AIGearModifierClass` | campo | `backpack_pilgrim` | private const | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:250` | `AIGearModifierClass` | campo | `backpack_raid` | private const | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:251` | `AIGearModifierClass` | campo | `boonie_MILTEC` | private const | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:252` | `AIGearModifierClass` | campo | `boonie_CHIMERA` | private const | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:253` | `AIGearModifierClass` | campo | `boonie_DOORKICKER` | private const | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:254` | `AIGearModifierClass` | campo | `boonie_JACK_PYKE` | private const | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:255` | `AIGearModifierClass` | campo | `helmet_TAN_ULACH` | private const | |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:256` | `AIGearModifierClass` | campo | `helmet_UNTAR_BLUE` | private const | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:12` | `SAINEquipmentClass` | construtor | `SAINEquipmentClass` |  | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:19` | `SAINEquipmentClass` | propriedade | `EquipmentClass` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:20` | `SAINEquipmentClass` | propriedade | `OnPowerRecalced` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:22` | `SAINEquipmentClass` | método | `Init` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:28` | `SAINEquipmentClass` | método | `Dispose` | public override | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:38` | `SAINEquipmentClass` | método | `WeaponModified` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:59` | `SAINEquipmentClass` | método | `OnWeaponEquiped` | protected | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:73` | `SAINEquipmentClass` | método | `ReCalcPowerOfEquipment` | private | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:81` | `SAINEquipmentClass` | método | `Update` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:96` | `SAINEquipmentClass` | método | `SetCurrentWeaponInfo` | private | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:103` | `SAINEquipmentClass` | método | `getAllWeapons` | private | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:123` | `SAINEquipmentClass` | campo | `_weaponSlots` | private static readonly | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:130` | `SAINEquipmentClass` | propriedade | `GearInfo` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:132` | `SAINEquipmentClass` | propriedade | `CurrentWeaponInfo` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:139` | `SAINEquipmentClass` | método | `GetCurrentWeaponInfo` | private | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:152` | `SAINEquipmentClass` | método | `GetWeaponInfo` | public | |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:177` | `SAINEquipmentClass` | propriedade | `WeaponInfos` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:11` | `GearInfo` | propriedade | `HasEarPiece` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:18` | `GearInfo` | propriedade | `HasHeavyHelmet` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:20` | `GearInfo` | propriedade | `HelmetArmorClass` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:22` | `GearInfo` | propriedade | `HasFaceShield` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:29` | `GearInfo` | propriedade | `BodyArmorClass` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:31` | `GearInfo` | propriedade | `Equipment` | protected | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:38` | `GearInfo` | construtor | `GearInfo` |  | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:43` | `GearInfo` | campo | `GEAR_UPDATE_FREQ` | private const | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:49` | `GearInfo` | método | `GearUpdateLoop` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:126` | `GearInfo` | método | `GetItem` | public | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:131` | `GearInfo` | método | `findMaxAC` | private | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:152` | `GearInfo` | método | `findMaxAC` | private | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:158` | `GearInfo` | campo | `_faceShieldComponents` | private readonly | |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:159` | `GearInfo` | campo | `_armorList` | private readonly | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:14` | `WeaponInfo` | construtor | `WeaponInfo` |  | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:23` | `WeaponInfo` | propriedade | `WeaponClass` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:24` | `WeaponInfo` | propriedade | `AmmoCaliber` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:25` | `WeaponInfo` | propriedade | `CalculatedAudibleRange` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:46` | `WeaponInfo` | propriedade | `HasSuppressor` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:47` | `WeaponInfo` | propriedade | `BaseAudibleRange` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:48` | `WeaponInfo` | propriedade | `MuzzleLoudness` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:54` | `WeaponInfo` | propriedade | `FlashHider` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:55` | `WeaponInfo` | propriedade | `Suppressor` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:56` | `WeaponInfo` | propriedade | `RedDot` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:57` | `WeaponInfo` | propriedade | `Optic` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:58` | `WeaponInfo` | propriedade | `BulletSpeed` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:59` | `WeaponInfo` | propriedade | `EngagementDistance` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:60` | `WeaponInfo` | propriedade | `Weapon` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:66` | `WeaponInfo` | método | `UpdateSettings` | private | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:78` | `WeaponInfo` | método | `Update` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:86` | `WeaponInfo` | método | `UpdateWeaponData` | private | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:106` | `WeaponInfo` | método | `WeaponEquiped` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:111` | `WeaponInfo` | método | `WeaponModified` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:116` | `WeaponInfo` | método | `Dispose` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:121` | `WeaponInfo` | método | `FindModType` | private | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:166` | `WeaponInfo` | método | `SuppressorModifier` | private static | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:175` | `WeaponInfo` | método | `CheckItemType` | private static | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:202` | `WeaponInfo` | método | `CheckTemplateType` | private static | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:215` | `WeaponInfo` | método | `TryGetWeaponClass` | private static | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:225` | `WeaponInfo` | método | `TryGetAmmoCaliber` | private static | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:235` | `WeaponInfo` | método | `Log` | private | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:261` | `WeaponInfo` | campo | `SuperSonicSpeed` | private const | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:266` | `WeaponInfo` | campo | `_flashHiderTypeId` | private static readonly | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:267` | `WeaponInfo` | campo | `_suppressorTypeId` | private static readonly | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:269` | `WeaponInfo` | campo | `_opticTypes` | private static readonly | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:275` | `WeaponInfo` | campo | `_redDotTypes` | private static readonly | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:283` | `WeaponInfo` | campo | `_suppressedWeapons` | private static readonly | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:289` | `WeaponInfo` | campo | `_suppressorMods` | private static readonly | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:306` | `OpticAIConfig` | campo | `Name` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:307` | `OpticAIConfig` | campo | `TypeId` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:308` | `OpticAIConfig` | campo | `FarDistanceScaleStart` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:309` | `OpticAIConfig` | campo | `FarDistanceScaleEnd` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:310` | `OpticAIConfig` | campo | `FarMultiplier` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:311` | `OpticAIConfig` | campo | `CloseDistanceScaleStart` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:312` | `OpticAIConfig` | campo | `CloseDistanceScaleEnd` | public | |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:313` | `OpticAIConfig` | campo | `CloseMultiplier` | public | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:8` | `PersonActiveClass` | campo | `OnPlayerActiveChanged` | public | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:10` | `PersonActiveClass` | propriedade | `PlayerActive` | public | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:11` | `PersonActiveClass` | propriedade | `IsAlive` | public | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:13` | `PersonActiveClass` | método | `CheckActive` | public | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:29` | `PersonActiveClass` | método | `Disable` | public | |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:39` | `PersonActiveClass` | método | `CheckAlive` | private static | |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs:5` | `GameWorldBase` | propriedade | `GameWorld` | protected | |
| `SAIN/Classes/PlayerManager/GameWorldBase.cs:7` | `GameWorldBase` | construtor | `GameWorldBase` |  | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:12` | `DoorHandler` | campo | `OnDoorStateChanged` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:14` | `DoorHandler` | campo | `OnDoorsDisabled` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:16` | `DoorHandler` | construtor | `DoorHandler` |  | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:19` | `DoorHandler` | método | `Init` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:21` | `DoorHandler` | método | `ManualUpdate` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:26` | `DoorHandler` | método | `Dispose` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:40` | `DoorHandler` | método | `ChangeDoorState` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:56` | `DoorHandler` | método | `HostDisabledDoors` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:61` | `DoorHandler` | método | `checkDoors` | private | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:86` | `DoorHandler` | método | `DisableDoor` | public | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:112` | `DoorHandler` | método | `disableDoors` | private | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:130` | `DoorHandler` | método | `enableDoors` | private | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:144` | `DoorHandler` | campo | `_doorsDisabled` | private | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:145` | `DoorHandler` | campo | `_disabledDoors` | private readonly | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:146` | `DoorHandler` | campo | `_doorsWithTriggers` | private readonly | |
| `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:148` | `DoorHandler` | campo | `_doorsDisabledByHost` | private | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:13` | `LocationClass` | propriedade | `Season` | public | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:14` | `LocationClass` | propriedade | `Location` | public | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:16` | `LocationClass` | construtor | `LocationClass` |  | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:19` | `LocationClass` | método | `Init` | public | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:21` | `LocationClass` | método | `ManualUpdate` | public | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:27` | `LocationClass` | método | `Dispose` | public | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:29` | `LocationClass` | método | `findWeather` | private | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:51` | `LocationClass` | método | `findLocation` | private | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:59` | `LocationClass` | método | `parseLocation` | private | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:140` | `LocationClass` | campo | `_weatherFound` | private | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:141` | `LocationClass` | campo | `_nextCheckWeatherTime` | private | |
| `SAIN/Classes/PlayerManager/Info/LocationClass.cs:142` | `LocationClass` | campo | `_foundLocation` | private | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:10` | `PlayerSpawnTracker` | campo | `OnPlayerAdded` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:11` | `PlayerSpawnTracker` | campo | `OnPlayerRemoved` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:12` | `PlayerSpawnTracker` | campo | `AlivePlayerArray` | public readonly | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:13` | `PlayerSpawnTracker` | campo | `AlivePlayersDictionary` | public readonly | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:14` | `PlayerSpawnTracker` | campo | `DeadPlayers` | public readonly | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:16` | `PlayerSpawnTracker` | método | `GetPlayerComponent` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:26` | `PlayerSpawnTracker` | método | `GetPlayerComponent` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:36` | `PlayerSpawnTracker` | método | `FindClosestHumanPlayer` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:60` | `PlayerSpawnTracker` | método | `FindClosestHumanPlayer` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:79` | `PlayerSpawnTracker` | método | `AddPlayerManual` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:97` | `PlayerSpawnTracker` | método | `AddPlayer` | private | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:127` | `PlayerSpawnTracker` | método | `RemovePerson` | private | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:151` | `PlayerSpawnTracker` | construtor | `PlayerSpawnTracker` |  | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:157` | `PlayerSpawnTracker` | método | `Dispose` | public | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:178` | `PlayerSpawnTracker` | método | `TryAddPlayerComponent` | private | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:199` | `PlayerSpawnTracker` | método | `TryRemove` | private | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:221` | `PlayerSpawnTracker` | método | `ClearNullPlayers` | private | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:250` | `PlayerSpawnTracker` | campo | `_ids` | private readonly | |
| `SAIN/Classes/PlayerManager/Players/PlayerSpawnTracker.cs:252` | `PlayerSpawnTracker` | campo | `_sainGameWorld` | private readonly | |
| `SAIN/Components/BotComponent.cs:31` | `BotComponent` | método | `GetDistanceToPlayer` | public | |
| `SAIN/Components/BotComponent.cs:36` | `BotComponent` | método | `IsPlayerInRange` | public | |
| `SAIN/Components/BotComponent.cs:41` | `BotComponent` | método | `ActivateIfBotActive` | public | |
| `SAIN/Components/BotComponent.cs:49` | `BotComponent` | método | `Activate` | public | |
| `SAIN/Components/BotComponent.cs:85` | `BotComponent` | campo | `_activated` | private | |
| `SAIN/Components/BotComponent.cs:87` | `BotComponent` | campo | `OnBotActivated` | public | |
| `SAIN/Components/BotComponent.cs:89` | `BotComponent` | propriedade | `IsCheater` | public | |
| `SAIN/Components/BotComponent.cs:116` | `BotComponent` | propriedade | `GlobalEvents` | public | |
| `SAIN/Components/BotComponent.cs:117` | `BotComponent` | propriedade | `BusyHandsDetector` | public | |
| `SAIN/Components/BotComponent.cs:118` | `BotComponent` | propriedade | `Shoot` | public | |
| `SAIN/Components/BotComponent.cs:119` | `BotComponent` | propriedade | `WeightManagement` | public | |
| `SAIN/Components/BotComponent.cs:120` | `BotComponent` | propriedade | `Medical` | public | |
| `SAIN/Components/BotComponent.cs:121` | `BotComponent` | propriedade | `BotActivation` | public | |
| `SAIN/Components/BotComponent.cs:122` | `BotComponent` | propriedade | `DoorOpener` | public | |
| `SAIN/Components/BotComponent.cs:123` | `BotComponent` | propriedade | `ManualShoot` | public | |
| `SAIN/Components/BotComponent.cs:124` | `BotComponent` | propriedade | `CurrentTarget` | public | |
| `SAIN/Components/BotComponent.cs:125` | `BotComponent` | propriedade | `BackpackDropper` | public | |
| `SAIN/Components/BotComponent.cs:126` | `BotComponent` | propriedade | `BotLight` | public | |
| `SAIN/Components/BotComponent.cs:127` | `BotComponent` | propriedade | `SpaceAwareness` | public | |
| `SAIN/Components/BotComponent.cs:128` | `BotComponent` | propriedade | `AimDownSightsController` | public | |
| `SAIN/Components/BotComponent.cs:129` | `BotComponent` | propriedade | `AILimit` | public | |
| `SAIN/Components/BotComponent.cs:130` | `BotComponent` | propriedade | `Suppression` | public | |
| `SAIN/Components/BotComponent.cs:131` | `BotComponent` | propriedade | `Vault` | public | |
| `SAIN/Components/BotComponent.cs:132` | `BotComponent` | propriedade | `Search` | public | |
| `SAIN/Components/BotComponent.cs:133` | `BotComponent` | propriedade | `Memory` | public | |
| `SAIN/Components/BotComponent.cs:134` | `BotComponent` | propriedade | `EnemyController` | public | |
| `SAIN/Components/BotComponent.cs:135` | `BotComponent` | propriedade | `FriendlyFire` | public | |
| `SAIN/Components/BotComponent.cs:136` | `BotComponent` | propriedade | `Vision` | public | |
| `SAIN/Components/BotComponent.cs:137` | `BotComponent` | propriedade | `Mover` | public | |
| `SAIN/Components/BotComponent.cs:138` | `BotComponent` | propriedade | `BotStuck` | public | |
| `SAIN/Components/BotComponent.cs:139` | `BotComponent` | propriedade | `Hearing` | public | |
| `SAIN/Components/BotComponent.cs:140` | `BotComponent` | propriedade | `Talk` | public | |
| `SAIN/Components/BotComponent.cs:141` | `BotComponent` | propriedade | `Decision` | public | |
| `SAIN/Components/BotComponent.cs:142` | `BotComponent` | propriedade | `Cover` | public | |
| `SAIN/Components/BotComponent.cs:143` | `BotComponent` | propriedade | `Info` | public | |
| `SAIN/Components/BotComponent.cs:144` | `BotComponent` | propriedade | `Squad` | public | |
| `SAIN/Components/BotComponent.cs:145` | `BotComponent` | propriedade | `SelfActions` | public | |
| `SAIN/Components/BotComponent.cs:146` | `BotComponent` | propriedade | `Grenade` | public | |
| `SAIN/Components/BotComponent.cs:147` | `BotComponent` | propriedade | `Steering` | public | |
| `SAIN/Components/BotComponent.cs:148` | `BotComponent` | propriedade | `Aim` | public | |
| `SAIN/Components/BotComponent.cs:181` | `BotComponent` | campo | `LastCheckVisibleTime` | public | |
| `SAIN/Components/BotComponent.cs:189` | `BotComponent` | método | `ManualUpdate` | public | |
| `SAIN/Components/BotComponent.cs:222` | `BotComponent` | método | `TickClassGroup` | private static | |
| `SAIN/Components/BotComponent.cs:230` | `BotComponent` | método | `InitializeBot` | public | |
| `SAIN/Components/BotComponent.cs:252` | `BotComponent` | método | `CreateClasses` | private | |
| `SAIN/Components/BotComponent.cs:300` | `BotComponent` | método | `AddBotClass` | public | |
| `SAIN/Components/BotComponent.cs:310` | `BotComponent` | método | `AddBotTickClass` | public | |
| `SAIN/Components/BotComponent.cs:338` | `BotComponent` | método | `AddToSquad` | private | |
| `SAIN/Components/BotComponent.cs:352` | `BotComponent` | método | `InitClasses` | private | |
| `SAIN/Components/BotComponent.cs:369` | `BotComponent` | método | `FinishInit` | private | |
| `SAIN/Components/BotComponent.cs:421` | `BotComponent` | método | `VerifyBrain` | private | |
| `SAIN/Components/BotComponent.cs:448` | `BotComponent` | método | `IsAssignedBrainAllowed` | private | |
| `SAIN/Components/BotComponent.cs:462` | `BotComponent` | método | `OnDisable` | private | |
| `SAIN/Components/BotComponent.cs:468` | `BotComponent` | método | `OnEnable` | private | |
| `SAIN/Components/BotComponent.cs:470` | `BotComponent` | método | `LateUpdate` | public | |
| `SAIN/Components/BotComponent.cs:476` | `BotComponent` | método | `HandleDumbShit` | private | |
| `SAIN/Components/BotComponent.cs:503` | `BotComponent` | método | `Dispose` | public override | |
| `SAIN/Components/BotComponent.cs:529` | `BotComponent` | método | `ResetBot` | private | |
| `SAIN/Components/BotComponent.cs:537` | `BotComponent` | campo | `_botClasses` | private readonly | |
| `SAIN/Components/BotComponent.cs:542` | `BotComponent` | campo | `_alwaysTickClasses` | private readonly | |
| `SAIN/Components/BotComponent.cs:547` | `BotComponent` | campo | `_tickWhenActiveClasses` | private readonly | |
| `SAIN/Components/BotComponent.cs:552` | `BotComponent` | campo | `_tickWhenNoSleepClasses` | private readonly | |
| `SAIN/Components/BotComponent.cs:557` | `BotComponent` | campo | `_tickWhenCombatClasses` | private readonly | |
| `SAIN/Components/BotComponent.cs:559` | `BotComponent` | campo | `_defaultMoveSpeed` | private | |
| `SAIN/Components/BotComponent.cs:560` | `BotComponent` | campo | `_defaultSprintSpeed` | private | |
| `SAIN/Components/BotComponentBase.cs:11` | `BotComponentBase` | campo | `OnDispose` | public | |
| `SAIN/Components/BotComponentBase.cs:13` | `BotComponentBase` | propriedade | `ProfileId` | public | |
| `SAIN/Components/BotComponentBase.cs:15` | `BotComponentBase` | propriedade | `PlayerComponent` | public | |
| `SAIN/Components/BotComponentBase.cs:16` | `BotComponentBase` | propriedade | `BotOwner` | public | |
| `SAIN/Components/BotComponentBase.cs:17` | `BotComponentBase` | propriedade | `Player` | public | |
| `SAIN/Components/BotComponentBase.cs:18` | `BotComponentBase` | propriedade | `Transform` | public | |
| `SAIN/Components/BotComponentBase.cs:30` | `BotComponentBase` | método | `Init` | public virtual | |
| `SAIN/Components/BotComponentBase.cs:41` | `BotComponentBase` | método | `Dispose` | public virtual | |
| `SAIN/Components/BotManagerComponent.cs:15` | `BotManagerComponent` | propriedade | `Instance` | public static | |
| `SAIN/Components/BotManagerComponent.cs:48` | `BotManagerComponent` | campo | `_eventHandler` | private | |
| `SAIN/Components/BotManagerComponent.cs:50` | `BotManagerComponent` | propriedade | `SAINGameWorld` | public | |
| `SAIN/Components/BotManagerComponent.cs:51` | `BotManagerComponent` | propriedade | `DefaultController` | public | |
| `SAIN/Components/BotManagerComponent.cs:63` | `BotManagerComponent` | campo | `_spawner` | private | |
| `SAIN/Components/BotManagerComponent.cs:64` | `BotManagerComponent` | propriedade | `GrenadeController` | public | |
| `SAIN/Components/BotManagerComponent.cs:65` | `BotManagerComponent` | propriedade | `BotJobs` | public | |
| `SAIN/Components/BotManagerComponent.cs:66` | `BotManagerComponent` | propriedade | `BotExtractManager` | public | |
| `SAIN/Components/BotManagerComponent.cs:67` | `BotManagerComponent` | propriedade | `TimeVision` | public | |
| `SAIN/Components/BotManagerComponent.cs:68` | `BotManagerComponent` | propriedade | `WeatherVision` | public | |
| `SAIN/Components/BotManagerComponent.cs:69` | `BotManagerComponent` | propriedade | `BotSpawnController` | public | |
| `SAIN/Components/BotManagerComponent.cs:70` | `BotManagerComponent` | propriedade | `BotSquads` | public | |
| `SAIN/Components/BotManagerComponent.cs:71` | `BotManagerComponent` | propriedade | `BotHearing` | public | |
| `SAIN/Components/BotManagerComponent.cs:73` | `BotManagerComponent` | método | `PlayerEnviromentChanged` | public | |
| `SAIN/Components/BotManagerComponent.cs:78` | `BotManagerComponent` | método | `Activate` | public | |
| `SAIN/Components/BotManagerComponent.cs:93` | `BotManagerComponent` | método | `ManualUpdate` | public | |
| `SAIN/Components/BotManagerComponent.cs:111` | `BotManagerComponent` | método | `Dispose` | public | |
| `SAIN/Components/BotManagerComponent.cs:143` | `BotManagerComponent` | método | `GetSAIN` | public | |
| `SAIN/Components/CoverFinderComponent.cs:17` | `CoverFinderComponent` | campo | `FIND_COVER_INTERVAL` | private const | |
| `SAIN/Components/CoverFinderComponent.cs:19` | `CoverFinderComponent` | propriedade | `CurrentStatus` | public | |
| `SAIN/Components/CoverFinderComponent.cs:21` | `CoverFinderComponent` | propriedade | `Bot` | public | |
| `SAIN/Components/CoverFinderComponent.cs:22` | `CoverFinderComponent` | propriedade | `CoverPoints` | public | |
| `SAIN/Components/CoverFinderComponent.cs:23` | `CoverFinderComponent` | propriedade | `CoverAnalyzer` | private | |
| `SAIN/Components/CoverFinderComponent.cs:25` | `CoverFinderComponent` | método | `Init` | public | |
| `SAIN/Components/CoverFinderComponent.cs:38` | `CoverFinderComponent` | método | `Update` | public | |
| `SAIN/Components/CoverFinderComponent.cs:47` | `CoverFinderComponent` | método | `Dispose` | public override | |
| `SAIN/Components/CoverFinderComponent.cs:61` | `CoverFinderComponent` | método | `botInStandBy` | private | |
| `SAIN/Components/CoverFinderComponent.cs:69` | `CoverFinderComponent` | método | `botEnabled` | private | |
| `SAIN/Components/CoverFinderComponent.cs:77` | `CoverFinderComponent` | método | `ToggleCoverFinder` | public | |
| `SAIN/Components/CoverFinderComponent.cs:91` | `CoverFinderComponent` | método | `LookForCover` | public | |
| `SAIN/Components/CoverFinderComponent.cs:96` | `CoverFinderComponent` | método | `StopLooking` | public | |
| `SAIN/Components/CoverFinderComponent.cs:107` | `CoverFinderComponent` | campo | `_nextGetCollidersTime` | private | |
| `SAIN/Components/CoverFinderComponent.cs:108` | `CoverFinderComponent` | campo | `CoverData` | private readonly | |
| `SAIN/Components/CoverFinderComponent.cs:110` | `CoverFinderComponent` | método | `FindCoverLoop` | private | |
| `SAIN/Components/CoverFinderComponent.cs:218` | `CoverFinderComponent` | método | `sort` | private | |
| `SAIN/Components/CoverFinderComponent.cs:228` | `CoverFinderComponent` | método | `log` | private | |
| `SAIN/Components/CoverFinderComponent.cs:253` | `CoverFinderComponent` | método | `OrderPointsByPathDist` | public static | |
| `SAIN/Components/CoverFinderComponent.cs:258` | `CoverFinderComponent` | método | `OnDestroy` | public | |
| `SAIN/Components/CoverFinderComponent.cs:264` | `CoverFinderComponent` | método | `botDisposed` | private | |
| `SAIN/Components/CoverFinderComponent.cs:269` | `CoverFinderComponent` | campo | `_totalChecked` | private | |
| `SAIN/Components/CoverFinderComponent.cs:270` | `CoverFinderComponent` | campo | `_debugLogTimer` | private | |
| `SAIN/Components/CoverFinderComponent.cs:271` | `CoverFinderComponent` | campo | `_findCoverPointsCoroutine` | private | |
| `SAIN/Components/CoverFinderComponent.cs:273` | `CoverFinderComponent` | propriedade | `PerformanceMode` | public static | |
| `SAIN/Components/CoverFinderComponent.cs:274` | `CoverFinderComponent` | propriedade | `CoverMinHeight` | public static | |
| `SAIN/Components/CoverFinderComponent.cs:275` | `CoverFinderComponent` | propriedade | `CoverMinEnemyDist` | public static | |
| `SAIN/Components/CoverFinderComponent.cs:276` | `CoverFinderComponent` | propriedade | `CoverMinEnemyDistSqr` | public static | |
| `SAIN/Components/CoverFinderComponent.cs:277` | `CoverFinderComponent` | propriedade | `DebugCoverFinder` | public static | |
| `SAIN/Components/CoverFinderComponent.cs:279` | `CoverFinderComponent` | construtor | `CoverFinderComponent` |  | |
| `SAIN/Components/CoverFinderComponent.cs:285` | `CoverFinderComponent` | método | `updateSettings` | private static | |
| `SAIN/Components/ExtractFinderComponent.cs:15` | `ExtractFinderComponent` | propriedade | `IsFindingExtracts` | public | |
| `SAIN/Components/ExtractFinderComponent.cs:17` | `ExtractFinderComponent` | campo | `AllExfils` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:18` | `ExtractFinderComponent` | campo | `AllScavExfils` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:19` | `ExtractFinderComponent` | campo | `ValidExfils` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:20` | `ExtractFinderComponent` | campo | `ValidScavExfils` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:21` | `ExtractFinderComponent` | campo | `extractPositionFinders` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:23` | `ExtractFinderComponent` | campo | `CheckExtractDelay` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:24` | `ExtractFinderComponent` | campo | `NextCheckExtractTime` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:25` | `ExtractFinderComponent` | campo | `hasExfilControl` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:27` | `ExtractFinderComponent` | método | `ManualUpdate` | public | |
| `SAIN/Components/ExtractFinderComponent.cs:52` | `ExtractFinderComponent` | método | `OnDisable` | public | |
| `SAIN/Components/ExtractFinderComponent.cs:57` | `ExtractFinderComponent` | método | `OnGUI` | public | |
| `SAIN/Components/ExtractFinderComponent.cs:92` | `ExtractFinderComponent` | método | `DrawGizmoSpheres` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:113` | `ExtractFinderComponent` | método | `CountValidExfilsForBot` | public | |
| `SAIN/Components/ExtractFinderComponent.cs:118` | `ExtractFinderComponent` | método | `GetValidExfilsForBot` | public | |
| `SAIN/Components/ExtractFinderComponent.cs:123` | `ExtractFinderComponent` | método | `GetExfilControl` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:162` | `ExtractFinderComponent` | método | `FindAllExfils` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:187` | `ExtractFinderComponent` | método | `UpdateValidExfils` | private | |
| `SAIN/Components/ExtractFinderComponent.cs:217` | `ExtractFinderComponent` | método | `GetExtractPositionSearchJob` | private | |
| `SAIN/Components/GameWorldComponent.cs:17` | `GameWorldComponent` | método | `TryGetPlayerComponent` | public static | |
| `SAIN/Components/GameWorldComponent.cs:36` | `GameWorldComponent` | método | `RegisterShot` | public | |
| `SAIN/Components/GameWorldComponent.cs:61` | `GameWorldComponent` | método | `TrackBullet` | private | |
| `SAIN/Components/GameWorldComponent.cs:76` | `GameWorldComponent` | campo | `MaxFlyByDistSqr` | const | |
| `SAIN/Components/GameWorldComponent.cs:109` | `GameWorldComponent` | propriedade | `Instance` | public static | |
| `SAIN/Components/GameWorldComponent.cs:110` | `GameWorldComponent` | propriedade | `GameWorld` | public | |
| `SAIN/Components/GameWorldComponent.cs:111` | `GameWorldComponent` | propriedade | `PlayerTracker` | public | |
| `SAIN/Components/GameWorldComponent.cs:112` | `GameWorldComponent` | propriedade | `SAINBotController` | public | |
| `SAIN/Components/GameWorldComponent.cs:113` | `GameWorldComponent` | propriedade | `ExtractFinder` | public | |
| `SAIN/Components/GameWorldComponent.cs:114` | `GameWorldComponent` | propriedade | `Doors` | public | |
| `SAIN/Components/GameWorldComponent.cs:115` | `GameWorldComponent` | propriedade | `Location` | public | |
| `SAIN/Components/GameWorldComponent.cs:116` | `GameWorldComponent` | propriedade | `SpawnPointMarkers` | public | |
| `SAIN/Components/GameWorldComponent.cs:117` | `GameWorldComponent` | propriedade | `JobManager` | public | |
| `SAIN/Components/GameWorldComponent.cs:119` | `GameWorldComponent` | método | `WorldTick` | public | |
| `SAIN/Components/GameWorldComponent.cs:126` | `GameWorldComponent` | método | `ManualUpdate` | protected | |
| `SAIN/Components/GameWorldComponent.cs:150` | `GameWorldComponent` | campo | `_Sounds_PlayerCache_Interval` | private const | |
| `SAIN/Components/GameWorldComponent.cs:151` | `GameWorldComponent` | campo | `_Sounds_BotCache_Interval` | private const | |
| `SAIN/Components/GameWorldComponent.cs:153` | `GameWorldComponent` | método | `TickSoundCaches` | protected | |
| `SAIN/Components/GameWorldComponent.cs:183` | `GameWorldComponent` | método | `UpdatePlayerSoundCache` | protected static | |
| `SAIN/Components/GameWorldComponent.cs:221` | `GameWorldComponent` | método | `findSpawnPointMarkers` | private | |
| `SAIN/Components/GameWorldComponent.cs:238` | `GameWorldComponent` | método | `GetAllSpawnPointPositionsOnNavMesh` | public | |
| `SAIN/Components/GameWorldComponent.cs:259` | `GameWorldComponent` | método | `Activate` | public | |
| `SAIN/Components/GameWorldComponent.cs:268` | `GameWorldComponent` | campo | `_activated` | private | |
| `SAIN/Components/GameWorldComponent.cs:270` | `GameWorldComponent` | método | `Init` | public | |
| `SAIN/Components/GameWorldComponent.cs:306` | `GameWorldComponent` | método | `DestroyComponent` | public | |
| `SAIN/Components/GameWorldComponent.cs:337` | `GameWorldComponent` | campo | `_Sounds_PlayerCache_Time` | private | |
| `SAIN/Components/GameWorldComponent.cs:338` | `GameWorldComponent` | campo | `_Sounds_BotCache_Time` | private | |
| `SAIN/Components/GrenadeController.cs:18` | `GrenadeController` | campo | `OnGrenadeCollision` | public | |
| `SAIN/Components/GrenadeController.cs:20` | `GrenadeController` | campo | `OnGrenadeThrown` | public | |
| `SAIN/Components/GrenadeController.cs:22` | `GrenadeController` | campo | `OnGrenadeDangerUpdated` | public | |
| `SAIN/Components/GrenadeController.cs:24` | `GrenadeController` | método | `Init` | public | |
| `SAIN/Components/GrenadeController.cs:26` | `GrenadeController` | método | `Update` | public | |
| `SAIN/Components/GrenadeController.cs:28` | `GrenadeController` | método | `Dispose` | public | |
| `SAIN/Components/GrenadeController.cs:30` | `GrenadeController` | método | `Subscribe` | public | |
| `SAIN/Components/GrenadeController.cs:36` | `GrenadeController` | método | `UnSubscribe` | public | |
| `SAIN/Components/GrenadeController.cs:42` | `GrenadeController` | método | `GrenadeCollided` | public | |
| `SAIN/Components/GrenadeController.cs:47` | `GrenadeController` | método | `GrenadeExplosion` | private | |
| `SAIN/Components/GrenadeController.cs:89` | `GrenadeController` | método | `RegisterGrenadeExplosionForSAINBots` | private | |
| `SAIN/Components/GrenadeController.cs:125` | `GrenadeController` | método | `GrenadeThrown` | private | |
| `SAIN/Components/GrenadeController.cs:162` | `GrenadeController` | campo | `ActiveGrenades` | public readonly | |
| `SAIN/Components/GrenadeController.cs:164` | `GrenadeController` | método | `grenadeDestroyed` | private | |
| `SAIN/Components/GrenadeController.cs:169` | `GrenadeController` | método | `GrenadeTracker` | private | |
| `SAIN/Components/GrenadeController.cs:208` | `GrenadeController` | construtor | `GrenadeController` |  | |
| `SAIN/Components/GrenadeController.cs:213` | `GrenadeController` | campo | `_rigidBodyField` | private static | |
| `SAIN/Components/ISPlayer.cs:7` | `ISPlayer` | propriedade | `NavMeshPosition` | public | |
| `SAIN/Components/ISPlayer.cs:9` | `ISPlayer` | método | `GetDistanceToPlayer` | public | |
| `SAIN/Components/ISPlayer.cs:10` | `ISPlayer` | método | `IsPlayerInRange` | public | |
| `SAIN/Components/PlayerComponent.cs:28` | `PlayerComponent` | campo | `MaxCachedSounds` | private const | |
| `SAIN/Components/PlayerComponent.cs:30` | `PlayerComponent` | campo | `OnShoot` | public | |
| `SAIN/Components/PlayerComponent.cs:32` | `PlayerComponent` | campo | `OnBulletFlyBy` | public | |
| `SAIN/Components/PlayerComponent.cs:34` | `PlayerComponent` | campo | `OnComponentDestroyed` | public | |
| `SAIN/Components/PlayerComponent.cs:36` | `PlayerComponent` | propriedade | `ProfileId` | public | |
| `SAIN/Components/PlayerComponent.cs:37` | `PlayerComponent` | propriedade | `Flashlight` | public | |
| `SAIN/Components/PlayerComponent.cs:38` | `PlayerComponent` | propriedade | `AIData` | public | |
| `SAIN/Components/PlayerComponent.cs:39` | `PlayerComponent` | propriedade | `Equipment` | public | |
| `SAIN/Components/PlayerComponent.cs:40` | `PlayerComponent` | propriedade | `Transform` | public | |
| `SAIN/Components/PlayerComponent.cs:57` | `PlayerComponent` | método | `InitializeBotOwner` | public | |
| `SAIN/Components/PlayerComponent.cs:71` | `PlayerComponent` | método | `InitializeBotComponent` | public | |
| `SAIN/Components/PlayerComponent.cs:84` | `PlayerComponent` | propriedade | `Name` | public | |
| `SAIN/Components/PlayerComponent.cs:85` | `PlayerComponent` | propriedade | `ActivationClass` | public | |
| `SAIN/Components/PlayerComponent.cs:86` | `PlayerComponent` | propriedade | `IsAI` | public | |
| `SAIN/Components/PlayerComponent.cs:87` | `PlayerComponent` | propriedade | `IsSAINBot` | public | |
| `SAIN/Components/PlayerComponent.cs:88` | `PlayerComponent` | propriedade | `BotOwner` | public | |
| `SAIN/Components/PlayerComponent.cs:89` | `PlayerComponent` | propriedade | `BotComponent` | public | |
| `SAIN/Components/PlayerComponent.cs:90` | `PlayerComponent` | propriedade | `Player` | public | |
| `SAIN/Components/PlayerComponent.cs:92` | `PlayerComponent` | propriedade | `CharacterController` | public | |
| `SAIN/Components/PlayerComponent.cs:93` | `PlayerComponent` | propriedade | `PlayerTickData` | public | |
| `SAIN/Components/PlayerComponent.cs:94` | `PlayerComponent` | propriedade | `OtherPlayersData` | public | |
| `SAIN/Components/PlayerComponent.cs:95` | `PlayerComponent` | propriedade | `BodyParts` | public | |
| `SAIN/Components/PlayerComponent.cs:96` | `PlayerComponent` | propriedade | `SoundController` | public | |
| `SAIN/Components/PlayerComponent.cs:98` | `PlayerComponent` | campo | `OnWeaponEquipped` | public | |
| `SAIN/Components/PlayerComponent.cs:117` | `PlayerComponent` | campo | `OnItemEquipped` | public | |
| `SAIN/Components/PlayerComponent.cs:136` | `PlayerComponent` | propriedade | `AISoundCachedEvents` | public | |
| `SAIN/Components/PlayerComponent.cs:138` | `PlayerComponent` | método | `SetItemEquippedInHands` | public | |
| `SAIN/Components/PlayerComponent.cs:144` | `PlayerComponent` | método | `PlayAISound` | public | |
| `SAIN/Components/PlayerComponent.cs:165` | `PlayerComponent` | método | `AddCachedAISoundEvent` | protected | |
| `SAIN/Components/PlayerComponent.cs:229` | `PlayerComponent` | método | `GetDistanceToPlayer` | public | |
| `SAIN/Components/PlayerComponent.cs:238` | `PlayerComponent` | método | `IsPlayerInRange` | public | |
| `SAIN/Components/PlayerComponent.cs:244` | `PlayerComponent` | método | `ManualUpdate` | public | |
| `SAIN/Components/PlayerComponent.cs:262` | `PlayerComponent` | método | `GetPreparedTickData` | public | |
| `SAIN/Components/PlayerComponent.cs:270` | `PlayerComponent` | método | `SetTickData` | public | |
| `SAIN/Components/PlayerComponent.cs:275` | `PlayerComponent` | método | `RegisterFlyBy` | public | |
| `SAIN/Components/PlayerComponent.cs:280` | `PlayerComponent` | método | `OnMakingShot` | public | |
| `SAIN/Components/PlayerComponent.cs:293` | `PlayerComponent` | método | `StartCoroutines` | private | |
| `SAIN/Components/PlayerComponent.cs:298` | `PlayerComponent` | método | `Init` | public | |
| `SAIN/Components/PlayerComponent.cs:330` | `PlayerComponent` | método | `HandleCoroutines` | private | |
| `SAIN/Components/PlayerComponent.cs:343` | `PlayerComponent` | método | `DelayInit` | private | |
| `SAIN/Components/PlayerComponent.cs:353` | `PlayerComponent` | método | `OnDisable` | private | |
| `SAIN/Components/PlayerComponent.cs:359` | `PlayerComponent` | método | `Dispose` | public | |
| `SAIN/Components/PlayerComponent.cs:377` | `PlayerComponent` | método | `PlayVoiceLine` | public | |
| `SAIN/Components/PlayerComponent.cs:406` | `PlayerComponent` | método | `drawTransformGizmos` | private | |
| `SAIN/Components/PlayerComponent.cs:426` | `PlayerComponent` | campo | `_gearCoroutine` | private | |
| `SAIN/Components/PlayerComponent.cs:427` | `PlayerComponent` | campo | `_currentItem` | private | |
| `SAIN/Components/PlayerComponent.cs:428` | `PlayerComponent` | campo | `_currentWeapon` | private | |
| `SAIN/Extensions/BotExtensions.cs:10` | `BotExtensions` | método | `IsBotActive` | public static | |
| `SAIN/Extensions/BotExtensions.cs:27` | `BotExtensions` | método | `IsBotNotNullOrDead` | public static | |
| `SAIN/Extensions/PlayerDataExtensions.cs:12` | `PlayerDataExtensions` | campo | `ON_NAVMESH_BUFFER_INTERVAL` | private const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:13` | `PlayerDataExtensions` | campo | `NAV_SAMPLE_RANGE` | private const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:14` | `PlayerDataExtensions` | campo | `NAVMESH_CHECK_FREQUENCY` | private const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:15` | `PlayerDataExtensions` | campo | `NAVMESH_CHECK_FREQUENCY_AI` | private const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:16` | `PlayerDataExtensions` | campo | `NAVMESH_DISTANCE_ON` | private const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:17` | `PlayerDataExtensions` | campo | `NAVMESH_DISTANCE_CLOSE` | private const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:18` | `PlayerDataExtensions` | campo | `NAVMESH_DISTANCE_FAR` | private const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:20` | `PlayerDataExtensions` | método | `Update` | public static | |
| `SAIN/Extensions/PlayerDataExtensions.cs:28` | `PlayerDataExtensions` | método | `Update` | public static | |
| `SAIN/Extensions/PlayerDataExtensions.cs:57` | `PlayerDataExtensions` | método | `Update` | public static | |
| `SAIN/Extensions/PlayerDataExtensions.cs:59` | `PlayerDataExtensions` | campo | `TRANSFORM_MIN_VELOCITY` | const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:60` | `PlayerDataExtensions` | campo | `TRANSFORM_MAX_VELOCITY` | const | |
| `SAIN/Extensions/PlayerDataExtensions.cs:85` | `PlayerDataExtensions` | método | `GetUpdatedDirectionData` | public static | |
| `SAIN/Extensions/PlayerDataExtensions.cs:99` | `PlayerDataExtensions` | método | `Update` | public static | |
| `SAIN/Extensions/PlayerDataExtensions.cs:130` | `PlayerDataExtensions` | método | `DrawDebugGizmos` | private static | |
| `SAIN/Extensions/PlayerDataExtensions.cs:152` | `PlayerDataExtensions` | método | `CalcStatus` | private static | |
| `SAIN/Helpers/ComponentHelpers.cs:10` | `ComponentHelpers` | campo | `DisposeMethods` | private static readonly | |
| `SAIN/Helpers/ComponentHelpers.cs:11` | `ComponentHelpers` | campo | `NoDisposeMethods` | private static readonly | |
| `SAIN/Helpers/ComponentHelpers.cs:13` | `ComponentHelpers` | método | `DestroyComponent` | public static | |
| `SAIN/Helpers/ComponentHelpers.cs:47` | `ComponentHelpers` | método | `TryGetDisposeMethod` | private static | |
| `SAIN/Helpers/ComponentHelpers.cs:71` | `ComponentHelpers` | método | `LogError` | private static | |
| `SAIN/Helpers/ComponentHelpers.cs:77` | `ComponentHelpers` | método | `LogDebug` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:15` | `DebugLabel` | campo | `WorldPos` | public | |
| `SAIN/Helpers/DebugGizmos.cs:16` | `DebugLabel` | campo | `Text` | public | |
| `SAIN/Helpers/DebugGizmos.cs:17` | `DebugLabel` | campo | `Style` | public | |
| `SAIN/Helpers/DebugGizmos.cs:18` | `DebugLabel` | campo | `Scale` | public | |
| `SAIN/Helpers/DebugGizmos.cs:19` | `DebugLabel` | campo | `StringBuilder` | public | |
| `SAIN/Helpers/DebugGizmos.cs:20` | `DebugLabel` | campo | `Enabled` | public | |
| `SAIN/Helpers/DebugGizmos.cs:25` | `DebugGizmo` | campo | `GameObject` | public | |
| `SAIN/Helpers/DebugGizmos.cs:26` | `DebugGizmo` | campo | `Label` | public | |
| `SAIN/Helpers/DebugGizmos.cs:27` | `DebugGizmo` | campo | `ExpireTime` | public | |
| `SAIN/Helpers/DebugGizmos.cs:32` | `DebugGizmos` | construtor | `DebugGizmos` |  | |
| `SAIN/Helpers/DebugGizmos.cs:48` | `DebugGizmos` | método | `ManualUpdate` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:72` | `DebugGizmos` | método | `OnGUI` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:90` | `DebugGizmos` | método | `CreateLabel` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:103` | `DebugGizmos` | método | `DestroyLabel` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:120` | `DebugGizmos` | método | `OnGUIDrawLabel` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:165` | `DebugGizmos` | método | `GetScreenScale` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:175` | `DebugGizmos` | método | `DrawSphere` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:188` | `DebugGizmos` | método | `UpdateSphere` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:198` | `DebugGizmos` | método | `DrawBox` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:220` | `DebugGizmos` | método | `DrawBox` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:242` | `DebugGizmos` | método | `Ray` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:257` | `DebugGizmos` | método | `DrawLine` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:282` | `DebugGizmos` | método | `SetLinePositions` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:302` | `DebugGizmos` | método | `SetGizmoColor` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:315` | `DebugGizmos` | método | `SetLineWidth` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:317` | `DebugGizmos` | campo | `MIN_LINE_WIDTH` | const | |
| `SAIN/Helpers/DebugGizmos.cs:318` | `DebugGizmos` | campo | `MAX_LINE_WIDTH` | const | |
| `SAIN/Helpers/DebugGizmos.cs:319` | `DebugGizmos` | campo | `LINE_TAPER_START_COEF` | const | |
| `SAIN/Helpers/DebugGizmos.cs:320` | `DebugGizmos` | campo | `LINE_TAPER_END_COEF` | const | |
| `SAIN/Helpers/DebugGizmos.cs:333` | `DebugGizmos` | método | `UpdateLinePosition` | public static | |
| `SAIN/Helpers/DebugGizmos.cs:344` | `DebugGizmos` | método | `PresetUpdated` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:352` | `DebugGizmos` | método | `AddGizmo` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:367` | `DebugGizmos` | método | `AddGUIObject` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:372` | `DebugGizmos` | método | `ClearGizmos` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:389` | `DebugGizmos` | campo | `_screenScale` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:390` | `DebugGizmos` | campo | `_nextCheckScreenTime` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:391` | `DebugGizmos` | campo | `_defaultStyle` | private static | |
| `SAIN/Helpers/DebugGizmos.cs:392` | `DebugGizmos` | campo | `_gizmos` | private static readonly | |
| `SAIN/Helpers/EnumValues.cs:13` | `WildSpawn` | construtor | `WildSpawn` |  | |
| `SAIN/Helpers/EnumValues.cs:19` | `WildSpawn` | método | `CheckAdd` | private static | |
| `SAIN/Helpers/EnumValues.cs:32` | `WildSpawn` | método | `IsScav` | public static | |
| `SAIN/Helpers/EnumValues.cs:37` | `WildSpawn` | método | `IsGoons` | public static | |
| `SAIN/Helpers/EnumValues.cs:42` | `WildSpawn` | campo | `Scavs` | public static | |
| `SAIN/Helpers/EnumValues.cs:51` | `WildSpawn` | campo | `Goons` | public static | |
| `SAIN/Helpers/EnumValues.cs:53` | `WildSpawn` | campo | `Bosses` | public static | |
| `SAIN/Helpers/EnumValues.cs:54` | `WildSpawn` | campo | `Followers` | public static | |
| `SAIN/Helpers/EnumValues.cs:57` | `EnumValues` | método | `Parse` | public static | |
| `SAIN/Helpers/EnumValues.cs:62` | `EnumValues` | campo | `Difficulties` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:69` | `EnumValues` | campo | `WildSpawnTypes` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:71` | `EnumValues` | campo | `AmmoCalibers` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:72` | `EnumValues` | campo | `WeaponClasses` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:74` | `EnumValues` | campo | `Personalities` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:76` | `EnumValues` | campo | `SoloDecisions` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:77` | `EnumValues` | campo | `SquadDecisions` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:78` | `EnumValues` | campo | `SelfDecisions` | public static readonly | |
| `SAIN/Helpers/EnumValues.cs:80` | `EnumValues` | método | `ParseCaliber` | public static | |
| `SAIN/Helpers/EnumValues.cs:90` | `EnumValues` | método | `ParseWeaponClass` | public static | |
| `SAIN/Helpers/EnumValues.cs:100` | `EnumValues` | método | `TryParse` | public static | |
| `SAIN/Helpers/EnumValues.cs:111` | `EnumValues` | método | `GetEnum` | public static | |
| `SAIN/Helpers/Extensions.cs:17` | `Extensions` | método | `CalcPathLength` | public static | |
| `SAIN/Helpers/Extensions.cs:27` | `Extensions` | método | `IsLegs` | public static | |
| `SAIN/Helpers/Extensions.cs:40` | `Extensions` | método | `IsPMC` | public static | |
| `SAIN/Helpers/Extensions.cs:53` | `Extensions` | método | `Convert` | public static | |
| `SAIN/Helpers/Extensions.cs:68` | `Extensions` | método | `Convert` | public static | |
| `SAIN/Helpers/Extensions.cs:83` | `Extensions` | método | `IsGunShot` | public static | |
| `SAIN/Helpers/Extensions.cs:96` | `Extensions` | método | `Sqr` | public static | |
| `SAIN/Helpers/Extensions.cs:101` | `Extensions` | método | `Scale0to1` | public static | |
| `SAIN/Helpers/Extensions.cs:106` | `Extensions` | método | `Scale` | public static | |
| `SAIN/Helpers/Extensions.cs:111` | `Extensions` | método | `Randomize` | public static | |
| `SAIN/Helpers/Extensions.cs:116` | `Extensions` | método | `Random` | public static | |
| `SAIN/Helpers/Extensions.cs:121` | `Extensions` | método | `Round` | public static | |
| `SAIN/Helpers/Extensions.cs:126` | `Extensions` | método | `Round10` | public static | |
| `SAIN/Helpers/Extensions.cs:131` | `Extensions` | método | `Round100` | public static | |
| `SAIN/Helpers/Extensions.cs:136` | `Extensions` | método | `Round1000` | public static | |
| `SAIN/Helpers/HelpersGClass.cs:30` | `TemporaryStatModifiers` | construtor | `TemporaryStatModifiers` |  | |
| `SAIN/Helpers/HelpersGClass.cs:52` | `TemporaryStatModifiers` | campo | `Modifiers` | public | |
| `SAIN/Helpers/HelpersGClass.cs:57` | `CoreOverrides` | campo | `README` | public | |
| `SAIN/Helpers/HelpersGClass.cs:59` | `CoreOverrides` | campo | `SCAV_GROUPS_TOGETHER` | public | |
| `SAIN/Helpers/HelpersGClass.cs:60` | `CoreOverrides` | campo | `DIST_NOT_TO_GROUP` | public | |
| `SAIN/Helpers/HelpersGClass.cs:61` | `CoreOverrides` | campo | `CAN_SHOOT_TO_HEAD` | public | |
| `SAIN/Helpers/HelpersGClass.cs:62` | `CoreOverrides` | campo | `SOUND_DOOR_OPEN_METERS` | public | |
| `SAIN/Helpers/HelpersGClass.cs:63` | `CoreOverrides` | campo | `SOUND_DOOR_BREACH_METERS` | public | |
| `SAIN/Helpers/HelpersGClass.cs:64` | `CoreOverrides` | campo | `JUMP_SPREAD_DIST` | public | |
| `SAIN/Helpers/HelpersGClass.cs:65` | `CoreOverrides` | campo | `BASE_WALK_SPEREAD2` | public | |
| `SAIN/Helpers/HelpersGClass.cs:66` | `CoreOverrides` | campo | `GRENADE_PRECISION` | public | |
| `SAIN/Helpers/HelpersGClass.cs:67` | `CoreOverrides` | campo | `PRONE_POSE` | public | |
| `SAIN/Helpers/HelpersGClass.cs:68` | `CoreOverrides` | campo | `MOVE_COEF` | public | |
| `SAIN/Helpers/HelpersGClass.cs:69` | `CoreOverrides` | campo | `LOWER_POSE` | public | |
| `SAIN/Helpers/HelpersGClass.cs:70` | `CoreOverrides` | campo | `MAX_POSE` | public | |
| `SAIN/Helpers/HelpersGClass.cs:71` | `CoreOverrides` | campo | `FLARE_POWER` | public | |
| `SAIN/Helpers/HelpersGClass.cs:72` | `CoreOverrides` | campo | `FLARE_TIME` | public | |
| `SAIN/Helpers/HelpersGClass.cs:73` | `CoreOverrides` | campo | `SHOOT_TO_CHANGE_RND_PART_DELTA` | public | |
| `SAIN/Helpers/HelpersGClass.cs:78` | `EFTCoreSettings` | construtor | `EFTCoreSettings` |  | |
| `SAIN/Helpers/HelpersGClass.cs:87` | `EFTCoreSettings` | campo | `_overrides` | private static | |
| `SAIN/Helpers/HelpersGClass.cs:89` | `EFTCoreSettings` | método | `UpdateCoreSettings` | public static | |
| `SAIN/Helpers/HelpersGClass.cs:124` | `EFTCoreSettings` | método | `UpdateArmorClassCoef` | public static | |
| `SAIN/Helpers/HelpersGClass.cs:129` | `EFTCoreSettings` | campo | `Core` | public | |
| `SAIN/Helpers/HelpersGClass.cs:135` | `EFTBotSettings` | construtor | `EFTBotSettings` |  | |
| `SAIN/Helpers/HelpersGClass.cs:137` | `EFTBotSettings` | construtor | `EFTBotSettings` |  | |
| `SAIN/Helpers/HelpersGClass.cs:148` | `EFTBotSettings` | campo | `Name` | public | |
| `SAIN/Helpers/HelpersGClass.cs:151` | `EFTBotSettings` | campo | `WildSpawnType` | public | |
| `SAIN/Helpers/HelpersGClass.cs:154` | `EFTBotSettings` | campo | `Settings` | public | |
| `SAIN/Helpers/JsonUtility.cs:20` | `JsonUtility` | campo | `FileAndFolderNames` | public static readonly | |
| `SAIN/Helpers/JsonUtility.cs:26` | `JsonUtility` | campo | `JsonSerializerSettings` | private static readonly | |
| `SAIN/Helpers/JsonUtility.cs:32` | `JsonUtility` | campo | `PresetsFolder` | public const | |
| `SAIN/Helpers/JsonUtility.cs:33` | `JsonUtility` | campo | `JsonExtension` | public const | |
| `SAIN/Helpers/JsonUtility.cs:34` | `JsonUtility` | campo | `Info` | public const | |
| `SAIN/Helpers/JsonUtility.cs:36` | `JsonUtility` | método | `SaveObjectToJson` | public static | |
| `SAIN/Helpers/JsonUtility.cs:61` | `JsonUtility` | método | `DoesFileExist` | public static | |
| `SAIN/Helpers/JsonUtility.cs:74` | `Load` | método | `LoadCustomPresetOptions` | public static | |
| `SAIN/Helpers/JsonUtility.cs:101` | `Load` | método | `LoadStealthValues` | public static | |
| `SAIN/Helpers/JsonUtility.cs:114` | `Load` | método | `DeserializeObject` | public static | |
| `SAIN/Helpers/JsonUtility.cs:119` | `Load` | método | `LoadTextFile` | public static | |
| `SAIN/Helpers/JsonUtility.cs:135` | `Load` | método | `LoadJsonFile` | public static | |
| `SAIN/Helpers/JsonUtility.cs:141` | `Load` | método | `LoadObject` | public static | |
| `SAIN/Helpers/JsonUtility.cs:158` | `JsonUtility` | método | `DeletePreset` | public static | |
| `SAIN/Helpers/JsonUtility.cs:167` | `JsonUtility` | método | `CheckCreateFolder` | private static | |
| `SAIN/Helpers/JsonUtility.cs:175` | `JsonUtility` | método | `CreateFolder` | public static | |
| `SAIN/Helpers/JsonUtility.cs:181` | `JsonUtility` | método | `DoesFolderExist` | public static | |
| `SAIN/Helpers/JsonUtility.cs:187` | `JsonUtility` | método | `GetFoldersPath` | public static | |
| `SAIN/Helpers/JsonUtility.cs:193` | `JsonUtility` | método | `GetPath` | private static | |
| `SAIN/Helpers/JsonUtility.cs:203` | `JsonUtility` | método | `GetSAINPluginPath` | public static | |
| `SAIN/Helpers/ListHelpers.cs:8` | `ListHelpers` | método | `FilterByPredicateNonAlloc` | public static | |
| `SAIN/Helpers/ListHelpers.cs:21` | `ListHelpers` | método | `PopulateKeys` | public static | |
| `SAIN/Helpers/ListHelpers.cs:34` | `ListHelpers` | método | `CloneEntries` | public static | |
| `SAIN/Helpers/MathHelpers.cs:8` | `MathHelpers` | método | `ClampObject` | public static | |
| `SAIN/Helpers/NavMeshHelpers.cs:11` | `NavMeshHelpers` | método | `DoesCompletePathExist` | public static | |
| `SAIN/Helpers/NavMeshHelpers.cs:17` | `NavMeshHelpers` | método | `GetNearbyNavMeshPoint` | public static | |
| `SAIN/Helpers/NavMeshHelpers.cs:27` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | |
| `SAIN/Helpers/NavMeshHelpers.cs:36` | `NavMeshHelpers` | método | `GetNavMeshTestPoints` | public static | |
| `SAIN/Helpers/Reflection.cs:8` | `Reflection` | método | `GetFieldsInType` | public static | |
| `SAIN/Helpers/Reflection.cs:13` | `Reflection` | método | `GetStaticValue` | public static | |
| `SAIN/Helpers/SAINSoundTypeHandler.cs:8` | `SAINSoundTypeHandler` | método | `AISoundFileChecker` | public static | |
| `SAIN/Helpers/ShootHelpers.cs:8` | `Shoot` | método | `FullAutoBurstLength` | public static | |
| `SAIN/Helpers/ShootHelpers.cs:42` | `Shoot` | método | `InverseScaleWithLogisticFunction` | public static | |
| `SAIN/Helpers/Vector.cs:10` | `Vector` | método | `FindFlatSignedAngle` | public static | |
| `SAIN/Helpers/Vector.cs:18` | `Vector` | método | `Raycast` | public static | |
| `SAIN/Helpers/Vector.cs:24` | `Vector` | método | `DangerPoint` | public static | |
| `SAIN/Helpers/Vector.cs:37` | `Vector` | método | `CheckThreePoints` | private static | |
| `SAIN/Helpers/Vector.cs:64` | `Vector` | método | `CalculateForce` | private static | |
| `SAIN/Helpers/Vector.cs:80` | `Vector` | método | `CanShootToTarget` | public static | |
| `SAIN/Helpers/Vector.cs:107` | `Vector` | método | `Rotate` | public static | |
| `SAIN/Helpers/Vector.cs:112` | `Vector` | método | `RandomRange` | public static | |
| `SAIN/Helpers/Vector.cs:117` | `Vector` | método | `IsAngLessNormalized` | public static | |
| `SAIN/Helpers/Vector.cs:122` | `Vector` | método | `NormalizeFastSelf` | public static | |
| `SAIN/Helpers/Vector.cs:131` | `Vector` | método | `RotateOnAngUp` | public static | |
| `SAIN/Helpers/Events/ToggleEvent.cs:8` | `ToggleEventBase` | propriedade | `Value` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:10` | `ToggleEventBase` | construtor | `ToggleEventBase` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:15` | `ToggleEventBase` | método | `SetValue` | protected virtual | |
| `SAIN/Helpers/Events/ToggleEvent.cs:23` | `ToggleEventTimeTrackBase` | construtor | `ToggleEventTimeTrackBase` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:26` | `ToggleEventTimeTrackBase` | propriedade | `TimeLastTrue` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:27` | `ToggleEventTimeTrackBase` | propriedade | `TimeLastFalse` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:38` | `ToggleEventTimeTrackBase` | método | `SetValue` | protected override | |
| `SAIN/Helpers/Events/ToggleEvent.cs:55` | `ToggleEventForObjectTimeTracked` | campo | `OnToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:57` | `ToggleEventForObjectTimeTracked` | método | `CheckToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:66` | `ToggleEventForObjectTimeTracked` | campo | `Object` | private readonly | |
| `SAIN/Helpers/Events/ToggleEvent.cs:68` | `ToggleEventForObjectTimeTracked` | construtor | `ToggleEventForObjectTimeTracked` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:77` | `ToggleEventForObject` | campo | `OnToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:79` | `ToggleEventForObject` | método | `CheckToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:90` | `ToggleEventForObject` | campo | `Object` | private readonly | |
| `SAIN/Helpers/Events/ToggleEvent.cs:92` | `ToggleEventForObject` | construtor | `ToggleEventForObject` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:101` | `ToggleEvent` | campo | `OnToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:103` | `ToggleEvent` | método | `CheckToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:112` | `ToggleEvent` | construtor | `ToggleEvent` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:118` | `ToggleEventTimeTracked` | campo | `OnToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:120` | `ToggleEventTimeTracked` | método | `CheckToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:129` | `ToggleEventTimeTracked` | construtor | `ToggleEventTimeTracked` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:135` | `ToggleEvent` | campo | `OnToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:137` | `ToggleEvent` | propriedade | `TypeValue` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:139` | `ToggleEvent` | método | `CheckToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:149` | `ToggleEvent` | construtor | `ToggleEvent` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:155` | `ToggleEvent` | campo | `OnToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:157` | `ToggleEvent` | método | `CheckToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:166` | `ToggleEvent` | construtor | `ToggleEvent` |  | |
| `SAIN/Helpers/Events/ToggleEvent.cs:172` | `ToggleEvent` | campo | `OnToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:174` | `ToggleEvent` | método | `CheckToggle` | public | |
| `SAIN/Helpers/Events/ToggleEvent.cs:183` | `ToggleEvent` | construtor | `ToggleEvent` |  | |
| `SAIN/Interop/SAINExternal.cs:16` | `SAINExternal` | método | `IgnoreHearing` | public static | |
| `SAIN/Interop/SAINExternal.cs:28` | `SAINExternal` | método | `GetPersonality` | public static | |
| `SAIN/Interop/SAINExternal.cs:38` | `SAINExternal` | método | `GetBotComponent` | private static | |
| `SAIN/Interop/SAINExternal.cs:47` | `SAINExternal` | método | `ExtractBot` | public static | |
| `SAIN/Interop/SAINExternal.cs:60` | `SAINExternal` | método | `GetExtractedBots` | public static | |
| `SAIN/Interop/SAINExternal.cs:82` | `SAINExternal` | método | `GetExtractionInfos` | public static | |
| `SAIN/Interop/SAINExternal.cs:104` | `SAINExternal` | método | `TrySetExfilForBot` | public static | |
| `SAIN/Interop/SAINExternal.cs:132` | `SAINExternal` | método | `TimeSinceSenseEnemy` | public static | |
| `SAIN/Interop/SAINExternal.cs:149` | `SAINExternal` | método | `IsPathTowardEnemy` | public static | |
| `SAIN/Interop/SAINExternal.cs:172` | `SAINExternal` | método | `CanBotQuest` | public static | |
| `SAIN/Interop/SAINExternal.cs:200` | `SAINExternal` | método | `IsQuestTowardTarget` | public static | |
| `SAIN/Interop/SAINExternal.cs:215` | `SAINExternal` | método | `IsBotSearching` | private static | |
| `SAIN/Interop/SAINExternal.cs:227` | `SAINExternal` | método | `IsBotInCombat` | private static | |
| `SAIN/Interop/SAINExternal.cs:229` | `SAINExternal` | campo | `TimeSinceSeenThreshold` | const | |
| `SAIN/Interop/SAINExternal.cs:230` | `SAINExternal` | campo | `TimeSinceHeardThreshold` | const | |
| `SAIN/Interop/SAINExternal.cs:231` | `SAINExternal` | campo | `TimeSinceUnderFireThreshold` | const | |
| `SAIN/Interop/SAINInterop.cs:18` | `SAINInterop` | campo | `_SAINLoadedChecked` | private static | |
| `SAIN/Interop/SAINInterop.cs:19` | `SAINInterop` | campo | `_SAINInteropInited` | private static | |
| `SAIN/Interop/SAINInterop.cs:21` | `SAINInterop` | campo | `_IsSAINLoaded` | private static | |
| `SAIN/Interop/SAINInterop.cs:22` | `SAINInterop` | campo | `_SAINExternalType` | private static | |
| `SAIN/Interop/SAINInterop.cs:24` | `SAINInterop` | campo | `_ExtractBotMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:25` | `SAINInterop` | campo | `_SetExfilForBotMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:26` | `SAINInterop` | campo | `_IsPathTowardEnemyMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:27` | `SAINInterop` | campo | `_TimeSinceSenseEnemyMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:28` | `SAINInterop` | campo | `_CanBotQuestMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:29` | `SAINInterop` | campo | `_GetExtractedBotsMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:30` | `SAINInterop` | campo | `_GetExtractionInfosMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:31` | `SAINInterop` | campo | `_IgnoreHearingMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:32` | `SAINInterop` | campo | `_GetPersonalityMethod` | private static | |
| `SAIN/Interop/SAINInterop.cs:37` | `SAINInterop` | método | `IsSAINLoaded` | public static | |
| `SAIN/Interop/SAINInterop.cs:52` | `SAINInterop` | método | `Init` | public static | |
| `SAIN/Interop/SAINInterop.cs:93` | `SAINInterop` | método | `IgnoreHearing` | public static | |
| `SAIN/Interop/SAINInterop.cs:118` | `SAINInterop` | método | `GetPersonality` | public static | |
| `SAIN/Interop/SAINInterop.cs:145` | `SAINInterop` | método | `GetExtractedBots` | public static | |
| `SAIN/Interop/SAINInterop.cs:171` | `SAINInterop` | método | `GetExtractedBots` | public static | |
| `SAIN/Interop/SAINInterop.cs:195` | `SAINInterop` | método | `TryExtractBot` | public static | |
| `SAIN/Interop/SAINInterop.cs:213` | `SAINInterop` | método | `TrySetExfilForBot` | public static | |
| `SAIN/Interop/SAINInterop.cs:236` | `SAINInterop` | método | `IsPathTowardEnemy` | public static | |
| `SAIN/Interop/SAINInterop.cs:259` | `SAINInterop` | método | `CanBotQuest` | public static | |
| `SAIN/Interop/SAINInterop.cs:274` | `SAINInterop` | método | `TimeSinceSenseEnemy` | public static | |
| `SAIN/Interop/SAINInterop.cs:292` | `ExtractionInfo` | construtor | `ExtractionInfo` |  | |
| `SAIN/Interop/SAINInterop.cs:301` | `ExtractionInfo` | campo | `BotNickname` | public readonly | |
| `SAIN/Interop/SAINInterop.cs:302` | `ExtractionInfo` | campo | `ProfileID` | public readonly | |
| `SAIN/Interop/SAINInterop.cs:303` | `ExtractionInfo` | campo | `Reason` | public readonly | |
| `SAIN/Interop/SAINInterop.cs:304` | `ExtractionInfo` | campo | `ExtractionPoint` | public readonly | |
| `SAIN/Interop/SAINInterop.cs:305` | `ExtractionInfo` | campo | `TimeExtracted` | public readonly | |
| `SAIN/Layers/BotAction.cs:13` | `IBotAction` | propriedade | `Name` | public | |
| `SAIN/Layers/BotAction.cs:15` | `IBotAction` | método | `OnPathSteeringTicked` | public | |
| `SAIN/Layers/BotAction.cs:17` | `IBotAction` | método | `OnSteeringTicked` | public | |
| `SAIN/Layers/BotAction.cs:19` | `IBotAction` | método | `UpdateMovement` | public | |
| `SAIN/Layers/BotAction.cs:29` | `BotAction` | propriedade | `Name` | public | |
| `SAIN/Layers/BotAction.cs:31` | `BotAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/BotAction.cs:56` | `BotAction` | propriedade | `KnownEnemies` | protected | |
| `SAIN/Layers/BotAction.cs:58` | `BotAction` | método | `UpdateMovement` | public virtual | |
| `SAIN/Layers/BotAction.cs:60` | `BotAction` | método | `OnPathSteeringTicked` | public virtual | |
| `SAIN/Layers/BotAction.cs:65` | `BotAction` | método | `OnSteeringTicked` | public virtual | |
| `SAIN/Layers/BotAction.cs:72` | `BotAction` | método | `TryShootAnyTarget` | protected | |
| `SAIN/Layers/BotAction.cs:78` | `BotAction` | método | `Start` | public override | |
| `SAIN/Layers/BotAction.cs:84` | `BotAction` | método | `Stop` | public override | |
| `SAIN/Layers/BotAction.cs:86` | `BotAction` | campo | `_bot` | private | |
| `SAIN/Layers/DebugOverlay.cs:15` | `DebugOverlay` | método | `AddBaseInfo` | public static | |
| `SAIN/Layers/DebugOverlay.cs:216` | `DebugOverlay` | método | `AddMoveData` | public static | |
| `SAIN/Layers/DebugOverlay.cs:241` | `DebugOverlay` | método | `getEnemy2Show` | private static | |
| `SAIN/Layers/DebugOverlay.cs:284` | `DebugOverlay` | método | `decisionInfo` | private static | |
| `SAIN/Layers/DebugOverlay.cs:317` | `DebugOverlay` | método | `CreateEnemyInfo` | private static | |
| `SAIN/Layers/DebugOverlay.cs:436` | `DebugOverlay` | método | `addPlaceInfo` | private static | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:12` | `SAINAvoidThreatLayer` | campo | `Name` | public static readonly | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:14` | `SAINAvoidThreatLayer` | método | `GetNextAction` | public override | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:45` | `SAINAvoidThreatLayer` | método | `IsActive` | public override | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:58` | `SAINAvoidThreatLayer` | método | `CheckDecisionsForBot` | private static | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:68` | `SAINAvoidThreatLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Layers/SAINAvoidThreatLayer.cs:77` | `SAINAvoidThreatLayer` | campo | `_lastActionDecision` | private | |
| `SAIN/Layers/SAINLayer.cs:14` | `SAINLayer` | método | `BuildLayerName` | public static | |
| `SAIN/Layers/SAINLayer.cs:19` | `SAINLayer` | método | `GetBotComponent` | protected virtual | |
| `SAIN/Layers/SAINLayer.cs:32` | `SAINLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Layers/SAINLayer.cs:42` | `SAINLayer` | método | `CheckActiveChanged` | protected | |
| `SAIN/Layers/SAINLayer.cs:56` | `SAINLayer` | campo | `_wasActive` | private | |
| `SAIN/Layers/SAINLayer.cs:58` | `SAINLayer` | método | `BotDecisionMade` | private | |
| `SAIN/Layers/SAINLayer.cs:72` | `SAINLayer` | campo | `_actionReset` | private | |
| `SAIN/Layers/SAINLayer.cs:74` | `SAINLayer` | campo | `LayerName` | private readonly | |
| `SAIN/Layers/SAINLayer.cs:75` | `SAINLayer` | campo | `ELayer` | private readonly | |
| `SAIN/Layers/SAINLayer.cs:77` | `SAINLayer` | campo | `_currentLayerName` | private | |
| `SAIN/Layers/SAINLayer.cs:79` | `SAINLayer` | construtor | `SAINLayer` |  | |
| `SAIN/Layers/SAINLayer.cs:87` | `SAINLayer` | método | `OnLayerChanged` | private | |
| `SAIN/Layers/SAINLayer.cs:113` | `SAINLayer` | método | `SetLayer` | private | |
| `SAIN/Layers/SAINLayer.cs:128` | `SAINLayer` | método | `GetName` | public override | |
| `SAIN/Layers/SAINLayer.cs:138` | `SAINLayer` | propriedade | `Bot` | public | |
| `SAIN/Layers/SAINLayer.cs:140` | `SAINLayer` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:10` | `CombatSoloLayer` | campo | `Name` | public static readonly | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:12` | `CombatSoloLayer` | método | `GetNextAction` | public override | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:72` | `CombatSoloLayer` | método | `IsActive` | public override | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:85` | `CombatSoloLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:106` | `CombatSoloLayer` | campo | `_doSurgeryAction` | private | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:108` | `CombatSoloLayer` | campo | `_lastDecision` | private | |
| `SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:109` | `CombatSoloLayer` | campo | `_lastSelfDecision` | private | |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:10` | `DogFightAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:17` | `DogFightAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:27` | `DogFightAction` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Solo/DogFightAction.cs:33` | `DogFightAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs:9` | `FreezeAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/FreezeAction.cs:15` | `FreezeAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:9` | `FightZombiesAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:33` | `MeleeAttackAction` | construtor | `MeleeAttackAction` |  | |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:36` | `MeleeAttackAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:41` | `MeleeAttackAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:10` | `MoveToEngageAction` | campo | `RecalcPathTimer` | private | |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:12` | `MoveToEngageAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:93` | `MoveToEngageAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:101` | `MoveToEngageAction` | método | `CheckShoot` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:12` | `RushEnemyAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:19` | `RushEnemyAction` | método | `updateRushBehavior` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:37` | `RushEnemyAction` | método | `enemyInSight` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:48` | `RushEnemyAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:60` | `RushEnemyAction` | método | `checkJump` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:78` | `RushEnemyAction` | método | `checkJumpEnemyInSight` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:102` | `RushEnemyAction` | método | `checkUpdateMove` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:115` | `RushEnemyAction` | campo | `_lastMovePos` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:117` | `RushEnemyAction` | campo | `CHANGE_MOVE_THRESHOLD` | private const | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:119` | `RushEnemyAction` | campo | `TryJumpTimer` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:121` | `RushEnemyAction` | método | `updateMove` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:158` | `RushEnemyAction` | campo | `_shallBunnyHop` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:159` | `RushEnemyAction` | campo | `_updateMoveTime` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:161` | `RushEnemyAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:172` | `RushEnemyAction` | campo | `_enemy` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:173` | `RushEnemyAction` | campo | `_shallTryJump` | private | |
| `SAIN/Layers/Combat/Solo/RushEnemyAction.cs:175` | `RushEnemyAction` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:19` | `SearchAction` | campo | `_subscribed` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:20` | `SearchAction` | campo | `_nextCheckWeaponTime` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:21` | `SearchAction` | campo | `_haveTalked` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:22` | `SearchAction` | campo | `_sprintEnabled` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:23` | `SearchAction` | campo | `_sprintTimer` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:29` | `SearchAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:36` | `SearchAction` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:43` | `SearchAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:67` | `SearchAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:94` | `SearchAction` | método | `checkClearEnemy` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:106` | `SearchAction` | método | `enemyChanged` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:119` | `SearchAction` | método | `clearSearchTarget` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:124` | `SearchAction` | método | `setTargetEnemy` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:143` | `SearchAction` | método | `setSearchTarget` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:148` | `SearchAction` | método | `talk` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:167` | `SearchAction` | método | `checkWeapon` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:186` | `SearchAction` | método | `checkShouldSprint` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:238` | `SearchAction` | método | `subscribeToBotEvents` | private | |
| `SAIN/Layers/Combat/Solo/SearchAction.cs:248` | `SearchAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:13` | `StandAndShootAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:22` | `StandAndShootAction` | campo | `shallMoveShoot` | private | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:24` | `StandAndShootAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:26` | `StandAndShootAction` | campo | `STAND_AND_SHOOT_HOLDLEAN_DURATION` | const | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:36` | `StandAndShootAction` | método | `moveShoot` | private | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:49` | `StandAndShootAction` | método | `FindSwingMovePosition` | private static | |
| `SAIN/Layers/Combat/Solo/StandAndShootAction.cs:81` | `StandAndShootAction` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:9` | `ThrowGrenadeAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:17` | `ThrowGrenadeAction` | campo | `StartTime` | private | |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:18` | `ThrowGrenadeAction` | campo | `Stopped` | private | |
| `SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:20` | `ThrowGrenadeAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:11` | `DoSurgeryAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:16` | `DoSurgeryAction` | método | `checkDoSurgery` | private | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:48` | `DoSurgeryAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:54` | `DoSurgeryAction` | método | `onSurgeryDone` | private | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:72` | `DoSurgeryAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:80` | `DoSurgeryAction` | campo | `_startSurgeryTime` | private | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:81` | `DoSurgeryAction` | campo | `_actionStartedTime` | private | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:83` | `DoSurgeryAction` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:94` | `DoSurgeryAction` | campo | `SurgeryParts` | private static readonly | |
| `SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:103` | `DoSurgeryAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:14` | `SeekCoverAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:49` | `SeekCoverAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:64` | `SeekCoverAction` | método | `checkSetLean` | private | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:91` | `SeekCoverAction` | método | `setLean` | private | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:120` | `SeekCoverAction` | campo | `RAYCAST_LEAN_HITOBJECT_DIST` | private const | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:122` | `SeekCoverAction` | método | `checkLeanIntoObject` | private | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:137` | `SeekCoverAction` | método | `ShallHoldLean` | private | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:159` | `SeekCoverAction` | campo | `CurrentLean` | private | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:160` | `SeekCoverAction` | campo | `ChangeLeanTimer` | private | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:162` | `SeekCoverAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:169` | `SeekCoverAction` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:177` | `SeekCoverAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:13` | `ShiftCoverAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:36` | `ShiftCoverAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:43` | `ShiftCoverAction` | método | `GetSpeed` | private | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:49` | `ShiftCoverAction` | método | `GetPose` | private | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:55` | `ShiftCoverAction` | método | `FindPointToGo` | private | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:102` | `ShiftCoverAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:108` | `ShiftCoverAction` | campo | `UsedPoints` | private readonly | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:109` | `ShiftCoverAction` | campo | `NewPoint` | private | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:111` | `ShiftCoverAction` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:118` | `ShiftCoverAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:12` | `CombatSquadLayer` | campo | `Name` | public static readonly | |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:14` | `CombatSquadLayer` | método | `GetNextAction` | public override | |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:46` | `CombatSquadLayer` | método | `IsActive` | public override | |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:75` | `CombatSquadLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:89` | `CombatSquadLayer` | campo | `LastActionDecision` | private | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:11` | `FollowSearchParty` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:34` | `FollowSearchParty` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:46` | `FollowSearchParty` | método | `MoveToLead` | private | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:91` | `FollowSearchParty` | método | `GetPosNearLead` | private | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:111` | `FollowSearchParty` | campo | `_nextUpdatePosTime` | private | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:112` | `FollowSearchParty` | campo | `_LastLeadPos` | private | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:114` | `FollowSearchParty` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:121` | `FollowSearchParty` | campo | `_enemy` | private | |
| `SAIN/Layers/Combat/Squad/FollowSearchParty.cs:123` | `FollowSearchParty` | método | `Stop` | public override | |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:10` | `RegroupAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:41` | `RegroupAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Squad/RegroupAction.cs:54` | `RegroupAction` | campo | `_nextChangeSprintTime` | private | |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:9` | `SuppressAction` | método | `Update` | public override | |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:22` | `SuppressAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:44` | `SuppressAction` | método | `Start` | public override | |
| `SAIN/Layers/Combat/Squad/SuppressAction.cs:49` | `SuppressAction` | método | `Stop` | public override | |
| `SAIN/Layers/Debug/CrawlAction.cs:11` | `CrawlAction` | método | `Update` | public override | |
| `SAIN/Layers/Debug/CrawlAction.cs:27` | `CrawlAction` | método | `OnSteeringTicked` | public override | |
| `SAIN/Layers/Debug/CrawlAction.cs:32` | `CrawlAction` | campo | `_runDestination` | private | |
| `SAIN/Layers/Debug/CrawlAction.cs:33` | `CrawlAction` | campo | `nextRandomRunTime` | private | |
| `SAIN/Layers/Debug/CrawlAction.cs:35` | `CrawlAction` | método | `FindRandomPlace` | private | |
| `SAIN/Layers/Debug/CrawlAction.cs:54` | `CrawlAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Debug/DebugLayer.cs:9` | `DebugLayer` | construtor | `DebugLayer` |  | |
| `SAIN/Layers/Debug/DebugLayer.cs:12` | `DebugLayer` | campo | `Name` | public static readonly | |
| `SAIN/Layers/Debug/DebugLayer.cs:14` | `DebugLayer` | método | `GetNextAction` | public override | |
| `SAIN/Layers/Debug/DebugLayer.cs:34` | `DebugLayer` | método | `IsActive` | public override | |
| `SAIN/Layers/Debug/DebugLayer.cs:48` | `DebugLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Layers/Debug/RunningAction.cs:11` | `RunningAction` | método | `Update` | public override | |
| `SAIN/Layers/Debug/RunningAction.cs:39` | `RunningAction` | campo | `_runDestination` | private | |
| `SAIN/Layers/Debug/RunningAction.cs:40` | `RunningAction` | campo | `nextRandomRunTime` | private | |
| `SAIN/Layers/Debug/RunningAction.cs:42` | `RunningAction` | método | `findRandomPlace` | private | |
| `SAIN/Layers/Debug/RunningAction.cs:61` | `RunningAction` | método | `BuildDebugText` | public override | |
| `SAIN/Layers/Extract/ExtractAction.cs:17` | `ExtractAction` | propriedade | `MinDistanceToStartExtract` | public static | |
| `SAIN/Layers/Extract/ExtractAction.cs:24` | `ExtractAction` | método | `Start` | public override | |
| `SAIN/Layers/Extract/ExtractAction.cs:30` | `ExtractAction` | método | `Stop` | public override | |
| `SAIN/Layers/Extract/ExtractAction.cs:37` | `ExtractAction` | método | `Update` | public override | |
| `SAIN/Layers/Extract/ExtractAction.cs:100` | `ExtractAction` | método | `SetStatus` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:105` | `ExtractAction` | campo | `_sayExitLocatedTime` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:107` | `ExtractAction` | método | `IsFightingEnemy` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:112` | `ExtractAction` | campo | `shallSprint` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:114` | `ExtractAction` | método | `MoveToExtract` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:171` | `ExtractAction` | método | `shouldStartExtract` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:190` | `ExtractAction` | método | `canMoveToExtract` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:220` | `ExtractAction` | método | `StartExtract` | public | |
| `SAIN/Layers/Extract/ExtractAction.cs:260` | `ExtractAction` | método | `ActivateExfil` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:293` | `ExtractAction` | campo | `ExtractStarted` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:294` | `ExtractAction` | campo | `ReCalcPathTimer` | private | |
| `SAIN/Layers/Extract/ExtractAction.cs:295` | `ExtractAction` | campo | `ExtractTimer` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:13` | `ExtractLayer` | campo | `Name` | public static readonly | |
| `SAIN/Layers/Extract/ExtractLayer.cs:15` | `ExtractLayer` | construtor | `ExtractLayer` |  | |
| `SAIN/Layers/Extract/ExtractLayer.cs:18` | `ExtractLayer` | método | `GetNextAction` | public override | |
| `SAIN/Layers/Extract/ExtractLayer.cs:23` | `ExtractLayer` | método | `IsActive` | public override | |
| `SAIN/Layers/Extract/ExtractLayer.cs:36` | `ExtractLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Layers/Extract/ExtractLayer.cs:45` | `ExtractLayer` | método | `allowedToExtract` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:52` | `ExtractLayer` | método | `hasExtractReason` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:57` | `ExtractLayer` | método | `hasExtractLocation` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:76` | `ExtractLayer` | método | `IsInExtractArea` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:82` | `ExtractLayer` | método | `ExtractFromTime` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:105` | `ExtractLayer` | método | `ExtractFromInjury` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:133` | `ExtractLayer` | campo | `_nextSayImLeavingTime` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:134` | `ExtractLayer` | campo | `_nextSayNeedMedsTime` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:137` | `ExtractLayer` | método | `ExtractFromLoot` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:165` | `ExtractLayer` | campo | `_loggedExtractLoot` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:167` | `ExtractLayer` | propriedade | `FullOnLoot` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:169` | `ExtractLayer` | campo | `SAINLootingBotsIntegration` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:171` | `ExtractLayer` | método | `HasActiveThreat` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:180` | `ExtractLayer` | método | `ExtractFromExternal` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:194` | `ExtractLayer` | campo | `_loggedExtractExternal` | private | |
| `SAIN/Layers/Extract/ExtractLayer.cs:195` | `ExtractLayer` | campo | `Logged` | private | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:12` | `LootingBotsInterop` | campo | `_LootingBotsLoadedChecked` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:13` | `LootingBotsInterop` | campo | `_LootingBotsInteropInited` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:15` | `LootingBotsInterop` | campo | `_IsLootingBotsLoaded` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:16` | `LootingBotsInterop` | campo | `_LootingBotsExternalType` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:17` | `LootingBotsInterop` | campo | `_ForceBotToScanLootMethod` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:18` | `LootingBotsInterop` | campo | `_PreventBotFromLootingMethod` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:19` | `LootingBotsInterop` | campo | `_CheckIfInventoryFullMethod` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:20` | `LootingBotsInterop` | campo | `_GetNetLootValueMethod` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:21` | `LootingBotsInterop` | campo | `_GetItemPriceMethod` | private static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:27` | `LootingBotsInterop` | método | `IsLootingBotsLoaded` | public static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:43` | `LootingBotsInterop` | método | `Init` | public static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:75` | `LootingBotsInterop` | método | `TryForceBotToScanLoot` | public static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:94` | `LootingBotsInterop` | método | `TryPreventBotFromLooting` | public static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:111` | `LootingBotsInterop` | método | `CheckIfInventoryFull` | public static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:128` | `LootingBotsInterop` | método | `GetNetLootValue` | public static | |
| `SAIN/Layers/Extract/LootingBotsInterop.cs:146` | `LootingBotsInterop` | método | `GetItemPrice` | public static | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:10` | `SAINLootingBotsIntegration` | construtor | `SAINLootingBotsIntegration` |  | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:17` | `SAINLootingBotsIntegration` | método | `Update` | public | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:23` | `SAINLootingBotsIntegration` | campo | `BotOwner` | private readonly | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:24` | `SAINLootingBotsIntegration` | campo | `SAIN` | private readonly | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:26` | `SAINLootingBotsIntegration` | método | `CheckStatus` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:37` | `SAINLootingBotsIntegration` | método | `CanExtractFromLootValue` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:46` | `SAINLootingBotsIntegration` | método | `GetMinNetLootValue` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:59` | `SAINLootingBotsIntegration` | método | `UpdateLootingBotsInfo` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:73` | `SAINLootingBotsIntegration` | método | `GetItemPrice` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:79` | `SAINLootingBotsIntegration` | propriedade | `FullOnLoot` | public | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:80` | `SAINLootingBotsIntegration` | propriedade | `NetLootValue` | public | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:81` | `SAINLootingBotsIntegration` | propriedade | `FullInventory` | public | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:83` | `SAINLootingBotsIntegration` | campo | `UpdateInfoTimer` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:85` | `SAINLootingBotsIntegration` | campo | `randomizationFactor` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:86` | `SAINLootingBotsIntegration` | propriedade | `MinLootValPMC` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:87` | `SAINLootingBotsIntegration` | propriedade | `MinLootValSCAV` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:88` | `SAINLootingBotsIntegration` | propriedade | `MinLootValOther` | private | |
| `SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:89` | `SAINLootingBotsIntegration` | propriedade | `MinLootValException` | private | |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:9` | `FlashBangedLayer` | campo | `Name` | public static readonly | |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:11` | `FlashBangedLayer` | construtor | `FlashBangedLayer` |  | |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:14` | `FlashBangedLayer` | método | `GetNextAction` | public override | |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:19` | `FlashBangedLayer` | método | `IsActive` | public override | |
| `SAIN/Layers/Flashbanged/PeacefulLayer.cs:32` | `FlashBangedLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:13` | `PeacefulLayer` | campo | `Name` | public static readonly | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:15` | `PeacefulLayer` | construtor | `PeacefulLayer` |  | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:18` | `PeacefulLayer` | método | `GetNextAction` | public override | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:23` | `PeacefulLayer` | método | `IsActive` | public override | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:36` | `PeacefulLayer` | método | `allowedToExtract` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:43` | `PeacefulLayer` | método | `hasExtractReason` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:48` | `PeacefulLayer` | método | `hasExtractLocation` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:67` | `PeacefulLayer` | método | `IsInExtractArea` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:73` | `PeacefulLayer` | método | `ExtractFromTime` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:96` | `PeacefulLayer` | método | `ExtractFromInjury` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:124` | `PeacefulLayer` | campo | `_nextSayImLeavingTime` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:125` | `PeacefulLayer` | campo | `_nextSayNeedMedsTime` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:128` | `PeacefulLayer` | método | `ExtractFromLoot` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:156` | `PeacefulLayer` | campo | `_loggedExtractLoot` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:158` | `PeacefulLayer` | propriedade | `FullOnLoot` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:160` | `PeacefulLayer` | campo | `SAINLootingBotsIntegration` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:162` | `PeacefulLayer` | método | `HasActiveThreat` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:171` | `PeacefulLayer` | método | `ExtractFromExternal` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:185` | `PeacefulLayer` | campo | `_loggedExtractExternal` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:186` | `PeacefulLayer` | campo | `Logged` | private | |
| `SAIN/Layers/Peace/PeacefulLayer.cs:188` | `PeacefulLayer` | método | `IsCurrentActionEnding` | public override | |
| `SAIN/Models/Direction/DirectionCache.cs:10` | `DirectionCache` | propriedade | `Direction` | public | |
| `SAIN/Models/Direction/DirectionCache.cs:11` | `DirectionCache` | propriedade | `DirectionNormalized` | public | |
| `SAIN/Models/Direction/DirectionCache.cs:12` | `DirectionCache` | propriedade | `Magnitude` | public | |
| `SAIN/Models/Direction/DirectionCache.cs:13` | `DirectionCache` | propriedade | `SqrMagnitude` | public | |
| `SAIN/Models/Direction/DirectionCache.cs:15` | `DirectionCache` | construtor | `DirectionCache` |  | |
| `SAIN/Models/Direction/DirectionCache.cs:25` | `DirectionCache` | construtor | `DirectionCache` |  | |
| `SAIN/Models/Direction/DirectionData.cs:11` | `DirectionData` | propriedade | `Position` | public | |
| `SAIN/Models/Direction/DirectionData.cs:12` | `DirectionData` | propriedade | `Direction` | public | |
| `SAIN/Models/Direction/DirectionData.cs:13` | `DirectionData` | propriedade | `DirectionNormalized` | public | |
| `SAIN/Models/Direction/DirectionData.cs:14` | `DirectionData` | propriedade | `Distance` | public | |
| `SAIN/Models/Direction/DirectionData.cs:15` | `DirectionData` | propriedade | `Dot` | public | |
| `SAIN/Models/Direction/DirectionData.cs:16` | `DirectionData` | propriedade | `HorizontalAngle` | public | |
| `SAIN/Models/Direction/DirectionData.cs:17` | `DirectionData` | propriedade | `VerticalAngle` | public | |
| `SAIN/Models/Direction/DirectionData.cs:18` | `DirectionData` | propriedade | `YDifference` | public | |
| `SAIN/Models/Direction/DirectionData.cs:20` | `DirectionData` | método | `Update` | public | |
| `SAIN/Models/Direction/DirectionData.cs:27` | `DirectionData` | método | `UpdateDotProductAndCalcNormal` | public | |
| `SAIN/Models/Direction/DirectionData.cs:32` | `DirectionData` | método | `UpdateDotProduct` | public | |
| `SAIN/Models/Direction/DirectionData.cs:40` | `DirectionData` | método | `UpdateDotProduct` | public | |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:9` | `PlayerDirectionData` | propriedade | `OwnerViewPosition` | public | |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:10` | `PlayerDirectionData` | propriedade | `OwnerPosition` | public | |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:11` | `PlayerDirectionData` | propriedade | `OwnerLookDirection` | public | |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:13` | `PlayerDirectionData` | propriedade | `MainDirectionData` | public | |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:10` | `PlayerDistanceData` | construtor | `PlayerDistanceData` |  | |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:15` | `PlayerDistanceData` | método | `SetPlayerDirectionData` | public | |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:20` | `PlayerDistanceData` | propriedade | `Data` | public | |
| `SAIN/Models/PlayerData/PlayerHeadData.cs:7` | `PlayerHeadData` | propriedade | `HeadLookDirection` | public | |
| `SAIN/Models/PlayerData/PlayerHeadData.cs:8` | `PlayerHeadData` | propriedade | `HeadPosition` | public | |
| `SAIN/Models/PlayerData/PlayerNavData.cs:8` | `PlayerNavData` | propriedade | `Status` | public | |
| `SAIN/Models/PlayerData/PlayerNavData.cs:13` | `PlayerNavData` | propriedade | `Position` | public | |
| `SAIN/Models/PlayerData/PlayerNavData.cs:18` | `PlayerNavData` | propriedade | `LastValidHit` | public | |
| `SAIN/Models/PlayerData/PlayerNavData.cs:20` | `PlayerNavData` | propriedade | `TimeLastOnNavMesh` | public | |
| `SAIN/Models/PlayerData/PlayerNavData.cs:21` | `PlayerNavData` | propriedade | `IsOnNavMesh` | public | |
| `SAIN/Models/PlayerData/PlayerNavData.cs:22` | `PlayerNavData` | propriedade | `NextCheckTime` | public | |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:7` | `PlayerVelocityData` | propriedade | `VelocityMagnitudeNormal` | public | |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:8` | `PlayerVelocityData` | propriedade | `VelocityMagnitude` | public | |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:9` | `PlayerVelocityData` | propriedade | `Velocity` | public | |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:10` | `PlayerWeaponData` | propriedade | `FirePort` | public | |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:15` | `PlayerWeaponData` | propriedade | `PointDirection` | public | |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:20` | `PlayerWeaponData` | propriedade | `WeaponRoot` | public | |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:25` | `PlayerWeaponData` | propriedade | `WeaponRootOffset` | public | |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:30` | `PlayerWeaponData` | propriedade | `WeaponRootHeightOffset` | public | |
| `SAIN/Models/Preset/Personalities/NicknamesModel.cs:7` | `NicknamesModel` | propriedade | `NicknamePersonalities` | public | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:16` | `PersonalityDictionary` | construtor | `PersonalityDictionary` |  | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:25` | `PersonalityDictionary` | campo | `_nicknames` | private static readonly | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:27` | `PersonalityDictionary` | método | `GetPersonality` | public | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:71` | `PersonalityDictionary` | método | `GetSettings` | public | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:80` | `PersonalityDictionary` | método | `checkForcePersonality` | private | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:94` | `PersonalityDictionary` | método | `setNicknamePersonality` | private | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:111` | `PersonalityDictionary` | método | `setBossPersonality` | private | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:120` | `PersonalityDictionary` | método | `canBotBePersonality` | private | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:146` | `PersonalityDictionary` | método | `checkRandomAssignment` | private | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:151` | `PersonalityDictionary` | método | `meetsRequirements` | private | |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:161` | `PersonalityDictionary` | método | `getChance` | private | |
| `SAIN/Models/Structs/DispersionValues.cs:5` | `DispersionValues` | campo | `MinAngle` | public | |
| `SAIN/Models/Structs/DispersionValues.cs:6` | `DispersionValues` | campo | `MaxAngle` | public | |
| `SAIN/Models/Structs/DispersionValues.cs:7` | `DispersionValues` | campo | `DistanceModifier` | public | |
| `SAIN/Models/Structs/DispersionValues.cs:8` | `DispersionValues` | campo | `VerticalModifier` | public | |
| `SAIN/Models/Structs/SAINBodyPart.cs:9` | `SAINBodyPart` | campo | `Type` | public readonly | |
| `SAIN/Models/Structs/SAINBodyPart.cs:10` | `SAINBodyPart` | campo | `Transform` | public readonly | |
| `SAIN/Models/Structs/SAINBodyPart.cs:11` | `SAINBodyPart` | campo | `Colliders` | public readonly | |
| `SAIN/Models/Structs/SAINBodyPart.cs:13` | `SAINBodyPart` | construtor | `SAINBodyPart` |  | |
| `SAIN/Models/Structs/SAINBodyPart.cs:23` | `SAINBodyPartRaycast` | campo | `PartType` | public | |
| `SAIN/Models/Structs/SAINBodyPart.cs:24` | `SAINBodyPartRaycast` | campo | `ColliderType` | public | |
| `SAIN/Models/Structs/SAINBodyPart.cs:25` | `SAINBodyPartRaycast` | campo | `CastPoint` | public | |
| `SAIN/Models/Structs/SAINHardCoverData.cs:5` | `SAINHardCoverData` | campo | `Id` | public | |
| `SAIN/Models/Structs/SAINHardCoverData.cs:6` | `SAINHardCoverData` | campo | `Height` | public | |
| `SAIN/Models/Structs/SAINHardCoverData.cs:7` | `SAINHardCoverData` | campo | `Value` | public | |
| `SAIN/Models/Structs/SAINHearingReport.cs:8` | `SAINHearingReport` | campo | `position` | public | |
| `SAIN/Models/Structs/SAINHearingReport.cs:9` | `SAINHearingReport` | campo | `soundType` | public | |
| `SAIN/Models/Structs/SAINHearingReport.cs:10` | `SAINHearingReport` | campo | `placeType` | public | |
| `SAIN/Models/Structs/SAINHearingReport.cs:11` | `SAINHearingReport` | campo | `isDanger` | public | |
| `SAIN/Models/Structs/SAINHearingReport.cs:12` | `SAINHearingReport` | campo | `shallReportToSquad` | public | |
| `SAIN/Patches/FixPatches.cs:18` | `RunToEnemyUpdatePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:24` | `RunToEnemyUpdatePatch` | método | `Patch` | public static | |
| `SAIN/Patches/FixPatches.cs:131` | `EnableVaultPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:137` | `EnableVaultPatch` | método | `Patch` | public static | |
| `SAIN/Patches/FixPatches.cs:150` | `FightShallReloadFixPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:156` | `FightShallReloadFixPatch` | método | `Patch` | public static | |
| `SAIN/Patches/FixPatches.cs:170` | `FixItemTakerPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:176` | `FixItemTakerPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/FixPatches.cs:185` | `FixItemTakerPatch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:191` | `FixItemTakerPatch2` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/FixPatches.cs:199` | `RotateClampPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:205` | `RotateClampPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/FixPatches.cs:216` | `BotGroupAddEnemyPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:222` | `BotGroupAddEnemyPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/FixPatches.cs:235` | `BotMemoryAddEnemyPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:241` | `BotMemoryAddEnemyPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/FixPatches.cs:254` | `StopSetToNavMeshPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:260` | `StopSetToNavMeshPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/FixPatches.cs:274` | `StopSetToNavMeshPatch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/FixPatches.cs:280` | `StopSetToNavMeshPatch2` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:22` | `Helpers` | método | `SetItemEquiped` | public static | |
| `SAIN/Patches/GenericPatches.cs:33` | `SetInHands_Empty` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:39` | `SetInHands_Empty` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:50` | `Proceed_Weapon_Patch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:57` | `Proceed_Weapon_Patch` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:65` | `SetInHands_Weapon_Stationary_Patch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:71` | `SetInHands_Weapon_Stationary_Patch` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:79` | `SetInHands_Knife_Patch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:86` | `SetInHands_Knife_Patch` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:94` | `SetInHands_Grenade_Patch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:101` | `SetInHands_Grenade_Patch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:117` | `SetInHands_Food_Patch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:130` | `SetInHands_Food_Patch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:146` | `SetInHands_Meds_Patch1` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:159` | `SetInHands_Meds_Patch1` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:180` | `SetInHands_Meds_Patch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:193` | `SetInHands_Meds_Patch2` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:214` | `SetInHands_QuickUse_Patch1` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:221` | `SetInHands_QuickUse_Patch1` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:229` | `SetInHands_QuickUse_Patch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:236` | `SetInHands_QuickUse_Patch2` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:248` | `BotOwnerActivatePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:254` | `BotOwnerActivatePatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:281` | `StopRequestExecutePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:287` | `StopRequestExecutePatch` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:311` | `SetEnvironmentPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:317` | `SetEnvironmentPatch` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:325` | `AddPointToSearchPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:331` | `AddPointToSearchPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:344` | `SetPanicPointPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:350` | `SetPanicPointPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:358` | `HaveSeenEnemyPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:364` | `HaveSeenEnemyPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/GenericPatches.cs:383` | `TurnDamnLightOffPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:389` | `TurnDamnLightOffPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:398` | `ShallKnowEnemyPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:404` | `ShallKnowEnemyPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/GenericPatches.cs:417` | `ShallKnowEnemyLatePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:423` | `ShallKnowEnemyLatePatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/GenericPatches.cs:436` | `GrenadeThrownActionPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:442` | `GrenadeThrownActionPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:458` | `GrenadeExplosionActionPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:464` | `GrenadeExplosionActionPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/GenericPatches.cs:476` | `BlockVoiceRequestsPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:482` | `BlockVoiceRequestsPatch` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:500` | `BlockGrenadeThrowRequestsPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:506` | `BlockGrenadeThrowRequestsPatch` | método | `Patch` | public static | |
| `SAIN/Patches/GenericPatches.cs:520` | `BlockRequestPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GenericPatches.cs:526` | `BlockRequestPatch` | método | `Patch` | public static | |
| `SAIN/Patches/HearingPatches.cs:18` | `GrenadeCollisionPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/HearingPatches.cs:24` | `GrenadeCollisionPatch` | método | `Patch` | public static | |
| `SAIN/Patches/HearingPatches.cs:31` | `GrenadeCollisionPatch` | campo | `_defaultRolloff` | private static | |
| `SAIN/Patches/HearingPatches.cs:32` | `GrenadeCollisionPatch` | campo | `ROLLOFF_MULTI` | private const | |
| `SAIN/Patches/HearingPatches.cs:37` | `GrenadeCollisionPatch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/HearingPatches.cs:43` | `GrenadeCollisionPatch2` | método | `Patch` | public static | |
| `SAIN/Patches/HearingPatches.cs:51` | `TryPlayShootSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/HearingPatches.cs:57` | `TryPlayShootSoundPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/HearingPatches.cs:66` | `OnWeaponModifiedPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/HearingPatches.cs:72` | `OnWeaponModifiedPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/HearingPatches.cs:83` | `SoundClipNameCheckerPatch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/HearingPatches.cs:89` | `SoundClipNameCheckerPatch2` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/HearingPatches.cs:104` | `SoundClipNameCheckerPatch2` | campo | `FUSE` | private const | |
| `SAIN/Patches/HearingPatches.cs:112` | `TogglableSetPatch` | campo | `_speechLocalPosition` | private static readonly | |
| `SAIN/Patches/HearingPatches.cs:116` | `TogglableSetPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/HearingPatches.cs:122` | `TogglableSetPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/HearingPatches.cs:133` | `TogglableSetPatch` | campo | `baseRange` | const | |
| `SAIN/Patches/HearingPatches.cs:147` | `SpawnInHandsSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/HearingPatches.cs:153` | `SpawnInHandsSoundPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/MovementPatches.cs:15` | `SprintLookDirPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:21` | `SprintLookDirPatch` | método | `Patch` | public static | |
| `SAIN/Patches/MovementPatches.cs:66` | `PlayerSetPosePatch` | campo | `playerField` | private static readonly | |
| `SAIN/Patches/MovementPatches.cs:68` | `PlayerSetPosePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:74` | `PlayerSetPosePatch` | método | `Patch` | public static | |
| `SAIN/Patches/MovementPatches.cs:100` | `MovementContextIsAIPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:106` | `MovementContextIsAIPatch` | método | `Patch` | public static | |
| `SAIN/Patches/MovementPatches.cs:118` | `CanBeSnappedPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:124` | `CanBeSnappedPatch` | método | `Patch` | public static | |
| `SAIN/Patches/MovementPatches.cs:133` | `GlobalShootSettingsPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:139` | `GlobalShootSettingsPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/MovementPatches.cs:148` | `StopShootCauseAnimatorPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:154` | `StopShootCauseAnimatorPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/MovementPatches.cs:163` | `PoseStaminaPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:169` | `PoseStaminaPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/MovementPatches.cs:184` | `BotMoverManualUpdatePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:190` | `BotMoverManualUpdatePatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/MovementPatches.cs:212` | `BotMoverManualFixedUpdatePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:218` | `BotMoverManualFixedUpdatePatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/MovementPatches.cs:226` | `AimStaminaPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:232` | `AimStaminaPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/MovementPatches.cs:244` | `CrawlPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:250` | `CrawlPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/MovementPatches.cs:263` | `EncumberedPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/MovementPatches.cs:269` | `EncumberedPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/TalkPatches.cs:11` | `PlayerHurtPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/TalkPatches.cs:17` | `PlayerHurtPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/TalkPatches.cs:32` | `PlayerTalkPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/TalkPatches.cs:38` | `PlayerTalkPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/TalkPatches.cs:70` | `BotTalkPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/TalkPatches.cs:76` | `BotTalkPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/TalkPatches.cs:117` | `BotTalkManualUpdatePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/TalkPatches.cs:123` | `BotTalkManualUpdatePatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:17` | `UpdateLightEnablePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:23` | `UpdateLightEnablePatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:109` | `UpdateLightEnablePatch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:115` | `UpdateLightEnablePatch2` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:134` | `ToggleNightVisionPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:140` | `ToggleNightVisionPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:180` | `DisableLookUpdatePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:186` | `DisableLookUpdatePatch` | método | `Patch` | public static | |
| `SAIN/Patches/VisionPatches.cs:200` | `GlobalLookSettingsPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:206` | `GlobalLookSettingsPatch` | método | `Patch` | public static | |
| `SAIN/Patches/VisionPatches.cs:216` | `NoAIESPPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:228` | `NoAIESPPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:237` | `BotLightTurnOnPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:243` | `BotLightTurnOnPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:261` | `BotLightTurnOnPatch` | método | `ShallTurnLightOff` | private static | |
| `SAIN/Patches/VisionPatches.cs:290` | `VisionSpeedPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:296` | `VisionSpeedPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/VisionPatches.cs:314` | `WeatherVisionPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:320` | `WeatherVisionPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:334` | `IsPointInVisibleSectorCallerPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:340` | `IsPointInVisibleSectorCallerPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:369` | `IsPointInVisibleSectorPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:375` | `IsPointInVisibleSectorPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:391` | `VisionDistancePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:397` | `VisionDistancePatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/VisionPatches.cs:412` | `CheckFlashlightPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/VisionPatches.cs:418` | `CheckFlashlightPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:13` | `BodyPartToShootPatch` | campo | `_nonHeadshotBodyPartTypes` | private static readonly | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:20` | `BodyPartToShootPatch` | campo | `_upperBodyPartTypes` | private static readonly | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:28` | `BodyPartToShootPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:34` | `BodyPartToShootPatch` | método | `Patch` | public static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:17` | `TreeSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:23` | `TreeSoundPatch` | método | `Patch` | public static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:45` | `DoorSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:51` | `DoorSoundPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:71` | `DoorBreachSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:77` | `DoorBreachSoundPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:86` | `DryShotPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:92` | `DryShotPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:108` | `PlaySwitchHeadlightSoundPatch` | campo | `_speechLocalPosition` | private static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:110` | `PlaySwitchHeadlightSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:116` | `PlaySwitchHeadlightSoundPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:133` | `LootingSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:139` | `LootingSoundPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:159` | `AimSoundPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BotHearingPatches.cs:165` | `AimSoundPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:14` | `BulletImpactPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/BulletImpactPatch.cs:20` | `BulletImpactPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:12` | `HearingSensorPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/HearingSensorPatch.cs:18` | `HearingSensorPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:16` | `OnMakingShotPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/OnMakingShotPatch.cs:22` | `OnMakingShotPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:15` | `RegisterShotPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/RegisterShotPatch.cs:21` | `RegisterShotPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:15` | `SoundClipNameCheckerPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/BotHearing/SoundClipNameCheckerPatch.cs:21` | `SoundClipNameCheckerPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:12` | `EnableUsecPmcKhorovodPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:18` | `EnableUsecPmcKhorovodPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:36` | `EnableBearPmcKhorovodPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:42` | `EnableBearPmcKhorovodPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:16` | `RemoveSkillIssueController` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:22` | `RemoveSkillIssueController` | método | `Transpile` | public static | |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:14` | `ActivateBotComponentPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GameWorld/ActivateBotComponentPatch.cs:20` | `ActivateBotComponentPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:15` | `AddBotComponentPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GameWorld/AddBotComponentPatch.cs:21` | `AddBotComponentPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:16` | `AddGameWorldPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GameWorld/AddGameWorldPatch.cs:22` | `AddGameWorldPatch` | método | `PatchPostfix` | public static | |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:14` | `GetBotControllerPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GameWorld/GetBotControllerPatch.cs:20` | `GetBotControllerPatch` | método | `Patch` | public static | |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:13` | `WorldTickPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/GameWorld/WorldTickPatch.cs:19` | `WorldTickPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:24` | `BotAimSteerPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:30` | `BotAimSteerPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:47` | `HardAimDisablePatch1` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:53` | `HardAimDisablePatch1` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:70` | `HardAimDisablePatch2` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:76` | `HardAimDisablePatch2` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:101` | `PlayerHitReactionDisablePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:107` | `PlayerHitReactionDisablePatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:119` | `HitAffectApplyPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:125` | `HitAffectApplyPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:142` | `DoHitAffectPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:148` | `DoHitAffectPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:164` | `AimOffsetPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:170` | `AimOffsetPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:202` | `AimTimePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:208` | `AimTimePatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:221` | `AimTimePatch` | método | `CalculateAim` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:265` | `AimTimePatch` | método | `CalcAimTime` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:275` | `AimTimePatch` | método | `CalcCoverMod` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:293` | `AimTimePatch` | método | `CalcCurveOutput` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:307` | `AimTimePatch` | método | `CalcMoveModifier` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:322` | `AimTimePatch` | método | `CalcADSModifier` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:333` | `AimTimePatch` | método | `ClampAimTime` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:345` | `AimTimePatch` | método | `CalcPanic` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:355` | `AimTimePatch` | método | `CalcFasterCQB` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:374` | `AimTimePatch` | método | `CalcAttachmentMod` | private static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:391` | `SmoothTurnPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:397` | `SmoothTurnPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:429` | `BotSteeringPitchLimitPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/AimDataPatches.cs:435` | `BotSteeringPitchLimitPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:11` | `SetGrenadePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:17` | `SetGrenadePatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:34` | `ResetGrenadePatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:40` | `ResetGrenadePatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:52` | `DisableGrenadesPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/GrenadePatches.cs:58` | `DisableGrenadesPatch` | método | `Patch` | public static | |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:14` | `BotShootPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/Shoot/RateofFirePatch.cs:20` | `BotShootPatch` | método | `PatchPrefix` | public static | |
| `SAIN/Patches/UI/VersionLabelPatch.cs:10` | `VersionLabelPatch` | campo | `ModName` | private const | |
| `SAIN/Patches/UI/VersionLabelPatch.cs:12` | `VersionLabelPatch` | método | `GetTargetMethod` | protected override | |
| `SAIN/Patches/UI/VersionLabelPatch.cs:18` | `VersionLabelPatch` | método | `Prefix` | public static | |
| `SAIN/Plugin/AssemblyInfoClass.cs:12` | `AssemblyInfoClass` | campo | `Title` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:13` | `AssemblyInfoClass` | campo | `Description` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:14` | `AssemblyInfoClass` | campo | `Configuration` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:15` | `AssemblyInfoClass` | campo | `Company` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:16` | `AssemblyInfoClass` | campo | `Product` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:17` | `AssemblyInfoClass` | campo | `Copyright` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:18` | `AssemblyInfoClass` | campo | `Trademark` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:19` | `AssemblyInfoClass` | campo | `Culture` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:21` | `AssemblyInfoClass` | campo | `TarkovVersion` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:23` | `AssemblyInfoClass` | campo | `EscapeFromTarkov` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:25` | `AssemblyInfoClass` | campo | `SAINGUID` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:26` | `AssemblyInfoClass` | campo | `SAINName` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:27` | `AssemblyInfoClass` | campo | `SAINVersion` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:28` | `AssemblyInfoClass` | campo | `SAINPresetVersion` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:30` | `AssemblyInfoClass` | campo | `SPTVersion` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:32` | `AssemblyInfoClass` | campo | `RealismModKey` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:34` | `AssemblyInfoClass` | campo | `SPTGUID` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:35` | `AssemblyInfoClass` | campo | `QuestingBotsGUID` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:36` | `AssemblyInfoClass` | campo | `FikaGUID` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:37` | `AssemblyInfoClass` | campo | `FikaHeadlessGUID` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:38` | `AssemblyInfoClass` | campo | `LootingBotsGUID` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:40` | `AssemblyInfoClass` | campo | `BigBrainGUID` | public const | |
| `SAIN/Plugin/AssemblyInfoClass.cs:41` | `AssemblyInfoClass` | campo | `BigBrainVersion` | public const | |
| `SAIN/Plugin/BigBrainHandler.cs:17` | `BigBrainHandler` | campo | `INCLUDE_RAIDER_BRAIN_FOR_PMCS` | public const | |
| `SAIN/Plugin/BigBrainHandler.cs:19` | `BigBrainHandler` | campo | `_commonVanillaLayersToRemove` | private static readonly | |
| `SAIN/Plugin/BigBrainHandler.cs:34` | `BigBrainHandler` | campo | `_SAINLayers` | private static readonly | |
| `SAIN/Plugin/BigBrainHandler.cs:35` | `BigBrainHandler` | campo | `_SAINLayerNames` | private static readonly | |
| `SAIN/Plugin/BigBrainHandler.cs:63` | `BigBrainHandler` | método | `Init` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:68` | `BigBrainHandler` | método | `FindAllSAINLayers` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:92` | `BigBrainHandler` | campo | `BigBrainInitialized` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:96` | `BrainAssignment` | método | `Init` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:113` | `BrainAssignment` | método | `ToggleVanillaLayersForAllBots` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:124` | `BrainAssignment` | método | `ToggleVanillaLayersForPMCs` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:148` | `BrainAssignment` | método | `ToggleVanillaLayersForScavs` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:166` | `BrainAssignment` | método | `ToggleVanillaLayersForRaiders` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:185` | `BrainAssignment` | método | `ToggleVanillaLayersForOthers` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:194` | `BrainAssignment` | método | `ToggleVanillaLayersForRogues` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:213` | `BrainAssignment` | método | `ToggleVanillaLayersForBloodHounds` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:232` | `BrainAssignment` | método | `ToggleVanillaLayersForBosses` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:254` | `BrainAssignment` | método | `ToggleVanillaLayersForFollowers` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:277` | `BrainAssignment` | método | `ToggleVanillaLayersForGoons` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:294` | `BrainAssignment` | método | `ToggleVanillaLayersForBrains` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:299` | `BrainAssignment` | método | `ToggleVanillaLayersForBrainsAndRoles` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:304` | `BrainAssignment` | método | `AddCustomLayersToBrains` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:319` | `BrainAssignment` | método | `AddCustomLayersToBrainsAndRoles` | public static | |
| `SAIN/Plugin/BigBrainHandler.cs:334` | `BrainAssignment` | método | `ToggleVanillaLayers` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:350` | `BrainAssignment` | método | `ToggleVanillaLayers` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:371` | `BrainAssignment` | método | `AddCustomLayersToPMCs` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:388` | `BrainAssignment` | método | `AddCustomLayersToScavs` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:403` | `BrainAssignment` | método | `AddCustomLayersToRaiders` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:415` | `BrainAssignment` | método | `AddCustomLayersToOthers` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:428` | `BrainAssignment` | método | `AddCustomLayersToRogues` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:441` | `BrainAssignment` | método | `AddCustomLayersToBloodHounds` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:454` | `BrainAssignment` | método | `AddCustomLayersToBosses` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:466` | `BrainAssignment` | método | `AddCustomLayersToFollowers` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:478` | `BrainAssignment` | método | `AddCustomLayersToGoons` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:488` | `BrainAssignment` | método | `CheckExtractEnabled` | private static | |
| `SAIN/Plugin/BigBrainHandler.cs:496` | `BrainAssignment` | método | `GetBrainList` | private static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:10` | `ConfigEditingTracker` | método | `Update` | public static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:15` | `ConfigEditingTracker` | propriedade | `SettingChangedThisFrame` | public static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:17` | `ConfigEditingTracker` | método | `Add` | public static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:24` | `ConfigEditingTracker` | método | `AddConfigValue` | private static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:34` | `ConfigEditingTracker` | método | `Remove` | public static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:40` | `ConfigEditingTracker` | método | `WasEdited` | public static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:45` | `ConfigEditingTracker` | método | `Clear` | public static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:52` | `ConfigEditingTracker` | método | `GetUnsavedValuesString` | public static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:57` | `ConfigEditingTracker` | campo | `_float` | private static readonly | |
| `SAIN/Plugin/ConfigEditingTracker.cs:58` | `ConfigEditingTracker` | campo | `_bool` | private static readonly | |
| `SAIN/Plugin/ConfigEditingTracker.cs:60` | `ConfigEditingTracker` | método | `AddToStringBuilder` | private static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:76` | `ConfigEditingTracker` | método | `ClearAndCreateStringBuilder` | private static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:87` | `ConfigEditingTracker` | campo | `_unsavedValues` | private static | |
| `SAIN/Plugin/ConfigEditingTracker.cs:88` | `ConfigEditingTracker` | campo | `_stringBuilder` | private static readonly | |
| `SAIN/Plugin/ConfigEditingTracker.cs:95` | `ConfigEditingTracker` | campo | `EditedConfigValues` | public static readonly | |
| `SAIN/Plugin/ModDetection.cs:13` | `ModDetection` | construtor | `ModDetection` |  | |
| `SAIN/Plugin/ModDetection.cs:18` | `ModDetection` | método | `ManualUpdate` | public static | |
| `SAIN/Plugin/ModDetection.cs:27` | `ModDetection` | propriedade | `LootingBotsLoaded` | public static | |
| `SAIN/Plugin/ModDetection.cs:28` | `ModDetection` | propriedade | `RealismLoaded` | public static | |
| `SAIN/Plugin/ModDetection.cs:29` | `ModDetection` | propriedade | `QuestingBotsLoaded` | public static | |
| `SAIN/Plugin/ModDetection.cs:30` | `ModDetection` | propriedade | `ProjectFikaLoaded` | public static | |
| `SAIN/Plugin/ModDetection.cs:31` | `ModDetection` | propriedade | `ProjectFikaHeadlessLoaded` | public static | |
| `SAIN/Plugin/ModDetection.cs:35` | `FikaInterop` | propriedade | `FikaAssembly` | private static | |
| `SAIN/Plugin/ModDetection.cs:36` | `FikaInterop` | propriedade | `FikaBackendUtils` | private static | |
| `SAIN/Plugin/ModDetection.cs:37` | `FikaInterop` | propriedade | `IsServerProperty` | private static | |
| `SAIN/Plugin/ModDetection.cs:38` | `FikaInterop` | propriedade | `IsClientProperty` | private static | |
| `SAIN/Plugin/ModDetection.cs:40` | `FikaInterop` | método | `InitializeInterop` | public static | |
| `SAIN/Plugin/ModDetection.cs:61` | `FikaInterop` | método | `IsServer` | public static | |
| `SAIN/Plugin/ModDetection.cs:71` | `FikaInterop` | método | `IsClient` | public static | |
| `SAIN/Plugin/ModDetection.cs:82` | `ModDetection` | método | `CheckPlugins` | public static | |
| `SAIN/Plugin/ModDetection.cs:116` | `ModDetection` | método | `UpdateArmorClassCoef` | public static | |
| `SAIN/Plugin/ModDetection.cs:129` | `ModDetection` | método | `ModDetectionGUI` | public static | |
| `SAIN/Plugin/ModDetection.cs:142` | `ModDetection` | método | `IsDetected` | private static | |
| `SAIN/Plugin/ModDetection.cs:148` | `ModDetection` | campo | `ModsCheckTimer` | private static readonly | |
| `SAIN/Plugin/ModDetection.cs:149` | `ModDetection` | campo | `ModsChecked` | private static | |
| `SAIN/Plugin/PresetHandler.cs:11` | `PresetHandler` | campo | `DefaultPreset` | public const | |
| `SAIN/Plugin/PresetHandler.cs:12` | `PresetHandler` | campo | `DefaultPresetDescription` | public const | |
| `SAIN/Plugin/PresetHandler.cs:14` | `PresetHandler` | campo | `Settings` | private const | |
| `SAIN/Plugin/PresetHandler.cs:16` | `PresetHandler` | campo | `OnPresetUpdated` | public static | |
| `SAIN/Plugin/PresetHandler.cs:17` | `PresetHandler` | campo | `OnEditorSettingsChanged` | public static | |
| `SAIN/Plugin/PresetHandler.cs:19` | `PresetHandler` | campo | `CustomPresetOptions` | public static readonly | |
| `SAIN/Plugin/PresetHandler.cs:21` | `PresetHandler` | campo | `LoadedPreset` | public static | |
| `SAIN/Plugin/PresetHandler.cs:23` | `PresetHandler` | campo | `EditorDefaults` | public static | |
| `SAIN/Plugin/PresetHandler.cs:25` | `PresetHandler` | método | `LoadCustomPresetOptions` | public static | |
| `SAIN/Plugin/PresetHandler.cs:30` | `PresetHandler` | método | `Init` | public static | |
| `SAIN/Plugin/PresetHandler.cs:42` | `PresetHandler` | método | `LoadPresetDefinition` | public static | |
| `SAIN/Plugin/PresetHandler.cs:64` | `PresetHandler` | método | `SavePresetDefinition` | public static | |
| `SAIN/Plugin/PresetHandler.cs:84` | `PresetHandler` | método | `loadDefault` | public static | |
| `SAIN/Plugin/PresetHandler.cs:93` | `PresetHandler` | método | `InitPresetFromDefinition` | public static | |
| `SAIN/Plugin/PresetHandler.cs:125` | `PresetHandler` | método | `ExportEditorDefaults` | public static | |
| `SAIN/Plugin/PresetHandler.cs:139` | `PresetHandler` | método | `ImportEditorDefaults` | public static | |
| `SAIN/Plugin/PresetHandler.cs:151` | `PresetHandler` | método | `UpdateExistingBots` | public static | |
| `SAIN/Plugin/PresetHandler.cs:159` | `PresetHandler` | método | `CheckIfPresetLoaded` | private static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:11` | `SAINDifficultyClass` | campo | `PresetNameEasy` | private const | |
| `SAIN/Plugin/SAINDifficultyClass.cs:12` | `SAINDifficultyClass` | campo | `PresetNameNormal` | private const | |
| `SAIN/Plugin/SAINDifficultyClass.cs:13` | `SAINDifficultyClass` | campo | `PresetNameHard` | private const | |
| `SAIN/Plugin/SAINDifficultyClass.cs:14` | `SAINDifficultyClass` | campo | `PresetNameHarderPMCs` | private const | |
| `SAIN/Plugin/SAINDifficultyClass.cs:15` | `SAINDifficultyClass` | campo | `DefaultPresetDescription` | private const | |
| `SAIN/Plugin/SAINDifficultyClass.cs:16` | `SAINDifficultyClass` | campo | `PresetNameVeryHard` | private const | |
| `SAIN/Plugin/SAINDifficultyClass.cs:17` | `SAINDifficultyClass` | campo | `PresetNameImpossible` | private const | |
| `SAIN/Plugin/SAINDifficultyClass.cs:19` | `SAINDifficultyClass` | campo | `DefaultPresetDefinitions` | public static readonly | |
| `SAIN/Plugin/SAINDifficultyClass.cs:21` | `SAINDifficultyClass` | construtor | `SAINDifficultyClass` |  | |
| `SAIN/Plugin/SAINDifficultyClass.cs:74` | `SAINDifficultyClass` | método | `GetDefaultPreset` | public static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:109` | `SAINDifficultyClass` | método | `CreateEasyPreset` | private static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:201` | `SAINDifficultyClass` | método | `CreateNormalPreset` | private static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:295` | `SAINDifficultyClass` | método | `CreateBasePreset` | private static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:623` | `SAINDifficultyClass` | método | `CreateHarderPMCsPreset` | private static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:630` | `SAINDifficultyClass` | método | `ApplyHarderPMCs` | private static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:693` | `SAINDifficultyClass` | método | `CreateVeryHardPreset` | private static | |
| `SAIN/Plugin/SAINDifficultyClass.cs:779` | `SAINDifficultyClass` | método | `CreateImpossiblePreset` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:12` | `SAINEnableClass` | construtor | `SAINEnableClass` |  | |
| `SAIN/Plugin/SAINEnableClass.cs:17` | `SAINEnableClass` | campo | `ExcludedBots` | private static readonly | |
| `SAIN/Plugin/SAINEnableClass.cs:18` | `SAINEnableClass` | campo | `EnabledBots` | private static readonly | |
| `SAIN/Plugin/SAINEnableClass.cs:23` | `SAINEnableClass` | método | `IsSAINDisabledForBot` | public static | |
| `SAIN/Plugin/SAINEnableClass.cs:73` | `SAINEnableClass` | método | `IsSAINDisabledForBot` | public static | |
| `SAIN/Plugin/SAINEnableClass.cs:114` | `SAINEnableClass` | método | `Clear` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:120` | `SAINEnableClass` | método | `ClearBot` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:134` | `SAINEnableClass` | método | `IsBotExcluded` | public static | |
| `SAIN/Plugin/SAINEnableClass.cs:142` | `SAINEnableClass` | método | `IsBotExcluded` | public static | |
| `SAIN/Plugin/SAINEnableClass.cs:165` | `SAINEnableClass` | método | `ShallExludeByWildSpawnType` | public static | |
| `SAIN/Plugin/SAINEnableClass.cs:174` | `SAINEnableClass` | método | `IsAlwaysEnabled` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:179` | `SAINEnableClass` | método | `ExcludeBoss` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:184` | `SAINEnableClass` | método | `ExcludeGoons` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:189` | `SAINEnableClass` | método | `ExcludeFollower` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:194` | `SAINEnableClass` | método | `ExcludeScav` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:199` | `SAINEnableClass` | método | `ExcludeOthers` | private static | |
| `SAIN/Plugin/SAINEnableClass.cs:225` | `SAINEnableClass` | método | `IsPlayerScav` | public static | |
| `SAIN/Plugin/SAINEnableClass.cs:241` | `SAINEnableClass` | método | `IsBotInCombat` | public static | |
| `SAIN/Plugin/SAINEnableClass.cs:247` | `SAINEnableClass` | método | `GetSAIN` | public static | |
| `SAIN/Preset/BotTypeDefinitions.cs:11` | `BotType` | campo | `Name` | public | |
| `SAIN/Preset/BotTypeDefinitions.cs:12` | `BotType` | campo | `Description` | public | |
| `SAIN/Preset/BotTypeDefinitions.cs:13` | `BotType` | campo | `Section` | public | |
| `SAIN/Preset/BotTypeDefinitions.cs:14` | `BotType` | campo | `WildSpawnType` | public | |
| `SAIN/Preset/BotTypeDefinitions.cs:15` | `BotType` | campo | `BaseBrain` | public | |
| `SAIN/Preset/BotTypeDefinitions.cs:21` | `BotTypeDefinitions` | campo | `BotTypes` | public static | |
| `SAIN/Preset/BotTypeDefinitions.cs:22` | `BotTypeDefinitions` | campo | `BotTypesList` | public static | |
| `SAIN/Preset/BotTypeDefinitions.cs:23` | `BotTypeDefinitions` | campo | `BotTypesNames` | public static readonly | |
| `SAIN/Preset/BotTypeDefinitions.cs:25` | `BotTypeDefinitions` | construtor | `BotTypeDefinitions` |  | |
| `SAIN/Preset/BotTypeDefinitions.cs:38` | `BotTypeDefinitions` | campo | `FileName` | private static readonly | |
| `SAIN/Preset/BotTypeDefinitions.cs:40` | `BotTypeDefinitions` | método | `ImportBotTypes` | public static | |
| `SAIN/Preset/BotTypeDefinitions.cs:58` | `BotTypeDefinitions` | método | `CheckImportedList` | private static | |
| `SAIN/Preset/BotTypeDefinitions.cs:110` | `BotTypeDefinitions` | método | `removeExcluded` | private static | |
| `SAIN/Preset/BotTypeDefinitions.cs:123` | `BotTypeDefinitions` | campo | `_typesToRemove` | private static readonly | |
| `SAIN/Preset/BotTypeDefinitions.cs:125` | `BotTypeDefinitions` | método | `ExportBotTypes` | public static | |
| `SAIN/Preset/BotTypeDefinitions.cs:130` | `BotTypeDefinitions` | método | `GetBotType` | public static | |
| `SAIN/Preset/BotTypeDefinitions.cs:145` | `BotTypeDefinitions` | método | `AddBotType` | public static | |
| `SAIN/Preset/BotTypeDefinitions.cs:155` | `BotTypeDefinitions` | método | `CreateBotTypes` | static | |
| `SAIN/Preset/DifficultySettings.cs:11` | `DifficultySettings` | campo | `VisibleDistCoef` | public | |
| `SAIN/Preset/DifficultySettings.cs:16` | `DifficultySettings` | campo | `GainSightCoef` | public | |
| `SAIN/Preset/DifficultySettings.cs:21` | `DifficultySettings` | campo | `ScatteringCoef` | public | |
| `SAIN/Preset/DifficultySettings.cs:26` | `DifficultySettings` | campo | `HearingDistanceCoef` | public | |
| `SAIN/Preset/DifficultySettings.cs:33` | `DifficultySettings` | campo | `AggressionCoef` | public | |
| `SAIN/Preset/DifficultySettings.cs:38` | `DifficultySettings` | campo | `PRECISION_SPEED_COEF` | public | |
| `SAIN/Preset/DifficultySettings.cs:43` | `DifficultySettings` | campo | `ACCURACY_SPEED_COEF` | public | |
| `SAIN/Preset/DifficultySettings.cs:45` | `DifficultySettings` | método | `Init` | public override | |
| `SAIN/Preset/SAINPresetClass.cs:14` | `SAINPresetClass` | propriedade | `Instance` | public static | |
| `SAIN/Preset/SAINPresetClass.cs:15` | `SAINPresetClass` | propriedade | `Info` | public | |
| `SAIN/Preset/SAINPresetClass.cs:16` | `SAINPresetClass` | propriedade | `GlobalSettings` | public | |
| `SAIN/Preset/SAINPresetClass.cs:17` | `SAINPresetClass` | propriedade | `BotSettings` | public | |
| `SAIN/Preset/SAINPresetClass.cs:18` | `SAINPresetClass` | propriedade | `PersonalityManager` | public | |
| `SAIN/Preset/SAINPresetClass.cs:19` | `SAINPresetClass` | propriedade | `GearStealthValuesClass` | public | |
| `SAIN/Preset/SAINPresetClass.cs:21` | `SAINPresetClass` | construtor | `SAINPresetClass` |  | |
| `SAIN/Preset/SAINPresetClass.cs:32` | `SAINPresetClass` | método | `CopyPreset` | private | |
| `SAIN/Preset/SAINPresetClass.cs:43` | `SAINPresetClass` | construtor | `SAINPresetClass` |  | |
| `SAIN/Preset/SAINPresetClass.cs:52` | `SAINPresetClass` | método | `CreateSettings` | private | |
| `SAIN/Preset/SAINPresetClass.cs:70` | `SAINPresetClass` | método | `Init` | public | |
| `SAIN/Preset/SAINPresetClass.cs:77` | `SAINPresetClass` | método | `UpdateDefaults` | public | |
| `SAIN/Preset/SAINPresetClass.cs:84` | `SAINPresetClass` | método | `ExportAll` | public static | |
| `SAIN/Preset/SAINPresetClass.cs:111` | `SAINPresetClass` | método | `ExportDefinition` | private static | |
| `SAIN/Preset/SAINPresetClass.cs:127` | `SAINPresetClass` | método | `ExportGlobalSettings` | private static | |
| `SAIN/Preset/SAINPresetClass.cs:142` | `SAINPresetClass` | método | `ExportPersonalities` | private static | |
| `SAIN/Preset/SAINPresetClass.cs:171` | `SAINPresetClass` | método | `ExportBotSettings` | private static | |
| `SAIN/Preset/SAINPresetClass.cs:189` | `SAINPresetClass` | método | `Export` | public static | |
| `SAIN/Preset/SAINPresetClass.cs:213` | `SAINPresetClass` | método | `Import` | public static | |
| `SAIN/Preset/SAINPresetClass.cs:240` | `SAINPresetClass` | método | `Folders` | public static | |
| `SAIN/Preset/SAINPresetClass.cs:255` | `SAINPresetClass` | método | `LogExportError` | private static | |
| `SAIN/Preset/SAINPresetClass.cs:263` | `BasePreset` | construtor | `BasePreset` |  | |
| `SAIN/Preset/SAINPresetClass.cs:269` | `BasePreset` | campo | `Preset` | public readonly | |
| `SAIN/Preset/SAINPresetClass.cs:270` | `BasePreset` | campo | `Info` | public readonly | |
| `SAIN/Preset/SAINPresetDefinition.cs:8` | `SAINPresetDefinition` | campo | `Name` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:9` | `SAINPresetDefinition` | campo | `Description` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:10` | `SAINPresetDefinition` | campo | `Creator` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:11` | `SAINPresetDefinition` | campo | `SAINVersion` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:12` | `SAINPresetDefinition` | campo | `SAINPresetVersion` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:13` | `SAINPresetDefinition` | campo | `DateCreated` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:14` | `SAINPresetDefinition` | campo | `BaseSAINDifficulty` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:15` | `SAINPresetDefinition` | campo | `IsCustom` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:16` | `SAINPresetDefinition` | campo | `CanEditName` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:18` | `SAINPresetDefinition` | método | `Clone` | public | |
| `SAIN/Preset/SAINPresetDefinition.cs:33` | `SAINPresetDefinition` | método | `CreateDefaultDefinition` | public static | |
| `SAIN/Preset/SettingsGroupBase.cs:12` | `SettingsGroupBase` | propriedade | `SettingsList` | public | |
| `SAIN/Preset/SettingsGroupBase.cs:14` | `SettingsGroupBase` | método | `InitList` | public virtual | |
| `SAIN/Preset/SettingsGroupBase.cs:22` | `SettingsGroupBase` | método | `Init` | public virtual | |
| `SAIN/Preset/SettingsGroupBase.cs:29` | `SettingsGroupBase` | método | `Update` | public | |
| `SAIN/Preset/SettingsGroupBase.cs:37` | `SettingsGroupBase` | campo | `initialized` | protected | |
| `SAIN/Preset/SettingsGroupBase.cs:39` | `SettingsGroupBase` | método | `CreateDefaults` | public | |
| `SAIN/Preset/SettingsGroupBase.cs:47` | `SettingsGroupBase` | método | `UpdateDefaults` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:16` | `SAINBotSettingsClass` | campo | `DefaultDifficultyModifier` | public static | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:65` | `SAINBotSettingsClass` | campo | `SAINSettings` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:68` | `SAINBotSettingsClass` | campo | `EFTSettings` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:70` | `SAINBotSettingsClass` | construtor | `SAINBotSettingsClass` |  | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:85` | `SAINBotSettingsClass` | método | `Update` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:96` | `SAINBotSettingsClass` | método | `Init` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:107` | `SAINBotSettingsClass` | método | `UpdateDefaults` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:120` | `SAINBotSettingsClass` | método | `AddBotTypeToSettings` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:150` | `SAINBotSettingsClass` | método | `LoadSAINSettings` | private | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:183` | `SAINBotSettingsClass` | método | `UpdateSAINSettingsToEFTDefault` | private | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:199` | `SAINBotSettingsClass` | método | `CopyValuesAtoB` | private | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:270` | `SAINBotSettingsClass` | método | `ShallUseEFTBotDefault` | private | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:275` | `SAINBotSettingsClass` | método | `LoadEFTSettings` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:297` | `SAINBotSettingsClass` | método | `GetSAINSettings` | public | |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:319` | `SAINBotSettingsClass` | método | `GetEFTSettings` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:9` | `SAINSettingsClass` | campo | `Difficulty` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:10` | `SAINSettingsClass` | campo | `Core` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:11` | `SAINSettingsClass` | campo | `Aiming` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:12` | `SAINSettingsClass` | campo | `Boss` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:13` | `SAINSettingsClass` | campo | `Change` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:14` | `SAINSettingsClass` | campo | `Grenade` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:15` | `SAINSettingsClass` | campo | `Hearing` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:16` | `SAINSettingsClass` | campo | `Lay` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:17` | `SAINSettingsClass` | campo | `Look` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:18` | `SAINSettingsClass` | campo | `Mind` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:19` | `SAINSettingsClass` | campo | `Move` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:20` | `SAINSettingsClass` | campo | `Patrol` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:21` | `SAINSettingsClass` | campo | `Scattering` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:22` | `SAINSettingsClass` | campo | `Shoot` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:24` | `SAINSettingsClass` | método | `InitList` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:12` | `SAINSettingsGroupClass` | construtor | `SAINSettingsGroupClass` |  | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:14` | `SAINSettingsGroupClass` | construtor | `SAINSettingsGroupClass` |  | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:22` | `SAINSettingsGroupClass` | método | `Init` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:30` | `SAINSettingsGroupClass` | método | `UpdateDefaults` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:39` | `SAINSettingsGroupClass` | campo | `Name` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:42` | `SAINSettingsGroupClass` | campo | `WildSpawnType` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:51` | `SAINSettingsGroupClass` | campo | `DifficultyModifier` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:54` | `SAINSettingsGroupClass` | campo | `Settings` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:12` | `SAINAimingSettings` | campo | `AimCenterMass` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:16` | `SAINAimingSettings` | campo | `AimForHead` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:21` | `SAINAimingSettings` | campo | `AimForHeadChance` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:29` | `SAINAimingSettings` | campo | `DistanceAimTimeMultiplier` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:37` | `SAINAimingSettings` | campo | `AngleAimTimeMultiplier` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:42` | `SAINAimingSettings` | campo | `FasterCQBReactions` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:57` | `SAINAimingSettings` | campo | `FasterCQBReactionsDistance` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:63` | `SAINAimingSettings` | campo | `FasterCQBReactionsMinimum` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:78` | `SAINAimingSettings` | campo | `MAX_AIMING_UPGRADE_BY_TIME` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:85` | `SAINAimingSettings` | campo | `DIST_TO_SHOOT_NO_OFFSET` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:91` | `SAINAimingSettings` | campo | `COEF_IF_MOVE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:97` | `SAINAimingSettings` | campo | `TIME_COEF_IF_MOVE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:105` | `SAINAimingSettings` | campo | `MAX_AIM_TIME` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:109` | `SAINAimingSettings` | campo | `AIMING_TYPE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:118` | `SAINAimingSettings` | campo | `DAMAGE_TO_DISCARD_AIM_0_100` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:127` | `SAINAimingSettings` | campo | `BASE_HIT_AFFECTION_DELAY_SEC` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:133` | `SAINAimingSettings` | campo | `MIN_TIME_DISCARD_AIM_SEC` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:139` | `SAINAimingSettings` | campo | `MAX_TIME_DISCARD_AIM_SEC` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:143` | `SAINAimingSettings` | campo | `ANY_PART_SHOOT_TIME` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:149` | `SAINAimingSettings` | campo | `FIRST_CONTACT_ADD_SEC` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:153` | `SAINAimingSettings` | campo | `FIRST_CONTACT_ADD_CHANCE_100` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:157` | `SAINAimingSettings` | campo | `OFFSET_RECAL_ANYWAY_TIME` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:162` | `SAINAimingSettings` | método | `Apply` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs:9` | `SAINBossSettings` | campo | `SET_CHEAT_VISIBLE_WHEN_ADD_TO_ENEMY` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs:11` | `SAINBossSettings` | método | `Apply` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:12` | `SAINCoreSettings` | campo | `VisibleAngle` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:17` | `SAINCoreSettings` | campo | `VisibleDistance` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:26` | `SAINCoreSettings` | campo | `GainSightCoef` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:34` | `SAINCoreSettings` | campo | `AccuratySpeed` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:41` | `SAINCoreSettings` | campo | `ScatteringPerMeter` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:48` | `SAINCoreSettings` | campo | `ScatteringClosePerMeter` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:54` | `SAINCoreSettings` | campo | `HearingDistanceMulti` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:57` | `SAINCoreSettings` | campo | `CanGrenade` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:61` | `SAINCoreSettings` | campo | `CanRun` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:65` | `SAINCoreSettings` | campo | `DamageCoeff` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:67` | `SAINCoreSettings` | método | `Apply` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:9` | `SAINGrenadeSettings` | campo | `CanThrowWhileSprinting` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:12` | `SAINGrenadeSettings` | campo | `CAN_THROW_STRAIGHT_CONTACT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:19` | `SAINGrenadeSettings` | campo | `TimeSinceSeenBeforeThrow` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:23` | `SAINGrenadeSettings` | campo | `ThrowGrenadeFrequency` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:27` | `SAINGrenadeSettings` | campo | `ThrowGrenadeFrequency_MAX` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:34` | `SAINGrenadeSettings` | campo | `MinFriendlyDistance` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:38` | `SAINGrenadeSettings` | campo | `MinEnemyDistance` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:43` | `SAINGrenadeSettings` | campo | `GrenadePrecision` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:49` | `SAINGrenadeSettings` | campo | `MIN_THROW_DIST_PERCENT_0_1` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:53` | `SAINGrenadeSettings` | campo | `CHANCE_TO_NOTIFY_ENEMY_GR_100` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:57` | `SAINGrenadeSettings` | campo | `DELTA_GRENADE_START_TIME` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:61` | `SAINGrenadeSettings` | campo | `BEWARE_TYPE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:65` | `SAINGrenadeSettings` | campo | `DELTA_NEXT_ATTEMPT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:67` | `SAINGrenadeSettings` | método | `Apply` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:10` | `SAINLookSettings` | campo | `CAN_USE_LIGHT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:14` | `SAINLookSettings` | campo | `FULL_SECTOR_VIEW` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:19` | `SAINLookSettings` | campo | `MAX_DIST_CLAMP_TO_SEEN_SPEED` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:24` | `SAINLookSettings` | campo | `VISIBLE_ANG_NIGHTVISION` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:32` | `SAINLookSettings` | campo | `VISIBLE_ANG_LIGHT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:37` | `SAINLookSettings` | campo | `VISIBLE_DISNACE_WITH_LIGHT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:42` | `SAINLookSettings` | campo | `VISIBLE_DISNACE_WITH_IR_LIGHT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:49` | `SAINLookSettings` | campo | `GOAL_TO_FULL_DISSAPEAR` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:56` | `SAINLookSettings` | campo | `GOAL_TO_FULL_DISSAPEAR_GREEN` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:63` | `SAINLookSettings` | campo | `GOAL_TO_FULL_DISSAPEAR_SHOOT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:97` | `SAINLookSettings` | campo | `SHOOT_FROM_EYES` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:101` | `SAINLookSettings` | campo | `COEF_REPEATED_SEEN` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:103` | `SAINLookSettings` | método | `Apply` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:14` | `SAINMindSettings` | campo | `Aggression` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:22` | `SAINMindSettings` | campo | `WeaponProficiency` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:32` | `SAINMindSettings` | campo | `SuppressionResistance` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:38` | `SAINMindSettings` | campo | `TalkFrequency` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:41` | `SAINMindSettings` | campo | `CanTalk` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:44` | `SAINMindSettings` | campo | `BotTaunts` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:47` | `SAINMindSettings` | campo | `SquadTalk` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:52` | `SAINMindSettings` | campo | `SquadMemberTalkFreq` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:57` | `SAINMindSettings` | campo | `SquadLeadTalkFreq` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:61` | `SAINMindSettings` | campo | `EnableExtracts` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:69` | `SAINMindSettings` | campo | `MaxExtractPercentage` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:77` | `SAINMindSettings` | campo | `MinExtractPercentage` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:79` | `SAINMindSettings` | método | `Apply` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:11` | `SAINMoveSettings` | campo | `STRAFE_SPEED` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:16` | `SAINMoveSettings` | campo | `LEAN_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:21` | `SAINMoveSettings` | campo | `LEAN_INCOVER_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:26` | `SAINMoveSettings` | campo | `JUMP_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:31` | `SAINMoveSettings` | campo | `AUTOCROUCH_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:36` | `SAINMoveSettings` | campo | `PRONE_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:41` | `SAINMoveSettings` | campo | `PRONE_SUPPRESS_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:46` | `SAINMoveSettings` | campo | `VAULT_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:51` | `SAINMoveSettings` | campo | `VAULT_UNSTUCK_TOGGLE` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:13` | `SAINScatterSettings` | campo | `HandDamageScatteringMinMax` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:19` | `SAINScatterSettings` | campo | `HandDamageAccuracySpeed` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:23` | `SAINScatterSettings` | campo | `DIST_NOT_TO_SHOOT` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:27` | `SAINScatterSettings` | campo | `FromShot` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:29` | `SAINScatterSettings` | método | `Apply` | public override | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:14` | `SAINShootSettings` | campo | `RecoilMultiplier` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:22` | `SAINShootSettings` | campo | `BurstMulti` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:30` | `SAINShootSettings` | campo | `FireratMulti` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:34` | `SAINShootSettings` | campo | `MaxPointFireDistance` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:41` | `SAINShootSettings` | campo | `AUTOMATIC_FIRE_SCATTERING_COEF` | public | |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:43` | `SAINShootSettings` | método | `Apply` | public override | |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:12` | `BotPersonalityEditor` | método | `PersonalityMenu` | public static | |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:34` | `BotPersonalityEditor` | método | `SelectPersonality` | public static | |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:43` | `BotPersonalityEditor` | campo | `_selected` | private static | |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:49` | `BotPersonalityEditor` | campo | `_options` | private static | |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:51` | `BotPersonalityEditor` | campo | `OpenPersMenus` | private static readonly | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:16` | `BotSelectionClass` | construtor | `BotSelectionClass` |  | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:31` | `BotSelectionClass` | campo | `botTypeSectionStyle` | private static | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:32` | `BotSelectionClass` | campo | `SectionOpens` | private static | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:34` | `BotSelectionClass` | método | `Menu` | public static | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:102` | `BotSelectionClass` | campo | `Sections` | public static readonly | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:104` | `BotSelectionClass` | campo | `SelectedBotTypes` | private static readonly | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:106` | `BotSelectionClass` | campo | `BotDifficultyOptions` | public static readonly | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:113` | `BotSelectionClass` | campo | `SelectedDifficulties` | public static readonly | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:115` | `BotSelectionClass` | campo | `BotSettingsWereEdited` | public static | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:117` | `BotSelectionClass` | campo | `entryConfig` | private static | |
| `SAIN/Preset/Editor/BotSelectionClass.cs:119` | `BotSelectionClass` | método | `SelectProperties` | private static | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:12` | `BotSettingsEditor` | campo | `_stringBuilder` | private static readonly | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:14` | `BotSettingsEditor` | método | `ShowAllSettingsGUI` | public static | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:59` | `BotSettingsEditor` | método | `CheckIfOpen` | public static | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:75` | `BotSettingsEditor` | campo | `WasEdited` | public static | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:77` | `BotSettingsEditor` | método | `CategoryOpenable` | private static | |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:121` | `BotSettingsEditor` | campo | `EntryConfig` | private static readonly | |
| `SAIN/Preset/Editor/Category.cs:10` | `Category` | construtor | `Category` |  | |
| `SAIN/Preset/Editor/Category.cs:23` | `Category` | método | `GetValue` | public | |
| `SAIN/Preset/Editor/Category.cs:28` | `Category` | método | `SetValue` | public | |
| `SAIN/Preset/Editor/Category.cs:33` | `Category` | campo | `CategoryInfo` | public readonly | |
| `SAIN/Preset/Editor/Category.cs:35` | `Category` | campo | `FieldAttributesList` | public readonly | |
| `SAIN/Preset/Editor/Category.cs:36` | `Category` | campo | `SelectedList` | public readonly | |
| `SAIN/Preset/Editor/Category.cs:38` | `Category` | campo | `Open` | public | |
| `SAIN/Preset/Editor/Category.cs:39` | `Category` | campo | `Scroll` | public | |
| `SAIN/Preset/Editor/Category.cs:41` | `Category` | método | `OptionCount` | public | |
| `SAIN/Preset/Editor/EditTabsClass.cs:10` | `EditTabsClass` | construtor | `EditTabsClass` |  | |
| `SAIN/Preset/Editor/EditTabsClass.cs:61` | `EditTabsClass` | campo | `TabMenuHeight` | private const | |
| `SAIN/Preset/Editor/EditTabsClass.cs:62` | `EditTabsClass` | campo | `TabMenuVerticalMargin` | private const | |
| `SAIN/Preset/Editor/EditTabsClass.cs:64` | `EditTabsClass` | método | `TabSelectMenu` | public static | |
| `SAIN/Preset/Editor/EditTabsClass.cs:93` | `EditTabsClass` | campo | `TabRects` | private static | |
| `SAIN/Preset/Editor/EditTabsClass.cs:94` | `EditTabsClass` | campo | `TabMenuRect` | public static | |
| `SAIN/Preset/Editor/EditTabsClass.cs:96` | `EditTabsClass` | método | `BeginScrollView` | public static | |
| `SAIN/Preset/Editor/EditTabsClass.cs:102` | `EditTabsClass` | método | `EndScrollView` | public static | |
| `SAIN/Preset/Editor/EditTabsClass.cs:108` | `EditTabsClass` | método | `IsTabSelected` | public static | |
| `SAIN/Preset/Editor/EditTabsClass.cs:113` | `EditTabsClass` | campo | `SelectedTab` | public static | |
| `SAIN/Preset/Editor/EditTabsClass.cs:114` | `EditTabsClass` | campo | `Tabs` | public static readonly | |
| `SAIN/Preset/Editor/EditTabsClass.cs:115` | `EditTabsClass` | campo | `TabTooltips` | public static readonly | |
| `SAIN/Preset/Editor/EditTabsClass.cs:116` | `EditTabsClass` | campo | `TabClasses` | public static readonly | |
| `SAIN/Preset/Editor/EditTabsClass.cs:121` | `TabClass` | campo | `Name` | public | |
| `SAIN/Preset/Editor/EditTabsClass.cs:122` | `TabClass` | campo | `ToolTip` | public | |
| `SAIN/Preset/Editor/EditTabsClass.cs:123` | `TabClass` | campo | `Scroll` | public | |
| `SAIN/Preset/Editor/GUITabs.cs:14` | `GUITabs` | método | `CreateTabs` | public static | |
| `SAIN/Preset/Editor/GUITabs.cs:45` | `GUITabs` | método | `Home` | public static | |
| `SAIN/Preset/Editor/GUITabs.cs:66` | `GUITabs` | método | `BotSettings` | public static | |
| `SAIN/Preset/Editor/GUITabs.cs:71` | `GUITabs` | método | `Personality` | public static | |
| `SAIN/Preset/Editor/GUITabs.cs:76` | `GUITabs` | método | `Stealth` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:106` | `GUITabs` | método | `ForceDecisions` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:175` | `GUITabs` | método | `Advanced` | public static | |
| `SAIN/Preset/Editor/GUITabs.cs:188` | `GUITabs` | campo | `spacing` | const | |
| `SAIN/Preset/Editor/GUITabs.cs:193` | `GUITabs` | método | `ForceTalk` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:246` | `GUITabs` | campo | `_withGroupDelay` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:247` | `GUITabs` | campo | `_forceTagStatusToggle` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:248` | `GUITabs` | campo | `_forcedTagStatus` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:249` | `GUITabs` | campo | `_forceTalkMenuOpen` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:250` | `GUITabs` | campo | `_forceDecisionMenuOpen` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:251` | `GUITabs` | campo | `ForceSoloOpen` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:252` | `GUITabs` | campo | `ForceSquadOpen` | private static | |
| `SAIN/Preset/Editor/GUITabs.cs:253` | `GUITabs` | campo | `ForceSelfOpen` | private static | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:9` | `PresetEditorDefaults` | construtor | `PresetEditorDefaults` |  | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:14` | `PresetEditorDefaults` | construtor | `PresetEditorDefaults` |  | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:23` | `PresetEditorDefaults` | campo | `AdvancedBotConfigs` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:28` | `PresetEditorDefaults` | campo | `DevBotConfigs` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:32` | `PresetEditorDefaults` | campo | `SelectedDefaultPreset` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:36` | `PresetEditorDefaults` | campo | `SelectedCustomPreset` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:40` | `PresetEditorDefaults` | campo | `DefaultPreset` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:46` | `PresetEditorDefaults` | campo | `ConfigScaling` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:50` | `PresetEditorDefaults` | campo | `SliderToggle` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:56` | `PresetEditorDefaults` | campo | `ConfigEntryHeight` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:63` | `PresetEditorDefaults` | campo | `ConfigSliderWidth` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:70` | `PresetEditorDefaults` | campo | `ConfigResultsWidth` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:77` | `PresetEditorDefaults` | campo | `ConfigResetWidth` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:84` | `PresetEditorDefaults` | campo | `SubList_Indent_Vertical` | public | |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:91` | `PresetEditorDefaults` | campo | `SubList_Indent_Horizontal` | public | |
| `SAIN/Preset/Editor/PresetSelection.cs:16` | `PresetSelection` | campo | `defaultPresets` | private static readonly | |
| `SAIN/Preset/Editor/PresetSelection.cs:18` | `PresetSelection` | campo | `PRESET_LABEL_HEIGHT` | private const | |
| `SAIN/Preset/Editor/PresetSelection.cs:19` | `PresetSelection` | campo | `PRESET_OPTION_HEIGHT` | private const | |
| `SAIN/Preset/Editor/PresetSelection.cs:20` | `PresetSelection` | campo | `PRESET_OPTION_WIDTH` | private const | |
| `SAIN/Preset/Editor/PresetSelection.cs:21` | `PresetSelection` | campo | `PRESET_BASE_OPTION_WIDTH` | private const | |
| `SAIN/Preset/Editor/PresetSelection.cs:22` | `PresetSelection` | campo | `PRESET_ALERT_HEIGHT` | private const | |
| `SAIN/Preset/Editor/PresetSelection.cs:24` | `PresetSelection` | método | `PresetSelectionMenu` | public static | |
| `SAIN/Preset/Editor/PresetSelection.cs:51` | `PresetSelection` | método | `checkCreateWarning` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:74` | `PresetSelection` | método | `baseSelectionOptions` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:102` | `PresetSelection` | método | `selectDefault` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:137` | `PresetSelection` | método | `selectCustom` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:171` | `PresetSelection` | método | `checkCreateNew` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:229` | `PresetSelection` | método | `checkDeletePreset` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:258` | `PresetSelection` | campo | `_deletePresetConfirmation1` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:259` | `PresetSelection` | campo | `_deletePresetConfirmation2` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:261` | `PresetSelection` | método | `LabeledTextField` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:271` | `PresetSelection` | campo | `_makeNewPresetMenuToggle` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:273` | `PresetSelection` | campo | `NewName` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:274` | `PresetSelection` | campo | `NewDescription` | private static | |
| `SAIN/Preset/Editor/PresetSelection.cs:275` | `PresetSelection` | campo | `NewCreator` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:18` | `SAINEditor` | construtor | `SAINEditor` |  | |
| `SAIN/Preset/Editor/SAINEditor.cs:23` | `SAINEditor` | método | `Init` | public static | |
| `SAIN/Preset/Editor/SAINEditor.cs:34` | `SAINEditor` | método | `ToggleGUI` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:39` | `SAINEditor` | campo | `CheckKeyLimiter` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:40` | `SAINEditor` | campo | `ShiftKeyPressed` | public static | |
| `SAIN/Preset/Editor/SAINEditor.cs:41` | `SAINEditor` | campo | `CtrlKeyPressed` | public static | |
| `SAIN/Preset/Editor/SAINEditor.cs:42` | `SAINEditor` | campo | `ToggleKeyPressed` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:43` | `SAINEditor` | campo | `EscapeKeyPressed` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:45` | `SAINEditor` | método | `CheckKeys` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:57` | `SAINEditor` | método | `ManualUpdate` | public static | |
| `SAIN/Preset/Editor/SAINEditor.cs:80` | `SAINEditor` | método | `LateUpdate` | public static | |
| `SAIN/Preset/Editor/SAINEditor.cs:88` | `SAINEditor` | método | `OnGUI` | public static | |
| `SAIN/Preset/Editor/SAINEditor.cs:109` | `SAINEditor` | campo | `CacheCreated` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:111` | `SAINEditor` | método | `MainWindowFunc` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:130` | `SAINEditor` | método | `CreateDragBar` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:141` | `SAINEditor` | campo | `ExceptionString` | public static | |
| `SAIN/Preset/Editor/SAINEditor.cs:143` | `SAINEditor` | campo | `SaveContent` | private static readonly | |
| `SAIN/Preset/Editor/SAINEditor.cs:148` | `SAINEditor` | método | `CreateTopBarOptions` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:180` | `SAINEditor` | método | `DrawTooltip` | private static | |
| `SAIN/Preset/Editor/SAINEditor.cs:194` | `SAINEditor` | campo | `width` | const | |
| `SAIN/Preset/Editor/SAINEditor.cs:213` | `SAINEditor` | campo | `OpenTabRect` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:8` | `SAINLayout` | método | `Box` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:13` | `SAINLayout` | método | `Box` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:18` | `SAINLayout` | método | `Box` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:23` | `SAINLayout` | método | `Box` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:28` | `SAINLayout` | método | `Box` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:33` | `SAINLayout` | método | `BlankBox` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:38` | `SAINLayout` | método | `BlankBox` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:43` | `SAINLayout` | método | `ToolTip` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:48` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:53` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:58` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:63` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:72` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:81` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:86` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:91` | `SAINLayout` | método | `Label` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:96` | `SAINLayout` | método | `TextField` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:109` | `SAINLayout` | método | `TextArea` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:122` | `SAINLayout` | método | `Button` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:127` | `SAINLayout` | método | `Button` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:132` | `SAINLayout` | método | `Button` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:137` | `SAINLayout` | método | `Button` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:142` | `SAINLayout` | método | `Button` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:147` | `SAINLayout` | método | `Button` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:157` | `SAINLayout` | método | `Toggle` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:162` | `SAINLayout` | método | `Toggle` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:167` | `SAINLayout` | método | `Toggle` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:179` | `SAINLayout` | método | `Toggle` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:184` | `SAINLayout` | método | `Toggle` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:197` | `SAINLayout` | método | `CompareValuePlaySound` | private static | |
| `SAIN/Preset/Editor/SAINLayout.cs:207` | `SAINLayout` | método | `HorizontalSlider` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:230` | `SAINLayout` | método | `BeginHorizontalSpace` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:236` | `SAINLayout` | método | `EndHorizontalSpace` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:242` | `SAINLayout` | método | `BeginHorizontal` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:251` | `SAINLayout` | método | `BeginHorizontal` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:260` | `SAINLayout` | método | `EndHorizontal` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:269` | `SAINLayout` | método | `EndHorizontal` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:278` | `SAINLayout` | método | `BeginVertical` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:287` | `SAINLayout` | método | `EndVertical` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:296` | `SAINLayout` | método | `BeginArea` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:301` | `SAINLayout` | método | `EndArea` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:306` | `SAINLayout` | método | `Space` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:314` | `SAINLayout` | método | `BeginGroup` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:319` | `SAINLayout` | método | `EndGroup` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:324` | `SAINLayout` | método | `ExpandHeight` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:329` | `SAINLayout` | método | `ExpandWidth` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:334` | `SAINLayout` | método | `FlexibleSpace` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:342` | `SAINLayout` | método | `BeginScrollView` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:347` | `SAINLayout` | método | `BeginScrollView` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:352` | `SAINLayout` | método | `BeginScrollView` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:357` | `SAINLayout` | método | `EndScrollView` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:362` | `SAINLayout` | método | `EndScrollView` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:367` | `SAINLayout` | método | `GetStyle` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:372` | `SAINLayout` | método | `Height` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:377` | `SAINLayout` | método | `Width` | public static | |
| `SAIN/Preset/Editor/SAINLayout.cs:382` | `SAINLayout` | método | `NewWindow` | public static | |
| `SAIN/Preset/Editor/SettingsContainer.cs:11` | `SettingsContainer` | construtor | `SettingsContainer` |  | |
| `SAIN/Preset/Editor/SettingsContainer.cs:29` | `SettingsContainer` | campo | `Name` | public readonly | |
| `SAIN/Preset/Editor/SettingsContainer.cs:31` | `SettingsContainer` | campo | `Categories` | public readonly | |
| `SAIN/Preset/Editor/SettingsContainer.cs:32` | `SettingsContainer` | campo | `SelectedCategories` | public readonly | |
| `SAIN/Preset/Editor/SettingsContainer.cs:34` | `SettingsContainer` | campo | `SearchPattern` | public | |
| `SAIN/Preset/Editor/SettingsContainer.cs:36` | `SettingsContainer` | campo | `Open` | public | |
| `SAIN/Preset/Editor/SettingsContainer.cs:37` | `SettingsContainer` | campo | `SecondOpen` | public | |
| `SAIN/Preset/Editor/SettingsContainer.cs:38` | `SettingsContainer` | campo | `Scroll` | public | |
| `SAIN/Preset/Editor/SettingsContainer.cs:39` | `SettingsContainer` | campo | `SecondScroll` | public | |
| `SAIN/Preset/Editor/SettingsContainers.cs:8` | `SettingsContainers` | campo | `Containers` | private static readonly | |
| `SAIN/Preset/Editor/SettingsContainers.cs:10` | `SettingsContainers` | método | `GetContainer` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:29` | `AttributesGUI` | método | `GetAttributeInfo` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:40` | `AttributesGUI` | método | `AddAttributesToDictionary` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:56` | `AttributesGUI` | método | `EditValue` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:81` | `AttributesGUI` | método | `CheckEditValue` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:138` | `AttributesGUI` | método | `CheckEditDictionary` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:149` | `AttributesGUI` | método | `EditGenericStructDictionary` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:200` | `AttributesGUI` | método | `EditSuppressionDict` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:216` | `AttributesGUI` | método | `DisplayString` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:228` | `AttributesGUI` | método | `DisplayString` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:246` | `AttributesGUI` | método | `FindListTypeAndEdit` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:347` | `AttributesGUI` | método | `CreatePersonalityDict` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:364` | `AttributesGUI` | método | `CreatePersonalityDict` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:397` | `AttributesGUI` | campo | `openedSelections` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:398` | `AttributesGUI` | campo | `_tempBossPersDict` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:400` | `AttributesGUI` | método | `SelectPersonality` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:402` | `AttributesGUI` | campo | `gridOptionHeight` | const | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:444` | `AttributesGUI` | campo | `personalities_strings` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:446` | `AttributesGUI` | método | `CreateLabelStyle` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:460` | `AttributesGUI` | método | `StartConfigEntry` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:492` | `AttributesGUI` | método | `EditFloatBoolInt` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:611` | `AttributesGUI` | método | `EditAllStealthValues` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:636` | `AttributesGUI` | método | `EditStealthValueList` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:653` | `AttributesGUI` | método | `GetDefault` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:670` | `AttributesGUI` | método | `EditStealthValue` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:693` | `AttributesGUI` | método | `ExpandableList` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:698` | `AttributesGUI` | método | `ExpandableList` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:714` | `AttributesGUI` | método | `EditBoolDictionary` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:771` | `AttributesGUI` | método | `EditDispersionDictionary` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:800` | `AttributesGUI` | método | `EditLocationDict` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:844` | `AttributesGUI` | método | `EditAILimitDictionary` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:889` | `AttributesGUI` | método | `EditDispStruct` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:992` | `AttributesGUI` | método | `ResetButton` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:997` | `AttributesGUI` | método | `Slider` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1005` | `AttributesGUI` | método | `EditFloatDictionary` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1066` | `AttributesGUI` | método | `EditAllValuesInObj` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1084` | `AttributesGUI` | método | `EditAllValuesInObj` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1099` | `AttributesGUI` | método | `GetIndentValue` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1101` | `AttributesGUI` | campo | `defaultIndent` | const | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1114` | `AttributesGUI` | método | `DisplayCategory` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1208` | `AttributesGUI` | método | `DrawCategory` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1220` | `AttributesGUI` | método | `DisplayOptionsByCategory` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1236` | `AttributesGUI` | método | `GetCategories` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1254` | `ConfigParams` | campo | `SettingsObject` | public | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1255` | `ConfigParams` | campo | `Search` | public | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1256` | `ConfigParams` | campo | `EntryConfig` | public | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1257` | `ConfigParams` | campo | `ListDepth` | public | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1258` | `ConfigParams` | campo | `Name` | public | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1261` | `AttributesGUI` | método | `DisplayConfigGUI` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1282` | `AttributesGUI` | método | `GetConfigValue` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1298` | `AttributesGUI` | método | `SetConfigValue` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1315` | `AttributesGUI` | método | `GetAllAttributeInfos` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1330` | `AttributesGUI` | método | `EditAllValuesInObj` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1362` | `AttributesGUI` | método | `SkipForSearch` | public static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1372` | `AttributesGUI` | campo | `_listOpen` | private static readonly | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1373` | `AttributesGUI` | campo | `_failedAdds` | private static readonly | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1374` | `AttributesGUI` | campo | `_defaultEntryConfig` | private static readonly | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1375` | `AttributesGUI` | campo | `_labelStyle` | private static | |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1376` | `AttributesGUI` | campo | `_attributeClasses` | private static readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:8` | `NameAndDescriptionAttribute` | construtor | `NameAndDescriptionAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:14` | `NameAndDescriptionAttribute` | campo | `Name` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:15` | `NameAndDescriptionAttribute` | campo | `Description` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:20` | `StringAttribute` | construtor | `StringAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:25` | `StringAttribute` | campo | `Value` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:30` | `NameAttribute` | construtor | `NameAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:36` | `DescriptionAttribute` | construtor | `DescriptionAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:42` | `CategoryAttribute` | construtor | `CategoryAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:48` | `SectionAttribute` | construtor | `SectionAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:54` | `DefaultFloatAttribute` | construtor | `DefaultFloatAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:59` | `DefaultFloatAttribute` | campo | `Value` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:64` | `MinMaxAttribute` | construtor | `MinMaxAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:70` | `DifficultyModAttribute` | construtor | `DifficultyModAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:76` | `PercentageAttribute` | construtor | `PercentageAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:82` | `Percentage0to1Attribute` | construtor | `Percentage0to1Attribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:88` | `Percentage01to99Attribute` | construtor | `Percentage01to99Attribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:94` | `GUIValuesAttribute` | construtor | `GUIValuesAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:101` | `GUIValuesAttribute` | método | `Clamp` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:106` | `GUIValuesAttribute` | método | `Round` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:111` | `GUIValuesAttribute` | campo | `Min` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:112` | `GUIValuesAttribute` | campo | `Max` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:113` | `GUIValuesAttribute` | campo | `Rounding` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:118` | `DefaultDictionaryAttribute` | construtor | `DefaultDictionaryAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:124` | `DefaultListAttribute` | construtor | `DefaultListAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:130` | `AdvancedAttribute` | construtor | `AdvancedAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:136` | `DeveloperOptionAttribute` | construtor | `DeveloperOptionAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:142` | `SimpleValueAttribute` | construtor | `SimpleValueAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:148` | `DebugAttribute` | construtor | `DebugAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:154` | `ExperimentalAttribute` | construtor | `ExperimentalAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:160` | `HiddenAttribute` | construtor | `HiddenAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:166` | `CopyValueAttribute` | construtor | `CopyValueAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:172` | `BoolAttribute` | construtor | `BoolAttribute` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:177` | `BoolAttribute` | campo | `Value` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:11` | `ConfigInfoClass` | construtor | `ConfigInfoClass` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:17` | `ConfigInfoClass` | construtor | `ConfigInfoClass` |  | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:45` | `ConfigInfoClass` | campo | `MemberInfo` | public readonly | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:47` | `ConfigInfoClass` | método | `GetValue` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:67` | `ConfigInfoClass` | método | `SetValue` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:84` | `ConfigInfoClass` | método | `Clamp` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:89` | `ConfigInfoClass` | método | `GetInfo` | private | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:125` | `ConfigInfoClass` | método | `Get` | private | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:136` | `ConfigInfoClass` | campo | `DictionaryString` | private | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:138` | `ConfigInfoClass` | propriedade | `Name` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:139` | `ConfigInfoClass` | propriedade | `Description` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:140` | `ConfigInfoClass` | propriedade | `Category` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:141` | `ConfigInfoClass` | propriedade | `Min` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:142` | `ConfigInfoClass` | propriedade | `Max` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:143` | `ConfigInfoClass` | propriedade | `Rounding` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:144` | `ConfigInfoClass` | propriedade | `Hidden` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:145` | `ConfigInfoClass` | propriedade | `AdvancedOption` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:146` | `ConfigInfoClass` | propriedade | `DeveloperOption` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:147` | `ConfigInfoClass` | propriedade | `Debug` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:148` | `ConfigInfoClass` | propriedade | `SimpleValueEdit` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:149` | `ConfigInfoClass` | propriedade | `DefaultFloatValue` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:151` | `ConfigInfoClass` | propriedade | `CopyValue` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:163` | `ConfigInfoClass` | propriedade | `EListType` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:164` | `ConfigInfoClass` | propriedade | `ListType` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:165` | `ConfigInfoClass` | propriedade | `SecondaryListType` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:167` | `ConfigInfoClass` | campo | `MenuOpen` | public | |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:169` | `ConfigInfoClass` | método | `GetDefault` | public | |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs:8` | `GUIEntryConfig` | campo | `TARGT_WIDTH_SCALE` | private const | |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs:55` | `GUIEntryConfig` | método | `Params` | private | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:8` | `ApplyToStyle` | método | `BackgroundAllStates` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:14` | `ApplyToStyle` | método | `BackgroundAllStates` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:20` | `ApplyToStyle` | método | `BackgroundNotOn` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:28` | `ApplyToStyle` | método | `BackgroundOn` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:36` | `ApplyToStyle` | método | `BackgroundNormal` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:45` | `ApplyToStyle` | método | `BackgroundActive` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:54` | `ApplyToStyle` | método | `BackgroundFocused` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:63` | `ApplyToStyle` | método | `BackgroundHover` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:72` | `ApplyToStyle` | método | `BackgroundNormal` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:77` | `ApplyToStyle` | método | `BackgroundActive` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:82` | `ApplyToStyle` | método | `BackgroundFocused` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:87` | `ApplyToStyle` | método | `BackgroundHover` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:92` | `ApplyToStyle` | método | `Background` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:128` | `ApplyToStyle` | método | `TextColorAllStates` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:134` | `ApplyToStyle` | método | `TextColorAllStates` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:140` | `ApplyToStyle` | método | `TextColorNotOn` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:148` | `ApplyToStyle` | método | `TextColorOn` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:156` | `ApplyToStyle` | método | `TextColorNormal` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:165` | `ApplyToStyle` | método | `TextColorActive` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:174` | `ApplyToStyle` | método | `TextColorFocused` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:183` | `ApplyToStyle` | método | `TextColorHover` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:192` | `ApplyToStyle` | método | `TextColorNormal` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:197` | `ApplyToStyle` | método | `TextColorActive` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:202` | `ApplyToStyle` | método | `TextColorFocused` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:207` | `ApplyToStyle` | método | `TextColorHover` | public static | |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:212` | `ApplyToStyle` | método | `TextColor` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:20` | `BuilderClass` | método | `SearchBox` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:26` | `BuilderClass` | método | `SearchBox` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:50` | `SearchParams` | construtor | `SearchParams` |  | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:56` | `SearchParams` | campo | `labelWidth` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:63` | `SearchParams` | campo | `textFieldWidth` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:70` | `SearchParams` | campo | `clearWidth` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:80` | `GUIParams` | construtor | `GUIParams` |  | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:85` | `GUIParams` | campo | `Options` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:87` | `GUIParams` | campo | `optionHeight` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:88` | `GUIParams` | campo | `optionSpacing` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:90` | `GUIParams` | método | `Spacing` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:125` | `GUIParams` | campo | `FixedSpaceWidth` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:127` | `GUIParams` | método | `Start` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:148` | `GUIParams` | método | `End` | public | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:181` | `BuilderClass` | método | `SaveChanges` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:191` | `BuilderClass` | campo | `alertWidth` | const | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:213` | `BuilderClass` | método | `Alert` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:232` | `BuilderClass` | método | `Alert` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:251` | `BuilderClass` | método | `MinValueBox` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:261` | `BuilderClass` | método | `MaxValueBox` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:271` | `BuilderClass` | método | `ResultBox` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:282` | `BuilderClass` | método | `CleanString` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:299` | `BuilderClass` | método | `CleanString` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:308` | `BuilderClass` | método | `CleanString` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:321` | `BuilderClass` | método | `CleanString` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:330` | `BuilderClass` | método | `SelectionGrid` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:346` | `BuilderClass` | método | `SelectionGrid` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:351` | `BuilderClass` | método | `SelectionGrid` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:356` | `BuilderClass` | método | `SelectionGrid` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:368` | `BuilderClass` | método | `SelectionGrid` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:380` | `BuilderClass` | método | `StartSelection` | private static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:388` | `BuilderClass` | método | `HorizontalSpacing` | private static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:400` | `BuilderClass` | campo | `SelectionSound` | private static readonly | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:402` | `BuilderClass` | método | `CheckToggle` | private static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:414` | `BuilderClass` | método | `SelectionGridExpandHeight` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:459` | `BuilderClass` | método | `StyleHandler` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:479` | `BuilderClass` | método | `SelectionGridExpandWidth` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:514` | `BuilderClass` | método | `SelectionGridExpandWidth` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:549` | `BuilderClass` | método | `VerticalGridRects` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:570` | `BuilderClass` | método | `HorizontalGridRects` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:591` | `BuilderClass` | método | `AnimateHeight` | private static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:608` | `BuilderClass` | método | `AnimateWidth` | private static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:625` | `BuilderClass` | método | `Animate` | private static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:647` | `BuilderClass` | método | `ExpandableMenu` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:662` | `BuilderClass` | método | `CreateSlider` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:674` | `BuilderClass` | método | `CreateSlider` | public static | |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:687` | `BuilderClass` | método | `Backgrounds` | private static | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:8` | `ButtonsClass` | campo | `InfoWidth` | private const | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:10` | `ButtonsClass` | método | `InfoBox` | public static | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:15` | `ButtonsClass` | método | `InfoBox` | public static | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:20` | `ButtonsClass` | método | `InfoBox` | public static | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:26` | `ButtonsClass` | método | `Toggle` | public static | |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:31` | `ButtonsClass` | método | `SingleTextBool` | public static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:21` | `ColorsClass` | método | `CreateCache` | public static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:52` | `ColorsClass` | método | `GetRandomColor` | public static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:61` | `ColorsClass` | método | `CreateRandom` | private static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:72` | `ColorsClass` | campo | `RandomColors` | private static readonly | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:74` | `ColorsClass` | campo | `SchemeName` | public static readonly | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:76` | `ColorsClass` | campo | `ColorSchemeDictionary` | public static readonly | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:77` | `ColorsClass` | campo | `GrayColorScheme` | public static readonly | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:79` | `ColorsClass` | método | `GetColor` | public static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:88` | `ColorsClass` | método | `GetColor` | public static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:97` | `ColorsClass` | método | `AddColor` | public static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:109` | `ColorsClass` | método | `AddColor` | public static | |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:121` | `ColorsClass` | método | `Gray` | private static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:9` | `CursorSettings` | campo | `_displayingWindow` | private static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:44` | `CursorSettings` | método | `InitCursor` | public static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:60` | `CursorSettings` | método | `SetUnlockCursor` | public static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:80` | `CursorSettings` | campo | `_curLockState` | private static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:81` | `CursorSettings` | campo | `_curVisible` | private static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:82` | `CursorSettings` | campo | `_previousCursorLockState` | private static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:83` | `CursorSettings` | campo | `_previousCursorVisible` | private static | |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:84` | `CursorSettings` | campo | `_obsoleteCursor` | private static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:15` | `ModifyLists` | método | `EditDictionary` | public static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:24` | `ModifyLists` | método | `AddOrRemove` | public static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:44` | `ModifyLists` | método | `AddOrRemoveConfigOptions` | public static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:98` | `ModifyLists` | método | `AddOrRemove` | private static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:117` | `ModifyLists` | método | `AddOrRemove` | public static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:138` | `ModifyLists` | método | `AddOrRemove` | public static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:157` | `ModifyLists` | método | `AddOrRemove` | public static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:176` | `ModifyLists` | método | `AddOrRemove` | public static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:187` | `ModifyLists` | método | `AddOrRemove` | private static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:215` | `ModifyLists` | método | `StartListEdit` | private static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:225` | `ModifyLists` | método | `ListSpacing` | private static | |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:238` | `ModifyLists` | método | `EndListEdit` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:7` | `MouseFunctions` | método | `Update` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:12` | `MouseFunctions` | método | `OnGUI` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:14` | `MouseFunctions` | método | `CheckMouseDrag` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:19` | `MouseFunctions` | método | `CheckMouseDrag` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:24` | `MouseFunctions` | método | `IsMouseInside` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:29` | `MouseFunctions` | campo | `MOUSE_FUNC_TIME` | private const | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:31` | `MouseFunctions` | campo | `_lastMousePos` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:33` | `MouseFunctions` | método | `checkMouseEvents` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:52` | `MouseFunctions` | campo | `_mouseMoveTime` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:54` | `MouseFunctions` | método | `IsMouseInside` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:59` | `MouseFunctions` | método | `IsNearMouse` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:64` | `MouseFunctions` | método | `IsNearMouse` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:82` | `MouseDragClass` | campo | `FullScreen` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:83` | `MouseDragClass` | campo | `BlankStyle` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:85` | `MouseDragClass` | campo | `DragRectangle` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:86` | `MouseDragClass` | campo | `DrawPosition` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:87` | `MouseDragClass` | campo | `color` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:88` | `MouseDragClass` | campo | `mousePositions` | private static readonly | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:89` | `MouseDragClass` | campo | `mousePositions2D` | private static readonly | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:90` | `MouseDragClass` | campo | `drawRect` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:92` | `MouseDragClass` | método | `OnGUI` | public static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:104` | `MouseDragClass` | método | `EmptyWindowFunc` | private static | |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:109` | `MouseDragClass` | método | `DrawRectangle` | private static | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:23` | `RectLayout` | método | `GetScaling` | private static | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:29` | `RectLayout` | campo | `MainWindow` | public static | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:31` | `RectLayout` | campo | `RectHeight` | private const | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:32` | `RectLayout` | campo | `ExitWidth` | private const | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:33` | `RectLayout` | campo | `SaveAllWidth` | private const | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:34` | `RectLayout` | campo | `AdvWidth` | private const | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:36` | `RectLayout` | campo | `ExitStartX` | private static readonly | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:37` | `RectLayout` | campo | `SaveAllStartX` | private static readonly | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:38` | `RectLayout` | campo | `AdvRectStartX` | private static readonly | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:39` | `RectLayout` | campo | `DragWidth` | private static readonly | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:41` | `RectLayout` | campo | `ExitRect` | public static | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:42` | `RectLayout` | campo | `DragRect` | public static | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:43` | `RectLayout` | campo | `SaveAllRect` | public static | |
| `SAIN/Preset/Editor/Util/RectLayout.cs:44` | `RectLayout` | campo | `AdvRect` | public static | |
| `SAIN/Preset/Editor/Util/Sounds.cs:15` | `Sounds` | campo | `_soundsWrapper` | private static | |
| `SAIN/Preset/Editor/Util/Sounds.cs:16` | `Sounds` | campo | `_audioSource` | private static | |
| `SAIN/Preset/Editor/Util/Sounds.cs:18` | `Sounds` | método | `getWrapper` | private static | |
| `SAIN/Preset/Editor/Util/Sounds.cs:24` | `Sounds` | método | `PlaySound` | public static | |
| `SAIN/Preset/Editor/Util/Sounds.cs:38` | `Sounds` | método | `playSound` | private static | |
| `SAIN/Preset/Editor/Util/Sounds.cs:64` | `Sounds` | campo | `SoundLimiter` | private static | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:12` | `StylesClass` | método | `CreateCache` | public static | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:20` | `StylesClass` | campo | `Styles` | private static readonly | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:22` | `StylesClass` | método | `GetStyle` | public static | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:31` | `StylesClass` | método | `GetFontStyleDynamic` | public static | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:50` | `StylesClass` | campo | `DynamicStyles` | private static readonly | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:52` | `StylesClass` | método | `CreateStyles` | private static | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:318` | `DynamicStyle` | campo | `Normal` | public | |
| `SAIN/Preset/Editor/Util/StylesClass.cs:319` | `DynamicStyle` | campo | `Active` | public | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:9` | `TexturesClass` | método | `CreateCache` | public static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:31` | `TexturesClass` | método | `GetRandomGray` | public static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:41` | `TexturesClass` | campo | `RandomColors` | private static readonly | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:43` | `TexturesClass` | método | `GetTexture` | public static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:52` | `TexturesClass` | método | `GetCustom` | public static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:61` | `TexturesClass` | campo | `ColorTextures` | public static readonly | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:63` | `TexturesClass` | campo | `CustomTextures` | public static readonly | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:65` | `TexturesClass` | método | `NewTexture` | public static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:78` | `TexturesClass` | método | `DrawSliderBackGrounds` | public static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:99` | `TexturesClass` | método | `drawSliderThumb` | private static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:112` | `TexturesClass` | método | `getThumbColor` | private static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:131` | `TexturesClass` | método | `color` | private static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:136` | `TexturesClass` | método | `color` | private static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:141` | `TexturesClass` | método | `drawTexture` | private static | |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:155` | `TexturesClass` | método | `drawTexture` | private static | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:9` | `GearStealthValuesClass` | campo | `ItemStealthValues` | public | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:10` | `GearStealthValuesClass` | campo | `Defaults` | public readonly | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:12` | `GearStealthValuesClass` | construtor | `GearStealthValuesClass` |  | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:26` | `GearStealthValuesClass` | método | `import` | private | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:55` | `GearStealthValuesClass` | método | `Export` | public static | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:79` | `GearStealthValuesClass` | método | `initDefaults` | private | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:94` | `GearStealthValuesClass` | método | `getList` | private | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:104` | `GearStealthValuesClass` | método | `addItem` | private | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:131` | `GearStealthValuesClass` | método | `doesItemExist` | private | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:143` | `GearStealthValuesClass` | campo | `backpack_pilgrim` | private const | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:144` | `GearStealthValuesClass` | campo | `backpack_raid` | private const | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:145` | `GearStealthValuesClass` | campo | `boonie_MILTEC` | private const | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:146` | `GearStealthValuesClass` | campo | `boonie_CHIMERA` | private const | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:147` | `GearStealthValuesClass` | campo | `boonie_DOORKICKER` | private const | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:148` | `GearStealthValuesClass` | campo | `boonie_JACK_PYKE` | private const | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:149` | `GearStealthValuesClass` | campo | `helmet_TAN_ULACH` | private const | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:150` | `GearStealthValuesClass` | campo | `helmet_UNTAR_BLUE` | private const | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:9` | `ItemStealthValue` | campo | `Name` | public | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:10` | `ItemStealthValue` | campo | `EquipmentType` | public | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:11` | `ItemStealthValue` | campo | `ItemID` | public | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:12` | `ItemStealthValue` | campo | `StealthValue` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:14` | `GlobalSettingsClass` | campo | `Instance` | public static | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:16` | `GlobalSettingsClass` | construtor | `GlobalSettingsClass` |  | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:21` | `GlobalSettingsClass` | método | `ImportGlobalSettings` | public static | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:34` | `GlobalSettingsClass` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:41` | `GlobalSettingsClass` | campo | `Difficulty` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:43` | `GlobalSettingsClass` | campo | `General` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:45` | `GlobalSettingsClass` | campo | `Aiming` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:47` | `GlobalSettingsClass` | campo | `Hearing` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:49` | `GlobalSettingsClass` | campo | `Location` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:51` | `GlobalSettingsClass` | campo | `Look` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:53` | `GlobalSettingsClass` | campo | `Mind` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:55` | `GlobalSettingsClass` | campo | `Move` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:57` | `GlobalSettingsClass` | campo | `Steering` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:59` | `GlobalSettingsClass` | campo | `Shoot` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:61` | `GlobalSettingsClass` | campo | `Talk` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:64` | `GlobalSettingsClass` | campo | `SquadTalk` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:67` | `GlobalSettingsClass` | campo | `PowerCalc` | public | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:69` | `GlobalSettingsClass` | método | `InitList` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:9` | `AimSettings` | campo | `HitEffects` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:16` | `AimSettings` | campo | `AimCenterMassGlobal` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:22` | `AimSettings` | campo | `EnemyVelocityMaxBuff` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:30` | `AimSettings` | campo | `EnemyVelocityMaxDebuff` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:38` | `AimSettings` | campo | `EnemySprintingScatterMulti` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:45` | `AimSettings` | campo | `ScatterMulti_PoseLevel` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:52` | `AimSettings` | campo | `ScatterMulti_Prone` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:61` | `AimSettings` | campo | `ScatterMulti_PartVis` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:70` | `AimSettings` | campo | `OpticFarMulti` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:79` | `AimSettings` | campo | `OpticFarDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:88` | `AimSettings` | campo | `OpticCloseMulti` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:98` | `AimSettings` | campo | `OpticCloseDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:107` | `AimSettings` | campo | `RedDotFarMulti` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:117` | `AimSettings` | campo | `RedDotFarDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:126` | `AimSettings` | campo | `RedDotCloseMulti` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:136` | `AimSettings` | campo | `RedDotCloseDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:145` | `AimSettings` | campo | `IronSightFarMulti` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:155` | `AimSettings` | campo | `IronSightScaleDistanceStart` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:165` | `AimSettings` | campo | `IronSightScaleDistanceEnd` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:176` | `AimSettings` | campo | `CenterMassVal` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:184` | `AimSettings` | campo | `MinAimTime` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:191` | `AimSettings` | campo | `FasterCQBReactionsGlobal` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:197` | `AimSettings` | campo | `AimDownSightsAimTimeMultiplier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:199` | `AimSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs:8` | `CloneSettingsClass` | método | `CopyFields` | public static | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:7` | `None` | método | `HearingDelaySettings` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:16` | `None` | campo | `AtPeace` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:17` | `None` | campo | `ActiveEnemy` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:18` | `None` | campo | `OtherEnemy_Known` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:19` | `None` | campo | `OtherEnemy_Unknown` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:20` | `None` | campo | `RandomizationMin` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:21` | `None` | campo | `RandomizationMax` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:26` | `HearingSettings` | construtor | `HearingSettings` |  | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:35` | `HearingSettings` | campo | `defaultDispersion` | const | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:73` | `HearingSettings` | campo | `defaultDistance` | const | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:81` | `HearingSettings` | campo | `DOOR_OPEN_SOUND_RANGE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:87` | `HearingSettings` | campo | `DOOR_KICK_SOUND_RANGE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:93` | `HearingSettings` | campo | `JUMP_SOUND_RANGE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:97` | `HearingSettings` | campo | `JUMP_SOUND_INTERVAL` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:105` | `HearingSettings` | campo | `RAIN_SOUND_COEF_OUTSIDE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:113` | `HearingSettings` | campo | `RAIN_SOUND_COEF_INSIDE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:122` | `HearingSettings` | campo | `MaxFootstepAudioDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:131` | `HearingSettings` | campo | `MaxFootstepAudioDistanceNoHeadphones` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:139` | `HearingSettings` | campo | `HEAR_DISPERSION_VALUES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:148` | `HearingSettings` | campo | `HEAR_DISPERSION_VALUES_Defaults` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:158` | `HearingSettings` | campo | `HEAR_DISPERSION_BULLET_FELT_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:167` | `HearingSettings` | campo | `HEAR_DISPERSION_MIN` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:177` | `HearingSettings` | campo | `HEAR_DISPERSION_MIN_DISTANCE_THRESH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:184` | `HearingSettings` | campo | `HEAR_DISPERSION_MAX_DISPERSION` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:191` | `HearingSettings` | campo | `HEAR_DISPERSION_ANGLE_MULTI_MAX` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:198` | `HearingSettings` | campo | `HEAR_DISPERSION_ANGLE_MULTI_MIN` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:205` | `HearingSettings` | campo | `BUNKER_REDUCTION_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:212` | `HearingSettings` | campo | `BUNKER_ELEV_DIFF_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:219` | `HearingSettings` | campo | `GUNSHOT_OCCLUSION_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:226` | `HearingSettings` | campo | `GUNSHOT_OCCLUSION_MOD_SUPP` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:233` | `HearingSettings` | campo | `FOOTSTEP_OCCLUSION_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:240` | `HearingSettings` | campo | `FOOTSTEP_OCCLUSION_MOD_SPRINT` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:247` | `HearingSettings` | campo | `OTHER_OCCLUSION_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:254` | `HearingSettings` | campo | `GUNSHOT_ENVIR_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:261` | `HearingSettings` | campo | `FOOTSTEP_ENVIR_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:268` | `HearingSettings` | campo | `MIN_ENVIRONMENT_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:274` | `HearingSettings` | campo | `HEAR_MODIFIER_NO_EARS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:280` | `HearingSettings` | campo | `HEAR_MODIFIER_HEAVY_HELMET` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:286` | `HearingSettings` | campo | `HEAR_MODIFIER_DYING` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:293` | `HearingSettings` | campo | `HEAR_MODIFIER_SPRINT` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:300` | `HearingSettings` | campo | `HEAR_MODIFIER_HEAVYBREATH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:307` | `HearingSettings` | campo | `HEAR_MODIFIER_MIN_CLAMP` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:314` | `HearingSettings` | campo | `HEAR_MODIFIER_MAX_CLAMP` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:321` | `HearingSettings` | campo | `HEAR_MODIFIER_MAX_AFFECT_DIST` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:328` | `HearingSettings` | campo | `HEAR_CHANCE_MIN_DIST` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:335` | `HearingSettings` | campo | `HEAR_CHANCE_MIN_DIST_HEADPHONES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:344` | `HearingSettings` | campo | `HEAR_CHANCE_MIDRANGE_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:351` | `HearingSettings` | campo | `HEAR_CHANCE_MIDRANGE_MINCHANCE_HEADPHONES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:358` | `HearingSettings` | campo | `HEAR_CHANCE_LONGRANGE_MINCHANCE_HEADPHONES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:365` | `HearingSettings` | campo | `HEAR_CHANCE_NOTMOVING_VELOCITY` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:372` | `HearingSettings` | campo | `HEAR_CHANCE_NOTMOVING_MINCHANCE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:378` | `HearingSettings` | campo | `HEAR_CHANCE_NOTMOVING_MINCHANCE_HEADPHONES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:385` | `HearingSettings` | campo | `HEAR_CHANCE_HEADPHONES_OTHERSOUNDS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:394` | `HearingSettings` | campo | `HEAR_CHANCE_CURRENTENEMY_MINCHANCE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:403` | `HearingSettings` | campo | `HEAR_CHANCE_CURRENTENEMY_MINCHANCE_HEADPHONES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:409` | `HearingSettings` | campo | `BaseSoundRange_Looting` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:415` | `HearingSettings` | campo | `BaseSoundRange_MovementTurnSkid` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:421` | `HearingSettings` | campo | `BaseSoundRange_GrenadePinDraw` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:427` | `HearingSettings` | campo | `BaseSoundRange_Footstep` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:433` | `HearingSettings` | campo | `BaseSoundRange_Sprint` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:439` | `HearingSettings` | campo | `BaseSoundRange_Jump` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:445` | `HearingSettings` | campo | `BaseSoundRange_Prone` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:451` | `HearingSettings` | campo | `BaseSoundRange_Healing` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:457` | `HearingSettings` | campo | `BaseSoundRange_Reload` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:463` | `HearingSettings` | campo | `BaseSoundRange_Surgery` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:469` | `HearingSettings` | campo | `BaseSoundRange_DryFire` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:475` | `HearingSettings` | campo | `MaxSoundRange_FallLanding` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:481` | `HearingSettings` | campo | `BaseSoundRange_AimingandGearRattle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:487` | `HearingSettings` | campo | `BaseSoundRange_EatDrink` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:492` | `HearingSettings` | campo | `MaxRangeToReportEnemyActionNoHeadset` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:497` | `HearingSettings` | campo | `BaseHearingDelaySettings` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:504` | `HearingSettings` | campo | `HEARINGDELAY_SETTINGS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:511` | `HearingSettings` | método | `GetDelaySettings` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:523` | `HearingSettings` | campo | `GunshotAudioMultiplier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:528` | `HearingSettings` | campo | `FootstepAudioMultiplier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:534` | `HearingSettings` | campo | `SuppressorModifier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:540` | `HearingSettings` | campo | `SubsonicModifier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:548` | `HearingSettings` | campo | `HearingDistances` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:585` | `HearingSettings` | campo | `HearingDistancesDefaults` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:620` | `HearingSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:629` | `HearingSettings` | campo | `_dispersion_descr` | private const | |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:642` | `HearingSettings` | campo | `_hear_angle_descr` | private const | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:10` | `HitEffectSettings` | campo | `HIT_REACTION_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:15` | `HitEffectSettings` | campo | `DAMAGE_MANUAL_MODIFIER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:23` | `HitEffectSettings` | campo | `USE_HIT_POINT_DIRECTION` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:27` | `HitEffectSettings` | campo | `HIT_POINT_DIRECTION_BASE_DISTANCE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:33` | `HitEffectSettings` | campo | `DAMAGE_BASE_MIN_ANGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:39` | `HitEffectSettings` | campo | `DAMAGE_BASE_MAX_ANGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:48` | `HitEffectSettings` | campo | `DAMAGE_RECEIVED_BASELINE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:54` | `HitEffectSettings` | campo | `DAMAGE_MIN_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:60` | `HitEffectSettings` | campo | `DAMAGE_MAX_MOD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:62` | `HitEffectSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:12` | `LocationSettingsClass` | construtor | `LocationSettingsClass` |  | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:17` | `LocationSettingsClass` | método | `addNewLocations` | private | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:34` | `LocationSettingsClass` | método | `Current` | public | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:57` | `LocationSettingsClass` | campo | `LocationSettings` | public | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:59` | `LocationSettingsClass` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:13` | `MindSettings` | método | `Update` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:17` | `MindSettings` | campo | `TARGET_SUPPRESS_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:22` | `MindSettings` | campo | `ForcePersonality` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:38` | `MindSettings` | campo | `PERS_BOSSES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:61` | `MindSettings` | campo | `GlobalAggression` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:68` | `MindSettings` | campo | `SneakyBots` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:75` | `MindSettings` | campo | `OnlySneakyPersonalitiesSneaky` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:81` | `MindSettings` | campo | `MaximumDistanceToBeSneaky` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:86` | `MindSettings` | campo | `SUPP_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:93` | `MindSettings` | campo | `SUPP_DISTANCE_SCALE_START` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:102` | `MindSettings` | campo | `SUPP_DISTANCE_SCALE_END` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:109` | `MindSettings` | campo | `SUPP_DISTANCE_AMP_DIST` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:116` | `MindSettings` | campo | `SUPP_DISTANCE_AMP_AMOUNT` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:122` | `MindSettings` | campo | `MaxUnderFireDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:130` | `MindSettings` | campo | `SUPPRESSION_STATES` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:192` | `MindSettings` | campo | `SUPP_AMOUNT_MULTI` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:200` | `MindSettings` | campo | `SUPP_STRENGTH_MULTI` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:207` | `MindSettings` | campo | `SUP_DECAY_AMOUNT` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:214` | `MindSettings` | campo | `SUP_DECAY_FREQ` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:221` | `MindSettings` | campo | `SUP_CHECK_FREQ` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:231` | `MindSettings` | campo | `SUPP_AMOUNTS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:268` | `MindSettings` | campo | `SUPP_AMOUNTS_DEFAULT` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:308` | `MindSettings` | campo | `SUPP_MAX_NUM` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:310` | `MindSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:11` | `MoveSettings` | campo | `LEAN_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:16` | `MoveSettings` | campo | `LEAN_INCOVER_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:21` | `MoveSettings` | campo | `JUMP_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:26` | `MoveSettings` | campo | `AUTOCROUCH_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:31` | `MoveSettings` | campo | `PRONE_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:36` | `MoveSettings` | campo | `PRONE_SUPPRESS_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:41` | `MoveSettings` | campo | `VAULT_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:46` | `MoveSettings` | campo | `VAULT_UNSTUCK_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:54` | `MoveSettings` | campo | `EditSprintSpeed` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:61` | `MoveSettings` | campo | `BotSprintNotMovingThreshold` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:68` | `MoveSettings` | campo | `BotSprintNotMovingCheckFreq` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:75` | `MoveSettings` | campo | `BOT_NOMOVE_TRYVAULT_TIME` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:82` | `MoveSettings` | campo | `BOT_NOMOVE_TRYJUMP_TIME` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:89` | `MoveSettings` | campo | `BOT_NOMOVE_RECALC_TIME` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:96` | `MoveSettings` | campo | `BotSprintCornerReachDist` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:102` | `MoveSettings` | campo | `BotWalkCornerReachDist` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:111` | `MoveSettings` | campo | `BotSprintCurrentCornerAngleMax` | public | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:113` | `MoveSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:17` | `PowerCalcSettings` | campo | `PMC_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:23` | `PowerCalcSettings` | campo | `SCAV_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:29` | `PowerCalcSettings` | campo | `SHOTGUN_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:35` | `PowerCalcSettings` | campo | `SMG_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:41` | `PowerCalcSettings` | campo | `ASSAULT_CARBINE_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:47` | `PowerCalcSettings` | campo | `ASSAULT_RIFLE_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:53` | `PowerCalcSettings` | campo | `MG_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:59` | `PowerCalcSettings` | campo | `SNIPE_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:65` | `PowerCalcSettings` | campo | `MARKSMAN_RIFLE_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:71` | `PowerCalcSettings` | campo | `PISTOL_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:77` | `PowerCalcSettings` | campo | `RED_DOT_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:83` | `PowerCalcSettings` | campo | `OPTIC_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:89` | `PowerCalcSettings` | campo | `SUPPRESSOR_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:95` | `PowerCalcSettings` | campo | `ARMOR_CLASS_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:104` | `PowerCalcSettings` | campo | `ARMOR_CLASS_COEF_REALISM` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:110` | `PowerCalcSettings` | campo | `HELMET_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:116` | `PowerCalcSettings` | campo | `HELMET_HEAVY_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:122` | `PowerCalcSettings` | campo | `FACESHIELD_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:128` | `PowerCalcSettings` | campo | `EARPRO_POWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:130` | `PowerCalcSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:135` | `PowerCalcSettings` | método | `CalcPower` | public | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:160` | `PowerCalcSettings` | método | `RolePower` | private | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:173` | `PowerCalcSettings` | método | `WeaponPower` | private | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:237` | `PowerCalcSettings` | método | `ArmorPower` | private | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:309` | `PowerCalcSettings` | método | `FindHighestArmorClass` | private | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:337` | `PowerCalcSettings` | campo | `armorComponents` | private static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:340` | `PowerCalcSettings` | campo | `_PMCS` | private static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:343` | `PowerCalcSettings` | campo | `_SCAVS` | private static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:10` | `SAINSettingsBase` | método | `Update` | public virtual | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:12` | `SAINSettingsBase` | método | `Apply` | public virtual | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:14` | `SAINSettingsBase` | método | `GetDefaults` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:19` | `SAINSettingsBase` | método | `CreateDefault` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:24` | `SAINSettingsBase` | método | `UpdateDefaults` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:31` | `SAINSettingsBase` | campo | `Defaults` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:33` | `SAINSettingsBase` | método | `Init` | public virtual | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:13` | `ShootSettings` | campo | `MIN_FIRE_RATE_INTERVAL` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:18` | `ShootSettings` | campo | `MAX_FIRE_RATE_INTERVAL` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:24` | `ShootSettings` | campo | `MAX_FIRE_RATE_COEF_FULLAUTO` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:32` | `ShootSettings` | campo | `FIRERATE_RANDOMIZATION_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:37` | `ShootSettings` | campo | `ONLY_SEMIAUTO_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:43` | `ShootSettings` | campo | `BOT_RECOIL_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:50` | `ShootSettings` | campo | `BOT_RECOIL_ADD` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:57` | `ShootSettings` | campo | `BOT_RECOIL_DECAY_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:68` | `ShootSettings` | campo | `BOT_RECOIL_BASELINE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:77` | `ShootSettings` | campo | `BOT_RECOIL_BASELINE_REALISM` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:91` | `ShootSettings` | campo | `AmmoCaliberShootability` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:128` | `ShootSettings` | campo | `AmmoCaliberShootabilityDefaults` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:171` | `ShootSettings` | campo | `AmmoCaliberFullAutoMaxDistances` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:208` | `ShootSettings` | campo | `AmmoCaliberFullAutoMaxDistancesDefaults` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:255` | `ShootSettings` | campo | `WeaponClassShootability` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:272` | `ShootSettings` | campo | `WeaponClassShootabilityDefaults` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:300` | `ShootSettings` | campo | `WeaponPerMeter` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:317` | `ShootSettings` | campo | `WeaponPerMeterDefaults` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:341` | `ShootSettings` | campo | `EngagementDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:358` | `ShootSettings` | campo | `EngagementDistanceDefaults` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:375` | `ShootSettings` | campo | `Shootability` | private const | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:378` | `ShootSettings` | campo | `Scaling` | private const | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:385` | `ShootSettings` | campo | `WeaponClassScaling` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:391` | `ShootSettings` | campo | `RecoilScaling` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:397` | `ShootSettings` | campo | `ErgoScaling` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:403` | `ShootSettings` | campo | `AmmoCaliberScaling` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:409` | `ShootSettings` | campo | `WeaponProficiencyScaling` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:415` | `ShootSettings` | campo | `DifficultyScaling` | public | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:417` | `ShootSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:11` | `SquadTalkSettings` | campo | `_reportReloadingChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:16` | `SquadTalkSettings` | campo | `_reportReloadingFreq` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:21` | `SquadTalkSettings` | campo | `_reportLostVisualChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:26` | `SquadTalkSettings` | campo | `_reportRatChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:31` | `SquadTalkSettings` | campo | `_reportRatTimeSinceSeen` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:36` | `SquadTalkSettings` | campo | `_reportEnemyConversationChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:41` | `SquadTalkSettings` | campo | `_reportEnemyMaxDist` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:46` | `SquadTalkSettings` | campo | `_reportEnemyHealthChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:51` | `SquadTalkSettings` | campo | `_reportEnemyHealthFreq` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:56` | `SquadTalkSettings` | campo | `_reportEnemyKilledChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:63` | `SquadTalkSettings` | campo | `_reportEnemyKilledSquadLeadChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:67` | `SquadTalkSettings` | campo | `_reportEnemyKilledToxicSquadLeader` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:72` | `SquadTalkSettings` | campo | `_friendCloseDist` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:77` | `SquadTalkSettings` | campo | `_reportFriendKilledChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:82` | `SquadTalkSettings` | campo | `_talkRetreatChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:87` | `SquadTalkSettings` | campo | `_talkRetreatFreq` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:90` | `SquadTalkSettings` | campo | `_talkRetreatTrigger` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:93` | `SquadTalkSettings` | campo | `_talkRetreatMask` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:97` | `SquadTalkSettings` | campo | `_talkRetreatGroupDelay` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:102` | `SquadTalkSettings` | campo | `_underFireNeedHelpChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:105` | `SquadTalkSettings` | campo | `_underFireNeedHelpTrigger` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:108` | `SquadTalkSettings` | campo | `_underFireNeedHelpMask` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:112` | `SquadTalkSettings` | campo | `_underFireNeedHelpGroupDelay` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:117` | `SquadTalkSettings` | campo | `_underFireNeedHelpFreq` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:122` | `SquadTalkSettings` | campo | `_enemyNeedHelpChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:127` | `SquadTalkSettings` | campo | `_hearNoiseChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:132` | `SquadTalkSettings` | campo | `_hearNoiseMaxDist` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:137` | `SquadTalkSettings` | campo | `_hearNoiseFreq` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:142` | `SquadTalkSettings` | campo | `_enemyLocationTalkChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:147` | `SquadTalkSettings` | campo | `_enemyLocationTalkTimeSinceSeen` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:152` | `SquadTalkSettings` | campo | `_enemyLocationTalkFreq` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:157` | `SquadTalkSettings` | campo | `_enemyLocationBehindAngle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:162` | `SquadTalkSettings` | campo | `_enemyLocationSideAngle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:167` | `SquadTalkSettings` | campo | `_enemyLocationFrontAngle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:169` | `SquadTalkSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:14` | `SteeringSettings` | campo | `MaxPathLengthPathVision` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:17` | `SteeringSettings` | campo | `characterHeight` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:20` | `SteeringSettings` | campo | `startHeight` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:27` | `SteeringSettings` | campo | `GeneratePointStackHeight` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:33` | `SteeringSettings` | campo | `DistanceBetweenPoints` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:37` | `SteeringSettings` | campo | `RANDOMSWAY_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:42` | `SteeringSettings` | campo | `RANDOMSWAY_CIRCLE_RADIUS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:47` | `SteeringSettings` | campo | `RANDOMSWAY_LOOP_DURATION` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:52` | `SteeringSettings` | campo | `RANDOMSWAY_CIRCLE_SCALE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:56` | `SteeringSettings` | campo | `MIN_STEERING_PITCH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:64` | `SteeringSettings` | campo | `STEER_LASTSEEN_TO_LASTKNOWN_DISTANCE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:68` | `SteeringSettings` | campo | `SMOOTHING_BY_STATE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:80` | `SteeringSettings` | campo | `ConvergenceBoost` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:84` | `SteeringSettings` | campo | `PathVisionMinCommandsPerJob` | public | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:86` | `SteeringSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:11` | `TalkSettings` | campo | `TalkativeScavs` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:16` | `TalkSettings` | campo | `TalkativePMCs` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:21` | `TalkSettings` | campo | `TalkativeRaidersRogues` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:26` | `TalkSettings` | campo | `TalkativeBosses` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:31` | `TalkSettings` | campo | `TalkativeGoons` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:37` | `TalkSettings` | campo | `FriendlyReponseChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:43` | `TalkSettings` | campo | `FriendlyReponseChanceAI` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:48` | `TalkSettings` | campo | `FriendlyReponseDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:53` | `TalkSettings` | campo | `FriendlyReponseDistanceAI` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:59` | `TalkSettings` | campo | `FriendlyResponseFrequencyLimit` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:64` | `TalkSettings` | campo | `FriendlyResponseMinRandomDelay` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:69` | `TalkSettings` | campo | `FriendlyResponseMaxRandomDelay` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:75` | `TalkSettings` | campo | `DisableBotTalkPatching` | public | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:77` | `TalkSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:9` | `BotBrains` | método | `Parse` | public static | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:14` | `BotBrains` | método | `Parse` | public static | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:23` | `BotBrains` | campo | `AllBrains` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:25` | `BotBrains` | campo | `AllBrainsList` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:27` | `BotBrains` | campo | `Bosses` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:45` | `BotBrains` | campo | `Followers` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:67` | `BotBrains` | campo | `Goons` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:69` | `BotBrains` | campo | `Special` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:60` | `AIBrains` | campo | `_allowedPlayerScavBrains` | private static | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:110` | `AIBrains` | campo | `_allowedPMCBrains` | private static | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:126` | `AIBrains` | campo | `_allowedScavBrains` | private static | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:128` | `AIBrains` | campo | `PMCs` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:130` | `AIBrains` | campo | `Scavs` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:132` | `AIBrains` | campo | `Goons` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:134` | `AIBrains` | campo | `Others` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:136` | `AIBrains` | campo | `Bosses` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:155` | `AIBrains` | campo | `Followers` | public static readonly | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:12` | `AILimitSettings` | campo | `LimitAIvsAIGlobal` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:16` | `AILimitSettings` | campo | `AILimitUpdateFrequency` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:24` | `AILimitSettings` | campo | `AILimitRanges` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:33` | `AILimitSettings` | campo | `LimitAIvsAIVision` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:36` | `AILimitSettings` | campo | `MaxVisionRanges` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:45` | `AILimitSettings` | campo | `LimitAIvsAIHearing` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:48` | `AILimitSettings` | campo | `MaxHearingRanges` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:9` | `CoverSettings` | campo | `MaxCoverPathLength` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:13` | `CoverSettings` | campo | `ShiftCoverChangeDecisionTime` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:17` | `CoverSettings` | campo | `ShiftCoverTimeSinceSeen` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:21` | `CoverSettings` | campo | `ShiftCoverTimeSinceEnemyCreated` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:25` | `CoverSettings` | campo | `ShiftCoverNoEnemyResetTime` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:29` | `CoverSettings` | campo | `ShiftCoverNewCoverTime` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:33` | `CoverSettings` | campo | `ShiftCoverResetTime` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:37` | `CoverSettings` | campo | `CoverMinHeight` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:41` | `CoverSettings` | campo | `CoverMinEnemyDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:44` | `CoverSettings` | campo | `DebugCoverFinder` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:9` | `DebugOverlaySettings` | campo | `Overlay_Info` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:10` | `DebugOverlaySettings` | campo | `Overlay_Info_Expanded` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:11` | `DebugOverlaySettings` | campo | `Overlay_Search` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:12` | `DebugOverlaySettings` | campo | `Overlay_EnemyLists` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:13` | `DebugOverlaySettings` | campo | `Overlay_EnemyInfo` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:14` | `DebugOverlaySettings` | campo | `Overlay_EnemyInfo_Expanded` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:15` | `DebugOverlaySettings` | campo | `Overlay_Decisions` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:16` | `DebugOverlaySettings` | campo | `OverLay_AimInfo` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:17` | `DebugOverlaySettings` | campo | `OverLay_AlwaysShowClosestHumanInfo` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:18` | `DebugOverlaySettings` | campo | `OverLay_AlwaysShowMainPlayerInfo` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:24` | `DebugGizmoSettings` | campo | `DrawDebugGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:27` | `DebugGizmoSettings` | campo | `DrawTransformGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:30` | `DebugGizmoSettings` | campo | `DrawNavMeshSamplingGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:33` | `DebugGizmoSettings` | campo | `DrawLineOfSightGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:36` | `DebugGizmoSettings` | campo | `DrawLightGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:39` | `DebugGizmoSettings` | campo | `DrawDoorLinks` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:42` | `DebugGizmoSettings` | campo | `DebugDrawRecoilGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:45` | `DebugGizmoSettings` | campo | `DebugDrawAimGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:48` | `DebugGizmoSettings` | campo | `DebugDrawBlindCorner` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:52` | `DebugGizmoSettings` | campo | `DebugDrawProjectionPoints` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:55` | `DebugGizmoSettings` | campo | `DebugSearchGizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:60` | `DebugGizmoSettings` | campo | `DebugDrawSafePaths` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:65` | `DebugGizmoSettings` | campo | `DebugEnablePathTester` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:69` | `DebugGizmoSettings` | campo | `DebugMovementPlan` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:75` | `DebugLogSettings` | campo | `GlobalDebugMode` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:79` | `DebugLogSettings` | campo | `GlobalProfilingToggle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:82` | `DebugLogSettings` | campo | `ForceBotsToRunAround` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:85` | `DebugLogSettings` | campo | `ForceBotsToTryCrawl` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:88` | `DebugLogSettings` | campo | `TestGrenadeThrow` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:91` | `DebugLogSettings` | campo | `DrawDebugLabels` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:94` | `DebugLogSettings` | campo | `DebugExternal` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:97` | `DebugLogSettings` | campo | `DebugRecoilCalculations` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:100` | `DebugLogSettings` | campo | `DebugAimCalculations` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:103` | `DebugLogSettings` | campo | `DebugHearing` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:106` | `DebugLogSettings` | campo | `DebugExtract` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:111` | `DebugLogSettings` | campo | `CollectBotLayerBrainInfo` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:116` | `DebugSettings` | construtor | `DebugSettings` |  | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:121` | `DebugSettings` | propriedade | `Instance` | public static | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:123` | `DebugSettings` | campo | `Logs` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:124` | `DebugSettings` | campo | `Gizmos` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:125` | `DebugSettings` | campo | `Overlay` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:127` | `DebugSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:15` | `DoorSettings` | campo | `NoDoorAnimations` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:21` | `DoorSettings` | campo | `InvertDoors` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:25` | `DoorSettings` | campo | `DisableAllDoors` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/ExtractSettings.cs:9` | `ExtractSettings` | campo | `SAIN_EXTRACT_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:8` | `FlashlightSettings` | campo | `DazzleEffectiveness` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:11` | `FlashlightSettings` | campo | `MaxDazzleRange` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:13` | `FlashlightSettings` | campo | `AllowLightOnForDarkBuildings` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:15` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyPMC` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:17` | `FlashlightSettings` | campo | `TurnLightOffNoEnemySCAV` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:19` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyGOONS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:21` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyBOSS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:23` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyFOLLOWER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:25` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyRAIDERROGUE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:28` | `FlashlightSettings` | campo | `DebugFlash` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:30` | `FlashlightSettings` | campo | `SillyMode` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:9` | `GeneralSettings` | campo | `BotsUseGrenades` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:13` | `GeneralSettings` | campo | `BotVsBotGrenade` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:19` | `GeneralSettings` | campo | `BOT_INERTIA_TOGGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:25` | `GeneralSettings` | campo | `VanillaBots` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:27` | `GeneralSettings` | campo | `Performance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:29` | `GeneralSettings` | campo | `AILimit` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:31` | `GeneralSettings` | campo | `Cover` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:33` | `GeneralSettings` | campo | `Doors` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:35` | `GeneralSettings` | campo | `Extract` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:37` | `GeneralSettings` | campo | `Flashlight` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:41` | `GeneralSettings` | campo | `LootingBots` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:43` | `GeneralSettings` | campo | `Jokes` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:45` | `GeneralSettings` | campo | `Debug` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:48` | `GeneralSettings` | campo | `Layers` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:50` | `GeneralSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:11` | `JokeSettings` | campo | `RandomCheaters` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:16` | `JokeSettings` | campo | `RandomCheaterChance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:22` | `JokeSettings` | campo | `EnableKhorovodPMCs` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:10` | `LayerSettings` | campo | `SAINCombatSquadLayerPriority` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:15` | `LayerSettings` | campo | `SAINExtractLayerPriority` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:20` | `LayerSettings` | campo | `SAINCombatSoloLayerPriority` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:8` | `LootingBotsSettings` | campo | `ExtractFromLoot` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:12` | `LootingBotsSettings` | campo | `MinLootValPMC` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:16` | `LootingBotsSettings` | campo | `MinLootValSCAV` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:20` | `LootingBotsSettings` | campo | `MinLootValOther` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:25` | `LootingBotsSettings` | campo | `MinLootValException` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/PerformanceSettings.cs:12` | `PerformanceSettings` | campo | `PerformanceMode` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:11` | `VanillaBotSettings` | campo | `VanillaScavs` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:15` | `VanillaBotSettings` | campo | `VanillaBosses` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:19` | `VanillaBotSettings` | campo | `VanillaFollowers` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:25` | `VanillaBotSettings` | campo | `VanillaGoons` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:29` | `VanillaBotSettings` | campo | `VanillaBloodHounds` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:33` | `VanillaBotSettings` | campo | `VanillaRogues` | public | |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:37` | `VanillaBotSettings` | campo | `VanillaCultists` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:11` | `LightNVGSettings` | campo | `LightOnRatio` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:19` | `LightNVGSettings` | campo | `LightOffRatio` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:25` | `LightNVGSettings` | campo | `NightVisionOnRatio` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:33` | `LightNVGSettings` | campo | `NightVisionOffRatio` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:10` | `LookSettings` | campo | `VisionSpeed` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:14` | `LookSettings` | campo | `VisionDistance` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:18` | `LookSettings` | campo | `Time` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:22` | `LookSettings` | campo | `Light` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:26` | `LookSettings` | campo | `NotLooking` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:28` | `LookSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:14` | `NotLookingSettings` | campo | `NotLookingToggle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:25` | `NotLookingSettings` | campo | `NotLookingTimeLimit` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:33` | `NotLookingSettings` | campo | `NotLookingAngle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:43` | `NotLookingSettings` | campo | `NotLookingVisionSpeedModifier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:55` | `NotLookingSettings` | campo | `NotLookingAccuracyAmount` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:15` | `TimeSettings` | campo | `NightTimeVisionModifier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:25` | `TimeSettings` | campo | `NightTimeVisionModifierSnow` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:33` | `TimeSettings` | campo | `TIME_GAIN_SIGHT_SCALE_MAX` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:40` | `TimeSettings` | campo | `VISION_WEATHER_MIN_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:47` | `TimeSettings` | campo | `VISION_WEATHER_MIN_DIST_METERS` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:56` | `TimeSettings` | campo | `VISION_WEATHER_FOG_MAXCOEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:63` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_SRINKLE_THRESH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:70` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_SRINKLE_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:77` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_LIGHT_THRESH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:84` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_LIGHT_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:91` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_NORMAL_THRESH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:98` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_NORMAL_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:105` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_HEAVY_THRESH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:112` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_HEAVY_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:119` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_DOWNPOUR_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:126` | `TimeSettings` | campo | `VISION_WEATHER_NOCLOUDS_THRESH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:135` | `TimeSettings` | campo | `VISION_WEATHER_CLOUDY_THRESH` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:142` | `TimeSettings` | campo | `VISION_WEATHER_CLOUDY_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:149` | `TimeSettings` | campo | `VISION_WEATHER_OVERCAST_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:154` | `TimeSettings` | campo | `HourDawnStart` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:159` | `TimeSettings` | campo | `HourDawnEnd` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:164` | `TimeSettings` | campo | `HourDuskStart` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:169` | `TimeSettings` | campo | `HourDuskEnd` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs:14` | `VisionDistanceSettings` | campo | `MovementDistanceModifier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:7` | `ElevationVisionSettings` | campo | `Enabled` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:15` | `ElevationVisionSettings` | campo | `HighElevationMaxAngle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:23` | `ElevationVisionSettings` | campo | `HighElevationVisionModifier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:31` | `ElevationVisionSettings` | campo | `LowElevationMaxAngle` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:39` | `ElevationVisionSettings` | campo | `LowElevationVisionModifier` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:8` | `VisionSpeedSettings` | campo | `Elevation` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:10` | `VisionSpeedSettings` | campo | `Movement` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:12` | `VisionSpeedSettings` | campo | `PartsVisibility` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:14` | `VisionSpeedSettings` | campo | `Peripheral` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:16` | `VisionSpeedSettings` | campo | `Pose` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:18` | `VisionSpeedSettings` | campo | `ThirdParty` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:20` | `VisionSpeedSettings` | método | `Init` | public override | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:34` | `PeripheralVisionSettings` | campo | `Description` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:38` | `PeripheralVisionSettings` | campo | `Enabled` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:42` | `PeripheralVisionSettings` | campo | `PERIPHERAL_VISION_START_ANGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:46` | `PeripheralVisionSettings` | campo | `PERIPHERAL_VISION_MAX_REDUCTION_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:51` | `ThirdPartySettings` | campo | `Description` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:55` | `ThirdPartySettings` | campo | `Enabled` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:59` | `ThirdPartySettings` | campo | `THIRDPARTY_VISION_START_ANGLE` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:63` | `ThirdPartySettings` | campo | `THIRDPARTY_VISION_MAX_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:68` | `PartsVisibilitySettings` | campo | `Description` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:72` | `PartsVisibilitySettings` | campo | `Enabled` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:76` | `PartsVisibilitySettings` | campo | `PARTS_VISIBLE_MAX_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:80` | `PartsVisibilitySettings` | campo | `PARTS_VISIBLE_MIN_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:85` | `MovementVisibilitySettings` | campo | `Description` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:88` | `MovementVisibilitySettings` | campo | `Enabled` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:97` | `MovementVisibilitySettings` | campo | `MOVEMENT_VISION_MULTIPLIER` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:102` | `PoseVisibilitySettings` | campo | `Description` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:104` | `PoseVisibilitySettings` | campo | `Enabled` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:108` | `PoseVisibilitySettings` | campo | `PRONE_VISION_SPEED_COEF` | public | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:112` | `PoseVisibilitySettings` | campo | `DUCK_VISION_SPEED_COEF` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:9` | `PersonalityDefaultsClass` | método | `InitDefaults` | public static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:52` | `PersonalityDefaultsClass` | método | `initGigaChad` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:117` | `PersonalityDefaultsClass` | método | `initWreckless` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:186` | `PersonalityDefaultsClass` | método | `initSnappingTurtle` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:252` | `PersonalityDefaultsClass` | método | `initChad` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:319` | `PersonalityDefaultsClass` | método | `initRat` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:393` | `PersonalityDefaultsClass` | método | `initTimmy` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:470` | `PersonalityDefaultsClass` | método | `initCoward` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:526` | `PersonalityDefaultsClass` | método | `initNormal` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:580` | `PersonalityDefaultsClass` | método | `addPMCs` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:586` | `PersonalityDefaultsClass` | método | `addAllTypes` | private static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:8` | `PersonalityManagerClass` | campo | `PersonalityDictionary` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:10` | `PersonalityManagerClass` | construtor | `PersonalityManagerClass` |  | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:17` | `PersonalityManagerClass` | método | `Init` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:25` | `PersonalityManagerClass` | método | `UpdateDefaults` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:34` | `PersonalityManagerClass` | método | `Update` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:42` | `PersonalityManagerClass` | método | `import` | private | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:58` | `PersonalityManagerClass` | método | `ResetAllToDefaults` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:71` | `PersonalityManagerClass` | método | `ResetToDefault` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:11` | `PersonalitySettingsClass` | construtor | `PersonalitySettingsClass` |  | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:14` | `PersonalitySettingsClass` | propriedade | `PersonalityDescriptions` | public static | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:36` | `PersonalitySettingsClass` | construtor | `PersonalitySettingsClass` |  | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:42` | `PersonalitySettingsClass` | campo | `Name` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:43` | `PersonalitySettingsClass` | campo | `Description` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:45` | `PersonalitySettingsClass` | campo | `Assignment` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:46` | `PersonalitySettingsClass` | campo | `Behavior` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:47` | `PersonalitySettingsClass` | campo | `Difficulty` | public | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:49` | `PersonalitySettingsClass` | método | `Init` | public override | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:57` | `PersonalitySettingsClass` | método | `InitList` | public override | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:13` | `PersonalityAssignmentSettings` | campo | `PowerLevelDescription` | private const | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:25` | `PersonalityAssignmentSettings` | campo | `Enabled` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:31` | `PersonalityAssignmentSettings` | campo | `CanBeRandomlyAssigned` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:35` | `PersonalityAssignmentSettings` | campo | `RandomlyAssignedChance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:39` | `PersonalityAssignmentSettings` | campo | `MinLevel` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:43` | `PersonalityAssignmentSettings` | campo | `MaxLevel` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:48` | `PersonalityAssignmentSettings` | campo | `PowerLevelScaleStart` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:53` | `PersonalityAssignmentSettings` | campo | `PowerLevelScaleEnd` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:56` | `PersonalityAssignmentSettings` | campo | `InverseScale` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:60` | `PersonalityAssignmentSettings` | campo | `PowerLevelMin` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:64` | `PersonalityAssignmentSettings` | campo | `PowerLevelMax` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:73` | `PersonalityAssignmentSettings` | campo | `MaxChanceIfMeetRequirements` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:78` | `PersonalityAssignmentSettings` | campo | `AllowedTypes` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:5` | `PersonalityBehaviorSettings` | campo | `General` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:6` | `PersonalityBehaviorSettings` | campo | `Search` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:7` | `PersonalityBehaviorSettings` | campo | `Rush` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:8` | `PersonalityBehaviorSettings` | campo | `Cover` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:9` | `PersonalityBehaviorSettings` | campo | `Talk` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:11` | `PersonalityBehaviorSettings` | método | `InitList` | public override | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:10` | `PersonalityCoverSettings` | construtor | `PersonalityCoverSettings` |  | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:12` | `PersonalityCoverSettings` | construtor | `PersonalityCoverSettings` |  | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:15` | `PersonalityCoverSettings` | campo | `CanShiftCoverPosition` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:18` | `PersonalityCoverSettings` | campo | `ShiftCoverTimeMultiplier` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:22` | `PersonalityCoverSettings` | campo | `MoveToCoverNoEnemySpeed` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:26` | `PersonalityCoverSettings` | campo | `MoveToCoverNoEnemyPose` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:30` | `PersonalityCoverSettings` | campo | `MoveToCoverHasEnemySpeed` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:34` | `PersonalityCoverSettings` | campo | `MoveToCoverHasEnemyPose` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:11` | `PersonalityGeneralSettings` | campo | `AggressionMultiplier` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:15` | `PersonalityGeneralSettings` | campo | `KickOpenAllDoors` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:19` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_PATH_DIST_START` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:23` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_TIMESINCESEEN_START` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:27` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_PATH_DIST_END` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:31` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_TIMESINCESEEN_END` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:39` | `PersonalityGeneralSettings` | campo | `HoldGroundBaseTime` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:43` | `PersonalityGeneralSettings` | campo | `HoldGroundMinRandom` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:47` | `PersonalityGeneralSettings` | campo | `HoldGroundMaxRandom` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:57` | `PersonalityGeneralSettings` | campo | `SuppressionResistance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:61` | `PersonalityGeneralSettings` | campo | `TARGET_SUPPRESS_TOGGLE` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:69` | `PersonalityGeneralSettings` | campo | `TARGET_SUPPRESS_DIST` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:77` | `PersonalityGeneralSettings` | campo | `TARGET_SUPPRESS_DIST_MAX` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:85` | `PersonalityGeneralSettings` | campo | `MAX_TARGET_SUPPRESS_ANGLE` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:89` | `PersonalityGeneralSettings` | campo | `TimeSinceSeenToSuppress` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:93` | `PersonalityGeneralSettings` | campo | `TimeSinceShotAtToSuppress` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:97` | `PersonalityGeneralSettings` | campo | `TimeSinceShotToSuppress` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:102` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_ALWAYS_SPRINT_COVER` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:107` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_ALWAYS_SPRINT_SEARCH` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:113` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_DISTANCE` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:121` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_DISTANCE_END` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:9` | `PersonalityRushSettings` | campo | `CanRushEnemyReloadHeal` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:13` | `PersonalityRushSettings` | campo | `CanJumpCorners` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:18` | `PersonalityRushSettings` | campo | `JumpCornerChance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:22` | `PersonalityRushSettings` | campo | `CanBunnyHop` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:27` | `PersonalityRushSettings` | campo | `BunnyHopChance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:9` | `PersonalitySearchSettings` | campo | `WillSearchForEnemy` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:12` | `PersonalitySearchSettings` | campo | `WillSearchFromAudio` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:16` | `PersonalitySearchSettings` | campo | `HeardFromPeaceBehavior` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:19` | `PersonalitySearchSettings` | campo | `WillChaseDistantGunshots` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:24` | `PersonalitySearchSettings` | campo | `AudioStraightDistanceToIgnore` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:29` | `PersonalitySearchSettings` | campo | `SearchBaseTime` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:34` | `PersonalitySearchSettings` | campo | `SearchWaitMultiplier` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:37` | `PersonalitySearchSettings` | campo | `SprintWhileSearchChance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:40` | `PersonalitySearchSettings` | campo | `Sneaky` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:44` | `PersonalitySearchSettings` | campo | `SneakySpeed` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:48` | `PersonalitySearchSettings` | campo | `SneakyPose` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:51` | `PersonalitySearchSettings` | campo | `SlowAtCorners` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:10` | `PersonalityTalkSettings` | campo | `CanTaunt` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:14` | `PersonalityTalkSettings` | campo | `FrequentTaunt` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:18` | `PersonalityTalkSettings` | campo | `ConstantTaunt` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:21` | `PersonalityTalkSettings` | campo | `CanRespondToEnemyVoice` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:25` | `PersonalityTalkSettings` | campo | `TauntFrequency` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:29` | `PersonalityTalkSettings` | campo | `TauntChance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:33` | `PersonalityTalkSettings` | campo | `TauntMaxDistance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:36` | `PersonalityTalkSettings` | campo | `CanFakeDeathRare` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:39` | `PersonalityTalkSettings` | campo | `FakeDeathChance` | public | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:42` | `PersonalityTalkSettings` | campo | `CanBegForLife` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:33` | `ConfigurationManagerAttributes` | campo | `ShowRangeAsPercent` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:39` | `ConfigurationManagerAttributes` | campo | `CustomDrawer` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:45` | `ConfigurationManagerAttributes` | campo | `CustomHotkeyDrawer` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:85` | `ConfigurationManagerAttributes` | método | `CustomHotkeyDrawerFunc` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:90` | `ConfigurationManagerAttributes` | campo | `Browsable` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:95` | `ConfigurationManagerAttributes` | campo | `Category` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:100` | `ConfigurationManagerAttributes` | campo | `DefaultValue` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:105` | `ConfigurationManagerAttributes` | campo | `HideDefaultButton` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:111` | `ConfigurationManagerAttributes` | campo | `HideSettingName` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:117` | `ConfigurationManagerAttributes` | campo | `Description` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:122` | `ConfigurationManagerAttributes` | campo | `DispName` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:128` | `ConfigurationManagerAttributes` | campo | `Order` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:133` | `ConfigurationManagerAttributes` | campo | `ReadOnly` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:138` | `ConfigurationManagerAttributes` | campo | `IsAdvanced` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:143` | `ConfigurationManagerAttributes` | campo | `ObjToStr` | public | |
| `SAIN/Properties/ConfigurationManagerAttributes.cs:148` | `ConfigurationManagerAttributes` | campo | `StrToObj` | public | |
| `SAIN/Types/PlayerSmoothing.cs:8` | `PredictivePositionSmoother` | campo | `_smoothedPosition` | private | |
| `SAIN/Types/PlayerSmoothing.cs:9` | `PredictivePositionSmoother` | campo | `_targetVelocity` | private | |
| `SAIN/Types/PlayerSmoothing.cs:10` | `PredictivePositionSmoother` | campo | `_currentVelocity` | private | |
| `SAIN/Types/PlayerSmoothing.cs:11` | `PredictivePositionSmoother` | campo | `_velocitySmoothing` | private | |
| `SAIN/Types/PlayerSmoothing.cs:12` | `PredictivePositionSmoother` | campo | `_initialized` | private | |
| `SAIN/Types/PlayerSmoothing.cs:15` | `PredictivePositionSmoother` | propriedade | `SmoothTime` | public | |
| `SAIN/Types/PlayerSmoothing.cs:17` | `PredictivePositionSmoother` | propriedade | `PredictionStrength` | public | |
| `SAIN/Types/PlayerSmoothing.cs:18` | `PredictivePositionSmoother` | propriedade | `VelocitySmoothTime` | public | |
| `SAIN/Types/PlayerSmoothing.cs:19` | `PredictivePositionSmoother` | propriedade | `MaxPredictionDistance` | public | |
| `SAIN/Types/PlayerSmoothing.cs:41` | `PredictivePositionSmoother` | método | `Initialize` | public | |
| `SAIN/Types/PlayerSmoothing.cs:57` | `PredictivePositionSmoother` | método | `Update` | public | |
| `SAIN/Types/PlayerSmoothing.cs:121` | `PredictivePositionSmoother` | método | `Snap` | public | |
| `SAIN/Types/PlayerSmoothing.cs:132` | `SmoothingDebugger` | campo | `player` | public | |
| `SAIN/Types/PlayerSmoothing.cs:134` | `SmoothingDebugger` | campo | `_sphere1` | private | |
| `SAIN/Types/PlayerSmoothing.cs:135` | `SmoothingDebugger` | campo | `_line1` | private | |
| `SAIN/Types/PlayerSmoothing.cs:137` | `SmoothingDebugger` | campo | `_sphere2` | private | |
| `SAIN/Types/PlayerSmoothing.cs:138` | `SmoothingDebugger` | campo | `_line2` | private | |
| `SAIN/Types/PlayerSmoothing.cs:140` | `SmoothingDebugger` | campo | `_naiveSmoothedPosition` | private | |
| `SAIN/Types/PlayerSmoothing.cs:141` | `SmoothingDebugger` | campo | `_naiveSmoothedVelocity` | private | |
| `SAIN/Types/PlayerSmoothing.cs:143` | `SmoothingDebugger` | campo | `_positionSmoother` | private readonly | |
| `SAIN/Types/PlayerSmoothing.cs:145` | `SmoothingDebugger` | método | `Awake` | private | |
| `SAIN/Types/PlayerSmoothing.cs:156` | `SmoothingDebugger` | método | `FixedUpdate` | private | |
| `SAIN/Types/PlayerSmoothing.cs:174` | `SmoothingDebugger` | método | `UpdatePositions` | private | |
| `SAIN/Types/PlayerSmoothing.cs:181` | `SmoothingDebugger` | método | `CreateLine` | private | |
| `SAIN/Types/PlayerSmoothing.cs:199` | `SmoothingDebugger` | método | `CreateSphere` | private | |
| `SAIN/Types/RotationTypes.cs:8` | `TurnSettings` | campo | `SmoothingValue` | public | |
| `SAIN/Types/RotationTypes.cs:11` | `TurnSettings` | campo | `MaxTurnSpeed` | public | |
| `SAIN/Types/RotationTypes.cs:15` | `TurnSettings` | campo | `SmoothingMode` | public | |
| `SAIN/Types/predictivesmooth.cs:7` | `BotTurnData` | campo | `CurrentLookDirection` | public | |
| `SAIN/Types/predictivesmooth.cs:8` | `BotTurnData` | campo | `NewTargetLookDirection` | public | |
| `SAIN/Types/predictivesmooth.cs:9` | `BotTurnData` | campo | `LastTargetLookDirection` | public | |
| `SAIN/Types/predictivesmooth.cs:10` | `BotTurnData` | campo | `TargetVelocity` | public | |
| `SAIN/Types/predictivesmooth.cs:11` | `BotTurnData` | campo | `TargetVelocityMagnitude` | public | |
| `SAIN/Types/predictivesmooth.cs:13` | `BotTurnData` | campo | `RandomSwayOffset` | public | |
| `SAIN/Types/predictivesmooth.cs:15` | `BotTurnData` | campo | `Config` | public | |
| `SAIN/Types/predictivesmooth.cs:25` | `SmoothTurnConfig` | campo | `SmoothingFactor` | public | |
| `SAIN/Types/predictivesmooth.cs:26` | `SmoothTurnConfig` | campo | `MaxAngularVelocity` | public | |
| `SAIN/Types/predictivesmooth.cs:27` | `SmoothTurnConfig` | campo | `ConvergenceBoost` | public | |
| `SAIN/Types/predictivesmooth.cs:28` | `SmoothTurnConfig` | campo | `MinPitch` | public | |
| `SAIN/Types/predictivesmooth.cs:36` | `PredictiveLookSmoothing` | método | `UpdateSmoothedDirection` | public static | |
| `SAIN/Types/predictivesmooth.cs:63` | `PredictiveLookSmoothing` | método | `UpdateTargetVelocity` | private static | |
| `SAIN/Types/predictivesmooth.cs:95` | `PredictiveLookSmoothing` | método | `CalculateAdaptiveSmoothingFactor` | private static | |
| `SAIN/Types/predictivesmooth.cs:107` | `PredictiveLookSmoothing` | campo | `CONVERGENCE_THRESHOLD` | const | |
| `SAIN/Types/predictivesmooth.cs:126` | `PredictiveLookSmoothing` | método | `SmoothTowardsTarget` | private static | |
| `SAIN/Types/Jobs/JobInterfaces.cs:11` | `IBotRaycastJobSingleOwner` | propriedade | `Owner` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:16` | `IBotRaycastJobSingleTarget` | propriedade | `Target` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:23` | `IRaycastJob` | método | `Schedule` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:25` | `IRaycastJob` | método | `Complete` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:27` | `IRaycastJob` | propriedade | `IsScheduled` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:28` | `IRaycastJob` | propriedade | `IsCompleted` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:29` | `IRaycastJob` | propriedade | `IsCreated` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:30` | `IRaycastJob` | propriedade | `Handle` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:31` | `IRaycastJob` | propriedade | `Hits` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:32` | `IRaycastJob` | propriedade | `Commands` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:33` | `IRaycastJob` | propriedade | `TotalRaycasts` | public | |
| `SAIN/Types/Jobs/JobInterfaces.cs:34` | `IRaycastJob` | propriedade | `Mask` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:12` | `RaycastJob` | construtor | `RaycastJob` |  | |
| `SAIN/Types/Jobs/RaycastJob.cs:22` | `RaycastJob` | construtor | `RaycastJob` |  | |
| `SAIN/Types/Jobs/RaycastJob.cs:33` | `RaycastJob` | construtor | `RaycastJob` |  | |
| `SAIN/Types/Jobs/RaycastJob.cs:43` | `RaycastJob` | construtor | `RaycastJob` |  | |
| `SAIN/Types/Jobs/RaycastJob.cs:53` | `RaycastJob` | método | `Schedule` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:60` | `RaycastJob` | método | `Complete` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:76` | `RaycastJob` | propriedade | `Owner` | public readonly | |
| `SAIN/Types/Jobs/RaycastJob.cs:77` | `RaycastJob` | propriedade | `Target` | public readonly | |
| `SAIN/Types/Jobs/RaycastJob.cs:83` | `RaycastJob` | propriedade | `TotalRaycasts` | public readonly | |
| `SAIN/Types/Jobs/RaycastJob.cs:89` | `RaycastJob` | propriedade | `Mask` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:90` | `RaycastJob` | propriedade | `Hits` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:91` | `RaycastJob` | propriedade | `Commands` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:92` | `RaycastJob` | propriedade | `Handle` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:94` | `RaycastJob` | método | `Dispose` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:112` | `RaycastJob` | campo | `OffsetCount` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:113` | `RaycastJob` | campo | `_IsScheduled` | private | |
| `SAIN/Types/Jobs/RaycastJob.cs:114` | `RaycastJob` | campo | `Points` | internal | |
| `SAIN/Types/Jobs/RaycastJob.cs:116` | `RaycastJob` | método | `CreateCommands` | private static | |
| `SAIN/Types/Jobs/RaycastJob.cs:132` | `RaycastJob` | método | `CreateCommands` | private static | |
| `SAIN/Types/Jobs/RaycastJob.cs:143` | `RaycastJob` | método | `CreateCommands` | private static | |
| `SAIN/Types/Jobs/RaycastJob.cs:160` | `RaycastJob` | método | `CreateCommands` | private static | |
| `SAIN/Types/Jobs/RaycastJob.cs:180` | `PathVisionJob` | construtor | `PathVisionJob` |  | |
| `SAIN/Types/Jobs/RaycastJob.cs:192` | `PathVisionJob` | construtor | `PathVisionJob` |  | |
| `SAIN/Types/Jobs/RaycastJob.cs:205` | `PathVisionJob` | propriedade | `Enemy` | public readonly | |
| `SAIN/Types/Jobs/RaycastJob.cs:207` | `PathVisionJob` | propriedade | `Handle` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:208` | `PathVisionJob` | propriedade | `Hits` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:209` | `PathVisionJob` | propriedade | `Commands` | public | |
| `SAIN/Types/Jobs/RaycastJob.cs:211` | `PathVisionJob` | método | `Dispose` | public | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:14` | `ISainJob` | método | `Start` | public | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:16` | `ISainJob` | método | `Stop` | public | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:22` | `SainJobTemplate` | campo | `Name` | protected readonly | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:23` | `SainJobTemplate` | campo | `Looping` | protected readonly | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:24` | `SainJobTemplate` | campo | `LoopInterval` | protected readonly | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:25` | `SainJobTemplate` | campo | `Owner` | protected readonly | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:32` | `SainJobTemplate` | campo | `Coroutine` | protected | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:34` | `SainJobTemplate` | método | `Loop` | protected virtual | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:55` | `SainJobTemplate` | método | `PrimaryFunction` | protected virtual | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:60` | `SainJobTemplate` | método | `LoopCondition` | protected virtual | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:65` | `SainJobTemplate` | método | `CanProceed` | protected virtual | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:70` | `SainJobTemplate` | método | `Start` | public virtual | |
| `SAIN/Types/Jobs/SainJobTemplate.cs:87` | `SainJobTemplate` | método | `Stop` | public virtual | |
| `SAIN/Types/Jobs/VectorJobTypes.cs:8` | `RandomDir` | construtor | `RandomDir` |  | |
| `SAIN/Types/Jobs/VectorJobTypes.cs:15` | `RandomDir` | construtor | `RandomDir` |  | |
| `SAIN/Types/Jobs/VectorJobTypes.cs:22` | `RandomDir` | construtor | `RandomDir` |  | |
| `SAIN/Types/Jobs/VectorJobTypes.cs:29` | `RandomDir` | campo | `Direction` | public readonly | |
| `SAIN/Types/Jobs/VectorJobTypes.cs:30` | `RandomDir` | campo | `DirectionNormal` | public readonly | |
| `SAIN/Types/Jobs/VectorJobTypes.cs:31` | `RandomDir` | campo | `Magnitude` | public readonly | |
| `SAINServerMod/SAINServermodMetadata.cs:9` | `SAINServermodMetadata` | propriedade | `ModGuid` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:10` | `SAINServermodMetadata` | propriedade | `Name` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:11` | `SAINServermodMetadata` | propriedade | `Author` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:12` | `SAINServermodMetadata` | propriedade | `Contributors` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:13` | `SAINServermodMetadata` | propriedade | `Version` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:14` | `SAINServermodMetadata` | propriedade | `SptVersion` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:15` | `SAINServermodMetadata` | propriedade | `Incompatibilities` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:16` | `SAINServermodMetadata` | propriedade | `ModDependencies` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:17` | `SAINServermodMetadata` | propriedade | `Url` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:18` | `SAINServermodMetadata` | propriedade | `IsBundleMod` | public override | |
| `SAINServerMod/SAINServermodMetadata.cs:19` | `SAINServermodMetadata` | propriedade | `License` | public override | |
| `SAINServerMod/Models/Preset/Personalities/NicknamesModel.cs:5` | `NicknamesModel` | propriedade | `NicknamePersonalities` | public | |
| `SAINServerMod/OnLoad/PreSptLoad.cs:10` | `PreSptLoad` | método | `OnLoad` | public async | |
| `SAINServerMod/Services/ConfigService.cs:12` | `ConfigService` | propriedade | `ModPath` | public | |
| `SAINServerMod/Services/ConfigService.cs:13` | `ConfigService` | propriedade | `NicknamesModel` | public | |
| `SAINServerMod/Services/ConfigService.cs:15` | `ConfigService` | método | `LoadAsync` | public async | |
