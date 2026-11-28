# Inventário — SAIN 4.4.3 — S07

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **10** · Linhas: **2119**
- Tipos: **15**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/SAINCoverClass.cs` | 480 | CoverFinderState, ECoverSeekingState, SAINCoverClas| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs` | 314 | CoverAnalyze| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs` | 21 | CoverDat| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs` | 26 | CoverHitCount| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs` | 692 | CoverPointClass, CoverPointBotDataClass, CoverPoin| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/PathData.cs` | 35 | PathDat| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs` | 58 | SainBotColliderDat| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs` | 174 | SainBotCoverData, BotColliderQueryParam| S07 | S07 §doc |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs` | 26 | SpottedCoverPoin| S07 | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs` | 293 | CoverFinderComponen| S07 | S07 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/SAINCoverClass.cs:14` | enum | `CoverFinderState` | public |  | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:20` | enum | `ECoverSeekingState` | public |  | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:29` | class | `SAINCoverClass` | public | BotComponentClassBase | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:10` | class | `CoverAnalyzer` | public | BotBase(bot) | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:7` | class | `CoverData` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:3` | class | `CoverHitCounts` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:14` | class | `CoverPointClass` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:74` | class | `CoverPointBotDataClass` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:329` | class | `CoverPoint` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/PathData.cs:6` | class | `PathData` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:5` | struct | `SainBotColliderData` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:6` | class | `SainBotCoverData` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:166` | struct | `BotColliderQueryParams` | public |  | S07 §doc |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:5` | class | `SpottedCoverPoint` | public |  | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:15` | class | `CoverFinderComponent` | public | BotComponentBase | S07 §doc |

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
| `SAIN/Classes/Bot/SAINCoverClass.cs:31` | `SAINCoverClass` | propriedade | `CoverSeekingState` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:33` | `SAINCoverClass` | campo | `OnSpottedInCover` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:35` | `SAINCoverClass` | propriedade | `CoverInUse` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:37` | `SAINCoverClass` | campo | `_spottedTime` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:48` | `SAINCoverClass` | propriedade | `CurrentCoverFinderState` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:54` | `SAINCoverClass` | propriedade | `CoverFinder` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:55` | `SAINCoverClass` | propriedade | `LastHitInCoverTime` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:61` | `SAINCoverClass` | construtor | `SAINCoverClass` |  | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:68` | `SAINCoverClass` | método | `Init` | public override | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:74` | `SAINCoverClass` | método | `ManualUpdate` | public override | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:85` | `SAINCoverClass` | campo | `_coverPoints` | private readonly | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:87` | `SAINCoverClass` | método | `FindCoverPoint` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:116` | `SAINCoverClass` | método | `GetGoodCover` | private static | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:131` | `SAINCoverClass` | método | `CheckStartRun` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:178` | `SAINCoverClass` | campo | `_shallSprint` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:180` | `SAINCoverClass` | método | `UpdateCover` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:239` | `SAINCoverClass` | campo | `AGGRESSIVE_NO_COVER` | const | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:251` | `SAINCoverClass` | método | `GetInterval` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:268` | `SAINCoverClass` | campo | `_timeLastUpdate` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:270` | `SAINCoverClass` | método | `SetCoverSeekingState` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:298` | `SAINCoverClass` | método | `StopSeekingCover` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:303` | `SAINCoverClass` | método | `OnStartMoveToCover` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:308` | `SAINCoverClass` | campo | `_runToCoverTime` | private const | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:309` | `SAINCoverClass` | campo | `_runToCoverTimeRandomMin` | private const | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:310` | `SAINCoverClass` | campo | `_runToCoverTimeRandomMax` | private const | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:311` | `SAINCoverClass` | campo | `_startRunCoverTimer` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:313` | `SAINCoverClass` | propriedade | `CoverPoint_MovingTo` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:315` | `SAINCoverClass` | método | `CheckMoveToCover` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:324` | `SAINCoverClass` | método | `Dispose` | public override | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:339` | `SAINCoverClass` | método | `FindPointInDirection` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:362` | `SAINCoverClass` | método | `createDebug` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:373` | `SAINCoverClass` | método | `GetHit` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:388` | `SAINCoverClass` | método | `ActivateCoverFinder` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:421` | `SAINCoverClass` | método | `SortPointsByPathDist` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:426` | `SAINCoverClass` | método | `TrySetProneConditional` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:455` | `SAINCoverClass` | método | `CheckLimbsForCover` | public | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:458` | `SAINCoverClass` | campo | `rayDistance` | const | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:472` | `SAINCoverClass` | método | `CheckLimbForCover` | private | S07 §doc |
| `SAIN/Classes/Bot/SAINCoverClass.cs:479` | `SAINCoverClass` | campo | `_debugCoverObject` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:12` | `CoverAnalyzer` | método | `CheckCreateNewCoverPoint` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:38` | `CoverAnalyzer` | método | `RecheckCoverPoint` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:60` | `CoverAnalyzer` | método | `FindNavMesh` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:104` | `CoverAnalyzer` | método | `CheckColliderForCover` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:139` | `CoverAnalyzer` | método | `CheckCoverDirectionvsTargetDirection` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:150` | `CoverAnalyzer` | método | `checkDistToTarget` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:155` | `CoverAnalyzer` | método | `CheckPath` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:176` | `CoverAnalyzer` | método | `checkPathToEnemy` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:178` | `CoverAnalyzer` | campo | `PATH_NODE_MIN_DIST_SQR` | const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:190` | `CoverAnalyzer` | método | `IsPositionNearLineSegment` | public static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:210` | `CoverAnalyzer` | método | `checkPositionVsOtherBots` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:240` | `CoverAnalyzer` | método | `checkIfPlayerCollidersNear` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:282` | `CoverAnalyzer` | campo | `_playerColliderArray` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:284` | `CoverAnalyzer` | método | `isDistanceTooClose` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:286` | `CoverAnalyzer` | campo | `DistanceToBotCoverThresh` | const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:287` | `CoverAnalyzer` | campo | `distSqr` | const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:292` | `CoverAnalyzer` | método | `CheckLineOfSightToTarget` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:294` | `CoverAnalyzer` | campo | `RANDOM_SPHERE_RADIUS` | const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverAnalyzer.cs:295` | `CoverAnalyzer` | campo | `RAY_MAX_DISTANCE` | const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:9` | `CoverData` | propriedade | `Position` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:10` | `CoverData` | propriedade | `TimeLastUpdated` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:11` | `CoverData` | propriedade | `ProtectionDirection` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:12` | `CoverData` | propriedade | `BotDistance` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:13` | `CoverData` | propriedade | `IsBad` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:14` | `CoverData` | propriedade | `PathLengthStatus` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:15` | `CoverData` | propriedade | `StraightLengthStatus` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverData.cs:16` | `CoverData` | propriedade | `DirectionData` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:5` | `CoverHitCounts` | método | `Reset` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:16` | `CoverHitCounts` | campo | `Spotted` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:17` | `CoverHitCounts` | campo | `TimeSpotted` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:19` | `CoverHitCounts` | campo | `TimeLastHit` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:21` | `CoverHitCounts` | campo | `Total` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:22` | `CoverHitCounts` | campo | `Unknown` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:23` | `CoverHitCounts` | campo | `ThirdParty` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:24` | `CoverHitCounts` | campo | `CantSee` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverHitCounts.cs:25` | `CoverHitCounts` | campo | `Legs` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:16` | `CoverPointClass` | construtor | `CoverPointClass` |  | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:33` | `CoverPointClass` | campo | `OnPositionUpdated` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:35` | `CoverPointClass` | propriedade | `Collider` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:36` | `CoverPointClass` | propriedade | `ColliderPosition` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:37` | `CoverPointClass` | propriedade | `Id` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:38` | `CoverPointClass` | propriedade | `Height` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:39` | `CoverPointClass` | propriedade | `Value` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:41` | `CoverPointClass` | propriedade | `IsInUse` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:42` | `CoverPointClass` | propriedade | `ProtectionDirection` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:43` | `CoverPointClass` | propriedade | `TimeLastUpdated` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:69` | `CoverPointClass` | campo | `_position` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:71` | `CoverPointClass` | campo | `_count` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:76` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_TOTAL` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:77` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_THIRDPARTY` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:78` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_CANTSEE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:79` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_LEGS` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:80` | `CoverPointBotDataClass` | campo | `SPOTTED_HITINCOVER_COUNT_UNKNOWN` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:81` | `CoverPointBotDataClass` | campo | `HITINCOVER_MAX_DAMAGE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:82` | `CoverPointBotDataClass` | campo | `HITINCOVER_MIN_DAMAGE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:83` | `CoverPointBotDataClass` | campo | `HITINCOVER_DAMAGE_COEF` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:84` | `CoverPointBotDataClass` | campo | `DIST_COVER_INCOVER` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:85` | `CoverPointBotDataClass` | campo | `DIST_COVER_INCOVER_STAY` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:86` | `CoverPointBotDataClass` | campo | `DIST_COVER_CLOSE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:87` | `CoverPointBotDataClass` | campo | `DIST_COVER_MID` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:89` | `CoverPointBotDataClass` | propriedade | `CoverPoint` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:97` | `CoverPointBotDataClass` | propriedade | `BotDistance` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:99` | `CoverPointBotDataClass` | método | `SetInUse` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:146` | `CoverPointBotDataClass` | campo | `_straightDistStatus` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:162` | `CoverPointBotDataClass` | campo | `_pathLengthStatus` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:179` | `CoverPointBotDataClass` | propriedade | `LastHitInCoverTime` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:181` | `CoverPointBotDataClass` | método | `GetHit` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:231` | `CoverPointBotDataClass` | método | `ResetGetHit` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:236` | `CoverPointBotDataClass` | construtor | `CoverPointBotDataClass` |  | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:243` | `CoverPointBotDataClass` | propriedade | `PathData` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:245` | `CoverPointBotDataClass` | propriedade | `_hitsInCover` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:247` | `CoverPointBotDataClass` | método | `CheckStatus` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:267` | `CoverPointBotDataClass` | método | `CheckSpotted` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:304` | `CoverPointBotDataClass` | método | `CalcHitCount` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:326` | `CoverPointBotDataClass` | campo | `Bot` | private readonly | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:331` | `CoverPoint` | campo | `OnPositionUpdated` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:333` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_TOTAL` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:334` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_THIRDPARTY` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:335` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_CANTSEE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:336` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_LEGS` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:337` | `CoverPoint` | campo | `SPOTTED_HITINCOVER_COUNT_UNKNOWN` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:338` | `CoverPoint` | campo | `HITINCOVER_MAX_DAMAGE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:339` | `CoverPoint` | campo | `HITINCOVER_MIN_DAMAGE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:340` | `CoverPoint` | campo | `HITINCOVER_DAMAGE_COEF` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:341` | `CoverPoint` | campo | `CHECKDIST_MAX_DIST` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:342` | `CoverPoint` | campo | `CHECKDIST_MIN_DIST` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:343` | `CoverPoint` | campo | `CHECKDIST_MAX_DELAY` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:344` | `CoverPoint` | campo | `CHECKDIST_MIN_DELAY` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:345` | `CoverPoint` | campo | `DIST_COVER_INCOVER` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:346` | `CoverPoint` | campo | `DIST_COVER_INCOVER_STAY` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:347` | `CoverPoint` | campo | `DIST_COVER_CLOSE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:348` | `CoverPoint` | campo | `DIST_COVER_MID` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:350` | `CoverPoint` | propriedade | `CoverData` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:368` | `CoverPoint` | propriedade | `DistanceToBot` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:370` | `CoverPoint` | método | `GetDistance` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:375` | `CoverPoint` | método | `GetDistanceSqr` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:417` | `CoverPoint` | método | `GetStraightDistanceStatus` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:430` | `CoverPoint` | método | `UpdateDist` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:465` | `CoverPoint` | propriedade | `Collider` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:466` | `CoverPoint` | propriedade | `LastHitInCoverTime` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:472` | `CoverPoint` | método | `ShallUpdate` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:491` | `CoverPoint` | campo | `_lastCheckedProfileId` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:502` | `CoverPoint` | método | `GetHit` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:554` | `CoverPoint` | método | `ResetGetHit` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:559` | `CoverPoint` | construtor | `CoverPoint` |  | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:575` | `CoverPoint` | propriedade | `HardData` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:577` | `CoverPoint` | propriedade | `PathData` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:579` | `CoverPoint` | propriedade | `_hitsInCover` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:581` | `CoverPoint` | método | `updateDirAndPos` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:590` | `CoverPoint` | método | `checkStatus` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:610` | `CoverPoint` | método | `checkSpotted` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:647` | `CoverPoint` | método | `calcHitCount` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:669` | `CoverPoint` | método | `calcMagnitudeDelay` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:689` | `CoverPoint` | campo | `_nextGetDistTime` | private | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:690` | `CoverPoint` | campo | `_count` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/CoverPoint.cs:691` | `CoverPoint` | campo | `Bot` | private readonly | S07 §doc |
| `SAIN/Classes/Coverfinder/PathData.cs:8` | `PathData` | propriedade | `Path` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/PathData.cs:9` | `PathData` | propriedade | `PathLength` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/PathData.cs:10` | `PathData` | propriedade | `RoundedPathLength` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/PathData.cs:16` | `PathData` | propriedade | `TimeLastUpdated` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/PathData.cs:18` | `PathData` | método | `CalcPath` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:7` | `SainBotColliderData` | campo | `Collider` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:8` | `SainBotColliderData` | campo | `CoverPoint` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:9` | `SainBotColliderData` | campo | `SqrMagnitude` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:11` | `SainBotColliderData` | campo | `operator` | public static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:21` | `SainBotColliderData` | campo | `operator` | public static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:31` | `SainBotColliderData` | campo | `operator` | public static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:41` | `SainBotColliderData` | método | `Equals` | public override | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotColliderData.cs:54` | `SainBotColliderData` | método | `GetHashCode` | public override | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:8` | `SainBotCoverData` | propriedade | `CoverPoints` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:9` | `SainBotCoverData` | propriedade | `ValidCollidersList` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:11` | `SainBotCoverData` | campo | `PRELLOCATED_SIZE` | private const | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:12` | `SainBotCoverData` | campo | `_preAllocatedColliderArray` | private readonly | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:13` | `SainBotCoverData` | campo | `validCollidersHashSet` | private readonly | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:18` | `SainBotCoverData` | método | `OverlapBoxAndFilter` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:41` | `SainBotCoverData` | método | `HandleLists` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:43` | `SainBotCoverData` | campo | `MIN_COLLIDERS` | const | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:44` | `SainBotCoverData` | campo | `MAX_DISTANCE` | const | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:52` | `SainBotCoverData` | método | `UpdateColliderDistances` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:69` | `SainBotCoverData` | método | `ClearCollidersOverDistance` | public static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:88` | `SainBotCoverData` | método | `SortCollidersByDistance` | public static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:93` | `SainBotCoverData` | método | `ClearColliderArray` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:101` | `SainBotCoverData` | método | `Filter` | private static | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:147` | `SainBotCoverData` | campo | `_excludedColliderNames` | private static readonly | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:168` | `BotColliderQueryParams` | campo | `halfExtents` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:169` | `BotColliderQueryParams` | campo | `origin` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:170` | `BotColliderQueryParams` | campo | `mask` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:171` | `BotColliderQueryParams` | campo | `minColliderSize` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SainBotCoverData.cs:172` | `BotColliderQueryParams` | campo | `maxColliderSize` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:7` | `SpottedCoverPoint` | campo | `SPOTTED_PERIOD` | public const | S07 §doc |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:9` | `SpottedCoverPoint` | método | `TooClose` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:14` | `SpottedCoverPoint` | propriedade | `CoverPoint` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:15` | `SpottedCoverPoint` | propriedade | `TimeCreated` | public | S07 §doc |
| `SAIN/Classes/Coverfinder/SpottedCoverPoint.cs:21` | `SpottedCoverPoint` | campo | `ExpireTime` | private readonly | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:17` | `CoverFinderComponent` | campo | `FIND_COVER_INTERVAL` | private const | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:19` | `CoverFinderComponent` | propriedade | `CurrentStatus` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:21` | `CoverFinderComponent` | propriedade | `Bot` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:22` | `CoverFinderComponent` | propriedade | `CoverPoints` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:23` | `CoverFinderComponent` | propriedade | `CoverAnalyzer` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:25` | `CoverFinderComponent` | método | `Init` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:38` | `CoverFinderComponent` | método | `Update` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:47` | `CoverFinderComponent` | método | `Dispose` | public override | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:61` | `CoverFinderComponent` | método | `botInStandBy` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:69` | `CoverFinderComponent` | método | `botEnabled` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:77` | `CoverFinderComponent` | método | `ToggleCoverFinder` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:91` | `CoverFinderComponent` | método | `LookForCover` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:96` | `CoverFinderComponent` | método | `StopLooking` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:107` | `CoverFinderComponent` | campo | `_nextGetCollidersTime` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:108` | `CoverFinderComponent` | campo | `CoverData` | private readonly | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:110` | `CoverFinderComponent` | método | `FindCoverLoop` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:218` | `CoverFinderComponent` | método | `sort` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:228` | `CoverFinderComponent` | método | `log` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:253` | `CoverFinderComponent` | método | `OrderPointsByPathDist` | public static | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:258` | `CoverFinderComponent` | método | `OnDestroy` | public | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:264` | `CoverFinderComponent` | método | `botDisposed` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:269` | `CoverFinderComponent` | campo | `_totalChecked` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:270` | `CoverFinderComponent` | campo | `_debugLogTimer` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:271` | `CoverFinderComponent` | campo | `_findCoverPointsCoroutine` | private | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:273` | `CoverFinderComponent` | propriedade | `PerformanceMode` | public static | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:274` | `CoverFinderComponent` | propriedade | `CoverMinHeight` | public static | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:275` | `CoverFinderComponent` | propriedade | `CoverMinEnemyDist` | public static | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:276` | `CoverFinderComponent` | propriedade | `CoverMinEnemyDistSqr` | public static | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:277` | `CoverFinderComponent` | propriedade | `DebugCoverFinder` | public static | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:279` | `CoverFinderComponent` | construtor | `CoverFinderComponent` |  | S07 §doc |
| `SAIN/Components/CoverFinderComponent.cs:285` | `CoverFinderComponent` | método | `updateSettings` | private static | S07 §doc |
