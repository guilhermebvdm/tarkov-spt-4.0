---
title: EFT núcleo — N09 — Cérebros (50 estratégias de camadas)
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: catálogo enxuto (revisor Claude, aguardando validação)
executor: Claude (leitura e descrição por tipo; esqueleto por script)
---

# EFT núcleo — N09 — Cérebros (50 estratégias de camadas)

> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.


## 1. Resumo

Cinquenta cérebros (um por tipo de bot) mais sete fechamentos do compilador. Cada cérebro é uma estratégia de camadas (`BaseBrain`) criada uma vez por bot em `StandartBotBrain.Activate`: o construtor registra as camadas com `method_0(id, camada, activeOnStart)` e a tabela [00a](00a-tabela-cerebros-camadas.md) lista todas, com prioridade e `Name()`. **Nesta versão (reescrita na rodada de checagem 3, 2026-11-01) cada frase foi lida no código**; a versão anterior descrevia métodos que não existem. **O que importa para o Cortex:** o Cortex toma o cérebro padrão (`GClass355`) e os de PMC (`GClass348`/`349`/`350`) pela camada hospedeira; os demais ficam no vanilla. **Achados:** 1. ✅ Dez cérebros sobrescrevem `ManualUpdate` (roda por frame): `ExUsecBrainClass`, `GClass315`, `GClass316`, `GClass324`, `GClass330`, `GClass341`, `GClass354`, `GClass360`, `GClass361`, `GClass362`; os mais carregados são o Rogue (4 métodos por frame), os cultistas e o BTR (aponta a torre para a cabeça do alvo). 2. ✅ **`GClass348` (BEAR) e `GClass350` (USEC) assinam `BotEventHandler.OnBeingHit += method_6` e não têm `Dispose`**: todo PMC já criado (vivo ou morto) roda o callback a cada acerto da raid (`GClass348.cs:83`, `GClass350.cs:83`). O `OnKill` desses e de `GClass310`/`349` só é cancelado dentro do próprio callback (`GClass348.cs:113`, `GClass349.cs:99`, `GClass310.cs:86`). 3. ✅ **O `Dispose` do Rogue faz `+=` em vez de `-=`** nas zonas do mapa (`ExUsecBrainClass.cs:455-456`). 4. ✅ `GClass344` (Kolontay assaltante) assina `OnGoalEnemyChanged` da memória do próprio bot sem `Dispose` (`GClass344.cs:61`): sem vazamento. `GClass341` (Gluhar batedor) assina `OnScoutWannaAttack` na lógica do chefe e nunca remove (`GClass341.cs:117`): o chefe segura o batedor até acabar a raid (mesmo padrão do I-18; poucos objetos). 5. ✅ O `ShortName` dos infectados (`GClass324`) e do seguidor do Boar (`GClass331`) é calculado em runtime; a tabela `00a` mostra `None` para os dois. 6. ✅ O Priest (`GClass362`) torna visíveis (`SetVisible(true)`) os inimigos a menos de 30 m a cada 5 s quando está em ambiente interno e sem alvo (`GClass362.cs:120-125`, `:147-160`); o Predvestnik (`GClass361`) tem a mesma rotina, mas nada no arquivo liga o flag (`Bool_0`, só lido em `GClass361.cs:110`). É um sentido do boss, não percepção normal. 7. ✅ Só `GClass316` (Partisan) chama `MinesData.CacheAllInRadius` entre os cérebros (`GClass316.cs:113`); a camada `GClass130` também. 8. ✅ **Cultistas (I-05):** `GClass360` cria um `CultistEventsClass` (`GClass360.cs:129`) e o atualiza por frame (`:200`), mas o `Dispose` do cérebro (`:318-345`) não chama o `Dispose` dele (nenhuma chamada em todo o código); `CultistEventsClass.method_2` (`CultistEventsClass.cs:46-51`) assina `BotEventHandler.OnBeingHit += method_4` toda vez que roda para um humano com o amuleto (a cada 5 s), sem cancelar a assinatura anterior.

## 2. Quem chama

Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador (`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como "só ciclo de vida" (a inscrição fica no `Activate`): veja "Inscrições em evento" no catálogo. A última coluna é do executor, com citação.

| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |
|---|---|---|---|
| `BossKnightBrainClass` | `ForceRecalcShootPos` ← `GClass440::method_5` | outro | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `BossKojaniyBrainClass` | `SetBossKojaniy` ← `GClass446::SetLogicToFollower` | outro | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `ExUsecBrainClass` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass310` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass311` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass312` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass313` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass314` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass315` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass316` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass317` | `ForceRecalcShootPos` ← `BossLogicClass::method_4` | outro | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass318` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; eventos disparam na morte. |
| `GClass319` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass320` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass321` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass322` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass324` | `GetZombieModeByDifficulty` ← `GClass467::method_1`; `SetCanAttack` ← `GClass673::method_0` | outro | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass325` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass329` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass330` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass331` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass332` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass333` | `ForceRecalcShootPos` ← `BossLogicClass::method_4`, `GClass440::method_5`; `SetBossSanitar` ← `BossLogicClass::method_6` | outro | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass334` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass335` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass336` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; eventos disparam sob demanda. |
| `GClass338` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass339` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; evento dispara uma vez. |
| `GClass340` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; evento dispara uma vez. |
| `GClass341` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass342` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass343` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; eventos disparam sob demanda. |
| `GClass344` | `SetProtect` ← `GClass441::MyAssaultCheckProtect` | outro | Criado uma vez por bot. |
| `GClass345` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; evento dispara sob demanda. |
| `GClass346` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass347` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; evento dispara sob demanda. |
| `GClass348` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot. |
| `GClass349` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot. |
| `GClass350` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot. |
| `GClass351` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass352` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; evento dispara na saída de membros. |
| `GClass353` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass354` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass355` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; evento dispara na saída de membros. |
| `GClass357` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass360` | `CanRunToEnemyWithShortPath` ← `GClass155::GetDecision`; `ReturnToSupportShoot` ← `GClass155::GetDecision` | camada | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass361` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass362` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame. |
| `GClass363` | `SetBoss` ← `GClass447::SetLogicToFollower` | outro | Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame. |
| `GClass364` | só ciclo de vida ou nenhuma | — | Criado uma vez por bot. |

## 3. Catálogo

## `BossKnightBrainClass` — Cérebro Knight

`BossKnightBrainClass.cs`, 81 linhas, herda de `GClass326`. Declaração: `public class BossKnightBrainClass : GClass326` (`BossKnightBrainClass.cs:5`), corpo até `:81`.

`BossKnightBrainClass` (BossKnightLayersStrategy). Papéis: bossKnight. `ShortName` `Knight`. 9 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). O `EventsPriority` devolve `GClass671(-1, 75, 55, 76)` (`BossKnightBrainClass.cs:67-70`); `ForceRecalcShootPos` (`:72`) repassa à camada de luta do Knight (`Gclass80_0.ForceRecalcShootPos()`, `:74`, N13).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`BossKnightBrainClass.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`BossKnightBrainClass.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`BossKnightBrainClass.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`BossKnightBrainClass.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`BossKnightBrainClass.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`BossKnightBrainClass.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`BossKnightBrainClass.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`BossKnightBrainClass.cs:29`): `public const int Int_7 = 8;`
  - `Int_8` (`BossKnightBrainClass.cs:32`): `public const int Int_8 = 11;`
  - `Int_9` (`BossKnightBrainClass.cs:35`): `public const int Int_9 = 12;`
  - `Int_10` (`BossKnightBrainClass.cs:38`): `public const int Int_10 = 14;`
  - `Gclass80_0` (`BossKnightBrainClass.cs:41`): `public GClass80 Gclass80_0;`
- **Métodos:**
  - `BossKnightBrainClass` (`BossKnightBrainClass.cs:43`): `public BossKnightBrainClass(BotOwner owner)`
  - `EventsPriority` (`BossKnightBrainClass.cs:67`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ForceRecalcShootPos` (`BossKnightBrainClass.cs:72`): `public void ForceRecalcShootPos()` — chamadores (il-index): `GClass440::method_5`
  - `ShortName` (`BossKnightBrainClass.cs:77`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `BossKojaniyBrainClass` — Cérebro seguidor do Kojaniy

`BossKojaniyBrainClass.cs`, 79 linhas, herda de `GClass356`. Declaração: `public class BossKojaniyBrainClass : GClass356` (`BossKojaniyBrainClass.cs:6`), corpo até `:79`.

`BossKojaniyBrainClass` (FollowerKojaniyLayersStrategy). Papéis: followerKojaniy. `ShortName` `FollowerKojaniy`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Guarda o chefe com `SetBossKojaniy` (`:64`) e propaga `SetCorePosition` (`:69`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`BossKojaniyBrainClass.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`BossKojaniyBrainClass.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`BossKojaniyBrainClass.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`BossKojaniyBrainClass.cs:18`): `public const int Int_3 = 5;`
  - `Int_4` (`BossKojaniyBrainClass.cs:21`): `public const int Int_4 = 8;`
  - `Int_5` (`BossKojaniyBrainClass.cs:24`): `public const int Int_5 = 11;`
  - `Int_6` (`BossKojaniyBrainClass.cs:27`): `public const int Int_6 = 12;`
  - `Gclass105_0` (`BossKojaniyBrainClass.cs:30`): `public GClass105 Gclass105_0;`
  - `Gclass106_0` (`BossKojaniyBrainClass.cs:33`): `public GClass106 Gclass106_0;`
  - `Gclass135_0` (`BossKojaniyBrainClass.cs:36`): `public GClass135 Gclass135_0;`
  - `IAmReady` (`BossKojaniyBrainClass.cs:38`): `public bool IAmReady => Gclass105_0.IAmReady;`
- **Métodos:**
  - `BossKojaniyBrainClass` (`BossKojaniyBrainClass.cs:40`): `public BossKojaniyBrainClass(BotOwner owner)`
  - `EventsPriority` (`BossKojaniyBrainClass.cs:59`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `SetBossKojaniy` (`BossKojaniyBrainClass.cs:64`): `public void SetBossKojaniy(GInterface6 bossKojaniy)` — chamadores (il-index): `GClass446::SetLogicToFollower`
  - `SetCorePosition` (`BossKojaniyBrainClass.cs:69`): `public override void SetCorePosition(Vector3 pos)` — chamadores (il-index): **nenhum**
  - `ShortName` (`BossKojaniyBrainClass.cs:75`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `ExUsecBrainClass` — Cérebro Rogue (ExUsec)

`ExUsecBrainClass.cs`, 461 linhas, herda de `GClass326`. Declaração: `public class ExUsecBrainClass : GClass326` (`ExUsecBrainClass.cs:9`), corpo até `:461`.

`ExUsecBrainClass` (Rogue). Papéis: exUsec. `ShortName` `ExUsec`. 14 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (100), GroupAttackLayer (95), ExUsecPeacefulRequestLayer (80). No construtor assina `GetPlayer.BeingHitAction += method_26` (`:143`) e `BotEventHandler.OnBeingHit += method_17` (`:151`); `method_11` assina `OnPlayerEnter`/`OnPlayerExit` das zonas (`:209-210`) e `BotsGroup.OnEnemyRemove` (`:213`). O `ManualUpdate` (`:189-196`) chama a base e quatro métodos próprios (`method_16`, `method_19`, `method_23`, `method_20`) todo frame. **Defeito:** o `Dispose` (`:439`) cancela `OnBeingHit` e `BeingHitAction` (`:442-443`) e chama `method_27` (`:449`), que **assina de novo** `OnPlayerEnter`/`OnPlayerExit` com `+=` (`:455-456`) em vez de `-=`; só `OnEnemyRemove` sai com `-=` (`:459`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `Float_9 = Time.time + 15f;` (`ExUsecBrainClass.cs:232`), `if (Bool_4 && Float_9 < Time.time)` (`ExUsecBrainClass.cs:256`), `float num = Time.time - goalEnemy.LastChangeVisionTime;` (`ExUsecBrainClass.cs:309`), `if (Bool_3 && Float_8 < Time.time)` (`ExUsecBrainClass.cs:319`), `Float_8 = Time.time + 7f;` (`ExUsecBrainClass.cs:321`), `float num = Time.time - enemy.PersonalLastSeenTime;` (`ExUsecBrainClass.cs:340`), `float num = Time.time - Float_7;` (`ExUsecBrainClass.cs:385`), `else if (num > 60f && !goalEnemy.IsVisible && Time.time - goalEnemy.TimeLastSeen > 60f)` (`ExUsecBrainClass.cs:391`)
  - Inscrições em evento: `Owner.GetPlayer.BeingHitAction += method_26;` (`ExUsecBrainClass.cs:143`), `hearingSensor.OnEnemySounHearded = (GDelegate7)Delegate.Combine(hearingSensor.OnEnemySounHearded, new GDelegate7(method_18));` (`ExUsecBrainClass.cs:145`), `Singleton<BotEventHandler>.Instance.OnBeingHit += method_17;` (`ExUsecBrainClass.cs:151`), `place.OnPlayerEnter += method_15;` (`ExUsecBrainClass.cs:209`), `place.OnPlayerExit += method_13;` (`ExUsecBrainClass.cs:210`), `Owner.BotsGroup.OnEnemyRemove += method_12;` (`ExUsecBrainClass.cs:213`), `Singleton<BotEventHandler>.Instance.OnBeingHit -= method_17;` (`ExUsecBrainClass.cs:442`), `Owner.GetPlayer.BeingHitAction -= method_26;` (`ExUsecBrainClass.cs:443`), `hearingSensor.OnEnemySounHearded = (GDelegate7)Delegate.Remove(hearingSensor.OnEnemySounHearded, new GDelegate7(method_18));` (`ExUsecBrainClass.cs:445`), `place.OnPlayerEnter += method_15;` (`ExUsecBrainClass.cs:455`), `place.OnPlayerExit += method_13;` (`ExUsecBrainClass.cs:456`), `Owner.BotsGroup.OnEnemyRemove -= method_12;` (`ExUsecBrainClass.cs:459`)
  - Laços: `foreach (AIPlaceInfo place in Owner.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)` (`ExUsecBrainClass.cs:205`), `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in Owner.EnemiesController.EnemyInfos)` (`ExUsecBrainClass.cs:355`), `foreach (AIPlaceInfo place in Owner.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)` (`ExUsecBrainClass.cs:451`)
  - Alocações: `public HashSet<IPlayer> HashSet_1 = new HashSet<IPlayer>();` (`ExUsecBrainClass.cs:121`)
- **Estado:**
  - `Float_0` (`ExUsecBrainClass.cs:34`): `public const float Float_0 = 2500f;`
  - `Float_1` (`ExUsecBrainClass.cs:37`): `public const float Float_1 = 45f;`
  - `Float_2` (`ExUsecBrainClass.cs:40`): `public const float Float_2 = 60f;`
  - `Float_3` (`ExUsecBrainClass.cs:43`): `public const float Float_3 = 50f;`
  - `Float_4` (`ExUsecBrainClass.cs:46`): `public const float Float_4 = 3f;`
  - `Float_5` (`ExUsecBrainClass.cs:49`): `public const float Float_5 = 10f;`
  - `Float_6` (`ExUsecBrainClass.cs:52`): `public const float Float_6 = 250f;`
  - `Int_0` (`ExUsecBrainClass.cs:55`): `public const int Int_0 = 1;`
  - `Int_1` (`ExUsecBrainClass.cs:58`): `public const int Int_1 = 2;`
  - `Int_2` (`ExUsecBrainClass.cs:61`): `public const int Int_2 = 3;`
  - `Int_3` (`ExUsecBrainClass.cs:64`): `public const int Int_3 = 4;`
  - `Int_4` (`ExUsecBrainClass.cs:67`): `public const int Int_4 = 5;`
  - `Int_5` (`ExUsecBrainClass.cs:70`): `public const int Int_5 = 6;`
  - `Int_6` (`ExUsecBrainClass.cs:73`): `public const int Int_6 = 7;`
  - `Int_7` (`ExUsecBrainClass.cs:76`): `public const int Int_7 = 8;`
  - `Int_8` (`ExUsecBrainClass.cs:79`): `public const int Int_8 = 9;`
  - `Int_9` (`ExUsecBrainClass.cs:82`): `public const int Int_9 = 10;`
  - `Int_10` (`ExUsecBrainClass.cs:85`): `public const int Int_10 = 11;`
  - `Int_11` (`ExUsecBrainClass.cs:88`): `public const int Int_11 = 12;`
  - `Int_12` (`ExUsecBrainClass.cs:91`): `public const int Int_12 = 13;`
  - `Int_13` (`ExUsecBrainClass.cs:94`): `public const int Int_13 = 15;`
  - `Int_14` (`ExUsecBrainClass.cs:97`): `public const int Int_14 = 17;`
  - `Float_7` (`ExUsecBrainClass.cs:100`): `public float Float_7;`
  - `Float_8` (`ExUsecBrainClass.cs:103`): `public float Float_8;`
  - `Bool_0` (`ExUsecBrainClass.cs:106`): `public bool Bool_0;`
  - `Bool_1` (`ExUsecBrainClass.cs:109`): `public bool Bool_1;`
  - `Bool_2` (`ExUsecBrainClass.cs:112`): `public bool Bool_2;`
  - `Bool_3` (`ExUsecBrainClass.cs:115`): `public bool Bool_3;`
  - `StationaryWeaponLink_0` (`ExUsecBrainClass.cs:118`): `public StationaryWeaponLink StationaryWeaponLink_0;`
  - `HashSet_1` (`ExUsecBrainClass.cs:121`): `public HashSet<IPlayer> HashSet_1 = new HashSet<IPlayer>();`
  - `Bool_4` (`ExUsecBrainClass.cs:124`): `public bool Bool_4;`
  - `Bool_5` (`ExUsecBrainClass.cs:127`): `public bool Bool_5;`
  - `Float_9` (`ExUsecBrainClass.cs:130`): `public float Float_9;`
  - `AbstractSuppressStationary_0` (`ExUsecBrainClass.cs:132`): `public AbstractSuppressStationary AbstractSuppressStationary_0 => Owner.SuppressStationary.CurUsingLogic;`
- **Métodos:**
  - `ExUsecBrainClass` (`ExUsecBrainClass.cs:134`): `public ExUsecBrainClass(BotOwner owner)`
  - `EventsPriority` (`ExUsecBrainClass.cs:184`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`ExUsecBrainClass.cs:189`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `ShortName` (`ExUsecBrainClass.cs:198`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `method_11` (`ExUsecBrainClass.cs:203`): `public void method_11()` — chamadores (il-index): `ExUsecBrainClass::.ctor`
  - `method_12` (`ExUsecBrainClass.cs:216`): `public void method_12(IPlayer obj)` — chamadores (il-index): `ExUsecBrainClass::method_11` (ponteiro), `ExUsecBrainClass::method_27` (ponteiro)
  - `method_13` (`ExUsecBrainClass.cs:221`): `public void method_13(Player obj)` — chamadores (il-index): `ExUsecBrainClass::method_11` (ponteiro), `ExUsecBrainClass::method_27` (ponteiro)
  - `method_14` (`ExUsecBrainClass.cs:226`): `public void method_14(IPlayer person)` — chamadores (il-index): `ExUsecBrainClass::method_12`, `ExUsecBrainClass::method_13`
  - `method_15` (`ExUsecBrainClass.cs:236`): `public void method_15(Player obj)` — chamadores (il-index): `ExUsecBrainClass::method_11` (ponteiro), `ExUsecBrainClass::method_27` (ponteiro)
  - `method_16` (`ExUsecBrainClass.cs:254`): `public void method_16()` — chamadores (il-index): `ExUsecBrainClass::ManualUpdate`
  - `method_17` (`ExUsecBrainClass.cs:264`): `public void method_17(DamageInfoStruct damageinfo, Player victim)` — chamadores (il-index): `ExUsecBrainClass::.ctor` (ponteiro), `ExUsecBrainClass::Dispose` (ponteiro)
  - `method_18` (`ExUsecBrainClass.cs:296`): `public void method_18(Vector3 pos, float dist, AISoundType type)` — chamadores (il-index): `ExUsecBrainClass::.ctor` (ponteiro), `ExUsecBrainClass::Dispose` (ponteiro)
  - `method_19` (`ExUsecBrainClass.cs:304`): `public void method_19()` — chamadores (il-index): `ExUsecBrainClass::ManualUpdate`
  - `method_20` (`ExUsecBrainClass.cs:317`): `public void method_20()` — chamadores (il-index): `ExUsecBrainClass::ManualUpdate`
  - `method_21` (`ExUsecBrainClass.cs:333`): `public void method_21()` — chamadores (il-index): `ExUsecBrainClass::method_20`
  - `method_22` (`ExUsecBrainClass.cs:348`): `public void method_22()` — chamadores (il-index): `ExUsecBrainClass::method_20`
  - `method_23` (`ExUsecBrainClass.cs:376`): `public void method_23()` — chamadores (il-index): `ExUsecBrainClass::ManualUpdate`
  - `method_24` (`ExUsecBrainClass.cs:398`): `public void method_24(bool val)` — chamadores (il-index): `ExUsecBrainClass::method_19`, `ExUsecBrainClass::method_23` ×2, `ExUsecBrainClass::method_25` ×2
  - `method_25` (`ExUsecBrainClass.cs:421`): `public void method_25()` — chamadores (il-index): `ExUsecBrainClass::method_18`, `ExUsecBrainClass::method_26`
  - `method_26` (`ExUsecBrainClass.cs:434`): `public void method_26(DamageInfoStruct damageInfo, EBodyPart arg2, float arg3)` — chamadores (il-index): `ExUsecBrainClass::.ctor` (ponteiro), `ExUsecBrainClass::Dispose` (ponteiro)
  - `Dispose` (`ExUsecBrainClass.cs:439`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `method_27` (`ExUsecBrainClass.cs:449`): `public void method_27()` — chamadores (il-index): `ExUsecBrainClass::Dispose`
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

### `Class233` (aninhada em `ExUsecBrainClass`) — Fechamento do compilador

`ExUsecBrainClass.cs`, 461 linhas. Declaração: `public class Class233` (`ExUsecBrainClass.cs:12`), corpo até `:20`.

Classe de fechamento gerada pelo compilador: delegado que devolve a posição atual do inimigo (`enemy.CurrPosition`, `ExUsecBrainClass.cs:12-19`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `ExUsecBrainClass::method_21`
- **Estado:**
  - `enemy` (`ExUsecBrainClass.cs:14`): `public EnemyInfo enemy;`
- **Métodos:**
  - `method_0` (`ExUsecBrainClass.cs:16`): `public Vector3 method_0()` — chamadores (il-index): `ExUsecBrainClass::method_21` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

### `Class234` (aninhada em `ExUsecBrainClass`) — Fechamento do compilador

`ExUsecBrainClass.cs`, 461 linhas. Declaração: `public class Class234` (`ExUsecBrainClass.cs:23`), corpo até `:31`.

Classe de fechamento gerada pelo compilador: delegado que devolve a posição atual do inimigo de um par chave-valor (`enemyInfo.Value.CurrPosition`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `ExUsecBrainClass::method_22`
- **Estado:**
  - `enemyInfo` (`ExUsecBrainClass.cs:25`): `public KeyValuePair<IPlayer, EnemyInfo> enemyInfo;`
- **Métodos:**
  - `method_0` (`ExUsecBrainClass.cs:27`): `public Vector3 method_0()` — chamadores (il-index): `ExUsecBrainClass::method_22` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass310` — Cérebro Arena

`GClass310.cs`, 93 linhas, herda de `BaseBrain`. Declaração: `public class GClass310 : BaseBrain` (`GClass310.cs:6`), corpo até `:93`.

`GClass310` (ArenaFighterLayersStrategy). Papéis: arenaFighter. `ShortName` `ArenaFighter`. 10 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), FightRequestLayer (70). Se o bot é chefe (`Boss.IamBoss`), assina `OnKill += method_6` (`GClass310.cs:63`); a única desinscrição está dentro do próprio callback (`:86`), então só ocorre se o evento disparar.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Singleton<BotEventHandler>.Instance.OnKill += method_6;` (`GClass310.cs:63`), `Singleton<BotEventHandler>.Instance.OnKill -= method_6;` (`GClass310.cs:86`)
  - Laços: `foreach (Player allAlivePlayers in Singleton<GameWorld>.Instance.AllAlivePlayersList)` (`GClass310.cs:78`)
- **Estado:**
  - `Int_0` (`GClass310.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass310.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass310.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass310.cs:18`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass310.cs:21`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass310.cs:24`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass310.cs:27`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass310.cs:30`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass310.cs:33`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass310.cs:36`): `public const int Int_9 = 12;`
- **Métodos:**
  - `GClass310` (`GClass310.cs:38`): `public GClass310(BotOwner owner)`
  - `EventsPriority` (`GClass310.cs:67`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass310.cs:72`): `public void method_6(IPlayer killer, IPlayer target)` — chamadores (il-index): `GClass310::.ctor` (ponteiro), `GClass310::method_6` (ponteiro)
  - `ShortName` (`GClass310.cs:89`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass311` — Cérebro assalto em grupo

`GClass311.cs`, 94 linhas, herda de `BaseBrain`. Declaração: `public class GClass311 : BaseBrain` (`GClass311.cs:5`), corpo até `:94`.

`GClass311` (AssaultGroupLayersStrategy). Papéis: assaultGroup [withPursuit: true]. `ShortName` `PMC`. 14 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), ForcedForHelpAssaultLayer (75). O construtor recebe `withPursuit` (`GClass311.cs:49`); só com ele ligado cria a camada condicional de perseguição (`:70`). Não assina eventos.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass311.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass311.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass311.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass311.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass311.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass311.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass311.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass311.cs:29`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass311.cs:32`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass311.cs:35`): `public const int Int_9 = 10;`
  - `Int_10` (`GClass311.cs:38`): `public const int Int_10 = 11;`
  - `Int_11` (`GClass311.cs:41`): `public const int Int_11 = 12;`
  - `Int_12` (`GClass311.cs:44`): `public const int Int_12 = 13;`
  - `Int_13` (`GClass311.cs:47`): `public const int Int_13 = 14;`
- **Métodos:**
  - `GClass311` (`GClass311.cs:49`): `public GClass311(BotOwner owner, bool withPursuit)`
  - `EventsPriority` (`GClass311.cs:85`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass311.cs:90`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass312` — Cérebro Boar chefe

`GClass312.cs`, 46 linhas, herda de `BaseBrain`. Declaração: `public class GClass312 : BaseBrain` (`GClass312.cs:5`), corpo até `:46`.

`GClass312` (BossBoarLayersStrategy). Papéis: bossBoar. `ShortName` `BossBoar`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: BoarAvoidDangerLayer (100), WarnPlayerLayer (75), MalfunctionLayer (60). Só monta as camadas (`GClass312.cs:22`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass312.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass312.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass312.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass312.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass312.cs:20`): `public const int Int_4 = 11;`
- **Métodos:**
  - `GClass312` (`GClass312.cs:22`): `public GClass312(BotOwner owner)`
  - `ShortName` (`GClass312.cs:37`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass312.cs:42`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass313` — Cérebro Boar atirador

`GClass313.cs`, 44 linhas, herda de `BaseBrain`. Declaração: `public class GClass313 : BaseBrain` (`GClass313.cs:5`), corpo até `:44`.

`GClass313` (BossBoarSniperLayersStrategy). Papéis: bossBoarSniper. `ShortName` `BoarSniper`. 4 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), BoarSniperEnemyLayer (30), BoarSniperTargetLayer (20). Só monta as camadas (`GClass313.cs:22`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass313.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass313.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass313.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass313.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass313.cs:20`): `public const int Int_4 = 5;`
- **Métodos:**
  - `GClass313` (`GClass313.cs:22`): `public GClass313(BotOwner owner)`
  - `EventsPriority` (`GClass313.cs:35`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass313.cs:40`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass314` — Cérebro Bully chefe

`GClass314.cs`, 56 linhas, herda de `BaseBrain`. Declaração: `public class GClass314 : BaseBrain` (`GClass314.cs:5`), corpo até `:56`.

`GClass314` (BossBullyLayersStrategy). Papéis: bossBully. `ShortName` `BossBully`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Só monta as camadas (`GClass314.cs:28`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass314.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass314.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass314.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass314.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass314.cs:20`): `public const int Int_4 = 6;`
  - `Int_5` (`GClass314.cs:23`): `public const int Int_5 = 11;`
  - `Int_6` (`GClass314.cs:26`): `public const int Int_6 = 12;`
- **Métodos:**
  - `GClass314` (`GClass314.cs:28`): `public GClass314(BotOwner owner)`
  - `EventsPriority` (`GClass314.cs:47`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass314.cs:52`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass315` — Cérebro Killa agressivo

`GClass315.cs`, 101 linhas, herda de `BaseBrain`. Declaração: `public class GClass315 : BaseBrain` (`GClass315.cs:8`), corpo até `:101`.

`GClass315` (Killa agressivo, evento Labirinto). Papéis: bossKillaAgro. `ShortName` `KillaAgro`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), FightRequestLayer (70). Lê `BotsMinotaurLabirint.ControlPosition` (`GClass315.cs:57`) e mantém um `GClass25(10f, method_6)` (`:43`) que o `ManualUpdate` (`:70-74`) atualiza todo frame; `method_6` (`:76`) procura jogadores com inventário aberto a até 2 m dessa posição. **Não chama `BotsMinotaurLabirint.Init`** (só `GClass318` e `GClass364` chamam).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in Owner.EnemiesController.EnemyInfos)` (`GClass315.cs:78`)
- **Estado:**
  - `Int_0` (`GClass315.cs:11`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass315.cs:14`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass315.cs:17`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass315.cs:20`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass315.cs:23`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass315.cs:26`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass315.cs:29`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass315.cs:32`): `public const int Int_7 = 12;`
  - `Gclass25_0` (`GClass315.cs:35`): `public GClass25 Gclass25_0;`
  - `Vector3_0` (`GClass315.cs:38`): `public Vector3 Vector3_0;`
- **Métodos:**
  - `GClass315` (`GClass315.cs:40`): `public GClass315(BotOwner owner)`
  - `ManualUpdate` (`GClass315.cs:70`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass315.cs:76`): `public void method_6()` — chamadores (il-index): `GClass315::.ctor` (ponteiro)
  - `EventsPriority` (`GClass315.cs:92`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass315.cs:97`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass316` — Cérebro Partisan

`GClass316.cs`, 138 linhas, herda de `BaseBrain`. Declaração: `public class GClass316 : BaseBrain` (`GClass316.cs:7`), corpo até `:138`.

`GClass316` (Partisan). Papéis: bossPartisan. `ShortName` `BossPartisan`. 13 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (130), MalfunctionLayer (120), PartisanFightManyLayer (110). Assina `Memory.OnGoalEnemyChanged += method_6` (`GClass316.cs:97`); `method_6` (`:109`) chama `MinesData.CacheAllInRadius(GoalEnemy.CurrPosition, 50f)` (`:113`) com intervalo de 180 s (`:111`). O `Dispose` cancela a inscrição (`:125`). O `ManualUpdate` (`:104`) só chama a base.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Time.time - Float_0 > 180f && Owner.Memory.HaveEnemy)` (`GClass316.cs:111`)
  - Inscrições em evento: `Owner.Memory.OnGoalEnemyChanged += method_6;` (`GClass316.cs:97`), `Owner.Memory.OnGoalEnemyChanged -= method_6;` (`GClass316.cs:125`)
- **Estado:**
  - `Int_0` (`GClass316.cs:24`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass316.cs:27`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass316.cs:30`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass316.cs:33`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass316.cs:36`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass316.cs:39`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass316.cs:42`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass316.cs:45`): `public const int Int_7 = 12;`
  - `Int_8` (`GClass316.cs:48`): `public const int Int_8 = 14;`
  - `Int_9` (`GClass316.cs:51`): `public const int Int_9 = 17;`
  - `Int_10` (`GClass316.cs:54`): `public const int Int_10 = 18;`
  - `Int_11` (`GClass316.cs:57`): `public const int Int_11 = 16;`
  - `Int_12` (`GClass316.cs:60`): `public const int Int_12 = 15;`
  - `Float_0` (`GClass316.cs:63`): `public float Float_0 = float.MinValue;`
  - `Gclass135_0` (`GClass316.cs:66`): `public GClass135 Gclass135_0;`
- **Métodos:**
  - `GClass316` (`GClass316.cs:68`): `public GClass316(BotOwner owner)`
  - `ManualUpdate` (`GClass316.cs:104`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass316.cs:109`): `public void method_6(BotOwner obj)` — chamadores (il-index): `GClass316::.ctor` (ponteiro), `GClass316::Dispose` (ponteiro)
  - `method_7` (`GClass316.cs:119`): `public void method_7()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass316.cs:123`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass316.cs:129`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass316.cs:134`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

### `Class231` (aninhada em `GClass316`) — Fechamento do compilador

`GClass316.cs`, 138 linhas. Declaração: `public class Class231` (`GClass316.cs:11`), corpo até `:21`.

Classe de fechamento gerada pelo compilador: delegado estático em cache que devolve sempre `true` (`GClass316.cs:11-21`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass316/Class231::.cctor`
- **Estado:**
  - `class231_0` (`GClass316.cs:13`): `public static readonly Class231 class231_0 = new Class231();`
  - `func_0` (`GClass316.cs:15`): `public static Func<bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass316.cs:17`): `public bool method_0()` — chamadores (il-index): `GClass316::.ctor` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass317` — Cérebro Sanitar chefe

`GClass317.cs`, 80 linhas, herda de `BaseBrain`. Declaração: `public class GClass317 : BaseBrain` (`GClass317.cs:5`), corpo até `:80`.

`GClass317` (BossSanitarLayersStrategy). Papéis: bossSanitar. `ShortName` `BossSanitar`. 9 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Expõe `ForceRecalcShootPos` (`GClass317.cs:71`). Não assina eventos.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass317.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass317.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass317.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass317.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass317.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass317.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass317.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass317.cs:29`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass317.cs:32`): `public const int Int_8 = 11;`
  - `Int_9` (`GClass317.cs:35`): `public const int Int_9 = 12;`
  - `Gclass147_0` (`GClass317.cs:38`): `public GClass147 Gclass147_0;`
  - `Gclass149_0` (`GClass317.cs:41`): `public GClass149 Gclass149_0;`
- **Métodos:**
  - `EventsPriority` (`GClass317.cs:43`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `GClass317` (`GClass317.cs:48`): `public GClass317(BotOwner owner)`
  - `ForceRecalcShootPos` (`GClass317.cs:71`): `public void ForceRecalcShootPos()` — chamadores (il-index): `BossLogicClass::method_4`
  - `ShortName` (`GClass317.cs:76`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass318` — Cérebro Tagilla agressivo

`GClass318.cs`, 72 linhas, herda de `BaseBrain`. Declaração: `public class GClass318 : BaseBrain` (`GClass318.cs:5`), corpo até `:72`.

`GClass318` (Tagilla agressivo, Labirinto). Papéis: bossTagillaAgro. `ShortName` `TagillaAgro`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), FightRequestLayer (70). Chama `BotsMinotaurLabirint.Init(owner, BotsController)` (`GClass318.cs:34`) e assina `GetPlayer.OnIPlayerDeadOrUnspawn += method_6` (`:35`); `method_6` avisa `TagillaDeath` (`:54`); o `Dispose` cancela (`:59`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `owner.GetPlayer.OnIPlayerDeadOrUnspawn += method_6;` (`GClass318.cs:35`), `Owner.GetPlayer.OnIPlayerDeadOrUnspawn -= method_6;` (`GClass318.cs:59`)
- **Estado:**
  - `Int_0` (`GClass318.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass318.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass318.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass318.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass318.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass318.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass318.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass318.cs:29`): `public const int Int_7 = 12;`
- **Métodos:**
  - `GClass318` (`GClass318.cs:31`): `public GClass318(BotOwner owner)`
  - `method_6` (`GClass318.cs:52`): `public void method_6(IPlayer obj)` — chamadores (il-index): `GClass318::.ctor` (ponteiro), `GClass318::Dispose` (ponteiro)
  - `Dispose` (`GClass318.cs:57`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass318.cs:63`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass318.cs:68`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass319` — Cérebro Tagilla

`GClass319.cs`, 61 linhas, herda de `BaseBrain`. Declaração: `public class GClass319 : BaseBrain` (`GClass319.cs:5`), corpo até `:61`.

`GClass319` (BossTagillaLayersStrategy). Papéis: bossTagilla, infectedTagilla. `ShortName` `Tagilla`. 8 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), FightRequestLayer (70). Só monta as camadas (`GClass319.cs:31`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass319.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass319.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass319.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass319.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass319.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass319.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass319.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass319.cs:29`): `public const int Int_7 = 12;`
- **Métodos:**
  - `GClass319` (`GClass319.cs:31`): `public GClass319(BotOwner owner)`
  - `EventsPriority` (`GClass319.cs:52`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass319.cs:57`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass320` — Cérebro de teste

`GClass320.cs`, 36 linhas, herda de `BaseBrain`. Declaração: `public class GClass320 : BaseBrain` (`GClass320.cs:5`), corpo até `:36`.

`GClass320` (BossTestLayersStrategy). Papéis: bossTest. `ShortName` `BossTest`. 3 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (180), TestLayer (100), TestSecondLayer (80). Cérebro de desenvolvimento (`BossTest`), com as camadas de teste do N16 (`GClass320.cs:16`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass320.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass320.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass320.cs:14`): `public const int Int_2 = 3;`
- **Métodos:**
  - `GClass320` (`GClass320.cs:16`): `public GClass320(BotOwner owner)`
  - `EventsPriority` (`GClass320.cs:27`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass320.cs:32`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** descartar (código de teste)

## `GClass321` — Cérebro Zryachiy chefe

`GClass321.cs`, 56 linhas, herda de `BaseBrain`. Declaração: `public class GClass321 : BaseBrain` (`GClass321.cs:5`), corpo até `:56`.

`GClass321` (BossZryachiyLayersStrategy). Papéis: bossZryachiy. `ShortName` `BossZryachiy`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), WarnPlayerLayer (75), ZryachiyCloseFightLayer (50). Só monta as camadas (`GClass321.cs:28`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass321.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass321.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass321.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass321.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass321.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass321.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass321.cs:26`): `public const int Int_6 = 11;`
- **Métodos:**
  - `GClass321` (`GClass321.cs:28`): `public GClass321(BotOwner owner)`
  - `ShortName` (`GClass321.cs:47`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass321.cs:52`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass322` — Cérebro Scav amaldiçoado

`GClass322.cs`, 83 linhas, herda de `BaseBrain`. Declaração: `public class GClass322 : BaseBrain` (`GClass322.cs:5`), corpo até `:83`.

`GClass322` (CursedAssaultLayersStrategy). Papéis: cursedAssault. `ShortName` `CursAssault`. 11 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Monta as camadas do `cursedAssault` (`GClass322.cs:46`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass322.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass322.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass322.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass322.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass322.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass322.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass322.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass322.cs:29`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass322.cs:32`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass322.cs:35`): `public const int Int_9 = 10;`
  - `Int_10` (`GClass322.cs:38`): `public const int Int_10 = 11;`
  - `Int_11` (`GClass322.cs:41`): `public const int Int_11 = 12;`
  - `Int_12` (`GClass322.cs:44`): `public const int Int_12 = 13;`
- **Métodos:**
  - `GClass322` (`GClass322.cs:46`): `public GClass322(BotOwner owner)`
  - `EventsPriority` (`GClass322.cs:74`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass322.cs:79`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass324` — Cérebro infectados (zumbis)

`GClass324.cs`, 204 linhas, herda de `BaseBrain`. Declaração: `public class GClass324 : BaseBrain` (`GClass324.cs:11`), corpo até `:204`.

`GClass324` (infectados). Papéis: infectedAssault, infectedPmc, infectedCivil, infectedLaborant. `ShortName` `None`. 6 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: InfectedWaitLayer (90), InfectedFightRequestLayer (70), InfectedPeacefulRequestLayer (65). **`ShortName` calculado em runtime** (`GClass324.cs:171-180`): `InfectedSlow`, `InfectedFast`, `InfectedShooting` ou `Zombie[?]` conforme o modo do zumbi (por isso a tabela `00a` mostra `None`). A camada de ataque `GClass98` nasce com prioridade 61 (`:87`); chama `Loyalty.MarkAsCanBeFreeKilled()` (`:99`) e assina `HalloweenGameEvent.OnCallAction += method_7` (`:95`, cancelado em `:201`). O `ManualUpdate` (`:102-114`) troca para a arma branca quando o modo não é `Shooting` e a mão não segura o item da bainha. `method_7` (`:161`) recebe o chamado da horda: define a perseguição ativa (`SetActivePursuit`) e adiciona o ponto à busca do grupo (`AddPointToSearch(position, 1000f, Owner)`). `GetZombieModeByDifficulty` (`:150`) escolhe o modo pela dificuldade.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.GameEventsData.HalloweenGameEvent.OnCallAction += method_7;` (`GClass324.cs:95`), `Owner.GameEventsData.HalloweenGameEvent.OnCallAction -= method_7;` (`GClass324.cs:201`)
  - Laços: `for (float num = minSpawnDistToPlayer; num <= minSpawnDistToPlayer * 3f; num += 20f)` (`GClass324.cs:123`), `foreach (Player item in allPlayers)` (`GClass324.cs:128`)
- **Estado:**
  - `Int_0` (`GClass324.cs:47`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass324.cs:50`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass324.cs:53`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass324.cs:56`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass324.cs:59`): `public const int Int_4 = 6;`
  - `Int_5` (`GClass324.cs:62`): `public const int Int_5 = 7;`
  - `Gclass674_0` (`GClass324.cs:65`): `public GClass674 Gclass674_0;`
  - `Gclass98_0` (`GClass324.cs:68`): `public GClass98 Gclass98_0;`
  - `EzombieMode_0` (`GClass324.cs:71`): `public GClass98.EZombieMode EzombieMode_0;`
  - `Class101_0` (`GClass324.cs:74`): `public Class101 Class101_0;`
  - `CurrentZombieMode` (`GClass324.cs:76`): `public GClass98.EZombieMode CurrentZombieMode => Gclass98_0.CurrentZombieMode;`
- **Métodos:**
  - `GClass324` (`GClass324.cs:78`): `public GClass324(BotOwner owner)`
  - `ManualUpdate` (`GClass324.cs:102`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass324.cs:116`): `public void method_6(Vector3 point)` — chamadores (il-index): `GClass324::.ctor`
  - `GetZombieModeByDifficulty` (`GClass324.cs:150`): `public static GClass98.EZombieMode GetZombieModeByDifficulty(BotDifficulty difficulty)` — chamadores (il-index): `GClass324::.ctor`, `GClass467::method_1`
  - `method_7` (`GClass324.cs:161`): `public void method_7(Vector3 positionToCheck, float callRadiusSqr, GClass674 activePursuit)` — chamadores (il-index): `GClass324::.ctor` (ponteiro), `GClass324::Dispose` (ponteiro)
  - `ShortName` (`GClass324.cs:171`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass324.cs:182`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `SetCanAttack` (`GClass324.cs:187`): `public void SetCanAttack(bool canAttack)` — chamadores (il-index): `GClass673::method_0`
  - `Dispose` (`GClass324.cs:199`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

### `Class232` (aninhada em `GClass324`) — Fechamento do compilador

`GClass324.cs`, 204 linhas. Declaração: `public class Class232` (`GClass324.cs:14`), corpo até `:44`.

Classe de fechamento gerada pelo compilador: dois filtros usados ao escolher ponto de spawn da horda: `method_0` aceita jogador que seja inimigo do bot (ou humano) e `method_1` aceita o ponto longe de todos os jogadores (`sDistTooClose`) e do ponto de referência (`GClass324.cs:14-41`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass324::method_6`
- **Fatos copiados do código (não editar):**
  - Laços: `foreach (Player item in allPlayers)` (`GClass324.cs:35`)
- **Estado:**
  - `gclass324_0` (`GClass324.cs:16`): `public GClass324 gclass324_0;`
  - `allPlayers` (`GClass324.cs:18`): `public IEnumerable<Player> allPlayers;`
  - `sDistTooClose` (`GClass324.cs:20`): `public float sDistTooClose;`
  - `point` (`GClass324.cs:22`): `public Vector3 point;`
- **Métodos:**
  - `method_0` (`GClass324.cs:24`): `public bool method_0(Player x)` — chamadores (il-index): `GClass324::method_6` (ponteiro)
  - `method_1` (`GClass324.cs:33`): `public bool method_1(GroupPoint pointToCheck)` — chamadores (il-index): `GClass324::method_6` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass325` — Cérebro Obdolbos

`GClass325.cs`, 39 linhas, herda de `BaseBrain`. Declaração: `public class GClass325 : BaseBrain` (`GClass325.cs:5`), corpo até `:39`.

`GClass325` (ObdolbosLayersStrategy). Papéis: crazyAssaultEvent. `ShortName` `Obdolbs`. 3 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), ObdolbosEventFightLayer (72), ObdolbosEventPatrolLayer (10). Só monta as camadas do evento (`GClass325.cs:19`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass325.cs:8`): `public const int Int_0 = 3;`
  - `Int_1` (`GClass325.cs:11`): `public const int Int_1 = 4;`
  - `Int_2` (`GClass325.cs:14`): `public const int Int_2 = 5;`
  - `Int_3` (`GClass325.cs:17`): `public const int Int_3 = 14;`
- **Métodos:**
  - `GClass325` (`GClass325.cs:19`): `public GClass325(BotOwner owner)`
  - `EventsPriority` (`GClass325.cs:30`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass325.cs:35`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass329` — Cérebro seguidor BigPipe

`GClass329.cs`, 61 linhas, herda de `BaseBrain`. Declaração: `public class GClass329 : BaseBrain` (`GClass329.cs:5`), corpo até `:61`.

`GClass329` (FollowerBigPipeLayersStrategy). Papéis: followerBigPipe. `ShortName` `BigPipe`. 8 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Só monta as camadas (`GClass329.cs:31`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass329.cs:8`): `public const int Int_0 = 2;`
  - `Int_1` (`GClass329.cs:11`): `public const int Int_1 = 3;`
  - `Int_2` (`GClass329.cs:14`): `public const int Int_2 = 4;`
  - `Int_3` (`GClass329.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass329.cs:20`): `public const int Int_4 = 8;`
  - `Int_5` (`GClass329.cs:23`): `public const int Int_5 = 11;`
  - `Int_6` (`GClass329.cs:26`): `public const int Int_6 = 12;`
  - `Int_7` (`GClass329.cs:29`): `public const int Int_7 = 13;`
- **Métodos:**
  - `GClass329` (`GClass329.cs:31`): `public GClass329(BotOwner owner)`
  - `EventsPriority` (`GClass329.cs:52`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass329.cs:57`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass330` — Cérebro seguidor BirdEye

`GClass330.cs`, 71 linhas, herda de `BaseBrain`. Declaração: `public class GClass330 : BaseBrain` (`GClass330.cs:5`), corpo até `:71`.

`GClass330`. Papéis: followerBirdEye. `ShortName` `BirdEye`. 9 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). O `ManualUpdate` (`GClass330.cs:62`) apenas chama a base.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass330.cs:8`): `public const int Int_0 = 2;`
  - `Int_1` (`GClass330.cs:11`): `public const int Int_1 = 7;`
  - `Int_2` (`GClass330.cs:14`): `public const int Int_2 = 5;`
  - `Int_3` (`GClass330.cs:17`): `public const int Int_3 = 12;`
  - `Int_4` (`GClass330.cs:20`): `public const int Int_4 = 3;`
  - `Int_5` (`GClass330.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass330.cs:26`): `public const int Int_6 = 8;`
  - `Int_7` (`GClass330.cs:29`): `public const int Int_7 = 11;`
  - `Int_8` (`GClass330.cs:32`): `public const int Int_8 = 13;`
- **Métodos:**
  - `GClass330` (`GClass330.cs:34`): `public GClass330(BotOwner owner)`
  - `EventsPriority` (`GClass330.cs:57`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass330.cs:62`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass330.cs:67`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass331` — Cérebro seguidor do Boar

`GClass331.cs`, 79 linhas, herda de `BaseBrain`. Declaração: `public class GClass331 : BaseBrain` (`GClass331.cs:5`), corpo até `:79`.

`GClass331` (FollowerBoarLayersStrategy). Papéis: followerBoar [closePatrol: false], followerBoarClose1 [closePatrol: true], followerBoarClose2 [closePatrol: true]. `ShortName` `None`. 10 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: BoarAvoidDangerLayer (120), ExUsecPeacefulRequestLayer (80), MalfunctionLayer (78). O construtor recebe `closePatrol` (`GClass331.cs:37`) e o `ShortName` devolve o campo `String_0`, `"FlBoarCl"` ou `"FlBoarSt"` (`:57`, `:62`, `:70`): é por isso que a tabela `00a` mostra `None`.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate` ×2
- **Estado:**
  - `Int_0` (`GClass331.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass331.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass331.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass331.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass331.cs:20`): `public const int Int_4 = 6;`
  - `Int_5` (`GClass331.cs:23`): `public const int Int_5 = 7;`
  - `Int_6` (`GClass331.cs:26`): `public const int Int_6 = 8;`
  - `Int_7` (`GClass331.cs:29`): `public const int Int_7 = 9;`
  - `Int_8` (`GClass331.cs:32`): `public const int Int_8 = 11;`
  - `String_0` (`GClass331.cs:35`): `public string String_0;`
- **Métodos:**
  - `GClass331` (`GClass331.cs:37`): `public GClass331(BotOwner owner, bool closePatrol)`
  - `ShortName` (`GClass331.cs:70`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass331.cs:75`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass332` — Cérebro seguidor Bully

`GClass332.cs`, 71 linhas, herda de `BaseBrain`. Declaração: `public class GClass332 : BaseBrain` (`GClass332.cs:5`), corpo até `:71`.

`GClass332` (FollowerBullyLayersStrategy). Papéis: followerBully. `ShortName` `FollowerBully`. 10 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Só monta as camadas (`GClass332.cs:37`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass332.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass332.cs:11`): `public const int Int_1 = 7;`
  - `Int_2` (`GClass332.cs:14`): `public const int Int_2 = 2;`
  - `Int_3` (`GClass332.cs:17`): `public const int Int_3 = 3;`
  - `Int_4` (`GClass332.cs:20`): `public const int Int_4 = 4;`
  - `Int_5` (`GClass332.cs:23`): `public const int Int_5 = 5;`
  - `Int_6` (`GClass332.cs:26`): `public const int Int_6 = 6;`
  - `Int_7` (`GClass332.cs:29`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass332.cs:32`): `public const int Int_8 = 11;`
  - `Int_9` (`GClass332.cs:35`): `public const int Int_9 = 12;`
- **Métodos:**
  - `GClass332` (`GClass332.cs:37`): `public GClass332(BotOwner owner)`
  - `EventsPriority` (`GClass332.cs:62`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass332.cs:67`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass333` — Cérebro seguidor Sanitar

`GClass333.cs`, 95 linhas, herda de `BaseBrain`. Declaração: `public class GClass333 : BaseBrain` (`GClass333.cs:5`), corpo até `:95`.

`GClass333` (FollowerSanitarLayersStrategy). Papéis: followerSanitar. `ShortName` `FollowerSanitar`. 11 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Guarda o chefe com `SetBossSanitar` (`GClass333.cs:85`) e expõe `ForceRecalcShootPos` (`:80`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass333.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass333.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass333.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass333.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass333.cs:20`): `public const int Int_4 = 6;`
  - `Int_5` (`GClass333.cs:23`): `public const int Int_5 = 7;`
  - `Int_6` (`GClass333.cs:26`): `public const int Int_6 = 9;`
  - `Int_7` (`GClass333.cs:29`): `public const int Int_7 = 10;`
  - `Int_8` (`GClass333.cs:32`): `public const int Int_8 = 11;`
  - `Int_9` (`GClass333.cs:35`): `public const int Int_9 = 12;`
  - `Int_10` (`GClass333.cs:38`): `public const int Int_10 = 13;`
  - `Gclass148_0` (`GClass333.cs:41`): `public GClass148 Gclass148_0;`
  - `Gclass149_0` (`GClass333.cs:44`): `public GClass149 Gclass149_0;`
  - `Id` (`GClass333.cs:46`): `public int Id => Owner.Id;`
- **Métodos:**
  - `GClass333` (`GClass333.cs:48`): `public GClass333(BotOwner owner)`
  - `EventsPriority` (`GClass333.cs:75`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ForceRecalcShootPos` (`GClass333.cs:80`): `public void ForceRecalcShootPos()` — chamadores (il-index): `BossLogicClass::method_4`, `GClass440::method_5`
  - `SetBossSanitar` (`GClass333.cs:85`): `public void SetBossSanitar(GInterface7 bossSanitar)` — chamadores (il-index): `BossLogicClass::method_6` ×2
  - `ShortName` (`GClass333.cs:91`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass334` — Cérebro seguidor Tagilla

`GClass334.cs`, 66 linhas, herda de `BaseBrain`. Declaração: `public class GClass334 : BaseBrain` (`GClass334.cs:5`), corpo até `:66`.

`GClass334` (FollowerTagillaLayersStrategy). Papéis: followerTagilla. `ShortName` `TagillaFollower`. 9 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), FightRequestLayer (70). Só monta as camadas (`GClass334.cs:34`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass334.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass334.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass334.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass334.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass334.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass334.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass334.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass334.cs:29`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass334.cs:32`): `public const int Int_8 = 12;`
- **Métodos:**
  - `GClass334` (`GClass334.cs:34`): `public GClass334(BotOwner owner)`
  - `EventsPriority` (`GClass334.cs:57`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass334.cs:62`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass335` — Cérebro seguidor Zryachiy

`GClass335.cs`, 56 linhas, herda de `BaseBrain`. Declaração: `public class GClass335 : BaseBrain` (`GClass335.cs:5`), corpo até `:56`.

`GClass335` (FollowerZryachiyLayersStrategy). Papéis: followerZryachiy. `ShortName` `Fl_Zraychiy`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), WarnPlayerLayer (75), ZryachiyCloseFightLayer (50). Só monta as camadas (`GClass335.cs:28`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass335.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass335.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass335.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass335.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass335.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass335.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass335.cs:26`): `public const int Int_6 = 11;`
- **Métodos:**
  - `GClass335` (`GClass335.cs:28`): `public GClass335(BotOwner owner)`
  - `ShortName` (`GClass335.cs:47`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass335.cs:52`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass336` — Cérebro Gifter (Natal)

`GClass336.cs`, 117 linhas, herda de `BaseBrain`. Declaração: `public class GClass336 : BaseBrain` (`GClass336.cs:8`), corpo até `:117`.

`GClass336` (Gifter). Papéis: gifter. `ShortName` `Gifter`. 11 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), GifterLayer (70). Assina `ItemTaker.OnItemTaken += method_6` (`GClass336.cs:71`) e `BotEventHandler.OnKill += method_7` (`:72`); o `Dispose` cancela os dois (`:114-115`), e `method_7` também cancela `OnKill` (`:103`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.ItemTaker.OnItemTaken += method_6;` (`GClass336.cs:71`), `Singleton<BotEventHandler>.Instance.OnKill += method_7;` (`GClass336.cs:72`), `Singleton<BotEventHandler>.Instance.OnKill -= method_7;` (`GClass336.cs:103`), `Owner.ItemTaker.OnItemTaken -= method_6;` (`GClass336.cs:114`), `Singleton<BotEventHandler>.Instance.OnKill -= method_7;` (`GClass336.cs:115`)
  - Laços: `foreach (KeyValuePair<BotZone, GClass575> item in Owner.BotsController.Groups())` (`GClass336.cs:95`), `foreach (BotsGroup group in value.GetGroups(notNull: true))` (`GClass336.cs:98`)
- **Estado:**
  - `Int_0` (`GClass336.cs:11`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass336.cs:14`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass336.cs:17`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass336.cs:20`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass336.cs:23`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass336.cs:26`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass336.cs:29`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass336.cs:32`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass336.cs:35`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass336.cs:38`): `public const int Int_9 = 10;`
  - `Int_10` (`GClass336.cs:41`): `public const int Int_10 = 11;`
  - `Int_11` (`GClass336.cs:44`): `public const int Int_11 = 12;`
- **Métodos:**
  - `GClass336` (`GClass336.cs:46`): `public GClass336(BotOwner owner)`
  - `EventsPriority` (`GClass336.cs:75`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass336.cs:80`): `public void method_6(Item itm, IPlayer itemLastOwner)` — chamadores (il-index): `GClass336::.ctor` (ponteiro), `GClass336::Dispose` (ponteiro)
  - `method_7` (`GClass336.cs:88`): `public void method_7(IPlayer killer, IPlayer target)` — chamadores (il-index): `GClass336::.ctor` (ponteiro), `GClass336::Dispose` (ponteiro), `GClass336::method_7` (ponteiro)
  - `ShortName` (`GClass336.cs:106`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass336.cs:111`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass338` — Cérebro Gluhar chefe

`GClass338.cs`, 59 linhas, herda de `GClass337`. Declaração: `public class GClass338 : GClass337` (`GClass338.cs:5`), corpo até `:59`.

`GClass338` (BossGluharLayersStrategy). Papéis: bossGluhar. `ShortName` `BossGluhar`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (90), MalfunctionLayer (88), BossGluharFightLayer (65). Só monta as camadas (`GClass338.cs:31`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass338.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass338.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass338.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass338.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass338.cs:20`): `public const int Int_4 = 7;`
  - `Int_5` (`GClass338.cs:23`): `public const int Int_5 = 8;`
  - `Int_6` (`GClass338.cs:26`): `public const int Int_6 = 12;`
  - `Int_7` (`GClass338.cs:29`): `public const int Int_7 = 13;`
- **Métodos:**
  - `GClass338` (`GClass338.cs:31`): `public GClass338(BotOwner owner)`
  - `EventsPriority` (`GClass338.cs:50`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass338.cs:55`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass339` — Cérebro Gluhar assaltante

`GClass339.cs`, 120 linhas, herda de `GClass337`. Declaração: `public class GClass339 : GClass337` (`GClass339.cs:5`), corpo até `:120`.

`GClass339`. Papéis: followerGluharAssault. `ShortName` `FollowerGluharAssault`. 12 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). `method_6` (`GClass339.cs:100`), sem chefe guardado, usa `BossToFollow` se já existe (`SubFindBoss`, `:106`) ou assina `BotFollower.OnBossFinded += method_7` (`:110`); o callback se cancela (`:118`). `SetBoss` está em `:92`.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.BotFollower.OnBossFinded += method_7;` (`GClass339.cs:110`), `Owner.BotFollower.OnBossFinded -= method_7;` (`GClass339.cs:118`)
- **Estado:**
  - `Int_0` (`GClass339.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass339.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass339.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass339.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass339.cs:20`): `public const int Int_4 = 7;`
  - `Int_5` (`GClass339.cs:23`): `public const int Int_5 = 8;`
  - `Int_6` (`GClass339.cs:26`): `public const int Int_6 = 9;`
  - `Int_7` (`GClass339.cs:29`): `public const int Int_7 = 10;`
  - `Int_8` (`GClass339.cs:32`): `public const int Int_8 = 11;`
  - `Int_9` (`GClass339.cs:35`): `public const int Int_9 = 12;`
  - `Int_10` (`GClass339.cs:38`): `public const int Int_10 = 15;`
  - `Int_11` (`GClass339.cs:41`): `public const int Int_11 = 43;`
  - `Gclass67_0` (`GClass339.cs:44`): `public GClass67 Gclass67_0;`
  - `Gclass90_0` (`GClass339.cs:47`): `public GClass90 Gclass90_0;`
  - `Gclass64_0` (`GClass339.cs:50`): `public GClass64 Gclass64_0;`
- **Métodos:**
  - `GClass339` (`GClass339.cs:52`): `public GClass339(BotOwner owner)`
  - `EventsPriority` (`GClass339.cs:82`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass339.cs:87`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `SetBoss` (`GClass339.cs:92`): `public override void SetBoss(GClass435 gluhar)` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass339.cs:100`): `public void method_6()` — chamadores (il-index): `GClass339::.ctor`
  - `method_7` (`GClass339.cs:115`): `public void method_7(IBossToFollow bossToFollow)` — chamadores (il-index): `GClass339::method_6` (ponteiro), `GClass339::method_7` (ponteiro)
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass340` — Cérebro Gluhar segurança

`GClass340.cs`, 103 linhas, herda de `GClass337`. Declaração: `public class GClass340 : GClass337` (`GClass340.cs:5`), corpo até `:103`.

`GClass340`. Papéis: followerGluharSecurity, followerGluharSnipe. `ShortName` `FollowerGluharProtect`. 11 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Mesmo mecanismo da `GClass339`: `OnBossFinded += method_7` (`GClass340.cs:93`) cancelado no próprio callback (`:101`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.BotFollower.OnBossFinded += method_7;` (`GClass340.cs:93`), `Owner.BotFollower.OnBossFinded -= method_7;` (`GClass340.cs:101`)
- **Estado:**
  - `Int_0` (`GClass340.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass340.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass340.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass340.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass340.cs:20`): `public const int Int_4 = 7;`
  - `Int_5` (`GClass340.cs:23`): `public const int Int_5 = 9;`
  - `Int_6` (`GClass340.cs:26`): `public const int Int_6 = 10;`
  - `Int_7` (`GClass340.cs:29`): `public const int Int_7 = 11;`
  - `Int_8` (`GClass340.cs:32`): `public const int Int_8 = 12;`
  - `Int_9` (`GClass340.cs:35`): `public const int Int_9 = 22;`
  - `Int_10` (`GClass340.cs:38`): `public const int Int_10 = 43;`
- **Métodos:**
  - `GClass340` (`GClass340.cs:40`): `public GClass340(BotOwner owner)`
  - `EventsPriority` (`GClass340.cs:68`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass340.cs:73`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `SetBoss` (`GClass340.cs:78`): `public override void SetBoss(GClass435 gluhar)` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass340.cs:83`): `public void method_6()` — chamadores (il-index): `GClass340::.ctor`
  - `method_7` (`GClass340.cs:98`): `public void method_7(IBossToFollow bossToFollow)` — chamadores (il-index): `GClass340::method_6` (ponteiro), `GClass340::method_7` (ponteiro)
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass341` — Cérebro Gluhar batedor

`GClass341.cs`, 202 linhas, herda de `GClass337`. Declaração: `public class GClass341 : GClass337` (`GClass341.cs:7`), corpo até `:202`.

`GClass341`. Papéis: followerGluharScout. `ShortName` `FollowerGluharScout`. 9 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). O `ManualUpdate` (`GClass341.cs:83-90`) roda `method_11` a cada 2 s: decide quando o batedor ataca pelas distâncias `GLUHAR_FOLLOWER_SCOUT_DIST_START_ATTACK` e `_END_ATTACK` (`:160`, `:176`) e consulta os seguidores do chefe (`:182`). Assina `OnScoutWannaAttack += method_8` no objeto do chefe (`:117`) **sem remover**; `OnBossFinded` sai no callback (`:136`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_2 < Time.time)` (`GClass341.cs:85`), `Float_2 = Time.time + 2f;` (`GClass341.cs:87`), `if (Float_1 < Time.time)` (`GClass341.cs:156`), `Float_1 = Time.time + 3f;` (`GClass341.cs:167`), `if (!(Float_1 < Time.time) || goalEnemy == null)` (`GClass341.cs:172`), `Float_1 = Time.time + 3f;` (`GClass341.cs:177`)
  - Inscrições em evento: `Owner.BotFollower.OnBossFinded += method_9;` (`GClass341.cs:107`), `gClass.OnScoutWannaAttack += method_8;` (`GClass341.cs:117`), `Owner.BotFollower.OnBossFinded -= method_9;` (`GClass341.cs:136`)
  - Laços: `foreach (BotOwner item in followers)` (`GClass341.cs:184`)
- **Estado:**
  - `Int_0` (`GClass341.cs:10`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass341.cs:13`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass341.cs:16`): `public const int Int_2 = 5;`
  - `Int_3` (`GClass341.cs:19`): `public const int Int_3 = 6;`
  - `Int_4` (`GClass341.cs:22`): `public const int Int_4 = 7;`
  - `Int_5` (`GClass341.cs:25`): `public const int Int_5 = 9;`
  - `Int_6` (`GClass341.cs:28`): `public const int Int_6 = 10;`
  - `Int_7` (`GClass341.cs:31`): `public const int Int_7 = 11;`
  - `Int_8` (`GClass341.cs:34`): `public const int Int_8 = 12;`
  - `Gclass68_0` (`GClass341.cs:37`): `public GClass68 Gclass68_0;`
  - `Float_0` (`GClass341.cs:40`): `public float Float_0 = 900f;`
  - `Bool_0` (`GClass341.cs:43`): `public bool Bool_0;`
  - `Bool_1` (`GClass341.cs:46`): `public bool Bool_1;`
  - `Float_1` (`GClass341.cs:49`): `public float Float_1;`
  - `Float_2` (`GClass341.cs:52`): `public float Float_2;`
- **Métodos:**
  - `GClass341` (`GClass341.cs:54`): `public GClass341(BotOwner owner)`
  - `EventsPriority` (`GClass341.cs:78`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass341.cs:83`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass341.cs:92`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass341.cs:97`): `public void method_6()` — chamadores (il-index): `GClass341::.ctor`
  - `method_7` (`GClass341.cs:112`): `public void method_7(IBossToFollow bossToFollow)` — chamadores (il-index): `GClass341::method_6`, `GClass341::method_9`
  - `method_8` (`GClass341.cs:125`): `public void method_8(BotOwner obj)` — chamadores (il-index): `GClass341::method_7` (ponteiro)
  - `method_9` (`GClass341.cs:133`): `public void method_9(IBossToFollow bossToFollow)` — chamadores (il-index): `GClass341::method_6` (ponteiro), `GClass341::method_9` (ponteiro)
  - `method_10` (`GClass341.cs:139`): `public void method_10()` — chamadores (il-index): `GClass341::method_8`
  - `method_11` (`GClass341.cs:147`): `public void method_11()` — chamadores (il-index): `GClass341::ManualUpdate`
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass342` — Cérebro Killa

`GClass342.cs`, 49 linhas, herda de `BaseBrain`. Declaração: `public class GClass342 : BaseBrain` (`GClass342.cs:5`), corpo até `:49`.

`GClass342` (KillaLayersStrategy). Papéis: bossKilla. `ShortName` `Killa`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), BossKillaLayer (60). Só monta as camadas (`GClass342.cs:25`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass342.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass342.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass342.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass342.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass342.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass342.cs:23`): `public const int Int_5 = 12;`
- **Métodos:**
  - `GClass342` (`GClass342.cs:25`): `public GClass342(BotOwner owner)`
  - `EventsPriority` (`GClass342.cs:40`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass342.cs:45`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass343` — Cérebro Kolontay chefe

`GClass343.cs`, 134 linhas, herda de `BaseBrain`. Declaração: `public class GClass343 : BaseBrain` (`GClass343.cs:6`), corpo até `:134`.

`GClass343`. Papéis: bossKolontay. `ShortName` `BossKolontay`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (90), MalfunctionLayer (88), KolontayEnemyNoAtMyHouse (77). Assina `Memory.OnGoalEnemyChanged += method_8` (`GClass343.cs:55`), `Melee.OnTryHit += method_6` (`:56`) e `GetPlayer.BeingHitAction += method_9` (`:71`); o `Dispose` cancela os três (`:124-126`). `method_8` silencia as falas por 30 s (`BotTalk.SetSilence(30f)`, `:103`); o bot provoca com a fala `Toxic` (`:15`, `:92`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.Memory.OnGoalEnemyChanged += method_8;` (`GClass343.cs:55`), `Owner.WeaponManager.Melee.OnTryHit += method_6;` (`GClass343.cs:56`), `Owner.GetPlayer.BeingHitAction += method_9;` (`GClass343.cs:71`), `Owner.Memory.OnGoalEnemyChanged -= method_8;` (`GClass343.cs:124`), `Owner.WeaponManager.Melee.OnTryHit -= method_6;` (`GClass343.cs:125`), `Owner.GetPlayer.BeingHitAction -= method_9;` (`GClass343.cs:126`)
  - Laços: `for (int i = 0; i < Owner.BotsGroup.MembersCount; i++)` (`GClass343.cs:81`)
- **Estado:**
  - `Int_0` (`GClass343.cs:20`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass343.cs:23`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass343.cs:26`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass343.cs:29`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass343.cs:32`): `public const int Int_4 = 7;`
  - `Int_5` (`GClass343.cs:35`): `public const int Int_5 = 8;`
  - `Int_6` (`GClass343.cs:38`): `public const int Int_6 = 11;`
  - `Int_7` (`GClass343.cs:41`): `public const int Int_7 = 12;`
  - `Float_0` (`GClass343.cs:44`): `public const float Float_0 = 5f;`
  - `Gclass111_0` (`GClass343.cs:47`): `public GClass111 Gclass111_0;`
  - `Gclass110_0` (`GClass343.cs:50`): `public GClass110 Gclass110_0;`
- **Métodos:**
  - `GClass343` (`GClass343.cs:52`): `public GClass343(BotOwner owner)`
  - `method_6` (`GClass343.cs:74`): `public void method_6(BotOwner obj)` — chamadores (il-index): `GClass343::.ctor` (ponteiro), `GClass343::Dispose` (ponteiro)
  - `method_7` (`GClass343.cs:79`): `public void method_7()` — chamadores (il-index): `GClass343::method_6`
  - `method_8` (`GClass343.cs:98`): `public void method_8(BotOwner obj)` — chamadores (il-index): `GClass343::.ctor` (ponteiro), `GClass343::Dispose` (ponteiro)
  - `EventsPriority` (`GClass343.cs:107`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `method_9` (`GClass343.cs:112`): `public void method_9(DamageInfoStruct damageInfo, EBodyPart bodyPart, float damageReducedByArmor)` — chamadores (il-index): `GClass343::.ctor` (ponteiro), `GClass343::Dispose` (ponteiro)
  - `Dispose` (`GClass343.cs:122`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass343.cs:130`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

### `Class235` (aninhada em `GClass343`) — Fechamento do compilador

`GClass343.cs`, 134 linhas. Declaração: `public class Class235` (`GClass343.cs:9`), corpo até `:17`.

Classe de fechamento gerada pelo compilador: ação que faz o bot falar `EPhraseTrigger.Toxic` imediatamente (`GClass343.cs:9-17`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass343::method_7`
- **Estado:**
  - `mem` (`GClass343.cs:11`): `public BotOwner mem;`
- **Métodos:**
  - `method_0` (`GClass343.cs:13`): `public void method_0()` — chamadores (il-index): `GClass343::method_7` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass344` — Cérebro Kolontay assaltante

`GClass344.cs`, 122 linhas, herda de `BaseBrain`. Declaração: `public class GClass344 : BaseBrain` (`GClass344.cs:5`), corpo até `:122`.

`GClass344`. Papéis: followerKolontayAssault. `ShortName` `FlKlnAslt`. 11 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), KolontayEnemyNoAtMyHouse (77). Assina `Memory.OnGoalEnemyChanged += method_6` (`GClass344.cs:61`) e **não tem `Dispose`**; o publicador é a memória do próprio bot, então não vaza. `method_7` (`:108`) avisa a lógica do chefe (`MyAssaultCheckProtect`) quando o inimigo visto pessoalmente está a menos de 25 m; `SetProtect` (`:117`) repassa o modo de proteção às camadas `GClass115` e `GClass113`.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.Memory.OnGoalEnemyChanged += method_6;` (`GClass344.cs:61`)
- **Estado:**
  - `Int_0` (`GClass344.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass344.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass344.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass344.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass344.cs:20`): `public const int Int_4 = 7;`
  - `Int_5` (`GClass344.cs:23`): `public const int Int_5 = 8;`
  - `Int_6` (`GClass344.cs:26`): `public const int Int_6 = 9;`
  - `Int_7` (`GClass344.cs:29`): `public const int Int_7 = 10;`
  - `Int_8` (`GClass344.cs:32`): `public const int Int_8 = 11;`
  - `Int_9` (`GClass344.cs:35`): `public const int Int_9 = 12;`
  - `Int_10` (`GClass344.cs:38`): `public const int Int_10 = 13;`
  - `Int_11` (`GClass344.cs:41`): `public const int Int_11 = 22;`
  - `Int_12` (`GClass344.cs:44`): `public const int Int_12 = 43;`
  - `Float_0` (`GClass344.cs:47`): `public float Float_0;`
  - `Gclass115_0` (`GClass344.cs:50`): `public GClass115 Gclass115_0;`
  - `Gclass113_0` (`GClass344.cs:53`): `public GClass113 Gclass113_0;`
  - `Gclass453_0` (`GClass344.cs:56`): `public GClass453<GClass441> Gclass453_0;`
- **Métodos:**
  - `GClass344` (`GClass344.cs:58`): `public GClass344(BotOwner owner)`
  - `ShortName` (`GClass344.cs:89`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass344.cs:94`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass344.cs:99`): `public void method_6(BotOwner obj)` — chamadores (il-index): `GClass344::.ctor` (ponteiro)
  - `method_7` (`GClass344.cs:108`): `public void method_7(EnemyInfo myEnemy)` — chamadores (il-index): `GClass344::method_6`
  - `SetProtect` (`GClass344.cs:117`): `public void SetProtect(bool v)` — chamadores (il-index): `GClass344::.ctor`, `GClass441::MyAssaultCheckProtect`
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass345` — Cérebro Kolontay segurança

`GClass345.cs`, 95 linhas, herda de `BaseBrain`. Declaração: `public class GClass345 : BaseBrain` (`GClass345.cs:5`), corpo até `:95`.

`GClass345`. Papéis: followerKolontaySecurity. `ShortName` `KolonSec`. 11 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), KolontayEnemyNoAtMyHouse (77). Assina `OnGoalEnemyChanged += method_6` (`GClass345.cs:46`), cancelado no `Dispose` (`:92`); `method_6` silencia as falas por 30 s (`:76`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.Memory.OnGoalEnemyChanged += method_6;` (`GClass345.cs:46`), `Owner.Memory.OnGoalEnemyChanged -= method_6;` (`GClass345.cs:92`)
- **Estado:**
  - `Int_0` (`GClass345.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass345.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass345.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass345.cs:17`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass345.cs:20`): `public const int Int_4 = 7;`
  - `Int_5` (`GClass345.cs:23`): `public const int Int_5 = 8;`
  - `Int_6` (`GClass345.cs:26`): `public const int Int_6 = 9;`
  - `Int_7` (`GClass345.cs:29`): `public const int Int_7 = 10;`
  - `Int_8` (`GClass345.cs:32`): `public const int Int_8 = 11;`
  - `Int_9` (`GClass345.cs:35`): `public const int Int_9 = 12;`
  - `Int_10` (`GClass345.cs:38`): `public const int Int_10 = 22;`
  - `Int_11` (`GClass345.cs:41`): `public const int Int_11 = 43;`
- **Métodos:**
  - `GClass345` (`GClass345.cs:43`): `public GClass345(BotOwner owner)`
  - `method_6` (`GClass345.cs:71`): `public void method_6(BotOwner obj)` — chamadores (il-index): `GClass345::.ctor` (ponteiro), `GClass345::Dispose` (ponteiro)
  - `ShortName` (`GClass345.cs:80`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass345.cs:85`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass345.cs:90`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass346` — Cérebro atirador (Marksman)

`GClass346.cs`, 46 linhas, herda de `BaseBrain`. Declaração: `public class GClass346 : BaseBrain` (`GClass346.cs:5`), corpo até `:46`.

`GClass346` (MarksmanLayersStrategy). Papéis: marksman. `ShortName` `Marksman`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MarksmanEnemyLayer (30), MarksmanTargetLayer (20). Só monta as camadas (`GClass346.cs:22`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass346.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass346.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass346.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass346.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass346.cs:20`): `public const int Int_4 = 5;`
- **Métodos:**
  - `GClass346` (`GClass346.cs:22`): `public GClass346(BotOwner owner)`
  - `EventsPriority` (`GClass346.cs:37`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass346.cs:42`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass347` — Cérebro Zryachiy em paz

`GClass347.cs`, 76 linhas, herda de `BaseBrain`. Declaração: `public class GClass347 : BaseBrain` (`GClass347.cs:7`), corpo até `:76`.

`GClass347`. Papéis: peacefullZryachiyEvent. `ShortName` `PeaceZryachiy`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), GifterLayer (70), AssaultHaveEnemyLayer (55). Assina `OnKill += method_6` (`GClass347.cs:40`); `method_6` (`:48`) só age se o morto é este bot: marca o assassino como atacante por lealdade (`SetAttackByLoyalityScav`) e o adiciona como inimigo em todos os grupos com a causa `EBotEnemyCause.gifterKill`. Cancela a inscrição no callback (`:63`) e no `Dispose` (`:74`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Singleton<BotEventHandler>.Instance.OnKill += method_6;` (`GClass347.cs:40`), `Singleton<BotEventHandler>.Instance.OnKill -= method_6;` (`GClass347.cs:63`), `Singleton<BotEventHandler>.Instance.OnKill -= method_6;` (`GClass347.cs:74`)
  - Laços: `foreach (KeyValuePair<BotZone, GClass575> item in Owner.BotsController.Groups())` (`GClass347.cs:55`), `foreach (BotsGroup group in value.GetGroups(notNull: true))` (`GClass347.cs:58`)
- **Estado:**
  - `Int_0` (`GClass347.cs:10`): `public const int Int_0 = 6;`
  - `Int_1` (`GClass347.cs:13`): `public const int Int_1 = 1;`
  - `Int_2` (`GClass347.cs:16`): `public const int Int_2 = 5;`
  - `Int_3` (`GClass347.cs:19`): `public const int Int_3 = 12;`
  - `Int_4` (`GClass347.cs:22`): `public const int Int_4 = 2;`
  - `Int_5` (`GClass347.cs:25`): `public const int Int_5 = 3;`
- **Métodos:**
  - `GClass347` (`GClass347.cs:27`): `public GClass347(BotOwner owner)`
  - `ShortName` (`GClass347.cs:43`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass347.cs:48`): `public void method_6(IPlayer killer, IPlayer target)` — chamadores (il-index): `GClass347::.ctor` (ponteiro), `GClass347::Dispose` (ponteiro), `GClass347::method_6` (ponteiro)
  - `EventsPriority` (`GClass347.cs:66`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `Dispose` (`GClass347.cs:71`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass348` — Cérebro PMC BEAR

`GClass348.cs`, 120 linhas, herda de `BaseBrain`. Declaração: `public class GClass348 : BaseBrain` (`GClass348.cs:6`), corpo até `:120`.

`GClass348`. Papéis: pmcBEAR [withPursuit: false]. `ShortName` `PmcBear`. 13 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), ExfiltrationLayer (79), MalfunctionLayer (78). **Assina `BotEventHandler.OnBeingHit += method_6` (`GClass348.cs:83`) sem nunca cancelar** (não tem `Dispose`): todo BEAR já criado, vivo ou morto, roda `method_6` a cada acerto da raid (I-03). `method_6` (`:91`) chama `Loyalty.TryAddDamagedScavToHashSet(victim)` (`:95`). Se o bot é chefe, também assina `OnKill += method_7` (`:81`), cancelado só dentro do callback (`:113`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Singleton<BotEventHandler>.Instance.OnKill += method_7;` (`GClass348.cs:81`), `Singleton<BotEventHandler>.Instance.OnBeingHit += method_6;` (`GClass348.cs:83`), `Singleton<BotEventHandler>.Instance.OnKill -= method_7;` (`GClass348.cs:113`)
  - Laços: `foreach (Player value in Singleton<GameWorld>.Instance.allAlivePlayersByID.Values)` (`GClass348.cs:105`)
- **Estado:**
  - `Int_0` (`GClass348.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass348.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass348.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass348.cs:18`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass348.cs:21`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass348.cs:24`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass348.cs:27`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass348.cs:30`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass348.cs:33`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass348.cs:36`): `public const int Int_9 = 10;`
  - `Int_10` (`GClass348.cs:39`): `public const int Int_10 = 12;`
  - `Int_11` (`GClass348.cs:42`): `public const int Int_11 = 13;`
  - `Int_12` (`GClass348.cs:45`): `public const int Int_12 = 14;`
- **Métodos:**
  - `GClass348` (`GClass348.cs:47`): `public GClass348(BotOwner owner, bool withPursuit)`
  - `EventsPriority` (`GClass348.cs:86`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass348.cs:91`): `public void method_6(DamageInfoStruct damageInfo, Player victim)` — chamadores (il-index): `GClass348::.ctor` (ponteiro)
  - `method_7` (`GClass348.cs:99`): `public void method_7(IPlayer killer, IPlayer target)` — chamadores (il-index): `GClass348::.ctor` (ponteiro), `GClass348::method_7` (ponteiro)
  - `ShortName` (`GClass348.cs:116`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla; corrigir a inscrição `OnBeingHit` (I-03) se o Cortex assumir PMC

## `GClass349` — Cérebro PMC genérico

`GClass349.cs`, 106 linhas, herda de `BaseBrain`. Declaração: `public class GClass349 : BaseBrain` (`GClass349.cs:6`), corpo até `:106`.

`GClass349`. Papéis: pmcBot [withPursuit: false], arenaFighterEvent [withPursuit: false]. `ShortName` `PMC`. 12 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), FightRequestLayer (70). Se o bot é chefe, assina `OnKill += method_6` (`GClass349.cs:76`), cancelado só dentro do callback (`:99`). Não assina `OnBeingHit`.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Singleton<BotEventHandler>.Instance.OnKill += method_6;` (`GClass349.cs:76`), `Singleton<BotEventHandler>.Instance.OnKill -= method_6;` (`GClass349.cs:99`)
  - Laços: `foreach (Player value in Singleton<GameWorld>.Instance.allAlivePlayersByID.Values)` (`GClass349.cs:91`)
- **Estado:**
  - `Int_0` (`GClass349.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass349.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass349.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass349.cs:18`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass349.cs:21`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass349.cs:24`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass349.cs:27`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass349.cs:30`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass349.cs:33`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass349.cs:36`): `public const int Int_9 = 12;`
  - `Int_10` (`GClass349.cs:39`): `public const int Int_10 = 13;`
  - `Int_11` (`GClass349.cs:42`): `public const int Int_11 = 14;`
- **Métodos:**
  - `GClass349` (`GClass349.cs:44`): `public GClass349(BotOwner owner, bool withPursuit)`
  - `EventsPriority` (`GClass349.cs:80`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass349.cs:85`): `public void method_6(IPlayer killer, IPlayer target)` — chamadores (il-index): `GClass349::.ctor` (ponteiro), `GClass349::method_6` (ponteiro)
  - `ShortName` (`GClass349.cs:102`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass350` — Cérebro PMC USEC

`GClass350.cs`, 120 linhas, herda de `BaseBrain`. Declaração: `public class GClass350 : BaseBrain` (`GClass350.cs:6`), corpo até `:120`.

`GClass350`. Papéis: pmcUSEC [withPursuit: false]. `ShortName` `PmcUsec`. 13 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), ExfiltrationLayer (79), MalfunctionLayer (78). Idêntico ao BEAR: **`OnBeingHit += method_6` sem cancelamento** (`GClass350.cs:83`, sem `Dispose`) e `OnKill += method_7` só para chefe (`:81`, cancelado no callback `:113`). `method_6` (`:91`) chama `Loyalty.TryAddDamagedScavToHashSet(victim)` (`:95`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Singleton<BotEventHandler>.Instance.OnKill += method_7;` (`GClass350.cs:81`), `Singleton<BotEventHandler>.Instance.OnBeingHit += method_6;` (`GClass350.cs:83`), `Singleton<BotEventHandler>.Instance.OnKill -= method_7;` (`GClass350.cs:113`)
  - Laços: `foreach (Player value in Singleton<GameWorld>.Instance.allAlivePlayersByID.Values)` (`GClass350.cs:105`)
- **Estado:**
  - `Int_0` (`GClass350.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass350.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass350.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass350.cs:18`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass350.cs:21`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass350.cs:24`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass350.cs:27`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass350.cs:30`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass350.cs:33`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass350.cs:36`): `public const int Int_9 = 10;`
  - `Int_10` (`GClass350.cs:39`): `public const int Int_10 = 12;`
  - `Int_11` (`GClass350.cs:42`): `public const int Int_11 = 13;`
  - `Int_12` (`GClass350.cs:45`): `public const int Int_12 = 14;`
- **Métodos:**
  - `GClass350` (`GClass350.cs:47`): `public GClass350(BotOwner owner, bool withPursuit)`
  - `EventsPriority` (`GClass350.cs:86`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass350.cs:91`): `public void method_6(DamageInfoStruct damageInfo, Player victim)` — chamadores (il-index): `GClass350::.ctor` (ponteiro)
  - `method_7` (`GClass350.cs:99`): `public void method_7(IPlayer killer, IPlayer target)` — chamadores (il-index): `GClass350::.ctor` (ponteiro), `GClass350::method_7` (ponteiro)
  - `ShortName` (`GClass350.cs:116`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla; corrigir a inscrição `OnBeingHit` (I-03) se o Cortex assumir PMC

## `GClass351` — Cérebro Zryachiy vingativo

`GClass351.cs`, 45 linhas, herda de `BaseBrain`. Declaração: `public class GClass351 : BaseBrain` (`GClass351.cs:5`), corpo até `:45`.

`GClass351` (RavangeZryachiyEventLayersStrategy). Papéis: ravangeZryachiyEvent. `ShortName` `RavangeZryachiy`. 3 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), RavangeZryachiyEnemy (15), PeaceZryachiyPatrol (1). Só monta as camadas (`GClass351.cs:25`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass351.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass351.cs:11`): `public const int Int_1 = 6;`
  - `Int_2` (`GClass351.cs:14`): `public const int Int_2 = 5;`
  - `Int_3` (`GClass351.cs:17`): `public const int Int_3 = 12;`
  - `Int_4` (`GClass351.cs:20`): `public const int Int_4 = 2;`
  - `Int_5` (`GClass351.cs:23`): `public const int Int_5 = 3;`
- **Métodos:**
  - `GClass351` (`GClass351.cs:25`): `public GClass351(BotOwner owner)`
  - `ShortName` (`GClass351.cs:36`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass351.cs:41`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass352` — Cérebro Priest (evento)

`GClass352.cs`, 71 linhas, herda de `BaseBrain`. Declaração: `public class GClass352 : BaseBrain` (`GClass352.cs:6`), corpo até `:71`.

`GClass352`. Papéis: sectactPriestEvent. `ShortName` `Prst event`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), WarnPlayerLayer (75), SectantPriestSummoning (15). Assina `BotsGroup.OnMemberRemove += method_6` (`GClass352.cs:42`), cancelado no `Dispose` (`:58`); `method_6` chama `BotHalloweenEvent.FirstContact()` (`:53`). Lê o círculo do evento (`AIPlaceInfoHalloweenCircle`, `:43`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.BotsGroup.OnMemberRemove += method_6;` (`GClass352.cs:42`), `Owner.BotsGroup.OnMemberRemove -= method_6;` (`GClass352.cs:58`)
- **Estado:**
  - `Int_0` (`GClass352.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass352.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass352.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass352.cs:18`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass352.cs:21`): `public const int Int_4 = 6;`
  - `Int_5` (`GClass352.cs:24`): `public const int Int_5 = 11;`
  - `Int_6` (`GClass352.cs:27`): `public const int Int_6 = 12;`
- **Métodos:**
  - `GClass352` (`GClass352.cs:29`): `public GClass352(BotOwner owner)`
  - `method_6` (`GClass352.cs:51`): `public void method_6(BotOwner obj)` — chamadores (il-index): `GClass352::.ctor` (ponteiro), `GClass352::Dispose` (ponteiro)
  - `Dispose` (`GClass352.cs:56`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass352.cs:62`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass352.cs:67`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass353` — Cérebro Oni

`GClass353.cs`, 49 linhas, herda de `BaseBrain`. Declaração: `public class GClass353 : BaseBrain` (`GClass353.cs:5`), corpo até `:49`.

`GClass353` (SectantOniLayersStrategy). Papéis: sectantOni. `ShortName` `Oni`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), GroupAttackLayer (60). Só monta as camadas (`GClass353.cs:25`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass353.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass353.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass353.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass353.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass353.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass353.cs:23`): `public const int Int_5 = 12;`
- **Métodos:**
  - `GClass353` (`GClass353.cs:25`): `public GClass353(BotOwner owner)`
  - `EventsPriority` (`GClass353.cs:40`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass353.cs:45`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass354` — Cérebro BTR atirador

`GClass354.cs`, 101 linhas, herda de `BaseBrain`. Declaração: `public class GClass354 : BaseBrain` (`GClass354.cs:9`), corpo até `:101`.

`GClass354` (atirador do BTR). Papéis: shooterBTR. `ShortName` `BTR`. 1 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: BaseBTRLayer (10). Chama `Loyalty.MarkAsCanBeFreeKilled()` no construtor (`GClass354.cs:32`). O `ManualUpdate` (`:59`) aponta a torre do BTR (`BTRTurret.targetPosition`) para a **cabeça do inimigo visível** e a zera sem alvo, todo frame; sem `BtrVehicle` marca `Bool_0` e para.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Laços: `foreach (Player allAlivePlayers in Singleton<GameWorld>.Instance.AllAlivePlayersList)` (`GClass354.cs:50`)
- **Estado:**
  - `Int_0` (`GClass354.cs:12`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass354.cs:15`): `public const int Int_1 = 2;`
  - `Bool_0` (`GClass354.cs:18`): `public bool Bool_0;`
  - `Bool_1` (`GClass354.cs:21`): `public bool Bool_1;`
- **Métodos:**
  - `GClass354` (`GClass354.cs:23`): `public GClass354(BotOwner owner)`
  - `method_6` (`GClass354.cs:39`): `public void method_6()` — chamadores (il-index): `GClass354::ManualUpdate`
  - `method_7` (`GClass354.cs:43`): `public void method_7(IPlayer aggressor)` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass354.cs:59`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass354.cs:92`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass354.cs:97`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass355` — Cérebro padrão (Assault)

`GClass355.cs`, 128 linhas, herda de `BaseBrain`. Declaração: `public class GClass355 : BaseBrain` (`GClass355.cs:5`), corpo até `:128`.

`GClass355` (padrão de Scav e papéis sem cérebro próprio). Papéis: (default). `ShortName` `Assault`. 15 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), ForcedForHelpAssaultLayer (70). Assina `BotsGroup.OnMemberRemove += method_6` (`GClass355.cs:101`); `method_6` se cancela (`:106`) e o `Dispose` também (`:115`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Inscrições em evento: `Owner.BotsGroup.OnMemberRemove += method_6;` (`GClass355.cs:101`), `Owner.BotsGroup.OnMemberRemove -= method_6;` (`GClass355.cs:106`), `Owner.BotsGroup.OnMemberRemove -= method_6;` (`GClass355.cs:115`)
- **Estado:**
  - `Int_0` (`GClass355.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass355.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass355.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass355.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass355.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass355.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass355.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass355.cs:29`): `public const int Int_7 = 8;`
  - `Int_8` (`GClass355.cs:32`): `public const int Int_8 = 9;`
  - `Int_9` (`GClass355.cs:35`): `public const int Int_9 = 10;`
  - `Int_10` (`GClass355.cs:38`): `public const int Int_10 = 11;`
  - `Int_11` (`GClass355.cs:41`): `public const int Int_11 = 12;`
  - `Int_12` (`GClass355.cs:44`): `public const int Int_12 = 14;`
  - `Int_13` (`GClass355.cs:47`): `public const int Int_13 = 15;`
  - `Int_14` (`GClass355.cs:50`): `public const int Int_14 = 16;`
  - `Int_15` (`GClass355.cs:53`): `public const int Int_15 = 17;`
  - `Int_16` (`GClass355.cs:56`): `public const int Int_16 = 18;`
  - `Int_17` (`GClass355.cs:59`): `public const int Int_17 = 19;`
  - `Float_0` (`GClass355.cs:62`): `public const float Float_0 = 20f;`
  - `Int_18` (`GClass355.cs:65`): `public const int Int_18 = 21;`
- **Métodos:**
  - `GClass355` (`GClass355.cs:67`): `public GClass355(BotOwner owner)`
  - `method_6` (`GClass355.cs:104`): `public void method_6(BotOwner obj)` — chamadores (il-index): `GClass355::.ctor` (ponteiro), `GClass355::Dispose` (ponteiro), `GClass355::method_6` (ponteiro)
  - `Dispose` (`GClass355.cs:113`): `public override void Dispose()` — chamadores (il-index): **nenhum**
  - `EventsPriority` (`GClass355.cs:119`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass355.cs:124`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** cérebro de Scav e padrão: candidato a ser tomado pela camada hospedeira do Cortex (decisão do desenho, ver N07/N08)

## `GClass357` — Cérebro Kojaniy chefe

`GClass357.cs`, 67 linhas, herda de `GClass356`. Declaração: `public class GClass357 : GClass356` (`GClass357.cs:6`), corpo até `:67`.

`GClass357` (BossKojaniyLayersStrategy). Papéis: bossKojaniy. `ShortName` `BossKojaniy`. 6 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), WarnPlayerLayer (75). Propaga `SetCorePosition` (`GClass357.cs:57`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass357.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass357.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass357.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass357.cs:18`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass357.cs:21`): `public const int Int_4 = 11;`
  - `Int_5` (`GClass357.cs:24`): `public const int Int_5 = 12;`
  - `Gclass104_0` (`GClass357.cs:27`): `public GClass104 Gclass104_0;`
  - `Gclass106_0` (`GClass357.cs:30`): `public GClass106 Gclass106_0;`
  - `Gclass135_0` (`GClass357.cs:33`): `public GClass135 Gclass135_0;`
- **Métodos:**
  - `GClass357` (`GClass357.cs:35`): `public GClass357(BotOwner owner)`
  - `EventsPriority` (`GClass357.cs:52`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `SetCorePosition` (`GClass357.cs:57`): `public override void SetCorePosition(Vector3 pos)` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass357.cs:63`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass360` — Cérebro cultista guerreiro

`GClass360.cs`, 354 linhas, herda de `GClass359`. Declaração: `public class GClass360 : GClass359` (`GClass360.cs:7`), corpo até `:354`.

`GClass360` (Sectant Warrior). Papéis: sectantWarrior. `ShortName` `SectantWarrior`. 11 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (200), MalfunctionLayer (198), WarnPlayerLayer (120). `Subscribe()` (`GClass360.cs:156-163`) assina seis eventos do bot (`OnGoalEnemyChanged`, `OnBulletNear`, `BeingHitAction`, `OnPeaceChange`, `OnSpottedByHit`, `ShootData.OnTriggerPressed`); `SetBoss` (`:166-170`) assina `DiedEvent` e `OnLeave` do sacerdote; o `Dispose` (`:318-341`) cancela todos. O `ManualUpdate` (`:184-202`) reativa o ataque com atraso, a cada 2 s recalcula se está em ambiente interno (`method_6`, `:225`), troca para o modo Ravange após 30 s de corre-e-ataca e chama `CultistEventsClass.ManualUpdate()` todo frame.

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Bool_0 && Float_2 < Time.time)` (`GClass360.cs:186`), `if (Float_1 < Time.time)` (`GClass360.cs:191`), `Float_1 = Time.time + 2f;` (`GClass360.cs:193`), `if (IsCurShootAndRun() && Time.time - Float_4 > 30f && TryChangeToMelee())` (`GClass360.cs:196`), `Float_2 = Time.time + secPeriod;` (`GClass360.cs:217`), `if (Float_3 < Time.time)` (`GClass360.cs:304`), `Float_3 = Time.time + 15f;` (`GClass360.cs:306`)
  - Inscrições em evento: `Owner.Memory.OnGoalEnemyChanged += method_10;` (`GClass360.cs:158`), `Owner.Memory.OnBulletNear += method_16;` (`GClass360.cs:159`), `Owner.GetPlayer.GetPlayer.BeingHitAction += method_14;` (`GClass360.cs:160`), `Owner.Memory.OnPeaceChange += method_13;` (`GClass360.cs:161`), `Owner.Memory.OnSpottedByHit += method_11;` (`GClass360.cs:162`), `Owner.ShootData.OnTriggerPressed += method_12;` (`GClass360.cs:163`), `Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent += method_7;` (`GClass360.cs:169`), `Gclass448_0.Owner.LeaveData.OnLeave += method_18;` (`GClass360.cs:170`), `Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent -= method_7;` (`GClass360.cs:324`), `Gclass448_0.Owner.LeaveData.OnLeave -= method_18;` (`GClass360.cs:327`), `Owner.Memory.OnPeaceChange -= method_13;` (`GClass360.cs:336`), `Owner.GetPlayer.GetPlayer.BeingHitAction -= method_14;` (`GClass360.cs:337`) e mais 4
- **Estado:**
  - `Int_0` (`GClass360.cs:24`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass360.cs:27`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass360.cs:30`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass360.cs:33`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass360.cs:36`): `public const int Int_4 = 6;`
  - `Int_5` (`GClass360.cs:39`): `public const int Int_5 = 7;`
  - `Int_6` (`GClass360.cs:42`): `public const int Int_6 = 8;`
  - `Int_7` (`GClass360.cs:45`): `public const int Int_7 = 9;`
  - `Int_8` (`GClass360.cs:48`): `public const int Int_8 = 10;`
  - `Int_9` (`GClass360.cs:51`): `public const int Int_9 = 11;`
  - `Int_10` (`GClass360.cs:54`): `public const int Int_10 = 12;`
  - `Float_0` (`GClass360.cs:57`): `public const float Float_0 = 30f;`
  - `Gclass138_0` (`GClass360.cs:60`): `public GClass138 Gclass138_0;`
  - `Gclass153_0` (`GClass360.cs:63`): `public GClass153 Gclass153_0;`
  - `Gclass154_0` (`GClass360.cs:66`): `public GClass154 Gclass154_0;`
  - `Gclass155_0` (`GClass360.cs:69`): `public GClass155 Gclass155_0;`
  - `Float_1` (`GClass360.cs:72`): `public float Float_1;`
  - `Float_2` (`GClass360.cs:75`): `public float Float_2;`
  - `Bool_0` (`GClass360.cs:78`): `public bool Bool_0;`
  - `Gclass448_0` (`GClass360.cs:81`): `public GClass448 Gclass448_0;`
  - `Float_3` (`GClass360.cs:84`): `public float Float_3;`
  - `Float_4` (`GClass360.cs:87`): `public float Float_4;`
  - `Class103_0` (`GClass360.cs:90`): `public Class103 Class103_0;`
  - `Bool_1` (`GClass360.cs:93`): `public bool Bool_1;`
  - `CultistEventsClass` (`GClass360.cs:96`): `public CultistEventsClass CultistEventsClass;`
  - `Bot` (`GClass360.cs:98`): `public override BotOwner Bot => Owner;`
- **Métodos:**
  - `GClass360` (`GClass360.cs:100`): `public GClass360(BotOwner owner)`
  - `EventsPriority` (`GClass360.cs:132`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `SetCorePosition` (`GClass360.cs:137`): `public override void SetCorePosition(Vector3 pos)` — chamadores (il-index): **nenhum**
  - `IsCurShootAndRun` (`GClass360.cs:144`): `public override bool IsCurShootAndRun()` — chamadores (il-index): **nenhum**
  - `ActivateMelee` (`GClass360.cs:149`): `public void ActivateMelee()` — chamadores (il-index): `GClass360::TryChangeToMelee` (ponteiro)
  - `Subscribe` (`GClass360.cs:156`): `public void Subscribe()` — chamadores (il-index): `GClass360::.ctor`
  - `SetBoss` (`GClass360.cs:166`): `public override void SetBoss(GClass448 sectantPriest)` — chamadores (il-index): **nenhum**
  - `SetAttackWithDelay` (`GClass360.cs:175`): `public override void SetAttackWithDelay(float delay)` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass360.cs:184`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `TryChangeToMelee` (`GClass360.cs:204`): `public override bool TryChangeToMelee()` — chamadores (il-index): **nenhum**
  - `CanRunToEnemyWithShortPath` (`GClass360.cs:209`): `public bool CanRunToEnemyWithShortPath()` — chamadores (il-index): `GClass155::GetDecision`
  - `ReturnToSupportShoot` (`GClass360.cs:214`): `public void ReturnToSupportShoot(float secPeriod)` — chamadores (il-index): `GClass155::GetDecision`
  - `ShortName` (`GClass360.cs:220`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass360.cs:225`): `public void method_6()` — chamadores (il-index): `GClass360::ManualUpdate`
  - `method_7` (`GClass360.cs:233`): `public void method_7(EDamageType obj)` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::SetBoss` (ponteiro)
  - `method_8` (`GClass360.cs:239`): `public void method_8()` — chamadores (il-index): `GClass360::SetAttackWithDelay` (ponteiro)
  - `method_9` (`GClass360.cs:246`): `public void method_9()` — chamadores (il-index): `GClass360::method_15` (ponteiro)
  - `method_10` (`GClass360.cs:253`): `public void method_10(BotOwner obj)` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::Subscribe` (ponteiro)
  - `method_11` (`GClass360.cs:258`): `public void method_11(Vector3? obj)` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::Subscribe` (ponteiro)
  - `method_12` (`GClass360.cs:267`): `public void method_12()` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::Subscribe` (ponteiro)
  - `method_13` (`GClass360.cs:272`): `public void method_13(bool isPeace)` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::Subscribe` (ponteiro)
  - `method_14` (`GClass360.cs:280`): `public void method_14(DamageInfoStruct arg1, EBodyPart arg2, float arg3)` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::Subscribe` (ponteiro)
  - `method_15` (`GClass360.cs:284`): `public void method_15()` — chamadores (il-index): `GClass360::method_11`, `GClass360::method_16`
  - `method_16` (`GClass360.cs:293`): `public void method_16(BotOwner bot, IPlayer source)` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::Subscribe` (ponteiro)
  - `method_17` (`GClass360.cs:302`): `public bool method_17(Action changeAction)` — chamadores (il-index): `GClass360::SetAttackWithDelay`, `GClass360::TryChangeToMelee`, `GClass360::method_15`
  - `method_18` (`GClass360.cs:313`): `public void method_18(BotOwner obj)` — chamadores (il-index): `GClass360::Dispose` (ponteiro), `GClass360::SetBoss` (ponteiro)
  - `Dispose` (`GClass360.cs:318`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

### `Class237` (aninhada em `GClass360`) — Fechamento do compilador

`GClass360.cs`, 354 linhas. Declaração: `public class Class237` (`GClass360.cs:11`), corpo até `:21`.

Classe de fechamento gerada pelo compilador: delegado estático em cache que devolve sempre `true` (`GClass360.cs:11-21`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass360/Class237::.cctor`
- **Estado:**
  - `class237_0` (`GClass360.cs:13`): `public static readonly Class237 class237_0 = new Class237();`
  - `func_0` (`GClass360.cs:15`): `public static Func<bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass360.cs:17`): `public bool method_0()` — chamadores (il-index): `GClass360::.ctor` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass361` — Cérebro cultista Predvestnik

`GClass361.cs`, 133 linhas, herda de `GClass356`. Declaração: `public class GClass361 : GClass356` (`GClass361.cs:7`), corpo até `:133`.

`GClass361`. Papéis: sectantPredvestnik. `ShortName` `SctPredvst`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (130), MalfunctionLayer (128), BossSanitarFightLayer (100). Assina `Boss.OnFollowerStatusChange += method_6` (`GClass361.cs:64`), cancelado no `Dispose` (`:130`). Quando o bot fica sem seguidores, `method_7` (`:96`) ativa a camada 1 se tem granada (`Grenades.HaveGrenade`) ou registra erro. O `ManualUpdate` (`:72`) roda `method_8` (`:108-125`): com o flag `Bool_0` ligado e sem inimigo-alvo, a cada 5 s tornaria visíveis (`SetVisible(true)`) os inimigos a menos de 30 m. **Nada neste arquivo escreve `Bool_0`** (campo público, só lido em `:110`), então a rotina parece inerte (⚠️ HIPÓTESE: pode ser ligada de fora).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (!Bool_0 || !(Float_2 < Time.time))` (`GClass361.cs:110`), `Float_2 = Time.time + 5f;` (`GClass361.cs:114`)
  - Inscrições em evento: `Owner.Boss.OnFollowerStatusChange += method_6;` (`GClass361.cs:64`), `Owner.Boss.OnFollowerStatusChange -= method_6;` (`GClass361.cs:130`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in Owner.EnemiesController.EnemyInfos)` (`GClass361.cs:119`)
- **Estado:**
  - `Float_0` (`GClass361.cs:10`): `public const float Float_0 = 30f;`
  - `Int_0` (`GClass361.cs:13`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass361.cs:16`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass361.cs:19`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass361.cs:22`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass361.cs:25`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass361.cs:28`): `public const int Int_5 = 7;`
  - `Int_6` (`GClass361.cs:31`): `public const int Int_6 = 12;`
  - `Float_1` (`GClass361.cs:34`): `public float Float_1;`
  - `Bool_0` (`GClass361.cs:37`): `public bool Bool_0;`
  - `Gclass135_0` (`GClass361.cs:40`): `public GClass135 Gclass135_0;`
  - `Gclass147_0` (`GClass361.cs:43`): `public GClass147 Gclass147_0;`
  - `Class103_0` (`GClass361.cs:46`): `public Class103 Class103_0;`
  - `Float_2` (`GClass361.cs:49`): `public float Float_2;`
- **Métodos:**
  - `GClass361` (`GClass361.cs:51`): `public GClass361(BotOwner owner)`
  - `EventsPriority` (`GClass361.cs:67`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass361.cs:72`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `SetCorePosition` (`GClass361.cs:78`): `public override void SetCorePosition(Vector3 pos)` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass361.cs:83`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass361.cs:88`): `public void method_6(BotOwner arg1, FollowerStatusChange arg2)` — chamadores (il-index): `GClass361::.ctor` (ponteiro), `GClass361::Dispose` (ponteiro)
  - `method_7` (`GClass361.cs:96`): `public void method_7()` — chamadores (il-index): `GClass361::method_6`
  - `method_8` (`GClass361.cs:108`): `public void method_8()` — chamadores (il-index): `GClass361::ManualUpdate`
  - `Dispose` (`GClass361.cs:128`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass362` — Cérebro cultista Priest

`GClass362.cs`, 172 linhas, herda de `GClass356`. Declaração: `public class GClass362 : GClass356` (`GClass362.cs:8`), corpo até `:172`.

`GClass362` (Sectant Priest). Papéis: sectantPriest. `ShortName` `SectantPriest`. 8 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: HideAndSuicideLayer (150), AvoidDangerLayer (130), MalfunctionLayer (128). Assina `Boss.OnFollowerStatusChange += method_7` (`GClass362.cs:91`), cancelado no `Dispose` (`:169`); sem seguidores, `method_8` (`:135`) ativa a camada 1 se tem granada. O `ManualUpdate` (`:99-108`) roda `method_9` (`:147`) todo frame e `method_6` a cada 2 s (`:120`: marca `Bool_0` se está em ambiente interno e avisa as camadas). `method_9`: com `Bool_0` e sem inimigo-alvo, a cada 5 s torna visíveis os inimigos a menos de 30 m (`SetVisible(true)`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Fatos copiados do código (não editar):**
  - Temporizadores: `if (Float_1 < Time.time)` (`GClass362.cs:102`), `Float_1 = Time.time + 2f;` (`GClass362.cs:104`), `if (!Bool_0 || !(Float_2 < Time.time))` (`GClass362.cs:149`), `Float_2 = Time.time + 5f;` (`GClass362.cs:153`)
  - Inscrições em evento: `Owner.Boss.OnFollowerStatusChange += method_7;` (`GClass362.cs:91`), `Owner.Boss.OnFollowerStatusChange -= method_7;` (`GClass362.cs:169`)
  - Laços: `foreach (KeyValuePair<IPlayer, EnemyInfo> enemyInfo in Owner.EnemiesController.EnemyInfos)` (`GClass362.cs:158`)
- **Estado:**
  - `Float_0` (`GClass362.cs:25`): `public const float Float_0 = 30f;`
  - `Int_0` (`GClass362.cs:28`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass362.cs:31`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass362.cs:34`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass362.cs:37`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass362.cs:40`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass362.cs:43`): `public const int Int_5 = 7;`
  - `Int_6` (`GClass362.cs:46`): `public const int Int_6 = 11;`
  - `Int_7` (`GClass362.cs:49`): `public const int Int_7 = 12;`
  - `Float_1` (`GClass362.cs:52`): `public float Float_1;`
  - `Bool_0` (`GClass362.cs:55`): `public bool Bool_0;`
  - `Gclass135_0` (`GClass362.cs:58`): `public GClass135 Gclass135_0;`
  - `Gclass151_0` (`GClass362.cs:61`): `public GClass151 Gclass151_0;`
  - `Gclass152_0` (`GClass362.cs:64`): `public GClass152 Gclass152_0;`
  - `Class103_0` (`GClass362.cs:67`): `public Class103 Class103_0;`
  - `Float_2` (`GClass362.cs:70`): `public float Float_2;`
- **Métodos:**
  - `GClass362` (`GClass362.cs:72`): `public GClass362(BotOwner owner)`
  - `EventsPriority` (`GClass362.cs:94`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ManualUpdate` (`GClass362.cs:99`): `public override void ManualUpdate()` — chamadores (il-index): **nenhum**
  - `SetCorePosition` (`GClass362.cs:110`): `public override void SetCorePosition(Vector3 pos)` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass362.cs:115`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `method_6` (`GClass362.cs:120`): `public void method_6()` — chamadores (il-index): `GClass362::ManualUpdate`
  - `method_7` (`GClass362.cs:127`): `public void method_7(BotOwner arg1, FollowerStatusChange arg2)` — chamadores (il-index): `GClass362::.ctor` (ponteiro), `GClass362::Dispose` (ponteiro)
  - `method_8` (`GClass362.cs:135`): `public void method_8()` — chamadores (il-index): `GClass362::method_7`
  - `method_9` (`GClass362.cs:147`): `public void method_9()` — chamadores (il-index): `GClass362::ManualUpdate`
  - `Dispose` (`GClass362.cs:167`): `public override void Dispose()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

### `Class236` (aninhada em `GClass362`) — Fechamento do compilador

`GClass362.cs`, 172 linhas. Declaração: `public class Class236` (`GClass362.cs:12`), corpo até `:22`.

Classe de fechamento gerada pelo compilador: delegado estático em cache que devolve sempre `true` (`GClass362.cs:12-22`). Não é lógica de decisão.

- **Criação:** construtor chamado por (il-index): `GClass362/Class236::.cctor`
- **Estado:**
  - `class236_0` (`GClass362.cs:14`): `public static readonly Class236 class236_0 = new Class236();`
  - `func_0` (`GClass362.cs:16`): `public static Func<bool> func_0;`
- **Métodos:**
  - `method_0` (`GClass362.cs:18`): `public bool method_0()` — chamadores (il-index): `GClass362::.ctor` (ponteiro)
- **Para o Cortex:** descartar (artefato de compilação; não há o que copiar)

## `GClass363` — Cérebro cultista Prizrak

`GClass363.cs`, 65 linhas, herda de `GClass356`. Declaração: `public class GClass363 : GClass356` (`GClass363.cs:6`), corpo até `:65`.

`GClass363` (SectantPrizrakLayersStrategy). Papéis: sectantPrizrak. `ShortName` `PrizrakSt`. 5 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), BirdEyeFightLayer (60). Guarda o chefe com `SetBoss` (`GClass363.cs:62`) e propaga `SetCorePosition` (`:52`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass363.cs:9`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass363.cs:12`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass363.cs:15`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass363.cs:18`): `public const int Int_3 = 5;`
  - `Int_4` (`GClass363.cs:21`): `public const int Int_4 = 8;`
  - `Int_5` (`GClass363.cs:24`): `public const int Int_5 = 12;`
  - `Gclass106_0` (`GClass363.cs:27`): `public GClass106 Gclass106_0;`
  - `Gclass135_0` (`GClass363.cs:30`): `public GClass135 Gclass135_0;`
- **Métodos:**
  - `GClass363` (`GClass363.cs:32`): `public GClass363(BotOwner owner)`
  - `EventsPriority` (`GClass363.cs:47`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `SetCorePosition` (`GClass363.cs:52`): `public override void SetCorePosition(Vector3 pos)` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass363.cs:57`): `public override string ShortName()` — chamadores (il-index): **nenhum**
  - `SetBoss` (`GClass363.cs:62`): `public void SetBoss(GClass447 bossSectantPriestCrossSanitar)` — chamadores (il-index): `GClass447::SetLogicToFollower`
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## `GClass364` — Cérebro Tagilla ajudante

`GClass364.cs`, 60 linhas, herda de `BaseBrain`. Declaração: `public class GClass364 : BaseBrain` (`GClass364.cs:5`), corpo até `:60`.

`GClass364` (ajudante agressivo, Labirinto). Papéis: tagillaHelperAgro. `ShortName` `HelperAgro`. 7 camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: AvoidDangerLayer (80), MalfunctionLayer (78), FightRequestLayer (70). Chama `BotsMinotaurLabirint.Init(owner, BotsController)` no construtor (`GClass364.cs:34`).

- **Criação:** construtor chamado por (il-index): `StandartBotBrain::Activate`
- **Estado:**
  - `Int_0` (`GClass364.cs:8`): `public const int Int_0 = 1;`
  - `Int_1` (`GClass364.cs:11`): `public const int Int_1 = 2;`
  - `Int_2` (`GClass364.cs:14`): `public const int Int_2 = 3;`
  - `Int_3` (`GClass364.cs:17`): `public const int Int_3 = 4;`
  - `Int_4` (`GClass364.cs:20`): `public const int Int_4 = 5;`
  - `Int_5` (`GClass364.cs:23`): `public const int Int_5 = 6;`
  - `Int_6` (`GClass364.cs:26`): `public const int Int_6 = 7;`
  - `Int_7` (`GClass364.cs:29`): `public const int Int_7 = 12;`
- **Métodos:**
  - `GClass364` (`GClass364.cs:31`): `public GClass364(BotOwner owner)`
  - `EventsPriority` (`GClass364.cs:51`): `public override GClass671 EventsPriority()` — chamadores (il-index): **nenhum**
  - `ShortName` (`GClass364.cs:56`): `public override string ShortName()` — chamadores (il-index): **nenhum**
- **Para o Cortex:** ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele

## 4. Respostas às perguntas do briefing

Sem briefing do Gemini. **(1) Quais cérebros têm código por frame?** Os dez do achado 1. **(2) Quais assinam eventos globais sem cancelar?** `GClass348` e `GClass350` (`OnBeingHit`) e o Rogue (`+=` no `Dispose`). **(3) Há cérebro com `ShortName` calculado?** `GClass324` e `GClass331`.

## 5. Divergências com os docs do repositório

nenhuma

## 6. Achados candidatos e hipóteses

1. ✅ Reescrita: o texto anterior do N09 afirmava que `GClass361`/`GClass362` chamam `CacheAllInRadius` e `CalcActionNextFrame`, que `Class236` devolve `info.HaveSeenPersonal`, que `GClass311`/`347`/`348`/`349`/`350` chamam `Loyalty.MarkAsCanBeFreeKilled()` e que a camada de ataque dos infectados tem prioridade 80: nada disso está no código. 2. ⚠️ HIPÓTESE: as camadas e os subsistemas chamados pelos cérebros estão nos outros blocos; aqui só se descreve o cérebro. 3. ❓ Efeito em jogo de `SetVisible(true)` nos cultistas não testado.
