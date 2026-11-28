---
title: EFT núcleo — N13 — Camadas de bosses: Goons, Tagilla e Killa
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: catálogo enxuto (revisor Claude, aguardando validação)
executor: Claude (leitura e descrição por tipo; esqueleto por script)
---

# EFT núcleo — N13 — Camadas de bosses: Goons, Tagilla e Killa

> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.


## 1. Resumo

Quinze camadas de combate de três famílias de boss: **Goons** (Knight, BirdEye, BigPipe), **Tagilla** (normal, agressivo e seguidor) e **Killa** (normal e agressivo). Todas herdam de `BaseLogicLayerSimpleAbstractClass` (direto ou por `GClass62`/`GClass76`/`GClass157`) e devolvem as mesmas decisões que o PMC/Scav usa (`shootFromPlace`, `runToCover`, `holdPosition`, `heal`…), executadas pelos nós do N10. Nenhuma tem custo próprio relevante: o custo está nos subsistemas que elas consultam (N06). **O que importa para o Cortex:** (a) bosses ficam no vanilla: o Cortex só precisa não derrubar essas camadas (o BigBrain remove camadas por nome; os nomes são literais, ver tabela 00a); (b) alguns padrões úteis aparecem aqui, sobretudo a **lógica por contagem de inimigos próximos** do Killa (`KILLA_DITANCE_TO_BE_ENEMY_BOSS` 45 m, `KILLA_Y_DELTA_TO_BE_ENEMY_BOSS` 5 m) e o pedido de ajuda a Scavs do Tagilla (`CallForSavages`). **Achados:** 1. ✅ `GClass80` (Knight) inscreve `OnLayerChanged` no cérebro uma vez e nunca remove (`GClass80.cs:317`; o `Dispose` em `:1553-1559` remove os outros quatro eventos, não este), mas o publicador (o `BaseBrain` do próprio bot) morre junto: 🔶 sem vazamento. 2. ✅ `GClass160` (Tagilla Ambush) percorre **todos os `BotOwners` da raid** a cada 4 s por boss quando não há alvo principal (`GClass160.cs:48-61`): O(N) por boss, irrelevante (1 a 2 bosses). 3. ✅ `GClass47` e `GClass78` são camadas finas que só especializam a classe-mãe. 4. ✅ Nenhum alvo de patch Harmony conhecido (SAIN, ORBIT, ICM, UNTAR) está nesta lista.

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `GClass156` | só ciclo de vida ou nenhuma | — | A cada frame em que a camada ganha: `ShallUseNow` devolve `Memory.HaveEnemy`. Prioridade 50, só no cérebro `KillaAgro`. |
| `GClass159` | só ciclo de vida ou nenhuma | — | A cada frame em que ganha: `ShallUseNow` = `Memory.HaveEnemy`. Prioridade 50, cérebro `TagillaAgro`. |
| `GClass160` | só ciclo de vida ou nenhuma | — | `ShallUseNow` a cada frame; o laço sobre todos os bots só roda a cada 4 s (`Float_7 + 4f < Time.time`). Prioridade 60, cérebros `Tagilla` e `TagillaFollower`. |
| `GClass161` | só ciclo de vida ou nenhuma | — | A cada frame (chama `method_14()` toda vez antes de decidir). Prioridade 65, cérebro `TagillaFollower`. |
| `GClass162` | só ciclo de vida ou nenhuma | — | A cada frame em que ganha. `ShallUseNow` roda por frame e também dispara `CallForSavages` quando há inimigo e nenhum chefe. Prioridade 50, cérebros `Tagilla` e `TagillaFollower`. |
| `GClass163` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 9, cérebro `TagillaAgro`. |
| `GClass42` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 72, cérebros `Knight`, `BirdEye`, `BigPipe`. |
| `GClass43` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 70, cérebros `Knight`, `BirdEye`, `BigPipe`. |
| `GClass47` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 9, cérebro `KillaAgro`. |
| `GClass62` | `OnActivate` ← `GClass66::OnActivate`, `GClass67::OnActivate`; `ShallUseNow` ← `GClass67::ShallUseNow`; `EndHoldPosition` ← `GClass63::EndHoldPosition`, `GClass67::EndHoldPosition`; `method_20` ← `GClass63::EndShootFromPlace`, `GClass63::method_33`; `FindPoint` ← `GClass63::FindPoint`; `method_22` ← `GClass63::EndShootFromPlace`, `GClass63::method_33`; e mais 1 métodos | outro, camada | `ShallUseNow` = `GoalEnemy != null`, a cada frame. Prioridade 60 no `Killa`, 10 no evento `Prst event` e 100 (inativa no início) no `SectantWarrior`. |
| `GClass63` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 60, cérebro `BigPipe`. |
| `GClass77` | só ciclo de vida ou nenhuma | — | A cada frame. `ShallUseNow` = `HaveEnemy`. Prioridade 50 no `BirdEye` e 60 no `PrizrakSt` (evento). |
| `GClass78` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 55, cérebro `BirdEye`. |
| `GClass79` | só ciclo de vida ou nenhuma | — | `ShallUseNow` sempre `true`, a cada frame. Prioridade 0 (a mais baixa), cérebros `Knight`, `BirdEye`, `BigPipe`. |
| `GClass80` | `ForceRecalcShootPos` ← `BossKnightBrainClass::ForceRecalcShootPos` | outro | `ShallUseNow` a cada frame: ativa com inimigo e continua 8 s depois de perdê-lo (`Float_51 + 8f > Time.time`). Prioridade 62, cérebro `Knight`. |

## 3. Catálogo

## `GClass156` — Killa agressivo (luta próxima)

`GClass156.cs`, 459 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass156 : BaseLogicLayerSimpleAbstractClass` (`GClass156.cs:8`), corpo até `:459`.

`BossKillaAgroFightLayerClose` (`Name()` `KillaAgro`). Luta corpo a corpo do Killa em modo agressivo: prefere `dogFight` se há espaço, cura sozinho fora da vista do alvo, segura posição 5 s sem alvo e corre para o inimigo (`goToEnemy`) quando levou tiro. Usa uma lista `List<EnemyInfo>` própria e consulta `NavMesh.SamplePosition`/`CalculatePath` para escolher o ponto de aproximação (`GClass156.cs:413-417`).

- **Criação:** criada no construtor do cérebro (ver tabela 00a)
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Time.time - BotOwner_0.Memory.ComeToCoverTime > 5f))` (`GClass156.cs:120`), `if (!(Float_9 < Time.time))` (`GClass156.cs:171`), `flag = Time.time - goalEnemy.TimeLastSeen > 4f;` (`GClass156.cs:297`), `if (Float_2 < Time.time)` (`GClass156.cs:325`), `else if (BotOwner_0.Memory.IsInCover && Time.time - BotOwner_0.Memory.ComeToCoverTime > 5f)` (`GClass156.cs:331`), `return Float_5 + 7f > Time.time;` (`GClass156.cs:383`), `if (Time.time - BotOwner_0.Memory.LastEnemyTimeSeen > 20f)` (`GClass156.cs:430`)
  - Laços: `foreach (EnemyInfo item in List_0)` (`GClass156.cs:366`)
  - Física e navegação: `if (NavMesh.SamplePosition(BotOwner_0.Position + vector * 2f, out var hit, 5f, -1))` (`GClass156.cs:413`), `if (NavMesh.CalculatePath(position, BotOwner_0.Position, -1, path))` (`GClass156.cs:417`)
  - Alocações: `public List<EnemyInfo> List_0 = new List<EnemyInfo>();` (`GClass156.cs:20`)
- **Estado:**
  - `Float_3` (`GClass156.cs:11`): `public const float Float_3 = 20f;`
  - `Float_4` (`GClass156.cs:14`): `public const float Float_4 = 7f;`
  - `CustomNavigationPoint_0` (`GClass156.cs:17`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `List_0` (`GClass156.cs:20`): `public List<EnemyInfo> List_0 = new List<EnemyInfo>();`
  - `Bool_4` (`GClass156.cs:23`): `public bool Bool_4;`
  - `Gclass412_0` (`GClass156.cs:26`): `public GClass412 Gclass412_0;`
  - `Float_5` (`GClass156.cs:29`): `public float Float_5;`
  - `Int_1` (`GClass156.cs:32`): `public int Int_1;`
  - `Float_6` (`GClass156.cs:35`): `public float Float_6;`
  - `Float_7` (`GClass156.cs:38`): `public float Float_7;`
  - `Bool_5` (`GClass156.cs:41`): `public bool Bool_5;`
  - `Float_8` (`GClass156.cs:44`): `public float Float_8;`
  - `Float_9` (`GClass156.cs:47`): `public float Float_9;`
  - `Single_0` (`GClass156.cs:49`): `public float Single_0 => 15f;`
  - `Single_1` (`GClass156.cs:51`): `public float Single_1 => 30f;`
  - `BotGlobalsBossSettings_0` (`GClass156.cs:53`): `public BotGlobalsBossSettings BotGlobalsBossSettings_0 => BotOwner_0.Settings.FileSettings.Boss;`
- **Métodos:**
  - `GClass156` (`GClass156.cs:55`): `public GClass156(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass156.cs:60`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass156.cs:65`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass156.cs:142`): `public bool method_13()` — chamadores (il-index): `GClass156::GetDecision`
  - `method_14` (`GClass156.cs:156`): `public CoverSearchData method_14()` — chamadores (il-index): `GClass156::method_15`
  - `method_15` (`GClass156.cs:169`): `public void method_15()` — chamadores (il-index): `GClass156::GetDecision`
  - `FindPoint` (`GClass156.cs:200`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass156.cs:221`): `public override AICoreActionEndStruct EndRunToCover()` — chamado por despacho virtual (o il-index não resolve)
  - `EndRunToEnemy` (`GClass156.cs:239`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass156.cs:256`): `public override AICoreActionEndStruct EndDogFight()` — chamado por despacho virtual (o il-index não resolve)
  - `EndGoToCoverPoint` (`GClass156.cs:261`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamado por despacho virtual (o il-index não resolve)
  - `EndGoToEnemy` (`GClass156.cs:274`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass156.cs:287`): `public override AICoreActionEndStruct EndAttackMoving()` — chamado por despacho virtual (o il-index não resolve)
  - `EndHoldPosition` (`GClass156.cs:310`): `public override AICoreActionEndStruct EndHoldPosition()` — chamado por despacho virtual (o il-index não resolve)
  - `EndSuppressGrenade` (`GClass156.cs:342`): `public override AICoreActionEndStruct EndSuppressGrenade()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass156.cs:347`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass156.cs:352`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass156.cs:357`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass156.cs:362`): `public bool method_16()` — chamadores (il-index): `GClass156::method_20`
  - `method_17` (`GClass156.cs:377`): `public bool method_17(EnemyInfo enemy)` — chamadores (il-index): **nenhum**
  - `EndSearch` (`GClass156.cs:390`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass156.cs:428`): `public bool method_19()` — chamadores (il-index): `GClass156::EndGoToEnemy`, `GClass156::EndRunToEnemy`
  - `method_20` (`GClass156.cs:438`): `public bool method_20()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass159` — Tagilla agressivo (luta próxima)

`GClass159.cs`, 543 linhas, herda de `GClass157`. Declaração: `public class GClass159 : GClass157` (`GClass159.cs:8`), corpo até `:543`.

`BossTagillaAgroFightLayerClose` (`Name()` `TagillaAgro`), herda de `GClass157` (base das lógicas de luta do Tagilla). Chama Scavs em ajuda (`CallForHelp.CallForSavages`) quando quer, cura fora da vista, e alterna entre `attackMoving`, `oneMeleeAttack` (marreta) e tiro conforme a quantidade de inimigos (`method_13(...) >= 2`). ⚠️ HIPÓTESE: a árvore completa de decisão não foi lida linha a linha.

- **Criação:** construtor chamado por (il-index): `GClass318::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_12 = Time.time + 20f;` (`GClass159.cs:61`), `if ((goalEnemy == null || !goalEnemy.IsVisible) && BotOwner_0.Medecine.FirstAid.Have2Do && Float_12 < Time.time)` (`GClass159.cs:88`), `if (Float_11 < Time.time)` (`GClass159.cs:223`), `if (!goalEnemy.IsVisible && Time.time - goalEnemy.PersonalLastSeenTime > 4f)` (`GClass159.cs:297`), `if (!(Time.time - goalEnemy.PersonalLastSeenTime < Float_10) && !BotOwner_0.BotsGroup.BotGame.BotsController.EventsController.Bots …` (`GClass159.cs:311`), `flag = Time.time - goalEnemy.TimeLastSeen > 4f;` (`GClass159.cs:350`), `if (Float_2 < Time.time)` (`GClass159.cs:382`), `if (BotOwner_0.Brain.LastDecision != BotLogicDecision.oneMeleeAttack && (BotOwner_0.Memory.GoalEnemy.Distance > BotOwner_0.Setting …` (`GClass159.cs:445`), `return Float_7 + 7f > Time.time;` (`GClass159.cs:458`), `if (Time.time - BotOwner_0.Memory.LastEnemyTimeSeen > 20f)` (`GClass159.cs:514`)
  - Laços: `foreach (EnemyInfo item in List_1)` (`GClass159.cs:432`)
  - Física e navegação: `return !BotOwner_0.Memory.CurCustomCoverPoint.CanIHide(BotOwner_0.Covers.CarePositions(), 1.5f * GClass856.SqrDistance(BotOwner_0. …` (`GClass159.cs:469`), `if (NavMesh.SamplePosition(BotOwner_0.Position + vector * 2f, out var hit, 5f, -1))` (`GClass159.cs:497`), `if (NavMesh.CalculatePath(position, BotOwner_0.Position, -1, path))` (`GClass159.cs:501`)
  - Alocações: `public List<EnemyInfo> List_1 = new List<EnemyInfo>();` (`GClass159.cs:23`)
- **Estado:**
  - `Int_2` (`GClass159.cs:11`): `public const int Int_2 = 2;`
  - `Float_5` (`GClass159.cs:14`): `public const float Float_5 = 20f;`
  - `Float_6` (`GClass159.cs:17`): `public const float Float_6 = 7f;`
  - `CustomNavigationPoint_0` (`GClass159.cs:20`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `List_1` (`GClass159.cs:23`): `public List<EnemyInfo> List_1 = new List<EnemyInfo>();`
  - `Bool_5` (`GClass159.cs:26`): `public bool Bool_5;`
  - `Gclass412_0` (`GClass159.cs:29`): `public GClass412 Gclass412_0;`
  - `Float_7` (`GClass159.cs:32`): `public float Float_7;`
  - `Float_8` (`GClass159.cs:35`): `public float Float_8 = 20f;`
  - `Float_9` (`GClass159.cs:38`): `public float Float_9 = 28f;`
  - `Float_10` (`GClass159.cs:41`): `public float Float_10 = 10f;`
  - `Float_11` (`GClass159.cs:44`): `public float Float_11;`
  - `Float_12` (`GClass159.cs:47`): `public float Float_12;`
  - `BotGlobalsBossSettings_0` (`GClass159.cs:49`): `public BotGlobalsBossSettings BotGlobalsBossSettings_0 => BotOwner_0.Settings.FileSettings.Boss;`
- **Métodos:**
  - `GClass159` (`GClass159.cs:51`): `public GClass159(BotOwner bot, int priority)`
  - `EndHeal` (`GClass159.cs:56`): `public override AICoreActionEndStruct EndHeal()` — chamadores (il-index): **nenhum**
  - `EndRunToCoverZigZag` (`GClass159.cs:66`): `public override AICoreActionEndStruct EndRunToCoverZigZag()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass159.cs:71`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass159.cs:76`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass159.cs:185`): `public bool method_14(CustomNavigationPoint point)` — chamadores (il-index): `GClass159::GetDecision` ×2
  - `method_15` (`GClass159.cs:203`): `public bool method_15()` — chamadores (il-index): `GClass159::GetDecision`
  - `method_16` (`GClass159.cs:208`): `public CoverSearchData method_16()` — chamadores (il-index): `GClass159::method_17`
  - `method_17` (`GClass159.cs:221`): `public void method_17()` — chamadores (il-index): `GClass159::GetDecision`
  - `FindPoint` (`GClass159.cs:235`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass159.cs:256`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass159.cs:269`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass159.cs:282`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass159.cs:304`): `public bool method_18()` — chamadores (il-index): `GClass159::EndAttackMoving`, `GClass159::EndDogFight`, `GClass159::EndGoToEnemy`, `GClass159::EndHoldPosition`, `GClass159::EndRunToCover`, `GClass159::EndRunToEnemy`, `GClass159::EndShootFromCover`, `GClass159::EndShootFromPlace` e mais 1
  - `EndGoToCoverPoint` (`GClass159.cs:318`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass159.cs:327`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass159.cs:336`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass159.cs:363`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndSuppressGrenade` (`GClass159.cs:396`): `public override AICoreActionEndStruct EndSuppressGrenade()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass159.cs:401`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass159.cs:410`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass159.cs:419`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass159.cs:428`): `public bool method_19()` — chamadores (il-index): `GClass159::method_25`
  - `method_20` (`GClass159.cs:443`): `public bool method_20()` — chamadores (il-index): **nenhum**
  - `method_21` (`GClass159.cs:452`): `public bool method_21(EnemyInfo enemy)` — chamadores (il-index): `GClass159::method_20`
  - `method_22` (`GClass159.cs:465`): `public bool method_22()` — chamadores (il-index): **nenhum**
  - `EndSearch` (`GClass159.cs:474`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `method_24` (`GClass159.cs:512`): `public bool method_24()` — chamadores (il-index): **nenhum**
  - `method_25` (`GClass159.cs:522`): `public bool method_25()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass160` — Tagilla emboscada

`GClass160.cs`, 185 linhas, herda de `GClass157`. Declaração: `public class GClass160(BotOwner bot, int priority) : GClass157(bot, priority)` (`GClass160.cs:7`), corpo até `:185`.

`BossTagillaAmbushLayer` (`Name()` `TagillaAmbush`). Entra quando o Tagilla **não tem chefe** e há um alvo principal sem inimigo à vista (esperando em emboscada) ou algum outro bot com inimigo a mais de 100 m (dist² > 10000, `GClass160.cs:53`): copia esse inimigo para si (`EnemiesController.SetSameEnemy`). Em emboscada cura, usa cobertura e atira fumaça (`shootToSmoke`) se `SmokeGrenade.ShallShoot()`.

- **Criação:** construtor chamado por (il-index): `GClass319::.ctor`, `GClass334::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_9 = Time.time + 4f;` (`GClass160.cs:45`), `if (!(flag = BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !BotOwner_0.Memory.HaveEnemy && Time.time < Float_9) && Float_7 + 4f …` (`GClass160.cs:48`), `if (Float_8 < Time.time)` (`GClass160.cs:71`), `Float_8 = Time.time + 3f;` (`GClass160.cs:73`), `if (!BotOwner_0.Memory.AttackImmediately && BotOwner_0.Memory.LastEnemy != null && Time.time - BotOwner_0.Memory.LastEnemy.TimeLas …` (`GClass160.cs:113`)
  - Laços: `foreach (BotOwner botOwner in BotOwner_0.BotsController.Bots.BotOwners)` (`GClass160.cs:51`)
- **Estado:**
  - `Float_5` (`GClass160.cs:10`): `public const float Float_5 = 10000f;`
  - `Float_6` (`GClass160.cs:13`): `public const float Float_6 = 4f;`
  - `Float_7` (`GClass160.cs:16`): `public float Float_7;`
  - `Bool_5` (`GClass160.cs:19`): `public bool Bool_5;`
  - `Float_8` (`GClass160.cs:22`): `public float Float_8;`
  - `Float_9` (`GClass160.cs:25`): `public float Float_9 = float.MaxValue;`
- **Métodos:**
  - `Name` (`GClass160.cs:27`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass160.cs:32`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass160.cs:69`): `public void method_14()` — chamadores (il-index): `GClass160::ShallUseNow`
  - `method_15` (`GClass160.cs:81`): `public bool method_15()` — chamadores (il-index): `GClass160::ShallUseNow`
  - `FindPoint` (`GClass160.cs:124`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass160.cs:141`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass160.cs:155`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass160.cs:181`): `public void method_16(CustomNavigationPoint navigationPoint)` — chamadores (il-index): `GClass160::method_14` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass161` — Tagilla ajuda Killa

`GClass161.cs`, 919 linhas, herda de `GClass157`. Declaração: `public class GClass161 : GClass157` (`GClass161.cs:11`), corpo até `:919`.

`BossTagillaHelpsKillaLayer` (`Name()` `TagillaFollower`), 919 linhas, herda de `GClass157`. É o Tagilla como **seguidor do Killa**: só ativa se o chefe (`BotOwner_1`) existe e não morreu **e** o bot tem alvo; do contrário, volta para a arma principal se estava com a marreta. Usa o mesmo conjunto de decisões da `GClass162` (tiro, fumaça, supressão, `suppressGrenade`, corrida em zigue-zague até o inimigo, marreta), exceto `goToCoverPoint`, que só a `GClass162` usa (conferido por diferença das listas de `BotLogicDecision` dos dois arquivos).

- **Criação:** construtor chamado por (il-index): `GClass334::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `flag = Time.time - goalEnemy.TimeLastSeen > 4f;` (`GClass161.cs:419`), `float num2 = Time.time - goalEnemy.TimeLastSeenReal;` (`GClass161.cs:504`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass161.cs:549`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass161.cs:593`), `float num3 = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass161.cs:627`), `if (BotOwner_0.Brain.LastDecision != BotLogicDecision.oneMeleeAttack && (BotOwner_0.Memory.GoalEnemy.Distance > BotOwner_0.Setting …` (`GClass161.cs:773`), `return Float_14 + 7f > Time.time;` (`GClass161.cs:786`), `if (Float_15 + 3f > Time.time && !resetCache)` (`GClass161.cs:858`), `if (Time.time - BotOwner_0.Memory.LastEnemyTimeSeen > 20f)` (`GClass161.cs:890`)
  - Laços: `foreach (EnemyInfo item in List_1)` (`GClass161.cs:660`), `foreach (EnemyInfo item in List_1)` (`GClass161.cs:677`), `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`GClass161.cs:866`)
  - Física e navegação: `return !BotOwner_0.Memory.CurCustomCoverPoint.CanIHide(BotOwner_0.Covers.CarePositions(), 1.5f * GClass856.SqrDistance(BotOwner_0. …` (`GClass161.cs:797`), `if (NavMesh.SamplePosition(BotOwner_0.Position + vector * 2f, out var hit, 5f, -1))` (`GClass161.cs:842`), `if (NavMesh.CalculatePath(position, BotOwner_0.Position, -1, path))` (`GClass161.cs:846`)
  - Alocações: `public List<EnemyInfo> List_1 = new List<EnemyInfo>();` (`GClass161.cs:59`)
- **Estado:**
  - `BotOwner_1` (`GClass161.cs:35`): `public BotOwner BotOwner_1;`
  - `Int_2` (`GClass161.cs:38`): `public const int Int_2 = 3;`
  - `Float_5` (`GClass161.cs:41`): `public const float Float_5 = 7f;`
  - `Float_6` (`GClass161.cs:44`): `public const float Float_6 = 20f;`
  - `Bool_5` (`GClass161.cs:47`): `public bool Bool_5;`
  - `EtagillaBattleLogic_0` (`GClass161.cs:50`): `public GClass162.ETagillaBattleLogic EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Default;`
  - `Int_3` (`GClass161.cs:53`): `public int Int_3;`
  - `CustomNavigationPoint_0` (`GClass161.cs:56`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `List_1` (`GClass161.cs:59`): `public List<EnemyInfo> List_1 = new List<EnemyInfo>();`
  - `Bool_6` (`GClass161.cs:62`): `public bool Bool_6;`
  - `Float_7` (`GClass161.cs:65`): `public float Float_7;`
  - `Gclass528_0` (`GClass161.cs:68`): `public GClass528 Gclass528_0;`
  - `Gclass412_0` (`GClass161.cs:71`): `public GClass412 Gclass412_0;`
  - `Float_8` (`GClass161.cs:74`): `public float Float_8;`
  - `Vector3_0` (`GClass161.cs:77`): `public Vector3 Vector3_0;`
  - `Float_9` (`GClass161.cs:80`): `public float Float_9 = 999f;`
  - `Bool_7` (`GClass161.cs:83`): `public bool Bool_7;`
  - `Float_10` (`GClass161.cs:86`): `public float Float_10 = -1f;`
  - `Float_11` (`GClass161.cs:89`): `public float Float_11;`
  - `Bool_8` (`GClass161.cs:92`): `public bool Bool_8;`
  - `Float_12` (`GClass161.cs:95`): `public float Float_12;`
  - `Float_13` (`GClass161.cs:98`): `public float Float_13;`
  - `Bool_9` (`GClass161.cs:101`): `public bool Bool_9;`
  - `Float_14` (`GClass161.cs:104`): `public float Float_14;`
  - `Int_4` (`GClass161.cs:107`): `public int Int_4;`
  - `Float_15` (`GClass161.cs:110`): `public float Float_15;`
  - `Float_16` (`GClass161.cs:113`): `public const float Float_16 = 3f;`
  - `Bool_10` (`GClass161.cs:116`): `public bool Bool_10;`
  - `BotGlobalsBossSettings_0` (`GClass161.cs:118`): `public BotGlobalsBossSettings BotGlobalsBossSettings_0 => BotOwner_0.Settings.FileSettings.Boss;`
- **Métodos:**
  - `GClass161` (`GClass161.cs:120`): `public GClass161(BotOwner bot, int priority)`
  - `Name` (`GClass161.cs:126`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass161.cs:131`): `public void method_14()` — chamadores (il-index): `GClass161::ShallUseNow`
  - `ShallUseNow` (`GClass161.cs:139`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass161.cs:248`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `method_15` (`GClass161.cs:304`): `public bool method_15(ThrowWeapType grenadeType, out global::AICoreActionResultStruct<BotLogicDecision, GClass26> decision)` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass161.cs:316`): `public bool method_16(int closeEnemies)` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass161.cs:330`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass161.cs:344`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass161.cs:377`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass161.cs:386`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass161.cs:396`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass161.cs:405`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass161.cs:432`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass161.cs:455`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass161.cs:464`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass161.cs:473`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `method_20` (`GClass161.cs:577`): `public BotLogicDecision method_20()` — chamadores (il-index): `GClass161::method_19` ×2
  - `method_22` (`GClass161.cs:643`): `public BotLogicDecision method_22()` — chamadores (il-index): `GClass161::method_21`
  - `method_23` (`GClass161.cs:656`): `public bool method_23()` — chamadores (il-index): `GClass161::method_19`, `GClass161::method_21` ×2, `GClass161::method_34`
  - `method_25` (`GClass161.cs:725`): `public bool method_25(ShootPointClass shootPos, float dist, out CustomNavigationPoint pos)` — chamadores (il-index): `GClass161::method_24`
  - `method_27` (`GClass161.cs:771`): `public bool method_27()` — chamadores (il-index): `GClass161::InFightLogic`
  - `method_28` (`GClass161.cs:780`): `public bool method_28(EnemyInfo enemy)` — chamadores (il-index): `GClass161::method_27`
  - `method_29` (`GClass161.cs:793`): `public bool method_29()` — chamadores (il-index): **nenhum**
  - `method_32` (`GClass161.cs:856`): `public int method_32(out bool anywayAttack, bool resetCache = false)` — chamadores (il-index): `GClass161::EndOneMeleeAttack`, `GClass161::GetDecision`
  - `method_33` (`GClass161.cs:888`): `public bool method_33()` — chamadores (il-index): `GClass161::EndGoToEnemy`, `GClass161::EndRunToEnemy`
  - `method_34` (`GClass161.cs:898`): `public bool method_34()` — chamadores (il-index): `GClass161::EndRunToEnemy`
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

### `Class226` (aninhada em `GClass161`) — Fechamento do compilador

`GClass161.cs`, 919 linhas. Declaração: `public class Class226` (`GClass161.cs:14`), corpo até `:32`.

Classe de fechamento gerada pelo compilador para um laço que escolhe o ponto de cobertura mais próximo: captura a camada (`GClass161`), a distância limite `d`, o melhor ponto `p` e o flag `v`, e o método `method_0` guarda o ponto quando a distância ao quadrado até ele é menor que `d` (`GClass161.cs`, corpo curto). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass161::method_25`
- **Estado:**
  - `gclass161_0` (`GClass161.cs:16`): `public GClass161 gclass161_0;`
  - `d` (`GClass161.cs:18`): `public float d;`
  - `p` (`GClass161.cs:20`): `public CustomNavigationPoint p;`
  - `v` (`GClass161.cs:22`): `public bool v;`
- **Métodos:**
  - `method_0` (`GClass161.cs:24`): `public void method_0(CustomNavigationPoint point)` — chamadores (il-index): `GClass161::method_25` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass162` — Tagilla principal

`GClass162.cs`, 957 linhas, herda de `GClass157`. Declaração: `public class GClass162 : GClass157` (`GClass162.cs:10`), corpo até `:957`.

`BossTagillaMainLayer` (`Name()` `TagillaMain`), 957 linhas, herda de `GClass157`. Camada principal de luta do Tagilla (`ETagillaBattleLogic`: `Default`, `Ambush`…). Com inimigo à vista chama a lógica de combate (`InFightLogic`, da classe-mãe); sem inimigo, segura 5 s. Cura fora da vista do alvo e pede ajuda de Scavs (`CallForSavages`) a cada ciclo.

- **Criação:** construtor chamado por (il-index): `GClass319::.ctor`, `GClass334::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_21 = Time.time + 120f;` (`GClass162.cs:337`), `if (Float_21 < Time.time)` (`GClass162.cs:347`), `Float_20 = Time.time + 45f;` (`GClass162.cs:390`), `flag = Time.time - goalEnemy.TimeLastSeen > 4f;` (`GClass162.cs:451`), `float num2 = Time.time - goalEnemy.TimeLastSeenReal;` (`GClass162.cs:550`), `if (Float_11 < Time.time)` (`GClass162.cs:555`), `Float_11 = Time.time + 1f;` (`GClass162.cs:557`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass162.cs:599`), `BotLogicDecision runDecision = ((Float_20 < Time.time) ? BotLogicDecision.runToEnemyZigZag : BotLogicDecision.runToEnemy);` (`GClass162.cs:630`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass162.cs:645`), `float num3 = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass162.cs:685`), `if (BotOwner_0.Brain.LastDecision != BotLogicDecision.oneMeleeAttack && (BotOwner_0.Memory.GoalEnemy.Distance > BotOwner_0.Setting …` (`GClass162.cs:829`) e mais 2
  - Laços: `foreach (EnemyInfo item in List_0)` (`GClass162.cs:712`), `foreach (EnemyInfo item in List_0)` (`GClass162.cs:729`)
  - Física e navegação: `return !BotOwner_0.Memory.CurCustomCoverPoint.CanIHide(BotOwner_0.Covers.CarePositions(), 1.5f * GClass856.SqrDistance(BotOwner_0. …` (`GClass162.cs:853`), `if (NavMesh.SamplePosition(BotOwner_0.Position + vector * 2f, out var hit, 5f, -1))` (`GClass162.cs:912`), `if (NavMesh.CalculatePath(position, BotOwner_0.Position, -1, path))` (`GClass162.cs:916`)
- **Estado:**
  - `Float_5` (`GClass162.cs:41`): `public const float Float_5 = 0.35f;`
  - `Int_2` (`GClass162.cs:44`): `public const int Int_2 = 3;`
  - `Float_6` (`GClass162.cs:47`): `public const float Float_6 = 20f;`
  - `Float_7` (`GClass162.cs:50`): `public const float Float_7 = 0.1f;`
  - `Float_8` (`GClass162.cs:53`): `public const float Float_8 = 5f;`
  - `Float_9` (`GClass162.cs:56`): `public const float Float_9 = 10f;`
  - `Float_10` (`GClass162.cs:59`): `public const float Float_10 = 7f;`
  - `Bool_5` (`GClass162.cs:62`): `public bool Bool_5;`
  - `EtagillaBattleLogic_0` (`GClass162.cs:65`): `public ETagillaBattleLogic EtagillaBattleLogic_0 = ETagillaBattleLogic.Ambush;`
  - `Int_3` (`GClass162.cs:68`): `public int Int_3;`
  - `CustomNavigationPoint_0` (`GClass162.cs:71`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Bool_6` (`GClass162.cs:74`): `public bool Bool_6;`
  - `Float_11` (`GClass162.cs:77`): `public float Float_11;`
  - `Float_12` (`GClass162.cs:80`): `public float Float_12;`
  - `Gclass528_0` (`GClass162.cs:83`): `public GClass528 Gclass528_0;`
  - `Gclass412_0` (`GClass162.cs:86`): `public GClass412 Gclass412_0;`
  - `Float_13` (`GClass162.cs:89`): `public float Float_13;`
  - `Vector3_0` (`GClass162.cs:92`): `public Vector3 Vector3_0;`
  - `Float_14` (`GClass162.cs:95`): `public float Float_14 = 999f;`
  - `Bool_7` (`GClass162.cs:98`): `public bool Bool_7;`
  - `Float_15` (`GClass162.cs:101`): `public float Float_15 = -1f;`
  - `Float_16` (`GClass162.cs:104`): `public float Float_16;`
  - `Bool_8` (`GClass162.cs:107`): `public bool Bool_8;`
  - `Float_17` (`GClass162.cs:110`): `public float Float_17;`
  - `Float_18` (`GClass162.cs:113`): `public float Float_18;`
  - `Bool_9` (`GClass162.cs:116`): `public bool Bool_9;`
  - `Float_19` (`GClass162.cs:119`): `public float Float_19;`
  - `Float_20` (`GClass162.cs:122`): `public float Float_20;`
  - `Float_21` (`GClass162.cs:125`): `public float Float_21;`
  - `BotGlobalsBossSettings_0` (`GClass162.cs:127`): `public BotGlobalsBossSettings BotGlobalsBossSettings_0 => BotOwner_0.Settings.FileSettings.Boss;`
- **Métodos:**
  - `GClass162` (`GClass162.cs:129`): `public GClass162(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass162.cs:135`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass162.cs:162`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass162.cs:276`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass162.cs:332`): `public bool method_14(ThrowWeapType grenadeType, out global::AICoreActionResultStruct<BotLogicDecision, GClass26> decision)` — chamadores (il-index): `GClass162::GetDecision`
  - `method_15` (`GClass162.cs:345`): `public bool method_15(int closeEnemies)` — chamadores (il-index): `GClass162::GetDecision`
  - `EndRunToCover` (`GClass162.cs:363`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass162.cs:376`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass162.cs:410`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass162.cs:419`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass162.cs:428`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass162.cs:437`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass162.cs:464`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndSuppressGrenade` (`GClass162.cs:492`): `public override AICoreActionEndStruct EndSuppressGrenade()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass162.cs:497`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass162.cs:506`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass162.cs:515`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass162.cs:628`): `public BotLogicDecision method_19()` — chamadores (il-index): `GClass162::method_18` ×2
  - `method_21` (`GClass162.cs:695`): `public BotLogicDecision method_21()` — chamadores (il-index): `GClass162::method_20`
  - `method_22` (`GClass162.cs:708`): `public bool method_22()` — chamadores (il-index): `GClass162::method_18`, `GClass162::method_20` ×2, `GClass162::method_32`
  - `method_24` (`GClass162.cs:781`): `public bool method_24(ShootPointClass shootPos, float dist, out CustomNavigationPoint pos)` — chamadores (il-index): `GClass162::method_23`
  - `method_26` (`GClass162.cs:827`): `public bool method_26()` — chamadores (il-index): `GClass162::InFightLogic`
  - `method_27` (`GClass162.cs:836`): `public bool method_27(EnemyInfo enemy)` — chamadores (il-index): `GClass162::method_26`
  - `method_28` (`GClass162.cs:849`): `public bool method_28()` — chamadores (il-index): **nenhum**
  - `EndSearch` (`GClass162.cs:889`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `method_31` (`GClass162.cs:926`): `public bool method_31()` — chamadores (il-index): `GClass162::EndGoToEnemy`, `GClass162::EndRunToEnemy`
  - `method_32` (`GClass162.cs:936`): `public bool method_32()` — chamadores (il-index): `GClass162::EndRunToEnemy`
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

### `ETagillaBattleLogic` (aninhada em `GClass162`) — Modos de luta do Tagilla

`GClass162.cs`, 957 linhas. Declaração: `public enum ETagillaBattleLogic` (`GClass162.cs:12`), corpo até `:17`.

Enumeração com três modos de luta do Tagilla: `Ambush` (1), `Default` e `MeleeAssault` (`GClass162.cs:12-17`). A camada troca o modo conforme há inimigo, chefe ou aproximação com a marreta.

- **Para o Cortex:** ficar no vanilla (boss)

### `Class227` (aninhada em `GClass162`) — Fechamento do compilador

`GClass162.cs`, 957 linhas. Declaração: `public class Class227` (`GClass162.cs:20`), corpo até `:38`.

Classe de fechamento gerada pelo compilador para um laço que escolhe o ponto de cobertura mais próximo: captura a camada (`GClass162`), a distância limite `d`, o melhor ponto `p` e o flag `v`, e o método `method_0` guarda o ponto quando a distância ao quadrado até ele é menor que `d` (`GClass162.cs`, corpo curto). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass162::method_24`
- **Estado:**
  - `gclass162_0` (`GClass162.cs:22`): `public GClass162 gclass162_0;`
  - `d` (`GClass162.cs:24`): `public float d;`
  - `p` (`GClass162.cs:26`): `public CustomNavigationPoint p;`
  - `v` (`GClass162.cs:28`): `public bool v;`
- **Métodos:**
  - `method_0` (`GClass162.cs:30`): `public void method_0(CustomNavigationPoint point)` — chamadores (il-index): `GClass162::method_24` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass163` — Tagilla busca (agressivo)

`GClass163.cs`, 130 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass163 : BaseLogicLayerSimpleAbstractClass` (`GClass163.cs:5`), corpo até `:130`.

`TagillaSearchLayer` (`Name()` `ATag search`). Camada de busca de baixa prioridade do Tagilla agressivo: entra se há alvo principal ou se há inimigo "perseguível" dentro do raio possível do `PriorityAxeTarget`; se não precisa curar, decide `search`; se precisa, corre ao abrigo e cura.

- **Criação:** construtor chamado por (il-index): `GClass318::.ctor`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.Memory.GoalTarget.OnGoalTargetChange += method_14;` (`GClass163.cs:13`), `BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted += method_13;` (`GClass163.cs:14`), `BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted -= method_13;` (`GClass163.cs:126`), `BotOwner_0.Memory.GoalTarget.OnGoalTargetChange -= method_14;` (`GClass163.cs:127`)
- **Estado:**
  - `Float_3` (`GClass163.cs:8`): `public const float Float_3 = 3f;`
- **Métodos:**
  - `GClass163` (`GClass163.cs:10`): `public GClass163(BotOwner bot, int priority)`
  - `method_13` (`GClass163.cs:17`): `public void method_13()` — chamadores (il-index): `GClass163::.ctor` (ponteiro), `GClass163::Dispose` (ponteiro)
  - `method_14` (`GClass163.cs:26`): `public void method_14(PlaceForCheck prev, PlaceForCheck next)` — chamadores (il-index): `GClass163::.ctor` (ponteiro), `GClass163::Dispose` (ponteiro)
  - `Name` (`GClass163.cs:35`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass163.cs:57`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndHeal` (`GClass163.cs:70`): `public override AICoreActionEndStruct EndHeal()` — chamadores (il-index): **nenhum**
  - `EndSearch` (`GClass163.cs:84`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `EndShootToSmoke` (`GClass163.cs:89`): `public override AICoreActionEndStruct EndShootToSmoke()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass163.cs:98`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass163.cs:103`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass163.cs:124`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass42` — Goons assaltam prédio

`GClass42.cs`, 81 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass42 : BaseLogicLayerSimpleAbstractClass` (`GClass42.cs:4`), corpo até `:81`.

`AssaultBuildingLayer` (`Name()` `Assault Building`, 81 linhas). Ativa só quando o grupo está em modo de assalto a prédio (`AssaultBuildingData.IsActive`), há inimigo e o inimigo está **dentro de uma construção** (`AIData.EnvironmentId > 0`): atira de onde está se enxerga e pode atirar; senão corre até ele.

- **Criação:** construtor chamado por (il-index): `BossKnightBrainClass::.ctor`, `GClass329::.ctor`, `GClass330::.ctor`
- **Métodos:**
  - `ShallUseNow` (`GClass42.cs:16`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass42.cs:33`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass42.cs:43`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass42.cs:52`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass42.cs:57`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass42.cs:62`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass42.cs:72`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `GClass42` (`GClass42.cs:77`): `public GClass42(BotOwner bot, int priority)`
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass43` — Goons controlam prédio

`GClass43.cs`, 310 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass43 : BaseLogicLayerSimpleAbstractClass` (`GClass43.cs:6`), corpo até `:310`.

`ControlBuildingLayer` (`Name()` `Enemy Building`, 310 linhas). Ativa quando o inimigo atual ou o último está dentro de um prédio e foi visto há pouco: segura posição em cobertura (`holdPosition`, 5 s por rodada), atira se tem visão e corre ao abrigo se está exposto. É a contraparte defensiva da `GClass42`.

- **Criação:** construtor chamado por (il-index): `BossKnightBrainClass::.ctor`, `GClass329::.ctor`, `GClass330::.ctor`, `GClass44::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (BotOwner_0.Memory.HaveEnemy && BotOwner_0.Memory.GoalEnemy.Person.AIData.EnvironmentId > 0 && Time.time - BotOwner_0.Memory.Go …` (`GClass43.cs:106`), `if (BotOwner_0.Memory.LastEnemy != null && BotOwner_0.Memory.LastEnemy.Person.AIData.EnvironmentId > 0 && Time.time - BotOwner_0.M …` (`GClass43.cs:110`), `if (Time.time - BotOwner_0.Memory.ComeToCoverTime > 25f && method_16())` (`GClass43.cs:153`), `if (Float_4 > Time.time)` (`GClass43.cs:226`), `Float_4 = Time.time + 5f;` (`GClass43.cs:230`), `Float_4 = Time.time + 25f;` (`GClass43.cs:239`), `if (Float_3 > Time.time)` (`GClass43.cs:280`), `Float_3 = Time.time + 2f;` (`GClass43.cs:284`)
- **Estado:**
  - `PERIOD_NO_VISION` (`GClass43.cs:8`): `public const float PERIOD_NO_VISION = 1f;`
  - `WAIT_PERIOD_SEC` (`GClass43.cs:10`): `public const float WAIT_PERIOD_SEC = 900f;`
  - `Bool_4` (`GClass43.cs:13`): `public const bool Bool_4 = true;`
  - `Float_3` (`GClass43.cs:16`): `public float Float_3;`
  - `Float_4` (`GClass43.cs:19`): `public float Float_4;`
- **Métodos:**
  - `GClass43` (`GClass43.cs:53`): `public GClass43(BotOwner bot, int priority)`
  - `FindPoint` (`GClass43.cs:85`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass43.cs:104`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass43.cs:117`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass43.cs:122`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndSuppressGrenade` (`GClass43.cs:132`): `public override AICoreActionEndStruct EndSuppressGrenade()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass43.cs:137`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass43.cs:144`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass43.cs:149`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass43.cs:187`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass43.cs:192`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass43.cs:197`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass43.cs:202`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemyZigZag` (`GClass43.cs:219`): `public override AICoreActionEndStruct EndRunToEnemyZigZag()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass43.cs:224`): `public void method_13()` — chamadores (il-index): `GClass43::ManualUpdate`
  - `method_14` (`GClass43.cs:244`): `public CoverSearchData method_14()` — chamadores (il-index): `GClass43::FindPoint`, `GClass43::method_16`
  - `method_15` (`GClass43.cs:273`): `public bool method_15(GroupPoint point)` — chamadores (il-index): `GClass43::FindPoint` (ponteiro)
  - `method_16` (`GClass43.cs:278`): `public bool method_16()` — chamadores (il-index): `GClass43::EndHoldPosition`, `GClass43::method_17`
  - `method_17` (`GClass43.cs:299`): `public bool method_17()` — chamadores (il-index): `GClass43::GetDecision`
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass47` — Killa agressivo busca

`GClass47.cs`, 19 linhas, herda de `GClass46`. Declaração: `public class GClass47 : GClass46` (`GClass47.cs:4`), corpo até `:19`.

`BossKillaAgroSearchLayer` (`Name()` `Simple Target`, 19 linhas, herda de `GClass46`, a `AssaultTargetLayer` do PMC/Scav). Só restringe a ativação da classe-mãe a quando existe `Memory.LastEnemy`.

- **Criação:** construtor chamado por (il-index): `GClass315::.ctor`
- **Métodos:**
  - `GClass47` (`GClass47.cs:6`): `public GClass47(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass47.cs:11`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass62` — Killa lógica de luta

`GClass62.cs`, 704 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass62 : BaseLogicLayerSimpleAbstractClass` (`GClass62.cs:11`), corpo até `:704`.

`BossKillaLayer` (`Name()` `Kill logic`, 704 linhas). Camada principal do Killa. A cada decisão percorre `EnemiesController.EnemyInfos` e conta os inimigos a menos de `KILLA_DITANCE_TO_BE_ENEMY_BOSS` (45 m) e com diferença de altura menor que `KILLA_Y_DELTA_TO_BE_ENEMY_BOSS` (5 m); se algum está a menos de `KILLA_ONE_IS_CLOSE`, muda o comportamento. Reusa uma lista `List_0` (limpa a cada chamada, sem alocar). É a **classe-mãe** de `GClass63` (BigPipe) e é chamada por `GClass66`/`GClass67` (seguidores do Killa).

- **Criação:** construtor chamado por (il-index): `BaseBrain::method_5`, `GClass342::.ctor`, `GClass352::.ctor`, `GClass360::.ctor`, `GClass63::.ctor`, `GClass64::.ctor`, `GClass65::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `flag = Time.time - goalEnemy.TimeLastSeen > 4f;` (`GClass62.cs:209`), `return Time.time - Float_3 < BotOwner_0.Settings.FileSettings.Boss.KILLA_CONTUTION_TIME;` (`GClass62.cs:281`), `float num = Time.time - goalEnemy.TimeLastSeenReal;` (`GClass62.cs:385`), `if (!(Float_5 < Time.time))` (`GClass62.cs:412`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass62.cs:459`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass62.cs:521`), `float num3 = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass62.cs:561`), `if (Float_6 > Time.time)` (`GClass62.cs:601`), `Float_6 = Time.time + 1f;` (`GClass62.cs:606`)
  - Inscrições em evento: `BotOwner_0.GetPlayer.GetPlayer.BeingHitAction += method_15;` (`GClass62.cs:84`), `BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowStart += method_13;` (`GClass62.cs:87`), `BotOwner_0.SuppressGrenade.OnSupressComplete += method_14;` (`GClass62.cs:91`), `BotOwner_0.GetPlayer.GetPlayer.BeingHitAction -= method_15;` (`GClass62.cs:700`), `BotOwner_0.SuppressGrenade.OnSupressComplete -= method_14;` (`GClass62.cs:701`), `BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowStart -= method_13;` (`GClass62.cs:702`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`GClass62.cs:111`), `foreach (EnemyInfo item in List_0)` (`GClass62.cs:635`), `foreach (EnemyInfo item in List_0)` (`GClass62.cs:687`)
  - Física e navegação: `if (NavMesh.SamplePosition(BotOwner_0.Position + vector * 2f, out var hit, 5f, -1))` (`GClass62.cs:323`), `if (NavMesh.CalculatePath(position, BotOwner_0.Position, -1, path))` (`GClass62.cs:327`)
  - Alocações: `public List<EnemyInfo> List_0 = new List<EnemyInfo>();` (`GClass62.cs:44`)
- **Estado:**
  - `Int_1` (`GClass62.cs:35`): `public int Int_1;`
  - `Float_3` (`GClass62.cs:38`): `public float Float_3;`
  - `CustomNavigationPoint_0` (`GClass62.cs:41`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `List_0` (`GClass62.cs:44`): `public List<EnemyInfo> List_0 = new List<EnemyInfo>();`
  - `Float_4` (`GClass62.cs:47`): `public float Float_4;`
  - `Float_5` (`GClass62.cs:50`): `public float Float_5;`
  - `Gclass528_0` (`GClass62.cs:53`): `public GClass528 Gclass528_0;`
  - `Gclass412_0` (`GClass62.cs:56`): `public GClass412 Gclass412_0;`
  - `Vector3_0` (`GClass62.cs:59`): `public Vector3 Vector3_0;`
  - `Float_6` (`GClass62.cs:62`): `public float Float_6;`
- **Métodos:**
  - `GClass62` (`GClass62.cs:64`): `public GClass62([NotNull] BotOwner owner, int priority)`
  - `method_13` (`GClass62.cs:71`): `public void method_13()` — chamadores (il-index): `GClass62::Dispose` (ponteiro), `GClass62::OnActivate` (ponteiro)
  - `OnActivate` (`GClass62.cs:82`): `public override void OnActivate()` — chamadores (il-index): `GClass66::OnActivate`, `GClass67::OnActivate`
  - `ShallUseNow` (`GClass62.cs:146`): `public override bool ShallUseNow()` — chamadores (il-index): `GClass67::ShallUseNow`
  - `Name` (`GClass62.cs:151`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass62.cs:156`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass62.cs:165`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass62.cs:194`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass62.cs:203`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass62.cs:226`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): `GClass63::EndHoldPosition`, `GClass67::EndHoldPosition`
  - `method_14` (`GClass62.cs:245`): `public void method_14(BotSuppressGrenade obj)` — chamadores (il-index): `GClass62::Dispose` (ponteiro), `GClass62::OnActivate` (ponteiro)
  - `method_15` (`GClass62.cs:249`): `public void method_15(DamageInfoStruct damageInfo, EBodyPart bodyPart, float damageReducedByArmor)` — chamadores (il-index): `GClass62::Dispose` (ponteiro), `GClass62::OnActivate` (ponteiro)
  - `method_16` (`GClass62.cs:257`): `public bool method_16()` — chamadores (il-index): `GClass62::EndRunToEnemy`
  - `method_17` (`GClass62.cs:279`): `public bool method_17()` — chamadores (il-index): `GClass62::EndDogFight`, `GClass62::EndRunToCover`, `GClass62::EndRunToEnemy`, `GClass62::method_21`
  - `method_20` (`GClass62.cs:341`): `public CoverSearchData method_20()` — chamadores (il-index): `GClass62::method_21`, `GClass63::EndShootFromPlace`, `GClass63::method_33`
  - `FindPoint` (`GClass62.cs:354`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): `GClass63::FindPoint`
  - `method_22` (`GClass62.cs:410`): `public void method_22(CoverSearchData coverData, ShootPointClass posibleTarget)` — chamadores (il-index): `GClass62::method_21`, `GClass63::EndShootFromPlace`, `GClass63::method_33`
  - `method_25` (`GClass62.cs:492`): `public BotLogicDecision method_25()` — chamadores (il-index): `GClass62::method_24` ×2
  - `method_26` (`GClass62.cs:497`): `public BotLogicDecision method_26()` — chamadores (il-index): `GClass62::method_27`
  - `method_29` (`GClass62.cs:599`): `public bool method_29(ShootPointClass shootPos, float dist, out CustomNavigationPoint pos)` — chamadores (il-index): `GClass62::method_30`
  - `method_31` (`GClass62.cs:683`): `public bool method_31()` — chamadores (il-index): `GClass62::method_16`, `GClass62::method_24`, `GClass62::method_27` ×2
  - `Dispose` (`GClass62.cs:698`): `public override void Dispose()` — chamadores (il-index): `GClass66::Dispose`, `GClass67::Dispose`
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

### `Class213` (aninhada em `GClass62`) — Fechamento do compilador

`GClass62.cs`, 704 linhas. Declaração: `public class Class213` (`GClass62.cs:14`), corpo até `:32`.

Classe de fechamento gerada pelo compilador para um laço que escolhe o ponto de cobertura mais próximo: captura a camada (`GClass62`), a distância limite `d`, o melhor ponto `p` e o flag `v`, e o método `method_0` guarda o ponto quando a distância ao quadrado até ele é menor que `d` (`GClass62.cs`, corpo curto). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass62::method_29`
- **Estado:**
  - `gclass62_0` (`GClass62.cs:16`): `public GClass62 gclass62_0;`
  - `d` (`GClass62.cs:18`): `public float d;`
  - `p` (`GClass62.cs:20`): `public CustomNavigationPoint p;`
  - `v` (`GClass62.cs:22`): `public bool v;`
- **Métodos:**
  - `method_0` (`GClass62.cs:24`): `public void method_0(CustomNavigationPoint point)` — chamadores (il-index): `GClass62::method_29` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass63` — BigPipe luta

`GClass63.cs`, 302 linhas, herda de `GClass62`. Declaração: `public class GClass63 : GClass62` (`GClass63.cs:12`), corpo até `:302`.

`BigPipeFightLayer` (`Name()` `Kill logic`, herda de `GClass62`, 302 linhas). Reaproveita a lógica do Killa e acrescenta **supressão de granada**: quando a lista `List_1` tem pontos, chama `SuppressShoot.InitToPoints` e emite `ArtilleryStart` no `BotEventHandler` (aviso de artilharia aos outros bots) antes de decidir `suppressFire` (`GClass63.cs:55-65`), com intervalo de 60 s.

- **Criação:** construtor chamado por (il-index): `GClass329::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_11 = Time.time + 60f;` (`GClass63.cs:63`), `if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal < 2f)` (`GClass63.cs:156`), `if (!(Time.time - Float_13 < 20f) && sqrMagnitude >= 4f)` (`GClass63.cs:186`), `float num = Time.time - goalEnemy.TimeLastSeenReal;` (`GClass63.cs:197`), `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass63.cs:223`), `if (!goalEnemy.IsVisible && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 30f)` (`GClass63.cs:234`), `if (Float_11 > Time.time)` (`GClass63.cs:276`), `Float_11 = Time.time + 10f;` (`GClass63.cs:280`)
  - Laços: `foreach (Vector3 item in List_1)` (`GClass63.cs:59`), `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`GClass63.cs:287`)
  - Física e navegação: `if (NavMesh.CalculatePath(BotOwner_0.Position, goalEnemy.CurrPosition, -1, NavMeshPath_0))` (`GClass63.cs:177`), `float num = GClass371.CalculatePathLength(NavMeshPath_0);` (`GClass63.cs:179`)
  - Alocações: `public List<Vector3> List_1 = new List<Vector3>();` (`GClass63.cs:30`), `BotOwner_0.SuppressShoot.InitToPoints(List_1.ToList());` (`GClass63.cs:57`)
- **Estado:**
  - `Float_7` (`GClass63.cs:15`): `public const float Float_7 = 4f;`
  - `Float_8` (`GClass63.cs:18`): `public const float Float_8 = 60f;`
  - `Float_9` (`GClass63.cs:21`): `public const float Float_9 = 10f;`
  - `Float_10` (`GClass63.cs:24`): `public const float Float_10 = 10f;`
  - `Gclass466_0` (`GClass63.cs:27`): `public GClass466 Gclass466_0;`
  - `List_1` (`GClass63.cs:30`): `public List<Vector3> List_1 = new List<Vector3>();`
  - `NavMeshPath_0` (`GClass63.cs:33`): `public NavMeshPath NavMeshPath_0;`
  - `Float_11` (`GClass63.cs:36`): `public float Float_11;`
  - `Float_12` (`GClass63.cs:39`): `public float Float_12 = -10f;`
  - `Float_13` (`GClass63.cs:42`): `public float Float_13;`
  - `Vector3_1` (`GClass63.cs:45`): `public Vector3 Vector3_1;`
- **Métodos:**
  - `GClass63` (`GClass63.cs:47`): `public GClass63([NotNull] BotOwner owner, int priority)`
  - `FindPoint` (`GClass63.cs:93`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass63.cs:102`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass63.cs:112`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndSuppressFire` (`GClass63.cs:140`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass63.cs:149`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass63.cs:164`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `method_32` (`GClass63.cs:173`): `public BotLogicDecision method_32()` — chamadores (il-index): `GClass63::method_34` ×2
  - `EndGoToCoverPoint` (`GClass63.cs:261`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `method_35` (`GClass63.cs:266`): `public BotLogicDecision method_35(EnemyInfo enemy)` — chamadores (il-index): `GClass63::method_32`
  - `method_36` (`GClass63.cs:274`): `public bool method_36()` — chamadores (il-index): `GClass63::EndHoldPosition`, `GClass63::EndShootFromCover`
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass77` — BirdEye luta

`GClass77.cs`, 331 linhas, herda de `GClass76`. Declaração: `public class GClass77 : GClass76` (`GClass77.cs:6`), corpo até `:331`.

`BirdEyeFightLayer` (nome não literal, herda de `GClass76`, 331 linhas). Luta do atirador BirdEye: primeiro tenta a lógica de combate comum, depois `dogFight`, cura, e conforme o último avistamento (menos de 10 s) atira do lugar, atira da cobertura (`shootFromCover`) ou corre ao inimigo.

- **Criação:** construtor chamado por (il-index): `GClass330::.ctor`, `GClass363::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `float num = Time.time - BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal;` (`GClass77.cs:64`), `if (Float_6 > Time.time)` (`GClass77.cs:117`), `float num2 = Time.time - botOwner.ShootData.LastTriggerPressd;` (`GClass77.cs:154`), `Float_5 = Time.time + 15f;` (`GClass77.cs:168`), `if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 10f)` (`GClass77.cs:187`), `if (Float_7 < Time.time)` (`GClass77.cs:216`), `Float_7 = Time.time + 10f;` (`GClass77.cs:218`), `if (Time.time - BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal < 30f)` (`GClass77.cs:261`), `if (Float_8 > Time.time)` (`GClass77.cs:274`), `if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 10f)` (`GClass77.cs:279`), `Float_8 = Time.time + 1f;` (`GClass77.cs:288`)
  - Inscrições em evento: `BotOwner_0.BotsGroup.OnMemberRemove += method_18;` (`GClass77.cs:42`), `BotOwner_0.BotsGroup.OnMemberRemove -= method_18;` (`GClass77.cs:328`)
  - Laços: `for (int i = 0; i < BotOwner_0.BotsGroup.MembersCount; i++)` (`GClass77.cs:149`), `for (int i = 0; i < BotOwner_0.BotsGroup.MembersCount; i++)` (`GClass77.cs:290`)
- **Estado:**
  - `String_0` (`GClass77.cs:9`): `public const string String_0 = "BirdEyeAgro";`
  - `String_1` (`GClass77.cs:12`): `public const string String_1 = "BirdEyeFight";`
  - `Gclass483_0` (`GClass77.cs:15`): `public GClass483 Gclass483_0;`
  - `Float_7` (`GClass77.cs:18`): `public float Float_7;`
  - `String_2` (`GClass77.cs:21`): `public string String_2;`
  - `Float_8` (`GClass77.cs:24`): `public float Float_8;`
  - `Bool_4` (`GClass77.cs:27`): `public bool Bool_4;`
- **Métodos:**
  - `GClass77` (`GClass77.cs:29`): `public GClass77(BotOwner bot, int priority, int preferAttackDist = -1, int minStackDist = -1)`
  - `ShallUseNow` (`GClass77.cs:95`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass77.cs:100`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass77.cs:105`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass77.cs:115`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass77.cs:142`): `public bool method_17()` — chamadores (il-index): `GClass77::EndShootFromPlace`, `GClass77::GetDecision`
  - `EndRunToEnemy` (`GClass77.cs:164`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass77.cs:174`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass77.cs:179`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass77.cs:184`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `GetShootPoint` (`GClass77.cs:232`): `public override ShootPointClass GetShootPoint()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass77.cs:237`): `public void method_18(BotOwner obj)` — chamadores (il-index): `GClass77::.ctor` (ponteiro), `GClass77::Dispose` (ponteiro)
  - `method_19` (`GClass77.cs:245`): `public AICoreActionEndStruct method_19()` — chamadores (il-index): `GClass77::EndGoToPoint`
  - `method_20` (`GClass77.cs:259`): `public bool method_20()` — chamadores (il-index): `GClass77::EndHoldPosition`, `GClass77::GetDecision`
  - `method_21` (`GClass77.cs:272`): `public void method_21()` — chamadores (il-index): `GClass77::EndHoldPosition`, `GClass77::GetDecision`
  - `method_22` (`GClass77.cs:310`): `public void method_22(bool val)` — chamadores (il-index): `GClass77::method_18`, `GClass77::method_21`
  - `Dispose` (`GClass77.cs:326`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass78` — BirdEye segura posição

`GClass78.cs`, 236 linhas, herda de `GClass76`. Declaração: `public class GClass78 : GClass76` (`GClass78.cs:7`), corpo até `:236`.

`BirdEyeHoldLayer` (`Name()` `BirdHold`, herda de `GClass76`, 236 linhas). Delega a decisão a `method_13(replaceShoot: true, ...)` da classe-mãe; só ativa quando há inimigo e o flag `Bool_4` (preso a um ponto de tiro) está ligado.

- **Criação:** construtor chamado por (il-index): `GClass330::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `float num = Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal;` (`GClass78.cs:121`)
  - Inscrições em evento: `BotOwner_0.BotsGroup.OnMemberRemove += method_20;` (`GClass78.cs:42`), `BotOwner_0.Memory.OnGoalEnemyChanged += method_18;` (`GClass78.cs:43`), `BotOwner_0.Memory.OnBulletNear += method_21;` (`GClass78.cs:61`), `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(EnemyInfo_0.Person.ProfileId).OnInventoryOpened -= method_19;` (`GClass78.cs:187`), `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(EnemyInfo_0.Person.ProfileId).OnInventoryOpened += method_19;` (`GClass78.cs:192`), `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(EnemyInfo_0.Person.ProfileId).OnInventoryOpened -= method_19;` (`GClass78.cs:229`), `BotOwner_0.BotsGroup.OnMemberRemove -= method_20;` (`GClass78.cs:231`), `BotOwner_0.Memory.OnBulletNear -= method_21;` (`GClass78.cs:232`), `BotOwner_0.Memory.OnGoalEnemyChanged -= method_18;` (`GClass78.cs:233`)
- **Estado:**
  - `ShootPointClass` (`GClass78.cs:10`): `public new ShootPointClass ShootPointClass;`
  - `Bool_4` (`GClass78.cs:13`): `public bool Bool_4;`
  - `Bool_5` (`GClass78.cs:16`): `public bool Bool_5;`
  - `Float_7` (`GClass78.cs:19`): `public const float Float_7 = 60f;`
  - `Float_8` (`GClass78.cs:22`): `public const float Float_8 = 40f;`
  - `EnemyInfo_0` (`GClass78.cs:25`): `public EnemyInfo EnemyInfo_0;`
  - `Float_9` (`GClass78.cs:28`): `public float Float_9;`
  - `Gclass483_0` (`GClass78.cs:31`): `public GClass483 Gclass483_0;`
  - `Gclass483_1` (`GClass78.cs:34`): `public GClass483 Gclass483_1;`
  - `Gclass483_2` (`GClass78.cs:37`): `public GClass483 Gclass483_2;`
- **Métodos:**
  - `GClass78` (`GClass78.cs:39`): `public GClass78(BotOwner bot, int priority)`
  - `Init` (`GClass78.cs:55`): `public void Init(Vector3 pointToControl)` — chamadores (il-index): `GClass78::method_20`
  - `ShallUseNow` (`GClass78.cs:76`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass78.cs:85`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass78.cs:90`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass78.cs:99`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass78.cs:104`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass78.cs:109`): `public float method_17()` — chamadores (il-index): `GClass78::EndHoldPosition`
  - `EndHoldPosition` (`GClass78.cs:118`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass78.cs:168`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass78.cs:173`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `GetShootPoint` (`GClass78.cs:178`): `public override ShootPointClass GetShootPoint()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass78.cs:183`): `public void method_18(BotOwner obj)` — chamadores (il-index): `GClass78::.ctor` (ponteiro), `GClass78::Dispose` (ponteiro)
  - `method_19` (`GClass78.cs:196`): `public void method_19(Player player, bool obj)` — chamadores (il-index): `GClass78::Dispose` (ponteiro), `GClass78::method_18` ×2 (ponteiro)
  - `method_20` (`GClass78.cs:204`): `public void method_20(BotOwner obj)` — chamadores (il-index): `GClass78::.ctor` (ponteiro), `GClass78::Dispose` (ponteiro)
  - `method_21` (`GClass78.cs:212`): `public void method_21(BotOwner bot, IPlayer source)` — chamadores (il-index): `GClass78::Dispose` (ponteiro), `GClass78::Init` (ponteiro)
  - `method_22` (`GClass78.cs:217`): `public void method_22()` — chamadores (il-index): `GClass78::EndHoldPosition`, `GClass78::method_19`, `GClass78::method_21`
  - `Dispose` (`GClass78.cs:225`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## `GClass79` — Goons patrulha

`GClass79.cs`, 358 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass79 : BaseLogicLayerSimpleAbstractClass` (`GClass79.cs:9`), corpo até `:358`.

`BirdEyePatrolLayer` (`Name()` `PtrlBirdEye`, 358 linhas). Camada de repouso dos Goons: escolhe pontos de cobertura (`CustomNavigationPoint`), recarrega se o carregador está abaixo de 60 % (no máximo a cada 30 s, `GClass79.cs:123-127`), cura, e fica em `holdPosition` quando chega ao ponto.

- **Criação:** construtor chamado por (il-index): `BossKnightBrainClass::.ctor`, `GClass329::.ctor`, `GClass330::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if ((float)BotOwner_0.WeaponManager.Reload.BulletCount / (float)BotOwner_0.WeaponManager.Reload.MaxBulletCount < 0.6f && Float_7 < …` (`GClass79.cs:123`), `Float_7 = Time.time + 30f;` (`GClass79.cs:125`), `if (Float_8 > Time.time && !BotOwner_0.Memory.IsInCover)` (`GClass79.cs:174`), `Float_8 = Time.time + 2f;` (`GClass79.cs:178`), `if (Time.time - Float_3 < 1f)` (`GClass79.cs:230`), `return Time.time - Float_6 > period;` (`GClass79.cs:326`)
  - Laços: `for (int num2 = 0; num2 < num && num2 < list.Count; num2++)` (`GClass79.cs:217`), `while (true)` (`GClass79.cs:278`)
  - Alocações: `public List<GroupPoint> List_0 = new List<GroupPoint>();` (`GClass79.cs:32`), `List<GroupPoint> list = BotOwner_0.BotsController.CoversData.Points.Where((GroupPoint x) => x.CorePointInGame == BotOwner_0.StartC …` (`GClass79.cs:212`), `List_0 = GClass856.RandomElement(list, num).ToList();` (`GClass79.cs:224`)
- **Estado:**
  - `Int_1` (`GClass79.cs:29`): `public const int Int_1 = 2;`
  - `List_0` (`GClass79.cs:32`): `public List<GroupPoint> List_0 = new List<GroupPoint>();`
  - `CustomNavigationPoint_0` (`GClass79.cs:35`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_3` (`GClass79.cs:38`): `public float Float_3 = -10f;`
  - `Float_4` (`GClass79.cs:41`): `public float Float_4 = 10000f;`
  - `Float_5` (`GClass79.cs:44`): `public float Float_5 = 900f;`
  - `Float_6` (`GClass79.cs:47`): `public float Float_6;`
  - `Float_7` (`GClass79.cs:50`): `public float Float_7;`
  - `Float_8` (`GClass79.cs:53`): `public float Float_8;`
  - `Bool_4` (`GClass79.cs:56`): `public bool Bool_4;`
  - `Bool_5` (`GClass79.cs:59`): `public bool Bool_5;`
  - `EcoverPointSpecial_0` (`GClass79.cs:62`): `public ECoverPointSpecial EcoverPointSpecial_0;`
  - `Bool_6` (`GClass79.cs:65`): `public bool Bool_6;`
  - `Bool_7` (`GClass79.cs:68`): `public bool Bool_7;`
- **Métodos:**
  - `GClass79` (`GClass79.cs:82`): `public GClass79(BotOwner bot, int priority, ECoverPatrolControls controls, float minDist, float maxDist, ECoverPointSpecial specialsToEvade)`
  - `ShallUseNow` (`GClass79.cs:148`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass79.cs:153`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass79.cs:158`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndHeal` (`GClass79.cs:167`): `public override AICoreActionEndStruct EndHeal()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass79.cs:172`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass79.cs:205`): `public void method_13()` — chamadores (il-index): `GClass79::.ctor`
  - `method_14` (`GClass79.cs:228`): `public void method_14()` — chamadores (il-index): `GClass79::EndHoldPosition` ×2, `GClass79::GetDecision`
  - `method_15` (`GClass79.cs:254`): `public bool method_15(GroupPoint point)` — chamadores (il-index): `GClass79::method_19`
  - `method_16` (`GClass79.cs:267`): `public bool method_16(Vector3 point, float minDist, float maxDist)` — chamadores (il-index): `GClass79::EndHoldPosition`, `GClass79::method_19`
  - `method_17` (`GClass79.cs:303`): `public int method_17(GroupPoint pointA, GroupPoint pointB)` — chamadores (il-index): `GClass79::method_13` (ponteiro)
  - `method_18` (`GClass79.cs:324`): `public bool method_18(float period)` — chamadores (il-index): `GClass79::EndHoldPosition` ×2
  - `method_19` (`GClass79.cs:330`): `public bool method_19(GroupPoint x)` — chamadores (il-index): `GClass79::method_14` (ponteiro)
  - `method_20` (`GClass79.cs:340`): `public bool method_20(GroupPoint x)` — chamadores (il-index): `GClass79::method_14` (ponteiro)
  - `method_21` (`GClass79.cs:350`): `public bool method_21(GroupPoint x)` — chamadores (il-index): `GClass79::method_14` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

### `Class215` (aninhada em `GClass79`) — Fechamento de ponto de grupo

`GClass79.cs`, 358 linhas. Declaração: `public class Class215` (`GClass79.cs:12`), corpo até `:26`.

Classe de fechamento gerada pelo compilador: guarda a camada `GClass79` e o limite `maxFarDist`, e o método `method_0(GroupPoint)` aceita o ponto do grupo quando ele é do mesmo ponto-núcleo do bot (`StartCorePoint`) e está a menos de `maxFarDist` ao quadrado (`GClass79.cs:18-22`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass79::method_13`
- **Estado:**
  - `gclass79_0` (`GClass79.cs:14`): `public GClass79 gclass79_0;`
  - `maxFarDist` (`GClass79.cs:16`): `public int maxFarDist;`
- **Métodos:**
  - `method_0` (`GClass79.cs:18`): `public bool method_0(GroupPoint x)` — chamadores (il-index): `GClass79::method_13` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação)

## `GClass80` — Knight luta

`GClass80.cs`, 1561 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass80 : BaseLogicLayerSimpleAbstractClass` (`GClass80.cs:10`), corpo até `:1561`.

`BossKnightFightLayer` (`Name()` `KnightFight`, **1561 linhas**, a maior desta família). Luta do chefe dos Goons: ataca em movimento (`attackMoving`, ponto escolhido por `FindPointForFight`), deita (`lay`), usa estimulantes (`healStimulators`), atira da cobertura e responde a pedidos de cura de aliados (`HealAnotherTarget.OnHealAsked`). Inscreve quatro eventos ao ativar (`BeingHitAction`, `FirstAid.OnStartApply`/`OnEndApply`, `OnHealAsked`) e remove os quatro no `Dispose` (`GClass80.cs:280-286`, `:1555-1558`); o quinto (`OnLayerChangedTo`, `:317`) não é removido, mas o publicador é o cérebro do próprio bot.

- **Criação:** construtor chamado por (il-index): `BossKnightBrainClass::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `num = ((Float_51 + 8f > Time.time) ? 1 : 0);` (`GClass80.cs:305`), `if (Float_44 + 10f < Time.time && BotOwner_0.Memory.GoalEnemy != null && !BotOwner_0.Memory.GoalEnemy.CanShoot)` (`GClass80.cs:336`), `if ((goalEnemy == null || (!goalEnemy.IsVisible && BotOwner_0.Brain.LastDecision != BotLogicDecision.heal)) && BotOwner_0.Medecine …` (`GClass80.cs:338`), `float num2 = Time.time - Float_45;` (`GClass80.cs:414`), `if (Boolean_0 && !Gclass440_0.EnoughtHaveGoodCovers && Time.time - goalEnemy2.LastChangeVisionTime < 3f)` (`GClass80.cs:432`), `if (Time.time - Float_52 < 5f)` (`GClass80.cs:439`), `if (Time.time - goalEnemy2.FirstTimeSeen < 2f)` (`GClass80.cs:445`), `if (Time.time - BotOwner_0.Memory.LeaveCoverTime < 3f && Time.time - BotOwner_0.Medecine.FirstAid.LastEndTime < 5f && goalEnemy2.D …` (`GClass80.cs:451`), `float num3 = Time.time - Float_38;` (`GClass80.cs:458`), `if ((CustomNavigationPoint_0 == null || (CustomNavigationPoint_0.Position - vector).sqrMagnitude > Float_35) && Float_34 + 2.5f < Time.time)` (`GClass80.cs:482`), `Float_36 = Time.time + 3f;` (`GClass80.cs:487`), `if (Float_8 + 7f < Time.time)` (`GClass80.cs:597`) e mais 29
  - Inscrições em evento: `BotOwner_0.HealAnotherTarget.OnHealAsked += method_16;` (`GClass80.cs:280`), `BotOwner_0.Medecine.FirstAid.OnStartApply += method_15;` (`GClass80.cs:284`), `BotOwner_0.Medecine.FirstAid.OnEndApply += method_27;` (`GClass80.cs:285`), `BotOwner_0.GetPlayer.BeingHitAction += method_26;` (`GClass80.cs:286`), `BotOwner_0.Brain.BaseBrain.OnLayerChangedTo += OnLayerChanged;` (`GClass80.cs:317`), `BotOwner_0.HealAnotherTarget.OnHealAsked -= method_16;` (`GClass80.cs:1555`), `BotOwner_0.GetPlayer.BeingHitAction -= method_26;` (`GClass80.cs:1556`), `BotOwner_0.Medecine.FirstAid.OnStartApply -= method_15;` (`GClass80.cs:1557`), `BotOwner_0.Medecine.FirstAid.OnEndApply -= method_27;` (`GClass80.cs:1558`)
  - Laços: `for (int i = 0; i < BotOwner_0.BotsGroup.MembersCount; i++)` (`GClass80.cs:691`), `foreach (BotSettingsClass value in BotOwner_0.BotsGroup.Enemies.Values)` (`GClass80.cs:815`), `for (int i = 0; i < list.Count; i++)` (`GClass80.cs:828`), `for (int j = 0; j < list.Count; j++)` (`GClass80.cs:837`), `foreach (Vector3 vector in array)` (`GClass80.cs:848`), `for (int i = 0; i < array.Length; i++)` (`GClass80.cs:1267`)
  - Física e navegação: `if (NavMesh.SamplePosition(array[i], out var hit, 2f, -1))` (`GClass80.cs:1269`), `return pointOfSearch.CanIHide(positionsIMustCare, 0f, useRaycast: true);` (`GClass80.cs:1511`)
  - Alocações: `public HashSet<string> HashSet_0 = new HashSet<string> { "ZoneSanatorium1", "ZoneSanatorium2" };` (`GClass80.cs:245`), `List<BotSettingsClass> list = new List<BotSettingsClass>();` (`GClass80.cs:814`), `array = new Vector3[list.Count + 1 + num];` (`GClass80.cs:827`), `array = new Vector3[list.Count + num];` (`GClass80.cs:836`), `HashSet<Vector3> hashSet = new HashSet<Vector3>();` (`GClass80.cs:847`), `Vector3[] array = new Vector3[4] { vector, vector2, vector3, vector4 };` (`GClass80.cs:1266`)
- **Estado:**
  - `Bool_4` (`GClass80.cs:13`): `public bool Bool_4;`
  - `Float_3` (`GClass80.cs:16`): `public const float Float_3 = -1000f;`
  - `Float_4` (`GClass80.cs:19`): `public const float Float_4 = -1000f;`
  - `Float_5` (`GClass80.cs:22`): `public const float Float_5 = 32f;`
  - `Float_6` (`GClass80.cs:25`): `public const float Float_6 = 10f;`
  - `Float_7` (`GClass80.cs:28`): `public const float Float_7 = 2500f;`
  - `Float_8` (`GClass80.cs:31`): `public float Float_8;`
  - `Float_9` (`GClass80.cs:34`): `public const float Float_9 = 8f;`
  - `Int_1` (`GClass80.cs:37`): `public const int Int_1 = 20;`
  - `Int_2` (`GClass80.cs:40`): `public const int Int_2 = 6;`
  - `Int_3` (`GClass80.cs:43`): `public const int Int_3 = 15;`
  - `Int_4` (`GClass80.cs:46`): `public const int Int_4 = 8;`
  - `Float_10` (`GClass80.cs:49`): `public const float Float_10 = 1600f;`
  - `Float_11` (`GClass80.cs:52`): `public const float Float_11 = 256f;`
  - `Float_12` (`GClass80.cs:55`): `public const float Float_12 = 1600f;`
  - `Float_13` (`GClass80.cs:58`): `public const float Float_13 = 144f;`
  - `Float_14` (`GClass80.cs:61`): `public const float Float_14 = 100f;`
  - `Float_15` (`GClass80.cs:64`): `public const float Float_15 = 8f;`
  - `Float_16` (`GClass80.cs:67`): `public const float Float_16 = 3f;`
  - `Int_5` (`GClass80.cs:70`): `public const int Int_5 = 8;`
  - `Int_6` (`GClass80.cs:73`): `public const int Int_6 = 3;`
  - `Int_7` (`GClass80.cs:76`): `public const int Int_7 = 30;`
  - `Int_8` (`GClass80.cs:79`): `public const int Int_8 = 7;`
  - `Int_9` (`GClass80.cs:82`): `public const int Int_9 = 8;`
  - `Int_10` (`GClass80.cs:85`): `public const int Int_10 = 4;`
  - `Float_17` (`GClass80.cs:88`): `public const float Float_17 = 0.52f;`
  - `Float_18` (`GClass80.cs:91`): `public const float Float_18 = 15f;`
  - `Float_19` (`GClass80.cs:94`): `public const float Float_19 = 2f;`
  - `Float_20` (`GClass80.cs:97`): `public const float Float_20 = 3f;`
  - `Float_21` (`GClass80.cs:100`): `public const float Float_21 = 5f;`
  - `Float_22` (`GClass80.cs:103`): `public const float Float_22 = 2f;`
  - `Int_11` (`GClass80.cs:106`): `public const int Int_11 = 20;`
  - `Float_23` (`GClass80.cs:109`): `public const float Float_23 = 0.5f;`
  - `Float_24` (`GClass80.cs:112`): `public const float Float_24 = 5f;`
  - `Float_25` (`GClass80.cs:115`): `public const float Float_25 = 3f;`
  - `Float_26` (`GClass80.cs:118`): `public const float Float_26 = 22f;`
  - `Float_27` (`GClass80.cs:121`): `public const float Float_27 = 3f;`
  - `Float_28` (`GClass80.cs:124`): `public const float Float_28 = 10f;`
  - `Float_29` (`GClass80.cs:127`): `public const float Float_29 = 4f;`
  - `Int_12` (`GClass80.cs:130`): `public const int Int_12 = 2;`
  - `Bool_5` (`GClass80.cs:133`): `public bool Bool_5;`
  - `Float_30` (`GClass80.cs:136`): `public float Float_30;`
  - `Float_31` (`GClass80.cs:139`): `public float Float_31;`
  - `Float_32` (`GClass80.cs:142`): `public float Float_32 = float.MaxValue;`
  - `Float_33` (`GClass80.cs:145`): `public float Float_33 = -120f;`
  - `Float_34` (`GClass80.cs:148`): `public float Float_34;`
  - `DEBUG_ALWAYS_BAD_HEALTH` (`GClass80.cs:150`): `public bool DEBUG_ALWAYS_BAD_HEALTH;`
  - `DEBUG_ALWAYS_NOASK_HEAL` (`GClass80.cs:152`): `public bool DEBUG_ALWAYS_NOASK_HEAL = true;`
  - `Float_35` (`GClass80.cs:155`): `public float Float_35 = 100f;`
  - `CustomNavigationPoint_0` (`GClass80.cs:158`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Gclass440_0` (`GClass80.cs:161`): `public GClass440 Gclass440_0;`
  - `Bool_6` (`GClass80.cs:164`): `public bool Bool_6;`
  - `Bool_7` (`GClass80.cs:167`): `public bool Bool_7;`
  - `Float_36` (`GClass80.cs:170`): `public float Float_36;`
  - `Float_37` (`GClass80.cs:173`): `public float Float_37;`
  - `Int_13` (`GClass80.cs:176`): `public int Int_13 = 10;`
  - `Float_38` (`GClass80.cs:179`): `public float Float_38;`
  - `Float_39` (`GClass80.cs:182`): `public float Float_39;`
  - `Bool_8` (`GClass80.cs:185`): `public bool Bool_8;`
  - `Bool_9` (`GClass80.cs:188`): `public bool Bool_9;`
  - `Bool_10` (`GClass80.cs:191`): `public bool Bool_10;`
  - `Bool_11` (`GClass80.cs:194`): `public bool Bool_11;`
  - `Float_40` (`GClass80.cs:197`): `public float Float_40;`
  - `Float_41` (`GClass80.cs:200`): `public float Float_41;`
  - `Float_42` (`GClass80.cs:203`): `public float Float_42 = 1.5f;`
  - `Float_43` (`GClass80.cs:206`): `public float Float_43;`
  - `Float_44` (`GClass80.cs:209`): `public float Float_44 = -1000f;`
  - `Float_45` (`GClass80.cs:212`): `public float Float_45;`
  - `Float_46` (`GClass80.cs:215`): `public float Float_46;`
  - `Float_47` (`GClass80.cs:218`): `public float Float_47;`
  - `Float_48` (`GClass80.cs:221`): `public float Float_48;`
  - `Bool_12` (`GClass80.cs:224`): `public bool Bool_12;`
  - `Float_49` (`GClass80.cs:227`): `public float Float_49;`
  - `Int_14` (`GClass80.cs:230`): `public int Int_14;`
  - `Float_50` (`GClass80.cs:233`): `public float Float_50;`
  - `Int_15` (`GClass80.cs:236`): `public int Int_15;`
  - `Float_51` (`GClass80.cs:239`): `public float Float_51 = -100f;`
  - `Int_16` (`GClass80.cs:242`): `public int Int_16;`
  - `HashSet_0` (`GClass80.cs:245`): `public HashSet<string> HashSet_0 = new HashSet<string> { "ZoneSanatorium1", "ZoneSanatorium2" };`
  - `Bool_13` (`GClass80.cs:248`): `public bool Bool_13;`
  - `Float_52` (`GClass80.cs:251`): `public float Float_52;`
  - `Bool_14` (`GClass80.cs:254`): `public bool Bool_14;`
  - `Float_53` (`GClass80.cs:257`): `public float Float_53;`
  - `Float_54` (`GClass80.cs:260`): `public const float Float_54 = -49f;`
  - `Boolean_0` (`GClass80.cs:262`): `public bool Boolean_0 => BotOwner_0.Settings.FileSettings.Boss.SANITAR_TWO_COVER_TACTIC;`
- **Métodos:**
  - `GClass80` (`GClass80.cs:264`): `public GClass80(BotOwner bot, int priority)`
  - `Name` (`GClass80.cs:269`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass80.cs:274`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass80.cs:289`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass80.cs:577`): `public bool method_13()` — chamadores (il-index): `GClass80::GetDecision` ×2, `GClass80::method_37` ×4
  - `EndRunToCover` (`GClass80.cs:590`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `SetBossData` (`GClass80.cs:621`): `public void SetBossData(GClass440 bossData)` — chamadores (il-index): `GClass80::OnActivate`
  - `method_14` (`GClass80.cs:626`): `public bool method_14()` — chamadores (il-index): `GClass80::EndGoToCoverPoint`, `GClass80::EndGoToEnemy`, `GClass80::EndHoldPosition`, `GClass80::EndRunToCover` ×2, `GClass80::EndRunToEnemy`, `GClass80::GetDecision`
  - `FindPoint` (`GClass80.cs:639`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `OnLayerChanged` (`GClass80.cs:665`): `public void OnLayerChanged(global::AICoreLayerClass<BotLogicDecision> layer)` — chamadores (il-index): `GClass80::ShallUseNow` (ponteiro)
  - `method_15` (`GClass80.cs:678`): `public void method_15(BotOwner obj)` — chamadores (il-index): `GClass80::Dispose` (ponteiro), `GClass80::OnActivate` (ponteiro)
  - `method_16` (`GClass80.cs:683`): `public void method_16(IPlayer obj)` — chamadores (il-index): `GClass80::Dispose` (ponteiro), `GClass80::OnActivate` (ponteiro)
  - `method_17` (`GClass80.cs:688`): `public bool method_17(bool includeSelf = true)` — chamadores (il-index): `GClass80::EndRunToCover`, `GClass80::GetDecision` ×2
  - `ForceRecalcShootPos` (`GClass80.cs:702`): `public void ForceRecalcShootPos()` — chamadores (il-index): `BossKnightBrainClass::ForceRecalcShootPos`
  - `FindPointForStay` (`GClass80.cs:713`): `public CustomNavigationPoint FindPointForStay()` — chamadores (il-index): **nenhum**
  - `FindPointForHeal` (`GClass80.cs:735`): `public CustomNavigationPoint FindPointForHeal()` — chamadores (il-index): `GClass80::method_43`
  - `FindPointForFight` (`GClass80.cs:755`): `public CustomNavigationPoint FindPointForFight()` — chamadores (il-index): **nenhum**
  - `FindPointForFight` (`GClass80.cs:760`): `public CustomNavigationPoint FindPointForFight(bool checkCurrent)` — chamadores (il-index): `GClass80::FindPointForFight`, `GClass80::ForceRecalcShootPos`, `GClass80::GetDecision` ×4, `GClass80::method_37`, `GClass80::method_44`
  - `FindPointForAssault` (`GClass80.cs:786`): `public CustomNavigationPoint FindPointForAssault(bool checkCurrent)` — chamadores (il-index): `GClass80::GetDecision`
  - `CarePositions` (`GClass80.cs:812`): `public virtual HashSet<Vector3> CarePositions()` — chamadores (il-index): `GClass80::method_42`
  - `method_18` (`GClass80.cs:858`): `public bool method_18()` — chamadores (il-index): `GClass80::FindPointForAssault`, `GClass80::FindPointForFight`, `GClass80::FindPointForHeal`
  - `FindPointNearBoss` (`GClass80.cs:863`): `public CustomNavigationPoint FindPointNearBoss()` — chamadores (il-index): **nenhum**
  - `method_19` (`GClass80.cs:905`): `public bool method_19()` — chamadores (il-index): **nenhum**
  - `method_20` (`GClass80.cs:910`): `public Vector3 method_20()` — chamadores (il-index): `GClass80::FindPointNearBoss`, `GClass80::GetDecision`, `GClass80::method_40`
  - `EndGoToEnemy` (`GClass80.cs:919`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemyZigZag` (`GClass80.cs:936`): `public override AICoreActionEndStruct EndRunToEnemyZigZag()` — chamadores (il-index): **nenhum**
  - `method_21` (`GClass80.cs:949`): `public bool method_21()` — chamadores (il-index): `GClass80::EndHoldPosition`, `GClass80::EndShootFromCover`, `GClass80::GetDecision`
  - `EndGoToCoverPoint` (`GClass80.cs:958`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `method_22` (`GClass80.cs:967`): `public bool method_22()` — chamadores (il-index): `GClass80::EndHoldPosition`, `GClass80::EndShootFromCover`, `GClass80::GetDecision` ×2
  - `EndAttackMoving` (`GClass80.cs:976`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass80.cs:989`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `method_24` (`GClass80.cs:1050`): `public bool method_24()` — chamadores (il-index): `GClass80::EndRunToCover`, `GClass80::GetDecision` ×2
  - `EndRunToEnemy` (`GClass80.cs:1059`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndHeal` (`GClass80.cs:1080`): `public override AICoreActionEndStruct EndHeal()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass80.cs:1085`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass80.cs:1120`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass80.cs:1129`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_25` (`GClass80.cs:1165`): `public bool method_25()` — chamadores (il-index): `GClass80::GetDecision`
  - `method_26` (`GClass80.cs:1175`): `public void method_26(DamageInfoStruct arg1, EBodyPart arg2, float arg3)` — chamadores (il-index): `GClass80::Dispose` (ponteiro), `GClass80::OnActivate` (ponteiro)
  - `method_27` (`GClass80.cs:1183`): `public void method_27(BotOwner obj)` — chamadores (il-index): `GClass80::Dispose` (ponteiro), `GClass80::OnActivate` (ponteiro)
  - `method_28` (`GClass80.cs:1188`): `public bool method_28()` — chamadores (il-index): **nenhum**
  - `method_29` (`GClass80.cs:1193`): `public bool method_29(float period)` — chamadores (il-index): `GClass80::EndHoldPosition`, `GClass80::GetDecision` ×2
  - `method_30` (`GClass80.cs:1203`): `public bool method_30()` — chamadores (il-index): `GClass80::EndShootFromCover`, `GClass80::GetDecision`
  - `method_31` (`GClass80.cs:1233`): `public void method_31()` — chamadores (il-index): `GClass80::method_30` ×3
  - `method_32` (`GClass80.cs:1239`): `public bool method_32()` — chamadores (il-index): `GClass80::EndHoldPosition`
  - `method_33` (`GClass80.cs:1253`): `public bool method_33(out Vector3 posToGo)` — chamadores (il-index): `GClass80::GetDecision`
  - `method_34` (`GClass80.cs:1291`): `public bool method_34()` — chamadores (il-index): `GClass80::method_36`
  - `method_35` (`GClass80.cs:1305`): `public bool method_35()` — chamadores (il-index): `GClass80::GetDecision`, `GClass80::method_39`, `GClass80::method_43`
  - `method_36` (`GClass80.cs:1310`): `public bool method_36(out bool healByAnother, out bool isAmNearBoss)` — chamadores (il-index): **nenhum**
  - `method_38` (`GClass80.cs:1444`): `public void method_38()` — chamadores (il-index): `GClass80::method_37`
  - `method_39` (`GClass80.cs:1453`): `public void method_39(bool anyway = false)` — chamadores (il-index): `GClass80::EndRunToCover`, `GClass80::EndShootFromPlace`, `GClass80::GetDecision` ×2
  - `method_40` (`GClass80.cs:1473`): `public bool method_40()` — chamadores (il-index): `GClass80::method_39`
  - `method_41` (`GClass80.cs:1484`): `public bool method_41(CustomNavigationPoint checkPoint)` — chamadores (il-index): `GClass80::ForceRecalcShootPos`, `GClass80::GetDecision`, `GClass80::method_30`, `GClass80::method_37` ×2, `GClass80::method_39`, `GClass80::method_40`
  - `method_42` (`GClass80.cs:1508`): `public bool method_42(CustomNavigationPoint pointOfSearch)` — chamadores (il-index): `GClass80::method_28`, `GClass80::method_37`, `GClass80::method_39` ×2
  - `method_43` (`GClass80.cs:1514`): `public void method_43()` — chamadores (il-index): `GClass80::method_38`, `GClass80::method_39` ×2
  - `EndSuppressFire` (`GClass80.cs:1526`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `method_44` (`GClass80.cs:1548`): `public CustomNavigationPoint method_44()` — chamadores (il-index): `GClass80::method_43`
  - `Dispose` (`GClass80.cs:1553`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss); o Cortex não toca nesta camada

## 4. Respostas às perguntas do briefing

Não há briefing do Gemini (dispensado); as perguntas do bloco foram definidas na abertura. **(1) Os bosses usam camadas próprias?** Sim, e só vanilla; nenhum mod patcha essas classes. **(2) Há lógica reaproveitável?** A contagem de inimigos próximos por altura e distância (Killa) e o aviso de artilharia (BigPipe). **(3) Custo?** Nada relevante por frame; os laços são sobre `EnemyInfos` (poucos itens) ou a cada 4 s (Tagilla Ambush).

## 5. Divergências com os docs do repositório

nenhuma

## 6. Achados candidatos e hipóteses

1. ✅ `OnLayerChangedTo` do Knight nunca é removido (`GClass80.cs:317`) e não vaza: publicador e assinante têm a mesma vida. 2. ⚠️ HIPÓTESE: a lógica de `GClass159`, `GClass161` e `GClass162` (Tagilla, ~2400 linhas) foi lida só no início de `ShallUseNow` e `GetDecision`; a árvore completa não foi conferida. Para o Cortex isso não importa (bosses ficam no vanilla). 3. ❓ Nada a confirmar em jogo.
