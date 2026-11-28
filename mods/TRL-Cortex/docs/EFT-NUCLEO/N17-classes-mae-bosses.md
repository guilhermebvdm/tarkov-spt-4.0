---
title: EFT núcleo — N17 — Classes-mãe das camadas de boss
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: catálogo enxuto (revisor Claude, aguardando validação)
executor: Claude (leitura e descrição por tipo; esqueleto por script)
---

# EFT núcleo — N17 — Classes-mãe das camadas de boss

> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.


## 1. Resumo

Dezesseis classes **abstratas** que são a base das camadas de boss dos blocos N13–N16 (os "pais" que faltavam do grupo C0) e dois fechamentos do compilador. Elas fornecem o que as camadas filhas compartilham: **como cada decisão termina** (`End*`: `EndRunToCover`, `EndHoldPosition`, `EndShootFromPlace`…), escolha de ponto de cobertura (`FindPoint`) com regras do boss (ponto "para seguidores", "perto do chefe", "mesmo lugar") e dados da lógica de chefe. **O que importa para o Cortex:** (a) tudo fica no vanilla; (b) o padrão de **fim de decisão por condição** (`End*` devolve `AICoreActionEndStruct` com um motivo textual) é o jeito do jogo de interromper ações, e o Cortex precisa oferecer o equivalente nos seus nós; (c) a **formação de seguidores por ângulo** da `GClass51` (seguidor `i` de `n` ocupa `i/n × 360°` em torno do chefe, `GClass51.cs:85-105`) é um padrão simples e barato de formação. **Achados:** 1. ✅ Todas as inscrições de evento destas classes são desfeitas no `Dispose` (`GClass102.cs:78`/`:114`, `GClass146.cs:223-225`/`:1013-1015`, `GClass168.cs:65`/`:210`): sem vazamento. 2. ✅ `GClass157` repete a contagem de inimigos do Killa (`GClass62`): mesmos limites `KILLA_*`, com cache de 3 s (`GClass157.cs:33-59`). 3. ✅ `GClass146.DEBUG_ALWAYS_NOASK_HEAL = true` (`GClass146.cs:111`) é um flag de depuração ligado no jogo final: força `healByAnother = false`, então o Sanitar nunca pede cura a outro por esse caminho (`GClass146.cs:852`). 4. ✅ `GClass109` (Kolontay) aplica `AddMisfireEffect(5f)` na arma do inimigo a menos de 10 m ao fim do golpe corpo a corpo, no máximo a cada 4 s (`GClass109.cs:54-66`, `AddMisfireEffect` em `:63`): mecânica de boss. 5. ✅ `GClass168.method_14` (Zryachiy) aplica dano de bala direto no colisor da cabeça do alvo, sem projétil, com penetração 100 se `lethal` (`GClass168.cs:95-129`).

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `GClass102` | `FindPoint` ← `GClass103::FindPoint` | camada | Instanciada pelas filhas `GClass103`/`GClass106`; `FindPoint` roda a cada busca de cobertura. |
| `GClass103` | `OnActivate` ← `GClass104::OnActivate`; `SetCorePosition` ← `BossKojaniyBrainClass::SetCorePosition`, `GClass357::SetCorePosition` | outro | Cada `End*` roda a cada frame enquanto a decisão correspondente está ativa. |
| `GClass108` | `EndDogFight` ← `GClass115::EndDogFight`; `EndRunToCover` ← `GClass109::EndRunToCover`, `GClass116::EndRunToCover`; `method_14` ← `GClass109::EndRunToCover`, `GClass110::method_20`, `GClass112::EndRunToCover`, `GClass116::EndRunToCover` | camada, outro | `End*` a cada frame enquanto a decisão está ativa. |
| `GClass109` | `EndOneMeleeAttack` ← `GClass110::EndOneMeleeAttack`; `method_17` ← `GClass110::method_23`, `GClass111::method_20` | camada, outro | `End*` a cada frame; o golpe é tentado quando `Float_8 < Time.time`. |
| `GClass125` | `method_13` ← `GClass127::EndHoldPosition`, `GClass127::GetDecision`; `method_14` ← `GClass126::GetDecision`, `GClass127::GetDecision`, `GClass128::GetDecision`; `method_15` ← `GClass126::GetDecision`, `GClass127::GetDecision` | camada | A cada frame quando a filha decide. |
| `GClass146` | `OnActivate` ← `GClass147::OnActivate`; `SetBossData` ← `GClass147::OnActivate`, `GClass333::SetBossSanitar`; `ForceRecalcShootPos` ← `GClass317::ForceRecalcShootPos`, `GClass333::ForceRecalcShootPos`; `method_14` ← `GClass147::FindPointForFight`, `GClass148::FindPointForFight`; `method_15` ← `GClass148::EndHoldPosition`; `method_16` ← `GClass148::EndHoldPosition`; e mais 3 métodos | outro, camada | Camada ativa: `GetDecision` a cada frame. Cura checada a cada 5 s. |
| `GClass150` | `GetPlaceId` ← `GClass138::IsPointGood`, `GClass138::method_17`, `GClass153::FindPoint`; `UpdatePlaceInfo` ← `GClass153::FindPoint` | outro, camada | Chamado sob demanda pelas filhas de seita. |
| `GClass157` | `method_13` ← `GClass159::EndOneMeleeAttack`, `GClass159::GetDecision`, `GClass162::EndOneMeleeAttack`, `GClass162::GetDecision` +1 | camada, outro | Cache de 3 s; recalcula percorrendo `EnemyInfos`. |
| `GClass167` | `method_13` ← `GClass173::ShallUseNow` | camada | Resolvida uma vez e guardada. |
| `GClass168` | `FindPoint` ← `GClass170::FindPoint`, `GClass172::FindPoint`; `method_15` ← `GClass170::GetDecision`, `GClass172::GetDecision`; `method_16` ← `GClass170::method_21`; `Dispose` ← `GClass169::Dispose`, `GClass170::Dispose`, `GClass171::Dispose` | camada, outro | Assina o gatilho no construtor; `End*`/decisão a cada frame. |
| `GClass50` | só ciclo de vida ou nenhuma | — | Constrói no construtor; sem custo contínuo. |
| `GClass51` | `method_15` ← `GClass52::.ctor`, `GClass52::FindPoint`, `GClass53::.ctor`, `GClass53::FindPoint`; `EndHoldPosition` ← `GClass52::EndHoldPosition` | outro, camada | `ShallUseNow` sempre `true`; `GetDecision` a cada frame. |
| `GClass55` | `method_15` ← `GClass56::EndHoldPosition`, `GClass57::EndHoldPosition`, `GClass58::EndHoldPosition`, `GClass58::GetDecision` | camada | `FindPoint` a cada busca de cobertura. |
| `GClass65` | `SetBoss` ← `GClass339::SetBoss`, `GClass66::OnActivate` | outro | Define o boss uma vez. |
| `GClass76` | `method_15` ← `GClass77::EndHoldPosition`, `GClass77::EndShootFromPlace`, `GClass78::EndHoldPosition`; `GetShootPoint` ← `GClass77::EndHoldPosition`, `GClass77::EndShootFromPlace`, `GClass78::EndHoldPosition` | camada | `method_13` a cada decisão. |
| `GClass95` | só ciclo de vida ou nenhuma | — | Propriedade lida sob demanda, com `try/catch`. |

## 3. Catálogo

## `GClass102` — Base Kojaniy (cuidar de posições)

`GClass102.cs`, 118 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass102 : BaseLogicLayerSimpleAbstractClass` (`GClass102.cs:8`), corpo até `:118`.

`GClass102`, abstrata (`BaseLogicLayerSimpleAbstractClass`). Monta o conjunto de **posições a vigiar** (`GetCarePos`): sem ataque e sem inimigo vigia a posição de cuidado; com inimigo que sumiu há mais de `KOJANIY_TAKE_CARE_ABOULT_ENEMY_DELTA`, vigia essa posição e a última do inimigo. Assina `OnThrowRequest` do chefe (`:78`) e cancela no `Dispose` (`:114`). Filhas deixam `ShallAttack` abstrato.

- **Criação:** criada no construtor do cérebro (ver tabela 00a)
- **Fatos copiados do código (não editar):**
  - Temporizadores: `else if (goalEnemy != null && Time.time - goalEnemy.TimeLastSeen > BotOwner_0.Settings.FileSettings.Boss.KOJANIY_TAKE_CARE_ABOULT_ …` (`GClass102.cs:65`)
  - Inscrições em evento: `GInterface6_0.OnThrowRequest += method_15;` (`GClass102.cs:78`), `GInterface6_0.OnThrowRequest -= method_15;` (`GClass102.cs:114`)
  - Laços: `foreach (BotOwner key in GInterface6_0.FollowersPositions().Keys)` (`GClass102.cs:88`)
  - Alocações: `hashSet = new HashSet<Vector3> { Nullable_1.Value };` (`GClass102.cs:62`)
- **Estado:**
  - `Nullable_1` (`GClass102.cs:11`): `public Vector3? Nullable_1;`
  - `Vector3_0` (`GClass102.cs:14`): `public Vector3 Vector3_0;`
  - `Ginterface6_0` (`GClass102.cs:18`): `public GInterface6 Ginterface6_0;`
- **Métodos:**
  - `GClass102` (`GClass102.cs:34`): `public GClass102(BotOwner bot, int priority)`
  - `SetCarePosition` (`GClass102.cs:39`): `public void SetCarePosition(Vector3 lootPosition)` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass102.cs:44`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): `GClass103::FindPoint`
  - `GetCarePos` (`GClass102.cs:50`): `public HashSet<Vector3> GetCarePos(HashSet<Vector3> prevPositions)` — chamadores (il-index): `GClass102::FindPoint`
  - `method_13` (`GClass102.cs:74`): `public void method_13(GInterface6 bossData)` — chamado por despacho virtual (o il-index não resolve)
  - `ShallAttack` (`GClass102.cs:81`): `public abstract bool ShallAttack();` — chamado por despacho virtual (o il-index não resolve)
  - `method_14` (`GClass102.cs:83`): `public bool method_14()` — chamado por despacho virtual (o il-index não resolve)
  - `method_15` (`GClass102.cs:100`): `public void method_15()` — chamadores (il-index): `GClass102::Dispose` (ponteiro), `GClass102::method_13` (ponteiro)
  - `Dispose` (`GClass102.cs:110`): `public override void Dispose()` — chamado por despacho virtual (o il-index não resolve)
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass103` — Kojaniy: fim das decisões

`GClass103.cs`, 484 linhas, herda de `GClass102`. Declaração: `public abstract class GClass103 : GClass102` (`GClass103.cs:8`), corpo até `:484`.

`GClass103`, abstrata, 484 linhas, herda de `GClass102`. Reúne as condições de término das decisões do grupo do Kojaniy (`EndRunToCover`, `EndHoldPosition`, `EndGoToCoverPoint`, `EndAttackMoving`, `EndLayNode`…) e as noções de "todos prontos" (`IAmReady`, `IsEverybodyRun`) e "cobertura boa para correr" (`IsCoverGoodForRun`).

- **Criação:** construtor chamado por (il-index): `GClass104::.ctor`, `GClass105::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_12 < Time.time)` (`GClass103.cs:150`), `Float_12 = Time.time + 1f;` (`GClass103.cs:152`), `if (Time.time - BotOwner_0.Memory.GoalEnemy.TimeLastSeenReal > BotOwner_0.Settings.FileSettings.Boss.KOJANIY_TAKE_CARE_ABOULT_ENEM …` (`GClass103.cs:171`), `if (Float_2 < Time.time)` (`GClass103.cs:190`), `if (Time.time - BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal > 9f)` (`GClass103.cs:245`), `if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 9f)` (`GClass103.cs:263`), `if (Time.time - BotOwner_0.ShootData.LastTriggerPressd > 9f)` (`GClass103.cs:278`), `if (goalEnemy != null && Time.time - goalEnemy.PersonalLastShootTime < 5f)` (`GClass103.cs:296`), `Vector3 point = ((BotOwner_0.Memory.GoalEnemy == null) ? GetTargetToLook() : (Nullable_1.HasValue ? ((Time.time - Float_9 < 3f) ? …` (`GClass103.cs:305`), `if (Float_11 < Time.time && !method_16())` (`GClass103.cs:311`), `Float_11 = Time.time + 1.2f;` (`GClass103.cs:313`), `if (Time.time - BotOwner_0.Memory.ComeToCoverTime >= 6f)` (`GClass103.cs:330`) e mais 8
- **Estado:**
  - `Float_3` (`GClass103.cs:11`): `public const float Float_3 = 6f;`
  - `Float_4` (`GClass103.cs:14`): `public const float Float_4 = 10000f;`
  - `Float_5` (`GClass103.cs:17`): `public const float Float_5 = 9f;`
  - `Float_6` (`GClass103.cs:20`): `public const float Float_6 = 10f;`
  - `Float_7` (`GClass103.cs:23`): `public const float Float_7 = 2f;`
  - `Float_8` (`GClass103.cs:26`): `public const float Float_8 = 2f;`
  - `_haveGoodCover` (`GClass103.cs:28`): `public bool _haveGoodCover;`
  - `IAmReady` (`GClass103.cs:30`): `public bool IAmReady;`
  - `IsCurPosGood` (`GClass103.cs:32`): `public bool IsCurPosGood;`
  - `Float_9` (`GClass103.cs:35`): `public float Float_9;`
  - `Vector3_1` (`GClass103.cs:38`): `public Vector3 Vector3_1;`
  - `Float_10` (`GClass103.cs:41`): `public float Float_10;`
  - `Float_11` (`GClass103.cs:44`): `public float Float_11;`
  - `Float_12` (`GClass103.cs:47`): `public float Float_12;`
- **Métodos:**
  - `GClass103` (`GClass103.cs:49`): `public GClass103([NotNull] BotOwner owner, int priority)`
  - `FindPoint` (`GClass103.cs:54`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `OnActivate` (`GClass103.cs:104`): `public override void OnActivate()` — chamadores (il-index): `GClass104::OnActivate`
  - `IsCoverGoodForRun` (`GClass103.cs:109`): `public bool IsCoverGoodForRun([CanBeNull] CustomNavigationPoint targetCustomNavigPoint)` — chamadores (il-index): **nenhum**
  - `SetCorePosition` (`GClass103.cs:122`): `public void SetCorePosition(Vector3 corePos)` — chamadores (il-index): `BossKojaniyBrainClass::SetCorePosition`, `GClass357::SetCorePosition`
  - `EndShootFromCover` (`GClass103.cs:127`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `GetTargetToLook` (`GClass103.cs:136`): `public abstract Vector3 GetTargetToLook();` — chamadores (il-index): `GClass103::method_17`
  - `CanSearchEnemy` (`GClass103.cs:138`): `public override bool CanSearchEnemy()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass103.cs:143`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass103.cs:161`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass103.cs:179`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): **nenhum**
  - `EndLayNode` (`GClass103.cs:206`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
  - `EndGoToCoverPoint` (`GClass103.cs:221`): `public override AICoreActionEndStruct EndGoToCoverPoint()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass103.cs:235`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndGoToEnemy` (`GClass103.cs:252`): `public override AICoreActionEndStruct EndGoToEnemy()` — chamadores (il-index): **nenhum**
  - `IsEverybodyRun` (`GClass103.cs:274`): `public abstract bool IsEverybodyRun();` — chamadores (il-index): `GClass103::method_25`
  - `EndAttackMoving` (`GClass103.cs:276`): `public override AICoreActionEndStruct EndAttackMoving()` — chamadores (il-index): **nenhum**
  - `method_16` (`GClass103.cs:293`): `public bool method_16()` — chamadores (il-index): `GClass103::EndShootFromCover`, `GClass103::GetDecision`, `GClass103::method_18`
  - `method_17` (`GClass103.cs:303`): `public ShootPointClass method_17()` — chamadores (il-index): `GClass103::method_18`, `GClass103::method_22`
  - `method_18` (`GClass103.cs:309`): `public void method_18()` — chamadores (il-index): `GClass103::GetDecision`
  - `method_22` (`GClass103.cs:397`): `public void method_22()` — chamadores (il-index): `GClass103::EndRunToCover`, `GClass103::method_25`
  - `method_24` (`GClass103.cs:446`): `public bool method_24()` — chamadores (il-index): `GClass103::EndRunToEnemy`, `GClass103::method_19`, `GClass103::method_23`
  - `method_26` (`GClass103.cs:469`): `public BotLogicDecision method_26()` — chamadores (il-index): `GClass103::method_23`
  - `method_27` (`GClass103.cs:479`): `public void method_27(CustomNavigationPoint point)` — chamadores (il-index): `GClass103::method_18` (ponteiro)
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass108` — Base Kolontay (fim de decisões)

`GClass108.cs`, 90 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass108 : BaseLogicLayerSimpleAbstractClass` (`GClass108.cs:6`), corpo até `:90`.

`GClass108`, abstrata, 90 linhas. Condições de término de `dogFight` e `runToCover` para o grupo do Kolontay.

- **Criação:** construtor chamado por (il-index): `GClass109::.ctor`, `GClass112::.ctor`, `GClass114::.ctor`, `GClass115::.ctor`, `GClass116::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - goalEnemy.LastChangeVisionTypeTime < 1f)` (`GClass108.cs:37`), `if (Time.time < Float_4 + Float_3)` (`GClass108.cs:46`), `if (Float_5 > Time.time)` (`GClass108.cs:55`)
- **Estado:**
  - `Float_3` (`GClass108.cs:9`): `public float Float_3 = 5f;`
  - `Float_4` (`GClass108.cs:12`): `public float Float_4;`
  - `Float_5` (`GClass108.cs:15`): `public float Float_5;`
- **Métodos:**
  - `GClass108` (`GClass108.cs:17`): `public GClass108(BotOwner bot, int priority)`
  - `EndDogFight` (`GClass108.cs:22`): `public override AICoreActionEndStruct EndDogFight()` — chamadores (il-index): `GClass115::EndDogFight`
  - `EndRunToCover` (`GClass108.cs:63`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): `GClass109::EndRunToCover`, `GClass116::EndRunToCover`
  - `method_14` (`GClass108.cs:73`): `public bool method_14()` — chamadores (il-index): `GClass108::EndRunToCover`, `GClass109::EndRunToCover`, `GClass110::method_20`, `GClass112::EndRunToCover`, `GClass116::EndRunToCover`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass109` — Kolontay: corpo a corpo

`GClass109.cs`, 133 linhas, herda de `GClass108`. Declaração: `public abstract class GClass109 : GClass108` (`GClass109.cs:7`), corpo até `:133`.

`GClass109`, abstrata, herda de `GClass108`. Mantém a luta corpo a corpo do Kolontay: usa `oneMeleeAttack` se não há mais de um inimigo a menos de 30 m visto nos últimos 20 s (`method_17`), e ao fim do golpe aplica **`AddMisfireEffect(5f)`** na arma do inimigo a menos de 10 m (`GClass109.cs:54-66`, `AddMisfireEffect` em `:63`), com 15 s de intervalo antes do próximo golpe.

- **Criação:** construtor chamado por (il-index): `GClass110::.ctor`, `GClass111::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_8 < Time.time && !method_17())` (`GClass109.cs:41`), `if (Float_7 < Time.time)` (`GClass109.cs:56`), `Float_7 = Time.time + 4f;` (`GClass109.cs:65`), `Float_8 = Time.time + 15f;` (`GClass109.cs:71`), `if (value.Distance < 30f && Time.time - value.GroupInfo.EnemyLastSeenTimeSense < 20f)` (`GClass109.cs:91`), `if (goalEnemy.Distance > 5f && Time.time - BotOwner_0.Memory.LastTimeHit < 1f)` (`GClass109.cs:110`), `if (Float_6 < Time.time)` (`GClass109.cs:115`), `Float_6 = Time.time + 0.5f;` (`GClass109.cs:117`), `if (Bool_4 && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 2f)` (`GClass109.cs:126`)
  - Laços: `foreach (EnemyInfo value in BotOwner_0.EnemiesController.EnemyInfos.Values)` (`GClass109.cs:89`), `foreach (BotOwner follower in BotOwner_0.Boss.Followers)` (`GClass109.cs:118`)
- **Estado:**
  - `Float_6` (`GClass109.cs:10`): `public float Float_6;`
  - `Float_7` (`GClass109.cs:13`): `public float Float_7;`
  - `Float_8` (`GClass109.cs:16`): `public float Float_8;`
  - `Float_9` (`GClass109.cs:19`): `public float Float_9;`
  - `Gclass459_0` (`GClass109.cs:22`): `public GClass459 Gclass459_0;`
  - `DIST_TO_ATTACK_CLOSE` (`GClass109.cs:24`): `public const float DIST_TO_ATTACK_CLOSE = 15f;`
  - `DIST_TO_GET_HIT_NO_ATTACK` (`GClass109.cs:26`): `public const float DIST_TO_GET_HIT_NO_ATTACK = 5f;`
  - `MAX_ENEMIES_TO_MELEE` (`GClass109.cs:28`): `public const int MAX_ENEMIES_TO_MELEE = 1;`
  - `Bool_4` (`GClass109.cs:31`): `public bool Bool_4;`
- **Métodos:**
  - `GClass109` (`GClass109.cs:33`): `public GClass109(BotOwner bot, int priority)`
  - `EndOneMeleeAttack` (`GClass109.cs:54`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): `GClass110::EndOneMeleeAttack`
  - `EndRunToCover` (`GClass109.cs:76`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass109.cs:86`): `public bool method_17()` — chamadores (il-index): `GClass109::method_16`, `GClass110::method_23`, `GClass111::method_20`
  - `method_18` (`GClass109.cs:103`): `public AICoreActionEndStruct method_18()` — chamadores (il-index): `GClass109::EndOneMeleeAttack`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass125` — Base Partisan (falas e fim)

`GClass125.cs`, 71 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass125 : BaseLogicLayerSimpleAbstractClass` (`GClass125.cs:6`), corpo até `:71`.

`GClass125`, abstrata, 71 linhas. Base das camadas do Partisan: provoca por voz a cada 15–60 s (`method_13`), fala `LowKarmaAttack` se a karma do alvo é menor que 0,5 (`method_14`) e define que `EndRunToCover` termina sob fogo, em cobertura, sem poder correr ou com cobertura avistada.

- **Criação:** construtor chamado por (il-index): `GClass126::.ctor`, `GClass127::.ctor`, `GClass128::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 < Time.time)` (`GClass125.cs:20`), `Float_3 = Time.time + GClass856.Random(15f, 60f);` (`GClass125.cs:22`), `if (Time.time - BotOwner_0.Memory.UnderFireTime < 5f && !BotOwner_0.Memory.IsInCover && goalEnemy.IsVisible && goalEnemy.CanShoot)` (`GClass125.cs:39`)
- **Estado:**
  - `LOW_KARMA` (`GClass125.cs:8`): `public const float LOW_KARMA = 0.5f;`
  - `Float_3` (`GClass125.cs:11`): `public float Float_3;`
- **Métodos:**
  - `GClass125` (`GClass125.cs:13`): `public GClass125(BotOwner bot, int priority)`
  - `method_13` (`GClass125.cs:18`): `public void method_13()` — chamadores (il-index): `GClass127::EndHoldPosition`, `GClass127::GetDecision`
  - `method_14` (`GClass125.cs:27`): `public void method_14()` — chamadores (il-index): `GClass126::GetDecision` ×3, `GClass127::GetDecision` ×3, `GClass128::GetDecision`
  - `method_15` (`GClass125.cs:36`): `public bool method_15()` — chamadores (il-index): `GClass125::EndRunToCover`, `GClass126::GetDecision`, `GClass127::GetDecision`
  - `EndOneMeleeAttack` (`GClass125.cs:46`): `public override AICoreActionEndStruct EndOneMeleeAttack()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass125.cs:51`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass146` — Base Sanitar (cura e cobertura)

`GClass146.cs`, 1018 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass146 : BaseLogicLayerSimpleAbstractClass` (`GClass146.cs:8`), corpo até `:1018`.

`GClass146`, abstrata, **1018 linhas**. Base do chefe e do seguidor Sanitar: usa analgésico ao ativar (`DoPainKiller`), tem regra de **duas coberturas** (`SANITAR_TWO_COVER_TACTIC`), decide entre se curar sozinho, pedir a outro (se HP do peito < 52%) ou ficar perto do chefe, e escolhe pontos por finalidade (`FindPointForStay`, `FindPointForHeal`, `FindPointNearBoss`, abstrato `FindPointForFight`). Zonas "Sanatorium" mudam o raio (3 m contra 8 m, `GClass146.cs:198-225`). O flag de depuração `DEBUG_ALWAYS_NOASK_HEAL` está ligado (`:111`).

- **Criação:** construtor chamado por (il-index): `GClass147::.ctor`, `GClass148::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `float num = Time.time - Float_34;` (`GClass146.cs:270`), `if (Boolean_0 && !Ginterface7_0.EnoughtHaveGoodCovers && Time.time - goalEnemy.LastChangeVisionTime < 3f)` (`GClass146.cs:279`), `if (Time.time - Float_40 < 5f)` (`GClass146.cs:286`), `if (Time.time - goalEnemy.FirstTimeSeen < 2f)` (`GClass146.cs:292`), `if (Time.time - BotOwner_0.Memory.LeaveCoverTime < 3f && Time.time - BotOwner_0.Medecine.FirstAid.LastEndTime < 5f && goalEnemy.Di …` (`GClass146.cs:298`), `float num2 = Time.time - Float_27;` (`GClass146.cs:305`), `Float_25 = Time.time + 3f;` (`GClass146.cs:346`), `Float_25 = Time.time + 3f;` (`GClass146.cs:473`), `Float_25 = Time.time + 3f;` (`GClass146.cs:482`), `if (value.IsHaveSeen && Time.time - value.EnemyLastSeenTimeReal < LocalBotSettingsProviderClass.Core.CARE_ENEMY_ONLY_TIME)` (`GClass146.cs:499`), `return Float_25 < Time.time;` (`GClass146.cs:547`), `if (Time.time - BotOwner_0.HealingBySomebody.StartWaitHeal < 2f)` (`GClass146.cs:656`) e mais 19
  - Inscrições em evento: `BotOwner_0.Medecine.FirstAid.OnStartApply += method_13;` (`GClass146.cs:223`), `BotOwner_0.Medecine.FirstAid.OnEndApply += method_19;` (`GClass146.cs:224`), `BotOwner_0.GetPlayer.BeingHitAction += method_18;` (`GClass146.cs:225`), `BotOwner_0.GetPlayer.BeingHitAction -= method_18;` (`GClass146.cs:1013`), `BotOwner_0.Medecine.FirstAid.OnStartApply -= method_13;` (`GClass146.cs:1014`), `BotOwner_0.Medecine.FirstAid.OnEndApply -= method_19;` (`GClass146.cs:1015`)
  - Laços: `foreach (BotSettingsClass value in BotOwner_0.BotsGroup.Enemies.Values)` (`GClass146.cs:497`), `for (int i = 0; i < list.Count; i++)` (`GClass146.cs:510`), `for (int j = 0; j < list.Count; j++)` (`GClass146.cs:519`), `foreach (Vector3 vector in array)` (`GClass146.cs:530`), `for (int i = 0; i < array.Length; i++)` (`GClass146.cs:788`)
  - Física e navegação: `if (NavMesh.SamplePosition(array[i], out var hit, 2f, -1))` (`GClass146.cs:790`), `return pointOfSearch.CanIHide(positionsIMustCare, 0f, useRaycast: true);` (`GClass146.cs:985`)
  - Alocações: `public HashSet<string> HashSet_0 = new HashSet<string> { "ZoneSanatorium1", "ZoneSanatorium2" };` (`GClass146.cs:198`), `List<BotSettingsClass> list = new List<BotSettingsClass>();` (`GClass146.cs:496`), `array = new Vector3[list.Count + 1 + num];` (`GClass146.cs:509`), `array = new Vector3[list.Count + num];` (`GClass146.cs:518`), `HashSet<Vector3> hashSet = new HashSet<Vector3>();` (`GClass146.cs:529`), `Vector3[] array = new Vector3[4] { vector, vector2, vector3, vector4 };` (`GClass146.cs:787`)
- **Estado:**
  - `Float_3` (`GClass146.cs:11`): `public const float Float_3 = 8f;`
  - `Int_1` (`GClass146.cs:14`): `public const int Int_1 = 14;`
  - `Int_2` (`GClass146.cs:17`): `public const int Int_2 = 6;`
  - `Int_3` (`GClass146.cs:20`): `public const int Int_3 = 15;`
  - `Int_4` (`GClass146.cs:23`): `public const int Int_4 = 8;`
  - `Float_4` (`GClass146.cs:26`): `public const float Float_4 = 900f;`
  - `Float_5` (`GClass146.cs:29`): `public const float Float_5 = 256f;`
  - `Float_6` (`GClass146.cs:32`): `public const float Float_6 = 1600f;`
  - `Float_7` (`GClass146.cs:35`): `public const float Float_7 = 144f;`
  - `Float_8` (`GClass146.cs:38`): `public const float Float_8 = 100f;`
  - `Float_9` (`GClass146.cs:41`): `public const float Float_9 = 8f;`
  - `Float_10` (`GClass146.cs:44`): `public const float Float_10 = 3f;`
  - `Int_5` (`GClass146.cs:47`): `public const int Int_5 = 8;`
  - `Int_6` (`GClass146.cs:50`): `public const int Int_6 = 3;`
  - `Int_7` (`GClass146.cs:53`): `public const int Int_7 = 30;`
  - `Int_8` (`GClass146.cs:56`): `public const int Int_8 = 7;`
  - `Int_9` (`GClass146.cs:59`): `public const int Int_9 = 8;`
  - `Int_10` (`GClass146.cs:62`): `public const int Int_10 = 4;`
  - `Float_11` (`GClass146.cs:65`): `public const float Float_11 = 0.52f;`
  - `Float_12` (`GClass146.cs:68`): `public const float Float_12 = 15f;`
  - `Float_13` (`GClass146.cs:71`): `public const float Float_13 = 2f;`
  - `Float_14` (`GClass146.cs:74`): `public const float Float_14 = 3f;`
  - `Float_15` (`GClass146.cs:77`): `public const float Float_15 = 5f;`
  - `Float_16` (`GClass146.cs:80`): `public const float Float_16 = 2f;`
  - `Int_11` (`GClass146.cs:83`): `public const int Int_11 = 20;`
  - `Float_17` (`GClass146.cs:86`): `public const float Float_17 = 0.5f;`
  - `Float_18` (`GClass146.cs:89`): `public const float Float_18 = 5f;`
  - `Float_19` (`GClass146.cs:92`): `public const float Float_19 = 3f;`
  - `Float_20` (`GClass146.cs:95`): `public const float Float_20 = 22f;`
  - `Float_21` (`GClass146.cs:98`): `public const float Float_21 = 3f;`
  - `Float_22` (`GClass146.cs:101`): `public const float Float_22 = 10f;`
  - `Float_23` (`GClass146.cs:104`): `public const float Float_23 = 4f;`
  - `Int_12` (`GClass146.cs:107`): `public const int Int_12 = 2;`
  - `DEBUG_ALWAYS_BAD_HEALTH` (`GClass146.cs:109`): `public bool DEBUG_ALWAYS_BAD_HEALTH;`
  - `DEBUG_ALWAYS_NOASK_HEAL` (`GClass146.cs:111`): `public bool DEBUG_ALWAYS_NOASK_HEAL = true;`
  - `Float_24` (`GClass146.cs:114`): `public float Float_24 = 100f;`
  - `CustomNavigationPoint_0` (`GClass146.cs:117`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Ginterface7_0` (`GClass146.cs:120`): `public GInterface7 Ginterface7_0;`
  - `Bool_4` (`GClass146.cs:123`): `public bool Bool_4;`
  - `Bool_5` (`GClass146.cs:126`): `public bool Bool_5;`
  - `Float_25` (`GClass146.cs:129`): `public float Float_25;`
  - `Float_26` (`GClass146.cs:132`): `public float Float_26;`
  - `Int_13` (`GClass146.cs:135`): `public int Int_13 = 10;`
  - `Float_27` (`GClass146.cs:138`): `public float Float_27;`
  - `Float_28` (`GClass146.cs:141`): `public float Float_28;`
  - `Float_29` (`GClass146.cs:144`): `public float Float_29;`
  - `Bool_6` (`GClass146.cs:147`): `public bool Bool_6;`
  - `Bool_7` (`GClass146.cs:150`): `public bool Bool_7;`
  - `Bool_8` (`GClass146.cs:153`): `public bool Bool_8;`
  - `Bool_9` (`GClass146.cs:156`): `public bool Bool_9;`
  - `Float_30` (`GClass146.cs:159`): `public float Float_30;`
  - `Float_31` (`GClass146.cs:162`): `public float Float_31;`
  - `Float_32` (`GClass146.cs:165`): `public float Float_32 = 1.5f;`
  - `Float_33` (`GClass146.cs:168`): `public float Float_33;`
  - `Float_34` (`GClass146.cs:171`): `public float Float_34;`
  - `Float_35` (`GClass146.cs:174`): `public float Float_35;`
  - `Float_36` (`GClass146.cs:177`): `public float Float_36;`
  - `Float_37` (`GClass146.cs:180`): `public float Float_37;`
  - `Bool_10` (`GClass146.cs:183`): `public bool Bool_10;`
  - `Float_38` (`GClass146.cs:186`): `public float Float_38;`
  - `Int_14` (`GClass146.cs:189`): `public int Int_14;`
  - `Float_39` (`GClass146.cs:192`): `public float Float_39;`
  - `Int_15` (`GClass146.cs:195`): `public int Int_15;`
  - `HashSet_0` (`GClass146.cs:198`): `public HashSet<string> HashSet_0 = new HashSet<string> { "ZoneSanatorium1", "ZoneSanatorium2" };`
  - `Bool_11` (`GClass146.cs:201`): `public bool Bool_11;`
  - `Float_40` (`GClass146.cs:204`): `public float Float_40;`
  - `Boolean_0` (`GClass146.cs:206`): `public bool Boolean_0 => BotOwner_0.Settings.FileSettings.Boss.SANITAR_TWO_COVER_TACTIC;`
- **Métodos:**
  - `GClass146` (`GClass146.cs:208`): `public GClass146(BotOwner bot, int priority)`
  - `method_13` (`GClass146.cs:213`): `public void method_13(BotOwner obj)` — chamadores (il-index): `GClass146::Dispose` (ponteiro), `GClass146::OnActivate` (ponteiro)
  - `OnActivate` (`GClass146.cs:218`): `public override void OnActivate()` — chamadores (il-index): `GClass147::OnActivate`
  - `SetBossData` (`GClass146.cs:228`): `public void SetBossData(GInterface7 bossData)` — chamadores (il-index): `GClass147::OnActivate`, `GClass333::SetBossSanitar`
  - `ForceRecalcShootPos` (`GClass146.cs:397`): `public void ForceRecalcShootPos()` — chamadores (il-index): `GClass317::ForceRecalcShootPos`, `GClass333::ForceRecalcShootPos`
  - `FindPointForStay` (`GClass146.cs:408`): `public CustomNavigationPoint FindPointForStay()` — chamadores (il-index): `GClass146::method_30`
  - `FindPointForHeal` (`GClass146.cs:430`): `public CustomNavigationPoint FindPointForHeal()` — chamadores (il-index): `GClass146::method_36`, `GClass146::method_37`
  - `FindPointNearBoss` (`GClass146.cs:450`): `public CustomNavigationPoint FindPointNearBoss()` — chamadores (il-index): `GClass146::method_36`
  - `FindPointForFight` (`GClass146.cs:492`): `public abstract CustomNavigationPoint FindPointForFight(bool checkCurrent);` — chamadores (il-index): `GClass146::ForceRecalcShootPos`, `GClass146::method_37` ×2
  - `CarePositions` (`GClass146.cs:494`): `public virtual HashSet<Vector3> CarePositions()` — chamadores (il-index): `GClass146::method_35`
  - `method_14` (`GClass146.cs:540`): `public bool method_14()` — chamadores (il-index): `GClass146::FindPointForHeal`, `GClass147::FindPointForFight`, `GClass148::FindPointForFight`
  - `method_15` (`GClass146.cs:545`): `public bool method_15()` — chamadores (il-index): `GClass148::EndHoldPosition`
  - `method_16` (`GClass146.cs:550`): `public Vector3 method_16()` — chamadores (il-index): `GClass146::FindPointNearBoss`, `GClass146::GetDecision`, `GClass146::method_33`, `GClass148::EndHoldPosition`
  - `EndShootFromCover` (`GClass146.cs:559`): `public override AICoreActionEndStruct EndShootFromCover()` — chamadores (il-index): **nenhum**
  - `EndRunToCover` (`GClass146.cs:584`): `public override AICoreActionEndStruct EndRunToCover()` — chamadores (il-index): **nenhum**
  - `EndRunToEnemy` (`GClass146.cs:604`): `public override AICoreActionEndStruct EndRunToEnemy()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass146.cs:613`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): `GClass148::EndHoldPosition`
  - `EndGoToPoint` (`GClass146.cs:645`): `public override AICoreActionEndStruct EndGoToPoint()` — chamadores (il-index): **nenhum**
  - `EndShootFromPlace` (`GClass146.cs:654`): `public override AICoreActionEndStruct EndShootFromPlace()` — chamadores (il-index): **nenhum**
  - `method_17` (`GClass146.cs:686`): `public bool method_17()` — chamadores (il-index): `GClass146::GetDecision`, `GClass146::method_36`, `GClass148::EndHoldPosition`
  - `method_18` (`GClass146.cs:696`): `public void method_18(DamageInfoStruct arg1, EBodyPart arg2, float arg3)` — chamadores (il-index): `GClass146::Dispose` (ponteiro), `GClass146::OnActivate` (ponteiro)
  - `method_19` (`GClass146.cs:704`): `public void method_19(BotOwner obj)` — chamadores (il-index): `GClass146::Dispose` (ponteiro), `GClass146::OnActivate` (ponteiro)
  - `method_20` (`GClass146.cs:709`): `public bool method_20()` — chamadores (il-index): **nenhum**
  - `method_21` (`GClass146.cs:714`): `public bool method_21(float period)` — chamadores (il-index): `GClass146::EndHoldPosition`, `GClass146::EndRunToEnemy`, `GClass146::GetDecision` ×2
  - `method_22` (`GClass146.cs:724`): `public bool method_22()` — chamadores (il-index): `GClass146::EndShootFromCover`, `GClass146::GetDecision`
  - `method_23` (`GClass146.cs:754`): `public void method_23()` — chamadores (il-index): `GClass146::method_22` ×3
  - `method_24` (`GClass146.cs:760`): `public bool method_24()` — chamadores (il-index): `GClass146::EndHoldPosition`, `GClass146::GetDecision`
  - `method_25` (`GClass146.cs:774`): `public bool method_25(out Vector3 posToGo)` — chamadores (il-index): `GClass146::GetDecision`
  - `method_26` (`GClass146.cs:812`): `public bool method_26()` — chamadores (il-index): `GClass146::method_28`
  - `method_27` (`GClass146.cs:826`): `public bool method_27()` — chamadores (il-index): `GClass146::GetDecision`, `GClass146::method_32`, `GClass146::method_36`
  - `method_28` (`GClass146.cs:835`): `public bool method_28(out bool healByAnother, out bool isAmNearBoss)` — chamadores (il-index): `GClass146::EndHoldPosition`, `GClass146::EndShootFromPlace`, `GClass146::GetDecision` ×2
  - `method_30` (`GClass146.cs:912`): `public void method_30()` — chamadores (il-index): **nenhum**
  - `method_31` (`GClass146.cs:918`): `public void method_31()` — chamadores (il-index): `GClass146::method_29`
  - `method_32` (`GClass146.cs:927`): `public void method_32(bool anyway = false)` — chamadores (il-index): `GClass146::EndRunToCover`, `GClass146::EndShootFromPlace`, `GClass146::GetDecision` ×2
  - `method_33` (`GClass146.cs:947`): `public bool method_33()` — chamadores (il-index): `GClass146::method_32`
  - `method_34` (`GClass146.cs:958`): `public bool method_34(CustomNavigationPoint checkPoint)` — chamadores (il-index): `GClass146::EndShootFromPlace` ×2, `GClass146::ForceRecalcShootPos`, `GClass146::GetDecision`, `GClass146::method_22`, `GClass146::method_29` ×2, `GClass146::method_32`, `GClass146::method_33`, `GClass146::method_37`
  - `method_35` (`GClass146.cs:982`): `public bool method_35(CustomNavigationPoint pointOfSearch)` — chamadores (il-index): `GClass146::method_20`, `GClass146::method_29`, `GClass146::method_32` ×2
  - `method_36` (`GClass146.cs:988`): `public void method_36()` — chamadores (il-index): `GClass146::method_31`, `GClass146::method_32` ×2
  - `method_37` (`GClass146.cs:995`): `public CustomNavigationPoint method_37()` — chamadores (il-index): `GClass146::method_36` ×2
  - `Dispose` (`GClass146.cs:1011`): `public override void Dispose()` — chamadores (il-index): `GClass147::Dispose`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass150` — Utilitário de lugar (seitas)

`GClass150.cs`, 42 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass150 : BaseLogicLayerSimpleAbstractClass` (`GClass150.cs:4`), corpo até `:42`.

`GClass150`, abstrata, 42 linhas. Funções estáticas `GetPlaceId` e `UpdatePlaceInfo`: o "lugar" (`PlaceId`/`AreaId`) do bot é o do chefe, se segue um, ou o seu próprio. Usada pela `GClass151`–`GClass155` (seitas).

- **Criação:** construtor chamado por (il-index): `GClass151::.ctor`, `GClass152::.ctor`, `GClass153::.ctor`, `GClass154::.ctor`, `GClass155::.ctor`
- **Métodos:**
  - `GetPlaceId` (`GClass150.cs:6`): `public static int? GetPlaceId(BotOwner owner)` — chamadores (il-index): `GClass138::IsPointGood`, `GClass138::method_17`, `GClass153::FindPoint`
  - `UpdatePlaceInfo` (`GClass150.cs:24`): `public static void UpdatePlaceInfo(BotOwner owner, CoverSearchData data)` — chamadores (il-index): `GClass153::FindPoint`
  - `GClass150` (`GClass150.cs:38`): `public GClass150(BotOwner bot, int priority)`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass157` — Base Tagilla (contagem de inimigos)

`GClass157.cs`, 64 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass157 : BaseLogicLayerSimpleAbstractClass` (`GClass157.cs:7`), corpo até `:64`.

`GClass157`, abstrata, 64 linhas. Base das camadas do Tagilla: `method_13` conta os inimigos a menos de `KILLA_DITANCE_TO_BE_ENEMY_BOSS` e com diferença de altura menor que `KILLA_Y_DELTA_TO_BE_ENEMY_BOSS`, e liga "atacar de qualquer jeito" se algum está a menos de `KILLA_ONE_IS_CLOSE` (`GClass157.cs:33-59`), com cache de 3 s. É a mesma regra do Killa (`GClass62`).

- **Criação:** construtor chamado por (il-index): `GClass158::.ctor`, `GClass159::.ctor`, `GClass160::.ctor`, `GClass161::.ctor`, `GClass162::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 + 3f > Time.time && !resetCache)` (`GClass157.cs:35`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in BotOwner_0.EnemiesController.EnemyInfos)` (`GClass157.cs:43`)
  - Alocações: `public List<EnemyInfo> List_0 = new List<EnemyInfo>();` (`GClass157.cs:25`)
- **Estado:**
  - `Gclass459_0` (`GClass157.cs:10`): `public GClass459 Gclass459_0;`
  - `Float_3` (`GClass157.cs:13`): `public float Float_3;`
  - `Float_4` (`GClass157.cs:16`): `public const float Float_4 = 3f;`
  - `Int_1` (`GClass157.cs:19`): `public int Int_1;`
  - `Bool_4` (`GClass157.cs:22`): `public bool Bool_4;`
  - `List_0` (`GClass157.cs:25`): `public List<EnemyInfo> List_0 = new List<EnemyInfo>();`
- **Métodos:**
  - `GClass157` (`GClass157.cs:27`): `public GClass157(BotOwner bot, int priority)`
  - `method_13` (`GClass157.cs:33`): `public int method_13(out bool anywayAttack, bool resetCache = false)` — chamadores (il-index): `GClass159::EndOneMeleeAttack`, `GClass159::GetDecision`, `GClass162::EndOneMeleeAttack`, `GClass162::GetDecision`, `GClass162::InFightLogic`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass167` — Base Zryachiy (lógica de chefe)

`GClass167.cs`, 31 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass167 : BaseLogicLayerSimpleAbstractClass` (`GClass167.cs:5`), corpo até `:31`.

`GClass167`, abstrata, 31 linhas. Guarda a `ZyriachyBossLogicClass`: do próprio bot, se é o chefe, ou do chefe que ele segue.

- **Criação:** construtor chamado por (il-index): `GClass168::.ctor`, `GClass173::.ctor`
- **Estado:**
  - `ZyriachyBossLogicClass` (`GClass167.cs:8`): `public ZyriachyBossLogicClass ZyriachyBossLogicClass;`
- **Métodos:**
  - `GClass167` (`GClass167.cs:10`): `public GClass167(BotOwner bot, int priority)`
  - `method_13` (`GClass167.cs:15`): `public ZyriachyBossLogicClass method_13()` — chamadores (il-index): `GClass173::ShallUseNow`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass168` — Zryachiy: teleporte e dano direto

`GClass168.cs`, 226 linhas, herda de `GClass167`. Declaração: `public abstract class GClass168 : GClass167` (`GClass168.cs:12`), corpo até `:226`.

`GClass168`, abstrata, 226 linhas, herda de `GClass167`. Base das camadas do Zryachiy: no construtor escolhe o **lugar** (`AIPlaceInfoLogicZryachiy`) de chefe ou de seguidor, assina `ShootData.OnTriggerPressed` (`:65`, cancelado em `:210`) e tem as regras de **teleporte** (`BOSS_ZRYACHIY_MIN_DIST_TO_TELEPORT`, nevoa `POSSIBLE_FOG`). `method_14` **aplica dano de bala direto no colisor da cabeça do alvo**, com penetração 100 se letal (`GClass168.cs:95-129`).

- **Criação:** construtor chamado por (il-index): `GClass169::.ctor`, `GClass170::.ctor`, `GClass171::.ctor`, `GClass172::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner.ActivateTime > SECONDS_CAN_TELERORT)` (`GClass168.cs:145`), `if (Time.time - BotOwner_0.ActivateTime > SECONDS_CAN_TELERORT)` (`GClass168.cs:162`)
  - Inscrições em evento: `BotOwner_0.ShootData.OnTriggerPressed += method_17;` (`GClass168.cs:65`), `BotOwner_0.ShootData.OnTriggerPressed -= method_17;` (`GClass168.cs:210`)
  - Laços: `foreach (AIPlaceInfo item in places)` (`GClass168.cs:69`), `foreach (AIPlaceInfo item2 in places)` (`GClass168.cs:79`), `foreach (IPlayer item in players)` (`GClass168.cs:136`)
  - Alocações: `public Dictionary<int, int> Dictionary_0 = new Dictionary<int, int>();` (`GClass168.cs:38`)
- **Estado:**
  - `Int_1` (`GClass168.cs:29`): `public const int Int_1 = 4;`
  - `Int_2` (`GClass168.cs:32`): `public const int Int_2 = 4;`
  - `AiplaceInfoLogicZryachiy_0` (`GClass168.cs:35`): `public AIPlaceInfoLogicZryachiy AiplaceInfoLogicZryachiy_0;`
  - `Dictionary_0` (`GClass168.cs:38`): `public Dictionary<int, int> Dictionary_0 = new Dictionary<int, int>();`
  - `Nullable_1` (`GClass168.cs:42`): `public int? Nullable_1;`
  - `SECONDS_CAN_TELERORT` (`GClass168.cs:58`): `public float SECONDS_CAN_TELERORT => BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_TELEPORT_CAN_SECONDS_FROM_START;`
  - `Single_0` (`GClass168.cs:60`): `public float Single_0 => BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_POSSIBLE_FOG;`
- **Métodos:**
  - `GClass168` (`GClass168.cs:62`): `public GClass168(BotOwner bot, int priority)`
  - `FindPoint` (`GClass168.cs:89`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): `GClass170::FindPoint`, `GClass172::FindPoint`
  - `method_14` (`GClass168.cs:95`): `public void method_14(Player player, bool lethal)` — chamadores (il-index): `GClass168::method_17`
  - `method_15` (`GClass168.cs:131`): `public bool method_15()` — chamadores (il-index): `GClass170::GetDecision`, `GClass172::GetDecision`
  - `method_16` (`GClass168.cs:180`): `public bool method_16()` — chamadores (il-index): `GClass168::method_15` ×2, `GClass170::method_21`
  - `method_17` (`GClass168.cs:185`): `public void method_17()` — chamadores (il-index): `GClass168::.ctor` (ponteiro), `GClass168::Dispose` (ponteiro)
  - `Dispose` (`GClass168.cs:208`): `public override void Dispose()` — chamadores (il-index): `GClass169::Dispose`, `GClass170::Dispose`, `GClass171::Dispose`
  - `method_18` (`GClass168.cs:219`): `public bool method_18(AIPlaceInfoLogicZryachiy infoLogicZryachiy, AIPlaceInfo aiPlaceInfo)` — chamadores (il-index): `GClass168::.ctor` ×2
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

### `Class228` (aninhada em `GClass168`) — Fechamento do compilador

`GClass168.cs`, 226 linhas. Declaração: `public class Class228` (`GClass168.cs:16`), corpo até `:26`.

Classe de fechamento gerada pelo compilador: delegado estático em cache que seleciona o colisor da cabeça (`BodyPartType == Head`) entre os colisores do jogador-alvo (`GClass168.cs:18-24`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass168/Class228::.cctor`
- **Estado:**
  - `class228_0` (`GClass168.cs:18`): `public static readonly Class228 class228_0 = new Class228();`
  - `func_0` (`GClass168.cs:20`): `public static Func<BodyPartCollider, bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass168.cs:22`): `public bool method_0(BodyPartCollider x)` — chamadores (il-index): `GClass168::method_14` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass50` — Base Boar (lugar do chefe)

`GClass50.cs`, 73 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass50 : BaseLogicLayerSimpleAbstractClass` (`GClass50.cs:9`), corpo até `:73`.

`GClass50`, abstrata, 73 linhas. No construtor guarda a posição, acha o lugar do Boar (`AIPlaceInfoLogicBoar`) e conta os pontos de cobertura marcados `forFollowers` e `forBoss`: só usa cobertura "de seguidor" se há mais de 10 e mais de 5 (`Bool_4`).

- **Criação:** construtor chamado por (il-index): `GClass51::.ctor`, `GClass55::.ctor`
- **Fatos copiados do código (não editar):**
  - Laços: `foreach (AIPlaceInfo place in BotOwner_0.BotsController.CoversData.AIPlaceInfoHolder.Places)` (`GClass50.cs:59`)
  - Alocações: `List_0 = BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Where((GroupPoint x) => x.Special.HasFlag(ECoverPointSpecia …` (`GClass50.cs:52`)
- **Estado:**
  - `Int_1` (`GClass50.cs:36`): `public int Int_1 = -1;`
  - `Vector3_0` (`GClass50.cs:39`): `public Vector3 Vector3_0;`
  - `Bool_4` (`GClass50.cs:42`): `public bool Bool_4;`
  - `List_0` (`GClass50.cs:45`): `public List<GroupPoint> List_0;`
- **Métodos:**
  - `GClass50` (`GClass50.cs:47`): `public GClass50(BotOwner bot, int priority)`
  - `method_13` (`GClass50.cs:57`): `public void method_13()` — chamadores (il-index): `GClass50::.ctor`
  - `method_14` (`GClass50.cs:69`): `public void method_14(AIPlaceInfo aiPlaceInfo, AIPlaceInfoLogicBoar infoLogicZryachiy)` — chamadores (il-index): `GClass50::method_13`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

### `Class210` (aninhada em `GClass50`) — Fechamento do compilador

`GClass50.cs`, 73 linhas. Declaração: `public class Class210` (`GClass50.cs:12`), corpo até `:33`.

Classe de fechamento gerada pelo compilador: filtros de ponto de cobertura marcados `forFollowers` e `forBoss` que pertencem ao grupo de conexão do bot. Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass50::.ctor`
- **Estado:**
  - `bot` (`GClass50.cs:14`): `public BotOwner bot;`
- **Métodos:**
  - `method_0` (`GClass50.cs:16`): `public bool method_0(GroupPoint x)` — chamadores (il-index): `GClass50::.ctor` (ponteiro)
  - `method_1` (`GClass50.cs:25`): `public bool method_1(GroupPoint x)` — chamadores (il-index): `GClass50::.ctor` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass51` — Boar: patrulha e formação

`GClass51.cs`, 210 linhas, herda de `GClass50`. Declaração: `public abstract class GClass51 : GClass50` (`GClass51.cs:6`), corpo até `:210`.

`GClass51`, abstrata, 210 linhas, herda de `GClass50`. Base das patrulhas do Boar: cura se precisa, **opera arma estacionária** se pode (`runToStationary`/`shootFromStationary`), senão segura posição em cobertura. Define a **formação**: o chefe sorteia um deslocamento aleatório; o seguidor `i` de `n` ocupa o ângulo `i/n × 360°` em torno do chefe a uma distância aleatória (`GClass51.cs:85-105`).

- **Criação:** construtor chamado por (il-index): `GClass52::.ctor`, `GClass53::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Bool_5 && !BotOwner_0.Boss.IamBoss && Bool_6 && Float_9 < Time.time && StationaryWeaponLink_0 != null && BotOwner_0.WeaponMana …` (`GClass51.cs:65`), `Float_9 = Time.time + 360f;` (`GClass51.cs:131`), `if ((BotOwner_0.Memory.GoalEnemy != null && Time.time - BotOwner_0.Memory.GoalEnemy.GroupInfo.LastShootTime < 3f) || (BotOwner_0.M …` (`GClass51.cs:174`), `if (BotOwner_0.Boss.IamBoss || !Bool_5 || Float_8 > Time.time)` (`GClass51.cs:184`), `Float_8 = Time.time + 14f;` (`GClass51.cs:188`)
- **Estado:**
  - `Bool_5` (`GClass51.cs:9`): `public bool Bool_5 = true;`
  - `Float_3` (`GClass51.cs:12`): `public float Float_3 = 3600f;`
  - `Float_4` (`GClass51.cs:15`): `public float Float_4 = 14f;`
  - `Float_5` (`GClass51.cs:18`): `public float Float_5 = 15f;`
  - `Float_6` (`GClass51.cs:21`): `public float Float_6 = 4f;`
  - `Float_7` (`GClass51.cs:24`): `public float Float_7 = 9f;`
  - `Vector3_1` (`GClass51.cs:27`): `public Vector3 Vector3_1 = Vector3.zero;`
  - `StationaryWeaponLink_0` (`GClass51.cs:30`): `public StationaryWeaponLink StationaryWeaponLink_0;`
  - `Bool_6` (`GClass51.cs:33`): `public bool Bool_6;`
  - `Bool_7` (`GClass51.cs:36`): `public bool Bool_7;`
  - `Float_8` (`GClass51.cs:39`): `public float Float_8;`
  - `Float_9` (`GClass51.cs:42`): `public float Float_9;`
- **Métodos:**
  - `GClass51` (`GClass51.cs:44`): `public GClass51(BotOwner bot, int priority, bool canUseStationary)`
  - `ShallUseNow` (`GClass51.cs:80`): `public override bool ShallUseNow()` — chamadores (il-index): **nenhum**
  - `method_15` (`GClass51.cs:85`): `public void method_15(float minDistToBoss, float maxDistToBoss)` — chamadores (il-index): `GClass51::.ctor`, `GClass52::.ctor`, `GClass52::FindPoint`, `GClass53::.ctor`, `GClass53::FindPoint`
  - `OnActivate` (`GClass51.cs:108`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
  - `EndShootFromStationary` (`GClass51.cs:114`): `public override AICoreActionEndStruct EndShootFromStationary()` — chamadores (il-index): **nenhum**
  - `EndHoldPosition` (`GClass51.cs:137`): `public override AICoreActionEndStruct EndHoldPosition()` — chamadores (il-index): `GClass52::EndHoldPosition`
  - `method_16` (`GClass51.cs:164`): `public bool method_16(StationaryWeaponLink link)` — chamadores (il-index): `GClass51::EndHoldPosition`, `GClass51::GetDecision`
  - `method_17` (`GClass51.cs:182`): `public void method_17()` — chamadores (il-index): `GClass51::EndHoldPosition`, `GClass51::OnActivate`
  - `ManualUpdate` (`GClass51.cs:205`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass55` — Base Boar (luta e cobertura)

`GClass55.cs`, 81 linhas, herda de `GClass50`. Declaração: `public abstract class GClass55 : GClass50` (`GClass55.cs:6`), corpo até `:81`.

`GClass55`, abstrata, 81 linhas, herda de `GClass50`. Escolhe a cobertura do Boar: reaproveita o ponto atual se ainda é livre para o bot; senão busca por distância ao centro (a posição do bot se está a menos de 50 m do lugar, ou o lugar), com filtro `forFollowers` para seguidores, e tenta de novo como "esconder" se não achar (`GClass55.cs:19-50`).

- **Criação:** construtor chamado por (il-index): `GClass56::.ctor`, `GClass57::.ctor`, `GClass58::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_3 < Time.time)` (`GClass55.cs:59`)
- **Estado:**
  - `CustomNavigationPoint_0` (`GClass55.cs:9`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_3` (`GClass55.cs:12`): `public float Float_3;`
- **Métodos:**
  - `GClass55` (`GClass55.cs:14`): `public GClass55(BotOwner bot, int priority)`
  - `FindPoint` (`GClass55.cs:19`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
  - `EndRunAwayGrenade` (`GClass55.cs:52`): `public override AICoreActionEndStruct EndRunAwayGrenade()` — chamadores (il-index): **nenhum**
  - `method_15` (`GClass55.cs:57`): `public void method_15()` — chamadores (il-index): `GClass56::EndHoldPosition`, `GClass57::EndHoldPosition`, `GClass58::EndHoldPosition`, `GClass58::GetDecision`
  - `method_16` (`GClass55.cs:71`): `public CoverSearchData method_16()` — chamadores (il-index): `GClass55::method_15`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass65` — Base Gluhar (trem)

`GClass65.cs`, 55 linhas, herda de `GClass62`. Declaração: `public abstract class GClass65 : GClass62` (`GClass65.cs:8`), corpo até `:55`.

`GClass65`, abstrata, 55 linhas, herda de `GClass62` (Killa). `SetBoss` guarda o chefe e, se há trem (`HaveTrainInfo`), sorteia um ponto dentro de 30% da caixa do trem como ponto de referência.

- **Criação:** construtor chamado por (il-index): `GClass66::.ctor`, `GClass67::.ctor`, `GClass68::.ctor`
- **Estado:**
  - `CustomNavigationPoint_1` (`GClass65.cs:11`): `public CustomNavigationPoint CustomNavigationPoint_1;`
  - `Vector3_1` (`GClass65.cs:14`): `public Vector3 Vector3_1;`
  - `Float_7` (`GClass65.cs:17`): `public float Float_7;`
  - `Gclass435_0` (`GClass65.cs:21`): `public GClass435 Gclass435_0;`
- **Métodos:**
  - `GClass65` (`GClass65.cs:37`): `public GClass65([NotNull] BotOwner owner, int priority)`
  - `SetBoss` (`GClass65.cs:42`): `public void SetBoss(GClass435 gluhar)` — chamadores (il-index): `GClass339::SetBoss`, `GClass66::OnActivate`
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass76` — Base BirdEye (ponto de tiro)

`GClass76.cs`, 183 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass76 : BaseLogicLayerSimpleAbstractClass` (`GClass76.cs:6`), corpo até `:183`.

`GClass76`, abstrata, 183 linhas. Base das camadas do BirdEye: `method_13` procura um ponto de tiro com visão do inimigo, vai até ele (`runToCover`) e espera (`holdPosition`, `waitFroEnemy`) quando já está no ponto (`GClass76.cs:30-60`).

- **Criação:** construtor chamado por (il-index): `GClass77::.ctor`, `GClass78::.ctor`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_6 = Time.time + 5f;` (`GClass76.cs:102`), `if (!(Float_4 > Time.time))` (`GClass76.cs:113`), `Float_4 = Time.time + 3f;` (`GClass76.cs:115`)
- **Estado:**
  - `CustomNavigationPoint_0` (`GClass76.cs:9`): `public CustomNavigationPoint CustomNavigationPoint_0;`
  - `Float_3` (`GClass76.cs:12`): `public const float Float_3 = 30f;`
  - `Int_1` (`GClass76.cs:15`): `public int Int_1 = 40;`
  - `Int_2` (`GClass76.cs:18`): `public int Int_2 = 60;`
  - `Float_4` (`GClass76.cs:21`): `public float Float_4;`
  - `Float_5` (`GClass76.cs:24`): `public float Float_5;`
  - `Float_6` (`GClass76.cs:27`): `public float Float_6;`
  - `ShootPointClass` (`GClass76.cs:30`): `public ShootPointClass ShootPointClass;`
- **Métodos:**
  - `GClass76` (`GClass76.cs:32`): `public GClass76(BotOwner bot, int priority)`
  - `method_15` (`GClass76.cs:106`): `public void method_15(ShootPointClass curShootPoint)` — chamadores (il-index): `GClass76::method_13`, `GClass77::EndHoldPosition`, `GClass77::EndShootFromPlace`, `GClass78::EndHoldPosition`
  - `GetShootPoint` (`GClass76.cs:120`): `public abstract ShootPointClass GetShootPoint();` — chamadores (il-index): `GClass76::method_13`, `GClass77::EndHoldPosition` ×2, `GClass77::EndShootFromPlace`, `GClass78::EndHoldPosition` ×3
  - `method_16` (`GClass76.cs:122`): `public void method_16(ShootPointClass posibleTarget)` — chamadores (il-index): `GClass76::method_15`
  - `EndLayNode` (`GClass76.cs:157`): `public override AICoreActionEndStruct EndLayNode()` — chamadores (il-index): **nenhum**
  - `FindPoint` (`GClass76.cs:175`): `public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## `GClass95` — Base Priest (lógica de invocação)

`GClass95.cs`, 35 linhas, herda de `BaseLogicLayerSimpleAbstractClass`. Declaração: `public abstract class GClass95 : BaseLogicLayerSimpleAbstractClass` (`GClass95.cs:5`), corpo até `:35`.

`GClass95`, abstrata, 35 linhas. Expõe a lógica de invocação (`GClass444`) do chefe ou do chefe que o bot segue; engole qualquer exceção ao procurá-la e devolve `null` (`GClass95.cs`).

- **Criação:** construtor chamado por (il-index): `GClass96::.ctor`, `GClass97::.ctor`
- **Métodos:**
  - `GClass95` (`GClass95.cs:26`): `public GClass95(BotOwner bot, int priority)`
  - `OnActivate` (`GClass95.cs:31`): `public override void OnActivate()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (classe-base de boss); o Cortex não toca nela

## 4. Respostas às perguntas do briefing

Sem briefing do Gemini. **(1) Há vazamento nas classes-mãe?** Não: toda inscrição é desfeita. **(2) Há lógica reaproveitável?** A formação de seguidores por ângulo (`GClass51`) e o padrão `End*` com motivo textual. **(3) Há defeito?** O flag de depuração `DEBUG_ALWAYS_NOASK_HEAL` ligado (`GClass146.cs:111`).

## 5. Divergências com os docs do repositório

nenhuma

## 6. Achados candidatos e hipóteses

1. ✅ `GClass146.DEBUG_ALWAYS_NOASK_HEAL = true` (`:111`) torna a pergunta de cura por outro sempre falsa (`method_28`). 2. ⚠️ HIPÓTESE: o corpo completo de `GClass146` (1018 linhas) e de `GClass103` (484) foi lido em partes (cabeçalho, `OnActivate`, `method_28`, `Dispose`); as árvores `End*` não foram conferidas uma a uma. Para o Cortex isso não importa (bosses no vanilla). 3. ❓ Efeito em jogo de `AddMisfireEffect` do Kolontay e do dano direto do Zryachiy não testado.
