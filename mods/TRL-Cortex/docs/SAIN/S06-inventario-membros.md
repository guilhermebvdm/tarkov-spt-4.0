# Inventário — SAIN 4.4.3 — S06

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **13** · Linhas: **3774**
- Tipos: **21**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs` | 93 | EnemyKnownChecke| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs` | 669 | Enem| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs` | 69 | EnemyData, EnemyBas| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs` | 105 | EnemyEvents, EnemyToggleEvent, EnemyToggleEventTimeTracke| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs` | 472 | PathVisibilityConfig, BotVisiblePathNode, SAINEnemyPat| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs` | 344 | EnemyKnownPlace| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs` | 275 | PlaceData, EEnemyPlaceType, EnemyPlac| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs` | 199 | EnemyAi| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs` | 291 | SAINEnemyStatu| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs` | 109 | EnemyControllerEvent| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs` | 169 | EnemyList, EBotListSortTyp| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs` | 444 | EnemyListControlle| S06 | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs` | 535 | SAINEnemyControlle| S06 | S06 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:6` | class | `EnemyKnownChecker` | public |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:15` | class | `Enemy` | public | BotBase, ISPlayer | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:11` | struct | `EnemyData` | public readonly |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:20` | class | `EnemyBase` | public abstract |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:7` | class | `EnemyEvents` | public |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:94` | class | `EnemyToggleEvent` | public | ToggleEventForObject<Enemy> | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:100` | class | `EnemyToggleEventTimeTracked` | public | ToggleEventForObjectTimeTracked<Enemy> | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:8` | struct | `PathVisibilityConfig` | public readonly |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:35` | struct | `BotVisiblePathNode` | public |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:55` | class | `SAINEnemyPath` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:9` | class | `EnemyKnownPlaces` | public |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:9` | struct | `PlaceData` | public |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:17` | enum | `EEnemyPlaceType` | public |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:25` | class | `EnemyPlace` | public | IDisposable | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:9` | class | `EnemyAim` | public | EnemyBase | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:8` | class | `SAINEnemyStatus` | public | EnemyBase(enemyData, enemyData.Enemy.Bot) | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:7` | class | `EnemyControllerEvents` | public | BotSubClass<SAINEnemyController>, IBotClass | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:7` | class | `EnemyList` | public | List<Enemy> | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:9` | enum | `EBotListSortType` | public |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:10` | class | `EnemyListController` | public | BotSubClass<SAINEnemyController>, IBotClass | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:8` | class | `SAINEnemyController` | public | BotComponentClassBase | S06 §doc |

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
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:8` | `EnemyKnownChecker` | campo | `Enemy` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:10` | `EnemyKnownChecker` | método | `Init` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:15` | `EnemyKnownChecker` | método | `TickEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:21` | `EnemyKnownChecker` | método | `Dispose` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:26` | `EnemyKnownChecker` | método | `BotStateChanged` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:34` | `EnemyKnownChecker` | método | `SetEnemyKnown` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:39` | `EnemyKnownChecker` | método | `ShallKnowEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:83` | `EnemyKnownChecker` | campo | `LAST_KNOWN_TIME_UPDATE_UPPER_LIMIT` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs:85` | `EnemyKnownChecker` | método | `BotIsSearchingForMe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:17` | `Enemy` | propriedade | `PositionSmoother` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:19` | `Enemy` | método | `ShallCheckLook` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:36` | `Enemy` | método | `ShallCheckLoS` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:51` | `Enemy` | método | `LookUpdateInterval` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:81` | `Enemy` | campo | `_nextCheckLookTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:82` | `Enemy` | campo | `_nextCheckLoSTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:92` | `Enemy` | método | `GetDistanceToPlayer` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:100` | `Enemy` | método | `IsPlayerInRange` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:106` | `Enemy` | método | `TickEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:129` | `Enemy` | campo | `OnEnemyDisposed` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:131` | `Enemy` | propriedade | `EnemyName` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:132` | `Enemy` | propriedade | `EnemyProfileId` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:133` | `Enemy` | propriedade | `EnemyPlayerComponent` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:134` | `Enemy` | propriedade | `EnemyPlayer` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:135` | `Enemy` | propriedade | `EnemyTransform` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:136` | `Enemy` | propriedade | `EnemyPlayerData` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:151` | `Enemy` | método | `IsShooter` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:156` | `Enemy` | método | `IsSamePlayer` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:161` | `Enemy` | propriedade | `Events` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:162` | `Enemy` | propriedade | `KnownPlaces` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:163` | `Enemy` | propriedade | `Status` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:164` | `Enemy` | propriedade | `Vision` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:165` | `Enemy` | propriedade | `Path` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:166` | `Enemy` | propriedade | `EnemyInfo` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:167` | `Enemy` | propriedade | `Aim` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:168` | `Enemy` | propriedade | `Hearing` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:175` | `Enemy` | propriedade | `RealDistance` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:176` | `Enemy` | propriedade | `IsSniper` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:177` | `Enemy` | propriedade | `VisiblePathPoint` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:178` | `Enemy` | propriedade | `VisiblePathPointDistanceToBot` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:179` | `Enemy` | propriedade | `VisiblePathPointDistanceToEnemyLastKnown` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:180` | `Enemy` | propriedade | `VisiblePathPointSignedAngle` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:213` | `Enemy` | propriedade | `WasValid` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:225` | `Enemy` | propriedade | `FirstContactReported` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:242` | `Enemy` | propriedade | `EnemyDirection` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:243` | `Enemy` | propriedade | `EnemyDirectionNormal` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:290` | `Enemy` | campo | `SQUADREPORT_SIGHT_INTERVAL` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:292` | `Enemy` | método | `IsEnemyActive` | public static | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:325` | `Enemy` | construtor | `Enemy` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:353` | `Enemy` | campo | `OwnerProfileId` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:355` | `Enemy` | método | `Init` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:367` | `Enemy` | método | `Dispose` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:381` | `Enemy` | método | `OnEnemyKnownChanged` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:391` | `Enemy` | método | `UpdateVisiblePathPointDist` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:398` | `Enemy` | método | `TryUpdateVisPathDist` | private static | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:420` | `Enemy` | método | `GetVisibilePathPoint` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:435` | `Enemy` | método | `ClearVisiblePathPoint` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:444` | `Enemy` | método | `SetLastVisiblePathPoint` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:474` | `Enemy` | método | `SetLastCornerAsVisiblePathPoint` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:482` | `Enemy` | método | `FindLookPoint` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:522` | `Enemy` | método | `CheckValid` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:533` | `Enemy` | método | `IsEnemyValid` | public static | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:573` | `Enemy` | método | `IsTargetInSuppRange` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:596` | `Enemy` | método | `UpdateDistAndDirection` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:612` | `Enemy` | método | `FindCenterMass` | private static | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:620` | `Enemy` | método | `UpdateLastSeenPosition` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:633` | `Enemy` | método | `UpdateCurrentEnemyPos` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:643` | `Enemy` | método | `EnemyPositionReported` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:655` | `Enemy` | método | `SetEnemyAsSniper` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:664` | `Enemy` | propriedade | `KnownChecker` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:666` | `Enemy` | campo | `_visPathPointIsCorner` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:667` | `Enemy` | campo | `NextCheckFlashLightTime` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Enemy.cs:668` | `Enemy` | campo | `_nextReportSightTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:13` | `EnemyData` | campo | `Enemy` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:14` | `EnemyData` | campo | `EnemyInfo` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:15` | `EnemyData` | campo | `EnemyTransform` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:16` | `EnemyData` | campo | `EnemyPlayerComponent` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:17` | `EnemyData` | campo | `EnemyPlayer` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:22` | `EnemyBase` | construtor | `EnemyBase` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:36` | `EnemyBase` | propriedade | `Enemy` | protected | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:37` | `EnemyBase` | propriedade | `EnemyInfo` | protected | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:38` | `EnemyBase` | propriedade | `EnemyTransform` | protected | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:39` | `EnemyBase` | propriedade | `EnemyPlayerComponent` | protected | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:40` | `EnemyBase` | propriedade | `EnemyPlayer` | protected | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:42` | `EnemyBase` | propriedade | `Bot` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:43` | `EnemyBase` | propriedade | `PlayerComponent` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:44` | `EnemyBase` | propriedade | `BotOwner` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:45` | `EnemyBase` | propriedade | `Player` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:47` | `EnemyBase` | método | `Init` | public virtual | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:54` | `EnemyBase` | método | `OnEnemyKnownChanged` | protected virtual | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:56` | `EnemyBase` | método | `UpdatePresetSettings` | protected virtual | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/EnemyBase.cs:58` | `EnemyBase` | método | `Dispose` | public virtual | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:9` | `EnemyEvents` | propriedade | `OnEnemyLineOfSightChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:10` | `EnemyEvents` | propriedade | `OnEnemyKnownChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:11` | `EnemyEvents` | propriedade | `OnActiveThreatChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:12` | `EnemyEvents` | propriedade | `OnVisionChange` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:13` | `EnemyEvents` | propriedade | `OnSearch` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:14` | `EnemyEvents` | propriedade | `OnEnemyCanShootChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:16` | `EnemyEvents` | campo | `OnEnemyLocationsSearched` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:17` | `EnemyEvents` | campo | `OnFirstSeen` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:18` | `EnemyEvents` | campo | `OnEnemyShot` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:19` | `EnemyEvents` | campo | `OnBeingShotByEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:20` | `EnemyEvents` | campo | `OnPositionUpdated` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:21` | `EnemyEvents` | campo | `OnEnemyHeard` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:22` | `EnemyEvents` | campo | `OnHealthStatusChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:24` | `EnemyEvents` | construtor | `EnemyEvents` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:35` | `EnemyEvents` | campo | `Enemy` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:37` | `EnemyEvents` | método | `Init` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:42` | `EnemyEvents` | método | `Dispose` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:50` | `EnemyEvents` | método | `EnemyLocationsSearched` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:55` | `EnemyEvents` | método | `LastKnownUpdated` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:61` | `EnemyEvents` | método | `ShotByEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:66` | `EnemyEvents` | método | `HealthStatusChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:71` | `EnemyEvents` | método | `EnemyFirstSeen` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:76` | `EnemyEvents` | método | `EnemyHeard` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:81` | `EnemyEvents` | método | `enemyHit` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:96` | `EnemyToggleEvent` | construtor | `EnemyToggleEvent` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Other/EnemyEvents.cs:102` | `EnemyToggleEventTimeTracked` | construtor | `EnemyToggleEventTimeTracked` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:10` | `PathVisibilityConfig` | construtor | `PathVisibilityConfig` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:24` | `PathVisibilityConfig` | campo | `characterHeight` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:25` | `PathVisibilityConfig` | campo | `startHeight` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:26` | `PathVisibilityConfig` | campo | `startHeightOffset` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:27` | `PathVisibilityConfig` | campo | `maxPathLength` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:28` | `PathVisibilityConfig` | campo | `stackHeight` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:29` | `PathVisibilityConfig` | campo | `height` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:30` | `PathVisibilityConfig` | campo | `spacing` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:31` | `PathVisibilityConfig` | campo | `heightStep` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:32` | `PathVisibilityConfig` | campo | `distanceBetweenPoints` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:37` | `BotVisiblePathNode` | construtor | `BotVisiblePathNode` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:44` | `BotVisiblePathNode` | construtor | `BotVisiblePathNode` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:49` | `BotVisiblePathNode` | campo | `Point` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:50` | `BotVisiblePathNode` | campo | `Visible` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:51` | `BotVisiblePathNode` | campo | `CornerStartIndex` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:52` | `BotVisiblePathNode` | campo | `CornerEndIndex` | public readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:82` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_VERYCLOSE` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:83` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_CLOSE` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:84` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_MID` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:85` | `SAINEnemyPath` | campo | `ENEMY_DISTANCE_FAR` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:87` | `SAINEnemyPath` | propriedade | `PathLength` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:89` | `SAINEnemyPath` | propriedade | `DistanceToEnemyPositionFromLastCorner` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:91` | `SAINEnemyPath` | propriedade | `PathToEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:102` | `SAINEnemyPath` | propriedade | `AllPathNodes` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:104` | `SAINEnemyPath` | propriedade | `VisibleNodes` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:106` | `SAINEnemyPath` | propriedade | `AllPathNodeCount` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:108` | `SAINEnemyPath` | método | `OnEnemyKnownChanged` | protected override | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:116` | `SAINEnemyPath` | método | `Dispose` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:122` | `SAINEnemyPath` | método | `CheckCalcPath` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:144` | `SAINEnemyPath` | método | `ShallCheckPathVision` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:185` | `SAINEnemyPath` | campo | `_newPath` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:186` | `SAINEnemyPath` | campo | `_lastBotHeadPos` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:187` | `SAINEnemyPath` | campo | `_nextPathVisionCheck` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:189` | `SAINEnemyPath` | método | `ShallCalcNewPath` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:222` | `SAINEnemyPath` | método | `CalcPathLengthCreateVisionNodes` | private static | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:336` | `SAINEnemyPath` | método | `GeneratePoints` | private static | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:363` | `SAINEnemyPath` | método | `Clear` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:371` | `SAINEnemyPath` | método | `calcDelayOnDistance` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:431` | `SAINEnemyPath` | campo | `MAX_FREQ_CALCPATH` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:432` | `SAINEnemyPath` | campo | `MAX_FREQ_CALCPATH_AI` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:433` | `SAINEnemyPath` | campo | `MAX_FREQ_CALCPATH_DISTANCE` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:435` | `SAINEnemyPath` | campo | `MIN_FREQ_CALCPATH` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:436` | `SAINEnemyPath` | campo | `MIN_FREQ_CALCPATH_AI` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:437` | `SAINEnemyPath` | campo | `MIN_FREQ_CALCPATH_DISTANCE` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:439` | `SAINEnemyPath` | campo | `DISTANCE_DIFFERENCE` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:440` | `SAINEnemyPath` | campo | `PERFORMANCE_MODE_COEF` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:441` | `SAINEnemyPath` | campo | `CURRENTENEMY_COEF` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:443` | `SAINEnemyPath` | método | `isEnemyInRange` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:448` | `SAINEnemyPath` | campo | `MAX_CALCPATH_RANGE` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:449` | `SAINEnemyPath` | campo | `MAX_CALCPATH_RANGE_AI` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:451` | `SAINEnemyPath` | método | `checkPositionsChanged` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:469` | `SAINEnemyPath` | campo | `_enemyLastPosChecked` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:470` | `SAINEnemyPath` | campo | `_botLastPosChecked` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Path/SAINEnemyPath.cs:471` | `SAINEnemyPath` | campo | `_calcPathTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:11` | `EnemyKnownPlaces` | propriedade | `LastKnownPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:12` | `EnemyKnownPlaces` | propriedade | `LastSeenPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:13` | `EnemyKnownPlaces` | propriedade | `LastHeardPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:14` | `EnemyKnownPlaces` | propriedade | `LastSquadSeenPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:15` | `EnemyKnownPlaces` | propriedade | `LastSquadHeardPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:74` | `EnemyKnownPlaces` | propriedade | `SearchedAllKnownLocations` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:76` | `EnemyKnownPlaces` | método | `checkSearched` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:98` | `EnemyKnownPlaces` | propriedade | `AllEnemyPlaces` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:100` | `EnemyKnownPlaces` | construtor | `EnemyKnownPlaces` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:112` | `EnemyKnownPlaces` | campo | `Enemy` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:114` | `EnemyKnownPlaces` | método | `Init` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:119` | `EnemyKnownPlaces` | método | `TickEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:132` | `EnemyKnownPlaces` | método | `Dispose` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:145` | `EnemyKnownPlaces` | método | `OnEnemyKnownChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:153` | `EnemyKnownPlaces` | método | `clearAllPlaces` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:164` | `EnemyKnownPlaces` | método | `createDebug` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:188` | `EnemyKnownPlaces` | método | `tryTalk` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:199` | `EnemyKnownPlaces` | método | `SetPlaceAsSearched` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:212` | `EnemyKnownPlaces` | método | `updateDebugString` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:240` | `EnemyKnownPlaces` | método | `UpdateSeenPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:255` | `EnemyKnownPlaces` | método | `UpdateSquadSeenPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:276` | `EnemyKnownPlaces` | método | `UpdatePersonalHeardPosition` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:293` | `EnemyKnownPlaces` | método | `UpdateSquadHeardPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:320` | `EnemyKnownPlaces` | método | `SetLastKnown` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:335` | `EnemyKnownPlaces` | propriedade | `TimeLastKnownUpdated` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:337` | `EnemyKnownPlaces` | campo | `_placeData` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:338` | `EnemyKnownPlaces` | campo | `_nextTalkClearTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:339` | `EnemyKnownPlaces` | campo | `_nextCheckSearchTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:341` | `EnemyKnownPlaces` | campo | `debugLastKnown` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs:343` | `EnemyKnownPlaces` | campo | `_guiObjects` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:11` | `PlaceData` | campo | `IsAI` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:12` | `PlaceData` | campo | `OwnerEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:13` | `PlaceData` | campo | `Owner` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:14` | `PlaceData` | campo | `OwnerID` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:27` | `EnemyPlace` | campo | `OnDispose` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:29` | `EnemyPlace` | propriedade | `PlaceData` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:30` | `EnemyPlace` | propriedade | `PlaceType` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:31` | `EnemyPlace` | propriedade | `SoundType` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:33` | `EnemyPlace` | propriedade | `Visible` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:34` | `EnemyPlace` | propriedade | `IsDanger` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:36` | `EnemyPlace` | propriedade | `BotPositionWhenUpdated` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:37` | `EnemyPlace` | propriedade | `EnemyRealPositionWhenUpdated` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:39` | `EnemyPlace` | propriedade | `BodyPartPositions` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:41` | `EnemyPlace` | método | `EnemyHeadAtPosition` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:74` | `EnemyPlace` | método | `SetDistances` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:91` | `EnemyPlace` | método | `SetVisibilityOfPlace` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:107` | `EnemyPlace` | campo | `ENEMY_DIST_TO_PLACE_CHECK_FREQ` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:108` | `EnemyPlace` | campo | `ENEMY_DIST_TO_PLACE_FOR_LEAVE` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:109` | `EnemyPlace` | campo | `ENEMY_DIST_TO_PLACE_FOR_LEAVE_AI` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:111` | `EnemyPlace` | construtor | `EnemyPlace` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:121` | `EnemyPlace` | construtor | `EnemyPlace` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:131` | `EnemyPlace` | método | `SetPosition` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:141` | `EnemyPlace` | método | `SetLastKnownPartPositions` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:153` | `EnemyPlace` | método | `Dispose` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:163` | `EnemyPlace` | método | `UpdatePosition` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:177` | `EnemyPlace` | método | `checkNewValue` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:185` | `EnemyPlace` | campo | `ENEMY_DIST_RECHECK_MIN_SQRMAG` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:192` | `EnemyPlace` | propriedade | `DistanceToBot` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:193` | `EnemyPlace` | propriedade | `DistanceToEnemyRealPosition` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:195` | `EnemyPlace` | método | `updateDistancesNow` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:201` | `EnemyPlace` | método | `Distance` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:206` | `EnemyPlace` | método | `DistanceSqr` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:264` | `EnemyPlace` | campo | `_position` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:265` | `EnemyPlace` | campo | `_nextCheckLeaveTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:266` | `EnemyPlace` | campo | `_timeLastUpdated` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:267` | `EnemyPlace` | campo | `_hasArrivedPers` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:268` | `EnemyPlace` | campo | `_timeArrivedPers` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:269` | `EnemyPlace` | campo | `_hasArrivedSquad` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:270` | `EnemyPlace` | campo | `_timeArrivedSquad` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:271` | `EnemyPlace` | campo | `_hasSeenPers` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:272` | `EnemyPlace` | campo | `_timeSeenPers` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:273` | `EnemyPlace` | campo | `_hasSquadSeen` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Position/EnemyPlace.cs:274` | `EnemyPlace` | campo | `_timeSquadSeen` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:11` | `EnemyAim` | campo | `CALC_SCATTER_FREQ` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:12` | `EnemyAim` | campo | `CALC_SCATTER_FREQ_AI` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:14` | `EnemyAim` | construtor | `EnemyAim` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:30` | `EnemyAim` | campo | `_modifier` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:31` | `EnemyAim` | campo | `_getModTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:155` | `EnemyAim` | método | `CalcVisFactor` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:196` | `EnemyAim` | campo | `_visFactor` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:197` | `EnemyAim` | campo | `_checkVisTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Shoot/EnemyAim.cs:198` | `EnemyAim` | campo | `_checkVisFreq` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:10` | `SAINEnemyStatus` | campo | `OnEnemyShotAtMe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:12` | `SAINEnemyStatus` | propriedade | `EnemyHealthStatus` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:13` | `SAINEnemyStatus` | propriedade | `VulnerableAction` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:15` | `SAINEnemyStatus` | método | `TickEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:19` | `SAINEnemyStatus` | campo | `DOT_THRESHOLD_LOOK_AT_ME` | const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:20` | `SAINEnemyStatus` | campo | `DOT_THRESHOLD_POINTWEAPON_AT_ME` | const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:37` | `SAINEnemyStatus` | método | `updateHealthStatus` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:53` | `SAINEnemyStatus` | método | `OnEnemyKnownChanged` | protected override | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:61` | `SAINEnemyStatus` | método | `CheckVulnerableAction` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:86` | `SAINEnemyStatus` | método | `UpdateVulnerableState` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:91` | `SAINEnemyStatus` | método | `SetVulnerableAction` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:128` | `SAINEnemyStatus` | método | `ResetActions` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:170` | `SAINEnemyStatus` | método | `UpdateShotStatus` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:179` | `SAINEnemyStatus` | método | `UpdateShotPos` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:199` | `SAINEnemyStatus` | propriedade | `SearchingBecauseLooting` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:237` | `SAINEnemyStatus` | propriedade | `NumberOfSearchesStarted` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:239` | `SAINEnemyStatus` | método | `GetHit` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:255` | `SAINEnemyStatus` | propriedade | `ShotMe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:256` | `SAINEnemyStatus` | propriedade | `TimeFirstShot` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:257` | `SAINEnemyStatus` | propriedade | `TimeLastShotMe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:258` | `SAINEnemyStatus` | propriedade | `LastShotPosition` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:260` | `SAINEnemyStatus` | propriedade | `ShotAtMe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:261` | `SAINEnemyStatus` | propriedade | `TimeFirstShotAtMe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:262` | `SAINEnemyStatus` | propriedade | `TimeLastShotAtMe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:264` | `SAINEnemyStatus` | método | `RegisterEnemyFlyBy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:277` | `SAINEnemyStatus` | campo | `_heardRecently` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:278` | `SAINEnemyStatus` | campo | `_enemyIsReloading` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:279` | `SAINEnemyStatus` | campo | `_enemyHasGrenade` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:280` | `SAINEnemyStatus` | campo | `_enemyIsHealing` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:281` | `SAINEnemyStatus` | campo | `_enemyShotAtMe` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:282` | `SAINEnemyStatus` | campo | `_enemyIsSuppressed` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:283` | `SAINEnemyStatus` | campo | `_enemyLooting` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:284` | `SAINEnemyStatus` | campo | `_enemySurgery` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:285` | `SAINEnemyStatus` | campo | `_shotByEnemy` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:286` | `SAINEnemyStatus` | campo | `_lookAtMe` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:287` | `SAINEnemyStatus` | campo | `_pointWeaponAtMe` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:288` | `SAINEnemyStatus` | campo | `_nextCheckEnemyLookTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:289` | `SAINEnemyStatus` | campo | `_maxDistFromPosFlareEnabled` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs:290` | `SAINEnemyStatus` | campo | `_nextCheckHealthTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:9` | `EnemyControllerEvents` | propriedade | `OnPeaceChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:10` | `EnemyControllerEvents` | propriedade | `ActiveHumanEnemyEvent` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:11` | `EnemyControllerEvents` | propriedade | `HumanInLineOfSightEvent` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:13` | `EnemyControllerEvents` | campo | `OnEnemyHit` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:15` | `EnemyControllerEvents` | campo | `OnEnemyAdded` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:17` | `EnemyControllerEvents` | campo | `OnEnemyRemoved` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:19` | `EnemyControllerEvents` | campo | `OnEnemyKilled` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:21` | `EnemyControllerEvents` | campo | `OnEnemyHeard` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:23` | `EnemyControllerEvents` | campo | `OnEnemyKnownChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:25` | `EnemyControllerEvents` | campo | `OnEnemyChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:27` | `EnemyControllerEvents` | campo | `OnEnemyHealthChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:29` | `EnemyControllerEvents` | construtor | `EnemyControllerEvents` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:32` | `EnemyControllerEvents` | método | `Init` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:43` | `EnemyControllerEvents` | método | `Dispose` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:51` | `EnemyControllerEvents` | método | `enemyHealthChanged` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:56` | `EnemyControllerEvents` | método | `EnemyChanged` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:61` | `EnemyControllerEvents` | método | `EnemyAdded` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:71` | `EnemyControllerEvents` | método | `EnemyRemoved` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:83` | `EnemyControllerEvents` | método | `enemyKnownChanged` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:88` | `EnemyControllerEvents` | método | `enemyHit` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:93` | `EnemyControllerEvents` | método | `enemyKilled` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyControllerEvents.cs:105` | `EnemyControllerEvents` | método | `enemyHeard` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:20` | `EnemyList` | propriedade | `Name` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:22` | `EnemyList` | campo | `OnListEmptyOrGetFirst` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:24` | `EnemyList` | campo | `OnListEmptyOrGetFirstHuman` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:26` | `EnemyList` | método | `Subscribe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:31` | `EnemyList` | método | `Unsubscribe` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:37` | `EnemyList` | método | `SortBy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:73` | `EnemyList` | método | `AddOrRemoveEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:87` | `EnemyList` | método | `sortByLastUpdated` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:92` | `EnemyList` | método | `First` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:107` | `EnemyList` | método | `AddEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:130` | `EnemyList` | método | `RemoveEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:167` | `EnemyList` | propriedade | `Humans` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyList.cs:168` | `EnemyList` | propriedade | `Bots` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:12` | `EnemyListController` | propriedade | `Enemies` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:13` | `EnemyListController` | propriedade | `EnemiesArray` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:15` | `EnemyListController` | construtor | `EnemyListController` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:21` | `EnemyListController` | método | `Init` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:34` | `EnemyListController` | método | `RemoveEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:42` | `EnemyListController` | método | `ManualUpdate` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:87` | `EnemyListController` | método | `Dispose` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:110` | `EnemyListController` | método | `GetEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:134` | `EnemyListController` | método | `RemoveEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:139` | `EnemyListController` | método | `RemoveEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:154` | `EnemyListController` | método | `destroyEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:166` | `EnemyListController` | método | `CheckAddEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:171` | `EnemyListController` | método | `enemyAdded` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:176` | `EnemyListController` | método | `enemyAdded` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:181` | `EnemyListController` | método | `IsBotInBotsGroup` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:200` | `EnemyListController` | método | `tryAddEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:257` | `EnemyListController` | método | `getEnemyPlayerComponent` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:279` | `EnemyListController` | método | `getEnemyInfo` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:296` | `EnemyListController` | método | `createEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:310` | `EnemyListController` | método | `IsPlayerAnEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:315` | `EnemyListController` | método | `IsPlayerFriendly` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:361` | `EnemyListController` | método | `removeEnemyInfo` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:390` | `EnemyListController` | método | `compareEnemyLists` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:437` | `EnemyListController` | método | `validateComponents` | private static | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:442` | `EnemyListController` | campo | `_nextCompareListsTime` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:443` | `EnemyListController` | campo | `COMPARE_ENEMY_LIST_FREQ` | private const | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:10` | `SAINEnemyController` | método | `Init` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:28` | `SAINEnemyController` | propriedade | `KnownEnemies` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:29` | `SAINEnemyController` | propriedade | `EnemiesInLineOfSight` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:30` | `SAINEnemyController` | propriedade | `VisibleEnemies` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:32` | `SAINEnemyController` | propriedade | `Events` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:49` | `SAINEnemyController` | construtor | `SAINEnemyController` |  | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:57` | `SAINEnemyController` | método | `ManualUpdate` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:65` | `SAINEnemyController` | método | `LateUpdate` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:92` | `SAINEnemyController` | método | `Dispose` | public override | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:103` | `SAINEnemyController` | método | `GetEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:108` | `SAINEnemyController` | método | `CheckAddEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:113` | `SAINEnemyController` | método | `RemoveEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:118` | `SAINEnemyController` | método | `IsPlayerAnEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:123` | `SAINEnemyController` | método | `IsPlayerFriendly` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:128` | `SAINEnemyController` | método | `IsBotInBotsGroup` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:133` | `SAINEnemyController` | método | `EnemyAdded` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:141` | `SAINEnemyController` | método | `EnemyRemoved` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:160` | `SAINEnemyController` | método | `UpdateEnemies` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:248` | `SAINEnemyController` | propriedade | `LastGoalEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:250` | `SAINEnemyController` | método | `ChooseEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:264` | `SAINEnemyController` | método | `ClearEnemy` | public | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:270` | `SAINEnemyController` | campo | `_preAllocList` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:272` | `SAINEnemyController` | método | `SelectEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:278` | `SAINEnemyController` | campo | `CHANGE_ENEMY_DIST_RATIO_SHOOTER` | const | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:279` | `SAINEnemyController` | campo | `CHANGE_ENEMY_DIST_RATIO_NON_SHOOTER` | const | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:280` | `SAINEnemyController` | campo | `CHANGE_ENEMY_KNOWN_KNOWN_DIST_RATIO` | const | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:281` | `SAINEnemyController` | campo | `CHANGE_ENEMY_KNOWN_SHOT_AT_ME_DIST_RATIO` | const | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:282` | `SAINEnemyController` | campo | `MAX_DISTANCE_NON_ENGAGED_PRIORITIZE_DIST` | const | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:414` | `SAINEnemyController` | método | `SelectVisibleEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:474` | `SAINEnemyController` | método | `setGoalEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:494` | `SAINEnemyController` | método | `checkDiscrepency` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:529` | `SAINEnemyController` | campo | `_goalEnemy` | private | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:531` | `SAINEnemyController` | campo | `_allyIdsToRemove` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:532` | `SAINEnemyController` | campo | `_invalidIdsToRemove` | private readonly | S06 §doc |
| `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:534` | `SAINEnemyController` | campo | `_listController` | private readonly | S06 §doc |
