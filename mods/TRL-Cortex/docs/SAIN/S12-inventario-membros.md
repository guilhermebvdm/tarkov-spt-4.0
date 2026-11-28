# Inventário — SAIN 4.4.3 — S12

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **21** · Linhas: **2487**
- Tipos: **21**
- Ocorrências de patch (atributos + alvos): **1**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/BotBackpackDropClass.cs` | 111 | BotBackpackDropClas| S12 | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs` | 62 | BotWeightManagemen| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs` | 142 | AimHitEffectClas| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs` | 77 | BodyPartHitEffectClas| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs` | 56 | BodyPartStatu| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs` | 51 | BotHitByEnemyClas| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs` | 121 | BotSurger| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/EInjurySeverity.cs` | 9 | EInjurySeverit| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs` | 105 | SAINBotHitReactio| S12 | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs` | 245 | SAINBotMedicalClas| S12 | S12 §doc |
| `SAIN/Classes/Bot/Memory/EExtractReason.cs` | 10 | EExtractReaso| S12 | S12 §doc |
| `SAIN/Classes/Bot/Memory/EExtractStatus.cs` | 10 | EExtractStatu| S12 | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs` | 56 | HealthTracke| S12 | S12 §doc |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs` | 35 | LocationTracke| S12 | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs` | 12 | SAINExtrac| S12 | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs` | 87 | SAINMemoryClas| S12 | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs` | 404 | BotExtractManage| S12 | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs` | 136 | SAINWeatherClas| S12 | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs` | 121 | TimeClas| S12 | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs` | 403 | ExtractPositionFinde| S12 | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs` | 234 | ExtractFinderComponen| S12 | S12 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:10` | class | `BotBackpackDropClass` | public | BotComponentClassBase | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs:10` | class | `BotWeightManagement` | public | BotComponentClassBase | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:9` | class | `AimHitEffectClass` | public | BotBase | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:7` | class | `BodyPartHitEffectClass` | public | BotBase | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:5` | class | `BodyPartStatus` | public |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:6` | class | `BotHitByEnemyClass` | public | BotBase | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:7` | class | `BotSurgery` | public | BotBase | S12 §doc |
| `SAIN/Classes/Bot/Medical/EInjurySeverity.cs:3` | enum | `EInjurySeverity` | public |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:10` | class | `SAINBotHitReaction` | public | BotBase | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:13` | class | `SAINBotMedicalClass` | public | BotComponentClassBase | S12 §doc |
| `SAIN/Classes/Bot/Memory/EExtractReason.cs:3` | enum | `EExtractReason` | public |  | S12 §doc |
| `SAIN/Classes/Bot/Memory/EExtractStatus.cs:3` | enum | `EExtractStatus` | public |  | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:8` | class | `HealthTracker` | public | BotBase | S12 §doc |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:7` | class | `LocationTracker` | public | BotBase | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:6` | class | `SAINExtract` | public |  | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:8` | class | `SAINMemoryClass` | public | BotComponentClassBase | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:14` | class | `BotExtractManager` | public | BotManagerBase(botController) | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:7` | class | `SAINWeatherClass` | public | BotManagerBase | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:9` | class | `TimeClass` | public | BotManagerBase | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:13` | class | `ExtractPositionFinder` | public |  | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:13` | class | `ExtractFinderComponent` | public | MonoBehaviour | S12 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/ExtractPositionFinder.cs:18` | `ExtractPositionFinder` | alvo | `AccessTools.Field(typeof(ExfiltrationPoint), "_collider")` | S12 §doc |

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
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:12` | `BotBackpackDropClass` | construtor | `BotBackpackDropClass` |  | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:18` | `BotBackpackDropClass` | método | `ManualUpdate` | public override | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:37` | `BotBackpackDropClass` | método | `DropBackpack` | public | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:57` | `BotBackpackDropClass` | método | `ExecuteDrop` | private | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:66` | `BotBackpackDropClass` | campo | `_dropCoroutine` | private | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:68` | `BotBackpackDropClass` | método | `ExecuteBackpackDrop` | private | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:91` | `BotBackpackDropClass` | propriedade | `BackpackStatus` | public | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:98` | `BotBackpackDropClass` | método | `RetreiveBackpack` | public | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:108` | `BotBackpackDropClass` | propriedade | `DroppedBackpack` | public | S12 §doc |
| `SAIN/Classes/Bot/BotBackpackDropClass.cs:110` | `BotBackpackDropClass` | propriedade | `BackpackDropPosition` | public | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs:12` | `BotWeightManagement` | construtor | `BotWeightManagement` |  | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs:18` | `BotWeightManagement` | método | `Init` | public override | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs:29` | `BotWeightManagement` | método | `GetSlots` | private | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs:38` | `BotWeightManagement` | método | `GetBotTotalWeight` | private | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs:46` | `BotWeightManagement` | campo | `_slots` | private readonly | S12 §doc |
| `SAIN/Classes/Bot/BotWeightManagement.cs:48` | `BotWeightManagement` | campo | `_botEquipmentSlots` | public static readonly | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:11` | `AimHitEffectClass` | campo | `_affectVector` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:12` | `AimHitEffectClass` | campo | `_affectAmount` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:13` | `AimHitEffectClass` | campo | `_finishDelay` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:14` | `AimHitEffectClass` | campo | `_affectActive` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:15` | `AimHitEffectClass` | campo | `_timeFinished` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:62` | `AimHitEffectClass` | construtor | `AimHitEffectClass` |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:65` | `AimHitEffectClass` | método | `ApplyEffect` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:78` | `AimHitEffectClass` | método | `calcDamageMod` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:89` | `AimHitEffectClass` | método | `getHitReactionDir` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:103` | `AimHitEffectClass` | método | `GetHit` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:128` | `AimHitEffectClass` | método | `decayAffect` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:9` | `BodyPartHitEffectClass` | propriedade | `LeftArmInjury` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:10` | `BodyPartHitEffectClass` | propriedade | `RightArmInjury` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:11` | `BodyPartHitEffectClass` | propriedade | `HitReaction` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:13` | `BodyPartHitEffectClass` | construtor | `BodyPartHitEffectClass` |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:16` | `BodyPartHitEffectClass` | método | `ManualUpdate` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:24` | `BodyPartHitEffectClass` | método | `checkArmInjuries` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:31` | `BodyPartHitEffectClass` | método | `GetHit` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:55` | `BodyPartHitEffectClass` | método | `GetHitInLegs` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:60` | `BodyPartHitEffectClass` | método | `GetHitInArms` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:66` | `BodyPartHitEffectClass` | método | `GetHitInCenter` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:71` | `BodyPartHitEffectClass` | método | `GetHitInHead` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:76` | `BodyPartHitEffectClass` | campo | `_updateHealthTime` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:7` | `BodyPartStatus` | construtor | `BodyPartStatus` |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:18` | `BodyPartStatus` | campo | `_bodyPart` | private readonly | S12 §doc |
| `SAIN/Classes/Bot/Medical/BodyPartStatus.cs:19` | `BodyPartStatus` | campo | `_hitReaction` | private readonly | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:8` | `BotHitByEnemyClass` | propriedade | `EnemyWhoLastShotMe` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:10` | `BotHitByEnemyClass` | construtor | `BotHitByEnemyClass` |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:16` | `BotHitByEnemyClass` | método | `Init` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:22` | `BotHitByEnemyClass` | método | `GetHit` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:38` | `BotHitByEnemyClass` | método | `clearEnemy` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:46` | `BotHitByEnemyClass` | método | `Dispose` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:9` | `BotSurgery` | construtor | `BotSurgery` |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:28` | `BotSurgery` | método | `StartSurgery` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:30` | `BotSurgery` | propriedade | `SurgeryStartTime` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:32` | `BotSurgery` | campo | `_surgeryStarted` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:34` | `BotSurgery` | propriedade | `AreaClearForSurgery` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:36` | `BotSurgery` | método | `CheckAreaClearForSurgery` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:41` | `BotSurgery` | método | `CheckCanStartUsingKit` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:46` | `BotSurgery` | método | `CheckEnemies` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:51` | `BotSurgery` | campo | `minPathDist` | const | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:52` | `BotSurgery` | campo | `minTimeSinceLastKnown` | const | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:53` | `BotSurgery` | campo | `minTimeSinceSeen` | const | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:84` | `BotSurgery` | método | `checkEnemies` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:99` | `BotSurgery` | método | `checkThisEnemy` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:119` | `BotSurgery` | campo | `_allClear` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/BotSurgery.cs:120` | `BotSurgery` | campo | `_nextCheckEnemiesTime` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:12` | `SAINBotHitReaction` | propriedade | `HitReaction` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:18` | `SAINBotHitReaction` | propriedade | `BodyHitEffect` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:20` | `SAINBotHitReaction` | propriedade | `AimHitEffect` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:22` | `SAINBotHitReaction` | construtor | `SAINBotHitReaction` |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:37` | `SAINBotHitReaction` | método | `addPart` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:42` | `SAINBotHitReaction` | método | `ManualUpdate` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:48` | `SAINBotHitReaction` | propriedade | `LeftArmInjury` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:49` | `SAINBotHitReaction` | propriedade | `RightArmInjury` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:56` | `SAINBotHitReaction` | método | `Dispose` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:64` | `SAINBotHitReaction` | método | `GetHit` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:70` | `SAINBotHitReaction` | campo | `StunDamageThreshold` | private const | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:71` | `SAINBotHitReaction` | campo | `BaseStunTime` | private const | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:73` | `SAINBotHitReaction` | campo | `TimeStunHappened` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:74` | `SAINBotHitReaction` | campo | `StunTime` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:97` | `SAINBotHitReaction` | campo | `_isStunned` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:99` | `SAINBotHitReaction` | método | `IsStunnedFromDamage` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:104` | `SAINBotHitReaction` | campo | `BodyParts` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:15` | `SAINBotMedicalClass` | construtor | `SAINBotMedicalClass` |  | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:24` | `SAINBotMedicalClass` | propriedade | `Surgery` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:25` | `SAINBotMedicalClass` | propriedade | `HitReaction` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:26` | `SAINBotMedicalClass` | propriedade | `HitByEnemy` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:28` | `SAINBotMedicalClass` | campo | `allSlots` | private static readonly | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:36` | `SAINBotMedicalClass` | método | `FindHealingItems` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:48` | `SAINBotMedicalClass` | método | `TryUseMedItem` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:77` | `SAINBotMedicalClass` | método | `SelectItemToUse` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:100` | `SAINBotMedicalClass` | método | `FindPainKiller` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:111` | `SAINBotMedicalClass` | método | `OnHealthEffectStarted` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:130` | `SAINBotMedicalClass` | campo | `_fullRefreshFreq` | private const | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:131` | `SAINBotMedicalClass` | campo | `_nextFullRefreshTime` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:133` | `SAINBotMedicalClass` | método | `UpdateAvailableMeds` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:177` | `SAINBotMedicalClass` | propriedade | `Meds` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:179` | `SAINBotMedicalClass` | campo | `_availableHealingItems` | private readonly | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:181` | `SAINBotMedicalClass` | método | `TryCancelHeal` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:192` | `SAINBotMedicalClass` | campo | `_nextCancelTime` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:193` | `SAINBotMedicalClass` | campo | `_cancelFreq` | private | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:195` | `SAINBotMedicalClass` | método | `Init` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:206` | `SAINBotMedicalClass` | método | `ManualUpdate` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:214` | `SAINBotMedicalClass` | método | `Dispose` | public override | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:232` | `SAINBotMedicalClass` | método | `GetHit` | public | S12 §doc |
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:240` | `SAINBotMedicalClass` | propriedade | `TimeLastShot` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:10` | `HealthTracker` | campo | `HealthStatusChanged` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:31` | `HealthTracker` | propriedade | `HealthStatus` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:32` | `HealthTracker` | propriedade | `OnPainKillers` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:34` | `HealthTracker` | construtor | `HealthTracker` |  | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:37` | `HealthTracker` | método | `ManualUpdate` | public override | S12 §doc |
| `SAIN/Classes/Bot/Memory/HealthTracker.cs:55` | `HealthTracker` | campo | `_nextHealthUpdateTime` | private | S12 §doc |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:19` | `LocationTracker` | propriedade | `IsIndoors` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:21` | `LocationTracker` | construtor | `LocationTracker` |  | S12 §doc |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:24` | `LocationTracker` | método | `ManualUpdate` | public override | S12 §doc |
| `SAIN/Classes/Bot/Memory/LocationTracker.cs:34` | `LocationTracker` | campo | `_checkIndoorsTime` | private | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:8` | `SAINExtract` | propriedade | `ExfilPosition` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:9` | `SAINExtract` | propriedade | `ExfilPoint` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:10` | `SAINExtract` | propriedade | `ExtractReason` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINExtract.cs:11` | `SAINExtract` | propriedade | `ExtractStatus` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:10` | `SAINMemoryClass` | propriedade | `LastUnderFireSource` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:11` | `SAINMemoryClass` | propriedade | `LastUnderFireEnemy` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:12` | `SAINMemoryClass` | propriedade | `UnderFireFromPosition` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:14` | `SAINMemoryClass` | propriedade | `Extract` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:15` | `SAINMemoryClass` | propriedade | `Health` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:16` | `SAINMemoryClass` | propriedade | `Location` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:18` | `SAINMemoryClass` | construtor | `SAINMemoryClass` |  | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:26` | `SAINMemoryClass` | método | `Init` | public override | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:32` | `SAINMemoryClass` | método | `ManualUpdate` | public override | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:40` | `SAINMemoryClass` | método | `Dispose` | public override | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:46` | `SAINMemoryClass` | método | `SetUnderFire` | public | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:59` | `SAINMemoryClass` | método | `clearEnemy` | private | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:68` | `SAINMemoryClass` | método | `checkResetUnderFire` | private | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:77` | `SAINMemoryClass` | método | `resetUnderFire` | private | S12 §doc |
| `SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:86` | `SAINMemoryClass` | campo | `_nextCheckDeadTime` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:16` | `BotExtractManager` | propriedade | `TotalRaidTime` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:18` | `BotExtractManager` | método | `Update` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:34` | `BotExtractManager` | método | `LogExtractionOfBot` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:41` | `BotExtractManager` | campo | `ExtractedBots` | public readonly | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:42` | `BotExtractManager` | campo | `BotExtractionInfos` | public readonly | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:44` | `BotExtractManager` | campo | `exfilActivationTimes` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:46` | `BotExtractManager` | método | `HasExfilBeenActivated` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:64` | `BotExtractManager` | método | `GetTimeRemainingForExfil` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:74` | `BotExtractManager` | método | `GetExfilTime` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:104` | `BotExtractManager` | campo | `exfilSearchRetryDelay` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:105` | `BotExtractManager` | campo | `botExfilSearchRetryTime` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:107` | `BotExtractManager` | método | `ResetExfilSearchTime` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:119` | `BotExtractManager` | método | `TryFindExfilForBot` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:193` | `BotExtractManager` | método | `IsBotAllowedToExfil` | public static | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:203` | `BotExtractManager` | método | `TryAssignExfilForBot` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:211` | `BotExtractManager` | propriedade | `MinDistanceToExtract` | public static | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:213` | `BotExtractManager` | método | `SelectExfilForBot` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:287` | `BotExtractManager` | método | `CanBotsUseExtract` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:337` | `BotExtractManager` | método | `TryAssignSquadExfil` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:384` | `BotExtractManager` | campo | `CheckRaidProgressTimer` | private | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:385` | `BotExtractManager` | propriedade | `TimeRemaining` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:386` | `BotExtractManager` | propriedade | `PercentageRemaining` | public | S12 §doc |
| `SAIN/Classes/BotManager/BotExtractManager.cs:388` | `BotExtractManager` | método | `CheckTimeRemaining` | private | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:9` | `SAINWeatherClass` | campo | `WEATHER_VISION_UPDATE_FREQ` | public readonly | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:10` | `SAINWeatherClass` | campo | `WEATHER_RAINSOUND_UPDATE_FREQ` | public readonly | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:12` | `SAINWeatherClass` | propriedade | `VisionDistanceModifier` | public | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:14` | `SAINWeatherClass` | propriedade | `GainSightModifier` | public | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:16` | `SAINWeatherClass` | propriedade | `RainSoundModifierOutdoor` | public | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:17` | `SAINWeatherClass` | propriedade | `RainSoundModifierIndoor` | public | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:19` | `SAINWeatherClass` | propriedade | `Instance` | public static | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:21` | `SAINWeatherClass` | construtor | `SAINWeatherClass` |  | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:27` | `SAINWeatherClass` | método | `Update` | public | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:51` | `SAINWeatherClass` | método | `CalcWeatherVisibility` | private | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:71` | `SAINWeatherClass` | método | `FogModifier` | private | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:79` | `SAINWeatherClass` | método | `RainModifier` | private | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:107` | `SAINWeatherClass` | método | `CloudsModifier` | private | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:134` | `SAINWeatherClass` | campo | `_rainCheckTime` | private | S12 §doc |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs:135` | `SAINWeatherClass` | campo | `_weatherCheckTime` | private | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:11` | `TimeClass` | campo | `TIME_CALC_FREQ` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:13` | `TimeClass` | campo | `OnTimeUpdated` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:15` | `TimeClass` | propriedade | `VisibilityRatio` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:16` | `TimeClass` | propriedade | `DateTime` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:17` | `TimeClass` | propriedade | `TimeVisionDistanceModifier` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:18` | `TimeClass` | propriedade | `TimeGainSightModifier` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:19` | `TimeClass` | propriedade | `TimeOfDay` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:21` | `TimeClass` | construtor | `TimeClass` |  | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:24` | `TimeClass` | método | `Update` | public | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:63` | `TimeClass` | método | `calcTime` | private static | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:68` | `TimeClass` | método | `getModifier` | private static | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:102` | `TimeClass` | método | `getTimeEnum` | private static | S12 §doc |
| `SAIN/Classes/BotManager/TimeClass.cs:120` | `TimeClass` | campo | `_visUpdateTime` | private | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:15` | `ExtractPositionFinder` | propriedade | `ValidPathFound` | public | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:16` | `ExtractPositionFinder` | propriedade | `ExtractPosition` | public | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:18` | `ExtractPositionFinder` | campo | `colliderField` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:22` | `ExtractPositionFinder` | campo | `initialColliderTestPointDensityFactor` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:24` | `ExtractPositionFinder` | campo | `minColliderTestPointDensityFactor` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:25` | `ExtractPositionFinder` | campo | `maxColliderTestPoints` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:29` | `ExtractPositionFinder` | campo | `defaultExtractNavMeshSearchRadius` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:31` | `ExtractPositionFinder` | campo | `maxExtractNavMeshSearchRadius` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:36` | `ExtractPositionFinder` | campo | `finalExtractNavMeshSearchRadiusAddition` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:42` | `ExtractPositionFinder` | campo | `pathEndpointHeightDeprioritizationFactor` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:45` | `ExtractPositionFinder` | campo | `minDistanceBetweenPathEndpoints` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:48` | `ExtractPositionFinder` | campo | `maxPathEndpoints` | private static | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:50` | `ExtractPositionFinder` | campo | `ex` | private | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:51` | `ExtractPositionFinder` | campo | `pathEndpoints` | private readonly | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:52` | `ExtractPositionFinder` | campo | `sortedNavMeshPoints` | private readonly | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:53` | `ExtractPositionFinder` | campo | `navMeshTestPoints` | private readonly | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:60` | `ExtractPositionFinder` | construtor | `ExtractPositionFinder` |  | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:65` | `ExtractPositionFinder` | método | `SearchForExfilPosition` | public | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:157` | `ExtractPositionFinder` | método | `GetColliderTestPointSearchRadius` | private | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:179` | `ExtractPositionFinder` | método | `FindExtractPositionsOnNavMesh` | private | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:233` | `ExtractPositionFinder` | método | `CreateNavMeshTestPointStack` | private | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:248` | `ExtractPositionFinder` | método | `GetColliderTestPoints` | private | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:303` | `ExtractPositionFinder` | método | `GetColliderTestPointsOnNavMesh` | private | S12 §doc |
| `SAIN/Classes/ExtractPositionFinder.cs:337` | `ExtractPositionFinder` | método | `FindPathEndPoints` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:15` | `ExtractFinderComponent` | propriedade | `IsFindingExtracts` | public | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:17` | `ExtractFinderComponent` | campo | `AllExfils` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:18` | `ExtractFinderComponent` | campo | `AllScavExfils` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:19` | `ExtractFinderComponent` | campo | `ValidExfils` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:20` | `ExtractFinderComponent` | campo | `ValidScavExfils` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:21` | `ExtractFinderComponent` | campo | `extractPositionFinders` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:23` | `ExtractFinderComponent` | campo | `CheckExtractDelay` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:24` | `ExtractFinderComponent` | campo | `NextCheckExtractTime` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:25` | `ExtractFinderComponent` | campo | `hasExfilControl` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:27` | `ExtractFinderComponent` | método | `ManualUpdate` | public | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:52` | `ExtractFinderComponent` | método | `OnDisable` | public | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:57` | `ExtractFinderComponent` | método | `OnGUI` | public | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:92` | `ExtractFinderComponent` | método | `DrawGizmoSpheres` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:113` | `ExtractFinderComponent` | método | `CountValidExfilsForBot` | public | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:118` | `ExtractFinderComponent` | método | `GetValidExfilsForBot` | public | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:123` | `ExtractFinderComponent` | método | `GetExfilControl` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:162` | `ExtractFinderComponent` | método | `FindAllExfils` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:187` | `ExtractFinderComponent` | método | `UpdateValidExfils` | private | S12 §doc |
| `SAIN/Components/ExtractFinderComponent.cs:217` | `ExtractFinderComponent` | método | `GetExtractPositionSearchJob` | private | S12 §doc |
