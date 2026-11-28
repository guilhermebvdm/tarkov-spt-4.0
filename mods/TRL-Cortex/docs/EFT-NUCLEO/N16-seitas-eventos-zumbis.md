---
title: EFT núcleo — N16 — Camadas de seitas, eventos e zumbis
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: catálogo enxuto (revisor Claude, aguardando validação)
executor: Claude (leitura e descrição por tipo; esqueleto por script)
---

# EFT núcleo — N16 — Camadas de seitas, eventos e zumbis

> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.


## 1. Resumo

Trinta tipos de **seitas** (Sectant Warrior, Priest, Predvestnik), **eventos** (Obdolbos, Halloween com **infectados/zumbis**, Natal, invocação do Priest), **Boar seguidores**, **BTR**, camadas de **teste/debug** e quatro fechamentos mais a enumeração `EZombieMode`. **Zumbis:** `GClass98` (`InfectedAttackLayer`, prioridade 61) ataca com `EZombieMode` `Slow`, `Fast` ou `Shooting` e usa `attackMoving`, `goToEnemyZigZag`, `oneMeleeAttack`; `Class101` (`InfectedTargetLayer`, 30) procura alvos dentro do raio do evento Halloween; `GClass99` patrulha (sempre ativa, prioridade 11). **Seitas:** o Priest tem `GrenSuicide` (150: se não tem seguidores e há inimigo, decide `grenadeSuicide`) e `RunAndHide` (120); o Warrior tem melee (70), `Run&Strike` (90) e tiro de supressão (80). **O que importa para o Cortex:** (a) tudo isso é evento/boss e fica no vanilla; (b) o único ponto de atenção é que o cérebro dos infectados (`GClass324`) tem `ShortName` calculado em runtime (`InfectedSlow`, `InfectedFast`, `InfectedShooting`, N09) e o `GClass331` (seguidor do Boar) tem `None`: se o Cortex tomasse cérebros por `ShortName`, não pode capturar os de evento. **Achados:** 1. ✅ `Class102` (`InfectedWaitLayer`, prioridade 90) devolve sempre `false` em `ShallUseNow` (`Class102.cs:51`): camada **morta**, nunca ativa. 2. ✅ `GClass164`/`GClass165` são camadas de **teste** (`TestLayer`, cérebro `BossTest`) e `GClass71` é a camada de **debug** (ID 1000, todas as decisões `debug*`) comum a todos os cérebros: código de desenvolvimento no jogo final. 3. ✅ Nenhum patch de mod conhecido nestas classes.

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `Class100` | só ciclo de vida ou nenhuma | — | A cada frame (`HaveEnemy`). Prioridade 72, cérebro `Obdolbs`. |
| `Class101` | `SetActivePursuit` ← `GClass324::method_7` | outro | A cada frame. Prioridade 30, cérebro `GClass324` (infectados; `ShortName` calculado em runtime, que o `00a` mostra como `None`). |
| `Class102` | só ciclo de vida ou nenhuma | — | Nunca: `ShallUseNow` devolve `false` fixo (`Class102.cs:51`). |
| `GClass136` | só ciclo de vida ou nenhuma | — | A cada frame; mesma base da patrulha parada. |
| `GClass138` | `SetInside` ← `GClass360::method_6` | outro | A cada frame. Prioridade 11, cérebro `SectantWarrior`. |
| `GClass140` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 65, cérebro `GClass324` (infectados; `ShortName` calculado em runtime, que o `00a` mostra como `None`). |
| `GClass151` | `SetInside` ← `GClass362::method_6` | outro | A cada frame. Prioridade 150, a maior desta família, cérebro `SectantPriest`. |
| `GClass152` | `SetInside` ← `GClass362::method_6` | outro | A cada frame (`HaveEnemy`). Prioridade 120, cérebro `SectantPriest`. |
| `GClass153` | `SetInside` ← `GClass360::method_6`; `SetRavangeMode` ← `GClass360::ManualUpdate`; `SetBoss` ← `GClass360::SetBoss`; `SetCorePosition` ← `GClass360::SetCorePosition`; `CanRunToEnemyWithShortPath` ← `GClass360::CanRunToEnemyWithShortPath` | outro | A cada frame. Prioridade 70, cérebro `SectantWarrior`. |
| `GClass154` | só ciclo de vida ou nenhuma | — | A cada frame (`GoalEnemy != null`). Prioridade 90, cérebro `SectantWarrior`. |
| `GClass155` | `SetInside` ← `GClass360::method_6`; `SetDelay` ← `GClass360::SetAttackWithDelay`; `SetBoss` ← `GClass360::SetBoss`; `SetCorePosition` ← `GClass360::SetCorePosition` | outro | A cada frame (`method_14` decide). Prioridade 80, cérebro `SectantWarrior`. |
| `GClass164` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 100, cérebro `BossTest`. |
| `GClass165` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 80, cérebro `BossTest`. |
| `GClass52` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 20, cérebro `GClass331` (seguidor do Boar; `ShortName` `None`). |
| `GClass53` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 20, cérebro `GClass331` (seguidor do Boar; `ShortName` `None`). |
| `GClass58` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 50, cérebro `GClass331` (seguidor do Boar; `ShortName` `None`). |
| `GClass61` | só ciclo de vida ou nenhuma | — | A cada frame; sem `Name()` próprio. |
| `GClass69` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 10, cérebro `BTR`. |
| `GClass71` | só ciclo de vida ou nenhuma | — | Só com a chave de debug; comum a todos os cérebros (`BaseBrain.cs:17-28`). |
| `GClass72` | só ciclo de vida ou nenhuma | — | A cada frame enquanto segue. |
| `GClass73` | só ciclo de vida ou nenhuma | — | A cada frame no evento. |
| `GClass74` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 10, cérebro `Obdolbs`. |
| `GClass82` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 70, cérebro `GClass331` (seguidor do Boar; `ShortName` `None`). |
| `GClass85` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 70, cérebro `GClass324` (infectados; `ShortName` calculado em runtime, que o `00a` mostra como `None`). |
| `GClass96` | só ciclo de vida ou nenhuma | — | A cada frame (`ShouldCast`). Prioridade 15, cérebro `Prst event`. |
| `GClass97` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 0, cérebro `Prst event`. |
| `GClass98` | `SetZombieMode` ← `GClass324::.ctor` | outro | A cada frame com inimigo (`method_17` decide). Prioridade 61, cérebro `GClass324` (infectados; `ShortName` calculado em runtime, que o `00a` mostra como `None`). |
| `GClass99` | só ciclo de vida ou nenhuma | — | Sempre ativa (`ShallUseNow` = `true`). Prioridade 11, cérebro `GClass324` (infectados; `ShortName` calculado em runtime, que o `00a` mostra como `None`). |

## 3. Catálogo

## `Class100` — Obdolbos luta

`Class100.cs`, 137 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class Class100(BotOwner bot, int priority) : BaseLogicLayerSimpleAbstractClass(bot, priority)` (`Class100.cs:6`), corpo até `:137`.

`ObdolbosEventFightLayer` (`Name()` `ObdolbosFight`, 137 linhas). Luta do evento Obdolbos: `dogFight`, corrida em zigue-zague até o abrigo, tiro do lugar e `grenadeSuicide`.

- **Criação:** construtor chamado por (il-index): `GClass325::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (BotOwner_0.Memory.IsInCover && BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime - Time.time > Float_3)` (`Class100.cs:32`), `if (goalEnemy.FirstTimeSeen - Time.time > 100f && GClass856.IsTrue100(25f))` (`Class100.cs:41`), `if (Time.time - BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime > 15f)` (`Class100.cs:80`), `if (Time.time - Float_4 > 15f)` (`Class100.cs:99`), `if (Float_5 > Time.time)` (`Class100.cs:112`), `Float_5 = Time.time + GClass856.Random(0.4f, 0.7f);` (`Class100.cs:117`), `if ((goalEnemy.IsVisible || !(Time.time - goalEnemy.PersonalLastShootTime > 4f)) && BotOwner_0.WeaponManager.HaveBullets)` (`Class100.cs:131`)
- **Estado:**
  - `Float_3` (`Class100.cs:9`): `public float Float_3 = 5f;`
  - `Float_4` (`Class100.cs:12`): `public float Float_4;`
  - `BotTiltType_0` (`Class100.cs:15`): `public BotTiltType BotTiltType_0 = BotTiltType.right;`
  - `Float_5` (`Class100.cs:18`): `public float Float_5;`
- **Métodos:**
  - `ShallUseNow` (`Class100.cs:52`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`Class100.cs:57`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`Class100.cs:62`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`Class100.cs:68`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`Class100.cs:78`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`Class100.cs:88`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`Class100.cs:93`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_13` (`Class100.cs:107`): `public void method_13()` — chamadores (il-index): `Class100::ManualUpdate`
  - `method_15` (`Class100.cs:128`): `public bool method_15()` — chamadores (il-index): `Class100::EndShootFromCover`, `Class100::EndShootFromPlace`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `Class101` — Infectado: alvo

`Class101.cs`, 183 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class Class101 : BaseLogicLayerSimpleAbstractClass` (`Class101.cs:6`), corpo até `:183`.

`InfectedTargetLayer` (`Name()` `InfectedTarget`, 183 linhas). Zumbi sem inimigo à vista: se não tem alvo principal registra o último ponto visto para a busca do grupo (`AddPointToSearch`, `Class101.cs:82-`), e quando tem alvo vai ao ponto respeitando o raio `TargetPointSearchRadiusLimit` do evento Halloween (`BotHalloweenWithZombies`).

- **Criação:** construtor chamado por (il-index): `GClass324::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `return (double)Time.time - BotOwner_0.Memory.GoalTarget.CreatedTime < 15.0;` (`Class101.cs:77`), `if (Time.time < Float_4 + 1f)` (`Class101.cs:128`)
  - Inscrições em evento: `BotOwner_0.Memory.GoalTarget.OnGoalTargetChange += method_14;` (`Class101.cs:23`), `BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted += method_13;` (`Class101.cs:24`), `BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted -= method_13;` (`Class101.cs:179`), `BotOwner_0.Memory.GoalTarget.OnGoalTargetChange -= method_14;` (`Class101.cs:180`)
- **Estado:**
  - `Float_3` (`Class101.cs:9`): `public const float Float_3 = 3f;`
  - `Vector3_0` (`Class101.cs:12`): `public Vector3 Vector3_0 = Vector3.zero;`
  - `Float_4` (`Class101.cs:15`): `public float Float_4;`
  - `Gclass674_0` (`Class101.cs:18`): `public GClass674 Gclass674_0;`
- **Métodos:**
  - `Class101` (`Class101.cs:20`): `public Class101(BotOwner bot, int priority)`
  - `method_13` (`Class101.cs:27`): `public void method_13()` — chamadores (il-index): `Class101::.ctor` (ponteiro), `Class101::Dispose` (ponteiro)
  - `method_14` (`Class101.cs:36`): `public void method_14(PlaceForCheck prev, PlaceForCheck next)` — chamadores (il-index): `Class101::.ctor` (ponteiro), `Class101::Dispose` (ponteiro)
  - `Name` (`Class101.cs:50`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_15` (`Class101.cs:65`): `public bool method_15()` — chamadores (il-index): `Class101::EndHoldPosition`
  - `ShallUseNow` (`Class101.cs:82`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndSearch` (`Class101.cs:100`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`Class101.cs:105`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`Class101.cs:118`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`Class101.cs:151`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `SetActivePursuit` (`Class101.cs:156`): `public void SetActivePursuit(GClass674 activePursuit)` — chamadores (il-index): `GClass324::method_7`
  - `method_16` (`Class101.cs:168`): `public bool method_16()` — chamadores (il-index): `Class101::EndGoToPoint`, `Class101::EndHoldPosition`, `Class101::GetDecision`
  - `Dispose` (`Class101.cs:177`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `Class102` — Infectado: espera (morta)

`Class102.cs`, 101 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class Class102(BotOwner bot, int priority) : BaseLogicLayerSimpleAbstractClass(bot, priority)` (`Class102.cs:6`), corpo até `:101`.

`InfectedWaitLayer` (`Name()` `InfectedWait`, prioridade 90, 101 linhas). Camada registrada para os infectados, mas **nunca ativa**; a lógica de ir a ponto e segurar posição existe só no código.

- **Criação:** construtor chamado por (il-index): `GClass324::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 < Time.time)` (`Class102.cs:25`), `Float_3 = Time.time + GClass856.Random(1f, 3f);` (`Class102.cs:27`), `if (Time.time - BotOwner_0.Memory.ComeToCoverTime > 10f)` (`Class102.cs:78`), `if (Float_2 < Time.time)` (`Class102.cs:87`)
- **Estado:**
  - `Bool_4` (`Class102.cs:9`): `public bool Bool_4;`
  - `Float_3` (`Class102.cs:12`): `public float Float_3;`
  - `Float_4` (`Class102.cs:15`): `public float Float_4 = 20f;`
- **Métodos:**
  - `Name` (`Class102.cs:17`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`Class102.cs:22`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`Class102.cs:51`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndSearch` (`Class102.cs:56`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`Class102.cs:61`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`Class102.cs:70`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `Dispose` (`Class102.cs:97`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** descartar (código morto)

## `GClass136` — StayAtPos derivada

`GClass136.cs`, 120 linhas, herda de `GClass135`. Declaração: `public class GClass136 : GClass135` (`GClass136.cs:6`), corpo até `:120`.

Camada sem `Name()` próprio (120 linhas, herda de `GClass135`, `StayAtPos`). Variante da patrulha parada com cura, cobertura e `holdPosition`.

- **Criação:** construtor chamado por (il-index): `BaseBrain::method_5`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if ((!BotOwner_0.Memory.HaveEnemy || Time.time - BotOwner_0.Memory.GoalEnemy.PersonalLastSeenTime >= 20f) && !method_12(20f) && bo …` (`GClass136.cs:30`), `if (flag && Time.time - Float_6 > 5f)` (`GClass136.cs:44`), `if (Time.time - Float_8 > Float_7)` (`GClass136.cs:104`)
- **Estado:**
  - `Float_6` (`GClass136.cs:9`): `public float Float_6;`
  - `Float_7` (`GClass136.cs:12`): `public float Float_7;`
  - `Float_8` (`GClass136.cs:15`): `public float Float_8;`
  - `Float_9` (`GClass136.cs:18`): `public const float Float_9 = 5f;`
- **Métodos:**
  - `GClass136` (`GClass136.cs:20`): `public GClass136(BotOwner bot, int priority, bool tryFinGreenFirst, CoverLevel minGreenPointCoverLevel = CoverLevel.Lay, bool useP …`
  - `ShallUseNow` (`GClass136.cs:26`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass136.cs:86`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass136.cs:91`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass136.cs:96`): `public bool method_17(bool shallUse)` — chamadores (il-index): `GClass136::ShallUseNow`
  - `smethod_0` (`GClass136.cs:116`): `public static bool smethod_0(Vector3 left, Vector3 right, int radius)` — chamadores (il-index): `GClass136::ShallUseNow`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass138` — StayAtPos em prédio

`GClass138.cs`, 103 linhas, herda de `GClass135`. Declaração: `public class GClass138(BotOwner bot, int priority, bool canUseGreenPoints) : GClass135(bot, priority, canUseGreenPoints)` (`GClass138.cs:6`), corpo até `:103`.

`PatrolStayAtPositionLayerWithIndoor` (nome não literal, 103 linhas). Patrulha parada com tratamento para ambiente interno.

- **Criação:** construtor chamado por (il-index): `GClass360::.ctor`
- **Estado:**
  - `String_0` (`GClass138.cs:9`): `public string String_0 = "StayAtPosOpt";`
  - `Bool_7` (`GClass138.cs:12`): `public bool Bool_7;`
- **Métodos:**
  - `FindPoint` (`GClass138.cs:14`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass138.cs:27`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass138.cs:32`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `SetInside` (`GClass138.cs:37`): `public void SetInside(bool isIndoorZone)` — chamadores (il-index): `GClass360::method_6`
  - `IsPointGood` (`GClass138.cs:42`): `public override bool IsPointGood(CustomNavigationPoint cachedPoint)` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass138.cs:52`): `public CustomNavigationPoint method_17(CoverSearchData data)` — chamadores (il-index): `GClass138::FindPoint`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass140` — Infectado: pedido de paz

`GClass140.cs`, 25 linhas, herda de `GClass139`. Declaração: `public class GClass140 : GClass139` (`GClass140.cs:5`), corpo até `:25`.

`InfectedPeacefulRequestLayer` (nome não literal, 25 linhas, herda de `GClass139`, a `PeacefulRequestLayer` do PMC/Scav). Especializa o pedido de paz para infectados.

- **Criação:** construtor chamado por (il-index): `GClass324::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (goalEnemy != null && Time.time - goalEnemy.PersonalLastSeenTime <= 15f)` (`GClass140.cs:19`)
- **Métodos:**
  - `GClass140` (`GClass140.cs:7`): `public GClass140(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass140.cs:12`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass151` — Priest: granada suicida

`GClass151.cs`, 156 linhas, herda de `GClass150`. Declaração: `public class GClass151 : GClass150` (`GClass151.cs:6`), corpo até `:156`.

`HideAndSuicideLayer` (`Name()` `GrenSuicide`, 156 linhas, herda de `GClass150`). Ativa com inimigo **e sem seguidores** (`Boss.Followers.Count == 0`, `GClass151.cs:59-`): `grenadeSuicide`, corre ao abrigo, segura e atira.

- **Criação:** construtor chamado por (il-index): `GClass362::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_4 = Time.time + 5f;` (`GClass151.cs:48`), `return Float_4 < Time.time;` (`GClass151.cs:140`), `if (BotOwner_0.Memory.IsInCover || Time.time - BotOwner_0.Memory.BotCurrentCoverInfo.LeaveCoverTime < 0.5f)` (`GClass151.cs:145`)
  - Inscrições em evento: `BotOwner_0.GetPlayer.BeingHitAction += method_15;` (`GClass151.cs:27`), `BotOwner_0.GetPlayer.BeingHitAction -= method_15;` (`GClass151.cs:153`)
- **Estado:**
  - `Float_3` (`GClass151.cs:9`): `public const float Float_3 = 10f;`
  - `Bool_4` (`GClass151.cs:12`): `public bool Bool_4;`
  - `Float_4` (`GClass151.cs:15`): `public float Float_4;`
  - `Bool_5` (`GClass151.cs:18`): `public bool Bool_5;`
- **Métodos:**
  - `GClass151` (`GClass151.cs:20`): `public GClass151(BotOwner bot, int priority)`
  - `OnActivate` (`GClass151.cs:25`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `SetInside` (`GClass151.cs:31`): `public void SetInside(bool isInside)` — chamadores (il-index): `GClass362::method_6`
  - `ShallUseNow` (`GClass151.cs:59`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass151.cs:72`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass151.cs:77`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass151.cs:95`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass151.cs:104`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass151.cs:117`): `public bool method_13()` — chamadores (il-index): `GClass151::EndHoldPosition`, `GClass151::GetDecision`
  - `method_14` (`GClass151.cs:138`): `public bool method_14()` — chamadores (il-index): `GClass151::EndRunToCover`, `GClass151::method_13`
  - `method_15` (`GClass151.cs:143`): `public void method_15(DamageInfoStruct arg1, EBodyPart arg2, float arg3)` — chamadores (il-index): `GClass151::Dispose` (ponteiro), `GClass151::OnActivate` (ponteiro)
  - `Dispose` (`GClass151.cs:151`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass152` — Priest: corre e esconde

`GClass152.cs`, 273 linhas, herda de `GClass150`. Declaração: `public class GClass152(BotOwner bot, int priority) : GClass150(bot, priority)` (`GClass152.cs:8`), corpo até `:273`.

`RunAndHideFightLayer` (nome não literal, 273 linhas). O Priest corre ao abrigo e segura posição.

- **Criação:** construtor chamado por (il-index): `GClass362::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `float num = Time.time - BotOwner_0.Memory.UnderFireTime;` (`GClass152.cs:94`), `if (Float_10 < Time.time)` (`GClass152.cs:187`), `Float_10 = Time.time + 2f;` (`GClass152.cs:189`), `if (Float_8 < Time.time)` (`GClass152.cs:236`), `Float_8 = Time.time + 1f;` (`GClass152.cs:238`)
  - Física e navegação: `NavMesh.CalculatePath(pos, from, -1, navMeshPath);` (`GClass152.cs:191`), `float float_ = GClass371.CalculatePathLength(navMeshPath);` (`GClass152.cs:194`), `if (!point.CanIHideFromPos(0f, useRaycast: true, useAng: false, goalEnemy.CurrPosition))` (`GClass152.cs:257`)
- **Estado:**
  - `Float_3` (`GClass152.cs:11`): `public const float Float_3 = 25f;`
  - `Float_4` (`GClass152.cs:14`): `public const float Float_4 = 10f;`
  - `Float_5` (`GClass152.cs:17`): `public const float Float_5 = 20f;`
  - `Float_6` (`GClass152.cs:20`): `public const float Float_6 = 8f;`
  - `UNDER_FIRE_DELTA` (`GClass152.cs:22`): `public const float UNDER_FIRE_DELTA = 30f;`
  - `SDIST_TREE_CLOSE` (`GClass152.cs:24`): `public const float SDIST_TREE_CLOSE = 900f;`
  - `String_0` (`GClass152.cs:27`): `public const string String_0 = "R&H_IN";`
  - `String_1` (`GClass152.cs:30`): `public const string String_1 = "R&H_OUT";`
  - `Float_7` (`GClass152.cs:33`): `public const float Float_7 = 1.5f;`
  - `CustomNavigationPoint_0` (`GClass152.cs:36`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_8` (`GClass152.cs:39`): `public float Float_8;`
  - `Float_9` (`GClass152.cs:42`): `public float Float_9 = 20f;`
  - `String_2` (`GClass152.cs:45`): `public string String_2 = "R&H_OUT";`
  - `Bool_4` (`GClass152.cs:48`): `public bool Bool_4;`
  - `Float_10` (`GClass152.cs:51`): `public float Float_10;`
  - `Float_11` (`GClass152.cs:54`): `public float Float_11;`
- **Métodos:**
  - `SetBoss` (`GClass152.cs:56`): `public void SetBoss(GClass448 sectantPriest)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass152.cs:60`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass152.cs:65`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass152.cs:70`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `SetInside` (`GClass152.cs:85`): `public void SetInside(bool isInside)` — chamadores (il-index): `GClass362::method_6`
  - `FindPointForHide` (`GClass152.cs:92`): `public CustomNavigationPoint FindPointForHide([CanBeNull] CoverSearchData data, [CanBeNull] CustomNavigationPoint prevPoint)` — chamadores (il-index): `GClass152::FindPoint`, `GClass152::method_16`
  - `SetCorePosition` (`GClass152.cs:149`): `public void SetCorePosition(Vector3 pointForBoss)` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass152.cs:153`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass152.cs:163`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass152.cs:185`): `public float method_13(Vector3 from, Vector3 pos)` — chamadores (il-index): `GClass152::method_14`
  - `method_14` (`GClass152.cs:205`): `public bool method_14(Vector3 place)` — chamadores (il-index): `GClass152::method_17`
  - `method_15` (`GClass152.cs:224`): `public AICoreActionEndStruct method_15()` — chamadores (il-index): `GClass152::EndHoldPosition`
  - `method_16` (`GClass152.cs:234`): `public void method_16([CanBeNull] CoverSearchData data)` — chamadores (il-index): `GClass152::EndHoldPosition`, `GClass152::GetDecision`
  - `method_17` (`GClass152.cs:244`): `public bool method_17(CustomNavigationPoint point)` — chamadores (il-index): `GClass152::EndHoldPosition`, `GClass152::FindPointForHide` ×2, `GClass152::method_15`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass153` — Warrior: corpo a corpo

`GClass153.cs`, 556 linhas, herda de `GClass150`. Declaração: `public class GClass153 : GClass150` (`GClass153.cs:9`), corpo até `:556`.

`SectantMeleeLayer` (nome não literal, 556 linhas, herda de `GClass150`). Ativa com inimigo e arma branca disponível (`Melee.HaveMelee`): ataca com `oneMeleeAttack`, corre ao abrigo em zigue-zague e segura posição (`GClass153.cs:140-`).

- **Criação:** construtor chamado por (il-index): `GClass360::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_25 = Time.time + 20f;` (`GClass153.cs:192`), `if (Time.time - BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit < 2f)` (`GClass153.cs:204`), `if (Float_25 > Time.time && goalEnemy.Distance < 40f)` (`GClass153.cs:208`), `if (Time.time - Float_20 < 10f && goalEnemy.Distance < 15f)` (`GClass153.cs:212`), `bool flag = Time.time < Float_24;` (`GClass153.cs:258`), `float num = Time.time - BotOwner_0.Memory.UnderFireTime;` (`GClass153.cs:259`), `if (Float_23 < Time.time)` (`GClass153.cs:321`), `Float_23 = Time.time + 1f;` (`GClass153.cs:323`), `if (Float_25 > Time.time && goalEnemy.Distance < 40f)` (`GClass153.cs:390`), `if (Time.time - Float_20 < 10f)` (`GClass153.cs:394`), `if (Time.time - Float_22 > 9f)` (`GClass153.cs:438`), `Float_24 = Time.time + 5f;` (`GClass153.cs:452`) e mais 1
  - Inscrições em evento: `BotOwner_0.Memory.OnBulletNear += method_16;` (`GClass153.cs:170`), `BotOwner_0.WeaponManager.Melee.OnEnemyHitted += method_14;` (`GClass153.cs:171`), `BotOwner_0.WeaponManager.Melee.OnEnemyHitted -= method_14;` (`GClass153.cs:552`), `BotOwner_0.Memory.OnBulletNear -= method_16;` (`GClass153.cs:553`)
  - Física e navegação: `NavMesh.CalculatePath(BotOwner_0.Position, goalEnemy.CurrPosition, -1, navMeshPath);` (`GClass153.cs:325`), `float num = GClass371.CalculatePathLength(navMeshPath);` (`GClass153.cs:328`), `return pointOfSearch.CanIHide(positionsIMustCare, 0f, useRaycast: true, useAng);` (`GClass153.cs:501`)
- **Estado:**
  - `SDIST_TREE_CLOSE` (`GClass153.cs:11`): `public const float SDIST_TREE_CLOSE = 900f;`
  - `SDIST_TREE_CLOSE_LONG` (`GClass153.cs:13`): `public const float SDIST_TREE_CLOSE_LONG = 2025f;`
  - `UNDER_FIRE_DELTA` (`GClass153.cs:15`): `public const float UNDER_FIRE_DELTA = 30f;`
  - `Float_3` (`GClass153.cs:18`): `public const float Float_3 = 15f;`
  - `Float_4` (`GClass153.cs:21`): `public const float Float_4 = 10f;`
  - `Float_5` (`GClass153.cs:24`): `public const float Float_5 = 50f;`
  - `Float_6` (`GClass153.cs:27`): `public const float Float_6 = 50f;`
  - `COVER_MIN_MAX_DIST_ENEMY_OUT` (`GClass153.cs:29`): `public const float COVER_MIN_MAX_DIST_ENEMY_OUT = 25f;`
  - `COVER_MIN_MAX_DIST_ENEMY_IN` (`GClass153.cs:31`): `public const float COVER_MIN_MAX_DIST_ENEMY_IN = 10f;`
  - `Float_7` (`GClass153.cs:34`): `public const float Float_7 = 10f;`
  - `Float_8` (`GClass153.cs:37`): `public const float Float_8 = 4f;`
  - `Float_9` (`GClass153.cs:40`): `public const float Float_9 = 7f;`
  - `Float_10` (`GClass153.cs:43`): `public const float Float_10 = 8f;`
  - `Float_11` (`GClass153.cs:46`): `public float Float_11 = 8f;`
  - `Float_12` (`GClass153.cs:49`): `public const float Float_12 = 25f;`
  - `Float_13` (`GClass153.cs:52`): `public const float Float_13 = 3f;`
  - `Float_14` (`GClass153.cs:55`): `public const float Float_14 = 10f;`
  - `Float_15` (`GClass153.cs:58`): `public const float Float_15 = 2f;`
  - `Float_16` (`GClass153.cs:61`): `public const float Float_16 = 9f;`
  - `Float_17` (`GClass153.cs:64`): `public const float Float_17 = 40f;`
  - `Float_18` (`GClass153.cs:67`): `public const float Float_18 = 8f;`
  - `Float_19` (`GClass153.cs:70`): `public const float Float_19 = 15f;`
  - `Float_20` (`GClass153.cs:73`): `public float Float_20;`
  - `Gclass448_0` (`GClass153.cs:76`): `public GClass448 Gclass448_0;`
  - `Float_21` (`GClass153.cs:79`): `public float Float_21;`
  - `Float_22` (`GClass153.cs:82`): `public float Float_22;`
  - `Vector3_0` (`GClass153.cs:85`): `public Vector3 Vector3_0;`
  - `Gclass360_0` (`GClass153.cs:88`): `public GClass360 Gclass360_0;`
  - `Float_23` (`GClass153.cs:91`): `public float Float_23;`
  - `Bool_4` (`GClass153.cs:94`): `public bool Bool_4;`
  - `Float_24` (`GClass153.cs:97`): `public float Float_24;`
  - `Bool_5` (`GClass153.cs:100`): `public bool Bool_5;`
  - `Float_25` (`GClass153.cs:103`): `public float Float_25;`
  - `Bool_6` (`GClass153.cs:106`): `public bool Bool_6;`
  - `Float_26` (`GClass153.cs:109`): `public float Float_26 = 50f;`
  - `String_0` (`GClass153.cs:112`): `public string String_0 = "MeleeS_IN";`
  - `Float_27` (`GClass153.cs:115`): `public const float Float_27 = 9f;`
  - `Float_28` (`GClass153.cs:118`): `public const float Float_28 = 15f;`
  - `Float_29` (`GClass153.cs:121`): `public float Float_29 = 9f;`
  - `Gclass25_0` (`GClass153.cs:124`): `public GClass25 Gclass25_0;`
  - `Single_0` (`GClass153.cs:126`): `public float Single_0 => BotOwner_0.Settings.FileSettings.Boss.SECTANT_INDOOR_DIST_NOT_TO_ATTACK;`
- **Métodos:**
  - `GClass153` (`GClass153.cs:128`): `public GClass153(BotOwner bot, int priority, GClass360 warrior)`
  - `method_13` (`GClass153.cs:135`): `public void method_13()` — chamadores (il-index): `GClass153::.ctor` (ponteiro)
  - `ShallUseNow` (`GClass153.cs:140`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass153.cs:162`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass153.cs:167`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `SetInside` (`GClass153.cs:174`): `public void SetInside(bool isIndoorZone)` — chamadores (il-index): `GClass360::method_6`
  - `SetRavangeMode` (`GClass153.cs:190`): `public void SetRavangeMode()` — chamadores (il-index): `GClass360::ManualUpdate`
  - `SetBoss` (`GClass153.cs:243`): `public void SetBoss(GClass448 sectantPriest)` — chamadores (il-index): `GClass360::SetBoss`
  - `SetCorePosition` (`GClass153.cs:248`): `public void SetCorePosition(Vector3 corePoint)` — chamadores (il-index): `GClass360::SetCorePosition`
  - `FindPoint` (`GClass153.cs:255`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `CanRunToEnemyWithShortPath` (`GClass153.cs:314`): `public bool CanRunToEnemyWithShortPath()` — chamadores (il-index): `GClass153::EndHoldPosition` ×2, `GClass360::CanRunToEnemyWithShortPath`
  - `IsCoverGoodForRun` (`GClass153.cs:343`): `public bool IsCoverGoodForRun(CustomNavigationPoint targetCustomNavigPoint)` — chamadores (il-index): `GClass153::method_21`
  - `EndRunToCover` (`GClass153.cs:357`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass153.cs:377`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass153.cs:431`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass153.cs:436`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass153.cs:446`): `public void method_14(BotOwner arg1, Player trg)` — chamadores (il-index): `GClass153::Dispose` (ponteiro), `GClass153::OnActivate` (ponteiro)
  - `method_15` (`GClass153.cs:450`): `public void method_15()` — chamadores (il-index): `GClass153::method_21`
  - `method_16` (`GClass153.cs:456`): `public void method_16(BotOwner bot, IPlayer source)` — chamadores (il-index): `GClass153::Dispose` (ponteiro), `GClass153::OnActivate` (ponteiro)
  - `method_17` (`GClass153.cs:461`): `public bool method_17()` — chamadores (il-index): `GClass153::EndHoldPosition`, `GClass153::method_21`
  - `method_18` (`GClass153.cs:479`): `public bool method_18()` — chamadores (il-index): `GClass153::method_17`
  - `method_19` (`GClass153.cs:497`): `public bool method_19(CustomNavigationPoint pointOfSearch)` — chamadores (il-index): `GClass153::method_18`
  - `method_20` (`GClass153.cs:504`): `public bool method_20()` — chamadores (il-index): `GClass153::EndHoldPosition`, `GClass153::method_21`
  - `method_21` (`GClass153.cs:513`): `public BotLogicDecision method_21(bool anyway = false)` — chamadores (il-index): `GClass153::GetDecision` ×5
  - `Dispose` (`GClass153.cs:550`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass154` — Warrior: corre e ataca

`GClass154.cs`, 135 linhas, herda de `GClass150`. Declaração: `public class GClass154 : GClass150` (`GClass154.cs:8`), corpo até `:135`.

`SectantRunAndStrikeLayer` (`Name()` `Run&Strike`, 135 linhas, herda de `GClass150`). Corre ao abrigo e atira do lugar.

- **Criação:** construtor chamado por (il-index): `GClass360::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (goalEnemy.CanShoot && goalEnemy.IsVisible && (Float_5 < Time.time || goalEnemy.Distance < 14f))` (`GClass154.cs:51`), `Float_5 = Time.time + 4f;` (`GClass154.cs:53`), `if (Time.time - Float_6 > Float_7)` (`GClass154.cs:104`), `return Float_5 < Time.time;` (`GClass154.cs:126`)
  - Física e navegação: `return pointOfSearch.CanIHide(positionsIMustCare, 0f, useRaycast: true);` (`GClass154.cs:118`)
- **Estado:**
  - `Float_3` (`GClass154.cs:11`): `public const float Float_3 = 14f;`
  - `Float_4` (`GClass154.cs:14`): `public const float Float_4 = 4f;`
  - `Float_5` (`GClass154.cs:17`): `public float Float_5;`
  - `Float_6` (`GClass154.cs:20`): `public float Float_6;`
  - `Float_7` (`GClass154.cs:23`): `public float Float_7 = 2f;`
  - `Bool_4` (`GClass154.cs:27`): `public bool Bool_4;`
- **Métodos:**
  - `GClass154` (`GClass154.cs:43`): `public GClass154(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass154.cs:64`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass154.cs:73`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass154.cs:78`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass154.cs:83`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass154.cs:93`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass154.cs:102`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass154.cs:111`): `public bool method_13(CustomNavigationPoint pointOfSearch)` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass154.cs:121`): `public bool method_14()` — chamadores (il-index): `GClass154::EndHoldPosition`
  - `Dispose` (`GClass154.cs:131`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass155` — Warrior: supressão e tiro

`GClass155.cs`, 277 linhas, herda de `GClass150`. Declaração: `public class GClass155 : GClass150` (`GClass155.cs:7`), corpo até `:277`.

`SectantSupSootLayer` (nome não literal, 277 linhas, herda de `GClass150`). Ataca em movimento, vai ao inimigo, atira do lugar ou usa arma branca.

- **Criação:** construtor chamado por (il-index): `GClass360::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_5 = Time.time + delay;` (`GClass155.cs:123`), `if (!(Float_4 < Time.time))` (`GClass155.cs:214`), `if (goalEnemy != null && Time.time - goalEnemy.TimeLastSeen < 4f)` (`GClass155.cs:251`), `return Time.time > Float_5;` (`GClass155.cs:268`)
- **Estado:**
  - `DIST_CHANGE_TO_MEELE_FROM_FIRE` (`GClass155.cs:9`): `public const float DIST_CHANGE_TO_MEELE_FROM_FIRE = 5f;`
  - `PERIOD_SEEN_TOATTACK` (`GClass155.cs:11`): `public const float PERIOD_SEEN_TOATTACK = 4f;`
  - `String_0` (`GClass155.cs:14`): `public const string String_0 = "SupShootSect_IN";`
  - `String_1` (`GClass155.cs:17`): `public const string String_1 = "SupShootSect_OUT";`
  - `Float_3` (`GClass155.cs:20`): `public const float Float_3 = 30f;`
  - `Gclass448_0` (`GClass155.cs:23`): `public GClass448 Gclass448_0;`
  - `Float_4` (`GClass155.cs:26`): `public float Float_4;`
  - `Float_5` (`GClass155.cs:29`): `public float Float_5;`
  - `Bool_4` (`GClass155.cs:32`): `public bool Bool_4;`
  - `Bool_5` (`GClass155.cs:35`): `public bool Bool_5;`
  - `String_2` (`GClass155.cs:38`): `public string String_2 = "SupShootSect_IN";`
  - `Vector3_0` (`GClass155.cs:41`): `public Vector3 Vector3_0;`
  - `Gclass360_0` (`GClass155.cs:44`): `public GClass360 Gclass360_0;`
  - `Bool_6` (`GClass155.cs:47`): `public bool Bool_6 = true;`
  - `CustomNavigationPoint_0` (`GClass155.cs:51`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Bool_7` (`GClass155.cs:55`): `public bool Bool_7;`
- **Métodos:**
  - `GClass155` (`GClass155.cs:85`): `public GClass155(BotOwner bot, int priority, GClass360 strategy)`
  - `ShallUseNow` (`GClass155.cs:91`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass155.cs:104`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass155.cs:109`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `SetInside` (`GClass155.cs:114`): `public void SetInside(bool isInside)` — chamadores (il-index): `GClass360::method_6`
  - `SetDelay` (`GClass155.cs:120`): `public void SetDelay(float delay)` — chamadores (il-index): `GClass360::SetAttackWithDelay`
  - `FollowerCheckData` (`GClass155.cs:174`): `public CustomNavigationPoint FollowerCheckData()` — chamadores (il-index): `GClass155::method_13`
  - `SetBoss` (`GClass155.cs:187`): `public void SetBoss(GClass448 sectantPriest)` — chamadores (il-index): `GClass360::SetBoss`
  - `SetCorePosition` (`GClass155.cs:192`): `public void SetCorePosition(Vector3 corePoint)` — chamadores (il-index): `GClass360::SetCorePosition`
  - `EndRunToCover` (`GClass155.cs:197`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass155.cs:207`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass155.cs:212`): `public void method_13()` — chamadores (il-index): `GClass155::EndHoldPosition`, `GClass155::GetDecision`
  - `EndHoldPosition` (`GClass155.cs:243`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass155.cs:264`): `public bool method_14()` — chamadores (il-index): `GClass155::EndHoldPosition`, `GClass155::GetDecision`, `GClass155::ShallUseNow`
  - `Dispose` (`GClass155.cs:273`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass164` — Camada de teste 1

`GClass164.cs`, 60 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass164 : BaseLogicLayerSimpleAbstractClass` (`GClass164.cs:6`), corpo até `:60`.

`TestLayer` (`Name()` `TestLayer`, 60 linhas). Camada de desenvolvimento: só decide `suppressFire`.

- **Criação:** construtor chamado por (il-index): `GClass320::.ctor`
- **Estado:**
  - `Bool_4` (`GClass164.cs:9`): `public bool Bool_4;`
  - `Bool_5` (`GClass164.cs:12`): `public bool Bool_5;`
- **Métodos:**
  - `GClass164` (`GClass164.cs:14`): `public GClass164(BotOwner bot, int priority)`
  - `EndSuppressFire` (`GClass164.cs:24`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass164.cs:29`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass164.cs:34`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass164.cs:39`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass164.cs:51`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass164.cs:56`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** descartar (código de teste)

## `GClass165` — Camada de teste 2

`GClass165.cs`, 60 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass165 : BaseLogicLayerSimpleAbstractClass` (`GClass165.cs:6`), corpo até `:60`.

`TestSecondLayer` (`Name()` `TestLayer`, 60 linhas). Camada de desenvolvimento: só decide `holdPosition`.

- **Criação:** construtor chamado por (il-index): `GClass320::.ctor`
- **Estado:**
  - `Bool_4` (`GClass165.cs:9`): `public bool Bool_4;`
  - `Bool_5` (`GClass165.cs:12`): `public bool Bool_5;`
- **Métodos:**
  - `GClass165` (`GClass165.cs:14`): `public GClass165(BotOwner bot, int priority)`
  - `EndSuppressFire` (`GClass165.cs:24`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass165.cs:29`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass165.cs:34`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass165.cs:39`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass165.cs:51`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass165.cs:56`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** descartar (código de teste)

## `GClass52` — Boar patrulha próxima

`GClass52.cs`, 145 linhas, herda de `GClass51`. Declaração: `public class GClass52 : GClass51` (`GClass52.cs:8`), corpo até `:145`.

`BoarClosePatrolLayer` (`Name()` `BoarClPatrol`, 145 linhas, herda de `GClass51`). Patrulha curta do Boar.

- **Criação:** construtor chamado por (il-index): `GClass331::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_13 < Time.time)` (`GClass52.cs:99`), `Float_13 = Time.time + 5f;` (`GClass52.cs:101`)
- **Estado:**
  - `Float_10` (`GClass52.cs:11`): `public float Float_10 = 1f;`
  - `Float_11` (`GClass52.cs:14`): `public float Float_11 = 3f;`
  - `Float_12` (`GClass52.cs:17`): `public float Float_12 = 100f;`
  - `Float_13` (`GClass52.cs:20`): `public float Float_13;`
- **Métodos:**
  - `GClass52` (`GClass52.cs:22`): `public GClass52(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass52.cs:28`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass52.cs:33`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `Name` (`GClass52.cs:57`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass52.cs:62`): `public bool method_18(out CustomNavigationPoint customNavigationPoint)` — chamadores (il-index): `GClass52::EndHoldPosition`, `GClass52::FindPoint`
  - `EndHoldPosition` (`GClass52.cs:97`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass52.cs:117`): `public bool method_19(GroupPoint point)` — chamadores (il-index): `GClass52::method_18` (ponteiro)
  - `method_20` (`GClass52.cs:131`): `public bool method_20(GroupPoint x)` — chamadores (il-index): `GClass52::method_18` (ponteiro)
  - `method_21` (`GClass52.cs:137`): `public bool method_21(GroupPoint point)` — chamadores (il-index): `GClass52::method_18` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass53` — Boar patrulha

`GClass53.cs`, 154 linhas, herda de `GClass51`. Declaração: `public class GClass53 : GClass51` (`GClass53.cs:8`), corpo até `:154`.

`BoarPatrolLayer` (`Name()` `BoarPatrol`, 154 linhas, herda de `GClass51`). Patrulha do Boar; base de `GClass54` (N14).

- **Criação:** construtor chamado por (il-index): `GClass331::.ctor`, `GClass54::.ctor`
- **Métodos:**
  - `GClass53` (`GClass53.cs:10`): `public GClass53(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass53.cs:16`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass53.cs:21`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `Name` (`GClass53.cs:49`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass53.cs:54`): `public bool method_18(out CustomNavigationPoint customNavigationPoint)` — chamadores (il-index): `GClass53::FindPoint`
  - `method_19` (`GClass53.cs:112`): `public bool method_19(GroupPoint point)` — chamadores (il-index): `GClass53::method_18` (ponteiro)
  - `method_20` (`GClass53.cs:126`): `public bool method_20(GroupPoint point)` — chamadores (il-index): `GClass53::method_18` (ponteiro)
  - `method_21` (`GClass53.cs:140`): `public bool method_21(GroupPoint x)` — chamadores (il-index): `GClass53::method_18` (ponteiro)
  - `method_22` (`GClass53.cs:146`): `public bool method_22(GroupPoint point)` — chamadores (il-index): `GClass53::method_18` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass58` — Boar seguidor luta

`GClass58.cs`, 212 linhas, herda de `GClass55`. Declaração: `public class GClass58 : GClass55` (`GClass58.cs:6`), corpo até `:212`.

`FollowerBoarFigthLayer` (`Name()` `FBoarFght`, 212 linhas, herda de `GClass55`). Seguidor do Boar: ataca em movimento, `dogFight`, corre ao inimigo ou à arma estacionária (`runToStationary`).

- **Criação:** construtor chamado por (il-index): `GClass331::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - BotOwner_0.Memory.GoalEnemy.GroupInfo.LastShootTime < 3f || (BotOwner_0.Brain.LastDecision.HasValue && BotOwner_0. …` (`GClass58.cs:32`), `if (CustomNavigationPoint_0 != null && CustomNavigationPoint_0.CanIShootToEnemy && BotOwner_0.Memory.IsInCover && BotOwner_0.Memor …` (`GClass58.cs:168`)
  - Inscrições em evento: `BotOwner_0.BotFollower.OnBossFinded += method_17;` (`GClass58.cs:138`), `BotOwner_0.BotFollower.OnBossFinded -= method_17;` (`GClass58.cs:203`), `BotOwner_0.BotFollower.OnBossFinded -= method_17;` (`GClass58.cs:209`)
- **Estado:**
  - `Gclass430_0` (`GClass58.cs:9`): `public GClass430 Gclass430_0;`
- **Métodos:**
  - `GClass58` (`GClass58.cs:11`): `public GClass58(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass58.cs:92`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass58.cs:97`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass58.cs:102`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass58.cs:107`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass58.cs:128`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `EndRunToStationary` (`GClass58.cs:144`): `public override AICoreActionEndStruct EndRunToStationary()` — chamadores (il-index): **nenhum**
  - `EndSuppressStationary` (`GClass58.cs:153`): `public override AICoreActionEndStruct EndSuppressStationary()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass58.cs:158`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass58.cs:196`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass58.cs:201`): `public void method_17(IBossToFollow obj)` — chamadores (il-index): `GClass58::Dispose` (ponteiro), `GClass58::OnActivate`, `GClass58::OnActivate` (ponteiro), `GClass58::method_17` (ponteiro)
  - `Dispose` (`GClass58.cs:207`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass61` — Bully derivada

`GClass61.cs`, 26 linhas, herda de `GClass60`. Declaração: `public class GClass61 : GClass60` (`GClass61.cs:4`), corpo até `:26`.

Camada de 26 linhas, herda de `GClass60`; sem decisão nem nome próprios.

- **Criação:** construtor chamado por (il-index): `BaseBrain::method_5`
- **Métodos:**
  - `GClass61` (`GClass61.cs:6`): `public GClass61(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass61.cs:11`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass61.cs:16`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass61.cs:22`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass69` — BTR base

`GClass69.cs`, 50 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass69 : BaseLogicLayerSimpleAbstractClass` (`GClass69.cs:4`), corpo até `:50`.

`BaseBTRLayer` (`Name()` `BaseBTR`, 50 linhas). O blindado BTR segura posição e atira do lugar.

- **Criação:** construtor chamado por (il-index): `GClass354::.ctor`
- **Métodos:**
  - `GClass69` (`GClass69.cs:6`): `public GClass69(BotOwner bot, int priority)`
  - `Name` (`GClass69.cs:11`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass69.cs:16`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass69.cs:31`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass69.cs:41`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass71` — Camada de debug (ID 1000)

`GClass71.cs`, 260 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass71 : BaseLogicLayerSimpleAbstractClass` (`GClass71.cs:5`), corpo até `:260`.

Camada de **debug** (260 linhas, sem `Name()` literal): conjunto de decisões `debug*` (`debugMove`, `debugShoot`, `debugLay`, `debugMeds`, `debugGrenade`…) que o jogo registra com ID 1000 em todo cérebro.

- **Criação:** construtor chamado por (il-index): `BaseBrain::.ctor`
- **Estado:**
  - `Desition` (`GClass71.cs:7`): `public DebugBotDesition Desition;`
- **Métodos:**
  - `GClass71` (`GClass71.cs:9`): `public GClass71(BotOwner bot, int priority)`
  - `Name` (`GClass71.cs:48`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass71.cs:53`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass71.cs:58`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndDebugMove` (`GClass71.cs:63`): `public override AICoreActionEndStruct EndDebugMove()` — chamadores (il-index): **nenhum**
  - `EndDebugRun` (`GClass71.cs:72`): `public override AICoreActionEndStruct EndDebugRun()` — chamadores (il-index): **nenhum**
  - `EndDebugDrop` (`GClass71.cs:81`): `public override AICoreActionEndStruct EndDebugDrop()` — chamadores (il-index): **nenhum**
  - `EndDebugTake` (`GClass71.cs:90`): `public override AICoreActionEndStruct EndDebugTake()` — chamadores (il-index): **nenhum**
  - `EndDebugGestus` (`GClass71.cs:99`): `public override AICoreActionEndStruct EndDebugGestus()` — chamadores (il-index): **nenhum**
  - `EndDebugLay` (`GClass71.cs:108`): `public override AICoreActionEndStruct EndDebugLay()` — chamadores (il-index): **nenhum**
  - `EndDebugGrenade` (`GClass71.cs:117`): `public override AICoreActionEndStruct EndDebugGrenade()` — chamadores (il-index): **nenhum**
  - `EndDebugMelee` (`GClass71.cs:126`): `public override AICoreActionEndStruct EndDebugMelee()` — chamadores (il-index): **nenhum**
  - `EndDebugShuttle` (`GClass71.cs:135`): `public override AICoreActionEndStruct EndDebugShuttle()` — chamadores (il-index): **nenhum**
  - `EndDebugTaticalShuttle` (`GClass71.cs:144`): `public override AICoreActionEndStruct EndDebugTaticalShuttle()` — chamadores (il-index): **nenhum**
  - `EndDebugMeleeChange` (`GClass71.cs:153`): `public override AICoreActionEndStruct EndDebugMeleeChange()` — chamadores (il-index): **nenhum**
  - `EndDebugRotateHead` (`GClass71.cs:162`): `public override AICoreActionEndStruct EndDebugRotateHead()` — chamadores (il-index): **nenhum**
  - `EndDebugRotate` (`GClass71.cs:171`): `public override AICoreActionEndStruct EndDebugRotate()` — chamadores (il-index): **nenhum**
  - `EndDebugRotateLay` (`GClass71.cs:180`): `public override AICoreActionEndStruct EndDebugRotateLay()` — chamadores (il-index): **nenhum**
  - `EndDebugRunToPoint` (`GClass71.cs:189`): `public override AICoreActionEndStruct EndDebugRunToPoint()` — chamadores (il-index): **nenhum**
  - `EndDebugRunToCloseCover` (`GClass71.cs:198`): `public override AICoreActionEndStruct EndDebugRunToCloseCover()` — chamadores (il-index): **nenhum**
  - `EndDebugZigZagRunNode` (`GClass71.cs:207`): `public override AICoreActionEndStruct EndDebugZigZagRunNode()` — chamadores (il-index): **nenhum**
  - `EndMedsNode` (`GClass71.cs:216`): `public override AICoreActionEndStruct EndMedsNode()` — chamadores (il-index): **nenhum**
  - `EndDebugShoot` (`GClass71.cs:225`): `public override AICoreActionEndStruct EndDebugShoot()` — chamadores (il-index): **nenhum**
  - `EndDebugStationary` (`GClass71.cs:234`): `public override AICoreActionEndStruct EndDebugStationary()` — chamadores (il-index): **nenhum**
  - `EndDebugWeaponChange` (`GClass71.cs:243`): `public override AICoreActionEndStruct EndDebugWeaponChange()` — chamadores (il-index): **nenhum**
  - `EndDebugTacticalMove` (`GClass71.cs:252`): `public override AICoreActionEndStruct EndDebugTacticalMove()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** descartar (ferramenta de desenvolvimento)

## `GClass72` — Seguir jogador

`GClass72.cs`, 87 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass72(BotOwner bot, int priority) : BaseLogicLayerSimpleAbstractClass(bot, priority)` (`GClass72.cs:8`), corpo até `:87`.

Camada de 87 linhas, sem `Name()` literal: decisões `followPlayer` e `goToEnemy`. É a camada do bot que segue um jogador por sinalizador (ver N12, `BotPlayerFollowData`).

- **Criação:** construtor chamado por (il-index): `BaseBrain::method_5`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (goalEnemy != null && Time.time - goalEnemy.PersonalLastSeenTime < 20f)` (`GClass72.cs:68`)
  - Inscrições em evento: `Singleton<BotEventHandler>.Instance.OnFlareDelegate += method_13;` (`GClass72.cs:24`), `Singleton<BotEventHandler>.Instance.OnFlareDelegate -= method_13;` (`GClass72.cs:38`)
- **Estado:**
  - `Float_3` (`GClass72.cs:11`): `public float Float_3 = 40000f;`
- **Métodos:**
  - `OnActivate` (`GClass72.cs:22`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass72.cs:28`): `public void method_13(IPlayer player, Vector3 position, AmmoTemplate ammoTemplate)` — chamadores (il-index): `GClass72::Dispose` (ponteiro), `GClass72::OnActivate` (ponteiro)
  - `Dispose` (`GClass72.cs:36`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `EndPlayerFollow` (`GClass72.cs:42`): `public override AICoreActionEndStruct EndPlayerFollow()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass72.cs:51`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass72.cs:56`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass72.cs:61`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass72.cs:83`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass73` — Roda de Natal (khorovod)

`GClass73.cs`, 60 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass73 : BaseLogicLayerSimpleAbstractClass` (`GClass73.cs:4`), corpo até `:60`.

Camada de 60 linhas, sem `Name()` literal: decisão `khorovodChristmasEvent` (dança em roda do evento de Natal).

- **Criação:** construtor chamado por (il-index): `BaseBrain::method_5`
- **Métodos:**
  - `GClass73` (`GClass73.cs:6`): `public GClass73(BotOwner bot, int priority)`
  - `OnActivate` (`GClass73.cs:16`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `EndKhorovodChristmasEvent` (`GClass73.cs:21`): `public override AICoreActionEndStruct EndKhorovodChristmasEvent()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass73.cs:30`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass73.cs:56`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass74` — Obdolbos patrulha

`GClass74.cs`, 134 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass74 : BaseLogicLayerSimpleAbstractClass` (`GClass74.cs:7`), corpo até `:134`.

`ObdolbosEventPatrolLayer` (`Name()` `Obd Ptrl`, 134 linhas). Patrulha do evento: vai a pontos de cobertura não avistados, corre ao abrigo em zigue-zague e segura posição.

- **Criação:** construtor chamado por (il-index): `GClass325::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime > 15f)` (`GClass74.cs:70`)
  - Inscrições em evento: `BotOwner_0.Memory.OnInCoverChange += method_13;` (`GClass74.cs:38`)
- **Estado:**
  - `Bool_4` (`GClass74.cs:24`): `public bool Bool_4 = true;`
  - `CustomNavigationPoint_0` (`GClass74.cs:27`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `CustomNavigationPoint_1` (`GClass74.cs:30`): `public CustomNavigationPoint CustomNavigationPoint_1;`
  - `AicorePoint_0` (`GClass74.cs:33`): `public AICorePoint AicorePoint_0;`
- **Métodos:**
  - `GClass74` (`GClass74.cs:35`): `public GClass74(BotOwner bot, int priority)`
  - `method_13` (`GClass74.cs:41`): `public void method_13(bool obj, CustomNavigationPoint arg2)` — chamadores (il-index): `GClass74::.ctor` (ponteiro)
  - `EndHoldPosition` (`GClass74.cs:68`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass74.cs:86`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass74.cs:125`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass74.cs:130`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class214` (aninhada em `GClass74`) — Fechamento do compilador

`GClass74.cs`, 134 linhas. Declaração: `public class Class214` (`GClass74.cs:11`), corpo até `:21`.

Classe de fechamento gerada pelo compilador: filtro estático em cache que aceita pontos ainda não avistados (`!point.IsSpotted`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass74/Class214::.cctor`
- **Estado:**
  - `class214_0` (`GClass74.cs:13`): `public static readonly Class214 class214_0 = new Class214();`
  - `func_0` (`GClass74.cs:15`): `public static Func<GroupPoint, bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass74.cs:17`): `public bool method_0(GroupPoint point)` — chamadores (il-index): `GClass74::FindPoint` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass82` — Boar seguidor estacionário

`GClass82.cs`, 164 linhas, herda de `GClass81`. Declaração: `public class GClass82 : GClass81` (`GClass82.cs:7`), corpo até `:164`.

`FollowerBoarStationaryLayer` (`Name()` `BoarStationary`, 164 linhas, herda de `GClass81`). Seguidor que opera arma estacionária; usa a posição do inimigo (`Class212`).

- **Criação:** construtor chamado por (il-index): `GClass331::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_5 > Time.time)` (`GClass82.cs:39`), `Float_5 = Time.time + 2f;` (`GClass82.cs:43`), `float num = Time.time - enemy.TimeLastSeen;` (`GClass82.cs:49`), `float num2 = Time.time - endSuppressTime;` (`GClass82.cs:51`), `if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal < 20f && !method_17())` (`GClass82.cs:83`), `if (Time.time - base.AbstractSuppressStationary_0.StartArtSupress > 4f)` (`GClass82.cs:123`)
  - Inscrições em evento: `BotOwner_0.BotFollower.OnBossFinded += method_16;` (`GClass82.cs:108`), `BotOwner_0.BotFollower.OnBossFinded -= method_16;` (`GClass82.cs:147`), `BotOwner_0.BotFollower.OnBossFinded -= method_16;` (`GClass82.cs:161`)
- **Estado:**
  - `Float_5` (`GClass82.cs:21`): `public float Float_5;`
  - `Ginterface8_0` (`GClass82.cs:24`): `public GInterface8 Ginterface8_0;`
  - `Bool_4` (`GClass82.cs:27`): `public bool Bool_4;`
  - `Bool_5` (`GClass82.cs:30`): `public bool Bool_5;`
- **Métodos:**
  - `GClass82` (`GClass82.cs:32`): `public GClass82(BotOwner bot, int priority)`
  - `method_15` (`GClass82.cs:37`): `public void method_15()` — chamadores (il-index): `GClass82::ManualUpdate`
  - `ShallUseNow` (`GClass82.cs:59`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass82.cs:90`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass82.cs:95`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass82.cs:113`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndSuppressStationary` (`GClass82.cs:119`): `public override AICoreActionEndStruct EndSuppressStationary()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass82.cs:138`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass82.cs:143`): `public void method_16(IBossToFollow obj)` — chamadores (il-index): `GClass82::Dispose` (ponteiro), `GClass82::OnActivate` (ponteiro), `GClass82::method_16` (ponteiro)
  - `method_17` (`GClass82.cs:150`): `public bool method_17()` — chamadores (il-index): `GClass82::ShallUseNow`, `GClass82::method_15`
  - `Dispose` (`GClass82.cs:159`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class212` (aninhada em `GClass82`) — Fechamento do compilador

`GClass82.cs`, 164 linhas. Declaração: `public class Class212` (`GClass82.cs:10`), corpo até `:18`.

Classe de fechamento gerada pelo compilador: delegado que devolve a posição atual do inimigo (`enemy.CurrPosition`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass82::method_15`
- **Estado:**
  - `enemy` (`GClass82.cs:12`): `public EnemyInfo enemy;`
- **Métodos:**
  - `method_0` (`GClass82.cs:14`): `public Vector3 method_0()` — chamadores (il-index): `GClass82::method_15` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass85` — Infectado: pedido de luta

`GClass85.cs`, 25 linhas, herda de `GClass84`. Declaração: `public class GClass85 : GClass84` (`GClass85.cs:5`), corpo até `:25`.

`InfectedFightRequestLayer` (nome não literal, 25 linhas, herda de `GClass84`, a `FightRequestLayer`). Especializa o pedido de luta para infectados.

- **Criação:** construtor chamado por (il-index): `GClass324::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (goalEnemy != null && Time.time - goalEnemy.PersonalLastSeenTime <= 15f)` (`GClass85.cs:19`)
- **Métodos:**
  - `GClass85` (`GClass85.cs:7`): `public GClass85(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass85.cs:12`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass96` — Priest invoca

`GClass96.cs`, 75 linhas, herda de `GClass95`. Declaração: `public class GClass96 : GClass95` (`GClass96.cs:5`), corpo até `:75`.

`SectantPriestSummoning` (`Name()` `PrstSummon`, 75 linhas, herda de `GClass95`). Evento do Priest: ativa quando o gestor de invocação manda este bot lançar (`ShouldCast(BotOwner.Id)`, `GClass96.cs:62-`) e decide `summon`/`goToPoint`.

- **Criação:** construtor chamado por (il-index): `GClass352::.ctor`
- **Métodos:**
  - `GClass96` (`GClass96.cs:7`): `public GClass96(BotOwner bot, int priority)`
  - `EndHoldPosition` (`GClass96.cs:29`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass96.cs:34`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass96.cs:39`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndSummon` (`GClass96.cs:44`): `public override AICoreActionEndStruct EndSummon()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass96.cs:53`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass96.cs:62`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass96.cs:71`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass97` — Priest invocador patrulha

`GClass97.cs`, 99 linhas, herda de `GClass95`. Declaração: `public class GClass97 : GClass95` (`GClass97.cs:7`), corpo até `:99`.

`SummoningPriestPatrol` (`Name()` `PriestPatrol`, 99 linhas, herda de `GClass95`). Patrulha de repouso do Priest do evento.

- **Criação:** construtor chamado por (il-index): `GClass352::.ctor`
- **Estado:**
  - `CustomNavigationPoint_0` (`GClass97.cs:24`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Nullable_1` (`GClass97.cs:27`): `public Vector3? Nullable_1;`
- **Métodos:**
  - `GClass97` (`GClass97.cs:29`): `public GClass97(BotOwner bot, int priority)`
  - `FindPoint` (`GClass97.cs:49`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass97.cs:71`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass97.cs:76`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass97.cs:81`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass97.cs:86`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class219` (aninhada em `GClass97`) — Fechamento do compilador

`GClass97.cs`, 99 linhas. Declaração: `public class Class219` (`GClass97.cs:11`), corpo até `:21`.

Classe de fechamento gerada pelo compilador: filtro estático em cache que aceita pontos ainda não avistados (`!point.IsSpotted`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass97/Class219::.cctor`
- **Estado:**
  - `class219_0` (`GClass97.cs:13`): `public static readonly Class219 class219_0 = new Class219();`
  - `func_0` (`GClass97.cs:15`): `public static Func<GroupPoint, bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass97.cs:17`): `public bool method_0(GroupPoint point)` — chamadores (il-index): `GClass97::FindPoint` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass98` — Infectado ataca (zumbi)

`GClass98.cs`, 292 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass98 : BaseLogicLayerSimpleAbstractClass` (`GClass98.cs:6`), corpo até `:292`.

`InfectedAttackLayer` (nome não literal, 292 linhas). Camada de ataque do zumbi: usa `EZombieMode` (`Slow`, `Fast`, `Shooting`) e as decisões `attackMoving`, `goToEnemyZigZag`, `runToEnemyZigZag`, `oneMeleeAttack`, `shootFromPlace`, `holdPosition`.

- **Criação:** construtor chamado por (il-index): `GClass324::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 < Time.time)` (`GClass98.cs:109`), `Float_3 = Time.time + GClass856.Random(1f, 3f);` (`GClass98.cs:111`), `if (BotOwner_0.Memory.LastEnemyTimeSeen > Time.time - 1f && Time.time > Float_8 + 10f)` (`GClass98.cs:162`), `if (Float_6 > 0f && Time.time - Float_7 > Float_6)` (`GClass98.cs:206`), `if (BotOwner_0.Memory.LastEnemyTimeSeen > Time.time - 1f && Time.time > Float_8 + 10f)` (`GClass98.cs:214`), `if (Float_2 > Time.time)` (`GClass98.cs:238`), `if (!(BotOwner_0.Memory.LastEnemyTimeSeen > Time.time - 20f))` (`GClass98.cs:264`), `return Float_11 > Time.time - 20f;` (`GClass98.cs:266`)
- **Estado:**
  - `Float_3` (`GClass98.cs:16`): `public float Float_3;`
  - `Float_4` (`GClass98.cs:19`): `public const float Float_4 = 4f;`
  - `EzombieMode_0` (`GClass98.cs:22`): `public EZombieMode EzombieMode_0 = EZombieMode.Fast;`
  - `Float_5` (`GClass98.cs:25`): `public float Float_5 = 1f;`
  - `Float_6` (`GClass98.cs:28`): `public float Float_6;`
  - `Float_7` (`GClass98.cs:31`): `public float Float_7;`
  - `Float_8` (`GClass98.cs:34`): `public float Float_8;`
  - `Float_9` (`GClass98.cs:37`): `public float Float_9;`
  - `Float_10` (`GClass98.cs:40`): `public const float Float_10 = 10f;`
  - `MIN_TALK_DELAY` (`GClass98.cs:42`): `public const float MIN_TALK_DELAY = 1f;`
  - `MAX_TALK_DELAY` (`GClass98.cs:44`): `public const float MAX_TALK_DELAY = 3f;`
  - `Float_11` (`GClass98.cs:47`): `public float Float_11;`
  - `CurrentZombieMode` (`GClass98.cs:49`): `public EZombieMode CurrentZombieMode => EzombieMode_0;`
- **Métodos:**
  - `GClass98` (`GClass98.cs:51`): `public GClass98(BotOwner bot, int priority)`
  - `ManualUpdate` (`GClass98.cs:106`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemyZigZag` (`GClass98.cs:117`): `public override AICoreActionEndStruct EndGoToEnemyZigZag()` — chamadores (il-index): **nenhum**
  - `SetZombieMode` (`GClass98.cs:155`): `public void SetZombieMode(EZombieMode mode)` — chamadores (il-index): `GClass324::.ctor`
  - `method_16` (`GClass98.cs:160`): `public void method_16()` — chamadores (il-index): `GClass98::EndAttackMoving`, `GClass98::EndGoToEnemyZigZag`, `GClass98::EndOneMeleeAttack`, `GClass98::EndRunToEnemyZigZag`, `GClass98::EndShootFromPlace`, `GClass98::method_13`, `GClass98::method_14`, `GClass98::method_15`
  - `EndRunToEnemyZigZag` (`GClass98.cs:169`): `public override AICoreActionEndStruct EndRunToEnemyZigZag()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass98.cs:188`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass98.cs:203`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass98.cs:222`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass98.cs:227`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass98.cs:232`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass98.cs:245`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `Call` (`GClass98.cs:255`): `public void Call()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass98.cs:260`): `public bool method_17()` — chamadores (il-index): `GClass98::ShallUseNow`
  - `ShallUseNow` (`GClass98.cs:273`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass98.cs:282`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `EZombieMode` (aninhada em `GClass98`) — Modos do zumbi

`GClass98.cs`, 292 linhas. Declaração: `public enum EZombieMode` (`GClass98.cs:8`), corpo até `:13`.

Enumeração com os três modos de zumbi: `Slow` (1), `Fast` e `Shooting` (`GClass98.cs`).

- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass99` — Infectado patrulha

`GClass99.cs`, 90 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass99 : BaseLogicLayerSimpleAbstractClass` (`GClass99.cs:6`), corpo até `:90`.

`InfectedPatrolLayer` (`Name()` `InfectedPatrol`, 90 linhas). Zumbi sem alvo: vai a um ponto de cobertura e segura posição.

- **Criação:** construtor chamado por (il-index): `GClass324::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 < Time.time)` (`GClass99.cs:46`), `Float_3 = Time.time + GClass856.Random(1f, 3f);` (`GClass99.cs:48`), `if (BotOwner_0.Memory.IsInCover && Time.time - BotOwner_0.Memory.ComeToCoverTime > BotOwner_0.GameEventsData.HalloweenGameEvent.HoldPeriod)` (`GClass99.cs:61`), `if (!BotOwner_0.Mover.HasPathAndNoComplete && Time.time - BotOwner_0.Mover.LastEndPathTime > BotOwner_0.GameEventsData.HalloweenGa …` (`GClass99.cs:74`)
- **Estado:**
  - `CustomNavigationPoint_0` (`GClass99.cs:9`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_3` (`GClass99.cs:12`): `public float Float_3;`
- **Métodos:**
  - `GClass99` (`GClass99.cs:14`): `public GClass99(BotOwner bot, int priority)`
  - `FindPoint` (`GClass99.cs:33`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass99.cs:43`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass99.cs:54`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass99.cs:59`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass99.cs:81`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass99.cs:86`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## 4. Respostas às perguntas do briefing

Sem briefing do Gemini. **(1) Há camada de zumbi relevante?** Sim: `GClass98`, `Class101`, `GClass99`, `GClass140`, `GClass85`, todas do cérebro `GClass324` (infectados, `ShortName` calculado em runtime; o `00a` o mostra como `None`). **(2) Alguma camada morta?** `Class102`. **(3) Código de desenvolvimento?** `GClass164`, `GClass165`, `GClass71`. **(4) Custo?** Nada relevante.

## 5. Divergências com os docs do repositório

nenhuma

## 6. Achados candidatos e hipóteses

1. ✅ `Class102.ShallUseNow` devolve `false` fixo (`Class102.cs:51`): camada morta. 2. ⚠️ HIPÓTESE: as classes-mãe `GClass95`, `GClass150`, `GClass51`, `GClass55`, `GClass81` ficam fora do bloco. 3. ❓ O comportamento em jogo dos infectados (Halloween) não foi testado.
