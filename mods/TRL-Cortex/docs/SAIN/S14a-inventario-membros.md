# Inventário — SAIN 4.4.3 — S14a

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **36** · Linhas: **3884**
- Tipos: **45**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs` | 204 | AimSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs` | 70 | BotBrain| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs` | 175 | EBrain, AIBrain| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs` | 28 | CloneSettingsClas| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs` | 54 | AILimitSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs` | 45 | CoverSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs` | 133 | DebugOverlaySettings, DebugGizmoSettings, DebugLogSettings, DebugSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs` | 26 | DoorSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/ExtractSettings.cs` | 10 | ExtractSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs` | 31 | FlashlightSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs` | 65 | GeneralSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs` | 23 | JokeSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs` | 21 | LayerSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs` | 26 | LootingBotsSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/PerformanceSettings.cs` | 13 | PerformanceSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs` | 38 | VanillaBotSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs` | 647 | HearingSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs` | 66 | HitEffectSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ISAINSettings.cs` | 14 | ISAINSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs` | 63 | LocationSettingsClas| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs` | 34 | LightNVGSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs` | 36 | LookSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs` | 56 | NotLookingSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs` | 170 | TimeSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs` | 15 | VisionDistanceSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs` | 40 | ElevationVisionSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs` | 113 | VisionSpeedSettings, PeripheralVisionSettings, ThirdPartySettings, PartsVisibilitySettings, MovementVisibilitySettings, PoseVisibilitySetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs` | 314 | MindSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs` | 117 | MoveSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs` | 351 | PowerCalcSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs` | 34 | SAINSettingsBase<T| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs` | 421 | ShootSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs` | 173 | SquadTalkSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs` | 90 | SteeringSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs` | 81 | TalkSetting| S14a | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs` | 87 | GlobalSettingsClas| S14a | S14a §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:6` | class | `AimSettings` | public | SAINSettingsBase<AimSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:7` | class | `BotBrains` | public |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:5` | enum | `EBrain` | public |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:58` | class | `AIBrains` | public static |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs:6` | class | `CloneSettingsClass` | public static |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:6` | class | `AILimitSettings` | public | SAINSettingsBase<AILimitSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:5` | class | `CoverSettings` | public | SAINSettingsBase<CoverSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:7` | class | `DebugOverlaySettings` | public | SAINSettingsBase<DebugOverlaySettings> | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:21` | class | `DebugGizmoSettings` | public | SAINSettingsBase<DebugGizmoSettings> | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:72` | class | `DebugLogSettings` | public | SAINSettingsBase<DebugLogSettings> | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:114` | class | `DebugSettings` | public | SAINSettingsBase<DebugSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:5` | class | `DoorSettings` | public | SAINSettingsBase<DoorSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/ExtractSettings.cs:5` | class | `ExtractSettings` | public | SAINSettingsBase<ExtractSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:5` | class | `FlashlightSettings` | public | SAINSettingsBase<FlashlightSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:6` | class | `GeneralSettings` | public | SAINSettingsBase<GeneralSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:5` | class | `JokeSettings` | public | SAINSettingsBase<JokeSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:5` | class | `LayerSettings` | public | SAINSettingsBase<LayerSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:5` | class | `LootingBotsSettings` | public | SAINSettingsBase<LootingBotsSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/PerformanceSettings.cs:5` | class | `PerformanceSettings` | public | SAINSettingsBase<PerformanceSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:5` | class | `VanillaBotSettings` | public | SAINSettingsBase<VanillaBotSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:24` | class | `HearingSettings` | public | SAINSettingsBase<HearingSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:6` | class | `HitEffectSettings` | public | SAINSettingsBase<HitEffectSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ISAINSettings.cs:5` | interface | `ISAINSettings` | public |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:9` | class | `LocationSettingsClass` | public | SAINSettingsBase<LocationSettingsClass>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:5` | class | `LightNVGSettings` | public | SAINSettingsBase<LightNVGSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:6` | class | `LookSettings` | public | SAINSettingsBase<LookSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:5` | class | `NotLookingSettings` | public | SAINSettingsBase<NotLookingSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:5` | class | `TimeSettings` | public | SAINSettingsBase<TimeSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs:5` | class | `VisionDistanceSettings` | public | SAINSettingsBase<VisionDistanceSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:5` | class | `ElevationVisionSettings` | public | SAINSettingsBase<ElevationVisionSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:6` | class | `VisionSpeedSettings` | public | SAINSettingsBase<VisionSpeedSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:32` | class | `PeripheralVisionSettings` | public | SAINSettingsBase<PeripheralVisionSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:49` | class | `ThirdPartySettings` | public | SAINSettingsBase<ThirdPartySettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:66` | class | `PartsVisibilitySettings` | public | SAINSettingsBase<PartsVisibilitySettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:83` | class | `MovementVisibilitySettings` | public | SAINSettingsBase<MovementVisibilitySettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:100` | class | `PoseVisibilitySettings` | public | SAINSettingsBase<PoseVisibilitySettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:11` | class | `MindSettings` | public | SAINSettingsBase<MindSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:6` | class | `MoveSettings` | public | SAINSettingsBase<MoveSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:11` | class | `PowerCalcSettings` | public | SAINSettingsBase<PowerCalcSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:8` | class | `SAINSettingsBase<T>` | public abstract | ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:8` | class | `ShootSettings` | public | SAINSettingsBase<ShootSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:6` | class | `SquadTalkSettings` | public | SAINSettingsBase<SquadTalkSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:7` | class | `SteeringSettings` | public | SAINSettingsBase<SteeringSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:6` | class | `TalkSettings` | public | SAINSettingsBase<TalkSettings>, ISAINSettings | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:10` | class | `GlobalSettingsClass` | public | SettingsGroupBase<GlobalSettingsClass> | S14a §doc |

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
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:9` | `AimSettings` | campo | `HitEffects` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:16` | `AimSettings` | campo | `AimCenterMassGlobal` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:22` | `AimSettings` | campo | `EnemyVelocityMaxBuff` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:30` | `AimSettings` | campo | `EnemyVelocityMaxDebuff` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:38` | `AimSettings` | campo | `EnemySprintingScatterMulti` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:45` | `AimSettings` | campo | `ScatterMulti_PoseLevel` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:52` | `AimSettings` | campo | `ScatterMulti_Prone` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:61` | `AimSettings` | campo | `ScatterMulti_PartVis` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:70` | `AimSettings` | campo | `OpticFarMulti` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:79` | `AimSettings` | campo | `OpticFarDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:88` | `AimSettings` | campo | `OpticCloseMulti` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:98` | `AimSettings` | campo | `OpticCloseDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:107` | `AimSettings` | campo | `RedDotFarMulti` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:117` | `AimSettings` | campo | `RedDotFarDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:126` | `AimSettings` | campo | `RedDotCloseMulti` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:136` | `AimSettings` | campo | `RedDotCloseDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:145` | `AimSettings` | campo | `IronSightFarMulti` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:155` | `AimSettings` | campo | `IronSightScaleDistanceStart` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:165` | `AimSettings` | campo | `IronSightScaleDistanceEnd` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:176` | `AimSettings` | campo | `CenterMassVal` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:184` | `AimSettings` | campo | `MinAimTime` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:191` | `AimSettings` | campo | `FasterCQBReactionsGlobal` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:197` | `AimSettings` | campo | `AimDownSightsAimTimeMultiplier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/AimSettings.cs:199` | `AimSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:9` | `BotBrains` | método | `Parse` | public static | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:14` | `BotBrains` | método | `Parse` | public static | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:23` | `BotBrains` | campo | `AllBrains` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:25` | `BotBrains` | campo | `AllBrainsList` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:27` | `BotBrains` | campo | `Bosses` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:45` | `BotBrains` | campo | `Followers` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:67` | `BotBrains` | campo | `Goons` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs:69` | `BotBrains` | campo | `Special` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:60` | `AIBrains` | campo | `_allowedPlayerScavBrains` | private static | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:110` | `AIBrains` | campo | `_allowedPMCBrains` | private static | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:126` | `AIBrains` | campo | `_allowedScavBrains` | private static | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:128` | `AIBrains` | campo | `PMCs` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:130` | `AIBrains` | campo | `Scavs` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:132` | `AIBrains` | campo | `Goons` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:134` | `AIBrains` | campo | `Others` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:136` | `AIBrains` | campo | `Bosses` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs:155` | `AIBrains` | campo | `Followers` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs:8` | `CloneSettingsClass` | método | `CopyFields` | public static | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:12` | `AILimitSettings` | campo | `LimitAIvsAIGlobal` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:16` | `AILimitSettings` | campo | `AILimitUpdateFrequency` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:24` | `AILimitSettings` | campo | `AILimitRanges` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:33` | `AILimitSettings` | campo | `LimitAIvsAIVision` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:36` | `AILimitSettings` | campo | `MaxVisionRanges` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:45` | `AILimitSettings` | campo | `LimitAIvsAIHearing` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:48` | `AILimitSettings` | campo | `MaxHearingRanges` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:9` | `CoverSettings` | campo | `MaxCoverPathLength` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:13` | `CoverSettings` | campo | `ShiftCoverChangeDecisionTime` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:17` | `CoverSettings` | campo | `ShiftCoverTimeSinceSeen` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:21` | `CoverSettings` | campo | `ShiftCoverTimeSinceEnemyCreated` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:25` | `CoverSettings` | campo | `ShiftCoverNoEnemyResetTime` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:29` | `CoverSettings` | campo | `ShiftCoverNewCoverTime` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:33` | `CoverSettings` | campo | `ShiftCoverResetTime` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:37` | `CoverSettings` | campo | `CoverMinHeight` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:41` | `CoverSettings` | campo | `CoverMinEnemyDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs:44` | `CoverSettings` | campo | `DebugCoverFinder` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:9` | `DebugOverlaySettings` | campo | `Overlay_Info` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:10` | `DebugOverlaySettings` | campo | `Overlay_Info_Expanded` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:11` | `DebugOverlaySettings` | campo | `Overlay_Search` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:12` | `DebugOverlaySettings` | campo | `Overlay_EnemyLists` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:13` | `DebugOverlaySettings` | campo | `Overlay_EnemyInfo` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:14` | `DebugOverlaySettings` | campo | `Overlay_EnemyInfo_Expanded` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:15` | `DebugOverlaySettings` | campo | `Overlay_Decisions` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:16` | `DebugOverlaySettings` | campo | `OverLay_AimInfo` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:17` | `DebugOverlaySettings` | campo | `OverLay_AlwaysShowClosestHumanInfo` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:18` | `DebugOverlaySettings` | campo | `OverLay_AlwaysShowMainPlayerInfo` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:24` | `DebugGizmoSettings` | campo | `DrawDebugGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:27` | `DebugGizmoSettings` | campo | `DrawTransformGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:30` | `DebugGizmoSettings` | campo | `DrawNavMeshSamplingGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:33` | `DebugGizmoSettings` | campo | `DrawLineOfSightGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:36` | `DebugGizmoSettings` | campo | `DrawLightGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:39` | `DebugGizmoSettings` | campo | `DrawDoorLinks` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:42` | `DebugGizmoSettings` | campo | `DebugDrawRecoilGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:45` | `DebugGizmoSettings` | campo | `DebugDrawAimGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:48` | `DebugGizmoSettings` | campo | `DebugDrawBlindCorner` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:52` | `DebugGizmoSettings` | campo | `DebugDrawProjectionPoints` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:55` | `DebugGizmoSettings` | campo | `DebugSearchGizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:60` | `DebugGizmoSettings` | campo | `DebugDrawSafePaths` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:65` | `DebugGizmoSettings` | campo | `DebugEnablePathTester` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:69` | `DebugGizmoSettings` | campo | `DebugMovementPlan` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:75` | `DebugLogSettings` | campo | `GlobalDebugMode` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:79` | `DebugLogSettings` | campo | `GlobalProfilingToggle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:82` | `DebugLogSettings` | campo | `ForceBotsToRunAround` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:85` | `DebugLogSettings` | campo | `ForceBotsToTryCrawl` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:88` | `DebugLogSettings` | campo | `TestGrenadeThrow` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:91` | `DebugLogSettings` | campo | `DrawDebugLabels` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:94` | `DebugLogSettings` | campo | `DebugExternal` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:97` | `DebugLogSettings` | campo | `DebugRecoilCalculations` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:100` | `DebugLogSettings` | campo | `DebugAimCalculations` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:103` | `DebugLogSettings` | campo | `DebugHearing` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:106` | `DebugLogSettings` | campo | `DebugExtract` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:111` | `DebugLogSettings` | campo | `CollectBotLayerBrainInfo` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:116` | `DebugSettings` | construtor | `DebugSettings` |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:121` | `DebugSettings` | propriedade | `Instance` | public static | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:123` | `DebugSettings` | campo | `Logs` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:124` | `DebugSettings` | campo | `Gizmos` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:125` | `DebugSettings` | campo | `Overlay` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs:127` | `DebugSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:15` | `DoorSettings` | campo | `NoDoorAnimations` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:21` | `DoorSettings` | campo | `InvertDoors` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs:25` | `DoorSettings` | campo | `DisableAllDoors` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/ExtractSettings.cs:9` | `ExtractSettings` | campo | `SAIN_EXTRACT_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:8` | `FlashlightSettings` | campo | `DazzleEffectiveness` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:11` | `FlashlightSettings` | campo | `MaxDazzleRange` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:13` | `FlashlightSettings` | campo | `AllowLightOnForDarkBuildings` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:15` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyPMC` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:17` | `FlashlightSettings` | campo | `TurnLightOffNoEnemySCAV` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:19` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyGOONS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:21` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyBOSS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:23` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyFOLLOWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:25` | `FlashlightSettings` | campo | `TurnLightOffNoEnemyRAIDERROGUE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:28` | `FlashlightSettings` | campo | `DebugFlash` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs:30` | `FlashlightSettings` | campo | `SillyMode` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:9` | `GeneralSettings` | campo | `BotsUseGrenades` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:13` | `GeneralSettings` | campo | `BotVsBotGrenade` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:19` | `GeneralSettings` | campo | `BOT_INERTIA_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:25` | `GeneralSettings` | campo | `VanillaBots` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:27` | `GeneralSettings` | campo | `Performance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:29` | `GeneralSettings` | campo | `AILimit` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:31` | `GeneralSettings` | campo | `Cover` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:33` | `GeneralSettings` | campo | `Doors` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:35` | `GeneralSettings` | campo | `Extract` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:37` | `GeneralSettings` | campo | `Flashlight` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:41` | `GeneralSettings` | campo | `LootingBots` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:43` | `GeneralSettings` | campo | `Jokes` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:45` | `GeneralSettings` | campo | `Debug` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:48` | `GeneralSettings` | campo | `Layers` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs:50` | `GeneralSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:11` | `JokeSettings` | campo | `RandomCheaters` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:16` | `JokeSettings` | campo | `RandomCheaterChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs:22` | `JokeSettings` | campo | `EnableKhorovodPMCs` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:10` | `LayerSettings` | campo | `SAINCombatSquadLayerPriority` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:15` | `LayerSettings` | campo | `SAINExtractLayerPriority` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs:20` | `LayerSettings` | campo | `SAINCombatSoloLayerPriority` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:8` | `LootingBotsSettings` | campo | `ExtractFromLoot` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:12` | `LootingBotsSettings` | campo | `MinLootValPMC` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:16` | `LootingBotsSettings` | campo | `MinLootValSCAV` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:20` | `LootingBotsSettings` | campo | `MinLootValOther` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs:25` | `LootingBotsSettings` | campo | `MinLootValException` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/PerformanceSettings.cs:12` | `PerformanceSettings` | campo | `PerformanceMode` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:11` | `VanillaBotSettings` | campo | `VanillaScavs` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:15` | `VanillaBotSettings` | campo | `VanillaBosses` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:19` | `VanillaBotSettings` | campo | `VanillaFollowers` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:25` | `VanillaBotSettings` | campo | `VanillaGoons` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:29` | `VanillaBotSettings` | campo | `VanillaBloodHounds` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:33` | `VanillaBotSettings` | campo | `VanillaRogues` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs:37` | `VanillaBotSettings` | campo | `VanillaCultists` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:7` | `None` | método | `HearingDelaySettings` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:16` | `None` | campo | `AtPeace` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:17` | `None` | campo | `ActiveEnemy` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:18` | `None` | campo | `OtherEnemy_Known` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:19` | `None` | campo | `OtherEnemy_Unknown` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:20` | `None` | campo | `RandomizationMin` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:21` | `None` | campo | `RandomizationMax` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:26` | `HearingSettings` | construtor | `HearingSettings` |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:35` | `HearingSettings` | campo | `defaultDispersion` | const | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:73` | `HearingSettings` | campo | `defaultDistance` | const | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:81` | `HearingSettings` | campo | `DOOR_OPEN_SOUND_RANGE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:87` | `HearingSettings` | campo | `DOOR_KICK_SOUND_RANGE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:93` | `HearingSettings` | campo | `JUMP_SOUND_RANGE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:97` | `HearingSettings` | campo | `JUMP_SOUND_INTERVAL` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:105` | `HearingSettings` | campo | `RAIN_SOUND_COEF_OUTSIDE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:113` | `HearingSettings` | campo | `RAIN_SOUND_COEF_INSIDE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:122` | `HearingSettings` | campo | `MaxFootstepAudioDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:131` | `HearingSettings` | campo | `MaxFootstepAudioDistanceNoHeadphones` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:139` | `HearingSettings` | campo | `HEAR_DISPERSION_VALUES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:148` | `HearingSettings` | campo | `HEAR_DISPERSION_VALUES_Defaults` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:158` | `HearingSettings` | campo | `HEAR_DISPERSION_BULLET_FELT_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:167` | `HearingSettings` | campo | `HEAR_DISPERSION_MIN` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:177` | `HearingSettings` | campo | `HEAR_DISPERSION_MIN_DISTANCE_THRESH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:184` | `HearingSettings` | campo | `HEAR_DISPERSION_MAX_DISPERSION` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:191` | `HearingSettings` | campo | `HEAR_DISPERSION_ANGLE_MULTI_MAX` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:198` | `HearingSettings` | campo | `HEAR_DISPERSION_ANGLE_MULTI_MIN` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:205` | `HearingSettings` | campo | `BUNKER_REDUCTION_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:212` | `HearingSettings` | campo | `BUNKER_ELEV_DIFF_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:219` | `HearingSettings` | campo | `GUNSHOT_OCCLUSION_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:226` | `HearingSettings` | campo | `GUNSHOT_OCCLUSION_MOD_SUPP` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:233` | `HearingSettings` | campo | `FOOTSTEP_OCCLUSION_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:240` | `HearingSettings` | campo | `FOOTSTEP_OCCLUSION_MOD_SPRINT` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:247` | `HearingSettings` | campo | `OTHER_OCCLUSION_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:254` | `HearingSettings` | campo | `GUNSHOT_ENVIR_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:261` | `HearingSettings` | campo | `FOOTSTEP_ENVIR_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:268` | `HearingSettings` | campo | `MIN_ENVIRONMENT_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:274` | `HearingSettings` | campo | `HEAR_MODIFIER_NO_EARS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:280` | `HearingSettings` | campo | `HEAR_MODIFIER_HEAVY_HELMET` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:286` | `HearingSettings` | campo | `HEAR_MODIFIER_DYING` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:293` | `HearingSettings` | campo | `HEAR_MODIFIER_SPRINT` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:300` | `HearingSettings` | campo | `HEAR_MODIFIER_HEAVYBREATH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:307` | `HearingSettings` | campo | `HEAR_MODIFIER_MIN_CLAMP` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:314` | `HearingSettings` | campo | `HEAR_MODIFIER_MAX_CLAMP` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:321` | `HearingSettings` | campo | `HEAR_MODIFIER_MAX_AFFECT_DIST` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:328` | `HearingSettings` | campo | `HEAR_CHANCE_MIN_DIST` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:335` | `HearingSettings` | campo | `HEAR_CHANCE_MIN_DIST_HEADPHONES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:344` | `HearingSettings` | campo | `HEAR_CHANCE_MIDRANGE_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:351` | `HearingSettings` | campo | `HEAR_CHANCE_MIDRANGE_MINCHANCE_HEADPHONES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:358` | `HearingSettings` | campo | `HEAR_CHANCE_LONGRANGE_MINCHANCE_HEADPHONES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:365` | `HearingSettings` | campo | `HEAR_CHANCE_NOTMOVING_VELOCITY` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:372` | `HearingSettings` | campo | `HEAR_CHANCE_NOTMOVING_MINCHANCE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:378` | `HearingSettings` | campo | `HEAR_CHANCE_NOTMOVING_MINCHANCE_HEADPHONES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:385` | `HearingSettings` | campo | `HEAR_CHANCE_HEADPHONES_OTHERSOUNDS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:394` | `HearingSettings` | campo | `HEAR_CHANCE_CURRENTENEMY_MINCHANCE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:403` | `HearingSettings` | campo | `HEAR_CHANCE_CURRENTENEMY_MINCHANCE_HEADPHONES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:409` | `HearingSettings` | campo | `BaseSoundRange_Looting` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:415` | `HearingSettings` | campo | `BaseSoundRange_MovementTurnSkid` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:421` | `HearingSettings` | campo | `BaseSoundRange_GrenadePinDraw` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:427` | `HearingSettings` | campo | `BaseSoundRange_Footstep` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:433` | `HearingSettings` | campo | `BaseSoundRange_Sprint` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:439` | `HearingSettings` | campo | `BaseSoundRange_Jump` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:445` | `HearingSettings` | campo | `BaseSoundRange_Prone` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:451` | `HearingSettings` | campo | `BaseSoundRange_Healing` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:457` | `HearingSettings` | campo | `BaseSoundRange_Reload` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:463` | `HearingSettings` | campo | `BaseSoundRange_Surgery` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:469` | `HearingSettings` | campo | `BaseSoundRange_DryFire` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:475` | `HearingSettings` | campo | `MaxSoundRange_FallLanding` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:481` | `HearingSettings` | campo | `BaseSoundRange_AimingandGearRattle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:487` | `HearingSettings` | campo | `BaseSoundRange_EatDrink` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:492` | `HearingSettings` | campo | `MaxRangeToReportEnemyActionNoHeadset` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:497` | `HearingSettings` | campo | `BaseHearingDelaySettings` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:504` | `HearingSettings` | campo | `HEARINGDELAY_SETTINGS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:511` | `HearingSettings` | método | `GetDelaySettings` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:523` | `HearingSettings` | campo | `GunshotAudioMultiplier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:528` | `HearingSettings` | campo | `FootstepAudioMultiplier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:534` | `HearingSettings` | campo | `SuppressorModifier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:540` | `HearingSettings` | campo | `SubsonicModifier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:548` | `HearingSettings` | campo | `HearingDistances` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:585` | `HearingSettings` | campo | `HearingDistancesDefaults` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:620` | `HearingSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:629` | `HearingSettings` | campo | `_dispersion_descr` | private const | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs:642` | `HearingSettings` | campo | `_hear_angle_descr` | private const | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:10` | `HitEffectSettings` | campo | `HIT_REACTION_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:15` | `HitEffectSettings` | campo | `DAMAGE_MANUAL_MODIFIER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:23` | `HitEffectSettings` | campo | `USE_HIT_POINT_DIRECTION` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:27` | `HitEffectSettings` | campo | `HIT_POINT_DIRECTION_BASE_DISTANCE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:33` | `HitEffectSettings` | campo | `DAMAGE_BASE_MIN_ANGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:39` | `HitEffectSettings` | campo | `DAMAGE_BASE_MAX_ANGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:48` | `HitEffectSettings` | campo | `DAMAGE_RECEIVED_BASELINE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:54` | `HitEffectSettings` | campo | `DAMAGE_MIN_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:60` | `HitEffectSettings` | campo | `DAMAGE_MAX_MOD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:62` | `HitEffectSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:12` | `LocationSettingsClass` | construtor | `LocationSettingsClass` |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:17` | `LocationSettingsClass` | método | `addNewLocations` | private | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:34` | `LocationSettingsClass` | método | `Current` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:57` | `LocationSettingsClass` | campo | `LocationSettings` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:59` | `LocationSettingsClass` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:11` | `LightNVGSettings` | campo | `LightOnRatio` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:19` | `LightNVGSettings` | campo | `LightOffRatio` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:25` | `LightNVGSettings` | campo | `NightVisionOnRatio` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs:33` | `LightNVGSettings` | campo | `NightVisionOffRatio` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:10` | `LookSettings` | campo | `VisionSpeed` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:14` | `LookSettings` | campo | `VisionDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:18` | `LookSettings` | campo | `Time` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:22` | `LookSettings` | campo | `Light` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:26` | `LookSettings` | campo | `NotLooking` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs:28` | `LookSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:14` | `NotLookingSettings` | campo | `NotLookingToggle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:25` | `NotLookingSettings` | campo | `NotLookingTimeLimit` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:33` | `NotLookingSettings` | campo | `NotLookingAngle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:43` | `NotLookingSettings` | campo | `NotLookingVisionSpeedModifier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs:55` | `NotLookingSettings` | campo | `NotLookingAccuracyAmount` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:15` | `TimeSettings` | campo | `NightTimeVisionModifier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:25` | `TimeSettings` | campo | `NightTimeVisionModifierSnow` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:33` | `TimeSettings` | campo | `TIME_GAIN_SIGHT_SCALE_MAX` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:40` | `TimeSettings` | campo | `VISION_WEATHER_MIN_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:47` | `TimeSettings` | campo | `VISION_WEATHER_MIN_DIST_METERS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:56` | `TimeSettings` | campo | `VISION_WEATHER_FOG_MAXCOEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:63` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_SRINKLE_THRESH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:70` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_SRINKLE_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:77` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_LIGHT_THRESH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:84` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_LIGHT_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:91` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_NORMAL_THRESH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:98` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_NORMAL_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:105` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_HEAVY_THRESH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:112` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_HEAVY_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:119` | `TimeSettings` | campo | `VISION_WEATHER_RAIN_DOWNPOUR_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:126` | `TimeSettings` | campo | `VISION_WEATHER_NOCLOUDS_THRESH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:135` | `TimeSettings` | campo | `VISION_WEATHER_CLOUDY_THRESH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:142` | `TimeSettings` | campo | `VISION_WEATHER_CLOUDY_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:149` | `TimeSettings` | campo | `VISION_WEATHER_OVERCAST_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:154` | `TimeSettings` | campo | `HourDawnStart` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:159` | `TimeSettings` | campo | `HourDawnEnd` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:164` | `TimeSettings` | campo | `HourDuskStart` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs:169` | `TimeSettings` | campo | `HourDuskEnd` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs:14` | `VisionDistanceSettings` | campo | `MovementDistanceModifier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:7` | `ElevationVisionSettings` | campo | `Enabled` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:15` | `ElevationVisionSettings` | campo | `HighElevationMaxAngle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:23` | `ElevationVisionSettings` | campo | `HighElevationVisionModifier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:31` | `ElevationVisionSettings` | campo | `LowElevationMaxAngle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs:39` | `ElevationVisionSettings` | campo | `LowElevationVisionModifier` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:8` | `VisionSpeedSettings` | campo | `Elevation` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:10` | `VisionSpeedSettings` | campo | `Movement` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:12` | `VisionSpeedSettings` | campo | `PartsVisibility` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:14` | `VisionSpeedSettings` | campo | `Peripheral` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:16` | `VisionSpeedSettings` | campo | `Pose` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:18` | `VisionSpeedSettings` | campo | `ThirdParty` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:20` | `VisionSpeedSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:34` | `PeripheralVisionSettings` | campo | `Description` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:38` | `PeripheralVisionSettings` | campo | `Enabled` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:42` | `PeripheralVisionSettings` | campo | `PERIPHERAL_VISION_START_ANGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:46` | `PeripheralVisionSettings` | campo | `PERIPHERAL_VISION_MAX_REDUCTION_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:51` | `ThirdPartySettings` | campo | `Description` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:55` | `ThirdPartySettings` | campo | `Enabled` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:59` | `ThirdPartySettings` | campo | `THIRDPARTY_VISION_START_ANGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:63` | `ThirdPartySettings` | campo | `THIRDPARTY_VISION_MAX_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:68` | `PartsVisibilitySettings` | campo | `Description` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:72` | `PartsVisibilitySettings` | campo | `Enabled` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:76` | `PartsVisibilitySettings` | campo | `PARTS_VISIBLE_MAX_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:80` | `PartsVisibilitySettings` | campo | `PARTS_VISIBLE_MIN_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:85` | `MovementVisibilitySettings` | campo | `Description` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:88` | `MovementVisibilitySettings` | campo | `Enabled` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:97` | `MovementVisibilitySettings` | campo | `MOVEMENT_VISION_MULTIPLIER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:102` | `PoseVisibilitySettings` | campo | `Description` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:104` | `PoseVisibilitySettings` | campo | `Enabled` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:108` | `PoseVisibilitySettings` | campo | `PRONE_VISION_SPEED_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs:112` | `PoseVisibilitySettings` | campo | `DUCK_VISION_SPEED_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:13` | `MindSettings` | método | `Update` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:17` | `MindSettings` | campo | `TARGET_SUPPRESS_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:22` | `MindSettings` | campo | `ForcePersonality` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:38` | `MindSettings` | campo | `PERS_BOSSES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:61` | `MindSettings` | campo | `GlobalAggression` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:68` | `MindSettings` | campo | `SneakyBots` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:75` | `MindSettings` | campo | `OnlySneakyPersonalitiesSneaky` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:81` | `MindSettings` | campo | `MaximumDistanceToBeSneaky` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:86` | `MindSettings` | campo | `SUPP_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:93` | `MindSettings` | campo | `SUPP_DISTANCE_SCALE_START` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:102` | `MindSettings` | campo | `SUPP_DISTANCE_SCALE_END` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:109` | `MindSettings` | campo | `SUPP_DISTANCE_AMP_DIST` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:116` | `MindSettings` | campo | `SUPP_DISTANCE_AMP_AMOUNT` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:122` | `MindSettings` | campo | `MaxUnderFireDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:130` | `MindSettings` | campo | `SUPPRESSION_STATES` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:192` | `MindSettings` | campo | `SUPP_AMOUNT_MULTI` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:200` | `MindSettings` | campo | `SUPP_STRENGTH_MULTI` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:207` | `MindSettings` | campo | `SUP_DECAY_AMOUNT` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:214` | `MindSettings` | campo | `SUP_DECAY_FREQ` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:221` | `MindSettings` | campo | `SUP_CHECK_FREQ` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:231` | `MindSettings` | campo | `SUPP_AMOUNTS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:268` | `MindSettings` | campo | `SUPP_AMOUNTS_DEFAULT` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:308` | `MindSettings` | campo | `SUPP_MAX_NUM` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MindSettings.cs:310` | `MindSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:11` | `MoveSettings` | campo | `LEAN_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:16` | `MoveSettings` | campo | `LEAN_INCOVER_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:21` | `MoveSettings` | campo | `JUMP_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:26` | `MoveSettings` | campo | `AUTOCROUCH_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:31` | `MoveSettings` | campo | `PRONE_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:36` | `MoveSettings` | campo | `PRONE_SUPPRESS_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:41` | `MoveSettings` | campo | `VAULT_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:46` | `MoveSettings` | campo | `VAULT_UNSTUCK_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:54` | `MoveSettings` | campo | `EditSprintSpeed` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:61` | `MoveSettings` | campo | `BotSprintNotMovingThreshold` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:68` | `MoveSettings` | campo | `BotSprintNotMovingCheckFreq` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:75` | `MoveSettings` | campo | `BOT_NOMOVE_TRYVAULT_TIME` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:82` | `MoveSettings` | campo | `BOT_NOMOVE_TRYJUMP_TIME` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:89` | `MoveSettings` | campo | `BOT_NOMOVE_RECALC_TIME` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:96` | `MoveSettings` | campo | `BotSprintCornerReachDist` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:102` | `MoveSettings` | campo | `BotWalkCornerReachDist` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:111` | `MoveSettings` | campo | `BotSprintCurrentCornerAngleMax` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:113` | `MoveSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:17` | `PowerCalcSettings` | campo | `PMC_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:23` | `PowerCalcSettings` | campo | `SCAV_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:29` | `PowerCalcSettings` | campo | `SHOTGUN_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:35` | `PowerCalcSettings` | campo | `SMG_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:41` | `PowerCalcSettings` | campo | `ASSAULT_CARBINE_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:47` | `PowerCalcSettings` | campo | `ASSAULT_RIFLE_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:53` | `PowerCalcSettings` | campo | `MG_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:59` | `PowerCalcSettings` | campo | `SNIPE_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:65` | `PowerCalcSettings` | campo | `MARKSMAN_RIFLE_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:71` | `PowerCalcSettings` | campo | `PISTOL_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:77` | `PowerCalcSettings` | campo | `RED_DOT_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:83` | `PowerCalcSettings` | campo | `OPTIC_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:89` | `PowerCalcSettings` | campo | `SUPPRESSOR_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:95` | `PowerCalcSettings` | campo | `ARMOR_CLASS_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:104` | `PowerCalcSettings` | campo | `ARMOR_CLASS_COEF_REALISM` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:110` | `PowerCalcSettings` | campo | `HELMET_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:116` | `PowerCalcSettings` | campo | `HELMET_HEAVY_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:122` | `PowerCalcSettings` | campo | `FACESHIELD_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:128` | `PowerCalcSettings` | campo | `EARPRO_POWER` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:130` | `PowerCalcSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:135` | `PowerCalcSettings` | método | `CalcPower` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:160` | `PowerCalcSettings` | método | `RolePower` | private | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:173` | `PowerCalcSettings` | método | `WeaponPower` | private | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:237` | `PowerCalcSettings` | método | `ArmorPower` | private | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:309` | `PowerCalcSettings` | método | `FindHighestArmorClass` | private | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:337` | `PowerCalcSettings` | campo | `armorComponents` | private static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:340` | `PowerCalcSettings` | campo | `_PMCS` | private static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs:343` | `PowerCalcSettings` | campo | `_SCAVS` | private static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:10` | `SAINSettingsBase` | método | `Update` | public virtual | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:12` | `SAINSettingsBase` | método | `Apply` | public virtual | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:14` | `SAINSettingsBase` | método | `GetDefaults` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:19` | `SAINSettingsBase` | método | `CreateDefault` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:24` | `SAINSettingsBase` | método | `UpdateDefaults` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:31` | `SAINSettingsBase` | campo | `Defaults` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:33` | `SAINSettingsBase` | método | `Init` | public virtual | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:13` | `ShootSettings` | campo | `MIN_FIRE_RATE_INTERVAL` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:18` | `ShootSettings` | campo | `MAX_FIRE_RATE_INTERVAL` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:24` | `ShootSettings` | campo | `MAX_FIRE_RATE_COEF_FULLAUTO` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:32` | `ShootSettings` | campo | `FIRERATE_RANDOMIZATION_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:37` | `ShootSettings` | campo | `ONLY_SEMIAUTO_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:43` | `ShootSettings` | campo | `BOT_RECOIL_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:50` | `ShootSettings` | campo | `BOT_RECOIL_ADD` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:57` | `ShootSettings` | campo | `BOT_RECOIL_DECAY_COEF` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:68` | `ShootSettings` | campo | `BOT_RECOIL_BASELINE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:77` | `ShootSettings` | campo | `BOT_RECOIL_BASELINE_REALISM` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:91` | `ShootSettings` | campo | `AmmoCaliberShootability` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:128` | `ShootSettings` | campo | `AmmoCaliberShootabilityDefaults` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:171` | `ShootSettings` | campo | `AmmoCaliberFullAutoMaxDistances` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:208` | `ShootSettings` | campo | `AmmoCaliberFullAutoMaxDistancesDefaults` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:255` | `ShootSettings` | campo | `WeaponClassShootability` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:272` | `ShootSettings` | campo | `WeaponClassShootabilityDefaults` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:300` | `ShootSettings` | campo | `WeaponPerMeter` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:317` | `ShootSettings` | campo | `WeaponPerMeterDefaults` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:341` | `ShootSettings` | campo | `EngagementDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:358` | `ShootSettings` | campo | `EngagementDistanceDefaults` | public static readonly | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:375` | `ShootSettings` | campo | `Shootability` | private const | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:378` | `ShootSettings` | campo | `Scaling` | private const | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:385` | `ShootSettings` | campo | `WeaponClassScaling` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:391` | `ShootSettings` | campo | `RecoilScaling` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:397` | `ShootSettings` | campo | `ErgoScaling` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:403` | `ShootSettings` | campo | `AmmoCaliberScaling` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:409` | `ShootSettings` | campo | `WeaponProficiencyScaling` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:415` | `ShootSettings` | campo | `DifficultyScaling` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs:417` | `ShootSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:11` | `SquadTalkSettings` | campo | `_reportReloadingChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:16` | `SquadTalkSettings` | campo | `_reportReloadingFreq` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:21` | `SquadTalkSettings` | campo | `_reportLostVisualChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:26` | `SquadTalkSettings` | campo | `_reportRatChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:31` | `SquadTalkSettings` | campo | `_reportRatTimeSinceSeen` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:36` | `SquadTalkSettings` | campo | `_reportEnemyConversationChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:41` | `SquadTalkSettings` | campo | `_reportEnemyMaxDist` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:46` | `SquadTalkSettings` | campo | `_reportEnemyHealthChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:51` | `SquadTalkSettings` | campo | `_reportEnemyHealthFreq` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:56` | `SquadTalkSettings` | campo | `_reportEnemyKilledChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:63` | `SquadTalkSettings` | campo | `_reportEnemyKilledSquadLeadChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:67` | `SquadTalkSettings` | campo | `_reportEnemyKilledToxicSquadLeader` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:72` | `SquadTalkSettings` | campo | `_friendCloseDist` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:77` | `SquadTalkSettings` | campo | `_reportFriendKilledChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:82` | `SquadTalkSettings` | campo | `_talkRetreatChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:87` | `SquadTalkSettings` | campo | `_talkRetreatFreq` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:90` | `SquadTalkSettings` | campo | `_talkRetreatTrigger` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:93` | `SquadTalkSettings` | campo | `_talkRetreatMask` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:97` | `SquadTalkSettings` | campo | `_talkRetreatGroupDelay` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:102` | `SquadTalkSettings` | campo | `_underFireNeedHelpChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:105` | `SquadTalkSettings` | campo | `_underFireNeedHelpTrigger` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:108` | `SquadTalkSettings` | campo | `_underFireNeedHelpMask` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:112` | `SquadTalkSettings` | campo | `_underFireNeedHelpGroupDelay` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:117` | `SquadTalkSettings` | campo | `_underFireNeedHelpFreq` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:122` | `SquadTalkSettings` | campo | `_enemyNeedHelpChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:127` | `SquadTalkSettings` | campo | `_hearNoiseChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:132` | `SquadTalkSettings` | campo | `_hearNoiseMaxDist` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:137` | `SquadTalkSettings` | campo | `_hearNoiseFreq` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:142` | `SquadTalkSettings` | campo | `_enemyLocationTalkChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:147` | `SquadTalkSettings` | campo | `_enemyLocationTalkTimeSinceSeen` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:152` | `SquadTalkSettings` | campo | `_enemyLocationTalkFreq` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:157` | `SquadTalkSettings` | campo | `_enemyLocationBehindAngle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:162` | `SquadTalkSettings` | campo | `_enemyLocationSideAngle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:167` | `SquadTalkSettings` | campo | `_enemyLocationFrontAngle` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs:169` | `SquadTalkSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:14` | `SteeringSettings` | campo | `MaxPathLengthPathVision` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:17` | `SteeringSettings` | campo | `characterHeight` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:20` | `SteeringSettings` | campo | `startHeight` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:27` | `SteeringSettings` | campo | `GeneratePointStackHeight` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:33` | `SteeringSettings` | campo | `DistanceBetweenPoints` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:37` | `SteeringSettings` | campo | `RANDOMSWAY_TOGGLE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:42` | `SteeringSettings` | campo | `RANDOMSWAY_CIRCLE_RADIUS` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:47` | `SteeringSettings` | campo | `RANDOMSWAY_LOOP_DURATION` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:52` | `SteeringSettings` | campo | `RANDOMSWAY_CIRCLE_SCALE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:56` | `SteeringSettings` | campo | `MIN_STEERING_PITCH` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:64` | `SteeringSettings` | campo | `STEER_LASTSEEN_TO_LASTKNOWN_DISTANCE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:68` | `SteeringSettings` | campo | `SMOOTHING_BY_STATE` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:80` | `SteeringSettings` | campo | `ConvergenceBoost` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:84` | `SteeringSettings` | campo | `PathVisionMinCommandsPerJob` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs:86` | `SteeringSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:11` | `TalkSettings` | campo | `TalkativeScavs` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:16` | `TalkSettings` | campo | `TalkativePMCs` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:21` | `TalkSettings` | campo | `TalkativeRaidersRogues` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:26` | `TalkSettings` | campo | `TalkativeBosses` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:31` | `TalkSettings` | campo | `TalkativeGoons` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:37` | `TalkSettings` | campo | `FriendlyReponseChance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:43` | `TalkSettings` | campo | `FriendlyReponseChanceAI` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:48` | `TalkSettings` | campo | `FriendlyReponseDistance` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:53` | `TalkSettings` | campo | `FriendlyReponseDistanceAI` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:59` | `TalkSettings` | campo | `FriendlyResponseFrequencyLimit` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:64` | `TalkSettings` | campo | `FriendlyResponseMinRandomDelay` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:69` | `TalkSettings` | campo | `FriendlyResponseMaxRandomDelay` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:75` | `TalkSettings` | campo | `DisableBotTalkPatching` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs:77` | `TalkSettings` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:14` | `GlobalSettingsClass` | campo | `Instance` | public static | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:16` | `GlobalSettingsClass` | construtor | `GlobalSettingsClass` |  | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:21` | `GlobalSettingsClass` | método | `ImportGlobalSettings` | public static | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:34` | `GlobalSettingsClass` | método | `Init` | public override | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:41` | `GlobalSettingsClass` | campo | `Difficulty` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:43` | `GlobalSettingsClass` | campo | `General` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:45` | `GlobalSettingsClass` | campo | `Aiming` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:47` | `GlobalSettingsClass` | campo | `Hearing` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:49` | `GlobalSettingsClass` | campo | `Location` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:51` | `GlobalSettingsClass` | campo | `Look` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:53` | `GlobalSettingsClass` | campo | `Mind` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:55` | `GlobalSettingsClass` | campo | `Move` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:57` | `GlobalSettingsClass` | campo | `Steering` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:59` | `GlobalSettingsClass` | campo | `Shoot` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:61` | `GlobalSettingsClass` | campo | `Talk` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:64` | `GlobalSettingsClass` | campo | `SquadTalk` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:67` | `GlobalSettingsClass` | campo | `PowerCalc` | public | S14a §doc |
| `SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:69` | `GlobalSettingsClass` | método | `InitList` | public override | S14a §doc |
