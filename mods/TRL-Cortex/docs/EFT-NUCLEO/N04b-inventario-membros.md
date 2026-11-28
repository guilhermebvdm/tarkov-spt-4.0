# Inventário — EFT núcleo — N04b Mira e tiro

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **19** · Linhas: **4049**
- Tipos: **19**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `AimingManager.cs` | 44 | AimingManage| N04b | N04b §doc |
| `IBotAiming.cs` | 58 | IBotAimin| N04b | N04b §doc |
| `EAimingType.cs` | 5 | EAimingTyp| N04b | N04b §doc |
| `AimStatus.cs` | 6 | AimStatu| N04b | N04b §doc |
| `BotAimingClass.cs` | 745 | BotAimingClas| N04b | N04b §doc |
| `GClass605.cs` | 729 | GClass60| N04b | N04b §doc |
| `BotHitAffectClass.cs` | 67 | BotHitAffectClas| N04b | N04b §doc |
| `GClass530.cs` | 472 | GClass53| N04b | N04b §doc |
| `BotScatteringDataClass.cs` | 274 | BotScatteringDataClas| N04b | N04b §doc |
| `BotLastBlindEffectModifierClass.cs` | 42 | BotLastBlindEffectModifierClas| N04b | N04b §doc |
| `GClass275.cs` | 101 | GClass27| N04b | N04b §doc |
| `ShootData.cs` | 344 | ShootDat| N04b | N04b §doc |
| `RecoilData.cs` | 82 | RecoilDat| N04b | N04b §doc |
| `GClass519.cs` | 115 | GClass51| N04b | N04b §doc |
| `BotSuppressShoot.cs` | 103 | BotSuppressShoo| N04b | N04b §doc |
| `BotDogFight.cs` | 175 | BotDogFigh| N04b | N04b §doc |
| `BotDogFightStatus.cs` | 6 | BotDogFightStatu| N04b | N04b §doc |
| `BotWeaponManager.cs` | 488 | BotWeaponManage| N04b | N04b §doc |
| `BotLight.cs` | 193 | BotLigh| N04b | N04b §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `AimingManager.cs:6` | class | `AimingManager` | public | GClass429 | N04b §doc |
| `IBotAiming.cs:5` | interface | `IBotAiming` | public |  | N04b §doc |
| `EAimingType.cs:1` | enum | `EAimingType` | public | ushort | N04b §doc |
| `AimStatus.cs:1` | enum | `AimStatus` | public |  | N04b §doc |
| `BotAimingClass.cs:9` | class | `BotAimingClass` | public | IBotAiming | N04b §doc |
| `GClass605.cs:9` | class | `GClass605` | public | IBotAiming | N04b §doc |
| `BotHitAffectClass.cs:6` | class | `BotHitAffectClass` | public |  | N04b §doc |
| `GClass530.cs:10` | class | `GClass530` | public | GClass429, IBotAiming | N04b §doc |
| `BotScatteringDataClass.cs:9` | class | `BotScatteringDataClass` | public | GClass429 | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:2` | class | `BotLastBlindEffectModifierClass` | public |  | N04b §doc |
| `GClass275.cs:8` | class | `GClass275` | public | GClass177<GClass26> | N04b §doc |
| `ShootData.cs:7` | class | `ShootData` | public |  | N04b §doc |
| `RecoilData.cs:5` | class | `RecoilData` | public |  | N04b §doc |
| `GClass519.cs:8` | class | `GClass519` | public abstract | GClass429 | N04b §doc |
| `BotSuppressShoot.cs:7` | class | `BotSuppressShoot` | public | GClass519 | N04b §doc |
| `BotDogFight.cs:7` | class | `BotDogFight` | public | GClass429 | N04b §doc |
| `BotDogFightStatus.cs:1` | enum | `BotDogFightStatus` | public |  | N04b §doc |
| `BotWeaponManager.cs:10` | class | `BotWeaponManager` | public | GClass429 | N04b §doc |
| `BotLight.cs:8` | class | `BotLight` | public | GClass429 | N04b §doc |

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
| `AimingManager.cs:9` | `AimingManager` | campo | `Current` | public | N04b §doc |
| `AimingManager.cs:12` | `AimingManager` | campo | `AimingTypes` | public | N04b §doc |
| `AimingManager.cs:14` | `AimingManager` | propriedade | `CurrentAiming` | public | N04b §doc |
| `AimingManager.cs:16` | `AimingManager` | construtor | `AimingManager` |  | N04b §doc |
| `AimingManager.cs:24` | `AimingManager` | método | `SetAimingType` | public | N04b §doc |
| `AimingManager.cs:30` | `AimingManager` | método | `SetWeapon` | public | N04b §doc |
| `AimingManager.cs:35` | `AimingManager` | método | `ManualUpdate` | public | N04b §doc |
| `AimingManager.cs:40` | `AimingManager` | método | `NodeUpdate` | public | N04b §doc |
| `BotAimingClass.cs:12` | `BotAimingClass` | campo | `Float_0` | public const | N04b §doc |
| `BotAimingClass.cs:15` | `BotAimingClass` | campo | `Float_1` | public const | N04b §doc |
| `BotAimingClass.cs:18` | `BotAimingClass` | campo | `Float_2` | public const | N04b §doc |
| `BotAimingClass.cs:21` | `BotAimingClass` | campo | `Float_3` | public const | N04b §doc |
| `BotAimingClass.cs:24` | `BotAimingClass` | campo | `Float_4` | public const | N04b §doc |
| `BotAimingClass.cs:26` | `BotAimingClass` | campo | `CanChangePart` | public | N04b §doc |
| `BotAimingClass.cs:29` | `BotAimingClass` | campo | `Bool_0` | public | N04b §doc |
| `BotAimingClass.cs:32` | `BotAimingClass` | campo | `Float_5` | public | N04b §doc |
| `BotAimingClass.cs:35` | `BotAimingClass` | campo | `Float_6` | public | N04b §doc |
| `BotAimingClass.cs:38` | `BotAimingClass` | campo | `Float_7` | public | N04b §doc |
| `BotAimingClass.cs:41` | `BotAimingClass` | campo | `Vector3_0` | public | N04b §doc |
| `BotAimingClass.cs:44` | `BotAimingClass` | campo | `Vector3_1` | public | N04b §doc |
| `BotAimingClass.cs:47` | `BotAimingClass` | campo | `Bool_1` | public | N04b §doc |
| `BotAimingClass.cs:50` | `BotAimingClass` | campo | `Float_8` | public | N04b §doc |
| `BotAimingClass.cs:53` | `BotAimingClass` | campo | `Vector3_2` | public | N04b §doc |
| `BotAimingClass.cs:56` | `BotAimingClass` | campo | `Float_9` | public | N04b §doc |
| `BotAimingClass.cs:59` | `BotAimingClass` | campo | `Vector3_3` | public | N04b §doc |
| `BotAimingClass.cs:62` | `BotAimingClass` | campo | `BifacialTransform_0` | public | N04b §doc |
| `BotAimingClass.cs:65` | `BotAimingClass` | campo | `Float_10` | public | N04b §doc |
| `BotAimingClass.cs:68` | `BotAimingClass` | campo | `Bool_2` | public | N04b §doc |
| `BotAimingClass.cs:71` | `BotAimingClass` | campo | `Int_0` | public | N04b §doc |
| `BotAimingClass.cs:74` | `BotAimingClass` | campo | `Vector3_4` | public | N04b §doc |
| `BotAimingClass.cs:77` | `BotAimingClass` | campo | `Vector3_5` | public | N04b §doc |
| `BotAimingClass.cs:80` | `BotAimingClass` | campo | `BotOwner_0` | public | N04b §doc |
| `BotAimingClass.cs:83` | `BotAimingClass` | campo | `Float_11` | public | N04b §doc |
| `BotAimingClass.cs:86` | `BotAimingClass` | campo | `Bool_3` | public | N04b §doc |
| `BotAimingClass.cs:89` | `BotAimingClass` | campo | `Float_12` | public | N04b §doc |
| `BotAimingClass.cs:92` | `BotAimingClass` | campo | `BotDifficultySettingsClass` | public | N04b §doc |
| `BotAimingClass.cs:95` | `BotAimingClass` | campo | `Int_1` | public | N04b §doc |
| `BotAimingClass.cs:98` | `BotAimingClass` | campo | `Vector3_6` | public | N04b §doc |
| `BotAimingClass.cs:101` | `BotAimingClass` | campo | `AimStatus_0` | public | N04b §doc |
| `BotAimingClass.cs:104` | `BotAimingClass` | campo | `Float_13` | public | N04b §doc |
| `BotAimingClass.cs:107` | `BotAimingClass` | campo | `BotHitAffectClass` | public | N04b §doc |
| `BotAimingClass.cs:110` | `BotAimingClass` | campo | `Int_2` | public | N04b §doc |
| `BotAimingClass.cs:113` | `BotAimingClass` | campo | `Int_3` | public | N04b §doc |
| `BotAimingClass.cs:116` | `BotAimingClass` | campo | `Int_4` | public | N04b §doc |
| `BotAimingClass.cs:119` | `BotAimingClass` | campo | `action_0` | private | N04b §doc |
| `BotAimingClass.cs:123` | `BotAimingClass` | campo | `Float_14` | public | N04b §doc |
| `BotAimingClass.cs:127` | `BotAimingClass` | campo | `Float_15` | public | N04b §doc |
| `BotAimingClass.cs:131` | `BotAimingClass` | campo | `Bool_4` | public | N04b §doc |
| `BotAimingClass.cs:135` | `BotAimingClass` | campo | `BotGlobalAimingSettings_0` | public | N04b §doc |
| `BotAimingClass.cs:139` | `BotAimingClass` | campo | `Bool_5` | public | N04b §doc |
| `BotAimingClass.cs:143` | `BotAimingClass` | campo | `Vector3_7` | public | N04b §doc |
| `BotAimingClass.cs:147` | `BotAimingClass` | campo | `Float_16` | public | N04b §doc |
| `BotAimingClass.cs:205` | `BotAimingClass` | propriedade | `Boolean_0` | public | N04b §doc |
| `BotAimingClass.cs:245` | `BotAimingClass` | propriedade | `IsReady` | public | N04b §doc |
| `BotAimingClass.cs:319` | `BotAimingClass` | construtor | `BotAimingClass` |  | N04b §doc |
| `BotAimingClass.cs:328` | `BotAimingClass` | método | `Activate` | public | N04b §doc |
| `BotAimingClass.cs:337` | `BotAimingClass` | método | `GetHit` | public | N04b §doc |
| `BotAimingClass.cs:349` | `BotAimingClass` | método | `DrawGizmosSelected` | public | N04b §doc |
| `BotAimingClass.cs:357` | `BotAimingClass` | método | `ManualUpdate` | public | N04b §doc |
| `BotAimingClass.cs:361` | `BotAimingClass` | método | `RotateX` | public | N04b §doc |
| `BotAimingClass.cs:365` | `BotAimingClass` | método | `RotateY` | public | N04b §doc |
| `BotAimingClass.cs:369` | `BotAimingClass` | método | `SetWeapon` | public | N04b §doc |
| `BotAimingClass.cs:373` | `BotAimingClass` | método | `SetTracers` | public | N04b §doc |
| `BotAimingClass.cs:377` | `BotAimingClass` | método | `LoseTarget` | public | N04b §doc |
| `BotAimingClass.cs:384` | `BotAimingClass` | método | `SetTarget` | public | N04b §doc |
| `BotAimingClass.cs:402` | `BotAimingClass` | método | `SetNextAimingDelay` | public | N04b §doc |
| `BotAimingClass.cs:410` | `BotAimingClass` | método | `ShootDone` | public | N04b §doc |
| `BotAimingClass.cs:418` | `BotAimingClass` | método | `NodeUpdate` | public | N04b §doc |
| `BotAimingClass.cs:441` | `BotAimingClass` | método | `Panic` | public | N04b §doc |
| `BotAimingClass.cs:446` | `BotAimingClass` | método | `OnDrawGizmos` | public | N04b §doc |
| `BotAimingClass.cs:452` | `BotAimingClass` | método | `DebugDraw` | public | N04b §doc |
| `BotAimingClass.cs:458` | `BotAimingClass` | método | `Move` | public | N04b §doc |
| `BotAimingClass.cs:465` | `BotAimingClass` | método | `NextShotMiss` | public | N04b §doc |
| `BotAimingClass.cs:470` | `BotAimingClass` | método | `TriggerPressedDone` | public | N04b §doc |
| `BotAimingClass.cs:480` | `BotAimingClass` | método | `GetCurRadius` | public | N04b §doc |
| `BotAimingClass.cs:485` | `BotAimingClass` | método | `ToString` | public override | N04b §doc |
| `BotAimingClass.cs:490` | `BotAimingClass` | método | `method_0` | public | N04b §doc |
| `BotAimingClass.cs:505` | `BotAimingClass` | método | `method_1` | public | N04b §doc |
| `BotAimingClass.cs:518` | `BotAimingClass` | método | `method_2` | public | N04b §doc |
| `BotAimingClass.cs:548` | `BotAimingClass` | método | `method_3` | public | N04b §doc |
| `BotAimingClass.cs:553` | `BotAimingClass` | método | `method_4` | public | N04b §doc |
| `BotAimingClass.cs:574` | `BotAimingClass` | método | `method_5` | public | N04b §doc |
| `BotAimingClass.cs:586` | `BotAimingClass` | método | `method_6` | public | N04b §doc |
| `BotAimingClass.cs:599` | `BotAimingClass` | método | `method_7` | public | N04b §doc |
| `BotAimingClass.cs:627` | `BotAimingClass` | método | `method_8` | public | N04b §doc |
| `BotAimingClass.cs:636` | `BotAimingClass` | método | `method_9` | public | N04b §doc |
| `BotAimingClass.cs:709` | `BotAimingClass` | método | `method_10` | public | N04b §doc |
| `BotAimingClass.cs:714` | `BotAimingClass` | método | `method_11` | public | N04b §doc |
| `BotAimingClass.cs:721` | `BotAimingClass` | método | `method_12` | public | N04b §doc |
| `BotAimingClass.cs:730` | `BotAimingClass` | método | `method_13` | public | N04b §doc |
| `BotAimingClass.cs:742` | `BotAimingClass` | método | `Dispose` | public | N04b §doc |
| `GClass605.cs:12` | `GClass605` | campo | `Float_0` | public const | N04b §doc |
| `GClass605.cs:15` | `GClass605` | campo | `Float_1` | public const | N04b §doc |
| `GClass605.cs:18` | `GClass605` | campo | `Float_2` | public const | N04b §doc |
| `GClass605.cs:21` | `GClass605` | campo | `Float_3` | public const | N04b §doc |
| `GClass605.cs:24` | `GClass605` | campo | `Float_4` | public const | N04b §doc |
| `GClass605.cs:26` | `GClass605` | campo | `CanChangePart` | public | N04b §doc |
| `GClass605.cs:29` | `GClass605` | campo | `Bool_0` | public | N04b §doc |
| `GClass605.cs:32` | `GClass605` | campo | `Float_5` | public | N04b §doc |
| `GClass605.cs:35` | `GClass605` | campo | `Float_6` | public | N04b §doc |
| `GClass605.cs:38` | `GClass605` | campo | `Float_7` | public | N04b §doc |
| `GClass605.cs:41` | `GClass605` | campo | `Vector3_0` | public | N04b §doc |
| `GClass605.cs:44` | `GClass605` | campo | `Vector3_1` | public | N04b §doc |
| `GClass605.cs:47` | `GClass605` | campo | `Bool_1` | public | N04b §doc |
| `GClass605.cs:50` | `GClass605` | campo | `Float_8` | public | N04b §doc |
| `GClass605.cs:53` | `GClass605` | campo | `Vector3_2` | public | N04b §doc |
| `GClass605.cs:56` | `GClass605` | campo | `Float_9` | public | N04b §doc |
| `GClass605.cs:59` | `GClass605` | campo | `Vector3_3` | public | N04b §doc |
| `GClass605.cs:62` | `GClass605` | campo | `BifacialTransform_0` | public | N04b §doc |
| `GClass605.cs:65` | `GClass605` | campo | `Float_10` | public | N04b §doc |
| `GClass605.cs:68` | `GClass605` | campo | `Bool_2` | public | N04b §doc |
| `GClass605.cs:71` | `GClass605` | campo | `Int_0` | public | N04b §doc |
| `GClass605.cs:74` | `GClass605` | campo | `Vector3_4` | public | N04b §doc |
| `GClass605.cs:77` | `GClass605` | campo | `Vector3_5` | public | N04b §doc |
| `GClass605.cs:80` | `GClass605` | campo | `BotOwner_0` | public | N04b §doc |
| `GClass605.cs:83` | `GClass605` | campo | `Float_11` | public | N04b §doc |
| `GClass605.cs:86` | `GClass605` | campo | `Bool_3` | public | N04b §doc |
| `GClass605.cs:89` | `GClass605` | campo | `Float_12` | public | N04b §doc |
| `GClass605.cs:92` | `GClass605` | campo | `BotDifficultySettingsClass` | public | N04b §doc |
| `GClass605.cs:95` | `GClass605` | campo | `Int_1` | public | N04b §doc |
| `GClass605.cs:98` | `GClass605` | campo | `Vector3_6` | public | N04b §doc |
| `GClass605.cs:101` | `GClass605` | campo | `AimStatus_0` | public | N04b §doc |
| `GClass605.cs:104` | `GClass605` | campo | `Float_13` | public | N04b §doc |
| `GClass605.cs:107` | `GClass605` | campo | `BotHitAffectClass` | public | N04b §doc |
| `GClass605.cs:110` | `GClass605` | campo | `Int_2` | public | N04b §doc |
| `GClass605.cs:113` | `GClass605` | campo | `Int_3` | public | N04b §doc |
| `GClass605.cs:116` | `GClass605` | campo | `Int_4` | public | N04b §doc |
| `GClass605.cs:119` | `GClass605` | campo | `action_0` | private | N04b §doc |
| `GClass605.cs:123` | `GClass605` | campo | `Float_14` | public | N04b §doc |
| `GClass605.cs:127` | `GClass605` | campo | `Float_15` | public | N04b §doc |
| `GClass605.cs:131` | `GClass605` | campo | `Bool_4` | public | N04b §doc |
| `GClass605.cs:133` | `GClass605` | campo | `AimingSettings` | public | N04b §doc |
| `GClass605.cs:137` | `GClass605` | campo | `Bool_5` | public | N04b §doc |
| `GClass605.cs:141` | `GClass605` | campo | `Vector3_7` | public | N04b §doc |
| `GClass605.cs:145` | `GClass605` | campo | `Float_16` | public | N04b §doc |
| `GClass605.cs:189` | `GClass605` | propriedade | `Boolean_0` | public | N04b §doc |
| `GClass605.cs:229` | `GClass605` | propriedade | `IsReady` | public | N04b §doc |
| `GClass605.cs:303` | `GClass605` | construtor | `GClass605` |  | N04b §doc |
| `GClass605.cs:312` | `GClass605` | método | `Activate` | public | N04b §doc |
| `GClass605.cs:321` | `GClass605` | método | `GetHit` | public | N04b §doc |
| `GClass605.cs:333` | `GClass605` | método | `DrawGizmosSelected` | public | N04b §doc |
| `GClass605.cs:341` | `GClass605` | método | `ManualUpdate` | public | N04b §doc |
| `GClass605.cs:345` | `GClass605` | método | `RotateX` | public | N04b §doc |
| `GClass605.cs:349` | `GClass605` | método | `RotateY` | public | N04b §doc |
| `GClass605.cs:353` | `GClass605` | método | `SetWeapon` | public | N04b §doc |
| `GClass605.cs:357` | `GClass605` | método | `SetTracers` | public | N04b §doc |
| `GClass605.cs:361` | `GClass605` | método | `LoseTarget` | public | N04b §doc |
| `GClass605.cs:368` | `GClass605` | método | `SetTarget` | public | N04b §doc |
| `GClass605.cs:386` | `GClass605` | método | `SetNextAimingDelay` | public | N04b §doc |
| `GClass605.cs:394` | `GClass605` | método | `ShootDone` | public | N04b §doc |
| `GClass605.cs:402` | `GClass605` | método | `NodeUpdate` | public | N04b §doc |
| `GClass605.cs:425` | `GClass605` | método | `Panic` | public | N04b §doc |
| `GClass605.cs:430` | `GClass605` | método | `OnDrawGizmos` | public | N04b §doc |
| `GClass605.cs:436` | `GClass605` | método | `DebugDraw` | public | N04b §doc |
| `GClass605.cs:442` | `GClass605` | método | `Move` | public | N04b §doc |
| `GClass605.cs:449` | `GClass605` | método | `NextShotMiss` | public | N04b §doc |
| `GClass605.cs:454` | `GClass605` | método | `TriggerPressedDone` | public | N04b §doc |
| `GClass605.cs:464` | `GClass605` | método | `GetCurRadius` | public | N04b §doc |
| `GClass605.cs:469` | `GClass605` | método | `ToString` | public override | N04b §doc |
| `GClass605.cs:474` | `GClass605` | método | `method_0` | public | N04b §doc |
| `GClass605.cs:489` | `GClass605` | método | `method_1` | public | N04b §doc |
| `GClass605.cs:502` | `GClass605` | método | `method_2` | public | N04b §doc |
| `GClass605.cs:532` | `GClass605` | método | `method_3` | public | N04b §doc |
| `GClass605.cs:537` | `GClass605` | método | `method_4` | public | N04b §doc |
| `GClass605.cs:558` | `GClass605` | método | `method_5` | public | N04b §doc |
| `GClass605.cs:570` | `GClass605` | método | `method_6` | public | N04b §doc |
| `GClass605.cs:583` | `GClass605` | método | `method_7` | public | N04b §doc |
| `GClass605.cs:611` | `GClass605` | método | `method_8` | public | N04b §doc |
| `GClass605.cs:620` | `GClass605` | método | `method_9` | public | N04b §doc |
| `GClass605.cs:693` | `GClass605` | método | `method_10` | public | N04b §doc |
| `GClass605.cs:698` | `GClass605` | método | `method_11` | public | N04b §doc |
| `GClass605.cs:705` | `GClass605` | método | `method_12` | public | N04b §doc |
| `GClass605.cs:714` | `GClass605` | método | `method_13` | public | N04b §doc |
| `GClass605.cs:726` | `GClass605` | método | `Dispose` | public | N04b §doc |
| `BotHitAffectClass.cs:9` | `BotHitAffectClass` | campo | `Vector3_0` | public | N04b §doc |
| `BotHitAffectClass.cs:12` | `BotHitAffectClass` | campo | `Float_0` | public | N04b §doc |
| `BotHitAffectClass.cs:15` | `BotHitAffectClass` | campo | `Float_1` | public | N04b §doc |
| `BotHitAffectClass.cs:18` | `BotHitAffectClass` | campo | `Bool_0` | public | N04b §doc |
| `BotHitAffectClass.cs:21` | `BotHitAffectClass` | campo | `Float_2` | public | N04b §doc |
| `BotHitAffectClass.cs:24` | `BotHitAffectClass` | campo | `BotOwner_0` | public | N04b §doc |
| `BotHitAffectClass.cs:26` | `BotHitAffectClass` | construtor | `BotHitAffectClass` |  | N04b §doc |
| `BotHitAffectClass.cs:31` | `BotHitAffectClass` | método | `Affect` | public | N04b §doc |
| `BotHitAffectClass.cs:41` | `BotHitAffectClass` | método | `DoAffection` | public | N04b §doc |
| `BotHitAffectClass.cs:52` | `BotHitAffectClass` | método | `method_0` | public | N04b §doc |
| `GClass530.cs:12` | `GClass530` | campo | `_alwaysTurnOnLight` | public | N04b §doc |
| `GClass530.cs:15` | `GClass530` | campo | `Float_0` | public | N04b §doc |
| `GClass530.cs:18` | `GClass530` | campo | `Bool_0` | public | N04b §doc |
| `GClass530.cs:21` | `GClass530` | campo | `Bool_1` | public | N04b §doc |
| `GClass530.cs:24` | `GClass530` | campo | `Bool_2` | public | N04b §doc |
| `GClass530.cs:27` | `GClass530` | campo | `Vector3_0` | public | N04b §doc |
| `GClass530.cs:30` | `GClass530` | campo | `BotLastBlindEffectModifierClass` | public | N04b §doc |
| `GClass530.cs:33` | `GClass530` | campo | `IfirearmHandsController_0` | public | N04b §doc |
| `GClass530.cs:36` | `GClass530` | campo | `AimStatus_0` | public | N04b §doc |
| `GClass530.cs:39` | `GClass530` | campo | `Float_1` | public | N04b §doc |
| `GClass530.cs:42` | `GClass530` | campo | `Bool_3` | public | N04b §doc |
| `GClass530.cs:45` | `GClass530` | campo | `action_0` | private | N04b §doc |
| `GClass530.cs:49` | `GClass530` | campo | `Bool_4` | public | N04b §doc |
| `GClass530.cs:53` | `GClass530` | campo | `Vector3_1` | public | N04b §doc |
| `GClass530.cs:57` | `GClass530` | campo | `Float_2` | public | N04b §doc |
| `GClass530.cs:61` | `GClass530` | campo | `Vector3_2` | public | N04b §doc |
| `GClass530.cs:65` | `GClass530` | campo | `Vector3_3` | public | N04b §doc |
| `GClass530.cs:69` | `GClass530` | campo | `BotScatteringDataClass` | public | N04b §doc |
| `GClass530.cs:73` | `GClass530` | campo | `Vector3_4` | public | N04b §doc |
| `GClass530.cs:77` | `GClass530` | campo | `Float_3` | public | N04b §doc |
| `GClass530.cs:158` | `GClass530` | propriedade | `EndTargetPoint` | public | N04b §doc |
| `GClass530.cs:160` | `GClass530` | propriedade | `AlwaysTurnOnLight` | public | N04b §doc |
| `GClass530.cs:237` | `GClass530` | construtor | `GClass530` |  | N04b §doc |
| `GClass530.cs:243` | `GClass530` | método | `GetHit` | public | N04b §doc |
| `GClass530.cs:248` | `GClass530` | método | `Activate` | public | N04b §doc |
| `GClass530.cs:259` | `GClass530` | método | `NodeUpdate` | public | N04b §doc |
| `GClass530.cs:265` | `GClass530` | método | `LoseTarget` | public | N04b §doc |
| `GClass530.cs:275` | `GClass530` | método | `SetTarget` | public | N04b §doc |
| `GClass530.cs:282` | `GClass530` | método | `SetNextAimingDelay` | public | N04b §doc |
| `GClass530.cs:286` | `GClass530` | método | `TriggerPressedDone` | public | N04b §doc |
| `GClass530.cs:290` | `GClass530` | método | `ShootDone` | public | N04b §doc |
| `GClass530.cs:295` | `GClass530` | método | `DrawGizmosSelected` | public | N04b §doc |
| `GClass530.cs:319` | `GClass530` | método | `ManualUpdate` | public | N04b §doc |
| `GClass530.cs:325` | `GClass530` | método | `RotateX` | public | N04b §doc |
| `GClass530.cs:330` | `GClass530` | método | `RotateY` | public | N04b §doc |
| `GClass530.cs:335` | `GClass530` | método | `SetWeapon` | public | N04b §doc |
| `GClass530.cs:347` | `GClass530` | método | `SetTracers` | public | N04b §doc |
| `GClass530.cs:352` | `GClass530` | método | `Move` | public | N04b §doc |
| `GClass530.cs:356` | `GClass530` | método | `NextShotMiss` | public | N04b §doc |
| `GClass530.cs:360` | `GClass530` | método | `OnDrawGizmos` | public | N04b §doc |
| `GClass530.cs:364` | `GClass530` | método | `DebugDraw` | public | N04b §doc |
| `GClass530.cs:368` | `GClass530` | método | `method_0` | public | N04b §doc |
| `GClass530.cs:378` | `GClass530` | método | `method_1` | public | N04b §doc |
| `GClass530.cs:383` | `GClass530` | método | `method_2` | public | N04b §doc |
| `GClass530.cs:388` | `GClass530` | método | `method_3` | public | N04b §doc |
| `GClass530.cs:402` | `GClass530` | método | `method_4` | public | N04b §doc |
| `GClass530.cs:419` | `GClass530` | método | `method_5` | public | N04b §doc |
| `GClass530.cs:425` | `GClass530` | método | `method_6` | public | N04b §doc |
| `GClass530.cs:443` | `GClass530` | método | `method_7` | public | N04b §doc |
| `GClass530.cs:459` | `GClass530` | método | `method_8` | public | N04b §doc |
| `GClass530.cs:465` | `GClass530` | método | `Dispose` | public | N04b §doc |
| `BotScatteringDataClass.cs:12` | `BotScatteringDataClass` | campo | `Float_0` | public | N04b §doc |
| `BotScatteringDataClass.cs:15` | `BotScatteringDataClass` | campo | `Bool_0` | public | N04b §doc |
| `BotScatteringDataClass.cs:18` | `BotScatteringDataClass` | campo | `Bool_1` | public | N04b §doc |
| `BotScatteringDataClass.cs:21` | `BotScatteringDataClass` | campo | `Bool_2` | public | N04b §doc |
| `BotScatteringDataClass.cs:24` | `BotScatteringDataClass` | campo | `Bool_3` | public | N04b §doc |
| `BotScatteringDataClass.cs:27` | `BotScatteringDataClass` | campo | `Bool_4` | public | N04b §doc |
| `BotScatteringDataClass.cs:30` | `BotScatteringDataClass` | campo | `Bool_5` | public | N04b §doc |
| `BotScatteringDataClass.cs:33` | `BotScatteringDataClass` | campo | `BotLastBlindEffectModifierClass` | public | N04b §doc |
| `BotScatteringDataClass.cs:37` | `BotScatteringDataClass` | campo | `Float_1` | public | N04b §doc |
| `BotScatteringDataClass.cs:41` | `BotScatteringDataClass` | campo | `Bool_6` | public | N04b §doc |
| `BotScatteringDataClass.cs:113` | `BotScatteringDataClass` | construtor | `BotScatteringDataClass` |  | N04b §doc |
| `BotScatteringDataClass.cs:118` | `BotScatteringDataClass` | método | `Activate` | public | N04b §doc |
| `BotScatteringDataClass.cs:127` | `BotScatteringDataClass` | método | `ShootDone` | public | N04b §doc |
| `BotScatteringDataClass.cs:136` | `BotScatteringDataClass` | método | `ManualUpdate` | public | N04b §doc |
| `BotScatteringDataClass.cs:170` | `BotScatteringDataClass` | método | `GetHit` | public | N04b §doc |
| `BotScatteringDataClass.cs:183` | `BotScatteringDataClass` | método | `RotateX` | public | N04b §doc |
| `BotScatteringDataClass.cs:188` | `BotScatteringDataClass` | método | `RotateY` | public | N04b §doc |
| `BotScatteringDataClass.cs:192` | `BotScatteringDataClass` | método | `BotMove` | public | N04b §doc |
| `BotScatteringDataClass.cs:217` | `BotScatteringDataClass` | método | `DrawGizmosSelected` | public | N04b §doc |
| `BotScatteringDataClass.cs:230` | `BotScatteringDataClass` | método | `SetTracers` | public | N04b §doc |
| `BotScatteringDataClass.cs:235` | `BotScatteringDataClass` | método | `PoseChange` | public | N04b §doc |
| `BotScatteringDataClass.cs:240` | `BotScatteringDataClass` | método | `Lay` | public | N04b §doc |
| `BotScatteringDataClass.cs:245` | `BotScatteringDataClass` | método | `method_0` | public | N04b §doc |
| `BotScatteringDataClass.cs:257` | `BotScatteringDataClass` | método | `method_1` | public | N04b §doc |
| `BotScatteringDataClass.cs:270` | `BotScatteringDataClass` | método | `Dispose` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:4` | `BotLastBlindEffectModifierClass` | campo | `PrecicingSpeedCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:6` | `BotLastBlindEffectModifierClass` | campo | `AccuratySpeedCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:8` | `BotLastBlindEffectModifierClass` | campo | `LayChanceDangerCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:10` | `BotLastBlindEffectModifierClass` | campo | `VisibleDistCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:12` | `BotLastBlindEffectModifierClass` | campo | `RuntimeVisionEffectK` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:14` | `BotLastBlindEffectModifierClass` | campo | `ScatteringCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:16` | `BotLastBlindEffectModifierClass` | campo | `PriorityScatteringCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:18` | `BotLastBlindEffectModifierClass` | campo | `HearingDistCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:20` | `BotLastBlindEffectModifierClass` | campo | `TriggerDownDelay` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:22` | `BotLastBlindEffectModifierClass` | campo | `WaitInCoverCoef` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:24` | `BotLastBlindEffectModifierClass` | campo | `IsApplyed` | public | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:26` | `BotLastBlindEffectModifierClass` | construtor | `BotLastBlindEffectModifierClass` |  | N04b §doc |
| `BotLastBlindEffectModifierClass.cs:30` | `BotLastBlindEffectModifierClass` | construtor | `BotLastBlindEffectModifierClass` |  | N04b §doc |
| `GClass275.cs:10` | `GClass275` | campo | `SilentUntil` | public | N04b §doc |
| `GClass275.cs:12` | `GClass275` | campo | `WithTalk` | public | N04b §doc |
| `GClass275.cs:15` | `GClass275` | campo | `Int_0` | public | N04b §doc |
| `GClass275.cs:18` | `GClass275` | campo | `action_0` | private | N04b §doc |
| `GClass275.cs:50` | `GClass275` | construtor | `GClass275` |  | N04b §doc |
| `GClass275.cs:55` | `GClass275` | método | `UpdateNodeByBrain` | public override | N04b §doc |
| `GClass275.cs:90` | `GClass275` | método | `method_0` | public | N04b §doc |
| `ShootData.cs:10` | `ShootData` | campo | `Owner` | public | N04b §doc |
| `ShootData.cs:13` | `ShootData` | campo | `Player` | public | N04b §doc |
| `ShootData.cs:16` | `ShootData` | campo | `NextFingerUpTime` | public | N04b §doc |
| `ShootData.cs:19` | `ShootData` | campo | `TimeFingerDown` | public | N04b §doc |
| `ShootData.cs:22` | `ShootData` | campo | `TriggersTimeToRun` | public | N04b §doc |
| `ShootData.cs:25` | `ShootData` | campo | `TriggersDownBetweenStops` | public | N04b §doc |
| `ShootData.cs:28` | `ShootData` | campo | `NextFingerDownCan` | public | N04b §doc |
| `ShootData.cs:31` | `ShootData` | campo | `RecoilData` | public | N04b §doc |
| `ShootData.cs:34` | `ShootData` | campo | `GameWorld` | public | N04b §doc |
| `ShootData.cs:37` | `ShootData` | campo | `WeaponRootOffset_1` | public | N04b §doc |
| `ShootData.cs:40` | `ShootData` | campo | `NextLongWaitBegin` | public | N04b §doc |
| `ShootData.cs:42` | `ShootData` | propriedade | `WeaponRootOffset` | public | N04b §doc |
| `ShootData.cs:45` | `ShootData` | propriedade | `LastTriggerPressd` | public | N04b §doc |
| `ShootData.cs:47` | `ShootData` | propriedade | `ShootController` | public | N04b §doc |
| `ShootData.cs:50` | `ShootData` | propriedade | `Shooting` | public | N04b §doc |
| `ShootData.cs:52` | `ShootData` | propriedade | `BotGlobalAimingSettings_0` | public | N04b §doc |
| `ShootData.cs:55` | `ShootData` | propriedade | `CanShootByState` | public | N04b §doc |
| `ShootData.cs:57` | `ShootData` | campo | `OnTriggerPressed` | public | N04b §doc |
| `ShootData.cs:59` | `ShootData` | construtor | `ShootData` |  | N04b §doc |
| `ShootData.cs:68` | `ShootData` | método | `Activate` | public | N04b §doc |
| `ShootData.cs:83` | `ShootData` | método | `SetCanShootByState` | public | N04b §doc |
| `ShootData.cs:88` | `ShootData` | método | `method_0` | public | N04b §doc |
| `ShootData.cs:93` | `ShootData` | método | `method_1` | public | N04b §doc |
| `ShootData.cs:121` | `ShootData` | método | `NullShootsBetween` | public | N04b §doc |
| `ShootData.cs:126` | `ShootData` | método | `ManualUpdate` | public | N04b §doc |
| `ShootData.cs:142` | `ShootData` | método | `CheckFriendlyFire` | public | N04b §doc |
| `ShootData.cs:164` | `ShootData` | método | `Shoot` | public | N04b §doc |
| `ShootData.cs:230` | `ShootData` | método | `ShootDoneWeapon` | public | N04b §doc |
| `ShootData.cs:237` | `ShootData` | método | `EndShoot` | public | N04b §doc |
| `ShootData.cs:247` | `ShootData` | método | `IsManySHootsOnAttack` | public | N04b §doc |
| `ShootData.cs:252` | `ShootData` | método | `method_2` | public | N04b §doc |
| `ShootData.cs:262` | `ShootData` | método | `method_3` | public | N04b §doc |
| `ShootData.cs:304` | `ShootData` | método | `method_4` | public | N04b §doc |
| `ShootData.cs:309` | `ShootData` | método | `method_5` | public | N04b §doc |
| `ShootData.cs:328` | `ShootData` | método | `Dispose` | public | N04b §doc |
| `ShootData.cs:333` | `ShootData` | método | `method_6` | public | N04b §doc |
| `ShootData.cs:339` | `ShootData` | método | `BlockFor` | public | N04b §doc |
| `RecoilData.cs:8` | `RecoilData` | campo | `RemainRecoilTime` | public | N04b §doc |
| `RecoilData.cs:11` | `RecoilData` | campo | `LastRecoilSetTime` | public | N04b §doc |
| `RecoilData.cs:14` | `RecoilData` | campo | `RecoilOffset_1` | public | N04b §doc |
| `RecoilData.cs:17` | `RecoilData` | campo | `LastRecoilFullOffset` | public | N04b §doc |
| `RecoilData.cs:20` | `RecoilData` | campo | `Owner` | public | N04b §doc |
| `RecoilData.cs:23` | `RecoilData` | campo | `EndRecoilTime` | public | N04b §doc |
| `RecoilData.cs:26` | `RecoilData` | campo | `EndRecoilCheck` | public | N04b §doc |
| `RecoilData.cs:28` | `RecoilData` | propriedade | `RecoilOffset` | public | N04b §doc |
| `RecoilData.cs:30` | `RecoilData` | construtor | `RecoilData` |  | N04b §doc |
| `RecoilData.cs:35` | `RecoilData` | método | `LosingRecoil` | public | N04b §doc |
| `RecoilData.cs:46` | `RecoilData` | método | `CheckEndRecoil` | public | N04b §doc |
| `RecoilData.cs:55` | `RecoilData` | método | `Recoil` | public | N04b §doc |
| `RecoilData.cs:74` | `RecoilData` | método | `Info` | public | N04b §doc |
| `GClass519.cs:11` | `GClass519` | campo | `Bool_0` | public | N04b §doc |
| `GClass519.cs:14` | `GClass519` | campo | `CustomNavigationPoint_0` | public | N04b §doc |
| `GClass519.cs:17` | `GClass519` | campo | `EnemyInfo_0` | public | N04b §doc |
| `GClass519.cs:20` | `GClass519` | campo | `Float_0` | public | N04b §doc |
| `GClass519.cs:23` | `GClass519` | campo | `Nullable_0` | public | N04b §doc |
| `GClass519.cs:26` | `GClass519` | campo | `Float_1` | public | N04b §doc |
| `GClass519.cs:30` | `GClass519` | campo | `Bool_1` | public | N04b §doc |
| `GClass519.cs:46` | `GClass519` | propriedade | `PointToSuppressFrom` | public | N04b §doc |
| `GClass519.cs:48` | `GClass519` | construtor | `GClass519` |  | N04b §doc |
| `GClass519.cs:53` | `GClass519` | método | `DeltaLastSupperss` | public | N04b §doc |
| `GClass519.cs:58` | `GClass519` | método | `Activate` | public abstract | N04b §doc |
| `GClass519.cs:60` | `GClass519` | método | `method_0` | public | N04b §doc |
| `GClass519.cs:71` | `GClass519` | método | `method_1` | public | N04b §doc |
| `GClass519.cs:82` | `GClass519` | método | `GetPoint` | public virtual | N04b §doc |
| `GClass519.cs:106` | `GClass519` | método | `method_2` | public | N04b §doc |
| `GClass519.cs:114` | `GClass519` | método | `Dispose` | public abstract | N04b §doc |
| `BotSuppressShoot.cs:10` | `BotSuppressShoot` | campo | `Shoots` | public | N04b §doc |
| `BotSuppressShoot.cs:13` | `BotSuppressShoot` | campo | `CanShootLastTime` | public | N04b §doc |
| `BotSuppressShoot.cs:16` | `BotSuppressShoot` | campo | `NextShootTimeCheck` | public | N04b §doc |
| `BotSuppressShoot.cs:19` | `BotSuppressShoot` | campo | `Points` | public | N04b §doc |
| `BotSuppressShoot.cs:22` | `BotSuppressShoot` | campo | `ShootIndex` | public | N04b §doc |
| `BotSuppressShoot.cs:25` | `BotSuppressShoot` | campo | `LimitShots` | public | N04b §doc |
| `BotSuppressShoot.cs:27` | `BotSuppressShoot` | construtor | `BotSuppressShoot` |  | N04b §doc |
| `BotSuppressShoot.cs:32` | `BotSuppressShoot` | método | `Init` | public | N04b §doc |
| `BotSuppressShoot.cs:40` | `BotSuppressShoot` | método | `InitToPoint` | public | N04b §doc |
| `BotSuppressShoot.cs:48` | `BotSuppressShoot` | método | `InitToPoints` | public | N04b §doc |
| `BotSuppressShoot.cs:60` | `BotSuppressShoot` | método | `Activate` | public override | N04b §doc |
| `BotSuppressShoot.cs:65` | `BotSuppressShoot` | método | `ManualUpdate` | public | N04b §doc |
| `BotSuppressShoot.cs:73` | `BotSuppressShoot` | método | `method_3` | public | N04b §doc |
| `BotSuppressShoot.cs:99` | `BotSuppressShoot` | método | `Dispose` | public override | N04b §doc |
| `BotDogFight.cs:10` | `BotDogFight` | campo | `DIST_TO_BACK` | public const | N04b §doc |
| `BotDogFight.cs:13` | `BotDogFight` | campo | `NextRecalc` | public | N04b §doc |
| `BotDogFight.cs:16` | `BotDogFight` | campo | `PosibleCheckCanGo` | public | N04b §doc |
| `BotDogFight.cs:19` | `BotDogFight` | campo | `PursuitInProgress` | public | N04b §doc |
| `BotDogFight.cs:22` | `BotDogFight` | campo | `PathCached` | public | N04b §doc |
| `BotDogFight.cs:25` | `BotDogFight` | propriedade | `DogFightState` | public | N04b §doc |
| `BotDogFight.cs:27` | `BotDogFight` | construtor | `BotDogFight` |  | N04b §doc |
| `BotDogFight.cs:33` | `BotDogFight` | método | `method_0` | public | N04b §doc |
| `BotDogFight.cs:38` | `BotDogFight` | método | `method_1` | public | N04b §doc |
| `BotDogFight.cs:75` | `BotDogFight` | método | `ShallStartCauseHavePlace` | public | N04b §doc |
| `BotDogFight.cs:86` | `BotDogFight` | método | `ManualUpdate` | public | N04b §doc |
| `BotDogFight.cs:138` | `BotDogFight` | método | `Fight` | public | N04b §doc |
| `BotDogFight.cs:167` | `BotDogFight` | método | `method_2` | public | N04b §doc |
| `BotWeaponManager.cs:13` | `BotWeaponManager` | campo | `PresetCollection` | public | N04b §doc |
| `BotWeaponManager.cs:16` | `BotWeaponManager` | campo | `Info` | public | N04b §doc |
| `BotWeaponManager.cs:19` | `BotWeaponManager` | campo | `CurrentWeaponInfo` | public | N04b §doc |
| `BotWeaponManager.cs:22` | `BotWeaponManager` | campo | `PeriodCheckAutoFire` | public | N04b §doc |
| `BotWeaponManager.cs:25` | `BotWeaponManager` | campo | `BLOCK_AUTO_FIRE_PERIOD` | public const | N04b §doc |
| `BotWeaponManager.cs:28` | `BotWeaponManager` | campo | `CanBeAutomatic` | public | N04b §doc |
| `BotWeaponManager.cs:31` | `BotWeaponManager` | campo | `IsScatteringFixed` | public | N04b §doc |
| `BotWeaponManager.cs:33` | `BotWeaponManager` | campo | `CriticalBulletCount` | public | N04b §doc |
| `BotWeaponManager.cs:36` | `BotWeaponManager` | campo | `BlockAutoFireUntil` | public | N04b §doc |
| `BotWeaponManager.cs:39` | `BotWeaponManager` | campo | `Disposed` | public | N04b §doc |
| `BotWeaponManager.cs:41` | `BotWeaponManager` | propriedade | `WeaponAIPreset` | public | N04b §doc |
| `BotWeaponManager.cs:44` | `BotWeaponManager` | propriedade | `Selector` | public | N04b §doc |
| `BotWeaponManager.cs:47` | `BotWeaponManager` | propriedade | `Melee` | public | N04b §doc |
| `BotWeaponManager.cs:50` | `BotWeaponManager` | propriedade | `Stationary` | public | N04b §doc |
| `BotWeaponManager.cs:53` | `BotWeaponManager` | propriedade | `Grenades` | public | N04b §doc |
| `BotWeaponManager.cs:55` | `BotWeaponManager` | propriedade | `Single_0` | public | N04b §doc |
| `BotWeaponManager.cs:57` | `BotWeaponManager` | propriedade | `Single_1` | public | N04b §doc |
| `BotWeaponManager.cs:60` | `BotWeaponManager` | propriedade | `UnderbarrelLauncherController` | public | N04b §doc |
| `BotWeaponManager.cs:63` | `BotWeaponManager` | propriedade | `Malfunctions` | public | N04b §doc |
| `BotWeaponManager.cs:65` | `BotWeaponManager` | propriedade | `IsMelee` | public | N04b §doc |
| `BotWeaponManager.cs:68` | `BotWeaponManager` | propriedade | `ShootController` | public | N04b §doc |
| `BotWeaponManager.cs:70` | `BotWeaponManager` | propriedade | `Reload` | public | N04b §doc |
| `BotWeaponManager.cs:121` | `BotWeaponManager` | propriedade | `IsReady` | public | N04b §doc |
| `BotWeaponManager.cs:123` | `BotWeaponManager` | propriedade | `HaveBullets` | public | N04b §doc |
| `BotWeaponManager.cs:137` | `BotWeaponManager` | propriedade | `IsNowAutomatic` | public | N04b §doc |
| `BotWeaponManager.cs:140` | `BotWeaponManager` | propriedade | `AmbushDistance` | public | N04b §doc |
| `BotWeaponManager.cs:143` | `BotWeaponManager` | propriedade | `IsCloseWeapon` | public | N04b §doc |
| `BotWeaponManager.cs:145` | `BotWeaponManager` | propriedade | `IsWeaponReady` | public | N04b §doc |
| `BotWeaponManager.cs:147` | `BotWeaponManager` | campo | `WeaponHandsChangedEvent` | public | N04b §doc |
| `BotWeaponManager.cs:149` | `BotWeaponManager` | método | `method_0` | public | N04b §doc |
| `BotWeaponManager.cs:157` | `BotWeaponManager` | construtor | `BotWeaponManager` |  | N04b §doc |
| `BotWeaponManager.cs:187` | `BotWeaponManager` | método | `Activate` | public virtual | N04b §doc |
| `BotWeaponManager.cs:198` | `BotWeaponManager` | método | `method_1` | public | N04b §doc |
| `BotWeaponManager.cs:206` | `BotWeaponManager` | método | `method_2` | public | N04b §doc |
| `BotWeaponManager.cs:214` | `BotWeaponManager` | método | `method_3` | public | N04b §doc |
| `BotWeaponManager.cs:223` | `BotWeaponManager` | método | `PreActivate` | public | N04b §doc |
| `BotWeaponManager.cs:230` | `BotWeaponManager` | método | `StationaryTaken` | public | N04b §doc |
| `BotWeaponManager.cs:235` | `BotWeaponManager` | método | `ManualUpdate` | public virtual | N04b §doc |
| `BotWeaponManager.cs:245` | `BotWeaponManager` | método | `CheckCurMainWeapon` | public | N04b §doc |
| `BotWeaponManager.cs:261` | `BotWeaponManager` | método | `UpdateWeaponsList` | public | N04b §doc |
| `BotWeaponManager.cs:266` | `BotWeaponManager` | método | `CheckWeaponReady` | public | N04b §doc |
| `BotWeaponManager.cs:274` | `BotWeaponManager` | método | `InIdleState` | public | N04b §doc |
| `BotWeaponManager.cs:283` | `BotWeaponManager` | método | `UpdateHandsController` | public | N04b §doc |
| `BotWeaponManager.cs:304` | `BotWeaponManager` | método | `method_4` | public | N04b §doc |
| `BotWeaponManager.cs:359` | `BotWeaponManager` | método | `method_5` | public | N04b §doc |
| `BotWeaponManager.cs:364` | `BotWeaponManager` | método | `method_6` | public | N04b §doc |
| `BotWeaponManager.cs:373` | `BotWeaponManager` | método | `method_7` | public | N04b §doc |
| `BotWeaponManager.cs:416` | `BotWeaponManager` | método | `Dispose` | public | N04b §doc |
| `BotWeaponManager.cs:440` | `BotWeaponManager` | método | `TryReloadWeaponOrUnderbarrelLauncher` | public | N04b §doc |
| `BotWeaponManager.cs:455` | `BotWeaponManager` | método | `CanChangeHands` | public | N04b §doc |
| `BotLight.cs:11` | `BotLight` | campo | `DELAY` | public const | N04b §doc |
| `BotLight.cs:14` | `BotLight` | campo | `HaveLight` | public | N04b §doc |
| `BotLight.cs:17` | `BotLight` | campo | `CanUseNow` | public | N04b §doc |
| `BotLight.cs:20` | `BotLight` | campo | `IsInDarkPlace_1` | public | N04b §doc |
| `BotLight.cs:23` | `BotLight` | campo | `CurLightDist` | public | N04b §doc |
| `BotLight.cs:26` | `BotLight` | campo | `FirearmController` | public | N04b §doc |
| `BotLight.cs:29` | `BotLight` | campo | `NextTimeUpdaDist` | public | N04b §doc |
| `BotLight.cs:32` | `BotLight` | campo | `LightMod` | public | N04b §doc |
| `BotLight.cs:35` | `BotLight` | campo | `NextCanToggleTime` | public | N04b §doc |
| `BotLight.cs:38` | `BotLight` | campo | `Stroboscope_1` | public | N04b §doc |
| `BotLight.cs:40` | `BotLight` | propriedade | `Stroboscope` | public | N04b §doc |
| `BotLight.cs:83` | `BotLight` | propriedade | `CanUseBySettings` | public | N04b §doc |
| `BotLight.cs:85` | `BotLight` | método | `UpdateStrope` | public | N04b §doc |
| `BotLight.cs:90` | `BotLight` | construtor | `BotLight` |  | N04b §doc |
| `BotLight.cs:96` | `BotLight` | método | `UpdateLightEnable` | public | N04b §doc |
| `BotLight.cs:123` | `BotLight` | método | `FindLight` | public | N04b §doc |
| `BotLight.cs:137` | `BotLight` | método | `TurnOff` | public | N04b §doc |
| `BotLight.cs:157` | `BotLight` | método | `TurnOn` | public | N04b §doc |
| `BotLight.cs:177` | `BotLight` | método | `method_0` | public | N04b §doc |
| `BotLight.cs:185` | `BotLight` | método | `method_1` | public | N04b §doc |
