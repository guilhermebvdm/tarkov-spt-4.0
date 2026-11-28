# Inventário — SAIN 4.4.3 — S09

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **13** · Linhas: **3204**
- Tipos: **13**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/CurrentTargetClass.cs` | 39 | CurrentTargetClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs` | 316 | BotDecisionManage| S09 | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs` | 139 | DogFightDecisionClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs` | 603 | EnemyDecisionClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs` | 131 | SAINDecisionClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs` | 171 | SAINSelfActionClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs` | 736 | SelfActionDecisionClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs` | 299 | SquadDecisionClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs` | 142 | BotDifficultyClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs` | 84 | BotProfil| S09 | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs` | 128 | BotSquadContaine| S09 | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs` | 207 | BotWeaponInfoClas| S09 | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs` | 209 | SAINBotInfoClas| S09 | S09 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/CurrentTargetClass.cs:6` | class | `CurrentTargetClass` | public | BotComponentClassBase | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:12` | class | `BotDecisionManager` | public | BotSubClass<SAINDecisionClass>(decisionClass), IBotClass | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:7` | class | `DogFightDecisionClass` | public | BotBase | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:12` | class | `EnemyDecisionClass` | public | BotBase | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:5` | class | `SAINDecisionClass` | public | BotComponentClassBase | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:7` | class | `SAINSelfActionClass` | public | BotComponentClassBase | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:13` | class | `SelfActionDecisionClass` | public | BotBase | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:10` | class | `SquadDecisionClass` | public | BotBase | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:7` | class | `BotDifficultyClass` | public | BotBase | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:8` | class | `BotProfile` | public | BotBase | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:9` | class | `BotSquadContainer` | public | BotComponentClassBase | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:14` | class | `BotWeaponInfoClass` | public | BotBase | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:12` | class | `SAINBotInfoClass` | public | BotComponentClassBase | S09 §doc |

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
| `SAIN/Classes/Bot/CurrentTargetClass.cs:8` | `CurrentTargetClass` | construtor | `CurrentTargetClass` |  | S09 §doc |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:14` | `CurrentTargetClass` | método | `ManualUpdate` | public override | S09 §doc |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:19` | `CurrentTargetClass` | método | `UpdateGoalTarget` | private | S09 §doc |
| `SAIN/Classes/Bot/CurrentTargetClass.cs:38` | `CurrentTargetClass` | campo | `_updateGoalTargetTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:14` | `BotDecisionManager` | campo | `DECISION_FREQUENCY` | private const | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:16` | `BotDecisionManager` | campo | `OnDecisionMade` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:18` | `BotDecisionManager` | propriedade | `HasDecisionToggle` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:20` | `BotDecisionManager` | propriedade | `CurrentCombatDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:21` | `BotDecisionManager` | propriedade | `PreviousCombatDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:22` | `BotDecisionManager` | propriedade | `CurrentSquadDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:23` | `BotDecisionManager` | propriedade | `PreviousSquadDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:24` | `BotDecisionManager` | propriedade | `CurrentSelfDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:25` | `BotDecisionManager` | propriedade | `PreviousSelfDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:32` | `BotDecisionManager` | propriedade | `ChangeDecisionTime` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:38` | `BotDecisionManager` | método | `Init` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:44` | `BotDecisionManager` | método | `ManualUpdate` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:53` | `BotDecisionManager` | método | `Dispose` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:59` | `BotDecisionManager` | método | `shallTagillaHammerAttack` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:105` | `BotDecisionManager` | método | `getDecision` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:181` | `BotDecisionManager` | método | `SetDecisions` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:216` | `BotDecisionManager` | método | `checkForNewDecision` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:255` | `BotDecisionManager` | campo | `_lastDecisionEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:257` | `BotDecisionManager` | método | `ResetDecisions` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:267` | `BotDecisionManager` | método | `resetDecisions` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:275` | `BotDecisionManager` | método | `ContinueMoveToCover` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs:315` | `BotDecisionManager` | campo | `_nextGetDecisionTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:14` | `DogFightDecisionClass` | construtor | `DogFightDecisionClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:20` | `DogFightDecisionClass` | método | `Init` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:26` | `DogFightDecisionClass` | método | `Dispose` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:32` | `DogFightDecisionClass` | método | `CheckShallDogFight` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:102` | `DogFightDecisionClass` | método | `ShallDogfightEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:113` | `DogFightDecisionClass` | método | `shallClearDogfightTarget` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:128` | `DogFightDecisionClass` | campo | `_changeDFTargetTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:130` | `DogFightDecisionClass` | campo | `_lastDogFightTarget` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:132` | `DogFightDecisionClass` | método | `checkClear` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:14` | `EnemyDecisionClass` | campo | `RushEnemyMaxPathDistance` | private static readonly | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:15` | `EnemyDecisionClass` | campo | `RushEnemyMaxPathDistanceSprint` | private static readonly | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:16` | `EnemyDecisionClass` | campo | `RushEnemyLowAmmoRatio` | private static readonly | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:17` | `EnemyDecisionClass` | campo | `FREEZE_MAX_DISTANCE` | private const | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:18` | `EnemyDecisionClass` | campo | `FREEZE_MIN_TIMESINCESEEN` | private const | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:19` | `EnemyDecisionClass` | campo | `FREEZE_MAX_TIMESINCEHEARD` | private const | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:21` | `EnemyDecisionClass` | propriedade | `DebugSearchReasons` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:22` | `EnemyDecisionClass` | propriedade | `FrozenDuration` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:23` | `EnemyDecisionClass` | propriedade | `TimeToUnfreeze` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:24` | `EnemyDecisionClass` | propriedade | `DecisionReasons` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:25` | `EnemyDecisionClass` | propriedade | `ShiftCoverComplete` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:26` | `EnemyDecisionClass` | propriedade | `DebugShallSearch` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:28` | `EnemyDecisionClass` | construtor | `EnemyDecisionClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:34` | `EnemyDecisionClass` | método | `GetDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:182` | `EnemyDecisionClass` | método | `CanBeAggressive` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:203` | `EnemyDecisionClass` | método | `shallFreezeAndWait` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:252` | `EnemyDecisionClass` | método | `shallThrowGrenade` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:257` | `EnemyDecisionClass` | método | `shallRushEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:314` | `EnemyDecisionClass` | método | `checkInRangeForRush` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:329` | `EnemyDecisionClass` | método | `shallShiftCover` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:386` | `EnemyDecisionClass` | método | `ContinueShiftCover` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:408` | `EnemyDecisionClass` | método | `shallMoveToEngage` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:442` | `EnemyDecisionClass` | método | `shallShootDistantEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:471` | `EnemyDecisionClass` | método | `shallSearch` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:487` | `EnemyDecisionClass` | método | `shallStandAndShoot` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:599` | `EnemyDecisionClass` | campo | `_nextShootDistTargetTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:600` | `EnemyDecisionClass` | campo | `_endShootDistTargetTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:601` | `EnemyDecisionClass` | campo | `TimeForNewShift` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:602` | `EnemyDecisionClass` | campo | `ShiftResetTimer` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:80` | `SAINDecisionClass` | propriedade | `DecisionManager` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:81` | `SAINDecisionClass` | propriedade | `DogFightDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:82` | `SAINDecisionClass` | propriedade | `SelfActionDecisions` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:83` | `SAINDecisionClass` | propriedade | `EnemyDecisions` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:84` | `SAINDecisionClass` | propriedade | `SquadDecisions` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:86` | `SAINDecisionClass` | construtor | `SAINDecisionClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:97` | `SAINDecisionClass` | método | `Init` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:107` | `SAINDecisionClass` | método | `ManualUpdate` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:117` | `SAINDecisionClass` | método | `Dispose` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:127` | `SAINDecisionClass` | método | `ResetDecisions` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:9` | `SAINSelfActionClass` | construtor | `SAINSelfActionClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:15` | `SAINSelfActionClass` | campo | `_handsBusyTimer` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:16` | `SAINSelfActionClass` | campo | `_nextCheckTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:19` | `SAINSelfActionClass` | método | `ManualUpdate` | public override | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:99` | `SAINSelfActionClass` | método | `DoFirstAid` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:115` | `SAINSelfActionClass` | campo | `_firstAidTimer` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:117` | `SAINSelfActionClass` | método | `DoSurgery` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:133` | `SAINSelfActionClass` | campo | `_trySurgeryTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:135` | `SAINSelfActionClass` | método | `DoStims` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:155` | `SAINSelfActionClass` | campo | `_stimTimer` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:157` | `SAINSelfActionClass` | método | `HaveStimsToHelp` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:162` | `SAINSelfActionClass` | método | `BotCancelReload` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:170` | `SAINSelfActionClass` | campo | `_nextHealTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:15` | `SelfActionDecisionClass` | construtor | `SelfActionDecisionClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:26` | `SelfActionDecisionClass` | método | `GetDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:57` | `SelfActionDecisionClass` | campo | `_lastReloadTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:59` | `SelfActionDecisionClass` | método | `CheckDoReload` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:61` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MIN_PEACE` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:62` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MAX` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:165` | `SelfActionDecisionClass` | método | `TryReload` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:186` | `SelfActionDecisionClass` | método | `CheckReloadRatiosCanReload` | private static | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:236` | `SelfActionDecisionClass` | método | `StartBotHeal` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:240` | `SelfActionDecisionClass` | campo | `TimeSinceShotToBlockHeal` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:272` | `SelfActionDecisionClass` | campo | `_nextCheckHealTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:274` | `SelfActionDecisionClass` | método | `CheckContinueSelfAction` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:303` | `SelfActionDecisionClass` | método | `checkContinueReload` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:350` | `SelfActionDecisionClass` | método | `checkContinueSurgery` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:369` | `SelfActionDecisionClass` | método | `checkContinueFirstAid` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:387` | `SelfActionDecisionClass` | método | `checkContinueStims` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:410` | `SelfActionDecisionClass` | método | `checkDecisionTooLong` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:415` | `SelfActionDecisionClass` | método | `GetCanUseStims` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:426` | `SelfActionDecisionClass` | método | `startUseStims` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:455` | `SelfActionDecisionClass` | método | `startFirstAid` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:476` | `SelfActionDecisionClass` | método | `ShallUseStimsCheckEnemy` | private static | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:508` | `SelfActionDecisionClass` | método | `ShallFirstAidCheckEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:562` | `SelfActionDecisionClass` | método | `CheckReloadByAmmoRemaining` | private static | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:564` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_UPPER` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:569` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_UPPER_DIST_ENEMY_Far` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:570` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_UPPER_DIST_ENEMY_VeryFar` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:572` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:576` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID_DIST_ENEMY_Mid` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:577` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID_DIST_ENEMY_Far` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:578` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MID_DIST_ENEMY_VeryFar` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:580` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:583` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Close` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:584` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Mid` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:585` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Far` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:586` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_LOW_DIST_ENEMY_VeryFar` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:588` | `SelfActionDecisionClass` | campo | `RELOAD_AMMORATIO_MINIMUM_TIMESINCESEEN` | const | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:697` | `SelfActionDecisionClass` | método | `LowOnAmmo` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:715` | `SelfActionDecisionClass` | método | `getAmmoRatio` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:734` | `SelfActionDecisionClass` | campo | `_ammoRatio` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:735` | `SelfActionDecisionClass` | campo | `_nextGetRatioTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:12` | `SquadDecisionClass` | construtor | `SquadDecisionClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:23` | `SquadDecisionClass` | método | `GetDecision` | public | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:48` | `SquadDecisionClass` | método | `EnemyDecision` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:102` | `SquadDecisionClass` | campo | `PushSuppressedEnemyMaxPathDistance` | private static readonly | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:103` | `SquadDecisionClass` | campo | `PushSuppressedEnemyMaxPathDistanceSprint` | private static readonly | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:104` | `SquadDecisionClass` | campo | `PushSuppressedEnemyLowAmmoRatio` | private static readonly | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:106` | `SquadDecisionClass` | método | `shallPushSuppressedEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:159` | `SquadDecisionClass` | método | `shallSuppressEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:184` | `SquadDecisionClass` | método | `shallGroupSearch` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:196` | `SquadDecisionClass` | método | `shallGroupSearch` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:213` | `SquadDecisionClass` | método | `doesMemberShareEnemy` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:227` | `SquadDecisionClass` | método | `shallHelp` | private | S09 §doc |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:246` | `SquadDecisionClass` | método | `shallRegroup` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:9` | `BotDifficultyClass` | propriedade | `GlobalDifficultyModifiers` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:10` | `BotDifficultyClass` | propriedade | `BotDifficultyModifiers` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:11` | `BotDifficultyClass` | propriedade | `PersonalityDifficultyModifiers` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:12` | `BotDifficultyClass` | propriedade | `LocationDifficultyModifiers` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:14` | `BotDifficultyClass` | propriedade | `AggressionModifier` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:15` | `BotDifficultyClass` | propriedade | `HearingDistanceModifier` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:17` | `BotDifficultyClass` | construtor | `BotDifficultyClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:26` | `BotDifficultyClass` | método | `Dispose` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:32` | `BotDifficultyClass` | método | `UpdateSettings` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:44` | `BotDifficultyClass` | método | `createCustomMods` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:65` | `BotDifficultyClass` | método | `applyGlobal` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:79` | `BotDifficultyClass` | método | `applyBot` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:93` | `BotDifficultyClass` | método | `applyLocation` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:111` | `BotDifficultyClass` | método | `applyPersonality` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:125` | `BotDifficultyClass` | método | `apply` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotDifficultyClass.cs:134` | `BotDifficultyClass` | método | `dismiss` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:10` | `BotProfile` | construtor | `BotProfile` |  | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:30` | `BotProfile` | propriedade | `DifficultyModifier` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:31` | `BotProfile` | propriedade | `DifficultyModifierSqrt` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:37` | `BotProfile` | campo | `Name` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:38` | `BotProfile` | campo | `NickName` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:39` | `BotProfile` | campo | `IsBoss` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:40` | `BotProfile` | campo | `IsFollower` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:41` | `BotProfile` | campo | `IsScav` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:42` | `BotProfile` | campo | `IsPMC` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:43` | `BotProfile` | campo | `IsPlayerScav` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:44` | `BotProfile` | campo | `BotDifficulty` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:45` | `BotProfile` | campo | `WildSpawnType` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:46` | `BotProfile` | campo | `Side` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:47` | `BotProfile` | campo | `PlayerLevel` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotProfile.cs:49` | `BotProfile` | método | `SetDiffModifier` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:11` | `BotSquadContainer` | campo | `HUMAN_FRIEND_CLOSE_DISTANCE` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:12` | `BotSquadContainer` | campo | `HUMAN_FRIEND_CLOSE_DISTANCE_INTERVAL` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:13` | `BotSquadContainer` | campo | `CHECK_VISIBLE_MEMBERS_INTERVAL` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:14` | `BotSquadContainer` | campo | `CHECK_VISIBLE_MEMBERS_DISTANCE` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:16` | `BotSquadContainer` | construtor | `BotSquadContainer` |  | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:23` | `BotSquadContainer` | método | `RemoveFromSquad` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:29` | `BotSquadContainer` | método | `getSquad` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:34` | `BotSquadContainer` | propriedade | `SquadInfo` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:36` | `BotSquadContainer` | propriedade | `DistanceToSquadLeader` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:38` | `BotSquadContainer` | campo | `VisibleMembers` | public readonly | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:40` | `BotSquadContainer` | campo | `_updateMemberTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:75` | `BotSquadContainer` | campo | `_humanFriendclose` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:77` | `BotSquadContainer` | campo | `_nextCheckhumantime` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:79` | `BotSquadContainer` | método | `humanFriendClose` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:96` | `BotSquadContainer` | método | `ManualUpdate` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/BotSquadClass.cs:112` | `BotSquadContainer` | método | `checkVisibleMembers` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:16` | `BotWeaponInfoClass` | propriedade | `FinalModifier` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:17` | `BotWeaponInfoClass` | propriedade | `EWeaponClass` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:18` | `BotWeaponInfoClass` | propriedade | `ECaliber` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:19` | `BotWeaponInfoClass` | propriedade | `SwapToSemiDist` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:20` | `BotWeaponInfoClass` | propriedade | `SwapToAutoDist` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:22` | `BotWeaponInfoClass` | propriedade | `Recoil` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:23` | `BotWeaponInfoClass` | propriedade | `Firerate` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:24` | `BotWeaponInfoClass` | propriedade | `Firemode` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:26` | `BotWeaponInfoClass` | construtor | `BotWeaponInfoClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:34` | `BotWeaponInfoClass` | método | `Init` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:40` | `BotWeaponInfoClass` | método | `UpdatePresetSettings` | protected override | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:45` | `BotWeaponInfoClass` | método | `ManualUpdate` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:52` | `BotWeaponInfoClass` | método | `checkCalcWeaponInfo` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:75` | `BotWeaponInfoClass` | método | `calculateCurrentWeapon` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:84` | `BotWeaponInfoClass` | método | `getAmmoShootability` | private static | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:93` | `BotWeaponInfoClass` | método | `getWeaponShootability` | private static | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:102` | `BotWeaponInfoClass` | método | `getWeaponSwapToSemiDist` | private static | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:111` | `BotWeaponInfoClass` | método | `getWeaponSwapToFullAutoDist` | private static | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:116` | `BotWeaponInfoClass` | método | `calculateShootModifier` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:142` | `BotWeaponInfoClass` | método | `Dispose` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:164` | `BotWeaponInfoClass` | método | `IsFireModeSet` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:169` | `BotWeaponInfoClass` | método | `HasFireMode` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:197` | `BotWeaponInfoClass` | campo | `_lastCheckedWeapon` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:198` | `BotWeaponInfoClass` | campo | `_nextRecalcTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:199` | `BotWeaponInfoClass` | campo | `_recalcFreq` | private const | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:200` | `BotWeaponInfoClass` | campo | `_nextCheckWeapTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:201` | `BotWeaponInfoClass` | campo | `_checkWeapFreq` | private const | S09 §doc |
| `SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:202` | `BotWeaponInfoClass` | campo | `_forceNewCheck` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:14` | `SAINBotInfoClass` | construtor | `SAINBotInfoClass` |  | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:25` | `SAINBotInfoClass` | método | `Init` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:33` | `SAINBotInfoClass` | método | `ManualUpdate` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:39` | `SAINBotInfoClass` | método | `Dispose` | public override | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:58` | `SAINBotInfoClass` | propriedade | `Difficulty` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:59` | `SAINBotInfoClass` | propriedade | `Profile` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:60` | `SAINBotInfoClass` | propriedade | `WeaponInfo` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:61` | `SAINBotInfoClass` | propriedade | `Personality` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:67` | `SAINBotInfoClass` | propriedade | `PersonalitySettingsClass` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:68` | `SAINBotInfoClass` | propriedade | `TimeBeforeSearch` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:69` | `SAINBotInfoClass` | propriedade | `HoldGroundDelay` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:70` | `SAINBotInfoClass` | propriedade | `PercentageBeforeExtract` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:71` | `SAINBotInfoClass` | propriedade | `ForceExtract` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:72` | `SAINBotInfoClass` | propriedade | `ForgetEnemyTime` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:78` | `SAINBotInfoClass` | método | `SetPersonality` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:87` | `SAINBotInfoClass` | método | `ConfigureBot` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:98` | `SAINBotInfoClass` | método | `UpdatePresetSettings` | protected override | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:104` | `SAINBotInfoClass` | método | `CalcHoldGroundDelay` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:114` | `SAINBotInfoClass` | método | `CalcTimeBeforeSearch` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:151` | `SAINBotInfoClass` | método | `UpdateExtractTime` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:186` | `SAINBotInfoClass` | método | `GetPersonality` | public | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:191` | `SAINBotInfoClass` | método | `SetConfigValues` | private | S09 §doc |
| `SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:208` | `SAINBotInfoClass` | campo | `_fileSettings` | private | S09 §doc |
