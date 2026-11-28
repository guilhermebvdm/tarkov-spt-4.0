---
title: EFT núcleo — N14 — Camadas de bosses e seguidores: Gluhar, Sanitar, Bully, Kojaniy, Boar e Partisan
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: catálogo enxuto (revisor Claude, aguardando validação)
executor: Claude (leitura e descrição por tipo; esqueleto por script)
---

# EFT núcleo — N14 — Camadas de bosses e seguidores: Gluhar, Sanitar, Bully, Kojaniy, Boar e Partisan

> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.


## 1. Resumo

Trinta e dois tipos de camadas de **seguidores e bosses** de Gluhar, Sanitar, Bully, Kojaniy, Boar e **Partisan** (mais quatro fechamentos do compilador). A família do **Partisan** é a mais elaborada: ele classifica o inimigo (`EBossPartisanEnemyType`: `BadSavage`, `ZeroSavage`…) e escolhe uma camada por tipo e por número de inimigos — fica à espreita (`moveStealthy`), planta minas perto do alvo (`plantMine`), luta contra um ou vários e usa arma branca. Os outros bosses têm camadas finas que reaproveitam a lógica de PMC/Killa (`GClass142`, `GClass62`, `GClass65`). **O que importa para o Cortex:** (a) bosses ficam no vanilla; (b) o Partisan mostra padrões de **tática por tipo de inimigo** (`PartisanEnemyType`, `EnemiesAtClosestsZone`) e de movimento furtivo que o Cortex pode imitar sem copiar; (c) `GClass135` (`StayAtPos`) é a patrulha parada compartilhada por 9 cérebros, inclusive os de evento. **Achados:** 1. ✅ O Partisan tem 9 camadas com prioridades de 50 a 110 (`PrtFMN` 110, `PrtPst` 100, `PrtZrSvg` 95, `PrtFight` 90, `PrtBadTrg` 85, `PrtMany` 80, `PrtStalk` 70, `PartisanMine` 60, `PartMineAll` 50): todas acima das camadas comuns, então o Partisan nunca cai no comportamento de Scav. 2. ✅ Minas: a camada adia 30 s quando o bot está sob fogo (`GClass123.cs:214-218`) e limpa o cache de minas se o inimigo andou mais de 80 m (`:219`, 6400 = 80²). 3. ✅ Sem laços pesados: as camadas consultam `EnemyInfo`, `MinesData` e pontos do grupo. 4. ✅ Nenhum patch de mod conhecido incide nestas classes.

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `GClass100` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 40, cérebro `BossPartisan`. |
| `GClass101` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 47, cérebros `FollowerGluharAssault`, `SectantPriest`, `SectantWarrior`. |
| `GClass104` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 60, cérebro `BossKojaniy`. |
| `GClass105` | `SetBossKojaniy` ← `BossKojaniyBrainClass::SetBossKojaniy` | outro | A cada frame. Prioridade 60, cérebro `FollowerKojaniy`. |
| `GClass106` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 40, cérebros `BossKojaniy` e `FollowerKojaniy`. |
| `GClass121` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 85, cérebro `BossPartisan`. |
| `GClass123` | só ciclo de vida ou nenhuma | — | A cada frame, com trava de 30 s se levou tiro. Prioridade 60, cérebro `BossPartisan`. |
| `GClass124` | só ciclo de vida ou nenhuma | — | A cada frame, com trava de 30 s se levou tiro. Prioridade 50, cérebro `BossPartisan`. |
| `GClass126` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 90, cérebro `BossPartisan`. |
| `GClass127` | só ciclo de vida ou nenhuma | — | A cada frame (`method_20` recalcula a cada chamada). Prioridade 110, a maior do Partisan. |
| `GClass128` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 95, cérebro `BossPartisan`. |
| `GClass129` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 100, cérebro `BossPartisan`. |
| `GClass130` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 70, cérebro `BossPartisan`. |
| `GClass131` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 80, cérebro `BossPartisan`. |
| `GClass135` | `SetCorePosition` ← `BossKojaniyBrainClass::SetCorePosition`, `GClass136::OnActivate`, `GClass315::.ctor`, `GClass316::.ctor` +6; `IsPointGood` ← `GClass138::IsPointGood`; `method_16` ← `GClass136::GetDecision` | outro, camada | A cada frame. Prioridades 0, 5 e 11 conforme o cérebro; usada por 9 cérebros. |
| `GClass143` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 60, cérebro `FollowerBully`. |
| `GClass144` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 60, cérebros `BossGluhar` e `FollowerGluharProtect`. |
| `GClass147` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridades 100 (`BossSanitar`) e 62 (`SctPredvst`). |
| `GClass148` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 62, cérebro `FollowerSanitar`. |
| `GClass149` | `SetBossData` ← `GClass333::SetBossSanitar` | outro | A cada frame. Prioridade 22, cérebros `BossSanitar` e `FollowerSanitar`. |
| `GClass49` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridades 100 e 120, cérebros `BossBoar` e `GClass331` (seguidor do Boar, `ShortName` `None`). |
| `GClass54` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 0, cérebro `BossBoar`. |
| `GClass56` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 50, cérebro `BossBoar`. |
| `GClass57` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 30, cérebro `BoarSniper`. |
| `GClass59` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 20, cérebro `BoarSniper`. |
| `GClass60` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 60, cérebro `BossBully`. |
| `GClass64` | `SetBoss` ← `GClass339::SetBoss` | outro | A cada frame. Prioridade 55, cérebro `FollowerGluharAssault`. |
| `GClass66` | só ciclo de vida ou nenhuma | — | A cada frame. Prioridade 65, cérebro `BossGluhar`. |
| `GClass67` | `ShallGoNearBoss` ← `GClass339::.ctor` | delegado/evento | A cada frame. Prioridade 65, cérebro `FollowerGluharAssault`. |
| `GClass68` | `ShallAttack` ← `GClass341::method_10` | outro | A cada frame. Prioridade 65, cérebro `FollowerGluharScout`. |
| `GClass90` | `SetBoss` ← `GClass339::SetBoss` | outro | A cada frame. Prioridade 14, cérebro `FollowerGluharAssault`. |
| `GClass91` | `FindPoint` ← `GClass92::FindPoint` | camada | A cada frame. Prioridade 46, cérebro `FollowerGluharProtect`. |

## 3. Catálogo

## `GClass100` — Segura ou cobre (alvo)

`GClass100.cs`, 66 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass100 : BaseLogicLayerSimpleAbstractClass` (`GClass100.cs:5`), corpo até `:66`.

`HoldOrCoverTargetLayer` (`Name()` `HoldOrCoverT`, 66 linhas). Camada de baixa prioridade do Partisan quando há alvo e nenhum inimigo: fica em abrigo, cura se precisa (`heal`) e mantém a posição.

- **Criação:** construtor chamado por (il-index): `GClass101::.ctor`, `GClass316::.ctor`
- **Estado:**
  - `Func_0` (`GClass100.cs:8`): `public Func<bool> Func_0;`
- **Métodos:**
  - `GClass100` (`GClass100.cs:10`): `public GClass100(BotOwner bot, int priority, Func<bool> shallUse)`
  - `ShallUseNow` (`GClass100.cs:25`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass100.cs:34`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass100.cs:39`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndMoveStealthy` (`GClass100.cs:48`): `public override AICoreActionEndStruct EndMoveStealthy()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass100.cs:53`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass100.cs:58`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass101` — Segura ou cobre (luta)

`GClass101.cs`, 25 linhas, herda de `GClass100`. Declaração: `public class GClass101 : GClass100` (`GClass101.cs:5`), corpo até `:25`.

`HoldOrCoverFightLayer` (`Name()` `HoldOrCoverF`, 25 linhas, herda de `GClass100`). Mesma lógica de segurar ou cobrir, ativada em luta; só especializa a classe-mãe.

- **Criação:** construtor chamado por (il-index): `GClass339::.ctor`, `GClass360::.ctor`, `GClass362::.ctor`
- **Métodos:**
  - `GClass101` (`GClass101.cs:7`): `public GClass101(BotOwner bot, int priority, Func<bool> shallUse)`
  - `ShallUseNow` (`GClass101.cs:12`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass101.cs:21`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass104` — Kojaniy chefe: inimigo

`GClass104.cs`, 87 linhas, herda de `GClass103`. Declaração: `public class GClass104 : GClass103` (`GClass104.cs:6`), corpo até `:87`.

`BossKojaniyLayer` (`Name()` `KojaniyB_Enemy`, 87 linhas, herda de `GClass103`). Reação do chefe Kojaniy ao inimigo, delegada à classe-mãe `GClass103`; sem decisão própria.

- **Criação:** construtor chamado por (il-index): `GClass357::.ctor`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.Boss.OnBecomeBoss += method_28;` (`GClass104.cs:17`), `BotOwner_0.Boss.OnBecomeBoss -= method_28;` (`GClass104.cs:83`)
  - Laços: `foreach (BotOwner key in base.GInterface6_0.FollowersPositions().Keys)` (`GClass104.cs:45`)
- **Métodos:**
  - `GClass104` (`GClass104.cs:8`): `public GClass104([NotNull] BotOwner owner, int priority)`
  - `OnActivate` (`GClass104.cs:13`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `method_28` (`GClass104.cs:27`): `public void method_28(BotOwner obj)` — chamadores (il-index): `GClass104::Dispose` (ponteiro), `GClass104::OnActivate` (ponteiro)
  - `ShallUseNow` (`GClass104.cs:33`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass104.cs:38`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `IsEverybodyRun` (`GClass104.cs:43`): `public override bool IsEverybodyRun()` — chamadores (il-index): **nenhum**
  - `GetTargetToLook` (`GClass104.cs:60`): `public override Vector3 GetTargetToLook()` — chamadores (il-index): **nenhum**
  - `method_29` (`GClass104.cs:65`): `public bool method_29()` — chamadores (il-index): **nenhum**
  - `ShallAttack` (`GClass104.cs:70`): `public override bool ShallAttack()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass104.cs:79`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass105` — Kojaniy seguidor: inimigo

`GClass105.cs`, 101 linhas, herda de `GClass103`. Declaração: `public class GClass105 : GClass103` (`GClass105.cs:7`), corpo até `:101`.

`FollowerKojaniyLayer` (`Name()` `FolKojEnemy`, 101 linhas, herda de `GClass103`). Mesma reação do chefe, para o seguidor.

- **Criação:** construtor chamado por (il-index): `BossKojaniyBrainClass::.ctor`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.Memory.OnGoalEnemyChanged += method_29;` (`GClass105.cs:22`), `BotOwner_0.Memory.OnBulletNear += method_28;` (`GClass105.cs:23`), `BotOwner_0.Memory.OnGoalEnemyChanged -= method_29;` (`GClass105.cs:97`), `BotOwner_0.Memory.OnBulletNear -= method_28;` (`GClass105.cs:98`)
  - Laços: `foreach (BotOwner key in dictionary.Keys)` (`GClass105.cs:58`)
- **Métodos:**
  - `GClass105` (`GClass105.cs:9`): `public GClass105([NotNull] BotOwner owner, int priority)`
  - `Name` (`GClass105.cs:14`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `SetBossKojaniy` (`GClass105.cs:19`): `public void SetBossKojaniy(GInterface6 bossKojaniy)` — chamadores (il-index): `BossKojaniyBrainClass::SetBossKojaniy`
  - `ShallUseNow` (`GClass105.cs:26`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `GetTargetToLook` (`GClass105.cs:35`): `public override Vector3 GetTargetToLook()` — chamadores (il-index): **nenhum**
  - `ShallAttack` (`GClass105.cs:40`): `public override bool ShallAttack()` — chamadores (il-index): **nenhum**
  - `IsEverybodyRun` (`GClass105.cs:49`): `public override bool IsEverybodyRun()` — chamadores (il-index): **nenhum**
  - `method_28` (`GClass105.cs:77`): `public void method_28(BotOwner bot, IPlayer source)` — chamadores (il-index): `GClass105::Dispose` (ponteiro), `GClass105::SetBossKojaniy` (ponteiro)
  - `method_29` (`GClass105.cs:82`): `public void method_29(BotOwner obj)` — chamadores (il-index): `GClass105::Dispose` (ponteiro), `GClass105::SetBossKojaniy` (ponteiro)
  - `Dispose` (`GClass105.cs:95`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass106` — Kojaniy alvo

`GClass106.cs`, 56 linhas, herda de `GClass102`. Declaração: `public class GClass106 : GClass102` (`GClass106.cs:4`), corpo até `:56`.

`KojaniyTargetLogicLayer` (`Name()` `Kojaniy Target`, 56 linhas, herda de `GClass102`). Quando há alvo e nenhum inimigo, segura posição ou corre ao abrigo (`holdPosition`, `runToCover`).

- **Criação:** construtor chamado por (il-index): `BossKojaniyBrainClass::.ctor`, `GClass357::.ctor`
- **Métodos:**
  - `GClass106` (`GClass106.cs:6`): `public GClass106(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass106.cs:20`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass106.cs:25`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass106.cs:30`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `ShallAttack` (`GClass106.cs:52`): `public override bool ShallAttack()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass121` — Partisan vs. mau Scav

`GClass121.cs`, 137 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass121 : BaseLogicLayerSimpleAbstractClass` (`GClass121.cs:6`), corpo até `:137`.

`PartisanBadSavageLayer` (`Name()` `PrtBadTrg`). Ativa quando há inimigo **fora da vista, não visto há 30 s** e o tipo de inimigo da lógica do chefe é `BadSavage` (`GClass121.cs:111-131`). Decisões: vai ao inimigo (`goToEnemy`), a um ponto (`goToPoint`), planta mina (`plantMine`), cura e corre ao abrigo.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - goalEnemy.TimeLastSeenReal < 30f)` (`GClass121.cs:122`)
- **Estado:**
  - `Gclass453_0` (`GClass121.cs:9`): `public GClass453<GClass442> Gclass453_0;`
  - `Gclass25_0` (`GClass121.cs:12`): `public GClass25 Gclass25_0;`
  - `AiminePoint_0` (`GClass121.cs:15`): `public AIMinePoint AiminePoint_0;`
- **Métodos:**
  - `GClass121` (`GClass121.cs:17`): `public GClass121(BotOwner bot, int priority)`
  - `method_13` (`GClass121.cs:24`): `public void method_13()` — chamadores (il-index): `GClass121::.ctor` (ponteiro)
  - `EndGoToPoint` (`GClass121.cs:63`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass121.cs:72`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass121.cs:82`): `public bool method_14()` — chamadores (il-index): `GClass121::EndGoToEnemy`, `GClass121::GetDecision`, `GClass121::method_13`
  - `EndHoldPosition` (`GClass121.cs:91`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass121.cs:96`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass121.cs:101`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass121.cs:106`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass121.cs:111`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass121.cs:133`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass123` — Partisan planta mina (alvo)

`GClass123.cs`, 260 linhas, herda de `GClass122`. Declaração: `public class GClass123(BotOwner bot, int priority, GClass48 avoidLayerToCheck) : GClass122(bot, priority, avoidLayerToCheck)` (`GClass123.cs:7`), corpo até `:260`.

`PartisanPlantingTargetLayer` (`Name()` `PartisanMine`). Planta minas no caminho do inimigo: não ativa se está sob fogo (adia 30 s, `GClass123.cs:214-218`) e limpa o cache de minas quando o inimigo se afastou mais de 80 m do centro do cache (`:219`). Decisões: `goToPointTactical`, `plantMine`, `holdPosition`, `heal`.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - Float_9 > 20f)` (`GClass123.cs:161`), `if (Float_2 < Time.time)` (`GClass123.cs:172`), `if (Float_10 > Time.time)` (`GClass123.cs:206`), `Float_10 = Time.time + 30f;` (`GClass123.cs:216`), `if ((double)Time.time - goalTarget.CreatedTime > (double)num2)` (`GClass123.cs:249`), `Float_10 = Time.time + 30f;` (`GClass123.cs:255`)
- **Estado:**
  - `Float_7` (`GClass123.cs:29`): `public float Float_7;`
  - `Bool_6` (`GClass123.cs:32`): `public bool Bool_6;`
  - `Float_8` (`GClass123.cs:35`): `public float Float_8 = 4f;`
  - `Bool_7` (`GClass123.cs:38`): `public const bool Bool_7 = true;`
  - `WAIT_DANGER_PLACE` (`GClass123.cs:40`): `public const float WAIT_DANGER_PLACE = 30f;`
  - `WAIT_SIMPLE_PLACE` (`GClass123.cs:42`): `public const float WAIT_SIMPLE_PLACE = 10f;`
  - `SDIST_TO_STOP_ON_HEAR` (`GClass123.cs:44`): `public const float SDIST_TO_STOP_ON_HEAR = 100f;`
  - `SDIST_TO_STOP_ON_HEAR_DANGER` (`GClass123.cs:46`): `public const float SDIST_TO_STOP_ON_HEAR_DANGER = 900f;`
  - `SDIST_ENEMY_GO_FAR` (`GClass123.cs:48`): `public const float SDIST_ENEMY_GO_FAR = 6400f;`
  - `Float_9` (`GClass123.cs:51`): `public float Float_9 = -9999f;`
  - `Float_10` (`GClass123.cs:54`): `public float Float_10;`
  - `PERIOD_STOP_ON_HEAR` (`GClass123.cs:56`): `public const float PERIOD_STOP_ON_HEAR = 30f;`
- **Métodos:**
  - `EndGoToCoverPointTactical` (`GClass123.cs:141`): `public override AICoreActionEndStruct EndGoToCoverPointTactical()` — chamadores (il-index): **nenhum**
  - `EndMoveStealthy` (`GClass123.cs:146`): `public override AICoreActionEndStruct EndMoveStealthy()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass123.cs:159`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass123.cs:168`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass123.cs:182`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass123.cs:187`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass123.cs:196`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class223` (aninhada em `GClass123`) — Fechamento do compilador

`GClass123.cs`, 260 linhas. Declaração: `public class Class223` (`GClass123.cs:10`), corpo até `:26`.

Classe de fechamento gerada pelo compilador: filtro de ponto de grupo que aceita o ponto quando não há inimigo ou ele está a mais de 20 m (400 = 20², `GClass123.cs`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass123::GetDecision`
- **Estado:**
  - `enemy` (`GClass123.cs:12`): `public EnemyInfo enemy;`
- **Métodos:**
  - `method_0` (`GClass123.cs:14`): `public bool method_0(GroupPoint arg)` — chamadores (il-index): `GClass123::GetDecision` ×2 (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass124` — Partisan planta mina (todas)

`GClass124.cs`, 214 linhas, herda de `GClass122`. Declaração: `public class GClass124(BotOwner bot, int priority, GClass48 avoidLayerToCheck) : GClass122(bot, priority, avoidLayerToCheck)` (`GClass124.cs:8`), corpo até `:214`.

`PartisanPlantingTargetManyLayer` (`Name()` `PartMineAll`). Variante para quando ainda há minas não plantadas (`MinesData.HaveUnplanted`): planta em pontos táticos mesmo sem alvo definido (`!Memory.HaveGoal` devolve verdadeiro, `GClass124.cs:192-195`).

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - Float_7 > 20f)` (`GClass124.cs:138`), `if (Float_2 < Time.time)` (`GClass124.cs:149`), `if (Float_8 > Time.time)` (`GClass124.cs:183`), `Float_8 = Time.time + 30f;` (`GClass124.cs:189`), `Float_8 = Time.time + 30f;` (`GClass124.cs:209`)
  - Alocações: `public HashSet<CustomNavigationPoint> HashSet_0 = new HashSet<CustomNavigationPoint>();` (`GClass124.cs:41`)
- **Estado:**
  - `Float_7` (`GClass124.cs:30`): `public float Float_7 = -9999f;`
  - `Float_8` (`GClass124.cs:33`): `public float Float_8;`
  - `SDIST_TO_STOP_ON_HEAR` (`GClass124.cs:35`): `public const float SDIST_TO_STOP_ON_HEAR = 2025f;`
  - `CustomNavigationPoint_0` (`GClass124.cs:38`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `HashSet_0` (`GClass124.cs:41`): `public HashSet<CustomNavigationPoint> HashSet_0 = new HashSet<CustomNavigationPoint>();`
- **Métodos:**
  - `FindPoint` (`GClass124.cs:43`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPointTactical` (`GClass124.cs:106`): `public override AICoreActionEndStruct EndGoToCoverPointTactical()` — chamadores (il-index): **nenhum**
  - `EndMoveStealthy` (`GClass124.cs:123`): `public override AICoreActionEndStruct EndMoveStealthy()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass124.cs:136`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass124.cs:145`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass124.cs:159`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass124.cs:164`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass124.cs:173`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class224` (aninhada em `GClass124`) — Fechamento do compilador

`GClass124.cs`, 214 linhas. Declaração: `public class Class224` (`GClass124.cs:11`), corpo até `:27`.

Classe de fechamento gerada pelo compilador: mesmo filtro de ponto de grupo da `Class223` (aceita sem inimigo ou a mais de 20 m). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass124::GetDecision`
- **Estado:**
  - `enemy` (`GClass124.cs:13`): `public EnemyInfo enemy;`
- **Métodos:**
  - `method_0` (`GClass124.cs:15`): `public bool method_0(GroupPoint arg)` — chamadores (il-index): `GClass124::GetDecision` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass126` — Partisan luta (um)

`GClass126.cs`, 133 linhas, herda de `GClass125`. Declaração: `public class GClass126 : GClass125` (`GClass126.cs:6`), corpo até `:133`.

`PartisanFightLayer` (`Name()` `PrtFight`, herda de `GClass125`). Ativa com inimigo se o bot levou tiro nos últimos 40 s, ou se viu o alvo há menos de 40 s, ou se o alvo está visível e atirável a menos de 200 m (`GClass126.cs:101-126`), e desliga se há mina em cache. Decisões: `attackMoving`, `dogFight`, `shootFromPlace`, `holdPosition`.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - goalEnemy.LastChangeVisionTypeTime < 1f)` (`GClass126.cs:94`), `if (Time.time - BotOwner_0.Memory.LastTimeHit < 40f)` (`GClass126.cs:108`), `if (Float_4 > Time.time && Time.time - goalEnemy.PersonalLastSeenTime < 40f)` (`GClass126.cs:112`), `Float_4 = Time.time + 10f;` (`GClass126.cs:114`), `Float_4 = Time.time + 10f;` (`GClass126.cs:119`), `return Float_4 > Time.time;` (`GClass126.cs:126`)
- **Estado:**
  - `Float_4` (`GClass126.cs:9`): `public float Float_4;`
  - `Float_5` (`GClass126.cs:12`): `public const float Float_5 = 200f;`
- **Métodos:**
  - `GClass126` (`GClass126.cs:14`): `public GClass126(BotOwner bot, int priority)`
  - `EndHoldPosition` (`GClass126.cs:45`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass126.cs:79`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass126.cs:101`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass126.cs:129`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass127` — Partisan luta (vários)

`GClass127.cs`, 377 linhas, herda de `GClass125`. Declaração: `public class GClass127 : GClass125` (`GClass127.cs:9`), corpo até `:377`.

`PartisanFightManyLayer` (`Name()` `PrtFMN`, 377 linhas). Luta contra vários inimigos: `ShallUseNow` roda `method_20()` e devolve o flag `Bool_4` (`GClass127.cs:321-333`). Decisões: `dogFight`, `holdPosition`, `runToCover`, `shootFromPlace`.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `bool flag = Time.time - BotOwner_0.Memory.UnderFireTime < 5f;` (`GClass127.cs:91`), `bool flag3 = Time.time - BotOwner_0.ShootData.LastTriggerPressd < 4f;` (`GClass127.cs:93`), `if (flag2 && flag && BotOwner_0.Memory.IsInCover && Time.time - BotOwner_0.Memory.ComeToCoverTime > 2f)` (`GClass127.cs:99`), `if (flag2 && BotOwner_0.Memory.IsInCover && Time.time - BotOwner_0.Memory.ComeToCoverTime > 4f && (flag3 || flag))` (`GClass127.cs:112`), `if (goalEnemy.Distance < 70f && (flag || Time.time - BotOwner_0.Brain.Agent.LastPeriod < 5f))` (`GClass127.cs:127`), `if (Time.time - BotOwner_0.ShootData.LastTriggerPressd < 4f && goalEnemy.Distance < 50f)` (`GClass127.cs:160`), `if (Time.time - Float_4 < 4f)` (`GClass127.cs:243`), `if (Time.time - BotOwner_0.Brain.Agent.LastPeriod > 5f)` (`GClass127.cs:278`), `if (Time.time - goalEnemy.LastChangeVisionTypeTime < 1f)` (`GClass127.cs:314`), `if (Float_6 > Time.time)` (`GClass127.cs:337`), `Float_6 = Time.time + 3f;` (`GClass127.cs:341`), `if (Time.time - goalEnemy.PersonalLastSeenTime > 40f)` (`GClass127.cs:348`) e mais 1
  - Laços: `foreach (Player allAlivePlayers in Singleton<GameWorld>.Instance.AllAlivePlayersList)` (`GClass127.cs:184`), `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`GClass127.cs:355`)
- **Estado:**
  - `Float_4` (`GClass127.cs:33`): `public float Float_4;`
  - `Float_5` (`GClass127.cs:36`): `public float Float_5;`
  - `Bool_4` (`GClass127.cs:39`): `public bool Bool_4;`
  - `Float_6` (`GClass127.cs:42`): `public float Float_6;`
  - `Float_7` (`GClass127.cs:45`): `public float Float_7 = 400f;`
  - `Float_8` (`GClass127.cs:48`): `public float Float_8 = 2500f;`
  - `Float_9` (`GClass127.cs:51`): `public float Float_9 = 4900f;`
  - `Float_10` (`GClass127.cs:54`): `public const float Float_10 = 4f;`
  - `Float_11` (`GClass127.cs:57`): `public const float Float_11 = 5f;`
  - `Float_12` (`GClass127.cs:60`): `public const float Float_12 = 5f;`
  - `Float_13` (`GClass127.cs:63`): `public const float Float_13 = 50f;`
  - `IF_SEEN_ENEMY_TOO_LATE_NO_MINES` (`GClass127.cs:65`): `public const float IF_SEEN_ENEMY_TOO_LATE_NO_MINES = 40f;`
  - `Float_14` (`GClass127.cs:68`): `public const float Float_14 = 2500f;`
  - `Float_15` (`GClass127.cs:71`): `public const float Float_15 = 70f;`
  - `Float_16` (`GClass127.cs:74`): `public const float Float_16 = 60f;`
  - `Gclass25_0` (`GClass127.cs:77`): `public GClass25 Gclass25_0;`
  - `CustomNavigationPoint_0` (`GClass127.cs:80`): `public CustomNavigationPoint CustomNavigationPoint_0;`
- **Métodos:**
  - `GClass127` (`GClass127.cs:82`): `public GClass127(BotOwner bot, int priority)`
  - `FindPoint` (`GClass127.cs:152`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass127.cs:157`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass127.cs:171`): `public void method_16()` — chamadores (il-index): `GClass127::.ctor` (ponteiro)
  - `method_17` (`GClass127.cs:176`): `public void method_17()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass127.cs:198`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass127.cs:204`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass127.cs:241`): `public void method_18()` — chamadores (il-index): `GClass127::EndHoldPosition`, `GClass127::EndShootFromCover`, `GClass127::GetDecision` ×3
  - `EndShootFromPlace` (`GClass127.cs:276`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass127.cs:294`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass127.cs:299`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass127.cs:321`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `method_20` (`GClass127.cs:335`): `public void method_20()` — chamadores (il-index): `GClass127::ShallUseNow`
  - `Name` (`GClass127.cs:373`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class222` (aninhada em `GClass127`) — Fechamento do compilador

`GClass127.cs`, 377 linhas. Declaração: `public class Class222` (`GClass127.cs:12`), corpo até `:30`.

Classe de fechamento gerada pelo compilador: filtro que aceita o ponto a menos de 50 m (2500 = 50²) do inimigo, ainda não avistado e livre para este bot (`IsFreeById`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass127::method_18`
- **Estado:**
  - `enemy` (`GClass127.cs:14`): `public Vector3 enemy;`
  - `gclass127_0` (`GClass127.cs:16`): `public GClass127 gclass127_0;`
- **Métodos:**
  - `method_0` (`GClass127.cs:18`): `public bool method_0(GroupPoint x)` — chamadores (il-index): `GClass127::method_18` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass128` — Partisan corpo a corpo

`GClass128.cs`, 200 linhas, herda de `GClass125`. Declaração: `public class GClass128 : GClass125` (`GClass128.cs:6`), corpo até `:200`.

`PartisanZeroSavageLayer` (`Name()` `PrtZrSvg`). Ativa com inimigo, sem ter levado tiro há 40 s, com arma branca disponível e tipo de inimigo `ZeroSavage` (`GClass128.cs:175-194`). Decisões: `oneMeleeAttack`, `goToEnemy`, tiro, cura.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_9 < Time.time)` (`GClass128.cs:71`), `Float_9 = Time.time + 150f;` (`GClass128.cs:79`), `float num = Time.time - BotOwner_0.Memory.GoalEnemy.LastChangeVisionTime;` (`GClass128.cs:116`), `if ((!BotOwner_0.Memory.GoalEnemy.IsVisible || !(num > 45f)) && Time.time - BotOwner_0.Memory.LastTimeHit > 30f && Float_9 < Time.time)` (`GClass128.cs:117`), `float num = Time.time - Float_7;` (`GClass128.cs:127`), `if (Time.time - Float_8 > 15f)` (`GClass128.cs:162`), `Float_9 = Time.time + 150f;` (`GClass128.cs:164`), `Float_9 = Time.time + 150f;` (`GClass128.cs:170`), `if (Time.time - BotOwner_0.Memory.LastTimeHit < 40f)` (`GClass128.cs:181`)
- **Estado:**
  - `Gclass453_0` (`GClass128.cs:9`): `public GClass453<GClass442> Gclass453_0;`
  - `Gclass25_0` (`GClass128.cs:12`): `public GClass25 Gclass25_0;`
  - `AiminePoint_0` (`GClass128.cs:15`): `public AIMinePoint AiminePoint_0;`
  - `Float_4` (`GClass128.cs:18`): `public const float Float_4 = 150f;`
  - `Float_5` (`GClass128.cs:21`): `public const float Float_5 = 45f;`
  - `Float_6` (`GClass128.cs:24`): `public float Float_6 = 10f;`
  - `Float_7` (`GClass128.cs:27`): `public float Float_7 = -90f;`
  - `Float_8` (`GClass128.cs:30`): `public float Float_8 = -90f;`
  - `Float_9` (`GClass128.cs:33`): `public float Float_9 = -90f;`
  - `Gclass459_0` (`GClass128.cs:36`): `public GClass459 Gclass459_0;`
  - `Bool_4` (`GClass128.cs:39`): `public bool Bool_4;`
- **Métodos:**
  - `GClass128` (`GClass128.cs:41`): `public GClass128(BotOwner bot, int priority)`
  - `OnActivate` (`GClass128.cs:49`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass128.cs:96`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass128.cs:114`): `public void method_16()` — chamadores (il-index): `GClass128::EndGoToEnemy`, `GClass128::GetDecision`
  - `EndGoToEnemy` (`GClass128.cs:123`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass128.cs:135`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass128.cs:140`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndShootFromCover` (`GClass128.cs:145`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass128.cs:150`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass128.cs:155`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndOneMeleeAttack` (`GClass128.cs:160`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass128.cs:175`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass128.cs:196`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass129` — Partisan persegue

`GClass129.cs`, 234 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass129 : BaseLogicLayerSimpleAbstractClass` (`GClass129.cs:8`), corpo até `:234`.

`PartisanPersuitLayer` (`Name()` `PrtPst`). Persegue o inimigo cujo `Id` ficou guardado (`Int_1 == GoalEnemy.Person.Id`, `GClass129.cs:139-146`). Decisões: `dogFight`, `runToCover`, `runToCoverZigZag`, `shootFromPlace`.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Time.time - Float_3 < 6f))` (`GClass129.cs:120`)
  - Inscrições em evento: `BotOwner_0.Memory.OnGoalEnemyChanged += method_13;` (`GClass129.cs:28`), `BotOwner_0.Memory.OnGoalEnemyChanged -= method_13;` (`GClass129.cs:33`)
- **Estado:**
  - `Action_2` (`GClass129.cs:11`): `public Action Action_2;`
  - `Bool_4` (`GClass129.cs:14`): `public bool Bool_4;`
  - `Int_1` (`GClass129.cs:17`): `public int Int_1;`
  - `Float_3` (`GClass129.cs:20`): `public float Float_3;`
  - `CustomNavigationPoint_0` (`GClass129.cs:23`): `public CustomNavigationPoint CustomNavigationPoint_0;`
- **Métodos:**
  - `GClass129` (`GClass129.cs:25`): `public GClass129(BotOwner bot, int priority)`
  - `Dispose` (`GClass129.cs:31`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass129.cs:38`): `public void method_13(BotOwner obj)` — chamadores (il-index): `GClass129::.ctor` (ponteiro), `GClass129::Dispose` (ponteiro)
  - `EndRunToCoverZigZag` (`GClass129.cs:51`): `public override AICoreActionEndStruct EndRunToCoverZigZag()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass129.cs:61`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass129.cs:71`): `public void method_14()` — chamadores (il-index): `GClass129::method_13` (ponteiro)
  - `FindPoint` (`GClass129.cs:104`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndGoToPoint` (`GClass129.cs:113`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `method_15` (`GClass129.cs:118`): `public void method_15()` — chamadores (il-index): `GClass129::method_16`
  - `ShallUseNow` (`GClass129.cs:139`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass129.cs:148`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass129.cs:177`): `public bool method_16(out AICoreActionEndStruct aiCoreActionEnd)` — chamadores (il-index): `GClass129::EndHoldPosition`, `GClass129::GetDecision`
  - `method_17` (`GClass129.cs:211`): `public void method_17()` — chamadores (il-index): `GClass129::Dispose`, `GClass129::method_13`
  - `Name` (`GClass129.cs:220`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass129.cs:226`): `public bool method_18(GroupPoint x)` — chamadores (il-index): `GClass129::method_15` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass130` — Partisan espreita (um)

`GClass130.cs`, 338 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass130 : BaseLogicLayerSimpleAbstractClass` (`GClass130.cs:7`), corpo até `:338`.

`PartisanStalkeringLayer` (`Name()` `PrtStalk`). Espreitar: ativa com inimigo e flag `Bool_4`, exceto se o inimigo está dentro do BTR (`BtrState != Inside`, `GClass130.cs:267-274`). Decisões: `moveStealthy` (movimento furtivo), `suppressFire`, `holdPosition`, cura.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `float num = Time.time - BotOwner_0.Memory.ComeToCoverTime;` (`GClass130.cs:131`), `float num2 = Time.time - Float_4;` (`GClass130.cs:132`), `if (Time.time - Float_4 > 5f)` (`GClass130.cs:142`), `if (!(Time.time - Float_5 < 6f))` (`GClass130.cs:152`), `if (Float_3 < Time.time)` (`GClass130.cs:195`), `Float_3 = Time.time + GClass856.Random(15f, 60f);` (`GClass130.cs:197`), `if (Time.time - BotOwner_0.Memory.ComeToCoverTime > 90f)` (`GClass130.cs:208`), `if (Time.time - BotOwner_0.MinesData.LastPlantTime < 5f && method_17(out var aiCoreActionEnd))` (`GClass130.cs:213`), `if (BotOwner_0.Medecine.FirstAid.Have2Do && goalEnemy.Distance > 20f && !goalEnemy.IsVisible && Time.time - goalEnemy.PersonalLast …` (`GClass130.cs:222`)
  - Inscrições em evento: `BotOwner_0.MinesData.OnMinesStartCache += method_19;` (`GClass130.cs:45`), `BotOwner_0.MinesData.OnMinesCacheCompleted += method_18;` (`GClass130.cs:46`), `BotOwner_0.MinesData.OnMinesStartCache -= method_19;` (`GClass130.cs:324`), `BotOwner_0.MinesData.OnMinesCacheCompleted -= method_18;` (`GClass130.cs:325`)
- **Estado:**
  - `Bool_4` (`GClass130.cs:10`): `public bool Bool_4;`
  - `CustomNavigationPoint_0` (`GClass130.cs:13`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_3` (`GClass130.cs:16`): `public float Float_3;`
  - `Float_4` (`GClass130.cs:19`): `public float Float_4;`
  - `Float_5` (`GClass130.cs:22`): `public float Float_5;`
  - `Float_6` (`GClass130.cs:25`): `public float Float_6 = 20f;`
  - `Float_7` (`GClass130.cs:28`): `public const float Float_7 = 2500f;`
  - `Float_8` (`GClass130.cs:31`): `public const float Float_8 = 60f;`
  - `Float_9` (`GClass130.cs:34`): `public const float Float_9 = 50f;`
  - `Float_10` (`GClass130.cs:37`): `public const float Float_10 = 70f;`
  - `Float_11` (`GClass130.cs:40`): `public const float Float_11 = 90f;`
- **Métodos:**
  - `GClass130` (`GClass130.cs:42`): `public GClass130(BotOwner bot, int priority)`
  - `EndRunToCover` (`GClass130.cs:103`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass130.cs:116`): `public bool method_13()` — chamadores (il-index): `GClass130::EndHoldPosition`, `GClass130::GetDecision`
  - `EndSuppressFire` (`GClass130.cs:140`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `method_14` (`GClass130.cs:150`): `public void method_14()` — chamadores (il-index): `GClass130::GetDecision` ×2, `GClass130::method_17`
  - `method_15` (`GClass130.cs:171`): `public bool method_15(Vector3 groupPoint)` — chamadores (il-index): `GClass130::GetDecision`, `GClass130::method_21`
  - `FindPoint` (`GClass130.cs:184`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass130.cs:193`): `public void method_16()` — chamadores (il-index): `GClass130::EndHoldPosition`
  - `EndHoldPosition` (`GClass130.cs:202`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass130.cs:233`): `public bool method_17(out AICoreActionEndStruct aiCoreActionEnd)` — chamadores (il-index): `GClass130::EndHoldPosition` ×2
  - `ShallUseNow` (`GClass130.cs:267`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `method_18` (`GClass130.cs:276`): `public void method_18()` — chamadores (il-index): `GClass130::.ctor` (ponteiro), `GClass130::Dispose` (ponteiro)
  - `method_19` (`GClass130.cs:281`): `public void method_19()` — chamadores (il-index): `GClass130::.ctor` (ponteiro), `GClass130::Dispose` (ponteiro)
  - `method_20` (`GClass130.cs:286`): `public bool method_20()` — chamadores (il-index): `GClass130::EndMoveStealthy`, `GClass130::GetDecision` ×2
  - `EndMoveStealthy` (`GClass130.cs:295`): `public override AICoreActionEndStruct EndMoveStealthy()` — chamadores (il-index): **nenhum**
  - `EndHeal` (`GClass130.cs:312`): `public override AICoreActionEndStruct EndHeal()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass130.cs:317`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass130.cs:322`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `method_21` (`GClass130.cs:330`): `public bool method_21(GroupPoint x)` — chamadores (il-index): `GClass130::method_14` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass131` — Partisan espreita (vários)

`GClass131.cs`, 201 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass131 : BaseLogicLayerSimpleAbstractClass` (`GClass131.cs:7`), corpo até `:201`.

`PartisanStalkeringManyLayer` (`Name()` `PrtMany`). Espreitar com vários inimigos: exige `EnemiesAtClosestsZone() > 1` e mantém a ativação por 20 s (`Float_3 = Time.time + 20f`, `GClass131.cs:175-178`). Decisões: `moveStealthy`, `suppressFire`, `shootFromPlace`, `goToCoverPoint`.

- **Criação:** construtor chamado por (il-index): `GClass316::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Time.time - Float_4 < 6f))` (`GClass131.cs:127`), `Float_3 = Time.time + 20f;` (`GClass131.cs:177`), `if (Float_3 > Time.time)` (`GClass131.cs:180`)
  - Inscrições em evento: `BotOwner_0.MinesData.OnMinesStartCache += method_15;` (`GClass131.cs:36`), `BotOwner_0.MinesData.OnMinesCacheCompleted += method_14;` (`GClass131.cs:37`), `BotOwner_0.MinesData.OnMinesStartCache -= method_15;` (`GClass131.cs:42`), `BotOwner_0.MinesData.OnMinesCacheCompleted -= method_14;` (`GClass131.cs:43`)
- **Estado:**
  - `Gclass453_0` (`GClass131.cs:10`): `public GClass453<GClass442> Gclass453_0;`
  - `Float_3` (`GClass131.cs:13`): `public float Float_3;`
  - `CustomNavigationPoint_0` (`GClass131.cs:16`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_4` (`GClass131.cs:19`): `public float Float_4;`
  - `Bool_4` (`GClass131.cs:22`): `public bool Bool_4;`
  - `Bool_5` (`GClass131.cs:25`): `public bool Bool_5;`
  - `MORE_ENEMIES_THAN` (`GClass131.cs:27`): `public const int MORE_ENEMIES_THAN = 1;`
  - `Int_1` (`GClass131.cs:30`): `public const int Int_1 = 61;`
- **Métodos:**
  - `GClass131` (`GClass131.cs:32`): `public GClass131(BotOwner bot, int priority)`
  - `Dispose` (`GClass131.cs:40`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `EndMoveStealthy` (`GClass131.cs:47`): `public override AICoreActionEndStruct EndMoveStealthy()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass131.cs:56`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass131.cs:103`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass131.cs:125`): `public void method_13()` — chamadores (il-index): `GClass131::GetDecision`
  - `method_14` (`GClass131.cs:147`): `public void method_14()` — chamadores (il-index): `GClass131::.ctor` (ponteiro), `GClass131::Dispose` (ponteiro)
  - `method_15` (`GClass131.cs:152`): `public void method_15()` — chamadores (il-index): `GClass131::.ctor` (ponteiro), `GClass131::Dispose` (ponteiro)
  - `ShallUseNow` (`GClass131.cs:157`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass131.cs:187`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass131.cs:193`): `public bool method_16(GroupPoint x)` — chamadores (il-index): `GClass131::method_13` (ponteiro)
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass135` — Patrulha parada (StayAtPos)

`GClass135.cs`, 331 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass135 : BaseLogicLayerSimpleAbstractClass` (`GClass135.cs:6`), corpo até `:331`.

`PatrolStayAtPositionLayer` (`Name()` `StayAtPos`, 331 linhas). Patrulha parada compartilhada: o bot vai a um ponto de cobertura, cura se precisa e fica em `holdPosition`. Usada por Kojaniy (chefe e seguidor), Partisan, KillaAgro, seguidor do Boar (`GClass331`, `ShortName` `None`), Oni, Prizrak, Sectant Predvestnik e Priest; base de `GClass136` (N16).

- **Criação:** construtor chamado por (il-index): `BossKojaniyBrainClass::.ctor`, `GClass136::.ctor`, `GClass137::.ctor`, `GClass138::.ctor`, `GClass315::.ctor`, `GClass316::.ctor`, `GClass323::.ctor`, `GClass331::.ctor` e mais 5
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Bool_5 && Float_5 < Time.time)` (`GClass135.cs:320`), `Float_5 = Time.time + 10f;` (`GClass135.cs:322`), `if (Float_4 < Time.time)` (`GClass135.cs:325`), `Float_4 = Time.time + 1f;` (`GClass135.cs:327`)
- **Estado:**
  - `SDIST_TREE_CLOSE` (`GClass135.cs:8`): `public const float SDIST_TREE_CLOSE = 900f;`
  - `Vector3_0` (`GClass135.cs:11`): `public Vector3 Vector3_0;`
  - `CustomNavigationPoint_0` (`GClass135.cs:14`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_3` (`GClass135.cs:17`): `public float Float_3 = 400f;`
  - `Bool_4` (`GClass135.cs:20`): `public bool Bool_4;`
  - `Bool_5` (`GClass135.cs:23`): `public bool Bool_5;`
  - `Float_4` (`GClass135.cs:26`): `public float Float_4;`
  - `Float_5` (`GClass135.cs:29`): `public float Float_5;`
  - `Bool_6` (`GClass135.cs:32`): `public bool Bool_6;`
  - `CoverLevel_0` (`GClass135.cs:35`): `public CoverLevel CoverLevel_0;`
- **Métodos:**
  - `GClass135` (`GClass135.cs:37`): `public GClass135(BotOwner bot, int priority, bool tryFinGreenFirst, CoverLevel minGreenPointCoverLevel = CoverLevel.Lay, bool useP …`
  - `SetCorePosition` (`GClass135.cs:45`): `public void SetCorePosition(Vector3 corePosition)` — chamadores (il-index): `BossKojaniyBrainClass::SetCorePosition`, `GClass136::OnActivate`, `GClass315::.ctor`, `GClass316::.ctor`, `GClass316::method_6`, `GClass357::SetCorePosition`, `GClass360::SetCorePosition`, `GClass361::SetCorePosition` e mais 2
  - `ManualUpdate` (`GClass135.cs:62`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass135.cs:68`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass135.cs:100`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `OnDrawGizmos` (`GClass135.cs:105`): `public override void OnDrawGizmos()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass135.cs:122`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass135.cs:127`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndAlternativePatrol` (`GClass135.cs:148`): `public override AICoreActionEndStruct EndAlternativePatrol()` — chamadores (il-index): **nenhum**
  - `EndSimplePatrol` (`GClass135.cs:153`): `public override AICoreActionEndStruct EndSimplePatrol()` — chamadores (il-index): **nenhum**
  - `EndFollowerPatrolItem` (`GClass135.cs:158`): `public override AICoreActionEndStruct EndFollowerPatrolItem()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass135.cs:163`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `IsPointGood` (`GClass135.cs:185`): `public virtual bool IsPointGood(CustomNavigationPoint cachedPoint)` — chamadores (il-index): `GClass135::EndHoldPosition`, `GClass138::IsPointGood`
  - `PointBetter` (`GClass135.cs:194`): `public virtual CustomNavigationPoint PointBetter(CustomNavigationPoint b, CustomNavigationPoint a)` — chamadores (il-index): `GClass135::EndHoldPosition`, `GClass135::method_14`
  - `GetPoint` (`GClass135.cs:213`): `public virtual CustomNavigationPoint GetPoint()` — chamadores (il-index): `GClass135::FindPoint`, `GClass135::method_16`
  - `method_13` (`GClass135.cs:224`): `public CustomNavigationPoint method_13()` — chamadores (il-index): `GClass135::GetPoint`
  - `method_14` (`GClass135.cs:273`): `public bool method_14(out CustomNavigationPoint cachedPoint)` — chamadores (il-index): `GClass135::method_13` ×2
  - `method_15` (`GClass135.cs:302`): `public bool method_15(CoverPointMaster.GStruct10? friendClose, out CustomNavigationPoint point)` — chamadores (il-index): `GClass135::method_13` ×2
  - `method_16` (`GClass135.cs:318`): `public void method_16()` — chamadores (il-index): `GClass135::EndHoldPosition`, `GClass135::GetDecision`, `GClass136::GetDecision`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass143` — Seguidor Bully protege

`GClass143.cs`, 31 linhas, herda de `GClass142`. Declaração: `public class GClass143 : GClass142` (`GClass143.cs:5`), corpo até `:31`.

`FollowerBullyProtectLayer` (`Name()` `Follower bully`, 31 linhas, herda de `GClass142`, a `PmcLayer`). Só especializa a lógica de PMC para o seguidor do Reshala.

- **Criação:** construtor chamado por (il-index): `GClass332::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (goalEnemy != null && Time.time - goalEnemy.GroupInfo.LastChangeVisionTime > 1.5f && (ProtectWantKill() & ProtectCareKill()))` (`GClass143.cs:25`)
- **Métodos:**
  - `GClass143` (`GClass143.cs:7`): `public GClass143(BotOwner bot, int priority)`
  - `Name` (`GClass143.cs:12`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass143.cs:17`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass144` — Segurança do Gluhar

`GClass144.cs`, 157 linhas, herda de `GClass142`. Declaração: `public class GClass144 : GClass142` (`GClass144.cs:6`), corpo até `:157`.

`FollowerGluharFightProtectLayer` (`Name()` `SecurityGluhar`, 157 linhas, herda de `GClass142`). Segurança do Gluhar: ataca em movimento, segura posição e atira do lugar (`attackMoving`, `holdPosition`, `shootFromPlace`).

- **Criação:** construtor chamado por (il-index): `GClass338::.ctor`, `GClass340::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Float_11 < Time.time) || Gclass453_0 == null)` (`GClass144.cs:62`), `Float_11 = Time.time + 3f;` (`GClass144.cs:70`)
- **Estado:**
  - `Gclass453_0` (`GClass144.cs:9`): `public GClass453<GClass435> Gclass453_0;`
  - `CustomNavigationPoint_2` (`GClass144.cs:12`): `public CustomNavigationPoint CustomNavigationPoint_2;`
  - `Float_11` (`GClass144.cs:15`): `public float Float_11;`
- **Métodos:**
  - `GClass144` (`GClass144.cs:17`): `public GClass144(BotOwner bot, int priority)`
  - `Name` (`GClass144.cs:23`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass144.cs:28`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `FightAtHome` (`GClass144.cs:51`): `public bool FightAtHome()` — chamadores (il-index): `GClass144::EndHoldPosition`, `GClass144::method_20`
  - `CalcInnerCover` (`GClass144.cs:60`): `public void CalcInnerCover()` — chamadores (il-index): **nenhum**
  - `ProtectWantKill` (`GClass144.cs:92`): `public override bool ProtectWantKill()` — chamadores (il-index): **nenhum**
  - `ProtectCareKill` (`GClass144.cs:98`): `public override bool ProtectCareKill()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass144.cs:103`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass144.cs:112`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass144.cs:152`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass147` — Sanitar chefe luta

`GClass147.cs`, 84 linhas, herda de `GClass146`. Declaração: `public class GClass147 : GClass146` (`GClass147.cs:5`), corpo até `:84`.

`BossSanitarFightLayer` (`Name()` `BossSanitarFight`, 84 linhas, herda de `GClass146`). Dá a decisão `healAnotherTarget` (curar um aliado) além da lógica da classe-mãe.

- **Criação:** construtor chamado por (il-index): `GClass317::.ctor`, `GClass361::.ctor`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `BotOwner_0.HealAnotherTarget.OnHealAsked += method_38;` (`GClass147.cs:35`), `BotOwner_0.HealAnotherTarget.OnHealAsked -= method_38;` (`GClass147.cs:81`)
- **Estado:**
  - `Bool_12` (`GClass147.cs:8`): `public bool Bool_12;`
- **Métodos:**
  - `GClass147` (`GClass147.cs:10`): `public GClass147(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass147.cs:15`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass147.cs:24`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass147.cs:29`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `FindPointForFight` (`GClass147.cs:49`): `public override CustomNavigationPoint FindPointForFight(bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `method_38` (`GClass147.cs:74`): `public void method_38(IPlayer obj)` — chamadores (il-index): `GClass147::Dispose` (ponteiro), `GClass147::OnActivate` (ponteiro)
  - `Dispose` (`GClass147.cs:79`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass148` — Sanitar seguidor luta

`GClass148.cs`, 83 linhas, herda de `GClass146`. Declaração: `public class GClass148 : GClass146` (`GClass148.cs:6`), corpo até `:83`.

`FollowerSanitarFightLayer` (`Name()` `FlSanFight`, 83 linhas, herda de `GClass146`). Versão do seguidor; sem decisão própria.

- **Criação:** construtor chamado por (il-index): `GClass333::.ctor`
- **Estado:**
  - `Float_41` (`GClass148.cs:9`): `public const float Float_41 = 15f;`
- **Métodos:**
  - `GClass148` (`GClass148.cs:11`): `public GClass148(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass148.cs:16`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass148.cs:25`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `FindPointForFight` (`GClass148.cs:30`): `public override CustomNavigationPoint FindPointForFight(bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `SetCorePosition` (`GClass148.cs:67`): `public void SetCorePosition(Vector3 followersPositionValue)` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass148.cs:71`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass149` — Sanitar alvo

`GClass149.cs`, 93 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass149(BotOwner bot, int priority) : BaseLogicLayerSimpleAbstractClass(bot, priority)` (`GClass149.cs:6`), corpo até `:93`.

`SanitarTargetLayer` (`Name()` `SanitarGoal`, 93 linhas). Sem inimigo, cura (`heal`) e usa estimulantes (`healStimulators`).

- **Criação:** construtor chamado por (il-index): `GClass317::.ctor`, `GClass333::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 < Time.time)` (`GClass149.cs:43`), `Float_3 = Time.time + GClass856.GreateRandom(Float_4);` (`GClass149.cs:45`)
- **Estado:**
  - `Ginterface7_0` (`GClass149.cs:9`): `public GInterface7 Ginterface7_0;`
  - `Float_3` (`GClass149.cs:12`): `public float Float_3;`
  - `Float_4` (`GClass149.cs:15`): `public float Float_4 = 60f;`
- **Métodos:**
  - `SetBossData` (`GClass149.cs:17`): `public void SetBossData(GInterface7 bossData)` — chamadores (il-index): `GClass149::OnActivate`, `GClass333::SetBossSanitar`
  - `OnActivate` (`GClass149.cs:22`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass149.cs:55`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass149.cs:64`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass149.cs:69`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass49` — Boar evita granada

`GClass49.cs`, 76 linhas, herda de `GClass48`. Declaração: `public class GClass49 : GClass48` (`GClass49.cs:9`), corpo até `:76`.

`BoarAvoidDangerLayer` (`Name()` `BoarGrenadeDanger`, 76 linhas, herda de `GClass48`, a `AvoidDangerLayer`). Versão da fuga de granada do Boar; filtra pontos de cobertura marcados `forFollowers`.

- **Criação:** construtor chamado por (il-index): `GClass312::.ctor`, `GClass331::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_4 = Time.time + 30f;` (`GClass49.cs:44`), `if (Float_4 < Time.time)` (`GClass49.cs:51`), `Float_4 = Time.time + 30f;` (`GClass49.cs:53`)
  - Laços: `foreach (GroupPoint item in list_)` (`GClass49.cs:59`)
  - Alocações: `List_0 = GClass856.Shuffle(BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Where((GroupPoint x) => x.Special.HasFlag …` (`GClass49.cs:42`)
- **Estado:**
  - `List_0` (`GClass49.cs:26`): `public List<GroupPoint> List_0;`
  - `Bool_4` (`GClass49.cs:29`): `public bool Bool_4;`
  - `Float_4` (`GClass49.cs:32`): `public float Float_4;`
- **Métodos:**
  - `GClass49` (`GClass49.cs:34`): `public GClass49(BotOwner bot, int priority)`
  - `method_20` (`GClass49.cs:40`): `public void method_20()` — chamadores (il-index): `GClass49::.ctor`
  - `FindPoint` (`GClass49.cs:47`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `Name` (`GClass49.cs:72`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

### `Class211` (aninhada em `GClass49`) — Fechamento do compilador

`GClass49.cs`, 76 linhas. Declaração: `public class Class211` (`GClass49.cs:13`), corpo até `:23`.

Classe de fechamento gerada pelo compilador: filtro estático em cache que aceita o ponto de cobertura marcado `ECoverPointSpecial.forFollowers`. Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass49/Class211::.cctor`
- **Estado:**
  - `class211_0` (`GClass49.cs:15`): `public static readonly Class211 class211_0 = new Class211();`
  - `func_0` (`GClass49.cs:17`): `public static Func<GroupPoint, bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass49.cs:19`): `public bool method_0(GroupPoint x)` — chamadores (il-index): `GClass49::method_20` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass54` — Boar chefe patrulha

`GClass54.cs`, 15 linhas, herda de `GClass53`. Declaração: `public class GClass54 : GClass53` (`GClass54.cs:4`), corpo até `:15`.

`BossBoarPatrolLayer` (`Name()` `BsBoarPatrol`, 15 linhas, herda de `GClass53`). Só especializa a patrulha do Boar.

- **Criação:** construtor chamado por (il-index): `GClass312::.ctor`
- **Métodos:**
  - `GClass54` (`GClass54.cs:6`): `public GClass54(BotOwner bot, int priority)`
  - `Name` (`GClass54.cs:11`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass56` — Boar chefe luta

`GClass56.cs`, 173 linhas, herda de `GClass55`. Declaração: `public class GClass56 : GClass55` (`GClass56.cs:6`), corpo até `:173`.

`BoarFightAbstractLayer` (`Name()` `BossBoarFight`, 173 linhas, herda de `GClass55`). Luta do Boar: ataca em movimento com supressão (`attackMovingWithSuppress`), suprime (`suppressFire`) e segura posição.

- **Criação:** construtor chamado por (il-index): `GClass312::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!(Float_7 < Time.time))` (`GClass56.cs:73`), `if (Float_5 - Float_6 > 5f && BotOwner_0.Memory.IsInCover && Time.time - BotOwner_0.Memory.ComeToCoverTime > 5f)` (`GClass56.cs:75`), `Float_7 = Time.time + 10f;` (`GClass56.cs:77`), `if (Time.time - Float_8 > 4f)` (`GClass56.cs:86`), `if (CustomNavigationPoint_0 != null && CustomNavigationPoint_0.CanIShootToEnemy && BotOwner_0.Memory.IsInCover && BotOwner_0.Memor …` (`GClass56.cs:99`), `if (Time.time - BotOwner_0.Memory.ComeToCoverTime > 3f && method_20())` (`GClass56.cs:119`), `if (Time.time - BotOwner_0.Memory.GoalEnemy.TimeLastSeen > 20f)` (`GClass56.cs:145`), `if (goalEnemy.HaveSeenPersonal && Time.time - Float_8 > 10f)` (`GClass56.cs:150`), `float num = Time.time - BotOwner_0.Memory.GoalEnemy.TimeLastSeen;` (`GClass56.cs:159`), `return Time.time - BotOwner_0.Memory.LastTimeHit < 10f;` (`GClass56.cs:164`)
  - Inscrições em evento: `BotOwner_0.ShootData.OnTriggerPressed += method_18;` (`GClass56.cs:66`), `BotOwner_0.BotPersonalStats.OnHitTarget += method_17;` (`GClass56.cs:67`), `BotOwner_0.ShootData.OnTriggerPressed -= method_18;` (`GClass56.cs:169`), `BotOwner_0.BotPersonalStats.OnHitTarget -= method_17;` (`GClass56.cs:170`)
- **Estado:**
  - `CAN_SPRESS_DELTA_SEEN` (`GClass56.cs:8`): `public const float CAN_SPRESS_DELTA_SEEN = 20f;`
  - `DIST_BOSS_CAN_ATTACK` (`GClass56.cs:10`): `public const float DIST_BOSS_CAN_ATTACK = 15f;`
  - `SUPPRESS_PERIOD` (`GClass56.cs:12`): `public const float SUPPRESS_PERIOD = 10f;`
  - `Float_4` (`GClass56.cs:15`): `public const float Float_4 = 5f;`
  - `Float_5` (`GClass56.cs:18`): `public float Float_5;`
  - `Float_6` (`GClass56.cs:21`): `public float Float_6;`
  - `Float_7` (`GClass56.cs:24`): `public float Float_7;`
  - `Float_8` (`GClass56.cs:27`): `public float Float_8;`
- **Métodos:**
  - `GClass56` (`GClass56.cs:29`): `public GClass56(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass56.cs:54`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass56.cs:59`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass56.cs:64`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass56.cs:71`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndSuppressFire` (`GClass56.cs:84`): `public override AICoreActionEndStruct EndSuppressFire()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass56.cs:93`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass56.cs:133`): `public void method_17(IPlayer arg1, DamageInfoStruct arg2, EBodyPart arg3)` — chamadores (il-index): `GClass56::Dispose` (ponteiro), `GClass56::OnActivate` (ponteiro)
  - `method_18` (`GClass56.cs:138`): `public void method_18()` — chamadores (il-index): `GClass56::Dispose` (ponteiro), `GClass56::OnActivate` (ponteiro)
  - `method_19` (`GClass56.cs:143`): `public bool method_19()` — chamadores (il-index): `GClass56::EndHoldPosition`, `GClass56::GetDecision`
  - `method_20` (`GClass56.cs:157`): `public bool method_20()` — chamadores (il-index): `GClass56::EndHoldPosition` ×2
  - `Dispose` (`GClass56.cs:167`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass57` — Boar atirador inimigo

`GClass57.cs`, 148 linhas, herda de `GClass55`. Declaração: `public class GClass57 : GClass55` (`GClass57.cs:6`), corpo até `:148`.

`BoarSniperEnemyLayer` (`Name()` `BoarSnEn`, 148 linhas, herda de `GClass55`). Atirador de elite do Boar: `dogFight`, cobertura e tiro do lugar.

- **Criação:** construtor chamado por (il-index): `GClass313::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_4 < Time.time)` (`GClass57.cs:80`), `Float_4 = Time.time + 3f;` (`GClass57.cs:82`), `if (CustomNavigationPoint_0 != null && CustomNavigationPoint_0.CanIShootToEnemy && BotOwner_0.Memory.IsInCover && BotOwner_0.Memor …` (`GClass57.cs:127`)
- **Estado:**
  - `Float_4` (`GClass57.cs:9`): `public float Float_4;`
- **Métodos:**
  - `GClass57` (`GClass57.cs:23`): `public GClass57(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass57.cs:51`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass57.cs:56`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndDogFight` (`GClass57.cs:61`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass57.cs:66`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass57.cs:91`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndLayNode` (`GClass57.cs:100`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass57.cs:117`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass59` — Boar atirador alvo

`GClass59.cs`, 51 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass59 : BaseLogicLayerSimpleAbstractClass` (`GClass59.cs:4`), corpo até `:51`.

`BoarSniperTargetLayer` (`Name()` `Boar sn tg`, 51 linhas). Sem inimigo, corre ao abrigo e segura posição.

- **Criação:** construtor chamado por (il-index): `GClass313::.ctor`
- **Métodos:**
  - `GClass59` (`GClass59.cs:6`): `public GClass59(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass59.cs:20`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass59.cs:25`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass59.cs:30`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass60` — Bully chefe

`GClass60.cs`, 71 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass60 : BaseLogicLayerSimpleAbstractClass` (`GClass60.cs:5`), corpo até `:71`.

`BossBullyLayer` (`Name()` `Bully Layer`, 71 linhas). Camada do chefe Reshala; não tem decisão própria no arquivo (delegadas à classe-mãe).

- **Criação:** construtor chamado por (il-index): `GClass314::.ctor`, `GClass61::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (goalEnemy.Person.Side == EPlayerSide.Savage && !BotOwner_0.Memory.IsUnderFire && (BotOwner_0.Memory.LastDamageData == null || …` (`GClass60.cs:26`)
- **Métodos:**
  - `GClass60` (`GClass60.cs:7`): `public GClass60(BotOwner bot, int priority)`
  - `CanUse` (`GClass60.cs:17`): `public virtual bool CanUse()` — chamadores (il-index): `GClass60::ShallUseNow`
  - `EndRunToCover` (`GClass60.cs:34`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass60.cs:43`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `ShallUseNow` (`GClass60.cs:58`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass60.cs:67`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass64` — Gluhar como Killa

`GClass64.cs`, 34 linhas, herda de `GClass62`. Declaração: `public class GClass64 : GClass62` (`GClass64.cs:6`), corpo até `:34`.

`GluharAsKillaLayer` (`Name()` `GluharKilla`, 34 linhas, herda de `GClass62`, a `BossKillaLayer`). Faz o seguidor assaltante do Gluhar usar a lógica de luta do Killa.

- **Criação:** construtor chamado por (il-index): `GClass339::.ctor`
- **Estado:**
  - `Gclass435_0` (`GClass64.cs:9`): `public GClass435 Gclass435_0;`
- **Métodos:**
  - `GClass64` (`GClass64.cs:11`): `public GClass64([NotNull] BotOwner owner, int priority)`
  - `SetBoss` (`GClass64.cs:16`): `public void SetBoss(GClass435 gluhar)` — chamadores (il-index): `GClass339::SetBoss`
  - `ShallUseNow` (`GClass64.cs:21`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass64.cs:30`): `public override string Name()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass66` — Gluhar chefe luta

`GClass66.cs`, 141 linhas, herda de `GClass65`. Declaração: `public class GClass66 : GClass65` (`GClass66.cs:5`), corpo até `:141`.

`BossGluharFightLayer` (`Name()` `BossGlFight`, 141 linhas, herda de `GClass65`). Luta do chefe Gluhar; decisões vêm da classe-mãe.

- **Criação:** construtor chamado por (il-index): `GClass338::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_2 < Time.time)` (`GClass66.cs:64`), `if (Float_2 < Time.time)` (`GClass66.cs:75`), `if (Time.time - goalEnemy.PersonalLastSeenTime < 10f)` (`GClass66.cs:129`)
  - Inscrições em evento: `BotOwner_0.ShootData.OnTriggerPressed -= method_32;` (`GClass66.cs:138`)
- **Métodos:**
  - `GClass66` (`GClass66.cs:7`): `public GClass66(BotOwner bot, int priority)`
  - `ShallUseNow` (`GClass66.cs:12`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass66.cs:21`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass66.cs:26`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass66.cs:36`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndSearch` (`GClass66.cs:42`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass66.cs:55`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_32` (`GClass66.cs:92`): `public void method_32()` — chamadores (il-index): `GClass66::Dispose` (ponteiro)
  - `method_33` (`GClass66.cs:100`): `public bool method_33()` — chamadores (il-index): `GClass66::ManualUpdate`
  - `method_34` (`GClass66.cs:118`): `public bool method_34()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass66.cs:136`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass67` — Gluhar assaltante luta

`GClass67.cs`, 266 linhas, herda de `GClass65`. Declaração: `public class GClass67 : GClass65` (`GClass67.cs:7`), corpo até `:266`.

`FollowerGluharAssaultFightLayer` (`Name()` `GluhAssKilla`, 266 linhas, herda de `GClass65`). Luta do seguidor assaltante: ataca em movimento, atira da cobertura ou do lugar, segura posição.

- **Criação:** construtor chamado por (il-index): `GClass339::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (goalEnemy != null && (!goalEnemy.HaveSeen || Time.time - goalEnemy.PersonalLastSeenTime <= 10f))` (`GClass67.cs:59`), `flag = Time.time - goalEnemy.TimeLastSeen > 4f;` (`GClass67.cs:90`), `if (Float_2 < Time.time)` (`GClass67.cs:136`), `if (base.GClass435_0.AssaultFollowersShallAttack && Time.time - goalEnemy.TimeLastSeen < BotOwner_0.Settings.FileSettings.Boss.GLU …` (`GClass67.cs:143`), `if (!(Float_8 < Time.time))` (`GClass67.cs:214`), `Float_8 = Time.time + 3f;` (`GClass67.cs:220`)
  - Inscrições em evento: `BotOwner_0.ShootData.OnTriggerPressed += method_32;` (`GClass67.cs:47`), `BotOwner_0.ShootData.OnTriggerPressed -= method_32;` (`GClass67.cs:263`)
- **Estado:**
  - `CustomNavigationPoint_2` (`GClass67.cs:10`): `public CustomNavigationPoint CustomNavigationPoint_2;`
  - `Float_8` (`GClass67.cs:13`): `public float Float_8;`
- **Métodos:**
  - `GClass67` (`GClass67.cs:31`): `public GClass67([NotNull] BotOwner owner, int priority)`
  - `OnActivate` (`GClass67.cs:45`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass67.cs:51`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `ShallGoNearBoss` (`GClass67.cs:56`): `public bool ShallGoNearBoss()` — chamadores (il-index): `GClass339::.ctor` (ponteiro), `GClass67::method_34`
  - `ShallUseNow` (`GClass67.cs:66`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass67.cs:75`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EndAttackMoving` (`GClass67.cs:80`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `EndSearch` (`GClass67.cs:99`): `public override AICoreActionEndStruct EndSearch()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass67.cs:112`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass67.cs:125`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_32` (`GClass67.cs:161`): `public void method_32()` — chamadores (il-index): `GClass67::Dispose` (ponteiro), `GClass67::OnActivate` (ponteiro)
  - `method_35` (`GClass67.cs:212`): `public void method_35()` — chamadores (il-index): `GClass67::method_33`
  - `method_36` (`GClass67.cs:239`): `public bool method_36()` — chamadores (il-index): `GClass67::method_33`
  - `method_37` (`GClass67.cs:249`): `public void method_37()` — chamadores (il-index): `GClass67::ManualUpdate`
  - `Dispose` (`GClass67.cs:261`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass68` — Gluhar batedor luta

`GClass68.cs`, 39 linhas, herda de `GClass65`. Declaração: `public class GClass68 : GClass65` (`GClass68.cs:6`), corpo até `:39`.

`FollowerGluharScoutFightLayer` (`Name()` `FlGlScout`, 39 linhas, herda de `GClass65`). Versão do batedor; sem decisão própria.

- **Criação:** construtor chamado por (il-index): `GClass341::.ctor`
- **Estado:**
  - `Bool_4` (`GClass68.cs:9`): `public bool Bool_4;`
- **Métodos:**
  - `GClass68` (`GClass68.cs:11`): `public GClass68([NotNull] BotOwner owner, int priority)`
  - `ShallAttack` (`GClass68.cs:16`): `public void ShallAttack(bool val)` — chamadores (il-index): `GClass341::method_10`
  - `Name` (`GClass68.cs:21`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass68.cs:26`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass90` — Gluhar alvo

`GClass90.cs`, 137 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass90 : BaseLogicLayerSimpleAbstractClass` (`GClass90.cs:7`), corpo até `:137`.

`GluharTargetLayer` (`Name()` `GlGoal`, 137 linhas). Sem inimigo: vai ao ponto de cobertura, cura e segura posição.

- **Criação:** construtor chamado por (il-index): `GClass339::.ctor`
- **Estado:**
  - `CustomNavigationPoint_0` (`GClass90.cs:10`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Vector3_0` (`GClass90.cs:13`): `public Vector3 Vector3_0;`
  - `Float_3` (`GClass90.cs:16`): `public float Float_3;`
  - `Gclass435_0` (`GClass90.cs:20`): `public GClass435 Gclass435_0;`
- **Métodos:**
  - `GClass90` (`GClass90.cs:36`): `public GClass90(BotOwner bot, int priority)`
  - `SetBoss` (`GClass90.cs:41`): `public void SetBoss(GClass435 gluhar)` — chamadores (il-index): `GClass339::SetBoss`
  - `ShallUseNow` (`GClass90.cs:89`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass90.cs:98`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass90.cs:103`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass90.cs:117`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## `GClass91` — Fica perto do chefe

`GClass91.cs`, 92 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public class GClass91 : BaseLogicLayerSimpleAbstractClass` (`GClass91.cs:6`), corpo até `:92`.

`HoldNearBossLayer` (`Name()` `HoldNearBoss`, 92 linhas). O seguidor-segurança fica perto do chefe, cura e corre ao abrigo.

- **Criação:** construtor chamado por (il-index): `GClass340::.ctor`, `GClass92::.ctor`
- **Métodos:**
  - `GClass91` (`GClass91.cs:8`): `public GClass91(BotOwner bot, int priority)`
  - `FindPoint` (`GClass91.cs:40`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): `GClass92::FindPoint`
  - `ShallUseNow` (`GClass91.cs:46`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `Name` (`GClass91.cs:55`): `public override string Name()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass91.cs:60`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `method_13` (`GClass91.cs:84`): `public Vector3 method_13()` — chamadores (il-index): `GClass91::FindPoint`, `GClass91::GetDecision`
- **Para o Cortex:** ficar no vanilla (boss/evento); o Cortex não toca nesta camada

## 4. Respostas às perguntas do briefing

Sem briefing do Gemini (dispensado). Perguntas do bloco: **(1) Alguma camada de boss é alvo de patch de mod?** Não. **(2) Qual família traz ideias táticas?** O Partisan (tipo de inimigo, espreita furtiva, minas). **(3) Custo?** Nada relevante: consultas a `EnemyInfo`, `MinesData` e pontos de grupo, sem laços pesados nem física por frame.

## 5. Divergências com os docs do repositório

nenhuma

## 6. Achados candidatos e hipóteses

1. ⚠️ HIPÓTESE: as classes-mãe `GClass102`, `GClass103`, `GClass125`, `GClass142`, `GClass146`, `GClass55`, `GClass65` ficam fora deste bloco; o que cada filha herda não foi lido aqui. 2. ❓ Partisan: o efeito em jogo da espreita e das minas não foi testado. 3. ✅ Nada vaza.
