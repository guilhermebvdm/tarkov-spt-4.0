# Inventário — SAIN 4.4.3 — S04

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **23** · Linhas: **3608**
- Tipos: **39**
- Ocorrências de patch (atributos + alvos): **28**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs` | 82 | EnemyAnglesClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs` | 616 | EnemyGainSightClass, SeenSpeedChec| S04 | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs` | 128 | EnemyPartDataClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs` | 57 | EnemyPartsClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs` | 174 | EnemyVisionClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs` | 155 | EnemyVisionDistanceClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs` | 30 | RaycastResul| S04 | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs` | 159 | FlashLightDazzleClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs` | 84 | SAINBotLookClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs` | 40 | SAINBotSpaceAwarenes| S04 | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs` | 119 | SAINFriendlyFireClas| S04 | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs` | 89 | SAINVisionClas| S04 | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs` | 200 | BodyPartsClass, PartToBoneType| S04 | S04 §doc |
| `SAIN/Classes/Player/DeviceMode.cs` | 13 | DeviceMod| S04 | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs` | 257 | AIGearModifierClas| S04 | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs` | 178 | SAINEquipmentClas| S04 | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs` | 160 | GearInf| S04 | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs` | 314 | WeaponInfo, EModType, OpticAIConfi| S04 | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs` | 183 | FlashLightClas| S04 | S04 §doc |
| `SAIN/Classes/Player/LightDetectionClass.cs` | 56 | LightDetectionClas| S04 | S04 §doc |
| `SAIN/Classes/Player/PartDictionary.cs` | 6 | PartDictionar| S04 | S04 §doc |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs` | 68 | BodyPartToShootPatc| S04 | S04 §doc |
| `SAIN/Patches/VisionPatches.cs` | 440 | UpdateLightEnablePatch, UpdateLightEnablePatch2, ToggleNightVisionPatch, DisableLookUpdatePatch, GlobalLookSettingsPatch, NoAIESPPatch, BotLightTurnOnPatch, VisionSpeedPatch, WeatherVisionPatch, IsPointInVisibleSectorCallerPatch, IsPointInVisibleSectorPatch, VisionDistancePatch, CheckFlashlightPatc| S04 | S04 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:6` | class | `EnemyAnglesClass` | public |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:8` | class | `EnemyGainSightClass` | public static |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:226` | enum | `SeenSpeedCheck` | private |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:9` | class | `EnemyPartDataClass` | public |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:6` | class | `EnemyPartsClass` | public |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:6` | class | `EnemyVisionClass` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:7` | class | `EnemyVisionDistanceClass` | public | EnemyBase | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:5` | class | `RaycastResult` | public |  | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:9` | class | `FlashLightDazzleClass` | public | BotBase | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:11` | class | `SAINBotLookClass` | public | BotBase | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs:7` | class | `SAINBotSpaceAwareness` | public | BotComponentClassBase | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:7` | class | `SAINFriendlyFireClass` | public | BotComponentClassBase | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:9` | class | `SAINVisionClass` | public | BotComponentClassBase | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:9` | class | `BodyPartsClass` | public | PlayerComponentBase | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:140` | class | `PartToBoneTypes` | private static |  | S04 §doc |
| `SAIN/Classes/Player/DeviceMode.cs:6` | enum | `DeviceMode` | public |  | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:9` | class | `AIGearModifierClass` | public | AIDataBase(sAINAIData) | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:10` | class | `SAINEquipmentClass` | public | PlayerComponentBase | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:9` | class | `GearInfo` | public |  | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:12` | class | `WeaponInfo` | public |  | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:295` | enum | `EModType` | public |  | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:304` | class | `OpticAIConfig` | public |  | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:11` | class | `FlashLightClass` | public | PlayerComponentBase(component) | S04 §doc |
| `SAIN/Classes/Player/LightDetectionClass.cs:8` | class | `LightDetectionClass` | public | PlayerComponentBase(component) | S04 §doc |
| `SAIN/Classes/Player/PartDictionary.cs:6` | class | `PartDictionary` | public | Dictionary<EBodyPart, SAINBodyPart> | S04 §doc |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:11` | class | `BodyPartToShootPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:15` | class | `UpdateLightEnablePatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:107` | class | `UpdateLightEnablePatch2` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:132` | class | `ToggleNightVisionPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:178` | class | `DisableLookUpdatePatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:198` | class | `GlobalLookSettingsPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:214` | class | `NoAIESPPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:235` | class | `BotLightTurnOnPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:288` | class | `VisionSpeedPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:312` | class | `WeatherVisionPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:332` | class | `IsPointInVisibleSectorCallerPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:367` | class | `IsPointInVisibleSectorPatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:389` | class | `VisionDistancePatch` | public | ModulePatch | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:410` | class | `CheckFlashlightPatch` | public | ModulePatch | S04 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:30` | `BodyPartToShootPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_8))` | S04 §doc |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:33` | `BodyPartToShootPatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:19` | `UpdateLightEnablePatch` | alvo | `AccessTools.Method(typeof(BotLight), nameof(BotLight.UpdateLightEnable))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:22` | `UpdateLightEnablePatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:111` | `UpdateLightEnablePatch2` | alvo | `AccessTools.Method(typeof(BotLight), nameof(BotLight.method_0))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:114` | `UpdateLightEnablePatch2` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:136` | `ToggleNightVisionPatch` | alvo | `AccessTools.Method(typeof(BotNightVisionData), nameof(BotNightVisionData.method_0))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:139` | `ToggleNightVisionPatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:182` | `DisableLookUpdatePatch` | alvo | `AccessTools.Method(typeof(LookSensor), nameof(LookSensor.Activate))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:185` | `DisableLookUpdatePatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:202` | `GlobalLookSettingsPatch` | alvo | `AccessTools.Method(typeof(BotGlobalLookData), nameof(BotGlobalLookData.Update))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:205` | `GlobalLookSettingsPatch` | atributo | `[PatchPostfix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:218` | `NoAIESPPatch` | alvo | `typeof(BotOwner).GetMethod(` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:227` | `NoAIESPPatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:239` | `BotLightTurnOnPatch` | alvo | `AccessTools.Method(typeof(BotLight), nameof(BotLight.TurnOn))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:242` | `BotLightTurnOnPatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:292` | `VisionSpeedPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_9))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:295` | `VisionSpeedPatch` | atributo | `[PatchPostfix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:316` | `WeatherVisionPatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_11))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:319` | `WeatherVisionPatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:336` | `IsPointInVisibleSectorCallerPatch` | alvo | `AccessTools.Method(typeof(GClass542), nameof(GClass542.method_4))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:339` | `IsPointInVisibleSectorCallerPatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:371` | `IsPointInVisibleSectorPatch` | alvo | `AccessTools.Method(typeof(LookSensor), nameof(LookSensor.IsPointInVisibleSector))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:374` | `IsPointInVisibleSectorPatch` | atributo | `[PatchPrefix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:393` | `VisionDistancePatch` | alvo | `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_4))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:396` | `VisionDistancePatch` | atributo | `[PatchPostfix]` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:414` | `CheckFlashlightPatch` | alvo | `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetLightsState))` | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:417` | `CheckFlashlightPatch` | atributo | `[PatchPostfix]` | S04 §doc |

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
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:8` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:9` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ_AI` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:10` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ_KNOWN` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:11` | `EnemyAnglesClass` | campo | `CALC_ANGLE_FREQ_KNOWN_AI` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:12` | `EnemyAnglesClass` | campo | `CALC_ANGLE_CURRENT_COEF` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:14` | `EnemyAnglesClass` | propriedade | `CanBeSeen` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:15` | `EnemyAnglesClass` | propriedade | `MaxVisionAngle` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:16` | `EnemyAnglesClass` | propriedade | `AngleToEnemy` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:17` | `EnemyAnglesClass` | propriedade | `AngleToEnemyHorizontal` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:18` | `EnemyAnglesClass` | propriedade | `AngleToEnemyHorizontalSigned` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:19` | `EnemyAnglesClass` | propriedade | `AngleToEnemyVertical` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:20` | `EnemyAnglesClass` | propriedade | `AngleToEnemyVerticalSigned` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:22` | `EnemyAnglesClass` | método | `CalcAngles` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:61` | `EnemyAnglesClass` | método | `CalcVerticalAngle` | public static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:73` | `EnemyAnglesClass` | método | `CalcHorizontalAngle` | public static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:81` | `EnemyAnglesClass` | campo | `_calcAngleTime` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:10` | `EnemyGainSightClass` | método | `GetGainSightModifier` | public static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:15` | `EnemyGainSightClass` | campo | `UNDER_FIRE_FROM_ME_COEF` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:17` | `EnemyGainSightClass` | campo | `DIST_SEEN_MIN_COEF` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:18` | `EnemyGainSightClass` | campo | `DIST_SEEN_MIN_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:19` | `EnemyGainSightClass` | campo | `DIST_SEEN_MAX_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:21` | `EnemyGainSightClass` | campo | `DIST_HEARD_MIN_COEF` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:22` | `EnemyGainSightClass` | campo | `DIST_HEARD_MIN_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:23` | `EnemyGainSightClass` | campo | `DIST_HEARD_MAX_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:25` | `EnemyGainSightClass` | campo | `TIME_MAX_DIST_CLAMP` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:26` | `EnemyGainSightClass` | campo | `TIME_MAX_DIST_CLAMP_NVGS` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:27` | `EnemyGainSightClass` | campo | `TIME_MIN_DIST_CLAMP` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:28` | `EnemyGainSightClass` | campo | `TIME_MIN_DIST_CLAMP_NVGS` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:30` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_WHITELIGHT_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:31` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_LASER_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:32` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_NVGS_IR_LASER_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:33` | `EnemyGainSightClass` | campo | `ENEMYLIGHT_NVGS_IR_LIGHT_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:35` | `EnemyGainSightClass` | campo | `PARTS_VISIBLE_MIN_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:36` | `EnemyGainSightClass` | campo | `PARTS_VISIBLE_MAX_PARTS` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:37` | `EnemyGainSightClass` | campo | `PARTS_VISIBLE_MIN_PARTS` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:49` | `EnemyGainSightClass` | campo | `ELEVATION_LASTKNOWN_MAX_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:50` | `EnemyGainSightClass` | campo | `ELEVATION_MIN_ANGLE` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:62` | `EnemyGainSightClass` | campo | `THIRDPARTY_VISION_MAX_DIST_LASTKNOWN` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:74` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_DIRECT_FRONT_ANGLE` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:75` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_DIRECT_FRONT_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:76` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_CLOSE_FRONT_ANGLE` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:77` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_CLOSE_FRONT_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:78` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_CLOSE_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:79` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_CLOSE_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:80` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_VERYCLOSE_DIST` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:81` | `EnemyGainSightClass` | campo | `PERIPHERAL_VISION_SPEED_ENEMY_VERYCLOSE_MOD` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:93` | `EnemyGainSightClass` | campo | `UNKNOWN_ENEMY_HAS_ENEMY_COEF` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:95` | `EnemyGainSightClass` | método | `CalcUnknownMod` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:108` | `EnemyGainSightClass` | método | `CalcModifier` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:180` | `EnemyGainSightClass` | método | `PoseModifier` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:198` | `EnemyGainSightClass` | método | `CalcRepeatSeenCoef` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:233` | `EnemyGainSightClass` | método | `CalcVisionSpeedPositional` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:252` | `EnemyGainSightClass` | método | `CalcTimeModifier` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:303` | `EnemyGainSightClass` | método | `EnemyUsingLight` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:334` | `EnemyGainSightClass` | método | `EnemyInRangeOfLight` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:349` | `EnemyGainSightClass` | método | `CalcWeatherMod` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:390` | `EnemyGainSightClass` | método | `BaseWeatherMod` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:399` | `EnemyGainSightClass` | método | `BaseTimeModifier` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:415` | `EnemyGainSightClass` | método | `CalcPartsMod` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:450` | `EnemyGainSightClass` | método | `GetRatioPartsVisible` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:466` | `EnemyGainSightClass` | método | `CalcMoveModifier` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:475` | `EnemyGainSightClass` | método | `IsLastKnownAtSameElev` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:489` | `EnemyGainSightClass` | método | `CalcElevationModifier` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:526` | `EnemyGainSightClass` | método | `CalcThirdPartyMod` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:577` | `EnemyGainSightClass` | método | `CalcAngleMod` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:11` | `EnemyPartDataClass` | propriedade | `RaycastResults` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:12` | `EnemyPartDataClass` | propriedade | `TimeSeen` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:14` | `EnemyPartDataClass` | propriedade | `CanBeSeen` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:15` | `EnemyPartDataClass` | propriedade | `LineOfSight` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:16` | `EnemyPartDataClass` | propriedade | `CanShoot` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:18` | `EnemyPartDataClass` | campo | `_colliderDictionary` | private readonly | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:20` | `EnemyPartDataClass` | construtor | `EnemyPartDataClass` |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:40` | `EnemyPartDataClass` | método | `Update` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:42` | `EnemyPartDataClass` | campo | `SUCCESS_PERIOD` | const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:66` | `EnemyPartDataClass` | método | `SetLineOfSight` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:71` | `EnemyPartDataClass` | método | `GetRaycast` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:83` | `EnemyPartDataClass` | campo | `BodyPart` | public readonly | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:84` | `EnemyPartDataClass` | campo | `Colliders` | public readonly | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:85` | `EnemyPartDataClass` | campo | `Transform` | public readonly | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:87` | `EnemyPartDataClass` | método | `GetCollider` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:98` | `EnemyPartDataClass` | campo | `_index` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:99` | `EnemyPartDataClass` | campo | `_indexMax` | private readonly | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:101` | `EnemyPartDataClass` | método | `GetCastPoint` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:110` | `EnemyPartDataClass` | método | `GetColliderMinSize` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:8` | `EnemyPartsClass` | construtor | `EnemyPartsClass` |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:14` | `EnemyPartsClass` | propriedade | `CanBeSeen` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:16` | `EnemyPartsClass` | propriedade | `LineOfSight` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:18` | `EnemyPartsClass` | propriedade | `CanShoot` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:20` | `EnemyPartsClass` | propriedade | `Parts` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:22` | `EnemyPartsClass` | propriedade | `PartsArray` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:24` | `EnemyPartsClass` | método | `Update` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:49` | `EnemyPartsClass` | método | `CreatePartDatas` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:8` | `EnemyVisionClass` | campo | `_repeatContactMinSeenTime` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:9` | `EnemyVisionClass` | campo | `_lostContactMinSeenTime` | private const | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:16` | `EnemyVisionClass` | propriedade | `FirstContactOccured` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:17` | `EnemyVisionClass` | propriedade | `ShallReportRepeatContact` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:18` | `EnemyVisionClass` | propriedade | `ShallReportLostVisual` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:19` | `EnemyVisionClass` | propriedade | `IsVisible` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:30` | `EnemyVisionClass` | propriedade | `VisibleStartTime` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:36` | `EnemyVisionClass` | propriedade | `Seen` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:37` | `EnemyVisionClass` | propriedade | `TimeFirstSeen` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:38` | `EnemyVisionClass` | propriedade | `TimeLastSeen` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:39` | `EnemyVisionClass` | propriedade | `LastChangeVisionTime` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:40` | `EnemyVisionClass` | propriedade | `LastGainSightResult` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:42` | `EnemyVisionClass` | propriedade | `Angles` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:43` | `EnemyVisionClass` | propriedade | `EnemyParts` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:45` | `EnemyVisionClass` | método | `AIVisionRangeLimit` | public static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:50` | `EnemyVisionClass` | método | `CheckMaxVisionRangeAI` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:73` | `EnemyVisionClass` | método | `GetMaxVisionRange` | private static | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:84` | `EnemyVisionClass` | método | `TickEnemy` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:92` | `EnemyVisionClass` | método | `OnEnemyKnownChanged` | protected override | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:100` | `EnemyVisionClass` | método | `UpdateVisibleState` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:172` | `EnemyVisionClass` | campo | `_visionDistance` | public readonly | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:173` | `EnemyVisionClass` | campo | `_nextReportLostVisualTime` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:9` | `EnemyVisionDistanceClass` | construtor | `EnemyVisionDistanceClass` |  | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:25` | `EnemyVisionDistanceClass` | método | `IsEnemyAlwaysInVisibleDistance` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:38` | `EnemyVisionDistanceClass` | método | `CalcVisionDistance` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:72` | `EnemyVisionDistanceClass` | método | `CalcMovementMod` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:91` | `EnemyVisionDistanceClass` | método | `CalcAngleMod` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:124` | `EnemyVisionDistanceClass` | método | `CalcGearStealthMod` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:129` | `EnemyVisionDistanceClass` | método | `GetFlare` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:152` | `EnemyVisionDistanceClass` | campo | `_nextCalcTime` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:153` | `EnemyVisionDistanceClass` | campo | `_calcFreq` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:154` | `EnemyVisionDistanceClass` | campo | `_visionDist` | private | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:7` | `RaycastResult` | propriedade | `TimeLastChecked` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:8` | `RaycastResult` | propriedade | `TimeLastSuccess` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:9` | `RaycastResult` | propriedade | `LastRaycastHit` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:10` | `RaycastResult` | propriedade | `LastSuccessBodyPart` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:11` | `RaycastResult` | propriedade | `LastSuccessPoint` | public | S04 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:13` | `RaycastResult` | método | `Update` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:11` | `FlashLightDazzleClass` | campo | `Modifiers` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:13` | `FlashLightDazzleClass` | construtor | `FlashLightDazzleClass` |  | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:16` | `FlashLightDazzleClass` | método | `CheckIfDazzleApplied` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:43` | `FlashLightDazzleClass` | método | `EnemyWithFlashlight` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:72` | `FlashLightDazzleClass` | método | `EnemyWithLaser` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:107` | `FlashLightDazzleClass` | método | `ApplyDazzle` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:118` | `FlashLightDazzleClass` | método | `FlashlightVisionCheck` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:124` | `FlashLightDazzleClass` | método | `LaserVisionCheck` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:130` | `FlashLightDazzleClass` | método | `EnemyLookAtMe` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:138` | `FlashLightDazzleClass` | método | `GetDazzleModifier` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:13` | `SAINBotLookClass` | construtor | `SAINBotLookClass` |  | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:19` | `SAINBotLookClass` | campo | `LookData` | public readonly | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:23` | `SAINBotLookClass` | método | `UpdateLook` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:35` | `SAINBotLookClass` | método | `UpdateLookData` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:56` | `SAINBotLookClass` | método | `UpdateLookForEnemies` | private static | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs:9` | `SAINBotSpaceAwareness` | construtor | `SAINBotSpaceAwareness` |  | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs:15` | `SAINBotSpaceAwareness` | método | `ArePathsDifferent` | public static | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:14` | `SAINFriendlyFireClass` | propriedade | `FriendlyFireStatus` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:16` | `SAINFriendlyFireClass` | construtor | `SAINFriendlyFireClass` |  | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:22` | `SAINFriendlyFireClass` | método | `ManualUpdate` | public override | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:31` | `SAINFriendlyFireClass` | método | `UpdateFriendlyFireStatus` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:37` | `SAINFriendlyFireClass` | método | `UpdateFriendlyFireStatus` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:43` | `SAINFriendlyFireClass` | método | `CheckFriendlyFireStatus` | public static | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:58` | `SAINFriendlyFireClass` | método | `CheckFriendlyFireStatus` | public static | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:73` | `SAINFriendlyFireClass` | método | `CheckFriendlyFire` | public static | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:114` | `SAINFriendlyFireClass` | método | `SphereCastAll` | private static | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:116` | `SAINFriendlyFireClass` | campo | `sphereCastRadius` | const | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:11` | `SAINVisionClass` | campo | `VISIONDISTANCE_UPDATE_FREQ` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:12` | `SAINVisionClass` | campo | `VISIONDISTANCE_UPDATE_FREQ_FLASHED` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:13` | `SAINVisionClass` | propriedade | `FlashLightDazzle` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:14` | `SAINVisionClass` | propriedade | `BotLook` | public | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:16` | `SAINVisionClass` | construtor | `SAINVisionClass` |  | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:24` | `SAINVisionClass` | método | `Init` | public override | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:30` | `SAINVisionClass` | método | `ManualUpdate` | public override | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:37` | `SAINVisionClass` | método | `Dispose` | public override | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:43` | `SAINVisionClass` | método | `UpdateVisionDistance` | private | S04 §doc |
| `SAIN/Classes/Bot/Sense/SAINVisionClass.cs:88` | `SAINVisionClass` | campo | `_nextUpdateVisibleDist` | private | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:11` | `BodyPartsClass` | propriedade | `Parts` | public | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:13` | `BodyPartsClass` | propriedade | `PartsArray` | public | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:15` | `BodyPartsClass` | construtor | `BodyPartsClass` |  | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:22` | `BodyPartsClass` | método | `createParts` | private | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:40` | `BodyPartsClass` | método | `getTransform` | private | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:67` | `BodyPartsClass` | método | `createPart` | private | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:88` | `BodyPartsClass` | método | `getColliders` | private | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:142` | `PartToBoneTypes` | campo | `_headParts` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:152` | `PartToBoneTypes` | campo | `_upperBodyParts` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:160` | `PartToBoneTypes` | campo | `_lowerBodyParts` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:169` | `PartToBoneTypes` | campo | `_leftArmParts` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:175` | `PartToBoneTypes` | campo | `_rightArmParts` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:181` | `PartToBoneTypes` | campo | `_leftLegParts` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:183` | `PartToBoneTypes` | campo | `_rightLegParts` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/BodyPartsClass.cs:189` | `PartToBoneTypes` | campo | `PartsToCollidersTypes` | public static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:11` | `AIGearModifierClass` | método | `StealthModifier` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:58` | `AIGearModifierClass` | campo | `_nextLogTime` | private static | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:61` | `AIGearModifierClass` | método | `calcGearEffects` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:143` | `AIGearModifierClass` | método | `calcEffect` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:155` | `AIGearModifierClass` | campo | `_gearStealthModifier` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:157` | `AIGearModifierClass` | campo | `_calcGearTime` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:159` | `AIGearModifierClass` | método | `getSightMod` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:183` | `AIGearModifierClass` | método | `getBackpackMod` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:203` | `AIGearModifierClass` | método | `getHeadWearMod` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:235` | `AIGearModifierClass` | método | `getFaceCoverMod` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:249` | `AIGearModifierClass` | campo | `backpack_pilgrim` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:250` | `AIGearModifierClass` | campo | `backpack_raid` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:251` | `AIGearModifierClass` | campo | `boonie_MILTEC` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:252` | `AIGearModifierClass` | campo | `boonie_CHIMERA` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:253` | `AIGearModifierClass` | campo | `boonie_DOORKICKER` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:254` | `AIGearModifierClass` | campo | `boonie_JACK_PYKE` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:255` | `AIGearModifierClass` | campo | `helmet_TAN_ULACH` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:256` | `AIGearModifierClass` | campo | `helmet_UNTAR_BLUE` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:12` | `SAINEquipmentClass` | construtor | `SAINEquipmentClass` |  | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:19` | `SAINEquipmentClass` | propriedade | `EquipmentClass` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:20` | `SAINEquipmentClass` | propriedade | `OnPowerRecalced` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:22` | `SAINEquipmentClass` | método | `Init` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:28` | `SAINEquipmentClass` | método | `Dispose` | public override | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:38` | `SAINEquipmentClass` | método | `WeaponModified` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:59` | `SAINEquipmentClass` | método | `OnWeaponEquiped` | protected | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:73` | `SAINEquipmentClass` | método | `ReCalcPowerOfEquipment` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:81` | `SAINEquipmentClass` | método | `Update` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:96` | `SAINEquipmentClass` | método | `SetCurrentWeaponInfo` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:103` | `SAINEquipmentClass` | método | `getAllWeapons` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:123` | `SAINEquipmentClass` | campo | `_weaponSlots` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:130` | `SAINEquipmentClass` | propriedade | `GearInfo` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:132` | `SAINEquipmentClass` | propriedade | `CurrentWeaponInfo` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:139` | `SAINEquipmentClass` | método | `GetCurrentWeaponInfo` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:152` | `SAINEquipmentClass` | método | `GetWeaponInfo` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/EquipmentClass.cs:177` | `SAINEquipmentClass` | propriedade | `WeaponInfos` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:11` | `GearInfo` | propriedade | `HasEarPiece` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:18` | `GearInfo` | propriedade | `HasHeavyHelmet` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:20` | `GearInfo` | propriedade | `HelmetArmorClass` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:22` | `GearInfo` | propriedade | `HasFaceShield` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:29` | `GearInfo` | propriedade | `BodyArmorClass` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:31` | `GearInfo` | propriedade | `Equipment` | protected | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:38` | `GearInfo` | construtor | `GearInfo` |  | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:43` | `GearInfo` | campo | `GEAR_UPDATE_FREQ` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:49` | `GearInfo` | método | `GearUpdateLoop` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:126` | `GearInfo` | método | `GetItem` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:131` | `GearInfo` | método | `findMaxAC` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:152` | `GearInfo` | método | `findMaxAC` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:158` | `GearInfo` | campo | `_faceShieldComponents` | private readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/GearInfo.cs:159` | `GearInfo` | campo | `_armorList` | private readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:14` | `WeaponInfo` | construtor | `WeaponInfo` |  | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:23` | `WeaponInfo` | propriedade | `WeaponClass` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:24` | `WeaponInfo` | propriedade | `AmmoCaliber` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:25` | `WeaponInfo` | propriedade | `CalculatedAudibleRange` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:46` | `WeaponInfo` | propriedade | `HasSuppressor` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:47` | `WeaponInfo` | propriedade | `BaseAudibleRange` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:48` | `WeaponInfo` | propriedade | `MuzzleLoudness` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:54` | `WeaponInfo` | propriedade | `FlashHider` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:55` | `WeaponInfo` | propriedade | `Suppressor` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:56` | `WeaponInfo` | propriedade | `RedDot` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:57` | `WeaponInfo` | propriedade | `Optic` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:58` | `WeaponInfo` | propriedade | `BulletSpeed` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:59` | `WeaponInfo` | propriedade | `EngagementDistance` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:60` | `WeaponInfo` | propriedade | `Weapon` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:66` | `WeaponInfo` | método | `UpdateSettings` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:78` | `WeaponInfo` | método | `Update` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:86` | `WeaponInfo` | método | `UpdateWeaponData` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:106` | `WeaponInfo` | método | `WeaponEquiped` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:111` | `WeaponInfo` | método | `WeaponModified` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:116` | `WeaponInfo` | método | `Dispose` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:121` | `WeaponInfo` | método | `FindModType` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:166` | `WeaponInfo` | método | `SuppressorModifier` | private static | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:175` | `WeaponInfo` | método | `CheckItemType` | private static | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:202` | `WeaponInfo` | método | `CheckTemplateType` | private static | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:215` | `WeaponInfo` | método | `TryGetWeaponClass` | private static | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:225` | `WeaponInfo` | método | `TryGetAmmoCaliber` | private static | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:235` | `WeaponInfo` | método | `Log` | private | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:261` | `WeaponInfo` | campo | `SuperSonicSpeed` | private const | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:266` | `WeaponInfo` | campo | `_flashHiderTypeId` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:267` | `WeaponInfo` | campo | `_suppressorTypeId` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:269` | `WeaponInfo` | campo | `_opticTypes` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:275` | `WeaponInfo` | campo | `_redDotTypes` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:283` | `WeaponInfo` | campo | `_suppressedWeapons` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:289` | `WeaponInfo` | campo | `_suppressorMods` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:306` | `OpticAIConfig` | campo | `Name` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:307` | `OpticAIConfig` | campo | `TypeId` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:308` | `OpticAIConfig` | campo | `FarDistanceScaleStart` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:309` | `OpticAIConfig` | campo | `FarDistanceScaleEnd` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:310` | `OpticAIConfig` | campo | `FarMultiplier` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:311` | `OpticAIConfig` | campo | `CloseDistanceScaleStart` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:312` | `OpticAIConfig` | campo | `CloseDistanceScaleEnd` | public | S04 §doc |
| `SAIN/Classes/Player/Equipment/WeaponInfo.cs:313` | `OpticAIConfig` | campo | `CloseMultiplier` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:13` | `FlashLightClass` | campo | `OnLightToggle` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:15` | `FlashLightClass` | campo | `OnLaserToggle` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:17` | `FlashLightClass` | propriedade | `TacticalDevices` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:19` | `FlashLightClass` | propriedade | `UsingLight` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:20` | `FlashLightClass` | propriedade | `UsingLaser` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:52` | `FlashLightClass` | propriedade | `LightDetection` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:54` | `FlashLightClass` | método | `Update` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:56` | `FlashLightClass` | método | `CheckDevice` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:75` | `FlashLightClass` | método | `CheckUsingLightModes` | private | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:179` | `FlashLightClass` | propriedade | `ActiveModes` | public | S04 §doc |
| `SAIN/Classes/Player/FlashLightClass.cs:181` | `FlashLightClass` | campo | `_tacticalModesField` | private static readonly | S04 §doc |
| `SAIN/Classes/Player/LightDetectionClass.cs:10` | `LightDetectionClass` | propriedade | `LightPoints` | public | S04 §doc |
| `SAIN/Classes/Player/LightDetectionClass.cs:12` | `LightDetectionClass` | método | `CheckIsBeamVisible` | public | S04 §doc |
| `SAIN/Classes/Player/LightDetectionClass.cs:26` | `LightDetectionClass` | método | `TryToInvestigate` | public | S04 §doc |
| `SAIN/Classes/Player/LightDetectionClass.cs:47` | `LightDetectionClass` | método | `EstimatePosition` | public static | S04 §doc |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:13` | `BodyPartToShootPatch` | campo | `_nonHeadshotBodyPartTypes` | private static readonly | S04 §doc |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:20` | `BodyPartToShootPatch` | campo | `_upperBodyPartTypes` | private static readonly | S04 §doc |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:28` | `BodyPartToShootPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs:34` | `BodyPartToShootPatch` | método | `Patch` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:17` | `UpdateLightEnablePatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:23` | `UpdateLightEnablePatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:109` | `UpdateLightEnablePatch2` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:115` | `UpdateLightEnablePatch2` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:134` | `ToggleNightVisionPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:140` | `ToggleNightVisionPatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:180` | `DisableLookUpdatePatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:186` | `DisableLookUpdatePatch` | método | `Patch` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:200` | `GlobalLookSettingsPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:206` | `GlobalLookSettingsPatch` | método | `Patch` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:216` | `NoAIESPPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:228` | `NoAIESPPatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:237` | `BotLightTurnOnPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:243` | `BotLightTurnOnPatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:261` | `BotLightTurnOnPatch` | método | `ShallTurnLightOff` | private static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:290` | `VisionSpeedPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:296` | `VisionSpeedPatch` | método | `PatchPostfix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:314` | `WeatherVisionPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:320` | `WeatherVisionPatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:334` | `IsPointInVisibleSectorCallerPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:340` | `IsPointInVisibleSectorCallerPatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:369` | `IsPointInVisibleSectorPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:375` | `IsPointInVisibleSectorPatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:391` | `VisionDistancePatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:397` | `VisionDistancePatch` | método | `PatchPrefix` | public static | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:412` | `CheckFlashlightPatch` | método | `GetTargetMethod` | protected override | S04 §doc |
| `SAIN/Patches/VisionPatches.cs:418` | `CheckFlashlightPatch` | método | `PatchPostfix` | public static | S04 §doc |
