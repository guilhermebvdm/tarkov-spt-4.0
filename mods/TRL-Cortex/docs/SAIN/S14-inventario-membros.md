# Inventário — SAIN 4.4.3 — S14

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **71** · Linhas: **7248**
- Tipos: **82**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs` | 339 | SAINBotSettingsClass | | |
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
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs` | 41 | SAINSettingsClass | | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs` | 55 | SAINSettingsGroupClass | | |
| `SAIN/Preset/BotTypeDefinitions.cs` | 476 | BotType, BotTypeDefinitions | | |
| `SAIN/Preset/DifficultySettings.cs` | 49 | DifficultySettings | | |
| `SAIN/Preset/GearStealthValues/EEquipmentType.cs` | 11 | EEquipmentType | | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs` | 151 | GearStealthValuesClass | | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs` | 13 | ItemStealthValue | | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs` | 204 | AimSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs` | 70 | BotBrains | | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs` | 175 | EBrain, AIBrains | | |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs` | 28 | CloneSettingsClass | | |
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
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs` | 647 | HearingSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs` | 66 | HitEffectSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/ISAINSettings.cs` | 14 | ISAINSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs` | 63 | LocationSettingsClass | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs` | 34 | LightNVGSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs` | 36 | LookSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs` | 56 | NotLookingSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs` | 170 | TimeSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs` | 15 | VisionDistanceSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs` | 40 | ElevationVisionSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs` | 113 | VisionSpeedSettings, PeripheralVisionSettings, ThirdPartySettings, PartsVisibilitySettings, MovementVisibilitySettings, PoseVisibilitySettings | | |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs` | 314 | MindSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs` | 117 | MoveSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs` | 351 | PowerCalcSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs` | 34 | SAINSettingsBase<T> | | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs` | 421 | ShootSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs` | 173 | SquadTalkSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs` | 90 | SteeringSettings | | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs` | 81 | TalkSettings | | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs` | 87 | GlobalSettingsClass | | |
| `SAIN/Preset/ISettingsGroup.cs` | 14 | ISettingsGroup | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs` | 79 | PersonalityAssignmentSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs` | 20 | PersonalityBehaviorSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs` | 35 | PersonalityCoverSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs` | 122 | PersonalityGeneralSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs` | 28 | PersonalityRushSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs` | 52 | PersonalitySearchSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs` | 43 | PersonalityTalkSettings | | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs` | 594 | PersonalityDefaultsClass | | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs` | 76 | PersonalityManagerClass | | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs` | 63 | PersonalitySettingsClass | | |
| `SAIN/Preset/SAINPresetClass.cs` | 271 | SAINPresetClass, BasePreset | | |
| `SAIN/Preset/SAINPresetDefinition.cs` | 48 | SAINPresetDefinition | | |
| `SAIN/Preset/SettingsGroupBase.cs` | 66 | SettingsGroupBase<T> | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:13` | class | `SAINBotSettingsClass` | public | BasePreset | |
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
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:7` | class | `SAINSettingsClass` | public | SettingsGroupBase<SAINSettingsClass> | |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:9` | class | `SAINSettingsGroupClass` | public |  | |
| `SAIN/Preset/BotTypeDefinitions.cs:9` | class | `BotType` | public sealed |  | |
| `SAIN/Preset/BotTypeDefinitions.cs:18` | class | `BotTypeDefinitions` | public |  | |
| `SAIN/Preset/DifficultySettings.cs:6` | class | `DifficultySettings` | public | SAINSettingsBase<DifficultySettings>, ISAINSettings | |
| `SAIN/Preset/GearStealthValues/EEquipmentType.cs:3` | enum | `EEquipmentType` | public |  | |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:7` | class | `GearStealthValuesClass` | public |  | |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:3` | class | `ItemStealthValue` | public |  | |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:6` | class | `AimSettings` | public | SAINSettingsBase<AimSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:7` | class | `BotBrains` | public |  | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:5` | enum | `EBrain` | public |  | |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:58` | class | `AIBrains` | public static |  | |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs:6` | class | `CloneSettingsClass` | public static |  | |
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
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:24` | class | `HearingSettings` | public | SAINSettingsBase<HearingSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:6` | class | `HitEffectSettings` | public | SAINSettingsBase<HitEffectSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/ISAINSettings.cs:5` | interface | `ISAINSettings` | public |  | |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:9` | class | `LocationSettingsClass` | public | SAINSettingsBase<LocationSettingsClass>, ISAINSettings | |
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
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:11` | class | `MindSettings` | public | SAINSettingsBase<MindSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:6` | class | `MoveSettings` | public | SAINSettingsBase<MoveSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:11` | class | `PowerCalcSettings` | public | SAINSettingsBase<PowerCalcSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:8` | class | `SAINSettingsBase<T>` | public abstract | ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:8` | class | `ShootSettings` | public | SAINSettingsBase<ShootSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:6` | class | `SquadTalkSettings` | public | SAINSettingsBase<SquadTalkSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:7` | class | `SteeringSettings` | public | SAINSettingsBase<SteeringSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:6` | class | `TalkSettings` | public | SAINSettingsBase<TalkSettings>, ISAINSettings | |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:10` | class | `GlobalSettingsClass` | public | SettingsGroupBase<GlobalSettingsClass> | |
| `SAIN/Preset/ISettingsGroup.cs:6` | interface | `ISettingsGroup` | public |  | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:9` | class | `PersonalityAssignmentSettings` | public | SAINSettingsBase<PersonalityAssignmentSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:3` | class | `PersonalityBehaviorSettings` | public | SettingsGroupBase<PersonalityBehaviorSettings>, ISettingsGroup | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:7` | class | `PersonalityCoverSettings` | public | SAINSettingsBase<PersonalityCoverSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:6` | class | `PersonalityGeneralSettings` | public | SAINSettingsBase<PersonalityGeneralSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:6` | class | `PersonalityRushSettings` | public | SAINSettingsBase<PersonalityRushSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:6` | class | `PersonalitySearchSettings` | public | SAINSettingsBase<PersonalitySearchSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:6` | class | `PersonalityTalkSettings` | public | SAINSettingsBase<PersonalityTalkSettings>, ISAINSettings | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:7` | class | `PersonalityDefaultsClass` | public static |  | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:6` | class | `PersonalityManagerClass` | public | BasePreset | |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:8` | class | `PersonalitySettingsClass` | public | SettingsGroupBase<PersonalitySettingsClass> | |
| `SAIN/Preset/SAINPresetClass.cs:12` | class | `SAINPresetClass` | public |  | |
| `SAIN/Preset/SAINPresetClass.cs:261` | class | `BasePreset` | public abstract |  | |
| `SAIN/Preset/SAINPresetDefinition.cs:6` | class | `SAINPresetDefinition` | public sealed |  | |
| `SAIN/Preset/SettingsGroupBase.cs:8` | class | `SettingsGroupBase<T>` | public abstract | ISettingsGroup | |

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
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs:8` | `CloneSettingsClass` | método | `CopyFields` | public static | |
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
