# Inventário — SAIN 4.4.3 — S14b

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **35** · Linhas: **3364**
- Tipos: **37**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs` | 339 | SAINBotSettingsClas| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs` | 179 | SAINAimingSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs` | 15 | SAINBossSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINChangeSettings.cs` | 5 | SAINChangeSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs` | 80 | SAINCoreSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs` | 78 | SAINGrenadeSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINHearingSettings.cs` | 5 | SAINHearingSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLaySettings.cs` | 5 | SAINLaySetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs` | 117 | SAINLookSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs` | 91 | SAINMindSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs` | 52 | SAINMoveSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINPatrolSettings.cs` | 5 | SAINPatrolSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs` | 36 | SAINScatterSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs` | 50 | SAINShootSetting| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs` | 41 | SAINSettingsClas| S14b | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs` | 55 | SAINSettingsGroupClas| S14b | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs` | 476 | BotType, BotTypeDefinition| S14b | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs` | 49 | DifficultySetting| S14b | S14b §doc |
| `SAIN/Preset/GearStealthValues/EEquipmentType.cs` | 11 | EEquipmentTyp| S14b | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs` | 151 | GearStealthValuesClas| S14b | S14b §doc |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs` | 13 | ItemStealthValu| S14b | S14b §doc |
| `SAIN/Preset/ISettingsGroup.cs` | 14 | ISettingsGrou| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs` | 79 | PersonalityAssignmentSetting| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs` | 20 | PersonalityBehaviorSetting| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs` | 35 | PersonalityCoverSetting| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs` | 122 | PersonalityGeneralSetting| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs` | 28 | PersonalityRushSetting| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs` | 52 | PersonalitySearchSetting| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs` | 43 | PersonalityTalkSetting| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs` | 594 | PersonalityDefaultsClas| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs` | 76 | PersonalityManagerClas| S14b | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs` | 63 | PersonalitySettingsClas| S14b | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs` | 271 | SAINPresetClass, BasePrese| S14b | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs` | 48 | SAINPresetDefinitio| S14b | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs` | 66 | SettingsGroupBase<T| S14b | S14b §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:13` | class | `SAINBotSettingsClass` | public | BasePreset | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:7` | class | `SAINAimingSettings` | public | SAINSettingsBase<SAINAimingSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs:6` | class | `SAINBossSettings` | public | SAINSettingsBase<SAINBossSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINChangeSettings.cs:5` | class | `SAINChangeSettings` | public | SAINSettingsBase<SAINChangeSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:7` | class | `SAINCoreSettings` | public | SAINSettingsBase<SAINCoreSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:7` | class | `SAINGrenadeSettings` | public | SAINSettingsBase<SAINGrenadeSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINHearingSettings.cs:5` | class | `SAINHearingSettings` | public | SAINSettingsBase<SAINHearingSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLaySettings.cs:5` | class | `SAINLaySettings` | public | SAINSettingsBase<SAINLaySettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:7` | class | `SAINLookSettings` | public | SAINSettingsBase<SAINLookSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:6` | class | `SAINMindSettings` | public | SAINSettingsBase<SAINMindSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:6` | class | `SAINMoveSettings` | public | SAINSettingsBase<SAINMoveSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINPatrolSettings.cs:5` | class | `SAINPatrolSettings` | public | SAINSettingsBase<SAINPatrolSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:7` | class | `SAINScatterSettings` | public | SAINSettingsBase<SAINScatterSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:6` | class | `SAINShootSettings` | public | SAINSettingsBase<SAINShootSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:7` | class | `SAINSettingsClass` | public | SettingsGroupBase<SAINSettingsClass> | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:9` | class | `SAINSettingsGroupClass` | public |  | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:9` | class | `BotType` | public sealed |  | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:18` | class | `BotTypeDefinitions` | public |  | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:6` | class | `DifficultySettings` | public | SAINSettingsBase<DifficultySettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/GearStealthValues/EEquipmentType.cs:3` | enum | `EEquipmentType` | public |  | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:7` | class | `GearStealthValuesClass` | public |  | S14b §doc |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:3` | class | `ItemStealthValue` | public |  | S14b §doc |
| `SAIN/Preset/ISettingsGroup.cs:6` | interface | `ISettingsGroup` | public |  | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:9` | class | `PersonalityAssignmentSettings` | public | SAINSettingsBase<PersonalityAssignmentSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:3` | class | `PersonalityBehaviorSettings` | public | SettingsGroupBase<PersonalityBehaviorSettings>, ISettingsGroup | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:7` | class | `PersonalityCoverSettings` | public | SAINSettingsBase<PersonalityCoverSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:6` | class | `PersonalityGeneralSettings` | public | SAINSettingsBase<PersonalityGeneralSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:6` | class | `PersonalityRushSettings` | public | SAINSettingsBase<PersonalityRushSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:6` | class | `PersonalitySearchSettings` | public | SAINSettingsBase<PersonalitySearchSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:6` | class | `PersonalityTalkSettings` | public | SAINSettingsBase<PersonalityTalkSettings>, ISAINSettings | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:7` | class | `PersonalityDefaultsClass` | public static |  | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:6` | class | `PersonalityManagerClass` | public | BasePreset | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:8` | class | `PersonalitySettingsClass` | public | SettingsGroupBase<PersonalitySettingsClass> | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:12` | class | `SAINPresetClass` | public |  | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:261` | class | `BasePreset` | public abstract |  | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:6` | class | `SAINPresetDefinition` | public sealed |  | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:8` | class | `SettingsGroupBase<T>` | public abstract | ISettingsGroup | S14b §doc |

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
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:16` | `SAINBotSettingsClass` | campo | `DefaultDifficultyModifier` | public static | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:65` | `SAINBotSettingsClass` | campo | `SAINSettings` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:68` | `SAINBotSettingsClass` | campo | `EFTSettings` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:70` | `SAINBotSettingsClass` | construtor | `SAINBotSettingsClass` |  | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:85` | `SAINBotSettingsClass` | método | `Update` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:96` | `SAINBotSettingsClass` | método | `Init` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:107` | `SAINBotSettingsClass` | método | `UpdateDefaults` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:120` | `SAINBotSettingsClass` | método | `AddBotTypeToSettings` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:150` | `SAINBotSettingsClass` | método | `LoadSAINSettings` | private | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:183` | `SAINBotSettingsClass` | método | `UpdateSAINSettingsToEFTDefault` | private | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:199` | `SAINBotSettingsClass` | método | `CopyValuesAtoB` | private | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:270` | `SAINBotSettingsClass` | método | `ShallUseEFTBotDefault` | private | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:275` | `SAINBotSettingsClass` | método | `LoadEFTSettings` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:297` | `SAINBotSettingsClass` | método | `GetSAINSettings` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:319` | `SAINBotSettingsClass` | método | `GetEFTSettings` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:12` | `SAINAimingSettings` | campo | `AimCenterMass` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:16` | `SAINAimingSettings` | campo | `AimForHead` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:21` | `SAINAimingSettings` | campo | `AimForHeadChance` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:29` | `SAINAimingSettings` | campo | `DistanceAimTimeMultiplier` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:37` | `SAINAimingSettings` | campo | `AngleAimTimeMultiplier` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:42` | `SAINAimingSettings` | campo | `FasterCQBReactions` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:57` | `SAINAimingSettings` | campo | `FasterCQBReactionsDistance` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:63` | `SAINAimingSettings` | campo | `FasterCQBReactionsMinimum` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:78` | `SAINAimingSettings` | campo | `MAX_AIMING_UPGRADE_BY_TIME` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:85` | `SAINAimingSettings` | campo | `DIST_TO_SHOOT_NO_OFFSET` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:91` | `SAINAimingSettings` | campo | `COEF_IF_MOVE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:97` | `SAINAimingSettings` | campo | `TIME_COEF_IF_MOVE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:105` | `SAINAimingSettings` | campo | `MAX_AIM_TIME` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:109` | `SAINAimingSettings` | campo | `AIMING_TYPE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:118` | `SAINAimingSettings` | campo | `DAMAGE_TO_DISCARD_AIM_0_100` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:127` | `SAINAimingSettings` | campo | `BASE_HIT_AFFECTION_DELAY_SEC` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:133` | `SAINAimingSettings` | campo | `MIN_TIME_DISCARD_AIM_SEC` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:139` | `SAINAimingSettings` | campo | `MAX_TIME_DISCARD_AIM_SEC` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:143` | `SAINAimingSettings` | campo | `ANY_PART_SHOOT_TIME` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:149` | `SAINAimingSettings` | campo | `FIRST_CONTACT_ADD_SEC` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:153` | `SAINAimingSettings` | campo | `FIRST_CONTACT_ADD_CHANCE_100` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:157` | `SAINAimingSettings` | campo | `OFFSET_RECAL_ANYWAY_TIME` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs:162` | `SAINAimingSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs:9` | `SAINBossSettings` | campo | `SET_CHEAT_VISIBLE_WHEN_ADD_TO_ENEMY` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs:11` | `SAINBossSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:12` | `SAINCoreSettings` | campo | `VisibleAngle` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:17` | `SAINCoreSettings` | campo | `VisibleDistance` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:26` | `SAINCoreSettings` | campo | `GainSightCoef` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:34` | `SAINCoreSettings` | campo | `AccuratySpeed` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:41` | `SAINCoreSettings` | campo | `ScatteringPerMeter` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:48` | `SAINCoreSettings` | campo | `ScatteringClosePerMeter` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:54` | `SAINCoreSettings` | campo | `HearingDistanceMulti` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:57` | `SAINCoreSettings` | campo | `CanGrenade` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:61` | `SAINCoreSettings` | campo | `CanRun` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:65` | `SAINCoreSettings` | campo | `DamageCoeff` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:67` | `SAINCoreSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:9` | `SAINGrenadeSettings` | campo | `CanThrowWhileSprinting` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:12` | `SAINGrenadeSettings` | campo | `CAN_THROW_STRAIGHT_CONTACT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:19` | `SAINGrenadeSettings` | campo | `TimeSinceSeenBeforeThrow` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:23` | `SAINGrenadeSettings` | campo | `ThrowGrenadeFrequency` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:27` | `SAINGrenadeSettings` | campo | `ThrowGrenadeFrequency_MAX` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:34` | `SAINGrenadeSettings` | campo | `MinFriendlyDistance` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:38` | `SAINGrenadeSettings` | campo | `MinEnemyDistance` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:43` | `SAINGrenadeSettings` | campo | `GrenadePrecision` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:49` | `SAINGrenadeSettings` | campo | `MIN_THROW_DIST_PERCENT_0_1` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:53` | `SAINGrenadeSettings` | campo | `CHANCE_TO_NOTIFY_ENEMY_GR_100` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:57` | `SAINGrenadeSettings` | campo | `DELTA_GRENADE_START_TIME` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:61` | `SAINGrenadeSettings` | campo | `BEWARE_TYPE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:65` | `SAINGrenadeSettings` | campo | `DELTA_NEXT_ATTEMPT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs:67` | `SAINGrenadeSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:10` | `SAINLookSettings` | campo | `CAN_USE_LIGHT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:14` | `SAINLookSettings` | campo | `FULL_SECTOR_VIEW` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:19` | `SAINLookSettings` | campo | `MAX_DIST_CLAMP_TO_SEEN_SPEED` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:24` | `SAINLookSettings` | campo | `VISIBLE_ANG_NIGHTVISION` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:32` | `SAINLookSettings` | campo | `VISIBLE_ANG_LIGHT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:37` | `SAINLookSettings` | campo | `VISIBLE_DISNACE_WITH_LIGHT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:42` | `SAINLookSettings` | campo | `VISIBLE_DISNACE_WITH_IR_LIGHT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:49` | `SAINLookSettings` | campo | `GOAL_TO_FULL_DISSAPEAR` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:56` | `SAINLookSettings` | campo | `GOAL_TO_FULL_DISSAPEAR_GREEN` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:63` | `SAINLookSettings` | campo | `GOAL_TO_FULL_DISSAPEAR_SHOOT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:97` | `SAINLookSettings` | campo | `SHOOT_FROM_EYES` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:101` | `SAINLookSettings` | campo | `COEF_REPEATED_SEEN` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs:103` | `SAINLookSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:14` | `SAINMindSettings` | campo | `Aggression` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:22` | `SAINMindSettings` | campo | `WeaponProficiency` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:32` | `SAINMindSettings` | campo | `SuppressionResistance` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:38` | `SAINMindSettings` | campo | `TalkFrequency` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:41` | `SAINMindSettings` | campo | `CanTalk` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:44` | `SAINMindSettings` | campo | `BotTaunts` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:47` | `SAINMindSettings` | campo | `SquadTalk` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:52` | `SAINMindSettings` | campo | `SquadMemberTalkFreq` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:57` | `SAINMindSettings` | campo | `SquadLeadTalkFreq` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:61` | `SAINMindSettings` | campo | `EnableExtracts` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:69` | `SAINMindSettings` | campo | `MaxExtractPercentage` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:77` | `SAINMindSettings` | campo | `MinExtractPercentage` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs:79` | `SAINMindSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:11` | `SAINMoveSettings` | campo | `STRAFE_SPEED` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:16` | `SAINMoveSettings` | campo | `LEAN_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:21` | `SAINMoveSettings` | campo | `LEAN_INCOVER_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:26` | `SAINMoveSettings` | campo | `JUMP_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:31` | `SAINMoveSettings` | campo | `AUTOCROUCH_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:36` | `SAINMoveSettings` | campo | `PRONE_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:41` | `SAINMoveSettings` | campo | `PRONE_SUPPRESS_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:46` | `SAINMoveSettings` | campo | `VAULT_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs:51` | `SAINMoveSettings` | campo | `VAULT_UNSTUCK_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:13` | `SAINScatterSettings` | campo | `HandDamageScatteringMinMax` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:19` | `SAINScatterSettings` | campo | `HandDamageAccuracySpeed` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:23` | `SAINScatterSettings` | campo | `DIST_NOT_TO_SHOOT` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:27` | `SAINScatterSettings` | campo | `FromShot` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs:29` | `SAINScatterSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:14` | `SAINShootSettings` | campo | `RecoilMultiplier` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:22` | `SAINShootSettings` | campo | `BurstMulti` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:30` | `SAINShootSettings` | campo | `FireratMulti` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:34` | `SAINShootSettings` | campo | `MaxPointFireDistance` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:41` | `SAINShootSettings` | campo | `AUTOMATIC_FIRE_SCATTERING_COEF` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs:43` | `SAINShootSettings` | método | `Apply` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:9` | `SAINSettingsClass` | campo | `Difficulty` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:10` | `SAINSettingsClass` | campo | `Core` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:11` | `SAINSettingsClass` | campo | `Aiming` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:12` | `SAINSettingsClass` | campo | `Boss` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:13` | `SAINSettingsClass` | campo | `Change` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:14` | `SAINSettingsClass` | campo | `Grenade` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:15` | `SAINSettingsClass` | campo | `Hearing` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:16` | `SAINSettingsClass` | campo | `Lay` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:17` | `SAINSettingsClass` | campo | `Look` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:18` | `SAINSettingsClass` | campo | `Mind` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:19` | `SAINSettingsClass` | campo | `Move` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:20` | `SAINSettingsClass` | campo | `Patrol` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:21` | `SAINSettingsClass` | campo | `Scattering` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:22` | `SAINSettingsClass` | campo | `Shoot` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:24` | `SAINSettingsClass` | método | `InitList` | public override | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:12` | `SAINSettingsGroupClass` | construtor | `SAINSettingsGroupClass` |  | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:14` | `SAINSettingsGroupClass` | construtor | `SAINSettingsGroupClass` |  | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:22` | `SAINSettingsGroupClass` | método | `Init` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:30` | `SAINSettingsGroupClass` | método | `UpdateDefaults` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:39` | `SAINSettingsGroupClass` | campo | `Name` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:42` | `SAINSettingsGroupClass` | campo | `WildSpawnType` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:51` | `SAINSettingsGroupClass` | campo | `DifficultyModifier` | public | S14b §doc |
| `SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:54` | `SAINSettingsGroupClass` | campo | `Settings` | public | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:11` | `BotType` | campo | `Name` | public | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:12` | `BotType` | campo | `Description` | public | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:13` | `BotType` | campo | `Section` | public | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:14` | `BotType` | campo | `WildSpawnType` | public | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:15` | `BotType` | campo | `BaseBrain` | public | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:21` | `BotTypeDefinitions` | campo | `BotTypes` | public static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:22` | `BotTypeDefinitions` | campo | `BotTypesList` | public static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:23` | `BotTypeDefinitions` | campo | `BotTypesNames` | public static readonly | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:25` | `BotTypeDefinitions` | construtor | `BotTypeDefinitions` |  | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:38` | `BotTypeDefinitions` | campo | `FileName` | private static readonly | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:40` | `BotTypeDefinitions` | método | `ImportBotTypes` | public static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:58` | `BotTypeDefinitions` | método | `CheckImportedList` | private static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:110` | `BotTypeDefinitions` | método | `removeExcluded` | private static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:123` | `BotTypeDefinitions` | campo | `_typesToRemove` | private static readonly | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:125` | `BotTypeDefinitions` | método | `ExportBotTypes` | public static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:130` | `BotTypeDefinitions` | método | `GetBotType` | public static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:145` | `BotTypeDefinitions` | método | `AddBotType` | public static | S14b §doc |
| `SAIN/Preset/BotTypeDefinitions.cs:155` | `BotTypeDefinitions` | método | `CreateBotTypes` | static | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:11` | `DifficultySettings` | campo | `VisibleDistCoef` | public | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:16` | `DifficultySettings` | campo | `GainSightCoef` | public | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:21` | `DifficultySettings` | campo | `ScatteringCoef` | public | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:26` | `DifficultySettings` | campo | `HearingDistanceCoef` | public | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:33` | `DifficultySettings` | campo | `AggressionCoef` | public | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:38` | `DifficultySettings` | campo | `PRECISION_SPEED_COEF` | public | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:43` | `DifficultySettings` | campo | `ACCURACY_SPEED_COEF` | public | S14b §doc |
| `SAIN/Preset/DifficultySettings.cs:45` | `DifficultySettings` | método | `Init` | public override | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:9` | `GearStealthValuesClass` | campo | `ItemStealthValues` | public | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:10` | `GearStealthValuesClass` | campo | `Defaults` | public readonly | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:12` | `GearStealthValuesClass` | construtor | `GearStealthValuesClass` |  | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:26` | `GearStealthValuesClass` | método | `import` | private | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:55` | `GearStealthValuesClass` | método | `Export` | public static | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:79` | `GearStealthValuesClass` | método | `initDefaults` | private | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:94` | `GearStealthValuesClass` | método | `getList` | private | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:104` | `GearStealthValuesClass` | método | `addItem` | private | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:131` | `GearStealthValuesClass` | método | `doesItemExist` | private | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:143` | `GearStealthValuesClass` | campo | `backpack_pilgrim` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:144` | `GearStealthValuesClass` | campo | `backpack_raid` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:145` | `GearStealthValuesClass` | campo | `boonie_MILTEC` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:146` | `GearStealthValuesClass` | campo | `boonie_CHIMERA` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:147` | `GearStealthValuesClass` | campo | `boonie_DOORKICKER` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:148` | `GearStealthValuesClass` | campo | `boonie_JACK_PYKE` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:149` | `GearStealthValuesClass` | campo | `helmet_TAN_ULACH` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:150` | `GearStealthValuesClass` | campo | `helmet_UNTAR_BLUE` | private const | S14b §doc |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:9` | `ItemStealthValue` | campo | `Name` | public | S14b §doc |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:10` | `ItemStealthValue` | campo | `EquipmentType` | public | S14b §doc |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:11` | `ItemStealthValue` | campo | `ItemID` | public | S14b §doc |
| `SAIN/Preset/GearStealthValues/ItemStealthValue.cs:12` | `ItemStealthValue` | campo | `StealthValue` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:13` | `PersonalityAssignmentSettings` | campo | `PowerLevelDescription` | private const | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:25` | `PersonalityAssignmentSettings` | campo | `Enabled` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:31` | `PersonalityAssignmentSettings` | campo | `CanBeRandomlyAssigned` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:35` | `PersonalityAssignmentSettings` | campo | `RandomlyAssignedChance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:39` | `PersonalityAssignmentSettings` | campo | `MinLevel` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:43` | `PersonalityAssignmentSettings` | campo | `MaxLevel` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:48` | `PersonalityAssignmentSettings` | campo | `PowerLevelScaleStart` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:53` | `PersonalityAssignmentSettings` | campo | `PowerLevelScaleEnd` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:56` | `PersonalityAssignmentSettings` | campo | `InverseScale` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:60` | `PersonalityAssignmentSettings` | campo | `PowerLevelMin` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:64` | `PersonalityAssignmentSettings` | campo | `PowerLevelMax` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:73` | `PersonalityAssignmentSettings` | campo | `MaxChanceIfMeetRequirements` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs:78` | `PersonalityAssignmentSettings` | campo | `AllowedTypes` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:5` | `PersonalityBehaviorSettings` | campo | `General` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:6` | `PersonalityBehaviorSettings` | campo | `Search` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:7` | `PersonalityBehaviorSettings` | campo | `Rush` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:8` | `PersonalityBehaviorSettings` | campo | `Cover` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:9` | `PersonalityBehaviorSettings` | campo | `Talk` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs:11` | `PersonalityBehaviorSettings` | método | `InitList` | public override | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:10` | `PersonalityCoverSettings` | construtor | `PersonalityCoverSettings` |  | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:12` | `PersonalityCoverSettings` | construtor | `PersonalityCoverSettings` |  | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:15` | `PersonalityCoverSettings` | campo | `CanShiftCoverPosition` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:18` | `PersonalityCoverSettings` | campo | `ShiftCoverTimeMultiplier` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:22` | `PersonalityCoverSettings` | campo | `MoveToCoverNoEnemySpeed` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:26` | `PersonalityCoverSettings` | campo | `MoveToCoverNoEnemyPose` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:30` | `PersonalityCoverSettings` | campo | `MoveToCoverHasEnemySpeed` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs:34` | `PersonalityCoverSettings` | campo | `MoveToCoverHasEnemyPose` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:11` | `PersonalityGeneralSettings` | campo | `AggressionMultiplier` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:15` | `PersonalityGeneralSettings` | campo | `KickOpenAllDoors` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:19` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_PATH_DIST_START` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:23` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_TIMESINCESEEN_START` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:27` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_PATH_DIST_END` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:31` | `PersonalityGeneralSettings` | campo | `DOGFIGHT_TIMESINCESEEN_END` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:39` | `PersonalityGeneralSettings` | campo | `HoldGroundBaseTime` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:43` | `PersonalityGeneralSettings` | campo | `HoldGroundMinRandom` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:47` | `PersonalityGeneralSettings` | campo | `HoldGroundMaxRandom` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:57` | `PersonalityGeneralSettings` | campo | `SuppressionResistance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:61` | `PersonalityGeneralSettings` | campo | `TARGET_SUPPRESS_TOGGLE` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:69` | `PersonalityGeneralSettings` | campo | `TARGET_SUPPRESS_DIST` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:77` | `PersonalityGeneralSettings` | campo | `TARGET_SUPPRESS_DIST_MAX` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:85` | `PersonalityGeneralSettings` | campo | `MAX_TARGET_SUPPRESS_ANGLE` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:89` | `PersonalityGeneralSettings` | campo | `TimeSinceSeenToSuppress` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:93` | `PersonalityGeneralSettings` | campo | `TimeSinceShotAtToSuppress` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:97` | `PersonalityGeneralSettings` | campo | `TimeSinceShotToSuppress` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:102` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_ALWAYS_SPRINT_COVER` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:107` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_ALWAYS_SPRINT_SEARCH` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:113` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_DISTANCE` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs:121` | `PersonalityGeneralSettings` | campo | `ENEMYSNIPER_DISTANCE_END` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:9` | `PersonalityRushSettings` | campo | `CanRushEnemyReloadHeal` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:13` | `PersonalityRushSettings` | campo | `CanJumpCorners` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:18` | `PersonalityRushSettings` | campo | `JumpCornerChance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:22` | `PersonalityRushSettings` | campo | `CanBunnyHop` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs:27` | `PersonalityRushSettings` | campo | `BunnyHopChance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:9` | `PersonalitySearchSettings` | campo | `WillSearchForEnemy` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:12` | `PersonalitySearchSettings` | campo | `WillSearchFromAudio` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:16` | `PersonalitySearchSettings` | campo | `HeardFromPeaceBehavior` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:19` | `PersonalitySearchSettings` | campo | `WillChaseDistantGunshots` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:24` | `PersonalitySearchSettings` | campo | `AudioStraightDistanceToIgnore` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:29` | `PersonalitySearchSettings` | campo | `SearchBaseTime` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:34` | `PersonalitySearchSettings` | campo | `SearchWaitMultiplier` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:37` | `PersonalitySearchSettings` | campo | `SprintWhileSearchChance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:40` | `PersonalitySearchSettings` | campo | `Sneaky` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:44` | `PersonalitySearchSettings` | campo | `SneakySpeed` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:48` | `PersonalitySearchSettings` | campo | `SneakyPose` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs:51` | `PersonalitySearchSettings` | campo | `SlowAtCorners` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:10` | `PersonalityTalkSettings` | campo | `CanTaunt` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:14` | `PersonalityTalkSettings` | campo | `FrequentTaunt` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:18` | `PersonalityTalkSettings` | campo | `ConstantTaunt` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:21` | `PersonalityTalkSettings` | campo | `CanRespondToEnemyVoice` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:25` | `PersonalityTalkSettings` | campo | `TauntFrequency` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:29` | `PersonalityTalkSettings` | campo | `TauntChance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:33` | `PersonalityTalkSettings` | campo | `TauntMaxDistance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:36` | `PersonalityTalkSettings` | campo | `CanFakeDeathRare` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:39` | `PersonalityTalkSettings` | campo | `FakeDeathChance` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs:42` | `PersonalityTalkSettings` | campo | `CanBegForLife` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:9` | `PersonalityDefaultsClass` | método | `InitDefaults` | public static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:52` | `PersonalityDefaultsClass` | método | `initGigaChad` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:117` | `PersonalityDefaultsClass` | método | `initWreckless` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:186` | `PersonalityDefaultsClass` | método | `initSnappingTurtle` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:252` | `PersonalityDefaultsClass` | método | `initChad` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:319` | `PersonalityDefaultsClass` | método | `initRat` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:393` | `PersonalityDefaultsClass` | método | `initTimmy` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:470` | `PersonalityDefaultsClass` | método | `initCoward` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:526` | `PersonalityDefaultsClass` | método | `initNormal` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:580` | `PersonalityDefaultsClass` | método | `addPMCs` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs:586` | `PersonalityDefaultsClass` | método | `addAllTypes` | private static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:8` | `PersonalityManagerClass` | campo | `PersonalityDictionary` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:10` | `PersonalityManagerClass` | construtor | `PersonalityManagerClass` |  | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:17` | `PersonalityManagerClass` | método | `Init` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:25` | `PersonalityManagerClass` | método | `UpdateDefaults` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:34` | `PersonalityManagerClass` | método | `Update` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:42` | `PersonalityManagerClass` | método | `import` | private | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:58` | `PersonalityManagerClass` | método | `ResetAllToDefaults` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:71` | `PersonalityManagerClass` | método | `ResetToDefault` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:11` | `PersonalitySettingsClass` | construtor | `PersonalitySettingsClass` |  | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:14` | `PersonalitySettingsClass` | propriedade | `PersonalityDescriptions` | public static | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:36` | `PersonalitySettingsClass` | construtor | `PersonalitySettingsClass` |  | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:42` | `PersonalitySettingsClass` | campo | `Name` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:43` | `PersonalitySettingsClass` | campo | `Description` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:45` | `PersonalitySettingsClass` | campo | `Assignment` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:46` | `PersonalitySettingsClass` | campo | `Behavior` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:47` | `PersonalitySettingsClass` | campo | `Difficulty` | public | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:49` | `PersonalitySettingsClass` | método | `Init` | public override | S14b §doc |
| `SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:57` | `PersonalitySettingsClass` | método | `InitList` | public override | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:14` | `SAINPresetClass` | propriedade | `Instance` | public static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:15` | `SAINPresetClass` | propriedade | `Info` | public | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:16` | `SAINPresetClass` | propriedade | `GlobalSettings` | public | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:17` | `SAINPresetClass` | propriedade | `BotSettings` | public | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:18` | `SAINPresetClass` | propriedade | `PersonalityManager` | public | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:19` | `SAINPresetClass` | propriedade | `GearStealthValuesClass` | public | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:21` | `SAINPresetClass` | construtor | `SAINPresetClass` |  | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:32` | `SAINPresetClass` | método | `CopyPreset` | private | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:43` | `SAINPresetClass` | construtor | `SAINPresetClass` |  | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:52` | `SAINPresetClass` | método | `CreateSettings` | private | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:70` | `SAINPresetClass` | método | `Init` | public | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:77` | `SAINPresetClass` | método | `UpdateDefaults` | public | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:84` | `SAINPresetClass` | método | `ExportAll` | public static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:111` | `SAINPresetClass` | método | `ExportDefinition` | private static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:127` | `SAINPresetClass` | método | `ExportGlobalSettings` | private static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:142` | `SAINPresetClass` | método | `ExportPersonalities` | private static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:171` | `SAINPresetClass` | método | `ExportBotSettings` | private static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:189` | `SAINPresetClass` | método | `Export` | public static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:213` | `SAINPresetClass` | método | `Import` | public static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:240` | `SAINPresetClass` | método | `Folders` | public static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:255` | `SAINPresetClass` | método | `LogExportError` | private static | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:263` | `BasePreset` | construtor | `BasePreset` |  | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:269` | `BasePreset` | campo | `Preset` | public readonly | S14b §doc |
| `SAIN/Preset/SAINPresetClass.cs:270` | `BasePreset` | campo | `Info` | public readonly | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:8` | `SAINPresetDefinition` | campo | `Name` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:9` | `SAINPresetDefinition` | campo | `Description` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:10` | `SAINPresetDefinition` | campo | `Creator` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:11` | `SAINPresetDefinition` | campo | `SAINVersion` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:12` | `SAINPresetDefinition` | campo | `SAINPresetVersion` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:13` | `SAINPresetDefinition` | campo | `DateCreated` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:14` | `SAINPresetDefinition` | campo | `BaseSAINDifficulty` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:15` | `SAINPresetDefinition` | campo | `IsCustom` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:16` | `SAINPresetDefinition` | campo | `CanEditName` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:18` | `SAINPresetDefinition` | método | `Clone` | public | S14b §doc |
| `SAIN/Preset/SAINPresetDefinition.cs:33` | `SAINPresetDefinition` | método | `CreateDefaultDefinition` | public static | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:12` | `SettingsGroupBase` | propriedade | `SettingsList` | public | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:14` | `SettingsGroupBase` | método | `InitList` | public virtual | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:22` | `SettingsGroupBase` | método | `Init` | public virtual | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:29` | `SettingsGroupBase` | método | `Update` | public | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:37` | `SettingsGroupBase` | campo | `initialized` | protected | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:39` | `SettingsGroupBase` | método | `CreateDefaults` | public | S14b §doc |
| `SAIN/Preset/SettingsGroupBase.cs:47` | `SettingsGroupBase` | método | `UpdateDefaults` | public | S14b §doc |
