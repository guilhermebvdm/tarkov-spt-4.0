---
title: EFT núcleo — N08 — Camadas de paz, patrulha, loot e extração
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-29
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N08 — Camadas de paz, patrulha, loot e extração

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas confirmadas com `scripts/il-index`. Valores de `references/spt-source/.../database/bots/types/*.json` (PMC `usec`, Scav `assault`, dificuldade normal) e padrões das classes `BotGlobals*Settings`. Inventário: [`N08-inventario-membros.md`](N08-inventario-membros.md) (13 arquivos, lista em [`N08-lista-arquivos.txt`](N08-lista-arquivos.txt)).
> Último bloco profundo do EFT núcleo, depois do [N07a](N07a-camadas-de-combate.md) e do [N07b](N07b-reacoes-e-grupo.md). Lembrete do N01: a estratégia chama o `ShallUseNow` de cada camada **a cada frame**, de cima para baixo, até a primeira que aceita; no `End*`, `AICoreActionEndStruct` termina a decisão e `AICoreActionEndStruct_1` continua.

## Resumo em linguagem simples

**O que o bot faz quando não está lutando**, por prioridade (PMC USEC/BEAR como exemplo, ver 00a):

| Camada | Prioridade | O que faz |
|---|---|---|
| `Exfiltration` | 79 (PMC) | quer sair, sem inimigo: vai até a extração |
| `PeacefulRequest` | 30 | executa pedidos de colegas (ir até ponto, abrir porta, cobertura, esperar, segue-me) |
| `Pursuit` | 25 | perseguição (N07b) |
| `AdvAssaultTarget` / `Simple Target` | 9 / 20 | há um lugar a checar (som, perigo): PMC **se esconde**, Scav **vai procurar** |
| `Warn` | 15–75 | avisa um jogador (Rogue, raiders) |
| `Utility peace` | 2–6 | olhar corpo, largar item, pegar item do chão |
| `LootPatrol` | 3–4 | escolhe um "cluster" de loot do mapa e vai saquear |
| `PatrolFollower` | 2 | seguidor anda atrás do chefe |
| `PatrolAssault` | 0–2 | patrulha (rota do mapa), ações de paz (comer, inclinar, gesto, olhar a segunda arma), recarrega |
| `Leave Map` / `StandBy` | 3–10 | Scav: sair do mapa quando ninguém está a 50 m; dormir (N05b) |
| `MarksmanTarget` | 20 | atirador de elite: deita na cobertura |

**Achados principais:**
- ⚠️ **PMC não investiga som.** Nos 5 cérebros de PMC (`GClass348`, `GClass350`, `GClass349`, `GClass311`, `ExUsecBrainClass`) a camada de "lugar a checar" é criada com `withSearch: false`. Com um som ou um perigo marcado e sem inimigo visto, o PMC **fica na cobertura ou corre para uma**; nunca vai checar. O Scav (camada `Simple Target`) vai procurar. A procura do PMC só existe com inimigo, na camada de assalto (N07a, `AssaultHaveEnemy`); e o PMC em grupo, com inimigo, usa a camada de guarda-costas, que também não procura.
- ⚠️ **Loot em grupo descoordenado.** `GetLeader` devolve o próprio bot sempre que o grupo não tem "grupo de chefe" (`BossGroup`); o laço que escolheria um líder a cada 5 membros é **inalcançável**. Resultado: cada membro escolhe o próprio cluster de loot; a sincronização do grupo (`method_14`) vira um "copia o próprio alvo para si mesmo".
- **Extração com anti-travamento:** se o bot fica parado de 25 s a 60 s fora da área de extração, a camada desiste temporariamente e zera o tempo de saída.
- **Scav só sai do mapa sem testemunha:** espera ninguém (inimigo ou neutro) a menos de 50 m.
- **Custo em paz é baixo:** as buscas chamadas a cada frame pelo `ShallUseNow` (`PriorityAxeTarget.FindTarget`, `ItemTaker.RefreshClosestItems`) têm limite interno de 2 s.
- **Defeitos:** a patrulha **altera a configuração** do bot (`CAN_CHOOSE_RESERV = true`) ao encontrar uma rota reservada; `FindPointFromFullMapPatrolLayer` sem chamador; nomes de pedido concatenados a cada chamada.

---

## 1. `GClass133` — PatrolAssault (patrulha)
- `Float_3` (próxima checagem de recarga; começa em 5 s). Construtor `GClass133`. `Name`: `"PatrolAssault"`. `ShallUseNow`: sempre verdadeiro (é a camada de fundo), mas chama `PriorityAxeTarget.FindTarget` (limitado a 2 s internamente).
- `GetDecision` (`:19-50`): ações de paz (`method_13`); velocidade de patrulha e troca de rota; rota do chefe se é seguidor (→ `followerPatrol`); rota reservada e `CAN_CHOOSE_RESERV` (PMC e Scav sim) → `alternativePatrol`; senão `simplePatrol`.
- `method_13` (`:52-124`): sem cura pendente: em fumaça → cobertura; mirar firme em paz (`PeaceHardAim`); olhar em paz (`PeaceLook`); olhar a segunda arma; se não está em grupo com chefe (`method_15`): inclinar amigável, comer/beber, loot no caminho, gesto, ações pacíficas. Com cura pendente: cura (na cobertura; corre para uma se levou tiro em 20 s).
- `ManualUpdate` (`:126-152`, só com a camada ativa): a cada 4–6 s recarrega o lança-granadas sob o cano se precisa e, por `method_14`, recarrega a arma se o pente está abaixo de 60%. `method_17` é a lambda do callback da recarga.
- **Fins:** `EndSimplePatrol` e `EndAlternativePatrol` terminam por ações de paz ou cura (`method_16`), troca de rota ou chefe novo; ⚠️ `EndSimplePatrol` (`:212-218`) **escreve `CAN_CHOOSE_RESERV = true`** na configuração do bot quando a rota é reservada. `EndWatchSecondWeapon`, `EndPeaceful`, `EndGoToLootPointNode`: continuam enquanto há ação. `EndHeal`: até não precisar. `EndFollowerPatrolItem`: termina se virou chefe ou ficou sem chefe. `EndLayNode` e `EndSearch`: terminam sempre.

## 2. `GClass117` — LootPatrol (loot por cluster)
- **Estado:** `AILootPointsCluster_0` (cluster alvo, do `LootData`), `Int_1` (5, constante sem uso), `Float_3` (120 s, constante: limite de tempo saqueando), `Bool_4`/`Float_4` (cache de 10 s de "há cluster disponível"), `Bool_5` (chegou ao cluster), `Bool_6` (esperando o grupo), `Bool_7` (sem loot no cluster), `Bool_8` (já tentou cobertura tática), `Bool_9` (travou indo ao cluster), `Float_5`/`Float_6` (menor distância e hora, para detectar travamento), `CustomNavigationPoint_0` (cobertura perto do cluster), `CustomNavigationPoint_1`, `AicorePoint_0` e `Float_7` (só usados pela função sem chamador). Construtor `GClass117`. `Name`: `"LootPatrol"`.
- `ShallUseNow`: não age nos primeiros `KEEP_ZONE_ON_SPAWN_TIME_SEC` (600 s) se o bot deve manter a zona de spawn (`method_19`); senão `method_20` (a cada 10 s, há algum cluster não saqueado, livre ou do grupo, com valor ≥ 0,1 e permitido em zona de boss).
- `GetDecision` (`:153-257`): travado → ir ao centro; inimigo → segurar 5–10 s; grupo não quer o cluster → esperar 5–10 s; cluster nulo ou esgotado (`method_13`: mais de 120 s saqueando ou marcado como saqueado) → marca saqueado e, se líder (`IAmLeader`), escolhe entre os melhores (`method_17`, `LOOT_PATROL_POTENTIAL_CLUSTERS_AMOUNT`: Scav 10, padrão 1) e reserva para o grupo; não líder copia o do líder ou espera. Longe do cluster: vai à cobertura tática perto dele, depois ao centro; no cluster: se há pontos de loot, `goToLootPointNode`; senão segura.
- ⚠️ `GetLeader` (`:106-137`): `BossGroup` existe → chefe; `BossGroup` nulo → **o próprio bot**. O laço seguinte (um líder a cada 5 membros) nunca roda. `IAmLeader`: chefe, ou "líder de si mesmo". `method_14` (`:259-286`): define o alvo do líder e copia para cada membro o alvo do "líder dele", que é ele mesmo.
- `method_16` (melhor cluster), `method_17` (lista dos N melhores: **aloca** um `Dictionary` por valor, onde valores iguais se perdem, e uma lista com LINQ), `method_18` (cluster fora da ilha de navegação, saqueado ou reservado por outro grupo), `method_15` (cluster em zona de boss, `CAN_LOOT_BOSS_CLUSTER`: PMC não), `method_21` (dentro do raio do cluster × fator).
- `FindPoint`: centra a busca de cobertura no cluster (ou no bot, esperando). `FindPointFromFullMapPatrolLayer` (com as lambdas da `Class221`: `class221_0`, `func_0`, `func_1`, `method_0`, `method_1`, "ponto de parede não queimado"): **sem chamador**.
- **Fins:** `EndGoToPoint` (travado há 120 s → tenta tática; chegou; em cobertura), `EndGoToLootPointNode` (sem pontos, grupo quer loot), `EndGoToCoverPointTactical` (chegou perto; travado 40 s, exceto perto de porta; dentro do cluster), `EndHoldPosition` (tempo esgotado, grupo quer, saqueado, há loot, fora da cobertura).

## 3. `Class99` — AdvAssaultTarget (lugar a checar, PMC)
- `Bool_4` (`withSearch`). Construtor `Class99`. `Name`: `"AdvAssaultTarget"`. `ShallUseNow`: há alvo de lugar (`GoalTarget.HaveMainTarget`).
- `method_13`: procura se `withSearch` e (atacar já, ou o último inimigo sumiu há mais de `TIME_TO_MOVE_TO_COVER` (PMC 12 s) e a última posição do grupo não está velha). ⚠️ Os cinco cérebros de PMC criam a camada com `withSearch: false` (`GClass348.cs:69`, `GClass350.cs:69`, `GClass349.cs:66`, `GClass311.cs:75`, `ExUsecBrainClass.cs:174`): **nunca procura**.
- `GetDecision`: cura (na cobertura ou correndo para uma) ou segurar/correr para cobertura. `FindPoint`: padrão.
- **Fins:** `EndHeal`, `EndSearch`, `EndShootToSmoke`, `EndRunToCover` (até entrar), `EndHoldPosition` (procura, fora da cobertura, cura), `EndAxeTarget` (termina).

## 4. `GClass46` — Simple Target (lugar a checar, Scav)
- `Float_3` (3, constante). Construtor `GClass46`: assina `GoalTarget.OnGoalTargetChange` (`method_14`) e `OnZeroGoalSetted` (`method_13`): ao ganhar um alvo de lugar sem inimigo, larga a cobertura (`Spotted`). `Dispose` cancela as duas.
- `ShallUseNow`: há alvo de lugar, ou perseguível por perto. `Name`: `"Simple Target"`.
- `GetDecision`: levou tiro em 20 s, alvo "zero" ou perigo criado há menos de 15 s (`method_15`) → segurar/correr para cobertura; fumaça → atirar nela; pode procurar (`method_16`: `SEARCH_TARGET` verdadeiro, último inimigo sumido há mais de 15 s, sem tiro em 25 s) → **procurar** (N06d); senão segurar/correr. Cura igual às outras.
- **Fins:** `EndHeal` (cancela a cura com inimigo perto), `EndSearch` (tiro em 2 s), `EndShootToSmoke`, `EndGoToCoverPoint` (termina), `EndHoldPosition`. `FindPoint`: padrão.

## 5. `GClass139` — PeacefulRequest e `GClass83` — ExUsecPeacefulRequest
- **`GClass139`:** construtor `GClass139`. `ShallUseNow` → `method_13` (há pedido e pode prosseguir; senão descarta se o pedido manda). Não exclui pedidos de combate (a `FightRequest`, acima, exclui os de paz). `Name`: `"PcReq:" + tipo` (concatena a cada chamada). `GetDecision`: ir até ponto, abrir porta, ir à cobertura, esperar, segue-me; outro → segurar/cobertura. Fins por tipo de pedido: `EndSuppressFire`, `EndSuppressGrenade`, `EndRunAndThrowGrenadeFromPlace`, `EndHoldPosition`, `EndGoToPoint`, `EndRunToCover`, `EndGoToEnemy`, `EndDoorOpenRequest`, `EndWarnPlayer`, `EndFollowMeRequest`, `EndGoToCoverPoint`, `EndRunToStationary`, `EndRunToEnemy`, `EndSimplePatrol`, `EndAlternativePatrol`, `EndAttackMoving` (estes terminam com pedido "esperar"), `EndLayNode` (termina).
- **`GClass83`** (Rogue, 80): construtor `GClass83`. `ShallUseNow`: pedido que pode prosseguir (`method_13`) e sem inimigo. `GetDecision`: há aviso ao jogador → `warnPlayer`; senão segurar/cobertura. `EndWarnPlayer` continua enquanto há aviso; `EndSuppressFire`, `EndSuppressGrenade`, `EndRunAndThrowGrenadeFromPlace`, `EndHoldPosition`, `EndGoToPoint`, `EndGoToEnemy`, `EndDoorOpenRequest`, `EndFollowMeRequest` terminam sempre. `Name`: `"ExURequest"`.

## 6. `GClass166` — Warn e `GClass75` — Exfiltration
- **`GClass166`:** construtor `GClass166`. `ShallUseNow`: há pedido de aviso ao jogador. `GetDecision`: `warnPlayer`. `EndWarnPlayer`: para o aviso quando não pode prosseguir. `Name`: `"Warn"`.
- **`GClass75`** (PMC BEAR/USEC, 79): `Float_3` (1, constante), `Vector3_0` e `Float_4` (última posição e hora em que se moveu mais de 1 m). Construtor primário. `Name`: `"Exfiltration"`.
  - `ShallUseNow` (`:44-75`): quer sair (`method_13`: o próprio bot, ou o chefe se é seguidor), sem inimigo (`method_14`) e com ação de extração. **Anti-travamento:** parado entre 25 s e 60 s → só continua se já está na área de extração; senão desliga e chama `Exfiltration.ResetLeaveTime()`.
  - `GetDecision`: `goToExfiltrationPointNode` ou segurar. `EndGoToExfiltrationPointNode`: continua. `EndHoldPosition`: termina.

## 7. `GClass132` — Utility peace e `GClass86` — PatrolFollower
- **`GClass132`:** construtor `GClass132`. `ShallUseNow`: atualiza a checagem de corpos (`DeadBodyWork.UpdateCheck`) e os itens próximos (`ItemTaker.RefreshClosestItems`, limitado a 2 s) a cada avaliação; age se há corpo para olhar, item para pegar ou vontade de largar item. `GetDecision`: `deadBody`, `botDropItem`, `botTakeItem` ou segurar. `EndDeadBody`, `EndTakeItem`, `EndDropItem`: continuam enquanto há ação; `EndSearch`: termina. `Name`: `"Utility peace"`.
- **`GClass86`:** `Float_3` (próxima recarga, 30 s). Construtor `GClass86`. `ShallUseNow`: tem chefe. `GetDecision`: corpo, mirar/olhar em paz, segunda arma, item do chão, recarga abaixo de 60% e `followerPatrol`. `method_13`: comer, inclinar, gesto. `EndSimplePatrol`, `EndAlternativePatrol`, `EndFollowerPatrolItem`, `EndWatchSecondWeapon`, `EndSearch` (como na `GClass133`). `Name`: `"PatrolFollower"`.

## 8. `Class103` — LeaveMap, `GClass174` — StandBy e `GClass119` — MarksmanTarget
- **`Class103`** (Scav, CursAssault): `Float_3` (50 m), `Float_4` (próxima medição, 3 s), `Single_0`/`Float_5` (distância ao inimigo ou neutro mais próximo). Construtor `Class103`. `ShallUseNow`: `LeaveData.UpdateFromLayer` e quer sair. `ManualUpdate` (`:56-80`): a cada 3 s percorre **neutros e inimigos** e mede o mais perto. `GetDecision`: alguém a menos de 50 m → segurar; senão `leaveMap`. `EndLeaveMap` (alguém chegou perto) e `EndHoldPosition` (todos longe). `Name`: `"Leave Map"`.
- **`GClass174`** (herda `BaseLogicLayerAbstractClass`): construtor `GClass174`. `ShallUseNow`: sono não nulo e não "ativo" (N05b). `GetDecision`: `standBy`. `EndStandBy`: continua. `Name`: `"StandBy"`.
- **`GClass119`** (atirador de elite): construtor `GClass119`. `ShallUseNow`: tem alvo de lugar (`HaveGoal`). `GetDecision`: na cobertura deita (se pode) ou segura; senão corre para cobertura. `EndLayNode`: termina com tiro em 5 s. `EndRunToCover`: padrão. `Name`: `"MarksmanTarget"`.

---

## 9. Patches de mods nesta área

Nenhum patch nestas camadas. Os mods de comportamento (LootingBots, QuestingBots, SAIN) substituem a paz por camadas próprias via BigBrain (blocos deles).

---

## 10. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | **PMC não investiga som nem perigo sem inimigo** (`withSearch: false` nos 5 cérebros de PMC): só se esconde. Scav investiga. | O Cortex precisa de investigação tática para PMC (aproximar coberto, checar pelo grafo de cobertura, N06b; procura coordenada, N06d C1). |
| C2 | Loot em grupo: líder só existe com `BossGroup`; sem ele cada bot escolhe o próprio cluster. | Coordenação de loot fica com o coordenador do Cortex (ou com o LootingBots, a analisar). |
| C3 | Patrulha por rotas fixas do mapa (`PatrolWay`), rota reservada, seguidor atrás do chefe; ações de "vida" (comer, inclinar, gesto, olhar a arma) entre pontos. | Base de "presença" aceitável; o Cortex pode reaproveitar as ações de paz e trocar a escolha de rota (QuestingBots e objetivos). |
| C4 | Extração com anti-travamento (25–60 s parado fora da área → desiste e zera o tempo). | Reaproveitar a ideia no objetivo de extração do Cortex. |
| C5 | Scav sai do mapa só sem testemunha a 50 m. | Bom para não "sumir" na frente do jogador; manter. |
| C6 | `ShallUseNow` de paz por frame é barato (buscas limitadas a 2 s). | Sem prioridade de otimização aqui; o custo está no combate e na percepção. |
| C7 | Defeitos: patrulha escreve na configuração do bot (`CAN_CHOOSE_RESERV`); `GetLeader` com laço inalcançável; `FindPointFromFullMapPatrolLayer` sem chamador; `method_17` perde clusters de valor igual e aloca; nomes de pedido concatenados (`GClass139`); `Int_1` e `Float_3` da `GClass117` sem uso. | Lista de correção e corte. |

## 11. Pendências para o fechamento do EFT núcleo
1. **Fechamento:** `90-conclusao.md`, `91-indice-achados.md` (pedido do usuário), `99-divergencias-gemini-v1.md` (inclui o "grupo passivo": este bloco mostra a causa, C1 e C2).
2. **Catálogo:** `PatrollingData` (`PointChooser`, `LootData`, `ExfiltrationData`), `AILootPointsCluster`, `BotLeaveData`, `BotExfiltrationData`, `BotDeadBodyWork`, `BotItemTaker`, `PlanDropItem`, `PeaceHardAim`, `PeaceLook`, `EatDrinkData`, `FriendlyTilt`, `SecondWeaponData`, `GoalTargetClass`.
3. **LootingBots / QuestingBots:** quais destas camadas eles substituem.

## Checklist de cobertura (N08)
Conferida com `checar_cobertura.py` contra [`N08-inventario-membros.md`](N08-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
