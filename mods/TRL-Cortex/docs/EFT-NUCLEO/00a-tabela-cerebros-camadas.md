# EFT — Tabela de cérebros e camadas (gerada por script)

> Gerada por `mods/TRL-Cortex/scripts/tabela_cerebros_eft.py` a partir de `references/eft-decompiled/Assembly-CSharp/` (`StandartBotBrain.Activate` + construtor de cada `BaseBrain`). **Alias** = rótulo comunitário SPT 4.1, não verificado. **`Name()`** = nome real, que é o que o BigBrain usa em `RemoveLayer`; *não literal* = calculado em runtime (o BigBrain não consegue removê-la por um nome fixo confiável). **Prioridade:** maior vence. **Condicional:** a camada é criada dentro de um `if` do construtor.

Comum a todos os cérebros (`BaseBrain.cs:17-28`, `:82-118`): camada de debug ID 1000 (`GClass71`) e camadas de evento 501-507 conforme `EventsPriority()`.

## `GClass355` — StandardAssaultLayersStrategy — ShortName `Assault`

Papéis: (default) · arquivo `GClass355.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 6 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 70 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 72 |  |
| 9 | `GClass87` | ForcedForHelpAssaultLayer | `Help` | 70 | true | 74 |  |
| 11 | `GClass84` | FightRequestLayer | *não literal* | 65 | true | 76 |  |
| 21 | `GClass45` | AssaultEnemyFarLayer | `AssaultEnemyFar` | 59 | true | 78 |  |
| 18 | `GClass41` | PushAndSuppressLayer | `PushAndSup` | 58 | activeOnStart | 81 |  |
| 1 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 55 | true | 83 |  |
| 5 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 85 |  |
| 16 | `Class105` | PursuitLayer | `Pursuit` | 25 | true | 87 |  |
| 3 | `GClass46` | AssaultTargetLayer | `Simple Target` | 20 | true | 89 |  |
| 8 | `Class103` | LeaveMapLayer | `Leave Map` | 10 | true | 91 |  |
| 7 | `GClass174` | StandByLogicLayer | `StandBy` | 8 | true | 93 |  |
| 10 | `GClass132` | PatrolActionsLayer | `Utility peace` | 6 | true | 95 |  |
| 19 | `GClass117` | LootPatrolLayer | `LootPatrol` | 4 | true | 97 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 2 | true | 99 |  |

## `GClass310` — ArenaFighterLayersStrategy — ShortName `ArenaFighter`

Papéis: arenaFighter · arquivo `GClass310.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 41 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 43 |  |
| 9 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 45 |  |
| 1 | `GClass142` | PmcLayer | `Pmc` | 60 | true | 47 |  |
| 6 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 49 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 51 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 53 |  |
| 8 | `GClass132` | PatrolActionsLayer | `Utility peace` | 3 | true | 55 |  |
| 7 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 57 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 59 |  |

## `GClass311` — AssaultGroupLayersStrategy — ShortName `PMC`

Papéis: assaultGroup [withPursuit: true] · arquivo `GClass311.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 52 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 54 |  |
| 10 | `GClass87` | ForcedForHelpAssaultLayer | `Help` | 75 | true | 56 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 73 | true | 58 |  |
| 9 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 60 |  |
| 14 | `GClass45` | AssaultEnemyFarLayer | `AssaultEnemyFar` | 61 | true | 62 |  |
| 1 | `GClass142` | PmcLayer | `Pmc` | 60 | true | 64 |  |
| 6 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 66 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 68 |  |
| 13 | `Class105` | PursuitLayer | `Pursuit` | 25 | true | 72 | sim |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 75 |  |
| 8 | `GClass132` | PatrolActionsLayer | `Utility peace` | 3 | true | 77 |  |
| 7 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 79 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 81 |  |

## `GClass312` — BossBoarLayersStrategy — ShortName `BossBoar`

Papéis: bossBoar · arquivo `GClass312.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 3 | `GClass49` | BoarAvoidDangerLayer | `BoarGrenadeDanger` | 100 | true | 25 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 27 |  |
| 4 | `GClass118` | MalfunctionLayer | `Malfunction` | 60 | true | 29 |  |
| 1 | `GClass56` | BoarFightAbstractLayer | `BossBoarFight` | 50 | true | 31 |  |
| 2 | `GClass54` | BossBoarPatrolLayer | `BsBoarPatrol` | 0 | true | 33 |  |

## `GClass313` — BossBoarSniperLayersStrategy — ShortName `BoarSniper`

Papéis: bossBoarSniper · arquivo `GClass313.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 4 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 25 |  |
| 1 | `GClass57` | BoarSniperEnemyLayer | `BoarSnEn` | 30 | true | 27 |  |
| 3 | `GClass59` | BoarSniperTargetLayer | `Boar sn tg` | 20 | true | 29 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 1 | true | 31 |  |

## `GClass314` — BossBullyLayersStrategy — ShortName `BossBully`

Papéis: bossBully · arquivo `GClass314.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 31 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 33 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 35 |  |
| 6 | `GClass60` | BossBullyLayer | `Bully Layer` | 60 | true | 37 |  |
| 1 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 39 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 41 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 43 |  |

## `GClass338` — BossGluharLayersStrategy — ShortName `BossGluhar`

Papéis: bossGluhar · arquivo `GClass338.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 90 | true | 34 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 88 | true | 36 |  |
| 1 | `GClass66` | BossGluharFightLayer | `BossGlFight` | 65 | true | 38 |  |
| 7 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 40 |  |
| 8 | `GClass144` | FollowerGluharFightProtectLayer | `SecurityGluhar` | 60 | true | 42 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 44 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 46 |  |

## `GClass342` — KillaLayersStrategy — ShortName `Killa`

Papéis: bossKilla · arquivo `GClass342.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 28 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 30 |  |
| 1 | `GClass62` | BossKillaLayer | `Kill logic` | 60 | true | 32 |  |
| 3 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 34 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 36 |  |

## `GClass315` — BossKillaAgroLayersStrategy — ShortName `KillaAgro`

Papéis: bossKillaAgro · arquivo `GClass315.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 44 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 46 |  |
| 7 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 48 |  |
| 2 | `GClass156` | BossKillaAgroFightLayerClose | `KillaAgro` | 50 | true | 50 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 40 | true | 52 |  |
| 4 | `GClass47` | BossKillaAgroSearchLayer | `Simple Target` | 9 | true | 54 |  |
| 3 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 0 | true | 56 |  |

## `BossKnightBrainClass` — BossKnightLayersStrategy — ShortName `Knight`

Papéis: bossKnight · arquivo `BossKnightBrainClass.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 47 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 49 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 51 |  |
| 14 | `GClass42` | AssaultBuildingLayer | `Assault Building` | 72 | true | 53 |  |
| 8 | `GClass43` | ControlBuildingLayer | `Enemy Building` | 70 | true | 55 |  |
| 1 | `GClass80` | BossKnightFightLayer | `KnightFight` | 62 | true | 57 |  |
| 2 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 59 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 61 |  |
| 3 | `GClass79` | BirdEyePatrolLayer | `PtrlBirdEye` | 0 | true | 63 |  |

## `GClass357` — BossKojaniyLayersStrategy — ShortName `BossKojaniy`

Papéis: bossKojaniy · arquivo `GClass357.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 38 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 40 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 42 |  |
| 1 | `GClass104` | BossKojaniyLayer | `KojaniyB_Enemy` | 60 | true | 44 |  |
| 2 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 11 | true | 46 |  |
| 3 | `GClass106` | KojaniyTargetLogicLayer | `Kojaniy Target` | 40 | true | 48 |  |

## `GClass343` — BossKolontayLayersStrategy — ShortName `BossKolontay`

Papéis: bossKolontay · arquivo `GClass343.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 90 | true | 57 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 88 | true | 59 |  |
| 11 | `GClass114` | KolontayEnemyNoAtMyHouse | `Kln_NIMH` | 77 | true | 61 |  |
| 7 | `GClass111` | BossKolontaySoloFight | `KlnSolo` | 75 | true | 63 |  |
| 3 | `GClass110` | BossKolontayFightLayer | `KolontayFight` | 65 | true | 65 |  |
| 1 | `GClass116` | KolontayTargetLayer | `KlnTrg` | 45 | true | 67 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 69 |  |

## `GClass316` — BossPartisanLayersStrategy — ShortName `BossPartisan`

Papéis: bossPartisan · arquivo `GClass316.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 130 | true | 71 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 120 | true | 73 |  |
| 14 | `GClass127` | PartisanFightManyLayer | `PrtFMN` | 110 | true | 75 |  |
| 7 | `GClass129` | PartisanPersuitLayer | `PrtPst` | 100 | true | 77 |  |
| 16 | `GClass128` | PartisanZeroSavageLayer | `PrtZrSvg` | 95 | true | 79 |  |
| 1 | `GClass126` | PartisanFightLayer | `PrtFight` | 90 | true | 81 |  |
| 15 | `GClass121` | PartisanBadSavageLayer | `PrtBadTrg` | 85 | true | 83 |  |
| 4 | `GClass131` | PartisanStalkeringManyLayer | `PrtMany` | 80 | true | 85 |  |
| 3 | `GClass130` | PartisanStalkeringLayer | `PrtStalk` | 70 | true | 87 |  |
| 6 | `GClass123` | PartisanPlantingTargetLayer | `PartisanMine` | 60 | true | 89 |  |
| 17 | `GClass124` | PartisanPlantingTargetManyLayer | `PartMineAll` | 50 | true | 91 |  |
| 18 | `GClass100` | HoldOrCoverTargetLayer | `HoldOrCoverT` | 40 | true | 93 |  |
| 2 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 11 | true | 95 |  |

## `GClass317` — BossSanitarLayersStrategy — ShortName `BossSanitar`

Papéis: bossSanitar · arquivo `GClass317.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 51 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 53 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 55 |  |
| 6 | `GClass147` | BossSanitarFightLayer | `BossSanitarFight` | 62 | true | 57 |  |
| 1 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 59 |  |
| 7 | `GClass149` | SanitarTargetLayer | `SanitarGoal` | 22 | true | 61 |  |
| 3 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 63 |  |
| 8 | `GClass132` | PatrolActionsLayer | `Utility peace` | 2 | true | 65 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 67 |  |

## `GClass319` — BossTagillaLayersStrategy — ShortName `Tagilla`

Papéis: bossTagilla, infectedTagilla · arquivo `GClass319.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 34 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 36 |  |
| 7 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 38 |  |
| 1 | `GClass160` | BossTagillaAmbushLayer | `TagillaAmbush` | 60 | true | 40 |  |
| 2 | `GClass162` | BossTagillaMainLayer | `TagillaMain` | 50 | true | 42 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 40 | true | 44 |  |
| 4 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 46 |  |
| 3 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 48 |  |

## `GClass318` — BossTagillaAgroLayersStrategy — ShortName `TagillaAgro`

Papéis: bossTagillaAgro · arquivo `GClass318.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 36 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 38 |  |
| 7 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 40 |  |
| 2 | `GClass159` | BossTagillaAgroFightLayerClose | `TagillaAgro` | 50 | true | 42 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 40 | true | 44 |  |
| 4 | `GClass163` | TagillaSearchLayer | `ATag search` | 9 | true | 46 |  |
| 3 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 48 |  |

## `GClass320` — BossTestLayersStrategy — ShortName `BossTest`

Papéis: bossTest · arquivo `GClass320.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 2 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 180 | true | 19 |  |
| 1 | `GClass164` | TestLayer | `TestLayer` | 100 | true | 21 |  |
| 3 | `GClass165` | TestSecondLayer | `TestLayer` | 80 | true | 23 |  |

## `GClass321` — BossZryachiyLayersStrategy — ShortName `BossZryachiy`

Papéis: bossZryachiy · arquivo `GClass321.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 4 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 31 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 33 |  |
| 3 | `GClass169` | ZryachiyCloseFightLayer | `CloseZrFight` | 50 | true | 35 |  |
| 1 | `GClass170` | ZryachiyFightLayer | `ZryachiyFight` | 40 | true | 37 |  |
| 5 | `GClass173` | ZryachiyCheckCloseEnemiesLayer | `CheckZryachiy` | 30 | true | 39 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 20 | true | 41 |  |
| 2 | `GClass172` | ZryachiyPatrolLayer | `LayingPatrol` | 0 | true | 43 |  |

## `GClass325` — ObdolbosLayersStrategy — ShortName `Obdolbs`

Papéis: crazyAssaultEvent · arquivo `GClass325.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 22 |  |
| 14 | `Class100` | ObdolbosEventFightLayer | `ObdolbosFight` | 72 | true | 24 |  |
| 3 | `GClass74` | ObdolbosEventPatrolLayer | `Obd Ptrl` | 10 | true | 26 |  |

## `GClass322` — CursedAssaultLayersStrategy — ShortName `CursAssault`

Papéis: cursedAssault · arquivo `GClass322.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 6 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 49 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 51 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 53 |  |
| 9 | `GClass87` | ForcedForHelpAssaultLayer | `Help` | 65 | true | 55 |  |
| 1 | `GClass88` | GroupAttackLayer | `GroupForce` | 50 | true | 57 |  |
| 13 | `Class105` | PursuitLayer | `Pursuit` | 45 | true | 60 |  |
| 5 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 62 |  |
| 8 | `Class103` | LeaveMapLayer | `Leave Map` | 4 | true | 64 |  |
| 7 | `GClass174` | StandByLogicLayer | `StandBy` | 3 | true | 66 |  |
| 10 | `GClass132` | PatrolActionsLayer | `Utility peace` | 2 | true | 68 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 1 | true | 70 |  |

## `ExUsecBrainClass` — ExUsecLayersStrategy — ShortName `ExUsec`

Papéis: exUsec · arquivo `ExUsecBrainClass.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 100 | true | 154 |  |
| 17 | `GClass88` | GroupAttackLayer | `GroupForce` | 95 | false | 156 |  |
| 15 | `GClass83` | ExUsecPeacefulRequestLayer | `ExURequest` | 80 | true | 158 |  |
| 10 | `GClass81` | StationaryWithSuppressLayer | *não literal* | 75 | Bool_0 | 160 |  |
| 11 | `GClass118` | MalfunctionLayer | `Malfunction` | 73 | true | 162 |  |
| 9 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 164 |  |
| 12 | `GClass166` | WarnPlayerLayer | `Warn` | 65 | true | 166 |  |
| 1 | `GClass142` | PmcLayer | `Pmc` | 60 | true | 168 |  |
| 6 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 170 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 172 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 174 |  |
| 8 | `GClass132` | PatrolActionsLayer | `Utility peace` | 3 | true | 176 |  |
| 7 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 178 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 180 |  |

## `GClass329` — FollowerBigPipeLayersStrategy — ShortName `BigPipe`

Papéis: followerBigPipe · arquivo `GClass329.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 34 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 36 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 38 |  |
| 13 | `GClass42` | AssaultBuildingLayer | `Assault Building` | 72 | true | 40 |  |
| 8 | `GClass43` | ControlBuildingLayer | `Enemy Building` | 70 | true | 42 |  |
| 2 | `GClass63` | BigPipeFightLayer | `Kill logic` | 60 | true | 44 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 46 |  |
| 3 | `GClass79` | BirdEyePatrolLayer | `PtrlBirdEye` | 0 | true | 48 |  |

## `GClass330` — FollowerBirdEyeLayersStrategy — ShortName `BirdEye`

Papéis: followerBirdEye · arquivo `GClass330.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 37 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 39 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 41 |  |
| 13 | `GClass42` | AssaultBuildingLayer | `Assault Building` | 72 | true | 43 |  |
| 7 | `GClass43` | ControlBuildingLayer | `Enemy Building` | 70 | true | 45 |  |
| 8 | `GClass78` | BirdEyeHoldLayer | `BirdHold` | 55 | true | 47 |  |
| 2 | `GClass77` | BirdEyeFightLayer | *não literal* | 50 | true | 49 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 51 |  |
| 3 | `GClass79` | BirdEyePatrolLayer | `PtrlBirdEye` | 0 | true | 53 |  |

## `GClass331` — FollowerBoarLayersStrategy — ShortName `None`

Papéis: followerBoar [closePatrol: false], followerBoarClose1 [closePatrol: true], followerBoarClose2 [closePatrol: true] · arquivo `GClass331.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 3 | `GClass49` | BoarAvoidDangerLayer | `BoarGrenadeDanger` | 120 | true | 40 |  |
| 8 | `GClass83` | ExUsecPeacefulRequestLayer | `ExURequest` | 80 | true | 42 |  |
| 6 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 44 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 46 |  |
| 7 | `GClass84` | FightRequestLayer | *não literal* | 74 | true | 48 |  |
| 5 | `GClass82` | FollowerBoarStationaryLayer | `BoarStationary` | 70 | true | 50 |  |
| 1 | `GClass58` | FollowerBoarFigthLayer | `FBoarFght` | 50 | true | 52 |  |
| 2 | `GClass52` | BoarClosePatrolLayer | `BoarClPatrol` | 20 | true | 58 | sim |
| 2 | `GClass53` | BoarPatrolLayer | `BoarPatrol` | 20 | true | 63 | sim |
| 9 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 5 | true | 66 |  |

## `GClass332` — FollowerBullyLayersStrategy — ShortName `FollowerBully`

Papéis: followerBully · arquivo `GClass332.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 6 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 40 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 42 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 44 |  |
| 5 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 46 |  |
| 1 | `GClass143` | FollowerBullyProtectLayer | `Follower bully` | 60 | true | 48 |  |
| 7 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 50 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 52 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 54 |  |
| 8 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 56 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 58 |  |

## `GClass339` — FollowerGluharAssaultLayersStrategy — ShortName `FollowerGluharAssault`

Papéis: followerGluharAssault · arquivo `GClass339.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 55 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 57 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 59 |  |
| 10 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 61 |  |
| 1 | `GClass67` | FollowerGluharAssaultFightLayer | `GluhAssKilla` | 65 | true | 63 |  |
| 8 | `GClass64` | GluharAsKillaLayer | `GluharKilla` | 55 | true | 65 |  |
| 7 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 67 |  |
| 15 | `GClass101` | HoldOrCoverFightLayer | `HoldOrCoverF` | 47 | true | 69 |  |
| 9 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 71 |  |
| 3 | `GClass90` | GluharTargetLayer | `GlGoal` | 14 | true | 73 |  |
| 43 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 75 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 77 |  |

## `GClass341` — FollowerGluharScoutLayersStrategy — ShortName `FollowerGluharScout`

Papéis: followerGluharScout · arquivo `GClass341.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 57 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 59 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 61 |  |
| 10 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 63 |  |
| 1 | `GClass68` | FollowerGluharScoutFightLayer | `FlGlScout` | 65 | true | 65 |  |
| 7 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 67 |  |
| 9 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 69 |  |
| 6 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 71 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 73 |  |

## `GClass340` — FollowerGluharProtectLayersStrategy — ShortName `FollowerGluharProtect`

Papéis: followerGluharSecurity, followerGluharSnipe · arquivo `GClass340.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 43 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 45 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 47 |  |
| 10 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 49 |  |
| 1 | `GClass144` | FollowerGluharFightProtectLayer | `SecurityGluhar` | 60 | true | 51 |  |
| 7 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 53 |  |
| 3 | `GClass91` | HoldNearBossLayer | `HoldNearBoss` | 46 | true | 55 |  |
| 9 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 57 |  |
| 43 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 59 |  |
| 22 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 61 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 63 |  |

## `BossKojaniyBrainClass` — FollowerKojaniyLayersStrategy — ShortName `FollowerKojaniy`

Papéis: followerKojaniy · arquivo `BossKojaniyBrainClass.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 43 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 45 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 47 |  |
| 1 | `GClass105` | FollowerKojaniyLayer | `FolKojEnemy` | 60 | true | 49 |  |
| 8 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 51 |  |
| 2 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 11 | true | 53 |  |
| 3 | `GClass106` | KojaniyTargetLogicLayer | `Kojaniy Target` | 40 | true | 55 |  |

## `GClass344` — FollowerKolontayAssaultStrategy — ShortName `FlKlnAslt`

Papéis: followerKolontayAssault · arquivo `GClass344.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 62 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 64 |  |
| 11 | `GClass114` | KolontayEnemyNoAtMyHouse | `Kln_NIMH` | 77 | true | 66 |  |
| 8 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 68 |  |
| 10 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 70 |  |
| 1 | `GClass115` | KolontayForceAttackLayer | `KlnForceAtk` | 60 | true | 72 |  |
| 13 | `GClass113` | KolontayAssaultProtectLayer | `KolontayAP` | 59 | true | 74 |  |
| 9 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 76 |  |
| 43 | `GClass116` | KolontayTargetLayer | `KlnTrg` | 9 | true | 78 |  |
| 22 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 80 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 82 |  |

## `GClass345` — FollowerKolontaySecutiryLayersStrategy — ShortName `KolonSec`

Papéis: followerKolontaySecurity · arquivo `GClass345.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 47 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 49 |  |
| 11 | `GClass114` | KolontayEnemyNoAtMyHouse | `Kln_NIMH` | 77 | true | 51 |  |
| 10 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 53 |  |
| 1 | `GClass112` | FollowerKolontayFightProtectLayer | `SecurityKln` | 60 | true | 55 |  |
| 8 | `GClass166` | WarnPlayerLayer | `Warn` | 50 | true | 57 |  |
| 3 | `GClass92` | KolontayHoldNearBossLayer | `HoldNearBoss` | 46 | true | 59 |  |
| 9 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 61 |  |
| 43 | `GClass116` | KolontayTargetLayer | `KlnTrg` | 9 | true | 63 |  |
| 22 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 65 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 67 |  |

## `GClass333` — FollowerSanitarLayersStrategy — ShortName `FollowerSanitar`

Papéis: followerSanitar · arquivo `GClass333.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 51 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 53 |  |
| 13 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 55 |  |
| 11 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 57 |  |
| 6 | `GClass148` | FollowerSanitarFightLayer | `FlSanFight` | 62 | true | 59 |  |
| 1 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 61 |  |
| 9 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 63 |  |
| 7 | `GClass149` | SanitarTargetLayer | `SanitarGoal` | 22 | true | 65 |  |
| 3 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 67 |  |
| 10 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 69 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 71 |  |

## `GClass334` — FollowerTagillaLayersStrategy — ShortName `TagillaFollower`

Papéis: followerTagilla · arquivo `GClass334.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 37 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 39 |  |
| 6 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 41 |  |
| 7 | `GClass161` | BossTagillaHelpsKillaLayer | `TagillaFollower` | 65 | true | 43 |  |
| 1 | `GClass160` | BossTagillaAmbushLayer | `TagillaAmbush` | 60 | true | 45 |  |
| 2 | `GClass162` | BossTagillaMainLayer | `TagillaMain` | 50 | true | 47 |  |
| 8 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 49 |  |
| 4 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 51 |  |
| 3 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 53 |  |

## `GClass335` — FollowerZryachiyLayersStrategy — ShortName `Fl_Zraychiy`

Papéis: followerZryachiy · arquivo `GClass335.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 4 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 31 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 33 |  |
| 3 | `GClass169` | ZryachiyCloseFightLayer | `CloseZrFight` | 50 | true | 35 |  |
| 1 | `GClass171` | ZryachiyFollowerFightLayer | `FlZryachFight` | 40 | true | 37 |  |
| 5 | `GClass173` | ZryachiyCheckCloseEnemiesLayer | `CheckZryachiy` | 30 | true | 39 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 20 | true | 41 |  |
| 2 | `GClass172` | ZryachiyPatrolLayer | `LayingPatrol` | 0 | true | 43 |  |

## `GClass336` — GifterLayersStrategy — ShortName `Gifter`

Papéis: gifter · arquivo `GClass336.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 6 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 49 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 51 |  |
| 9 | `GClass89` | GifterLayer | `Gifter` | 70 | true | 53 |  |
| 11 | `GClass84` | FightRequestLayer | *não literal* | 65 | true | 55 |  |
| 1 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 55 | true | 57 |  |
| 5 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 59 |  |
| 3 | `GClass46` | AssaultTargetLayer | `Simple Target` | 20 | true | 61 |  |
| 8 | `Class103` | LeaveMapLayer | `Leave Map` | 4 | true | 63 |  |
| 7 | `GClass174` | StandByLogicLayer | `StandBy` | 3 | true | 65 |  |
| 10 | `GClass132` | PatrolActionsLayer | `Utility peace` | 2 | true | 67 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 1 | true | 69 |  |

## `GClass324` — InfectedLayersStrategy — ShortName `None`

Papéis: infectedAssault, infectedPmc, infectedCivil, infectedLaborant · arquivo `GClass324.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `Class102` | InfectedWaitLayer | `InfectedWait` | 90 | false | 81 |  |
| 6 | `GClass85` | InfectedFightRequestLayer | *não literal* | 70 | true | 83 |  |
| 7 | `GClass140` | InfectedPeacefulRequestLayer | *não literal* | 65 | true | 84 |  |
| 1 | `GClass98` | InfectedAttackLayer | *não literal* | 61 | true | 87 |  |
| 2 | `Class101` | InfectedTargetLayer | `InfectedTarget` | 30 | true | 91 |  |
| 3 | `GClass99` | InfectedPatrolLayer | `InfectedPatrol` | 11 | true | 93 |  |

## `GClass346` — MarksmanLayersStrategy — ShortName `Marksman`

Papéis: marksman · arquivo `GClass346.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 4 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 25 |  |
| 1 | `GClass40` | MarksmanEnemyLayer | `MarksmanEnemy` | 30 | true | 27 |  |
| 3 | `GClass119` | MarksmanTargetLayer | `MarksmanTarget` | 20 | true | 29 |  |
| 5 | `GClass174` | StandByLogicLayer | `StandBy` | 3 | true | 31 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 1 | true | 33 |  |

## `GClass347` — PeacefullZryachiyEventLayersStrategy — ShortName `PeaceZryachiy`

Papéis: peacefullZryachiyEvent · arquivo `GClass347.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 30 |  |
| 6 | `GClass89` | GifterLayer | `Gifter` | 70 | true | 32 |  |
| 1 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 55 | true | 34 |  |
| 3 | `GClass46` | AssaultTargetLayer | `Simple Target` | 20 | true | 36 |  |
| 2 | `GClass93` | PeaceZryachiyPatrol | `Peace Zrch Prtl` | 0 | true | 38 |  |

## `GClass348` — PmcBearLayersStrategy — ShortName `PmcBear`

Papéis: pmcBEAR [withPursuit: false] · arquivo `GClass348.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 50 |  |
| 10 | `GClass75` | ExfiltrationLayer | `Exfiltration` | 79 | true | 52 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 54 |  |
| 9 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 56 |  |
| 1 | `GClass141` | PmcBearLayer | `PmcBear` | 60 | true | 58 |  |
| 6 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 60 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 62 |  |
| 13 | `Class105` | PursuitLayer | `Pursuit` | 25 | true | 66 | sim |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 69 |  |
| 8 | `GClass132` | PatrolActionsLayer | `Utility peace` | 5 | true | 71 |  |
| 14 | `GClass117` | LootPatrolLayer | `LootPatrol` | 3 | true | 73 |  |
| 7 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 75 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 77 |  |

## `GClass349` — PmcLayersStrategy — ShortName `PMC`

Papéis: pmcBot [withPursuit: false], arenaFighterEvent [withPursuit: false] · arquivo `GClass349.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 47 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 49 |  |
| 9 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 51 |  |
| 1 | `GClass142` | PmcLayer | `Pmc` | 60 | true | 53 |  |
| 6 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 55 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 57 |  |
| 13 | `Class105` | PursuitLayer | `Pursuit` | 25 | true | 61 | sim |
| 14 | `GClass166` | WarnPlayerLayer | `Warn` | 15 | true | 64 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 66 |  |
| 8 | `GClass132` | PatrolActionsLayer | `Utility peace` | 3 | true | 68 |  |
| 7 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 70 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 72 |  |

## `GClass350` — PmcUsecLayersStrategy — ShortName `PmcUsec`

Papéis: pmcUSEC [withPursuit: false] · arquivo `GClass350.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 50 |  |
| 10 | `GClass75` | ExfiltrationLayer | `Exfiltration` | 79 | true | 52 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 54 |  |
| 9 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 56 |  |
| 1 | `GClass145` | PmcUsecLayer | `PmcUsec` | 60 | true | 58 |  |
| 6 | `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 50 | true | 60 |  |
| 4 | `GClass139` | PeacefulRequestLayer | *não literal* | 30 | true | 62 |  |
| 13 | `Class105` | PursuitLayer | `Pursuit` | 25 | true | 66 | sim |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 9 | true | 69 |  |
| 8 | `GClass132` | PatrolActionsLayer | `Utility peace` | 5 | true | 71 |  |
| 14 | `GClass117` | LootPatrolLayer | `LootPatrol` | 3 | true | 73 |  |
| 7 | `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 2 | true | 75 |  |
| 2 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 77 |  |

## `GClass351` — RavangeZryachiyEventLayersStrategy — ShortName `RavangeZryachiy`

Papéis: ravangeZryachiyEvent · arquivo `GClass351.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 28 |  |
| 1 | `GClass94` | RavangeZryachiyEnemy | `RavangeZryachiy` | 15 | true | 30 |  |
| 2 | `GClass93` | PeaceZryachiyPatrol | `Peace Zrch Prtl` | 1 | true | 32 |  |

## `GClass352` — SectactPriestEventStrategy — ShortName `Prst event`

Papéis: sectactPriestEvent · arquivo `GClass352.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 32 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 75 | true | 34 |  |
| 3 | `GClass96` | SectantPriestSummoning | `PrstSummon` | 15 | true | 36 |  |
| 1 | `GClass62` | BossKillaLayer | `Kill logic` | 10 | true | 38 |  |
| 2 | `GClass97` | SummoningPriestPatrol | `PriestPatrol` | 0 | true | 40 |  |

## `GClass353` — SectantOniLayersStrategy — ShortName `Oni`

Papéis: sectantOni · arquivo `GClass353.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 28 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 30 |  |
| 1 | `GClass88` | GroupAttackLayer | `GroupForce` | 60 | true | 32 |  |
| 3 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 34 |  |
| 2 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 0 | true | 36 |  |

## `GClass361` — SectantPredvestnikLayersStrategy — ShortName `SctPredvst`

Papéis: sectantPredvestnik · arquivo `GClass361.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 130 | true | 54 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 128 | true | 56 |  |
| 1 | `GClass147` | BossSanitarFightLayer | `BossSanitarFight` | 100 | true | 58 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 47 | true | 60 |  |
| 2 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 11 | true | 62 |  |

## `GClass362` — SectantPriestLayersStrategy — ShortName `SectantPriest`

Papéis: sectantPriest · arquivo `GClass362.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 1 | `GClass151` | HideAndSuicideLayer | `GrenSuicide` | 150 | false | 75 |  |
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 130 | true | 77 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 128 | true | 79 |  |
| 4 | `GClass152` | RunAndHideFightLayer | *não literal* | 120 | true | 81 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 100 | true | 83 |  |
| 3 | `GClass101` | HoldOrCoverFightLayer | `HoldOrCoverF` | 47 | true | 85 |  |
| 7 | `Class103` | LeaveMapLayer | `Leave Map` | 12 | true | 87 |  |
| 2 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 11 | true | 89 |  |

## `GClass363` — SectantPrizrakLayersStrategy — ShortName `PrizrakSt`

Papéis: sectantPrizrak · arquivo `GClass363.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 35 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 37 |  |
| 1 | `GClass77` | BirdEyeFightLayer | *não literal* | 60 | true | 39 |  |
| 3 | `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 47 | true | 41 |  |
| 2 | `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 11 | true | 43 |  |

## `GClass360` — SectantWarriorLayersStrategy — ShortName `SectantWarrior`

Papéis: sectantWarrior · arquivo `GClass360.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 200 | true | 103 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 198 | true | 105 |  |
| 11 | `GClass166` | WarnPlayerLayer | `Warn` | 120 | true | 107 |  |
| 10 | `GClass62` | BossKillaLayer | `Kill logic` | 100 | false | 109 |  |
| 6 | `GClass154` | SectantRunAndStrikeLayer | `Run&Strike` | 90 | false | 111 |  |
| 8 | `GClass155` | SectantSupSootLayer | *não literal* | 80 | false | 113 |  |
| 1 | `GClass153` | SectantMeleeLayer | *não literal* | 70 | true | 115 |  |
| 3 | `GClass101` | HoldOrCoverFightLayer | `HoldOrCoverF` | 47 | true | 117 |  |
| 9 | `GClass132` | PatrolActionsLayer | `Utility peace` | 13 | true | 119 |  |
| 7 | `Class103` | LeaveMapLayer | `Leave Map` | 12 | true | 121 |  |
| 2 | `GClass138` | PatrolStayAtPositionLayerWithIndoor | *não literal* | 11 | true | 123 |  |

## `GClass354` — ShooterBTRLayersStrategy — ShortName `BTR`

Papéis: shooterBTR · arquivo `GClass354.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 1 | `GClass69` | BaseBTRLayer | `BaseBTR` | 10 | true | 26 |  |

## `GClass364` — TagillaHelperAgroStrategy — ShortName `HelperAgro`

Papéis: tagillaHelperAgro · arquivo `GClass364.cs`

| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |
|---|---|---|---|---|---|---|---|
| 5 | `GClass48` | AvoidDangerLayer | `AvoidDanger` | 80 | true | 35 |  |
| 12 | `GClass118` | MalfunctionLayer | `Malfunction` | 78 | true | 37 |  |
| 7 | `GClass84` | FightRequestLayer | *não literal* | 70 | true | 39 |  |
| 2 | `GClass41` | PushAndSuppressLayer | `PushAndSup` | 50 | true | 41 |  |
| 6 | `GClass139` | PeacefulRequestLayer | *não literal* | 40 | true | 43 |  |
| 4 | `GClass46` | AssaultTargetLayer | `Simple Target` | 9 | true | 45 |  |
| 3 | `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 0 | true | 47 |  |

## Índice de camadas

| Camada | Alias | `Name()` | Nº de cérebros | Prioridades usadas | Linhas do arquivo |
|---|---|---|---|---|---|
| `GClass48` | AvoidDangerLayer | `AvoidDanger` | 46 | 80, 90, 100, 130, 180, 200 | 622 |
| `GClass118` | MalfunctionLayer | `Malfunction` | 39 | 60, 73, 78, 88, 120, 128, 198 | 154 |
| `GClass133` | PatrolAssaultLayer | `PatrolAssault` | 27 | 0, 1, 2 | 331 |
| `GClass139` | PeacefulRequestLayer | *não literal* | 26 | 20, 30, 40 | 241 |
| `GClass166` | WarnPlayerLayer | `Warn` | 25 | 15, 50, 65, 73, 75, 100, 120 | 36 |
| `GClass84` | FightRequestLayer | *não literal* | 21 | 65, 70, 74 | 267 |
| `GClass39` | AssaultHaveEnemyLayer | `AssaultHaveEnemy` | 19 | 50, 55 | 344 |
| `GClass46` | AssaultTargetLayer | `Simple Target` | 13 | 9, 20 | 207 |
| `Class99` | AdvAssaultTargetLayer | `AdvAssaultTarget` | 11 | 9, 47 | 120 |
| `GClass132` | PatrolActionsLayer | `Utility peace` | 11 | 2, 3, 5, 6, 13 | 76 |
| `GClass86` | FollowerPatrolLayer | `PatrolFollower` | 11 | 2 | 138 |
| `GClass135` | PatrolStayAtPositionLayer | `StayAtPos` | 9 | 0, 5, 11 | 332 |
| `Class105` | PursuitLayer | `Pursuit` | 6 | 25, 45 | 94 |
| `Class103` | LeaveMapLayer | `Leave Map` | 5 | 4, 10, 12 | 105 |
| `GClass142` | PmcLayer | `Pmc` | 4 | 60 | 535 |
| `GClass174` | StandByLogicLayer | `StandBy` | 4 | 3, 8 | 35 |
| `GClass101` | HoldOrCoverFightLayer | `HoldOrCoverF` | 3 | 47 | 26 |
| `GClass114` | KolontayEnemyNoAtMyHouse | `Kln_NIMH` | 3 | 77 | 152 |
| `GClass116` | KolontayTargetLayer | `KlnTrg` | 3 | 9, 45 | 92 |
| `GClass117` | LootPatrolLayer | `LootPatrol` | 3 | 3, 4 | 613 |
| `GClass42` | AssaultBuildingLayer | `Assault Building` | 3 | 72 | 82 |
| `GClass43` | ControlBuildingLayer | `Enemy Building` | 3 | 70 | 311 |
| `GClass62` | BossKillaLayer | `Kill logic` | 3 | 10, 60, 100 | 705 |
| `GClass79` | BirdEyePatrolLayer | `PtrlBirdEye` | 3 | 0 | 359 |
| `GClass87` | ForcedForHelpAssaultLayer | `Help` | 3 | 65, 70, 75 | 512 |
| `GClass88` | GroupAttackLayer | `GroupForce` | 3 | 50, 60, 95 | 29 |
| `GClass106` | KojaniyTargetLogicLayer | `Kojaniy Target` | 2 | 40 | 57 |
| `GClass144` | FollowerGluharFightProtectLayer | `SecurityGluhar` | 2 | 60 | 158 |
| `GClass147` | BossSanitarFightLayer | `BossSanitarFight` | 2 | 62, 100 | 85 |
| `GClass149` | SanitarTargetLayer | `SanitarGoal` | 2 | 22 | 94 |
| `GClass160` | BossTagillaAmbushLayer | `TagillaAmbush` | 2 | 60 | 186 |
| `GClass162` | BossTagillaMainLayer | `TagillaMain` | 2 | 50 | 958 |
| `GClass169` | ZryachiyCloseFightLayer | `CloseZrFight` | 2 | 50 | 80 |
| `GClass172` | ZryachiyPatrolLayer | `LayingPatrol` | 2 | 0 | 217 |
| `GClass173` | ZryachiyCheckCloseEnemiesLayer | `CheckZryachiy` | 2 | 30 | 113 |
| `GClass41` | PushAndSuppressLayer | `PushAndSup` | 2 | 50, 58 | 200 |
| `GClass45` | AssaultEnemyFarLayer | `AssaultEnemyFar` | 2 | 59, 61 | 116 |
| `GClass49` | BoarAvoidDangerLayer | `BoarGrenadeDanger` | 2 | 100, 120 | 77 |
| `GClass75` | ExfiltrationLayer | `Exfiltration` | 2 | 79 | 91 |
| `GClass77` | BirdEyeFightLayer | *não literal* | 2 | 50, 60 | 332 |
| `GClass83` | ExUsecPeacefulRequestLayer | `ExURequest` | 2 | 80 | 100 |
| `GClass89` | GifterLayer | `Gifter` | 2 | 70 | 65 |
| `GClass93` | PeaceZryachiyPatrol | `Peace Zrch Prtl` | 2 | 0, 1 | 135 |
| `Class100` | ObdolbosEventFightLayer | `ObdolbosFight` | 1 | 72 | 138 |
| `Class101` | InfectedTargetLayer | `InfectedTarget` | 1 | 30 | 184 |
| `Class102` | InfectedWaitLayer | `InfectedWait` | 1 | 90 | 102 |
| `GClass100` | HoldOrCoverTargetLayer | `HoldOrCoverT` | 1 | 40 | 67 |
| `GClass104` | BossKojaniyLayer | `KojaniyB_Enemy` | 1 | 60 | 88 |
| `GClass105` | FollowerKojaniyLayer | `FolKojEnemy` | 1 | 60 | 102 |
| `GClass110` | BossKolontayFightLayer | `KolontayFight` | 1 | 65 | 411 |
| `GClass111` | BossKolontaySoloFight | `KlnSolo` | 1 | 75 | 177 |
| `GClass112` | FollowerKolontayFightProtectLayer | `SecurityKln` | 1 | 60 | 394 |
| `GClass113` | KolontayAssaultProtectLayer | `KolontayAP` | 1 | 59 | 29 |
| `GClass115` | KolontayForceAttackLayer | `KlnForceAtk` | 1 | 60 | 227 |
| `GClass119` | MarksmanTargetLayer | `MarksmanTarget` | 1 | 20 | 48 |
| `GClass121` | PartisanBadSavageLayer | `PrtBadTrg` | 1 | 85 | 138 |
| `GClass123` | PartisanPlantingTargetLayer | `PartisanMine` | 1 | 60 | 261 |
| `GClass124` | PartisanPlantingTargetManyLayer | `PartMineAll` | 1 | 50 | 215 |
| `GClass126` | PartisanFightLayer | `PrtFight` | 1 | 90 | 134 |
| `GClass127` | PartisanFightManyLayer | `PrtFMN` | 1 | 110 | 378 |
| `GClass128` | PartisanZeroSavageLayer | `PrtZrSvg` | 1 | 95 | 201 |
| `GClass129` | PartisanPersuitLayer | `PrtPst` | 1 | 100 | 235 |
| `GClass130` | PartisanStalkeringLayer | `PrtStalk` | 1 | 70 | 339 |
| `GClass131` | PartisanStalkeringManyLayer | `PrtMany` | 1 | 80 | 202 |
| `GClass138` | PatrolStayAtPositionLayerWithIndoor | *não literal* | 1 | 11 | 104 |
| `GClass140` | InfectedPeacefulRequestLayer | *não literal* | 1 | 65 | 26 |
| `GClass141` | PmcBearLayer | `PmcBear` | 1 | 60 | 496 |
| `GClass143` | FollowerBullyProtectLayer | `Follower bully` | 1 | 60 | 32 |
| `GClass145` | PmcUsecLayer | `PmcUsec` | 1 | 60 | 496 |
| `GClass148` | FollowerSanitarFightLayer | `FlSanFight` | 1 | 62 | 84 |
| `GClass151` | HideAndSuicideLayer | `GrenSuicide` | 1 | 150 | 157 |
| `GClass152` | RunAndHideFightLayer | *não literal* | 1 | 120 | 274 |
| `GClass153` | SectantMeleeLayer | *não literal* | 1 | 70 | 557 |
| `GClass154` | SectantRunAndStrikeLayer | `Run&Strike` | 1 | 90 | 136 |
| `GClass155` | SectantSupSootLayer | *não literal* | 1 | 80 | 278 |
| `GClass156` | BossKillaAgroFightLayerClose | `KillaAgro` | 1 | 50 | 460 |
| `GClass159` | BossTagillaAgroFightLayerClose | `TagillaAgro` | 1 | 50 | 544 |
| `GClass161` | BossTagillaHelpsKillaLayer | `TagillaFollower` | 1 | 65 | 920 |
| `GClass163` | TagillaSearchLayer | `ATag search` | 1 | 9 | 131 |
| `GClass164` | TestLayer | `TestLayer` | 1 | 100 | 61 |
| `GClass165` | TestSecondLayer | `TestLayer` | 1 | 80 | 61 |
| `GClass170` | ZryachiyFightLayer | `ZryachiyFight` | 1 | 40 | 279 |
| `GClass171` | ZryachiyFollowerFightLayer | `FlZryachFight` | 1 | 40 | 105 |
| `GClass40` | MarksmanEnemyLayer | `MarksmanEnemy` | 1 | 30 | 126 |
| `GClass47` | BossKillaAgroSearchLayer | `Simple Target` | 1 | 9 | 20 |
| `GClass52` | BoarClosePatrolLayer | `BoarClPatrol` | 1 | 20 | 146 |
| `GClass53` | BoarPatrolLayer | `BoarPatrol` | 1 | 20 | 155 |
| `GClass54` | BossBoarPatrolLayer | `BsBoarPatrol` | 1 | 0 | 16 |
| `GClass56` | BoarFightAbstractLayer | `BossBoarFight` | 1 | 50 | 174 |
| `GClass57` | BoarSniperEnemyLayer | `BoarSnEn` | 1 | 30 | 149 |
| `GClass58` | FollowerBoarFigthLayer | `FBoarFght` | 1 | 50 | 213 |
| `GClass59` | BoarSniperTargetLayer | `Boar sn tg` | 1 | 20 | 52 |
| `GClass60` | BossBullyLayer | `Bully Layer` | 1 | 60 | 72 |
| `GClass63` | BigPipeFightLayer | `Kill logic` | 1 | 60 | 303 |
| `GClass64` | GluharAsKillaLayer | `GluharKilla` | 1 | 55 | 35 |
| `GClass66` | BossGluharFightLayer | `BossGlFight` | 1 | 65 | 142 |
| `GClass67` | FollowerGluharAssaultFightLayer | `GluhAssKilla` | 1 | 65 | 267 |
| `GClass68` | FollowerGluharScoutFightLayer | `FlGlScout` | 1 | 65 | 40 |
| `GClass69` | BaseBTRLayer | `BaseBTR` | 1 | 10 | 51 |
| `GClass74` | ObdolbosEventPatrolLayer | `Obd Ptrl` | 1 | 10 | 135 |
| `GClass78` | BirdEyeHoldLayer | `BirdHold` | 1 | 55 | 237 |
| `GClass80` | BossKnightFightLayer | `KnightFight` | 1 | 62 | 1562 |
| `GClass81` | StationaryWithSuppressLayer | *não literal* | 1 | 75 | 172 |
| `GClass82` | FollowerBoarStationaryLayer | `BoarStationary` | 1 | 70 | 165 |
| `GClass85` | InfectedFightRequestLayer | *não literal* | 1 | 70 | 26 |
| `GClass90` | GluharTargetLayer | `GlGoal` | 1 | 14 | 138 |
| `GClass91` | HoldNearBossLayer | `HoldNearBoss` | 1 | 46 | 93 |
| `GClass92` | KolontayHoldNearBossLayer | `HoldNearBoss` | 1 | 46 | 26 |
| `GClass94` | RavangeZryachiyEnemy | `RavangeZryachiy` | 1 | 15 | 268 |
| `GClass96` | SectantPriestSummoning | `PrstSummon` | 1 | 15 | 76 |
| `GClass97` | SummoningPriestPatrol | `PriestPatrol` | 1 | 0 | 100 |
| `GClass98` | InfectedAttackLayer | *não literal* | 1 | 61 | 293 |
| `GClass99` | InfectedPatrolLayer | `InfectedPatrol` | 1 | 11 | 91 |
