# Inventário — SAIN 4.4.3 — S13

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **59** · Linhas: **4155**
- Tipos: **126**
- Ocorrências de patch (atributos + alvos): **79**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Player/AIDataBase.cs` | 22 | AIDataBas| S13 | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs` | 97 | OtherPlayersDat| S13 | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs` | 64 | PersonActiveClas| S13 | S13 §doc |
| `SAIN/Classes/Player/PlayerComponentBase.cs` | 34 | PlayerComponentBas| S13 | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs` | 164 | OtherPlayerData, OtherPlayerLoSData, BodyColliderLoSDat| S13 | S13 §doc |
| `SAIN/Classes/Player/SAINAIData.cs` | 27 | SAINAIDat| S13 | S13 §doc |
| `SAIN/Extensions/BotExtensions.cs` | 35 | BotExtension| S13 | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs` | 169 | PlayerDataExtension| S13 | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs` | 83 | ComponentHelper| S13 | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs` | 393 | DebugLabel, DebugGizmo, DebugGizmo| S13 | S13 §doc |
| `SAIN/Helpers/EnumValues.cs` | 115 | EnumValues, WildSpaw| S13 | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs` | 185 | ToggleEventBase, ToggleEventTimeTrackBase, ToggleEventForObjectTimeTracked<T>, ToggleEventForObject<T>, ToggleEvent, ToggleEventTimeTracked, ToggleEvent<A>, ToggleEvent<A, B>, ToggleEvent<A, B, C| S13 | S13 §doc |
| `SAIN/Helpers/Extensions.cs` | 140 | Extension| S13 | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs` | 155 | HelpersGClass, TemporaryStatModifiers, CoreOverrides, EFTCoreSettings, EFTBotSetting| S13 | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs` | 210 | JsonEnum, JsonUtility, Loa| S13 | S13 §doc |
| `SAIN/Helpers/ListHelpers.cs` | 46 | ListHelper| S13 | S13 §doc |
| `SAIN/Helpers/MathHelpers.cs` | 32 | MathHelper| S13 | S13 §doc |
| `SAIN/Helpers/Reflection.cs` | 31 | Reflectio| S13 | S13 §doc |
| `SAIN/Helpers/Vector.cs` | 140 | Vecto| S13 | S13 §doc |
| `SAIN/Logger.cs` | 191 | Logge| S13 | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs` | 33 | DirectionCach| S13 | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs` | 44 | DirectionDat| S13 | S13 §doc |
| `SAIN/Models/Enums/EBackpackStatus.cs` | 9 | EBackpackStatu| S13 | S13 §doc |
| `SAIN/Models/Enums/ECoverFinderStatus.cs` | 10 | ECoverFinderStatu| S13 | S13 §doc |
| `SAIN/Models/Enums/EEnemyAction.cs` | 12 | EEnemyActio| S13 | S13 §doc |
| `SAIN/Models/Enums/EEnemySteerDir.cs` | 16 | EEnemySteerDi| S13 | S13 §doc |
| `SAIN/Models/Enums/EHitReaction.cs` | 10 | EHitReactio| S13 | S13 §doc |
| `SAIN/Models/Enums/EPeacefulAction.cs` | 8 | EPeacefulActio| S13 | S13 §doc |
| `SAIN/Models/Enums/ERaycastCheck.cs` | 8 | ERaycastChec| S13 | S13 §doc |
| `SAIN/Models/Enums/ERaycastPart.cs` | 8 | ERaycastPar| S13 | S13 §doc |
| `SAIN/Models/Enums/ESAINLayer.cs` | 12 | ESAINLaye| S13 | S13 §doc |
| `SAIN/Models/Enums/ESearchMove.cs` | 9 | ESearchMov| S13 | S13 §doc |
| `SAIN/Models/Enums/EShootReason.cs` | 10 | EShootReaso| S13 | S13 §doc |
| `SAIN/Models/Enums/ESoundDispersionType.cs` | 11 | ESoundDispersionTyp| S13 | S13 §doc |
| `SAIN/Models/Enums/ESquadPersonality.cs` | 10 | ESquadPersonalit| S13 | S13 §doc |
| `SAIN/Models/Enums/ESquadRole.cs` | 10 | ESquadRol| S13 | S13 §doc |
| `SAIN/Models/Enums/ESteerPriority.cs` | 17 | ESteerPriorit| S13 | S13 §doc |
| `SAIN/Models/Enums/ESuppressionState.cs` | 10 | ESuppressionStat| S13 | S13 §doc |
| `SAIN/Models/Enums/ETimeOfDay.cs` | 9 | ETimeOfDa| S13 | S13 §doc |
| `SAIN/Models/PlayerData/EPlayerNavMeshDistance.cs` | 9 | EPlayerNavMeshDistanc| S13 | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs` | 14 | PlayerDirectionDat| S13 | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs` | 53 | PlayerDistanceDat| S13 | S13 §doc |
| `SAIN/Models/PlayerData/PlayerHeadData.cs` | 9 | PlayerHeadDat| S13 | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs` | 23 | PlayerNavDat| S13 | S13 §doc |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs` | 10 | PlayerVelocityDat| S13 | S13 §doc |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs` | 31 | PlayerWeaponDat| S13 | S13 §doc |
| `SAIN/Models/Preset/Personalities/EPersonality.cs` | 19 | EPersonalit| S13 | S13 §doc |
| `SAIN/Models/Preset/Personalities/NicknamesModel.cs` | 20 | NicknamesMode| S13 | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs` | 176 | PersonalityDictionar| S13 | S13 §doc |
| `SAIN/Models/Structs/DispersionValues.cs` | 9 | DispersionValue| S13 | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs` | 26 | SAINBodyPart, SAINBodyPartRaycas| S13 | S13 §doc |
| `SAIN/Models/Structs/SAINHardCoverData.cs` | 8 | SAINHardCoverDat| S13 | S13 §doc |
| `SAIN/Models/Structs/SAINHearingReport.cs` | 13 | SAINHearingRepor| S13 | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs` | 53 | EnableUsecPmcKhorovodPatch, EnableBearPmcKhorovodPatc| S13 | S13 §doc |
| `SAIN/Patches/FixPatches.cs` | 288 | RunToEnemyUpdatePatch, EnableVaultPatch, FightShallReloadFixPatch, FixItemTakerPatch, FixItemTakerPatch2, RotateClampPatch, BotGroupAddEnemyPatch, BotMemoryAddEnemyPatch, StopSetToNavMeshPatch, StopSetToNavMeshPatch| S13 | S13 §doc |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs` | 26 | RemoveSkillIssueControlle| S13 | S13 §doc |
| `SAIN/Patches/GenericPatches.cs` | 541 | Helpers, SetInHands_Empty, Proceed_Weapon_Patch, SetInHands_Weapon_Stationary_Patch, SetInHands_Knife_Patch, SetInHands_Grenade_Patch, SetInHands_Food_Patch, SetInHands_Meds_Patch1, SetInHands_Meds_Patch2, SetInHands_QuickUse_Patch1, SetInHands_QuickUse_Patch2, BotOwnerActivatePatch, StopRequestExecutePatch, SetEnvironmentPatch, AddPointToSearchPatch, SetPanicPointPatch, HaveSeenEnemyPatch, TurnDamnLightOffPatch, ShallKnowEnemyPatch, ShallKnowEnemyLatePatch, GrenadeThrownActionPatch, GrenadeExplosionActionPatch, BlockVoiceRequestsPatch, BlockGrenadeThrowRequestsPatch, BlockRequestPatc| S13 | S13 §doc |
| `SAIN/Patches/UI/VersionLabelPatch.cs` | 27 | VersionLabelPatc| S13 | S13 §doc |
| `SAIN/SAINEnum.cs` | 211 | ECombatDecision, ESelfActionType, FriendlyFireStatus, EHeardFromPeaceBehavior, EWeaponClass, ECaliber, CoverStatus, LeanSetting, ESquadDecision, SAINSoundType, ELocation, EPathDistance, StyleState, AILimitSettin| S13 | S13 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Player/AIDataBase.cs:5` | class | `AIDataBase` | public abstract |  | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:6` | class | `OtherPlayersData` | public | PlayerComponentBase | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:6` | class | `PersonActiveClass` | public |  | S13 §doc |
| `SAIN/Classes/Player/PlayerComponentBase.cs:9` | class | `PlayerComponentBase` | public abstract | IDisposable | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:10` | class | `OtherPlayerData` | public |  | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:33` | class | `OtherPlayerLoSData` | public |  | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:156` | struct | `BodyColliderLoSData` | public |  | S13 §doc |
| `SAIN/Classes/Player/SAINAIData.cs:7` | class | `SAINAIData` | public | PlayerComponentBase | S13 §doc |
| `SAIN/Extensions/BotExtensions.cs:8` | class | `BotExtensions` | public static |  | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:10` | class | `PlayerDataExtensions` | public static |  | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs:8` | class | `ComponentHelpers` | internal |  | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:13` | class | `DebugLabel` | public sealed |  | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:23` | struct | `DebugGizmo` | public |  | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:30` | class | `DebugGizmos` | public |  | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:9` | class | `EnumValues` | internal static |  | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:11` | class | `WildSpawn` | internal static |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:6` | class | `ToggleEventBase` | public abstract |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:21` | class | `ToggleEventTimeTrackBase` | public abstract | ToggleEventBase | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:53` | class | `ToggleEventForObjectTimeTracked<T>` | public | ToggleEventTimeTrackBase | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:75` | class | `ToggleEventForObject<T>` | public | ToggleEventBase | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:99` | class | `ToggleEvent` | public | ToggleEventBase | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:116` | class | `ToggleEventTimeTracked` | public | ToggleEventTimeTrackBase | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:133` | class | `ToggleEvent<A>` | public | ToggleEventBase | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:153` | class | `ToggleEvent<A, B>` | public | ToggleEventBase | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:170` | class | `ToggleEvent<A, B, C>` | public | ToggleEventBase | S13 §doc |
| `SAIN/Helpers/Extensions.cs:15` | class | `Extensions` | public static |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:10` | class | `HelpersGClass` | internal |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:28` | class | `TemporaryStatModifiers` | public |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:55` | class | `CoreOverrides` | public |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:76` | class | `EFTCoreSettings` | public |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:132` | class | `EFTBotSettings` | public |  | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:12` | enum | `JsonEnum` | public |  | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:18` | class | `JsonUtility` | public static |  | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:72` | class | `Load` | public static |  | S13 §doc |
| `SAIN/Helpers/ListHelpers.cs:6` | class | `ListHelpers` | internal static |  | S13 §doc |
| `SAIN/Helpers/MathHelpers.cs:6` | class | `MathHelpers` | public static |  | S13 §doc |
| `SAIN/Helpers/Reflection.cs:6` | class | `Reflection` | internal |  | S13 §doc |
| `SAIN/Helpers/Vector.cs:8` | class | `Vector` | public static |  | S13 §doc |
| `SAIN/Logger.cs:11` | class | `Logger` | internal static |  | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs:8` | class | `DirectionCache` | public sealed |  | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:9` | class | `DirectionData` | public sealed |  | S13 §doc |
| `SAIN/Models/Enums/EBackpackStatus.cs:3` | enum | `EBackpackStatus` | public |  | S13 §doc |
| `SAIN/Models/Enums/ECoverFinderStatus.cs:3` | enum | `ECoverFinderStatus` | public |  | S13 §doc |
| `SAIN/Models/Enums/EEnemyAction.cs:3` | enum | `EEnemyAction` | public |  | S13 §doc |
| `SAIN/Models/Enums/EEnemySteerDir.cs:3` | enum | `EEnemySteerDir` | public |  | S13 §doc |
| `SAIN/Models/Enums/EHitReaction.cs:3` | enum | `EHitReaction` | public |  | S13 §doc |
| `SAIN/Models/Enums/EPeacefulAction.cs:3` | enum | `EPeacefulAction` | public |  | S13 §doc |
| `SAIN/Models/Enums/ERaycastCheck.cs:3` | enum | `ERaycastCheck` | public |  | S13 §doc |
| `SAIN/Models/Enums/ERaycastPart.cs:3` | enum | `ERaycastPart` | public |  | S13 §doc |
| `SAIN/Models/Enums/ESAINLayer.cs:3` | enum | `ESAINLayer` | public |  | S13 §doc |
| `SAIN/Models/Enums/ESearchMove.cs:3` | enum | `ESearchMove` | public |  | S13 §doc |
| `SAIN/Models/Enums/EShootReason.cs:3` | enum | `EShootReason` | public |  | S13 §doc |
| `SAIN/Models/Enums/ESoundDispersionType.cs:3` | enum | `ESoundDispersionType` | public |  | S13 §doc |
| `SAIN/Models/Enums/ESquadPersonality.cs:3` | enum | `ESquadPersonality` | public |  | S13 §doc |
| `SAIN/Models/Enums/ESquadRole.cs:3` | enum | `ESquadRole` | public |  | S13 §doc |
| `SAIN/Models/Enums/ESteerPriority.cs:3` | enum | `ESteerPriority` | public |  | S13 §doc |
| `SAIN/Models/Enums/ESuppressionState.cs:3` | enum | `ESuppressionState` | public |  | S13 §doc |
| `SAIN/Models/Enums/ETimeOfDay.cs:3` | enum | `ETimeOfDay` | public |  | S13 §doc |
| `SAIN/Models/PlayerData/EPlayerNavMeshDistance.cs:3` | enum | `EPlayerNavMeshDistance` | public |  | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:7` | struct | `PlayerDirectionData` | public |  | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:8` | class | `PlayerDistanceData` | public sealed |  | S13 §doc |
| `SAIN/Models/PlayerData/PlayerHeadData.cs:5` | class | `PlayerHeadData` | public sealed |  | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs:6` | class | `PlayerNavData` | public sealed |  | S13 §doc |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:5` | class | `PlayerVelocityData` | public sealed |  | S13 §doc |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:5` | class | `PlayerWeaponData` | public sealed |  | S13 §doc |
| `SAIN/Models/Preset/Personalities/EPersonality.cs:3` | enum | `EPersonality` | public |  | S13 §doc |
| `SAIN/Models/Preset/Personalities/NicknamesModel.cs:5` | class | `NicknamesModel` | public sealed |  | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:14` | class | `PersonalityDictionary` | public sealed | Dictionary<EPersonality, PersonalitySettingsClass> | S13 §doc |
| `SAIN/Models/Structs/DispersionValues.cs:3` | struct | `DispersionValues` | public |  | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:7` | struct | `SAINBodyPart` | public |  | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:21` | struct | `SAINBodyPartRaycast` | public |  | S13 §doc |
| `SAIN/Models/Structs/SAINHardCoverData.cs:3` | struct | `SAINHardCoverData` | public |  | S13 §doc |
| `SAIN/Models/Structs/SAINHearingReport.cs:6` | struct | `SAINHearingReport` | public |  | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:10` | class | `EnableUsecPmcKhorovodPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:34` | class | `EnableBearPmcKhorovodPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:16` | class | `RunToEnemyUpdatePatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:129` | class | `EnableVaultPatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:148` | class | `FightShallReloadFixPatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:168` | class | `FixItemTakerPatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:183` | class | `FixItemTakerPatch2` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:197` | class | `RotateClampPatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:214` | class | `BotGroupAddEnemyPatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:233` | class | `BotMemoryAddEnemyPatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:252` | class | `StopSetToNavMeshPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/FixPatches.cs:272` | class | `StopSetToNavMeshPatch2` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:14` | class | `RemoveSkillIssueController` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:20` | class | `Helpers` | public static |  | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:31` | class | `SetInHands_Empty` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:48` | class | `Proceed_Weapon_Patch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:63` | class | `SetInHands_Weapon_Stationary_Patch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:77` | class | `SetInHands_Knife_Patch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:92` | class | `SetInHands_Grenade_Patch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:115` | class | `SetInHands_Food_Patch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:144` | class | `SetInHands_Meds_Patch1` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:178` | class | `SetInHands_Meds_Patch2` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:212` | class | `SetInHands_QuickUse_Patch1` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:227` | class | `SetInHands_QuickUse_Patch2` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:246` | class | `BotOwnerActivatePatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:279` | class | `StopRequestExecutePatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:309` | class | `SetEnvironmentPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:323` | class | `AddPointToSearchPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:342` | class | `SetPanicPointPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:356` | class | `HaveSeenEnemyPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:381` | class | `TurnDamnLightOffPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:396` | class | `ShallKnowEnemyPatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:415` | class | `ShallKnowEnemyLatePatch` | internal | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:434` | class | `GrenadeThrownActionPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:456` | class | `GrenadeExplosionActionPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:474` | class | `BlockVoiceRequestsPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:498` | class | `BlockGrenadeThrowRequestsPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:518` | class | `BlockRequestPatch` | public | ModulePatch | S13 §doc |
| `SAIN/Patches/UI/VersionLabelPatch.cs:8` | class | `VersionLabelPatch` | public | ModulePatch | S13 §doc |
| `SAIN/SAINEnum.cs:3` | enum | `ECombatDecision` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:25` | enum | `ESelfActionType` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:34` | enum | `FriendlyFireStatus` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:41` | enum | `EHeardFromPeaceBehavior` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:49` | enum | `EWeaponClass` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:64` | enum | `ECaliber` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:101` | enum | `CoverStatus` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:110` | enum | `LeanSetting` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:117` | enum | `ESquadDecision` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:133` | enum | `SAINSoundType` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:164` | enum | `ELocation` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:183` | enum | `EPathDistance` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:193` | enum | `StyleState` | public |  | S13 §doc |
| `SAIN/SAINEnum.cs:205` | enum | `AILimitSetting` | public |  | S13 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Helpers/ComponentHelpers.cs:53` | `ComponentHelpers` | alvo | `.GetMethod("Dispose")` | S13 §doc |
| `SAIN/Logger.cs:106` | `Logger` | alvo | `.GetMethod()` | S13 §doc |
| `SAIN/Logger.cs:129` | `Logger` | alvo | `.GetMethod()` | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:14` | `EnableUsecPmcKhorovodPatch` | alvo | `AccessTools.Method(typeof(GClass350), nameof(GClass350.EventsPriority))` | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:17` | `EnableUsecPmcKhorovodPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:38` | `EnableBearPmcKhorovodPatch` | alvo | `AccessTools.Method(typeof(GClass348), nameof(GClass348.EventsPriority))` | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:41` | `EnableBearPmcKhorovodPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:20` | `RunToEnemyUpdatePatch` | alvo | `AccessTools.Method(typeof(BotMeleeWeaponData), nameof(BotMeleeWeaponData.RunToEnemyUpdate))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:23` | `RunToEnemyUpdatePatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:133` | `EnableVaultPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.InitVaultingComponent))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:136` | `EnableVaultPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:152` | `FightShallReloadFixPatch` | alvo | `AccessTools.Method(typeof(BotReload), nameof(BotReload.FightShallReload))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:155` | `FightShallReloadFixPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:172` | `FixItemTakerPatch` | alvo | `AccessTools.Method(typeof(BotItemTaker), nameof(BotItemTaker.method_12))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:175` | `FixItemTakerPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:187` | `FixItemTakerPatch2` | alvo | `AccessTools.Method(typeof(BotItemTaker), nameof(BotItemTaker.RefreshClosestItems))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:190` | `FixItemTakerPatch2` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:201` | `RotateClampPatch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.Rotate))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:204` | `RotateClampPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:218` | `BotGroupAddEnemyPatch` | alvo | `AccessTools.Method(typeof(BotsGroup), nameof(BotsGroup.AddEnemy))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:221` | `BotGroupAddEnemyPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:237` | `BotMemoryAddEnemyPatch` | alvo | `AccessTools.Method(typeof(BotMemoryClass), nameof(BotMemoryClass.AddEnemy))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:240` | `BotMemoryAddEnemyPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:256` | `StopSetToNavMeshPatch` | alvo | `AccessTools.Method(typeof(BotMover), nameof(BotMover.method_9))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:259` | `StopSetToNavMeshPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:276` | `StopSetToNavMeshPatch2` | alvo | `AccessTools.Method(typeof(GClass494), nameof(GClass494.method_21))` | S13 §doc |
| `SAIN/Patches/FixPatches.cs:279` | `StopSetToNavMeshPatch2` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:18` | `RemoveSkillIssueController` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.ShouldApplyDamage))` | S13 §doc |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:21` | `RemoveSkillIssueController` | atributo | `[PatchTranspiler]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:35` | `SetInHands_Empty` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetEmptyHands))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:38` | `SetInHands_Empty` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:53` | `Proceed_Weapon_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.Proceed), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:56` | `Proceed_Weapon_Patch` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:67` | `SetInHands_Weapon_Stationary_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetStationaryWeapon))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:70` | `SetInHands_Weapon_Stationary_Patch` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:82` | `SetInHands_Knife_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:85` | `SetInHands_Knife_Patch` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:97` | `SetInHands_Grenade_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:100` | `SetInHands_Grenade_Patch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:126` | `SetInHands_Food_Patch` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:129` | `SetInHands_Food_Patch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:155` | `SetInHands_Meds_Patch1` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:158` | `SetInHands_Meds_Patch1` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:189` | `SetInHands_Meds_Patch2` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHands), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:192` | `SetInHands_Meds_Patch2` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:217` | `SetInHands_QuickUse_Patch1` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHandsForQuickUse), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:220` | `SetInHands_QuickUse_Patch1` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:232` | `SetInHands_QuickUse_Patch2` | alvo | `AccessTools.Method(typeof(Player), nameof(Player.SetInHandsForQuickUse), Params)` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:235` | `SetInHands_QuickUse_Patch2` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:250` | `BotOwnerActivatePatch` | alvo | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_11))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:253` | `BotOwnerActivatePatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:283` | `StopRequestExecutePatch` | alvo | `AccessTools.Method(typeof(GClass84), nameof(GClass84.method_13))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:286` | `StopRequestExecutePatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:313` | `SetEnvironmentPatch` | alvo | `AccessTools.Method(typeof(GClass591), nameof(GClass591.SetEnvironment))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:316` | `SetEnvironmentPatch` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:327` | `AddPointToSearchPatch` | alvo | `AccessTools.Method(typeof(BotsGroup), nameof(BotsGroup.AddPointToSearch))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:330` | `AddPointToSearchPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:346` | `SetPanicPointPatch` | alvo | `AccessTools.Method(typeof(BotMemoryClass), nameof(BotMemoryClass.SetPanicPoint))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:349` | `SetPanicPointPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:360` | `HaveSeenEnemyPatch` | alvo | `AccessTools.PropertyGetter(typeof(EnemyInfo), nameof(EnemyInfo.HaveSeen))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:363` | `HaveSeenEnemyPatch` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:385` | `TurnDamnLightOffPatch` | alvo | `AccessTools.Method(typeof(BotWeaponSelector), nameof(BotWeaponSelector.TryChangeToSlot))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:388` | `TurnDamnLightOffPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:400` | `ShallKnowEnemyPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.ShallKnowEnemy))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:403` | `ShallKnowEnemyPatch` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:419` | `ShallKnowEnemyLatePatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.ShallKnowEnemyLate))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:422` | `ShallKnowEnemyLatePatch` | atributo | `[PatchPostfix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:438` | `GrenadeThrownActionPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.method_5))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:441` | `GrenadeThrownActionPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:460` | `GrenadeExplosionActionPatch` | alvo | `AccessTools.Method(typeof(BotsController), nameof(BotsController.method_3))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:463` | `GrenadeExplosionActionPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:478` | `BlockVoiceRequestsPatch` | alvo | `AccessTools.Method(typeof(BotReceiver), nameof(BotReceiver.method_5))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:481` | `BlockVoiceRequestsPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:502` | `BlockGrenadeThrowRequestsPatch` | alvo | `AccessTools.Method(typeof(BotRequestController), nameof(BotRequestController.TryActivateThrowGrenadeRequestToPlace))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:505` | `BlockGrenadeThrowRequestsPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:522` | `BlockRequestPatch` | alvo | `AccessTools.Method(typeof(AIDataRequestController), nameof(AIDataRequestController.TryAdd))` | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:525` | `BlockRequestPatch` | atributo | `[PatchPrefix]` | S13 §doc |
| `SAIN/Patches/UI/VersionLabelPatch.cs:14` | `VersionLabelPatch` | alvo | `AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.method_6))` | S13 §doc |
| `SAIN/Patches/UI/VersionLabelPatch.cs:17` | `VersionLabelPatch` | atributo | `[PatchPrefix]` | S13 §doc |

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
| `SAIN/Classes/Player/AIDataBase.cs:7` | `AIDataBase` | construtor | `AIDataBase` |  | S13 §doc |
| `SAIN/Classes/Player/AIDataBase.cs:12` | `AIDataBase` | campo | `AIData` | protected readonly | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:8` | `OtherPlayersData` | propriedade | `DataDictionary` | public | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:9` | `OtherPlayersData` | propriedade | `DataHashSet` | public | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:10` | `OtherPlayersData` | propriedade | `DataList` | public | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:12` | `OtherPlayersData` | construtor | `OtherPlayersData` |  | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:33` | `OtherPlayersData` | método | `Dispose` | public override | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:51` | `OtherPlayersData` | método | `PlayerAdded` | private | S13 §doc |
| `SAIN/Classes/Player/OtherPlayersData.cs:87` | `OtherPlayersData` | método | `PlayerRemoved` | private | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:8` | `PersonActiveClass` | campo | `OnPlayerActiveChanged` | public | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:10` | `PersonActiveClass` | propriedade | `PlayerActive` | public | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:11` | `PersonActiveClass` | propriedade | `IsAlive` | public | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:13` | `PersonActiveClass` | método | `CheckActive` | public | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:29` | `PersonActiveClass` | método | `Disable` | public | S13 §doc |
| `SAIN/Classes/Player/PersonClasses/PersonActiveClass.cs:39` | `PersonActiveClass` | método | `CheckAlive` | private static | S13 §doc |
| `SAIN/Classes/Player/PlayerComponentBase.cs:11` | `PlayerComponentBase` | propriedade | `PlayerComponent` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerComponentBase.cs:33` | `PlayerComponentBase` | método | `Dispose` | public virtual | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:12` | `OtherPlayerData` | campo | `ProfileId` | public readonly | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:13` | `OtherPlayerData` | campo | `OtherPlayerComponent` | public readonly | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:14` | `OtherPlayerData` | propriedade | `DistanceData` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:15` | `OtherPlayerData` | propriedade | `LoSData` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:27` | `OtherPlayerData` | método | `Dispose` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:35` | `OtherPlayerLoSData` | propriedade | `RaycastCommands` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:36` | `OtherPlayerLoSData` | propriedade | `RaycastHits` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:37` | `OtherPlayerLoSData` | propriedade | `RaycastArray` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:38` | `OtherPlayerLoSData` | propriedade | `BodyPartColliders` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:40` | `OtherPlayerLoSData` | construtor | `OtherPlayerLoSData` |  | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:80` | `OtherPlayerLoSData` | método | `ScheduleRaycasts` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:95` | `OtherPlayerLoSData` | método | `ReadLoSRaycastResults` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:110` | `OtherPlayerLoSData` | método | `ReadVisionRaycastResults` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:125` | `OtherPlayerLoSData` | método | `ReadShootRaycastResults` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:140` | `OtherPlayerLoSData` | método | `Dispose` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:152` | `OtherPlayerLoSData` | campo | `_bodyPartColliders` | private static | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:153` | `OtherPlayerLoSData` | campo | `_bodyPartColliderTypes` | private static | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:158` | `BodyColliderLoSData` | campo | `BodyPartColliderType` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:159` | `BodyColliderLoSData` | campo | `PartType` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:160` | `BodyColliderLoSData` | campo | `TimeLastLineofSightSuccess` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:161` | `BodyColliderLoSData` | campo | `TimeLastVisibleSuccess` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:162` | `BodyColliderLoSData` | campo | `TimeLastCanShootSuccess` | public | S13 §doc |
| `SAIN/Classes/Player/PlayerData.cs:163` | `BodyColliderLoSData` | campo | `LastSuccessCastPoint` | public | S13 §doc |
| `SAIN/Classes/Player/SAINAIData.cs:14` | `SAINAIData` | propriedade | `AIGearModifier` | public | S13 §doc |
| `SAIN/Classes/Player/SAINAIData.cs:16` | `SAINAIData` | propriedade | `PlayerLocation` | public | S13 §doc |
| `SAIN/Classes/Player/SAINAIData.cs:18` | `SAINAIData` | propriedade | `AISoundPlayer` | public | S13 §doc |
| `SAIN/Classes/Player/SAINAIData.cs:20` | `SAINAIData` | construtor | `SAINAIData` |  | S13 §doc |
| `SAIN/Extensions/BotExtensions.cs:10` | `BotExtensions` | método | `IsBotActive` | public static | S13 §doc |
| `SAIN/Extensions/BotExtensions.cs:27` | `BotExtensions` | método | `IsBotNotNullOrDead` | public static | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:12` | `PlayerDataExtensions` | campo | `ON_NAVMESH_BUFFER_INTERVAL` | private const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:13` | `PlayerDataExtensions` | campo | `NAV_SAMPLE_RANGE` | private const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:14` | `PlayerDataExtensions` | campo | `NAVMESH_CHECK_FREQUENCY` | private const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:15` | `PlayerDataExtensions` | campo | `NAVMESH_CHECK_FREQUENCY_AI` | private const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:16` | `PlayerDataExtensions` | campo | `NAVMESH_DISTANCE_ON` | private const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:17` | `PlayerDataExtensions` | campo | `NAVMESH_DISTANCE_CLOSE` | private const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:18` | `PlayerDataExtensions` | campo | `NAVMESH_DISTANCE_FAR` | private const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:20` | `PlayerDataExtensions` | método | `Update` | public static | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:28` | `PlayerDataExtensions` | método | `Update` | public static | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:57` | `PlayerDataExtensions` | método | `Update` | public static | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:59` | `PlayerDataExtensions` | campo | `TRANSFORM_MIN_VELOCITY` | const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:60` | `PlayerDataExtensions` | campo | `TRANSFORM_MAX_VELOCITY` | const | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:85` | `PlayerDataExtensions` | método | `GetUpdatedDirectionData` | public static | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:99` | `PlayerDataExtensions` | método | `Update` | public static | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:130` | `PlayerDataExtensions` | método | `DrawDebugGizmos` | private static | S13 §doc |
| `SAIN/Extensions/PlayerDataExtensions.cs:152` | `PlayerDataExtensions` | método | `CalcStatus` | private static | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs:10` | `ComponentHelpers` | campo | `DisposeMethods` | private static readonly | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs:11` | `ComponentHelpers` | campo | `NoDisposeMethods` | private static readonly | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs:13` | `ComponentHelpers` | método | `DestroyComponent` | public static | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs:47` | `ComponentHelpers` | método | `TryGetDisposeMethod` | private static | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs:71` | `ComponentHelpers` | método | `LogError` | private static | S13 §doc |
| `SAIN/Helpers/ComponentHelpers.cs:77` | `ComponentHelpers` | método | `LogDebug` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:15` | `DebugLabel` | campo | `WorldPos` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:16` | `DebugLabel` | campo | `Text` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:17` | `DebugLabel` | campo | `Style` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:18` | `DebugLabel` | campo | `Scale` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:19` | `DebugLabel` | campo | `StringBuilder` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:20` | `DebugLabel` | campo | `Enabled` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:25` | `DebugGizmo` | campo | `GameObject` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:26` | `DebugGizmo` | campo | `Label` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:27` | `DebugGizmo` | campo | `ExpireTime` | public | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:32` | `DebugGizmos` | construtor | `DebugGizmos` |  | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:48` | `DebugGizmos` | método | `ManualUpdate` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:72` | `DebugGizmos` | método | `OnGUI` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:90` | `DebugGizmos` | método | `CreateLabel` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:103` | `DebugGizmos` | método | `DestroyLabel` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:120` | `DebugGizmos` | método | `OnGUIDrawLabel` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:165` | `DebugGizmos` | método | `GetScreenScale` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:175` | `DebugGizmos` | método | `DrawSphere` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:188` | `DebugGizmos` | método | `UpdateSphere` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:198` | `DebugGizmos` | método | `DrawBox` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:220` | `DebugGizmos` | método | `DrawBox` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:242` | `DebugGizmos` | método | `Ray` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:257` | `DebugGizmos` | método | `DrawLine` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:282` | `DebugGizmos` | método | `SetLinePositions` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:302` | `DebugGizmos` | método | `SetGizmoColor` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:315` | `DebugGizmos` | método | `SetLineWidth` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:317` | `DebugGizmos` | campo | `MIN_LINE_WIDTH` | const | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:318` | `DebugGizmos` | campo | `MAX_LINE_WIDTH` | const | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:319` | `DebugGizmos` | campo | `LINE_TAPER_START_COEF` | const | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:320` | `DebugGizmos` | campo | `LINE_TAPER_END_COEF` | const | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:333` | `DebugGizmos` | método | `UpdateLinePosition` | public static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:344` | `DebugGizmos` | método | `PresetUpdated` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:352` | `DebugGizmos` | método | `AddGizmo` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:367` | `DebugGizmos` | método | `AddGUIObject` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:372` | `DebugGizmos` | método | `ClearGizmos` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:389` | `DebugGizmos` | campo | `_screenScale` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:390` | `DebugGizmos` | campo | `_nextCheckScreenTime` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:391` | `DebugGizmos` | campo | `_defaultStyle` | private static | S13 §doc |
| `SAIN/Helpers/DebugGizmos.cs:392` | `DebugGizmos` | campo | `_gizmos` | private static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:13` | `WildSpawn` | construtor | `WildSpawn` |  | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:19` | `WildSpawn` | método | `CheckAdd` | private static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:32` | `WildSpawn` | método | `IsScav` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:37` | `WildSpawn` | método | `IsGoons` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:42` | `WildSpawn` | campo | `Scavs` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:51` | `WildSpawn` | campo | `Goons` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:53` | `WildSpawn` | campo | `Bosses` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:54` | `WildSpawn` | campo | `Followers` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:57` | `EnumValues` | método | `Parse` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:62` | `EnumValues` | campo | `Difficulties` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:69` | `EnumValues` | campo | `WildSpawnTypes` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:71` | `EnumValues` | campo | `AmmoCalibers` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:72` | `EnumValues` | campo | `WeaponClasses` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:74` | `EnumValues` | campo | `Personalities` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:76` | `EnumValues` | campo | `SoloDecisions` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:77` | `EnumValues` | campo | `SquadDecisions` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:78` | `EnumValues` | campo | `SelfDecisions` | public static readonly | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:80` | `EnumValues` | método | `ParseCaliber` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:90` | `EnumValues` | método | `ParseWeaponClass` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:100` | `EnumValues` | método | `TryParse` | public static | S13 §doc |
| `SAIN/Helpers/EnumValues.cs:111` | `EnumValues` | método | `GetEnum` | public static | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:8` | `ToggleEventBase` | propriedade | `Value` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:10` | `ToggleEventBase` | construtor | `ToggleEventBase` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:15` | `ToggleEventBase` | método | `SetValue` | protected virtual | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:23` | `ToggleEventTimeTrackBase` | construtor | `ToggleEventTimeTrackBase` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:26` | `ToggleEventTimeTrackBase` | propriedade | `TimeLastTrue` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:27` | `ToggleEventTimeTrackBase` | propriedade | `TimeLastFalse` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:38` | `ToggleEventTimeTrackBase` | método | `SetValue` | protected override | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:55` | `ToggleEventForObjectTimeTracked` | campo | `OnToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:57` | `ToggleEventForObjectTimeTracked` | método | `CheckToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:66` | `ToggleEventForObjectTimeTracked` | campo | `Object` | private readonly | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:68` | `ToggleEventForObjectTimeTracked` | construtor | `ToggleEventForObjectTimeTracked` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:77` | `ToggleEventForObject` | campo | `OnToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:79` | `ToggleEventForObject` | método | `CheckToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:90` | `ToggleEventForObject` | campo | `Object` | private readonly | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:92` | `ToggleEventForObject` | construtor | `ToggleEventForObject` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:101` | `ToggleEvent` | campo | `OnToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:103` | `ToggleEvent` | método | `CheckToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:112` | `ToggleEvent` | construtor | `ToggleEvent` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:118` | `ToggleEventTimeTracked` | campo | `OnToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:120` | `ToggleEventTimeTracked` | método | `CheckToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:129` | `ToggleEventTimeTracked` | construtor | `ToggleEventTimeTracked` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:135` | `ToggleEvent` | campo | `OnToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:137` | `ToggleEvent` | propriedade | `TypeValue` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:139` | `ToggleEvent` | método | `CheckToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:149` | `ToggleEvent` | construtor | `ToggleEvent` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:155` | `ToggleEvent` | campo | `OnToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:157` | `ToggleEvent` | método | `CheckToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:166` | `ToggleEvent` | construtor | `ToggleEvent` |  | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:172` | `ToggleEvent` | campo | `OnToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:174` | `ToggleEvent` | método | `CheckToggle` | public | S13 §doc |
| `SAIN/Helpers/Events/ToggleEvent.cs:183` | `ToggleEvent` | construtor | `ToggleEvent` |  | S13 §doc |
| `SAIN/Helpers/Extensions.cs:17` | `Extensions` | método | `CalcPathLength` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:27` | `Extensions` | método | `IsLegs` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:40` | `Extensions` | método | `IsPMC` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:53` | `Extensions` | método | `Convert` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:68` | `Extensions` | método | `Convert` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:83` | `Extensions` | método | `IsGunShot` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:96` | `Extensions` | método | `Sqr` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:101` | `Extensions` | método | `Scale0to1` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:106` | `Extensions` | método | `Scale` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:111` | `Extensions` | método | `Randomize` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:116` | `Extensions` | método | `Random` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:121` | `Extensions` | método | `Round` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:126` | `Extensions` | método | `Round10` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:131` | `Extensions` | método | `Round100` | public static | S13 §doc |
| `SAIN/Helpers/Extensions.cs:136` | `Extensions` | método | `Round1000` | public static | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:30` | `TemporaryStatModifiers` | construtor | `TemporaryStatModifiers` |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:52` | `TemporaryStatModifiers` | campo | `Modifiers` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:57` | `CoreOverrides` | campo | `README` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:59` | `CoreOverrides` | campo | `SCAV_GROUPS_TOGETHER` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:60` | `CoreOverrides` | campo | `DIST_NOT_TO_GROUP` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:61` | `CoreOverrides` | campo | `CAN_SHOOT_TO_HEAD` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:62` | `CoreOverrides` | campo | `SOUND_DOOR_OPEN_METERS` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:63` | `CoreOverrides` | campo | `SOUND_DOOR_BREACH_METERS` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:64` | `CoreOverrides` | campo | `JUMP_SPREAD_DIST` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:65` | `CoreOverrides` | campo | `BASE_WALK_SPEREAD2` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:66` | `CoreOverrides` | campo | `GRENADE_PRECISION` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:67` | `CoreOverrides` | campo | `PRONE_POSE` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:68` | `CoreOverrides` | campo | `MOVE_COEF` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:69` | `CoreOverrides` | campo | `LOWER_POSE` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:70` | `CoreOverrides` | campo | `MAX_POSE` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:71` | `CoreOverrides` | campo | `FLARE_POWER` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:72` | `CoreOverrides` | campo | `FLARE_TIME` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:73` | `CoreOverrides` | campo | `SHOOT_TO_CHANGE_RND_PART_DELTA` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:78` | `EFTCoreSettings` | construtor | `EFTCoreSettings` |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:87` | `EFTCoreSettings` | campo | `_overrides` | private static | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:89` | `EFTCoreSettings` | método | `UpdateCoreSettings` | public static | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:124` | `EFTCoreSettings` | método | `UpdateArmorClassCoef` | public static | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:129` | `EFTCoreSettings` | campo | `Core` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:135` | `EFTBotSettings` | construtor | `EFTBotSettings` |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:137` | `EFTBotSettings` | construtor | `EFTBotSettings` |  | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:148` | `EFTBotSettings` | campo | `Name` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:151` | `EFTBotSettings` | campo | `WildSpawnType` | public | S13 §doc |
| `SAIN/Helpers/HelpersGClass.cs:154` | `EFTBotSettings` | campo | `Settings` | public | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:20` | `JsonUtility` | campo | `FileAndFolderNames` | public static readonly | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:26` | `JsonUtility` | campo | `JsonSerializerSettings` | private static readonly | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:32` | `JsonUtility` | campo | `PresetsFolder` | public const | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:33` | `JsonUtility` | campo | `JsonExtension` | public const | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:34` | `JsonUtility` | campo | `Info` | public const | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:36` | `JsonUtility` | método | `SaveObjectToJson` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:61` | `JsonUtility` | método | `DoesFileExist` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:74` | `Load` | método | `LoadCustomPresetOptions` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:101` | `Load` | método | `LoadStealthValues` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:114` | `Load` | método | `DeserializeObject` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:119` | `Load` | método | `LoadTextFile` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:135` | `Load` | método | `LoadJsonFile` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:141` | `Load` | método | `LoadObject` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:158` | `JsonUtility` | método | `DeletePreset` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:167` | `JsonUtility` | método | `CheckCreateFolder` | private static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:175` | `JsonUtility` | método | `CreateFolder` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:181` | `JsonUtility` | método | `DoesFolderExist` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:187` | `JsonUtility` | método | `GetFoldersPath` | public static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:193` | `JsonUtility` | método | `GetPath` | private static | S13 §doc |
| `SAIN/Helpers/JsonUtility.cs:203` | `JsonUtility` | método | `GetSAINPluginPath` | public static | S13 §doc |
| `SAIN/Helpers/ListHelpers.cs:8` | `ListHelpers` | método | `FilterByPredicateNonAlloc` | public static | S13 §doc |
| `SAIN/Helpers/ListHelpers.cs:21` | `ListHelpers` | método | `PopulateKeys` | public static | S13 §doc |
| `SAIN/Helpers/ListHelpers.cs:34` | `ListHelpers` | método | `CloneEntries` | public static | S13 §doc |
| `SAIN/Helpers/MathHelpers.cs:8` | `MathHelpers` | método | `ClampObject` | public static | S13 §doc |
| `SAIN/Helpers/Reflection.cs:8` | `Reflection` | método | `GetFieldsInType` | public static | S13 §doc |
| `SAIN/Helpers/Reflection.cs:13` | `Reflection` | método | `GetStaticValue` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:10` | `Vector` | método | `FindFlatSignedAngle` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:18` | `Vector` | método | `Raycast` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:24` | `Vector` | método | `DangerPoint` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:37` | `Vector` | método | `CheckThreePoints` | private static | S13 §doc |
| `SAIN/Helpers/Vector.cs:64` | `Vector` | método | `CalculateForce` | private static | S13 §doc |
| `SAIN/Helpers/Vector.cs:80` | `Vector` | método | `CanShootToTarget` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:107` | `Vector` | método | `Rotate` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:112` | `Vector` | método | `RandomRange` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:117` | `Vector` | método | `IsAngLessNormalized` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:122` | `Vector` | método | `NormalizeFastSelf` | public static | S13 §doc |
| `SAIN/Helpers/Vector.cs:131` | `Vector` | método | `RotateOnAngUp` | public static | S13 §doc |
| `SAIN/Logger.cs:13` | `Logger` | método | `LogInfo` | public static | S13 §doc |
| `SAIN/Logger.cs:20` | `Logger` | método | `LogDebug` | public static | S13 §doc |
| `SAIN/Logger.cs:27` | `Logger` | método | `LogWarning` | public static | S13 §doc |
| `SAIN/Logger.cs:32` | `Logger` | método | `LogError` | public static | S13 §doc |
| `SAIN/Logger.cs:37` | `Logger` | método | `NotifyInfo` | public static | S13 §doc |
| `SAIN/Logger.cs:42` | `Logger` | método | `NotifyDebug` | public static | S13 §doc |
| `SAIN/Logger.cs:47` | `Logger` | método | `NotifyWarning` | public static | S13 §doc |
| `SAIN/Logger.cs:52` | `Logger` | método | `NotifyError` | public static | S13 §doc |
| `SAIN/Logger.cs:57` | `Logger` | método | `LogAndNotifyInfo` | public static | S13 §doc |
| `SAIN/Logger.cs:63` | `Logger` | método | `LogAndNotifyDebug` | public static | S13 §doc |
| `SAIN/Logger.cs:69` | `Logger` | método | `LogAndNotifyWarning` | public static | S13 §doc |
| `SAIN/Logger.cs:75` | `Logger` | método | `LogAndNotifyError` | public static | S13 §doc |
| `SAIN/Logger.cs:82` | `Logger` | método | `NotifyMessage` | public static | S13 §doc |
| `SAIN/Logger.cs:100` | `Logger` | método | `CreateErrorMessage` | private static | S13 §doc |
| `SAIN/Logger.cs:117` | `Logger` | método | `Log` | private static | S13 §doc |
| `SAIN/Logger.cs:169` | `Logger` | campo | `_nextNotification` | private static | S13 §doc |
| `SAIN/Logger.cs:172` | `Logger` | método | `GetMaxFrames` | private static | S13 §doc |
| `SAIN/Logger.cs:190` | `Logger` | campo | `SAINLogger` | private static | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs:10` | `DirectionCache` | propriedade | `Direction` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs:11` | `DirectionCache` | propriedade | `DirectionNormalized` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs:12` | `DirectionCache` | propriedade | `Magnitude` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs:13` | `DirectionCache` | propriedade | `SqrMagnitude` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs:15` | `DirectionCache` | construtor | `DirectionCache` |  | S13 §doc |
| `SAIN/Models/Direction/DirectionCache.cs:25` | `DirectionCache` | construtor | `DirectionCache` |  | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:11` | `DirectionData` | propriedade | `Position` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:12` | `DirectionData` | propriedade | `Direction` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:13` | `DirectionData` | propriedade | `DirectionNormalized` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:14` | `DirectionData` | propriedade | `Distance` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:15` | `DirectionData` | propriedade | `Dot` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:16` | `DirectionData` | propriedade | `HorizontalAngle` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:17` | `DirectionData` | propriedade | `VerticalAngle` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:18` | `DirectionData` | propriedade | `YDifference` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:20` | `DirectionData` | método | `Update` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:27` | `DirectionData` | método | `UpdateDotProductAndCalcNormal` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:32` | `DirectionData` | método | `UpdateDotProduct` | public | S13 §doc |
| `SAIN/Models/Direction/DirectionData.cs:40` | `DirectionData` | método | `UpdateDotProduct` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:9` | `PlayerDirectionData` | propriedade | `OwnerViewPosition` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:10` | `PlayerDirectionData` | propriedade | `OwnerPosition` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:11` | `PlayerDirectionData` | propriedade | `OwnerLookDirection` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDirectionData.cs:13` | `PlayerDirectionData` | propriedade | `MainDirectionData` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:10` | `PlayerDistanceData` | construtor | `PlayerDistanceData` |  | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:15` | `PlayerDistanceData` | método | `SetPlayerDirectionData` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerDistanceData.cs:20` | `PlayerDistanceData` | propriedade | `Data` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerHeadData.cs:7` | `PlayerHeadData` | propriedade | `HeadLookDirection` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerHeadData.cs:8` | `PlayerHeadData` | propriedade | `HeadPosition` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs:8` | `PlayerNavData` | propriedade | `Status` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs:13` | `PlayerNavData` | propriedade | `Position` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs:18` | `PlayerNavData` | propriedade | `LastValidHit` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs:20` | `PlayerNavData` | propriedade | `TimeLastOnNavMesh` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs:21` | `PlayerNavData` | propriedade | `IsOnNavMesh` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerNavData.cs:22` | `PlayerNavData` | propriedade | `NextCheckTime` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:7` | `PlayerVelocityData` | propriedade | `VelocityMagnitudeNormal` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:8` | `PlayerVelocityData` | propriedade | `VelocityMagnitude` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerVelocityData.cs:9` | `PlayerVelocityData` | propriedade | `Velocity` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:10` | `PlayerWeaponData` | propriedade | `FirePort` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:15` | `PlayerWeaponData` | propriedade | `PointDirection` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:20` | `PlayerWeaponData` | propriedade | `WeaponRoot` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:25` | `PlayerWeaponData` | propriedade | `WeaponRootOffset` | public | S13 §doc |
| `SAIN/Models/PlayerData/PlayerWeaponData.cs:30` | `PlayerWeaponData` | propriedade | `WeaponRootHeightOffset` | public | S13 §doc |
| `SAIN/Models/Preset/Personalities/NicknamesModel.cs:7` | `NicknamesModel` | propriedade | `NicknamePersonalities` | public | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:16` | `PersonalityDictionary` | construtor | `PersonalityDictionary` |  | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:25` | `PersonalityDictionary` | campo | `_nicknames` | private static readonly | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:27` | `PersonalityDictionary` | método | `GetPersonality` | public | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:71` | `PersonalityDictionary` | método | `GetSettings` | public | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:80` | `PersonalityDictionary` | método | `checkForcePersonality` | private | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:94` | `PersonalityDictionary` | método | `setNicknamePersonality` | private | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:111` | `PersonalityDictionary` | método | `setBossPersonality` | private | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:120` | `PersonalityDictionary` | método | `canBotBePersonality` | private | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:146` | `PersonalityDictionary` | método | `checkRandomAssignment` | private | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:151` | `PersonalityDictionary` | método | `meetsRequirements` | private | S13 §doc |
| `SAIN/Models/Preset/Personalities/PersonalityDictionary.cs:161` | `PersonalityDictionary` | método | `getChance` | private | S13 §doc |
| `SAIN/Models/Structs/DispersionValues.cs:5` | `DispersionValues` | campo | `MinAngle` | public | S13 §doc |
| `SAIN/Models/Structs/DispersionValues.cs:6` | `DispersionValues` | campo | `MaxAngle` | public | S13 §doc |
| `SAIN/Models/Structs/DispersionValues.cs:7` | `DispersionValues` | campo | `DistanceModifier` | public | S13 §doc |
| `SAIN/Models/Structs/DispersionValues.cs:8` | `DispersionValues` | campo | `VerticalModifier` | public | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:9` | `SAINBodyPart` | campo | `Type` | public readonly | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:10` | `SAINBodyPart` | campo | `Transform` | public readonly | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:11` | `SAINBodyPart` | campo | `Colliders` | public readonly | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:13` | `SAINBodyPart` | construtor | `SAINBodyPart` |  | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:23` | `SAINBodyPartRaycast` | campo | `PartType` | public | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:24` | `SAINBodyPartRaycast` | campo | `ColliderType` | public | S13 §doc |
| `SAIN/Models/Structs/SAINBodyPart.cs:25` | `SAINBodyPartRaycast` | campo | `CastPoint` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHardCoverData.cs:5` | `SAINHardCoverData` | campo | `Id` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHardCoverData.cs:6` | `SAINHardCoverData` | campo | `Height` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHardCoverData.cs:7` | `SAINHardCoverData` | campo | `Value` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHearingReport.cs:8` | `SAINHearingReport` | campo | `position` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHearingReport.cs:9` | `SAINHearingReport` | campo | `soundType` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHearingReport.cs:10` | `SAINHearingReport` | campo | `placeType` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHearingReport.cs:11` | `SAINHearingReport` | campo | `isDanger` | public | S13 §doc |
| `SAIN/Models/Structs/SAINHearingReport.cs:12` | `SAINHearingReport` | campo | `shallReportToSquad` | public | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:12` | `EnableUsecPmcKhorovodPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:18` | `EnableUsecPmcKhorovodPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:36` | `EnableBearPmcKhorovodPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/Event/EnablePMCKhorovodPatches.cs:42` | `EnableBearPmcKhorovodPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:18` | `RunToEnemyUpdatePatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:24` | `RunToEnemyUpdatePatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:131` | `EnableVaultPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:137` | `EnableVaultPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:150` | `FightShallReloadFixPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:156` | `FightShallReloadFixPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:170` | `FixItemTakerPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:176` | `FixItemTakerPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:185` | `FixItemTakerPatch2` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:191` | `FixItemTakerPatch2` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:199` | `RotateClampPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:205` | `RotateClampPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:216` | `BotGroupAddEnemyPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:222` | `BotGroupAddEnemyPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:235` | `BotMemoryAddEnemyPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:241` | `BotMemoryAddEnemyPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:254` | `StopSetToNavMeshPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:260` | `StopSetToNavMeshPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/FixPatches.cs:274` | `StopSetToNavMeshPatch2` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/FixPatches.cs:280` | `StopSetToNavMeshPatch2` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:16` | `RemoveSkillIssueController` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/Fixes/RemoveSkillIssueController.cs:22` | `RemoveSkillIssueController` | método | `Transpile` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:22` | `Helpers` | método | `SetItemEquiped` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:33` | `SetInHands_Empty` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:39` | `SetInHands_Empty` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:50` | `Proceed_Weapon_Patch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:57` | `Proceed_Weapon_Patch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:65` | `SetInHands_Weapon_Stationary_Patch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:71` | `SetInHands_Weapon_Stationary_Patch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:79` | `SetInHands_Knife_Patch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:86` | `SetInHands_Knife_Patch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:94` | `SetInHands_Grenade_Patch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:101` | `SetInHands_Grenade_Patch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:117` | `SetInHands_Food_Patch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:130` | `SetInHands_Food_Patch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:146` | `SetInHands_Meds_Patch1` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:159` | `SetInHands_Meds_Patch1` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:180` | `SetInHands_Meds_Patch2` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:193` | `SetInHands_Meds_Patch2` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:214` | `SetInHands_QuickUse_Patch1` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:221` | `SetInHands_QuickUse_Patch1` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:229` | `SetInHands_QuickUse_Patch2` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:236` | `SetInHands_QuickUse_Patch2` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:248` | `BotOwnerActivatePatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:254` | `BotOwnerActivatePatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:281` | `StopRequestExecutePatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:287` | `StopRequestExecutePatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:311` | `SetEnvironmentPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:317` | `SetEnvironmentPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:325` | `AddPointToSearchPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:331` | `AddPointToSearchPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:344` | `SetPanicPointPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:350` | `SetPanicPointPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:358` | `HaveSeenEnemyPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:364` | `HaveSeenEnemyPatch` | método | `PatchPostfix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:383` | `TurnDamnLightOffPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:389` | `TurnDamnLightOffPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:398` | `ShallKnowEnemyPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:404` | `ShallKnowEnemyPatch` | método | `PatchPostfix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:417` | `ShallKnowEnemyLatePatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:423` | `ShallKnowEnemyLatePatch` | método | `PatchPostfix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:436` | `GrenadeThrownActionPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:442` | `GrenadeThrownActionPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:458` | `GrenadeExplosionActionPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:464` | `GrenadeExplosionActionPatch` | método | `PatchPrefix` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:476` | `BlockVoiceRequestsPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:482` | `BlockVoiceRequestsPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:500` | `BlockGrenadeThrowRequestsPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:506` | `BlockGrenadeThrowRequestsPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:520` | `BlockRequestPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/GenericPatches.cs:526` | `BlockRequestPatch` | método | `Patch` | public static | S13 §doc |
| `SAIN/Patches/UI/VersionLabelPatch.cs:10` | `VersionLabelPatch` | campo | `ModName` | private const | S13 §doc |
| `SAIN/Patches/UI/VersionLabelPatch.cs:12` | `VersionLabelPatch` | método | `GetTargetMethod` | protected override | S13 §doc |
| `SAIN/Patches/UI/VersionLabelPatch.cs:18` | `VersionLabelPatch` | método | `Prefix` | public static | S13 §doc |
