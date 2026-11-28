---
title: EFT núcleo — N15 — Camadas de bosses: Zryachiy e Kolontay
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: catálogo enxuto (revisor Claude, aguardando validação)
executor: Claude (leitura e descrição por tipo; esqueleto por script)
---

# EFT núcleo — N15 — Camadas de bosses: Zryachiy e Kolontay

> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.


## 1. Resumo

Dezesseis tipos de camadas de **Kolontay** (chefe e seguranças), **Zryachiy** (chefe, seguidor, paz e Ravange), o evento **Gifter** e quatro fechamentos do compilador. O Kolontay trata a invasão da área do chefe como caso à parte (`Kln_NIMH`: inimigo dentro da `AreaId` do chefe). O Zryachiy é o único boss que **deita e rasteja** (`lay`, `crawl`) e **se teletransporta entre coberturas** (`teleportToCover`). **O que importa para o Cortex:** (a) tudo fica no vanilla; (b) `teleportToCover` e `crawl` são decisões do jogo que o Cortex poderia reaproveitar em eventos; (c) a regra do Kolontay de reagir diferente ao inimigo dentro da área do chefe é um bom exemplo de **tática por zona**. **Achados:** 1. ✅ `GClass173` (Zryachiy verifica vizinhos) varre `BotsGroup.Neutrals` a cada 3 s (`GClass173.cs:40-`): custo pequeno (poucos neutros). 2. ✅ Nenhum patch de mod nestas classes.

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `GClass110` | `UpdateLastFarShotTime` ← `GClass343::method_9` | outro | A cada frame. Prioridade 65, cérebro `BossKolontay`. |
| `GClass111` | `UpdateLastFarShotTime` ← `GClass343::method_9` | outro | A cada frame. Prioridade 75, cérebro `BossKolontay`. |
| `GClass112` | `ShallUseNow` ← `GClass113::ShallUseNow` | camada | A cada frame (chama `FindBoss`). Prioridade 60, cérebro `KolonSec`. |
| `GClass113` | `SetProtect` ← `GClass344::SetProtect` | outro | A cada frame. Prioridade 59, cérebro `FlKlnAslt`. |
| `GClass114` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 77, cérebros `BossKolontay`, `FlKlnAslt`, `KolonSec`. |
| `GClass115` | `SetProtect` ← `GClass344::SetProtect` | outro | A cada frame. Prioridade 60, cérebro `FlKlnAslt`. |
| `GClass116` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridades 45 e 9, três cérebros do Kolontay. |
| `GClass169` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 50, cérebros `BossZryachiy` e `Fl_Zraychiy`. |
| `GClass170` | só ciclo de vida ou nenhuma | — | A cada frame (`HaveEnemy`). Prioridade 40, cérebro `BossZryachiy`. |
| `GClass171` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 40, cérebro `Fl_Zraychiy`. |
| `GClass172` | só ciclo de vida ou nenhuma | — | Sempre ativa (`ShallUseNow` = `true`). Prioridade 0, cérebros `BossZryachiy` e `Fl_Zraychiy`. |
| `GClass173` | só ciclo de vida ou nenhuma | — | `ShallUseNow` a cada frame; varre `Neutrals` a cada 3 s. Prioridade 30. |
| `GClass89` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 70, cérebros `Gifter` e `PeaceZryachiy`. |
| `GClass92` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 46, cérebro `KolonSec`. |
| `GClass93` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridades 0 e 1, cérebros `PeaceZryachiy` e `RavangeZryachiy`. |
| `GClass94` | só ciclo de vida ou nenhuma | — | A cada frame (`HaveEnemy`). Prioridade 15, cérebro `RavangeZryachiy`. |

## 3. Catálogo

## `GClass110` — Kolontay luta

`GClass110.cs`, 410 linhas, herda de `GClass109`. Declaração: `public class GClass110 : GClass109` (`GClass110.cs:8`), corpo até `:410`.

`BossKolontayFightLayer` (`Name()` `KolontayFight`, 410 linhas, herda de `GClass109`). Luta do chefe Kolontay (`ShallUseNow` = `HaveEnemy`): vai ao inimigo ou atira da cobertura.

- **Criação:** construtor chamado por (il-index): `GClass343::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `else if (Float_11 < Time.time)` (`GClass110.cs:62`), `if (Time.time < Float_16 + 1f)` (`GClass110.cs:77`), `if (!(Float_13 > Time.time) && BotOwner_0.Memory.IsInCover && !(Time.time - BotOwner_0.Memory.ComeToCoverTime < 2f))` (`GClass110.cs:182`), `if (method_23(fromDesicion: false, out var info) && Float_8 < Time.time)` (`GClass110.cs:203`), `if (method_23(fromDesicion: false, out var info) && Float_8 < Time.time)` (`GClass110.cs:217`), `num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass110.cs:244`), `if (flag && num2 < 1f && CustomNavigationPoint_0 != BotOwner_0.Memory.CurCustomCoverPoint && Time.time - goalEnemy.GroupInfo.Enemy …` (`GClass110.cs:262`), `if (goalEnemy.Distance > 5f && Time.time - BotOwner_0.Memory.LastTimeHit < 1f)` (`GClass110.cs:285`), `bool num = Vector3.Dot(goalEnemy.Person.LookDirection, goalEnemy.Direction) > 0f && Time.time - goalEnemy.GroupInfo.EnemyLastSeenT …` (`GClass110.cs:295`), `Float_11 = Time.time + 60f;` (`GClass110.cs:340`), `if (Float_12 > Time.time)` (`GClass110.cs:345`), `Float_12 = Time.time + 1f;` (`GClass110.cs:350`) e mais 1
  - Inscrições em evento: `BotOwner_0.Memory.OnGoalEnemyChanged += method_19;` (`GClass110.cs:52`), `BotOwner_0.Memory.OnGoalEnemyChanged -= method_19;` (`GClass110.cs:71`)
- **Estado:**
  - `CustomNavigationPoint_0` (`GClass110.cs:11`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_10` (`GClass110.cs:14`): `public float Float_10;`
  - `Float_11` (`GClass110.cs:17`): `public float Float_11;`
  - `Gclass453_0` (`GClass110.cs:20`): `public GClass453<GClass441> Gclass453_0;`
  - `Float_12` (`GClass110.cs:23`): `public float Float_12;`
  - `Bool_5` (`GClass110.cs:26`): `public bool Bool_5;`
  - `Float_13` (`GClass110.cs:29`): `public float Float_13;`
  - `String_0` (`GClass110.cs:32`): `public string String_0;`
  - `Float_14` (`GClass110.cs:35`): `public const float Float_14 = 5f;`
  - `Float_15` (`GClass110.cs:38`): `public const float Float_15 = 1f;`
  - `Float_16` (`GClass110.cs:41`): `public float Float_16;`
  - `Float_17` (`GClass110.cs:44`): `public const float Float_17 = 1f;`
- **Métodos:**
  - `GClass110` (`GClass110.cs:46`): `public GClass110(BotOwner bot, int priority)`
  - `method_19` (`GClass110.cs:55`): `public void method_19(BotOwner obj)` — chamadores (il-index): `GClass110::.ctor` (ponteiro), `GClass110::Dispose` (ponteiro)
  - `Dispose` (`GClass110.cs:69`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass110.cs:101`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `UpdateLastFarShotTime` (`GClass110.cs:133`): `public void UpdateLastFarShotTime()` — chamadores (il-index): `GClass343::method_9`
  - `ShallUseNow` (`GClass110.cs:142`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass110.cs:147`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass110.cs:152`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `method_20` (`GClass110.cs:162`): `public AICoreActionEndStruct method_20()` — chamadores (il-index): `GClass110::EndRunToCover`
  - `method_21` (`GClass110.cs:180`): `public void method_21()` — chamadores (il-index): `GClass110::EndHoldPosition`
  - `EndShootFromPlace` (`GClass110.cs:195`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass110.cs:214`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `method_22` (`GClass110.cs:224`): `public CoverSearchData method_22()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass110.cs:233`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_23` (`GClass110.cs:272`): `public bool method_23(bool fromDesicion, out string info)` — chamadores (il-index): `GClass110::EndHoldPosition`, `GClass110::EndShootFromCover`, `GClass110::EndShootFromPlace`
  - `ManualUpdate` (`GClass110.cs:321`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `method_24` (`GClass110.cs:326`): `public void method_24()` — chamadores (il-index): `GClass110::GetDecision`, `GClass110::method_23`
  - `EndOneMeleeAttack` (`GClass110.cs:331`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `method_25` (`GClass110.cs:336`): `public void method_25()` — chamadores (il-index): `GClass110::method_23`
  - `WantMeleeAssault` (`GClass110.cs:343`): `public bool WantMeleeAssault(out string info)` — chamadores (il-index): `GClass110::method_23`
  - `method_26` (`GClass110.cs:398`): `public bool method_26(GroupPoint point)` — chamadores (il-index): `GClass110::method_21` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass111` — Kolontay sozinho

`GClass111.cs`, 176 linhas, herda de `GClass109`. Declaração: `public class GClass111 : GClass109` (`GClass111.cs:6`), corpo até `:176`.

`BossKolontaySoloFight` (`Name()` `KlnSolo`, 176 linhas, herda de `GClass109`). Só ativa com inimigo **e sem seguidores** (`Boss.Followers.Count == 0`, `GClass111.cs:112-118`): vai ao inimigo, corre até ele ou atira.

- **Criação:** construtor chamado por (il-index): `GClass343::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time < Float_11 + 1f)` (`GClass111.cs:37`), `if (goalEnemy.Distance > 5f && Time.time - BotOwner_0.Memory.LastTimeHit < 1f)` (`GClass111.cs:83`), `if (Bool_5 && Float_10 < Time.time && !method_20())` (`GClass111.cs:96`), `Float_10 = Time.time + 20f;` (`GClass111.cs:130`), `Float_10 = Time.time + 20f;` (`GClass111.cs:138`), `Float_10 = Time.time + 20f;` (`GClass111.cs:146`)
  - Inscrições em evento: `BotOwner_0.Memory.OnGoalEnemyChanged += method_19;` (`GClass111.cs:23`), `BotOwner_0.Memory.OnGoalEnemyChanged -= method_19;` (`GClass111.cs:173`)
- **Estado:**
  - `Float_10` (`GClass111.cs:9`): `public float Float_10;`
  - `Bool_5` (`GClass111.cs:12`): `public bool Bool_5;`
  - `Float_11` (`GClass111.cs:15`): `public float Float_11;`
  - `Float_12` (`GClass111.cs:18`): `public const float Float_12 = 1f;`
- **Métodos:**
  - `GClass111` (`GClass111.cs:20`): `public GClass111(BotOwner bot, int priority)`
  - `method_19` (`GClass111.cs:26`): `public void method_19(BotOwner obj)` — chamadores (il-index): `GClass111::.ctor` (ponteiro), `GClass111::Dispose` (ponteiro)
  - `method_20` (`GClass111.cs:72`): `public bool method_20()` — chamadores (il-index): `GClass111::GetDecision`, `GClass111::ManualUpdate`
  - `ManualUpdate` (`GClass111.cs:94`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `UpdateLastFarShotTime` (`GClass111.cs:103`): `public void UpdateLastFarShotTime()` — chamadores (il-index): `GClass343::method_9`
  - `ShallUseNow` (`GClass111.cs:112`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass111.cs:121`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass111.cs:126`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass111.cs:157`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass111.cs:171`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass112` — Segurança do Kolontay

`GClass112.cs`, 393 linhas, herda de `GClass108`. Declaração: `public class GClass112 : GClass108` (`GClass112.cs:8`), corpo até `:393`.

`FollowerKolontayFightProtectLayer` (`Name()` `SecurityKln`, 393 linhas, herda de `GClass108`). Segurança do Kolontay: procura o chefe a cada frame (`Gclass453_0.FindBoss()`, `GClass112.cs:229`) e, com inimigo e lógica de chefe, ataca em movimento, suprime e corre ao inimigo.

- **Criação:** construtor chamado por (il-index): `GClass113::.ctor`, `GClass345::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_7 > Time.time)` (`GClass112.cs:169`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass112.cs:173`), `if (!(Float_8 < Time.time) || !BotOwner_0.BotFollower.HaveBoss)` (`GClass112.cs:241`)
- **Estado:**
  - `Gclass453_0` (`GClass112.cs:11`): `public GClass453<GClass441> Gclass453_0;`
  - `Float_6` (`GClass112.cs:14`): `public float Float_6;`
  - `Float_7` (`GClass112.cs:17`): `public float Float_7;`
  - `Float_8` (`GClass112.cs:20`): `public float Float_8;`
  - `Gclass1881_0` (`GClass112.cs:23`): `public GClass1881<BotLogicDecision> Gclass1881_0 = new GClass1881<BotLogicDecision>(new KeyValuePair<BotLogicDecision, float>(BotL …`
  - `Gclass1881_1` (`GClass112.cs:26`): `public GClass1881<BotLogicDecision> Gclass1881_1 = new GClass1881<BotLogicDecision>(new KeyValuePair<BotLogicDecision, float>(BotL …`
  - `Gclass1881_2` (`GClass112.cs:29`): `public GClass1881<BotLogicDecision> Gclass1881_2 = new GClass1881<BotLogicDecision>(new KeyValuePair<BotLogicDecision, float>(BotL …`
  - `Bool_4` (`GClass112.cs:33`): `public bool Bool_4;`
  - `CustomNavigationPoint_0` (`GClass112.cs:37`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `CustomNavigationPoint_1` (`GClass112.cs:41`): `public CustomNavigationPoint CustomNavigationPoint_1;`
- **Métodos:**
  - `GClass112` (`GClass112.cs:85`): `public GClass112(BotOwner bot, int priority)`
  - `Name` (`GClass112.cs:91`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass112.cs:143`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass112.cs:153`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass112.cs:167`): `public void method_16()` — chamadores (il-index): `GClass112::GetDecision`
  - `method_17` (`GClass112.cs:187`): `public CoverSearchData method_17()` — chamadores (il-index): `GClass112::method_16`
  - `FindPoint` (`GClass112.cs:199`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass112.cs:229`): `public override bool ShallUseNow()` — chamadores (il-index): `GClass113::ShallUseNow`
  - `method_18` (`GClass112.cs:239`): `public void method_18()` — chamadores (il-index): `GClass112::EndHoldPosition`, `GClass112::GetDecision`
  - `EndShootFromPlace` (`GClass112.cs:267`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass112.cs:285`): `public CoverSearchData method_19()` — chamadores (il-index): `GClass112::method_18`
  - `EndRunToCover` (`GClass112.cs:294`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass112.cs:308`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `EndSuppressFire` (`GClass112.cs:314`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass112.cs:323`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass112.cs:360`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `method_20` (`GClass112.cs:365`): `public Vector3 method_20()` — chamadores (il-index): `GClass112::FindPoint`, `GClass112::method_19`
  - `Dispose` (`GClass112.cs:374`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `method_21` (`GClass112.cs:381`): `public bool method_21(GroupPoint point)` — chamadores (il-index): `GClass112::FindPoint` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass113` — Kolontay assalto protege

`GClass113.cs`, 28 linhas, herda de `GClass112`. Declaração: `public class GClass113(BotOwner bot, int priority) : GClass112(bot, priority)` (`GClass113.cs:5`), corpo até `:28`.

`KolontayAssaultProtectLayer` (`Name()` `KolontayAP`, 28 linhas). Camada fina do seguidor assaltante; sem decisão própria.

- **Criação:** construtor chamado por (il-index): `GClass344::.ctor`
- **Estado:**
  - `Bool_5` (`GClass113.cs:8`): `public bool Bool_5 = true;`
- **Métodos:**
  - `ShallUseNow` (`GClass113.cs:10`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass113.cs:19`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `SetProtect` (`GClass113.cs:24`): `public void SetProtect(bool protectBoss)` — chamadores (il-index): `GClass344::SetProtect`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass114` — Kolontay: inimigo em casa

`GClass114.cs`, 151 linhas, herda de `GClass108`. Declaração: `public class GClass114 : GClass108` (`GClass114.cs:6`), corpo até `:151`.

`KolontayEnemyNoAtMyHouse` (`Name()` `Kln_NIMH`, 151 linhas, herda de `GClass108`). Ativa quando o inimigo está **na área do chefe**: exige lógica de chefe, `BossLogic.AreaId` e `PlaceInfo.AreaId` do inimigo igual a ela (`GClass114.cs:92-`). Prioridade alta (77), acima da luta comum.

- **Criação:** construtor chamado por (il-index): `GClass343::.ctor`, `GClass344::.ctor`, `GClass345::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - BotOwner_0.Brain.Agent.LastPeriod > 1f && (!BotOwner_0.Mover.HasPathAndNoComplete || BotOwner_0.Mover.DistDestinat …` (`GClass114.cs:48`), `Float_5 = Time.time + 5f;` (`GClass114.cs:50`), `if (Time.time - aIData.LastResetPlaceInfo < 6f)` (`GClass114.cs:109`), `if (Time.time - aIData.LastResetPlaceInfo > 6f)` (`GClass114.cs:115`)
- **Estado:**
  - `Gclass453_0` (`GClass114.cs:9`): `public GClass453<GClass441> Gclass453_0;`
  - `Bool_4` (`GClass114.cs:12`): `public const bool Bool_4 = true;`
  - `Float_6` (`GClass114.cs:15`): `public const float Float_6 = 6f;`
- **Métodos:**
  - `GClass114` (`GClass114.cs:17`): `public GClass114(BotOwner bot, int priority)`
  - `EndRunToCover` (`GClass114.cs:42`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass114.cs:56`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass114.cs:61`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass114.cs:66`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass114.cs:71`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass114.cs:85`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass114.cs:92`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass114.cs:122`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass114.cs:147`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass115` — Kolontay força ataque

`GClass115.cs`, 226 linhas, herda de `GClass108`. Declaração: `public class GClass115 : GClass108` (`GClass115.cs:6`), corpo até `:226`.

`KolontayForceAttackLayer` (`Name()` `KlnForceAtk`, 226 linhas, herda de `GClass108`). O assaltante só ativa se viu o inimigo nos últimos 5 s e, quando há chefe, se `BossLogic.AssaultCanKill` permite (`GClass115.cs:33-`): ataca em movimento, com supressão, ou vai ao inimigo.

- **Criação:** construtor chamado por (il-index): `GClass344::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal > 5f)` (`GClass115.cs:39`), `if (Float_7 > Time.time)` (`GClass115.cs:56`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass115.cs:60`), `if (goalEnemy.Distance < 18f && Float_6 < Time.time)` (`GClass115.cs:95`), `Float_6 = Time.time + 40f;` (`GClass115.cs:97`), `if (BotOwner_0.Memory.IsInCover && Time.time - BotOwner_0.Memory.ComeToCoverTime < 1.5f)` (`GClass115.cs:170`)
- **Estado:**
  - `Bool_4` (`GClass115.cs:9`): `public bool Bool_4;`
  - `Bool_5` (`GClass115.cs:12`): `public const bool Bool_5 = true;`
  - `Gclass453_0` (`GClass115.cs:15`): `public GClass453<GClass441> Gclass453_0;`
  - `Float_6` (`GClass115.cs:18`): `public float Float_6;`
  - `CustomNavigationPoint_0` (`GClass115.cs:21`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_7` (`GClass115.cs:24`): `public float Float_7;`
- **Métodos:**
  - `GClass115` (`GClass115.cs:26`): `public GClass115(BotOwner bot, int priority, float distToAttack)`
  - `ShallUseNow` (`GClass115.cs:33`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass115.cs:54`): `public void method_16()` — chamadores (il-index): `GClass115::GetDecision`
  - `FindPoint` (`GClass115.cs:74`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndAttackMovingWithSuppress` (`GClass115.cs:113`): `public override AICoreActionEndStruct EndAttackMovingWithSuppress()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass115.cs:118`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass115.cs:132`): `public CoverSearchData method_17()` — chamadores (il-index): `GClass115::method_16`
  - `EndRunToCover` (`GClass115.cs:144`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass115.cs:153`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndSuppressFire` (`GClass115.cs:158`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass115.cs:163`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass115.cs:177`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass115.cs:191`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass115.cs:196`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `SetProtect` (`GClass115.cs:211`): `public void SetProtect(bool protectBoss)` — chamadores (il-index): `GClass344::SetProtect`
  - `Dispose` (`GClass115.cs:216`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass115.cs:222`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass116` — Kolontay alvo

`GClass116.cs`, 91 linhas, herda de `GClass108`. Declaração: `public class GClass116 : GClass108` (`GClass116.cs:7`), corpo até `:91`.

`KolontayTargetLayer` (`Name()` `KlnTrg`, 91 linhas, herda de `GClass108`). Camada de alvo/posição sem inimigo, sem decisão própria no arquivo.

- **Criação:** construtor chamado por (il-index): `GClass343::.ctor`, `GClass344::.ctor`, `GClass345::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_6 < Time.time)` (`GClass116.cs:57`), `Float_6 = Time.time + 3f;` (`GClass116.cs:59`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`GClass116.cs:60`)
- **Estado:**
  - `Float_6` (`GClass116.cs:10`): `public float Float_6;`
  - `Gclass453_0` (`GClass116.cs:13`): `public GClass453<GClass441> Gclass453_0;`
- **Métodos:**
  - `GClass116` (`GClass116.cs:15`): `public GClass116(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass116.cs:27`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass116.cs:32`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass116.cs:38`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass116.cs:55`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass116.cs:71`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass116.cs:81`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass116.cs:87`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass169` — Zryachiy luta próxima

`GClass169.cs`, 79 linhas, herda de `GClass168`. Declaração: `public class GClass169 : GClass168` (`GClass169.cs:4`), corpo até `:79`.

`ZryachiyCloseFightLayer` (`Name()` `CloseZrFight`, 79 linhas, herda de `GClass168`). Luta de perto: corre ao inimigo e atira do lugar.

- **Criação:** construtor chamado por (il-index): `GClass321::.ctor`, `GClass335::.ctor`
- **Estado:**
  - `FIGHT_DIST` (`GClass169.cs:6`): `public const float FIGHT_DIST = 15f;`
- **Métodos:**
  - `GClass169` (`GClass169.cs:8`): `public GClass169(BotOwner bot, int priority)`
  - `Dispose` (`GClass169.cs:13`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass169.cs:33`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass169.cs:38`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass169.cs:55`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndCrawlNode` (`GClass169.cs:60`): `public override AICoreActionEndStruct EndCrawlNode()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass169.cs:65`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass169.cs:70`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndLayNode` (`GClass169.cs:75`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass170` — Zryachiy luta (rastejando)

`GClass170.cs`, 278 linhas, herda de `GClass168`. Declaração: `public class GClass170 : GClass168` (`GClass170.cs:8`), corpo até `:278`.

`ZryachiyFightLayer` (`Name()` `ZryachiyFight`, 278 linhas, herda de `GClass168`). Luta do chefe: **deita** (`lay`), **rasteja** (`crawl`), cura, corre ao abrigo e **se teletransporta para outra cobertura** (`teleportToCover`). Escolhe o ponto entre os do mesmo `PlaceId` e acima de uma distância mínima (`Class229`).

- **Criação:** construtor chamado por (il-index): `GClass321::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - BotOwner_0.ActivateTime < 15f)` (`GClass170.cs:107`), `if (!goalEnemy.IsVisible && Bool_6 && Time.time - goalEnemy.LastChangeVisionTime > 10f)` (`GClass170.cs:169`), `if (method_24() && Time.time - Single_1 > 10f)` (`GClass170.cs:175`), `float num = Time.time - Float_3;` (`GClass170.cs:185`), `float num2 = Time.time - Single_1;` (`GClass170.cs:186`), `if (Float_5 < Time.time)` (`GClass170.cs:189`), `Float_5 = Time.time + Float_6;` (`GClass170.cs:191`), `return Time.time - Float_4 < 10f;` (`GClass170.cs:259`)
  - Inscrições em evento: `BotOwner_0.BotPersonalStats.OnKillTarget += method_23;` (`GClass170.cs:72`), `BotOwner_0.BotPersonalStats.OnHitTarget += method_22;` (`GClass170.cs:73`), `place.OnPlayerEnter += method_19;` (`GClass170.cs:78`), `place.OnPlayerExit += method_20;` (`GClass170.cs:79`), `BotOwner_0.BotPersonalStats.OnHitTarget -= method_22;` (`GClass170.cs:264`), `BotOwner_0.BotPersonalStats.OnKillTarget -= method_23;` (`GClass170.cs:265`)
  - Laços: `foreach (AIPlaceInfo place in BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)` (`GClass170.cs:74`)
  - Alocações: `public List<CustomNavigationPoint> List_0 = new List<CustomNavigationPoint>();` (`GClass170.cs:59`)
- **Estado:**
  - `Bool_4` (`GClass170.cs:32`): `public bool Bool_4;`
  - `Bool_5` (`GClass170.cs:35`): `public bool Bool_5;`
  - `Float_3` (`GClass170.cs:38`): `public float Float_3 = float.MinValue;`
  - `Float_4` (`GClass170.cs:41`): `public float Float_4 = float.MinValue;`
  - `Float_5` (`GClass170.cs:44`): `public float Float_5 = float.MinValue;`
  - `Float_6` (`GClass170.cs:47`): `public float Float_6 = 0.5f;`
  - `Int_3` (`GClass170.cs:50`): `public int Int_3;`
  - `Int_4` (`GClass170.cs:53`): `public int Int_4 = 10;`
  - `Bool_6` (`GClass170.cs:56`): `public bool Bool_6;`
  - `List_0` (`GClass170.cs:59`): `public List<CustomNavigationPoint> List_0 = new List<CustomNavigationPoint>();`
  - `MIN_DIST_TO_TELEPORT` (`GClass170.cs:61`): `public float MIN_DIST_TO_TELEPORT => BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_MIN_DIST_TO_TELEPORT;`
  - `CHANCE_TELEPORT` (`GClass170.cs:63`): `public float CHANCE_TELEPORT => BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_TELEPORT_CHANCE;`
  - `MIN_DIST_TO_NEXT_COVER` (`GClass170.cs:65`): `public float MIN_DIST_TO_NEXT_COVER => BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_MIN_DIST_TO_NEXT_COVER;`
  - `Single_1` (`GClass170.cs:67`): `public float Single_1 => BotOwner_0.ShootData.LastTriggerPressd;`
- **Métodos:**
  - `GClass170` (`GClass170.cs:69`): `public GClass170(BotOwner bot, int priority)`
  - `FindPoint` (`GClass170.cs:116`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass170.cs:143`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass170.cs:148`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndCrawlNode` (`GClass170.cs:153`): `public override AICoreActionEndStruct EndCrawlNode()` — chamadores (il-index): **nenhum**
  - `EndLayNode` (`GClass170.cs:166`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass170.cs:207`): `public void method_19(Player obj)` — chamadores (il-index): `GClass170::.ctor` (ponteiro)
  - `method_20` (`GClass170.cs:211`): `public void method_20(Player obj)` — chamadores (il-index): `GClass170::.ctor` (ponteiro)
  - `method_21` (`GClass170.cs:219`): `public void method_21()` — chamadores (il-index): `GClass170::EndLayNode` ×4
  - `method_22` (`GClass170.cs:246`): `public void method_22(IPlayer arg1, DamageInfoStruct arg2, EBodyPart arg3)` — chamadores (il-index): `GClass170::.ctor` (ponteiro), `GClass170::Dispose` (ponteiro)
  - `method_23` (`GClass170.cs:252`): `public void method_23(string arg1, DamageInfoStruct arg2)` — chamadores (il-index): `GClass170::.ctor` (ponteiro), `GClass170::Dispose` (ponteiro)
  - `method_24` (`GClass170.cs:257`): `public bool method_24()` — chamadores (il-index): `GClass170::EndLayNode`
  - `Dispose` (`GClass170.cs:262`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `method_25` (`GClass170.cs:270`): `public bool method_25(CustomNavigationPoint x)` — chamadores (il-index): `GClass170::.ctor` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class229` (aninhada em `GClass170`) — Fechamento do compilador

`GClass170.cs`, 278 linhas. Declaração: `public class Class229` (`GClass170.cs:11`), corpo até `:29`.

Classe de fechamento gerada pelo compilador: filtro que aceita o ponto do mesmo `PlaceId` guardado e mais distante que `sD` ao quadrado do bot. Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass170::FindPoint`
- **Estado:**
  - `gclass170_0` (`GClass170.cs:13`): `public GClass170 gclass170_0;`
  - `sD` (`GClass170.cs:15`): `public float sD;`
- **Métodos:**
  - `method_0` (`GClass170.cs:17`): `public bool method_0(GroupPoint x)` — chamadores (il-index): `GClass170::FindPoint` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass171` — Zryachiy seguidor luta

`GClass171.cs`, 104 linhas, herda de `GClass168`. Declaração: `public class GClass171 : GClass168` (`GClass171.cs:6`), corpo até `:104`.

`ZryachiyFollowerFightLayer` (`Name()` `FlZryachFight`, 104 linhas, herda de `GClass168`). O seguidor deita, rasteja e corre ao abrigo.

- **Criação:** construtor chamado por (il-index): `GClass335::.ctor`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.BotPersonalStats.OnKillTarget += method_20;` (`GClass171.cs:22`), `BotOwner_0.BotPersonalStats.OnHitTarget += method_19;` (`GClass171.cs:23`), `BotOwner_0.BotPersonalStats.OnHitTarget -= method_19;` (`GClass171.cs:39`), `BotOwner_0.BotPersonalStats.OnKillTarget -= method_20;` (`GClass171.cs:40`)
- **Estado:**
  - `Float_3` (`GClass171.cs:9`): `public float Float_3;`
  - `Bool_4` (`GClass171.cs:12`): `public bool Bool_4;`
  - `Bool_5` (`GClass171.cs:15`): `public bool Bool_5;`
  - `Single_1` (`GClass171.cs:17`): `public float Single_1 => BotOwner_0.ShootData.LastTriggerPressd;`
- **Métodos:**
  - `GClass171` (`GClass171.cs:19`): `public GClass171(BotOwner bot, int priority)`
  - `method_19` (`GClass171.cs:26`): `public void method_19(IPlayer arg1, DamageInfoStruct arg2, EBodyPart arg3)` — chamadores (il-index): `GClass171::.ctor` (ponteiro), `GClass171::Dispose` (ponteiro)
  - `method_20` (`GClass171.cs:32`): `public void method_20(string arg1, DamageInfoStruct arg2)` — chamadores (il-index): `GClass171::.ctor` (ponteiro), `GClass171::Dispose` (ponteiro)
  - `Dispose` (`GClass171.cs:37`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass171.cs:44`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass171.cs:67`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass171.cs:72`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndCrawlNode` (`GClass171.cs:77`): `public override AICoreActionEndStruct EndCrawlNode()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass171.cs:90`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndLayNode` (`GClass171.cs:100`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass172` — Zryachiy patrulha deitado

`GClass172.cs`, 216 linhas, herda de `GClass168`. Declaração: `public class GClass172 : GClass168` (`GClass172.cs:8`), corpo até `:216`.

`ZryachiyPatrolLayer` (`Name()` `LayingPatrol`, 216 linhas, herda de `GClass168`). Patrulha de repouso: deita, rasteja, teletransporta entre coberturas e cura.

- **Criação:** construtor chamado por (il-index): `GClass321::.ctor`, `GClass335::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (base.Nullable_0.HasValue && Time.time - Float_3 < 20f)` (`GClass172.cs:96`)
  - Laços: `foreach (AIPlaceInfo place in BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)` (`GClass172.cs:128`)
- **Estado:**
  - `Int_3` (`GClass172.cs:24`): `public const int Int_3 = 6;`
  - `Int_4` (`GClass172.cs:27`): `public const int Int_4 = 8;`
  - `Float_3` (`GClass172.cs:30`): `public float Float_3;`
  - `AiplaceInfo_0` (`GClass172.cs:33`): `public AIPlaceInfo AiplaceInfo_0;`
  - `List_0` (`GClass172.cs:36`): `public List<CustomNavigationPoint> List_0;`
- **Métodos:**
  - `GClass172` (`GClass172.cs:38`): `public GClass172(BotOwner bot, int priority)`
  - `FindPoint` (`GClass172.cs:94`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass172.cs:110`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass172.cs:115`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass172.cs:120`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass172.cs:125`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass172.cs:138`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndCrawlNode` (`GClass172.cs:164`): `public override AICoreActionEndStruct EndCrawlNode()` — chamadores (il-index): **nenhum**
  - `EndLayNode` (`GClass172.cs:173`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
  - `EndHeal` (`GClass172.cs:191`): `public override AICoreActionEndStruct EndHeal()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass172.cs:200`): `public CoverSearchData method_19()` — chamadores (il-index): `GClass172::GetDecision`
  - `method_20` (`GClass172.cs:206`): `public bool method_20(CustomNavigationPoint x)` — chamadores (il-index): `GClass172::.ctor` (ponteiro)
  - `method_21` (`GClass172.cs:212`): `public void method_21(CustomNavigationPoint point)` — chamadores (il-index): `GClass172::GetDecision` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class230` (aninhada em `GClass172`) — Fechamento do compilador

`GClass172.cs`, 216 linhas. Declaração: `public class Class230` (`GClass172.cs:12`), corpo até `:21`.

Classe de fechamento gerada pelo compilador: cache estático de um `Action` vazio (`method_0` não faz nada). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass172/Class230::.cctor`
- **Estado:**
  - `class230_0` (`GClass172.cs:14`): `public static readonly Class230 class230_0 = new Class230();`
  - `action_0` (`GClass172.cs:16`): `public static Action action_0;`
- **Métodos:**
  - `method_0` (`GClass172.cs:18`): `public void method_0()` — chamadores (il-index): `GClass172::GetDecision` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass173` — Zryachiy confere vizinhos

`GClass173.cs`, 112 linhas, herda de `GClass167`. Declaração: `public class GClass173(BotOwner bot, int priority) : GClass167(bot, priority)` (`GClass173.cs:7`), corpo até `:112`.

`ZryachiyCheckCloseEnemiesLayer` (`Name()` `CheckZryachiy`, 112 linhas). A cada 3 s verifica os neutros do grupo a menos de 30 m (`GClass173.cs:40-`) e faz um gesto (`gesture`) para avisar.

- **Criação:** construtor chamado por (il-index): `GClass321::.ctor`, `GClass335::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_8 > Time.time)` (`GClass173.cs:46`), `Float_8 = Time.time + num;` (`GClass173.cs:51`), `if (Dictionary_0.TryGetValue(neutral.Key.Id, out var value) && Time.time - value < 8f)` (`GClass173.cs:63`), `Float_8 = Time.time + 5f;` (`GClass173.cs:78`), `Float_8 = Time.time + num;` (`GClass173.cs:84`)
  - Laços: `foreach (KeyValuePair<IPlayer, BotSettingsClass> neutral in BotOwner_0.BotsGroup.Neutrals)` (`GClass173.cs:52`)
  - Alocações: `public Dictionary<int, float> Dictionary_0 = new Dictionary<int, float>();` (`GClass173.cs:33`)
- **Estado:**
  - `DIST_TO_BECOM_ENEMY` (`GClass173.cs:9`): `public const float DIST_TO_BECOM_ENEMY = 7f;`
  - `Float_3` (`GClass173.cs:12`): `public const float Float_3 = 30f;`
  - `Float_4` (`GClass173.cs:15`): `public const float Float_4 = 10f;`
  - `Float_5` (`GClass173.cs:18`): `public const float Float_5 = 15f;`
  - `Float_6` (`GClass173.cs:21`): `public const float Float_6 = 5f;`
  - `Float_7` (`GClass173.cs:24`): `public const float Float_7 = 8f;`
  - `Bool_4` (`GClass173.cs:27`): `public bool Bool_4;`
  - `Float_8` (`GClass173.cs:30`): `public float Float_8;`
  - `Dictionary_0` (`GClass173.cs:33`): `public Dictionary<int, float> Dictionary_0 = new Dictionary<int, float>();`
- **Métodos:**
  - `ShallUseNow` (`GClass173.cs:40`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass173.cs:88`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGestus` (`GClass173.cs:93`): `public override AICoreActionEndStruct EndGestus()` — chamadores (il-index): **nenhum**
  - `EndLayNode` (`GClass173.cs:103`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass173.cs:108`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass89` — Gifter (evento de Natal)

`GClass89.cs`, 64 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass89 : BaseLogicLayerSimpleAbstractClass` (`GClass89.cs:4`), corpo até `:64`.

`GifterLayer` (`Name()` `Gifter`, 64 linhas). Evento de Natal: pega item (`botTakeItem`) e entrega presente (`doGiftChristmasEvent`).

- **Criação:** construtor chamado por (il-index): `GClass336::.ctor`, `GClass347::.ctor`
- **Métodos:**
  - `GClass89` (`GClass89.cs:6`): `public GClass89(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass89.cs:22`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndDoGiftChristmasEvent` (`GClass89.cs:36`): `public override AICoreActionEndStruct EndDoGiftChristmasEvent()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass89.cs:45`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndSimplePatrol` (`GClass89.cs:50`): `public override AICoreActionEndStruct EndSimplePatrol()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass89.cs:55`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass89.cs:60`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass92` — Kolontay fica perto do chefe

`GClass92.cs`, 25 linhas, herda de `GClass91`. Declaração: `public class GClass92 : GClass91` (`GClass92.cs:5`), corpo até `:25`.

`KolontayHoldNearBossLayer` (`Name()` `HoldNearBoss`, 25 linhas, herda de `GClass91`). Mesma ideia da `GClass91`, para o Kolontay.

- **Criação:** construtor chamado por (il-index): `GClass345::.ctor`
- **Estado:**
  - `Gclass453_0` (`GClass92.cs:8`): `public GClass453<GClass441> Gclass453_0;`
- **Métodos:**
  - `GClass92` (`GClass92.cs:10`): `public GClass92(BotOwner bot, int priority)`
  - `FindPoint` (`GClass92.cs:17`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass93` — Zryachiy paz patrulha

`GClass93.cs`, 134 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass93 : BaseLogicLayerSimpleAbstractClass` (`GClass93.cs:7`), corpo até `:134`.

`PeaceZryachiyPatrol` (`Name()` `Peace Zrch Prtl`, 134 linhas). Patrulha em paz: vai a pontos de cobertura não avistados (`!IsSpotted`) e segura posição.

- **Criação:** construtor chamado por (il-index): `GClass347::.ctor`, `GClass351::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_2 > Time.time)` (`GClass93.cs:127`)
- **Estado:**
  - `CustomNavigationPoint_0` (`GClass93.cs:24`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `AicorePoint_0` (`GClass93.cs:27`): `public AICorePoint AicorePoint_0;`
  - `Float_3` (`GClass93.cs:30`): `public float Float_3;`
- **Métodos:**
  - `GClass93` (`GClass93.cs:32`): `public GClass93(BotOwner bot, int priority)`
  - `FindPoint` (`GClass93.cs:52`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass93.cs:91`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass93.cs:96`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass93.cs:101`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass93.cs:106`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass93.cs:121`): `public bool method_13()` — chamadores (il-index): `GClass93::EndHoldPosition`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class217` (aninhada em `GClass93`) — Fechamento do compilador

`GClass93.cs`, 134 linhas. Declaração: `public class Class217` (`GClass93.cs:11`), corpo até `:21`.

Classe de fechamento gerada pelo compilador: filtro estático em cache que aceita pontos ainda não avistados (`!point.IsSpotted`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass93/Class217::.cctor`
- **Estado:**
  - `class217_0` (`GClass93.cs:13`): `public static readonly Class217 class217_0 = new Class217();`
  - `func_0` (`GClass93.cs:15`): `public static Func<GroupPoint, bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass93.cs:17`): `public bool method_0(GroupPoint point)` — chamadores (il-index): `GClass93::FindPoint` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass94` — Ravange Zryachiy

`GClass94.cs`, 267 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass94(BotOwner bot, int priority) : BaseLogicLayerSimpleAbstractClass(bot, priority)` (`GClass94.cs:9`), corpo até `:267`.

`RavangeZryachiyEnemy` (`Name()` `RavangeZryachiy`, 267 linhas). Zryachiy vingativo: corre ao inimigo, ataca com arma branca (`oneMeleeAttack`) e atira; escolhe pontos entre 15 e 50 m do inimigo (`Class218`).

- **Criação:** construtor chamado por (il-index): `GClass351::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_5 > Time.time)` (`GClass94.cs:186`), `Float_5 = Time.time + 5f;` (`GClass94.cs:190`), `if (Float_3 > Time.time)` (`GClass94.cs:208`), `Float_3 = Time.time + 10f;` (`GClass94.cs:212`), `if (Time.time - Float_4 < 18f)` (`GClass94.cs:252`), `if (Time.time - BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit < 12f)` (`GClass94.cs:256`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`GClass94.cs:196`)
  - Alocações: `public HashSet<IPlayer> HashSet_0 = new HashSet<IPlayer>();` (`GClass94.cs:72`)
- **Estado:**
  - `DIST_TO_MISFIRE` (`GClass94.cs:45`): `public const float DIST_TO_MISFIRE = 60f;`
  - `DELTA_START_ATTACK` (`GClass94.cs:47`): `public const float DELTA_START_ATTACK = 18f;`
  - `DELTA_HIT_ATTACK` (`GClass94.cs:49`): `public const float DELTA_HIT_ATTACK = 12f;`
  - `DIST_TO_RUN_TO_ENEMY` (`GClass94.cs:51`): `public const float DIST_TO_RUN_TO_ENEMY = 15f;`
  - `DIST_TO_TELEPORT` (`GClass94.cs:53`): `public const float DIST_TO_TELEPORT = 60f;`
  - `PERFECT_DIST` (`GClass94.cs:55`): `public const float PERFECT_DIST = 50f;`
  - `BUFF_UPDATE_TIME` (`GClass94.cs:57`): `public const int BUFF_UPDATE_TIME = 5;`
  - `Float_3` (`GClass94.cs:60`): `public float Float_3;`
  - `Float_4` (`GClass94.cs:63`): `public float Float_4 = -1f;`
  - `Vector3_0` (`GClass94.cs:66`): `public Vector3 Vector3_0;`
  - `Float_5` (`GClass94.cs:69`): `public float Float_5;`
  - `HashSet_0` (`GClass94.cs:72`): `public HashSet<IPlayer> HashSet_0 = new HashSet<IPlayer>();`
- **Métodos:**
  - `ShallUseNow` (`GClass94.cs:106`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass94.cs:111`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass94.cs:116`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass94.cs:121`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass94.cs:127`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass94.cs:132`): `public bool method_13()` — chamadores (il-index): `GClass94::EndRunToEnemy`, `GClass94::GetDecision`
  - `EndRunToEnemy` (`GClass94.cs:146`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass94.cs:160`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass94.cs:173`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass94.cs:184`): `public void method_14()` — chamadores (il-index): `GClass94::ManualUpdate`
  - `method_15` (`GClass94.cs:206`): `public void method_15()` — chamadores (il-index): `GClass94::EndHoldPosition`, `GClass94::GetDecision`
  - `method_16` (`GClass94.cs:246`): `public bool method_16()` — chamadores (il-index): `GClass94::EndOneMeleeAttack`, `GClass94::GetDecision`
  - `Dispose` (`GClass94.cs:263`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class218` (aninhada em `GClass94`) — Fechamento do compilador

`GClass94.cs`, 267 linhas. Declaração: `public class Class218` (`GClass94.cs:12`), corpo até `:43`.

Classe de fechamento gerada pelo compilador: filtro que aceita o ponto a mais de 15 m e a menos de 50 m do inimigo (`GClass94.cs`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass94::method_15`
- **Estado:**
  - `posEnemy` (`GClass94.cs:14`): `public Vector3 posEnemy;`
- **Métodos:**
  - `method_0` (`GClass94.cs:16`): `public bool method_0(GroupPoint point)` — chamadores (il-index): `GClass94::method_15` (ponteiro)
  - `method_1` (`GClass94.cs:30`): `public bool method_1(GroupPoint point)` — chamadores (il-index): `GClass94::method_15` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## 4. Respostas às perguntas do briefing

Sem briefing do Gemini. **(1) Alguma camada é alvo de patch?** Não. **(2) O que há de reaproveitável?** Decisões do jogo pouco usadas: `teleportToCover`, `crawl`, `lay`; e a regra por zona do Kolontay. **(3) Custo?** Nada relevante (varredura de neutros a cada 3 s).

## 5. Divergências com os docs do repositório

nenhuma

## 6. Achados candidatos e hipóteses

1. ⚠️ HIPÓTESE: as classes-mãe `GClass108`, `GClass109`, `GClass168`, `GClass91` ficam fora do bloco e não foram lidas aqui. 2. ✅ Nada vaza. 3. ❓ Efeito em jogo de `teleportToCover` não testado.
