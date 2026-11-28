# Inventário — EFT núcleo — N06d Perigo, procura, corrida e deitar

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **8** · Linhas: **1571**
- Tipos: **12**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `BotSearchData.cs` | 242 | BotSearchDat| N06d | N06d §doc |
| `BotMoveToEnemyData.cs` | 138 | BotMoveToEnemyDat| N06d | N06d §doc |
| `BotDangerArea.cs` | 83 | BotDangerAre| N06d | N06d §doc |
| `BotDangerPointsData.cs` | 125 | BotDangerPointsDat| N06d | N06d §doc |
| `BotAvoidDangerPlaces.cs` | 76 | BotAvoidDangerPlace| N06d | N06d §doc |
| `BotBewareGrenade.cs` | 328 | BotBewareGrenade, Class160, Class161, Class16| N06d | N06d §doc |
| `BotRun.cs` | 299 | BotRun, Class18| N06d | N06d §doc |
| `BotLay.cs` | 280 | BotLa| N06d | N06d §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `BotSearchData.cs:7` | class | `BotSearchData` | public | GClass429 | N06d §doc |
| `BotMoveToEnemyData.cs:7` | class | `BotMoveToEnemyData` | public | GClass429(owner) | N06d §doc |
| `BotDangerArea.cs:6` | class | `BotDangerArea` | public | GClass429(owner) | N06d §doc |
| `BotDangerPointsData.cs:6` | class | `BotDangerPointsData` | public | GClass429 | N06d §doc |
| `BotAvoidDangerPlaces.cs:6` | class | `BotAvoidDangerPlaces` | public | GClass429 | N06d §doc |
| `BotBewareGrenade.cs:7` | class | `BotBewareGrenade` | public | GClass429(owner) | N06d §doc |
| `BotBewareGrenade.cs:10` | class | `Class160` | public |  | N06d §doc |
| `BotBewareGrenade.cs:29` | class | `Class161` | public |  | N06d §doc |
| `BotBewareGrenade.cs:44` | class | `Class162` | public |  | N06d §doc |
| `BotRun.cs:8` | class | `BotRun` | public | GClass429 | N06d §doc |
| `BotRun.cs:11` | class | `Class189` | public |  | N06d §doc |
| `BotLay.cs:6` | class | `BotLay` | public | GClass429 | N06d §doc |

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
| `BotSearchData.cs:10` | `BotSearchData` | campo | `Going` | public | N06d §doc |
| `BotSearchData.cs:13` | `BotSearchData` | campo | `UpdatePointTimer` | public | N06d §doc |
| `BotSearchData.cs:16` | `BotSearchData` | campo | `IsReachableLast` | public | N06d §doc |
| `BotSearchData.cs:19` | `BotSearchData` | campo | `ClosePoint` | public | N06d §doc |
| `BotSearchData.cs:22` | `BotSearchData` | campo | `NextPosibleCheckTime` | public | N06d §doc |
| `BotSearchData.cs:25` | `BotSearchData` | campo | `NextPosibleGoRefresh` | public | N06d §doc |
| `BotSearchData.cs:28` | `BotSearchData` | campo | `LastCheckEnemyPos` | public | N06d §doc |
| `BotSearchData.cs:31` | `BotSearchData` | campo | `LastSearchPoint` | public | N06d §doc |
| `BotSearchData.cs:34` | `BotSearchData` | propriedade | `SearchPoint` | public | N06d §doc |
| `BotSearchData.cs:36` | `BotSearchData` | método | `Create` | public static | N06d §doc |
| `BotSearchData.cs:54` | `BotSearchData` | construtor | `BotSearchData` |  | N06d §doc |
| `BotSearchData.cs:59` | `BotSearchData` | método | `Activate` | public virtual | N06d §doc |
| `BotSearchData.cs:63` | `BotSearchData` | método | `RefreshSearchPoint` | public | N06d §doc |
| `BotSearchData.cs:74` | `BotSearchData` | método | `UpdateByNode` | public virtual | N06d §doc |
| `BotSearchData.cs:124` | `BotSearchData` | método | `GoStraightCoverPoint` | public | N06d §doc |
| `BotSearchData.cs:146` | `BotSearchData` | método | `method_0` | public | N06d §doc |
| `BotSearchData.cs:170` | `BotSearchData` | método | `method_1` | public | N06d §doc |
| `BotSearchData.cs:180` | `BotSearchData` | método | `method_2` | public | N06d §doc |
| `BotSearchData.cs:195` | `BotSearchData` | método | `method_3` | public | N06d §doc |
| `BotSearchData.cs:217` | `BotSearchData` | método | `method_4` | public | N06d §doc |
| `BotSearchData.cs:227` | `BotSearchData` | método | `method_5` | public | N06d §doc |
| `BotSearchData.cs:236` | `BotSearchData` | método | `Dispose` | public | N06d §doc |
| `BotMoveToEnemyData.cs:10` | `BotMoveToEnemyData` | campo | `SDIST_TOO_CLOSE` | public const | N06d §doc |
| `BotMoveToEnemyData.cs:13` | `BotMoveToEnemyData` | campo | `SMAPLE_DIST` | public const | N06d §doc |
| `BotMoveToEnemyData.cs:16` | `BotMoveToEnemyData` | campo | `TOOFAR_BASE_PATH_DIST` | public const | N06d §doc |
| `BotMoveToEnemyData.cs:19` | `BotMoveToEnemyData` | campo | `Path` | public | N06d §doc |
| `BotMoveToEnemyData.cs:21` | `BotMoveToEnemyData` | método | `TryMoveToEnemy` | public | N06d §doc |
| `BotMoveToEnemyData.cs:65` | `BotMoveToEnemyData` | método | `ShallRecalWay` | public | N06d §doc |
| `BotMoveToEnemyData.cs:93` | `BotMoveToEnemyData` | método | `method_0` | public | N06d §doc |
| `BotMoveToEnemyData.cs:113` | `BotMoveToEnemyData` | método | `CanMoveTo` | public | N06d §doc |
| `BotDangerArea.cs:9` | `BotDangerArea` | campo | `HORIZONTAL_POSIBLE_OFFSET` | public const | N06d §doc |
| `BotDangerArea.cs:12` | `BotDangerArea` | campo | `NextCheckAssaultPosibility` | public | N06d §doc |
| `BotDangerArea.cs:15` | `BotDangerArea` | campo | `BlockedCovers` | public | N06d §doc |
| `BotDangerArea.cs:17` | `BotDangerArea` | método | `Activate` | public | N06d §doc |
| `BotDangerArea.cs:27` | `BotDangerArea` | método | `method_0` | public | N06d §doc |
| `BotDangerArea.cs:35` | `BotDangerArea` | método | `method_1` | public | N06d §doc |
| `BotDangerArea.cs:56` | `BotDangerArea` | método | `method_2` | public | N06d §doc |
| `BotDangerArea.cs:61` | `BotDangerArea` | método | `method_3` | public | N06d §doc |
| `BotDangerArea.cs:70` | `BotDangerArea` | método | `method_4` | public | N06d §doc |
| `BotDangerArea.cs:75` | `BotDangerArea` | método | `Dispose` | public | N06d §doc |
| `BotDangerPointsData.cs:8` | `BotDangerPointsData` | campo | `place` | public | N06d §doc |
| `BotDangerPointsData.cs:10` | `BotDangerPointsData` | campo | `realDanger` | public | N06d §doc |
| `BotDangerPointsData.cs:12` | `BotDangerPointsData` | campo | `ExpireTime` | public | N06d §doc |
| `BotDangerPointsData.cs:14` | `BotDangerPointsData` | campo | `PanicType` | public | N06d §doc |
| `BotDangerPointsData.cs:16` | `BotDangerPointsData` | campo | `PanicPower` | public | N06d §doc |
| `BotDangerPointsData.cs:36` | `BotDangerPointsData` | propriedade | `HaveDangePoints` | public | N06d §doc |
| `BotDangerPointsData.cs:38` | `BotDangerPointsData` | construtor | `BotDangerPointsData` |  | N06d §doc |
| `BotDangerPointsData.cs:43` | `BotDangerPointsData` | método | `SetAllDangerNull` | public | N06d §doc |
| `BotDangerPointsData.cs:51` | `BotDangerPointsData` | método | `AddPointOfDanger` | public | N06d §doc |
| `BotDangerPointsData.cs:112` | `BotDangerPointsData` | método | `CheckDangerPoints` | public | N06d §doc |
| `BotDangerPointsData.cs:120` | `BotDangerPointsData` | método | `method_0` | public | N06d §doc |
| `BotAvoidDangerPlaces.cs:9` | `BotAvoidDangerPlaces` | campo | `NextCheck` | public | N06d §doc |
| `BotAvoidDangerPlaces.cs:11` | `BotAvoidDangerPlaces` | método | `Update` | public | N06d §doc |
| `BotAvoidDangerPlaces.cs:72` | `BotAvoidDangerPlaces` | construtor | `BotAvoidDangerPlaces` |  | N06d §doc |
| `BotBewareGrenade.cs:12` | `Class160` | campo | `botBewareGrenade_0` | public | N06d §doc |
| `BotBewareGrenade.cs:14` | `Class160` | campo | `grenade` | public | N06d §doc |
| `BotBewareGrenade.cs:16` | `Class160` | campo | `danger` | public | N06d §doc |
| `BotBewareGrenade.cs:18` | `Class160` | método | `method_0` | public | N06d §doc |
| `BotBewareGrenade.cs:31` | `Class161` | campo | `grenade` | public | N06d §doc |
| `BotBewareGrenade.cs:33` | `Class161` | método | `method_0` | public | N06d §doc |
| `BotBewareGrenade.cs:46` | `Class162` | campo | `grenade` | public | N06d §doc |
| `BotBewareGrenade.cs:48` | `Class162` | campo | `distToGrenade` | public | N06d §doc |
| `BotBewareGrenade.cs:50` | `Class162` | campo | `botBewareGrenade_0` | public | N06d §doc |
| `BotBewareGrenade.cs:52` | `Class162` | campo | `danger` | public | N06d §doc |
| `BotBewareGrenade.cs:54` | `Class162` | campo | `isMyFlash` | public | N06d §doc |
| `BotBewareGrenade.cs:56` | `Class162` | método | `method_0` | public | N06d §doc |
| `BotBewareGrenade.cs:72` | `BotBewareGrenade` | campo | `GrenadeDangerPoint` | public | N06d §doc |
| `BotBewareGrenade.cs:74` | `BotBewareGrenade` | campo | `OnBewareGrenade` | public | N06d §doc |
| `BotBewareGrenade.cs:77` | `BotBewareGrenade` | campo | `EndPeriodOfIgnore` | public | N06d §doc |
| `BotBewareGrenade.cs:80` | `BotBewareGrenade` | campo | `NextPosibleRunTime` | public | N06d §doc |
| `BotBewareGrenade.cs:83` | `BotBewareGrenade` | campo | `DELTA_CALC_TIME` | public | N06d §doc |
| `BotBewareGrenade.cs:86` | `BotBewareGrenade` | campo | `DeltaGoCheck` | public | N06d §doc |
| `BotBewareGrenade.cs:89` | `BotBewareGrenade` | campo | `DoExtraSearch` | public | N06d §doc |
| `BotBewareGrenade.cs:91` | `BotBewareGrenade` | método | `TurnAwayFlash` | public | N06d §doc |
| `BotBewareGrenade.cs:96` | `BotBewareGrenade` | método | `AddGrenadeDanger` | public | N06d §doc |
| `BotBewareGrenade.cs:148` | `BotBewareGrenade` | método | `ShallRunAway` | public | N06d §doc |
| `BotBewareGrenade.cs:174` | `BotBewareGrenade` | método | `DrawGizmosSelected` | public | N06d §doc |
| `BotBewareGrenade.cs:183` | `BotBewareGrenade` | método | `IgnoreGrenadesForSec` | public | N06d §doc |
| `BotBewareGrenade.cs:188` | `BotBewareGrenade` | método | `UpdateByNode` | public | N06d §doc |
| `BotBewareGrenade.cs:194` | `BotBewareGrenade` | método | `method_0` | public | N06d §doc |
| `BotBewareGrenade.cs:203` | `BotBewareGrenade` | método | `method_1` | public | N06d §doc |
| `BotBewareGrenade.cs:241` | `BotBewareGrenade` | método | `method_2` | public | N06d §doc |
| `BotBewareGrenade.cs:246` | `BotBewareGrenade` | método | `method_3` | public | N06d §doc |
| `BotBewareGrenade.cs:254` | `BotBewareGrenade` | método | `method_4` | public | N06d §doc |
| `BotBewareGrenade.cs:259` | `BotBewareGrenade` | método | `method_5` | public | N06d §doc |
| `BotBewareGrenade.cs:291` | `BotBewareGrenade` | método | `method_6` | public | N06d §doc |
| `BotBewareGrenade.cs:313` | `BotBewareGrenade` | método | `method_7` | public | N06d §doc |
| `BotBewareGrenade.cs:320` | `BotBewareGrenade` | método | `SawGrenadeSoFar` | public | N06d §doc |
| `BotRun.cs:13` | `Class189` | campo | `botRun_0` | public | N06d §doc |
| `BotRun.cs:15` | `Class189` | campo | `zigZag` | public | N06d §doc |
| `BotRun.cs:17` | `Class189` | método | `method_0` | public | N06d §doc |
| `BotRun.cs:25` | `BotRun` | campo | `CachePath` | public static | N06d §doc |
| `BotRun.cs:28` | `BotRun` | campo | `GoodCoverRechceckTime` | public | N06d §doc |
| `BotRun.cs:31` | `BotRun` | campo | `NextPosibleRunTime` | public | N06d §doc |
| `BotRun.cs:34` | `BotRun` | campo | `TryRunUntil` | public | N06d §doc |
| `BotRun.cs:37` | `BotRun` | campo | `TryRunUntilVal` | public | N06d §doc |
| `BotRun.cs:40` | `BotRun` | campo | `Going` | public | N06d §doc |
| `BotRun.cs:43` | `BotRun` | campo | `NextTimeHeckRun` | public | N06d §doc |
| `BotRun.cs:46` | `BotRun` | campo | `NextRecalcMove` | public | N06d §doc |
| `BotRun.cs:49` | `BotRun` | campo | `CanRunByManyShoots` | public | N06d §doc |
| `BotRun.cs:51` | `BotRun` | método | `CalcPathToMoveZigZagAndGo` | public static | N06d §doc |
| `BotRun.cs:67` | `BotRun` | método | `smethod_0` | public static | N06d §doc |
| `BotRun.cs:86` | `BotRun` | construtor | `BotRun` |  | N06d §doc |
| `BotRun.cs:92` | `BotRun` | método | `Run` | public | N06d §doc |
| `BotRun.cs:98` | `BotRun` | método | `RunAwayGrenade` | public | N06d §doc |
| `BotRun.cs:103` | `BotRun` | método | `Run` | public | N06d §doc |
| `BotRun.cs:117` | `BotRun` | método | `EndMove` | public | N06d §doc |
| `BotRun.cs:122` | `BotRun` | método | `CheckRunByShoots` | public | N06d §doc |
| `BotRun.cs:154` | `BotRun` | método | `RunFor` | public | N06d §doc |
| `BotRun.cs:160` | `BotRun` | método | `StopRunAnyway` | public | N06d §doc |
| `BotRun.cs:165` | `BotRun` | método | `ShallRunAnyway` | public | N06d §doc |
| `BotRun.cs:187` | `BotRun` | método | `IsCoverGoodForRun` | public | N06d §doc |
| `BotRun.cs:196` | `BotRun` | método | `method_0` | public | N06d §doc |
| `BotRun.cs:245` | `BotRun` | método | `method_1` | public | N06d §doc |
| `BotRun.cs:253` | `BotRun` | método | `method_2` | public | N06d §doc |
| `BotRun.cs:262` | `BotRun` | método | `method_3` | public | N06d §doc |
| `BotLay.cs:8` | `BotLay` | campo | `LAY_SHOOT_HEIGHT` | public const | N06d §doc |
| `BotLay.cs:11` | `BotLay` | campo | `DamageTimes` | public | N06d §doc |
| `BotLay.cs:14` | `BotLay` | campo | `LayTime` | public | N06d §doc |
| `BotLay.cs:17` | `BotLay` | campo | `NextAttackCheckCanLay` | public | N06d §doc |
| `BotLay.cs:20` | `BotLay` | campo | `NextPosibleCheckCanLay` | public | N06d §doc |
| `BotLay.cs:23` | `BotLay` | campo | `NextPosibleGetUp` | public | N06d §doc |
| `BotLay.cs:26` | `BotLay` | campo | `Tan` | public | N06d §doc |
| `BotLay.cs:29` | `BotLay` | campo | `MovementContext` | public | N06d §doc |
| `BotLay.cs:32` | `BotLay` | campo | `EndPeriodNoCheck` | public | N06d §doc |
| `BotLay.cs:86` | `BotLay` | campo | `OnLay` | public | N06d §doc |
| `BotLay.cs:88` | `BotLay` | construtor | `BotLay` |  | N06d §doc |
| `BotLay.cs:96` | `BotLay` | método | `Activate` | public | N06d §doc |
| `BotLay.cs:101` | `BotLay` | método | `DelayPosibleLayFor` | public | N06d §doc |
| `BotLay.cs:106` | `BotLay` | método | `CanLayByPeriod` | public | N06d §doc |
| `BotLay.cs:111` | `BotLay` | método | `TryLay` | public | N06d §doc |
| `BotLay.cs:141` | `BotLay` | método | `CanShootPos` | public | N06d §doc |
| `BotLay.cs:155` | `BotLay` | método | `CanShootPos` | public | N06d §doc |
| `BotLay.cs:182` | `BotLay` | método | `GetUp` | public | N06d §doc |
| `BotLay.cs:190` | `BotLay` | método | `CheckGetUp` | public | N06d §doc |
| `BotLay.cs:198` | `BotLay` | método | `Damaged` | public | N06d §doc |
| `BotLay.cs:207` | `BotLay` | método | `CheckDistGood` | public | N06d §doc |
| `BotLay.cs:221` | `BotLay` | método | `CanLayWithoutCheck` | public | N06d §doc |
| `BotLay.cs:226` | `BotLay` | método | `method_0` | public | N06d §doc |
| `BotLay.cs:234` | `BotLay` | método | `method_1` | public | N06d §doc |
| `BotLay.cs:276` | `BotLay` | método | `Dispose` | public | N06d §doc |
