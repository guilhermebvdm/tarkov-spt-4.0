---
title: EFT núcleo — N02 — Classes-mãe de uso geral (camadas e executores)
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N02 — Classes-mãe de uso geral

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas e herança confirmadas com `scripts/il-index`. Inventário: [`N02-inventario-membros.md`](N02-inventario-membros.md) (6 arquivos, 129 itens).
>
> **Ajuste de escopo (2026-10-28):** o grupo C0 tinha 22 classes. 16 delas são bases de camadas de **bosses** (`GClass50/51/55` Boar, `GClass65` Gluhar, `GClass76` BirdEye, `GClass95/150` Sectant, `GClass102/103` Kojaniy, `GClass108/109` Kolontay, `GClass125` Partisan, `GClass146` Sanitar, `GClass157` Tagilla, `GClass167/168` Zryachiy) e foram movidas para os blocos de catálogo de bosses (N13–N16), junto das camadas que herdam delas. Ficaram aqui as **6 de uso geral**.

## Resumo em linguagem simples

São as "moldes" que várias camadas e executores reaproveitam:
- uma camada-base de assalto, que decide se o bot deve se esconder;
- a base de **mirar e atirar**, mãe de 11 executores;
- as bases de **flanquear**, **ir até o inimigo** (normal e em zigue-zague) e **movimento tático** de cobertura em cobertura.

**Achado principal:** o executor de movimento tático se inscreve num evento do sistema de movimento **no momento em que o bot nasce**, e cada bot nasce com dois deles. Com isso, **toda vez que o bot recebe um caminho novo, venha de onde vier, esses executores sorteiam se ele corre ou não**, mesmo quando não estão ativos. Para o Cortex, isso significa que o jogo pode desfazer a decisão de correr ou andar.

Os executores de flanco e de movimento tático também fazem **várias buscas de caminho síncronas** de uma vez (até dezenas, no tático) e alocam memória nesse processo, a cada 2 ou 3 segundos enquanto estão ativos.

---

## 1. `GClass38` — camada-base "WithCutDist" (assalto que decide se esconder)
- Herda `BaseLogicLayerSimpleAbstractClass`. Mãe de `GClass40` e de **`GClass41`, camada usada por PMC/Scav** (il-index; `00a-tabela-cerebros-camadas.md`). — `GClass38.cs:6`
- `Gclass25_0 = new GClass25(3f, method_13)`: **temporizador** (rótulo `AIPeriodAction`) que chama `method_13` no máximo a cada 3 s, quando alguém chama `Update()` (`GClass25.cs`). — `GClass38.cs:19-23`
- `method_13`: se o bot **não** está sob fogo nem foi atingido há `Float_3` = 120 s **e** o inimigo-alvo está a até `Single_0` (= `Mind.DIST_TO_HIDE_ASSAULT`), então `Bool_4 = false`; senão `Bool_4 = true`. Sob fogo ou atingido recentemente → `false`. — `:25-43`, `:13-17`
- **Quem usa:** `Gclass25_0` e `Bool_4` são lidos em `GetDecision` e `EndHoldPosition` de `GClass39` e `GClass40` (il-index `field`). O significado exato de `Bool_4` dentro dessas decisões fica para o N07.
- **Custo:** desprezível (temporizador de 3 s).

## 2. `GClass178` — base de mirar e atirar ("Aiming")
- Nó genérico `GClass177<GClass27>`: recebe `GClass27` (ponto para atirar). Mãe de 11 executores (`GClass179`…`GClass189`, entre eles o de flashbang `GClass188` e o de atirar na fumaça `GClass185`). — `GClass178.cs:5`
- Construtor cria `Gclass275_0 = new GClass275(bot)` (executor de disparo; detalhar no N04). — `:28-32`
- `UpdateNodeByBrain(data)` — **todo frame enquanto ativo** (`:34-60`):
  1. alvo = `data.PointToShoot` se houver dado; senão `GetTarget()`;
  2. `method_0(alvo)`: grava `Vector3_0`, a cada 5–8 s (`Float_0`) fala `OnFight` com atraso de grupo, recua o ponto 1 m se o lança-granadas estiver ativo, e chama `AimingManager.CurrentAiming.SetTarget` + `AimingManager.NodeUpdate()` (`:84-104`);
  3. `BotLight.TurnOn(AlwaysTurnOnLight)` **todo frame**;
  4. se a mira estiver pronta (`_checkIsReady` → `CurrentAiming.IsReady`; `IsReady` em `:17-27`), chama `ReadyToShoot()` (gancho vazio, `:62-64`) e `Gclass275_0.UpdateNodeByBrain(data)` (dispara).
- `GetTarget()` (`:66-82`): se o inimigo-alvo está visível e atirável (ou com o lança-granadas ativo), mira no **centro** (`GetBodyPartPosition`) quando está mais perto que `Aiming.DIST_TO_SHOOT_TO_CENTER`, senão numa **parte do corpo** (`GetPartToShoot`). Sem alvo visível, mira na última posição do último inimigo + `DANGER_UP_POINT`.
- `method_1(part, player)` devolve a própria parte (gancho sem efeito). — `:106-109`
- **Para o Cortex:** esta é a sequência vanilla de **mirar → esperar mira pronta → atirar**, que o SAIN também intercepta. A seleção de ponto do corpo e o tempo de mira pronta estão no `AimingManager` e no `EnemyInfo` (N04/N06).

## 3. `GClass208` — base de flanco ("FlankMove")
- Nó `GClass200<GClass29>` (recebe `GClass29`, com `FlankPoint`). Mãe de `GClass209` (`attackMovingFlank`) e `GClass210` (`moveStealthy`). — `GClass208.cs:8`
- Estado: `CustomNavigationPoint_0` (ponto lateral escolhido para o flanco), `Float_0` (próxima busca de flanco, 3 s / 13 s após aceitar), `Float_1` (próximo "ir à cobertura", 4 s), `EstealthMove_0` (modo atual). — `:30-40`
- Construtor: `Gclass25_0 = new GClass25(5f, method_6)` (pede ponto de ataque a cada 5 s); `Float_2 = enemyMinDist²`; `NavMeshPath_0` pré-alocado (**não é usado** pelos métodos desta classe). — `:48-53`, `:27-28`
- `UpdateNodeByBrain` (todo frame ativo): `method_0()` (minas, perigo, porta — N01 §6), velocidade 1, de pé, `method_5(data)`. — `:55-61`
- `method_5`: máquina `EstealthMove_0` — `toSide` (vai ao ponto lateral, volta a `normal` a 1 m) ou `normal` (sem cobertura atual → `Gclass25_0.Update()`; com cobertura → tenta flanco por `method_9`, senão vai à cobertura a cada 4 s e para ao chegar). Chama `GClass369.DebugDrawArc` todo frame (desenho de depuração). — `:63-98`
- `method_6`: apaga a lanterna e pede `BotAttackManager.PointToGo()` → define a cobertura e vai até ela. — `:100-109`
- `method_7`/`method_8`: trocam o modo e voltam à cobertura própria (`Owner == Id`), ou pedem `BotAttackManager.UpdateNextTick()` ao chegar. — `:111-143`
- `method_9(data)` — **a cada 3 s** (`Float_0`, `:148-150`): calcula um ponto lateral (de `data.FlankPoint` ou por projeção geométrica) e procura a cobertura mais próxima dele, longe o bastante do inimigo (`Covers.GetClosestPoint` com **lambda que captura `this` e `enemy`**: classe de closure `Class117` com `enemy`, `gclass208_0` e `method_0`, **alocada a cada chamada**). Valida com **`new NavMeshPath()` + 2 × `NavMesh.CalculatePath` síncronos** e comprimentos máximos de 2×. Ao aceitar, desenha raios de depuração (`Debug.DrawRay`, 10 s) e entra em `toSide` por 13 s. — `:145-215`, closure `:10-25`
- **Custo:** a cada 3 s enquanto ativo: 1 closure + 1 `NavMeshPath` + até 2 pathfindings síncronos + `GetClosestPoint` (N06).

## 4. `GClass222` / `GClass224` — ir até o inimigo (normal e zigue-zague)
- `GClass222` ("MoveToEnemy"): nó `GClass200<GClass26>`; mãe de `GClass223` (`goToEnemy`), `GClass227` (`runToEnemy`) e de `GClass224`. — `GClass222.cs:5`
  - Estado: `Float_0` (próximo `NotMovingCheck`, 3 s) e `Float_1` (próxima checagem de troca de arma, 2 s). — `:7-12`
  - `method_5(out ponto)`: se há caminho em andamento, pega a esquina atual e pergunta `GClass369.CanShoot(esquina, inimigo)`. — `:17-26`
  - `method_6`: a cada 2 s, se estiver com faca, troca para a arma principal. — `:28-38`
  - `NotMovingCheck()` (virtual): a cada 3 s, `MoveToEnemyData.TryMoveToEnemy(posição atual do inimigo)` (N06). — `:40-48`
- `GClass224` ("MoveToEnemyZigZag"): mãe de `GClass225` (`goToEnemyZigZag`) e `GClass226` (`runToEnemyZigZag`). — `GClass224.cs:5`
  - `NotMovingCheck()` sobrescrito: a cada 1 s (`Float_2`); se é o mesmo inimigo (`Int_0`), não precisa recalcular, tem caminho e (caminho recente **ou** inimigo moveu < 2 m), não faz nada; senão `BotRun.CalcPathToMoveZigZagAndGo(posição, bot, allSteps)`, com fallback no `NotMovingCheck` da base. — `:20-39`
  - ⚠️ **Peculiaridade (conforme o descompilado):** `Vector3 vector = (Vector3_0 = posição)` grava a posição nova **antes** de comparar; `(Vector3_0 - vector).sqrMagnitude` é sempre 0, então o teste "inimigo moveu < 2 m" é **sempre verdadeiro**. Na prática, a decisão depende só de "mesmo inimigo + não precisa recalcular + tem caminho". — `:28-30`
  - `method_7` → `StopMove()`. — `:41-44`

## 5. `GClass236` — movimento tático de cobertura em cobertura
- Nó `GClass200<GClass26>` ("TaclicalMoveNode"); mãe de `GClass237`, `GClass238` (`goToCoverPointTactical`), `GClass239` (`goToPointTactical`) e `GClass241` (`debugtacticalMove`). — `GClass236.cs:9`
- **Parâmetros virtuais** (sobrescrevíveis pelas filhas; valores da base): `SDIST_TOO_CLOSE_TO_FINAL` 64, `NEXT_COVER_LONG` 10, `NEXT_COVER_SHORT` 4, `STAY_AT_COVER_WITH_ENEMY` 4, `ENEMY_VISIBLE_RECENTLY` 6, `STAY_AT_COVER` 9, `CHANCE_TO_SPRINT` 50, `DIST_TO_SPRINT` 3, `DIST_TO_COVER_SPRINT_MIN` 3, `DIST_TO_COVER_SPRINT_MAX_OR_HIGHER` 7, `CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER` 0, `CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER` 60, `DIST_TO_SPRINT_SQR_MIN` 9, `DIST_TO_SPRINT_SQR_MAX_OR_HIGHER` 100, `CHANCE_TO_SPRINT_SQR_ON_MIN_DIST_OR_LOWER` 0, `CHANCE_TO_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER` 100, `CHANCE_TO_STOP_SPRINT_SQR_ON_MIN_DIST_OR_LOWER` 20, `CHANCE_TO_STOP_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER` 0; `MainTargetPosition` = cobertura atual da memória. — `:108-144`
- Constantes e estado: `Float_0` 100, `Float_10` 0.1, `Float_11` ≈0.01; `Float_12`/`Float_13` (chances de parada curta e de próxima parada curta, vindas do construtor); temporizadores `Float_1` (redefinir alvo, 2 s), `Float_2` (chegada à parada), `Float_3` (saída da ida à parada), `Float_4` (saída da parada), `Float_5` (busca de parada, 2 s), `Float_6` (reposicionar na parada, 5 s), `Float_7` (tempo de parada sorteado), `Float_8` (início da parada), `Float_9` (intervalo até a próxima parada); `Ushort_0` (último voxel); `HashSet_0` (pontos já usados, limpo ao passar de 15); `GroupPoint_0`/`CustomNavigationPoint_0` (ponto intermediário); `Bool_0` (ponto com posição de tiro lateral), `Bool_1`/`Bool_2` (controle de parada); `BifacialTransform_0`; `Vector3_0` (caminho emendado); **4 `NavMeshPath` pré-alocados** (`NavMeshPath_0` bot → ponto, `NavMeshPath_1` ponto → destino, `NavMeshPath_2` emenda de caminho em `method_6`, `NavMeshPath_3` comprimento em `method_13`). Classe gerada `Class118` (`class118_0`, `action_0`, `method_0`) = **delegate vazio** passado como callback em `method_17`. — `:11-106`

### 5.1 ⚠️ Achado: sorteio de corrida em todo caminho novo, mesmo com o executor inativo
- No **construtor**, cada `GClass236` faz `bot.Mover.onPathCornerChanged += method_5` (`Delegate.Combine`). — `:146-154`
- il-index: **o único que escreve nesse delegate é o construtor de `GClass236`** (`callers BotMover::set_onPathCornerChanged` → `GClass236::.ctor`). O `BotMover` repassa o delegate para o `PathControllerClass`. — `BotMover.cs:165-174`; `PathControllerClass.cs:52`
- Cada bot nasce com **dois** desses executores (`goToPointTactical` e `goToCoverPointTactical` estão na lista dos 67 criados no spawn, `BotActionNodesClass.cs:247`, `:281`; N01 §3). Os **dois** ficam inscritos pelo resto da vida do bot.
- **Quando dispara:** `PathControllerClass.CurPath` (setter) copia o delegate para o caminho novo e chama `CurPathChanged()`, que **invoca o delegate** (`PathControllerClass.cs:192-223`; `BotCurrentPathAbstractClass.cs:107-110`). Ou seja, **a cada caminho novo definido para o bot**, por qualquer código (vanilla, SAIN, Cortex), os dois `method_5` rodam.
  - ⚠️ No descompilado, logo em seguida o setter faz `value.onPathCornerChanged = null` no **mesmo** objeto (`:210-213`). Com isso, os disparos por esquina (`IncCornerIndex`, `BotCurrentPathAbstractClass.cs:97-105`) **não aconteceriam**. Se a intenção original era limpar o caminho **anterior**, os disparos por esquina também ocorrem. Conferir o IL se isso virar decisão de projeto.
- **O que `method_5` faz** (`:156-175`): mede o comprimento² do próximo trecho. Se o bot **está correndo**, sorteia **parar** (`method_12`: 20% em trechos curtos → 0% em longos); se **não está correndo**, sorteia **correr** (`method_11`: 0% em trechos ≤ 3 m → 100% em ≥ 10 m). Chama `BotOwner.Sprint(...)`.
- **Consequências:**
  - **Vanilla:** é aqui que boa parte dos bots "decide" correr ao receber um caminho longo. Com dois executores inscritos, o sorteio roda duas vezes; vale o último.
  - **Para o Cortex:** quando a hospedeira definir um caminho (`GoToPoint`/`GoToByWay`), a corrida pode ser **sobrescrita por sorteio vanilla** logo depois. O Cortex precisa: (a) definir a corrida **depois** de definir o caminho; ou (b) neutralizar esses dois handlers nos bots que controla (remover o delegate do `Mover` na ativação). Decidir na spec técnica.
  - **Custo:** pequeno por disparo (um sorteio), mas acontece em todo caminho novo de todo bot.

### 5.2 Ciclo do movimento tático
- `UpdateNodeByBrain` (todo frame ativo, `:223-256`): `method_0()` (minas, perigo, porta), velocidade 1, de pé, **tenta recarregar** (`TryReloadWeaponOrUnderbarrelLauncher`), depois a máquina `EtacticalMove_0`:
  - `moveToTarget`: a cada 2 s `method_17()` (definir alvo principal); `MoveToMainTarget()`; `method_9()` (procurar parada intermediária); `LookSimple()` (abstrato, nas filhas); `method_7()` (para de correr a menos de 2 m do destino);
  - `moveToSub`: `method_15()` (ao chegar, sorteia o tempo de parada: `STAY_AT_COVER` ou `STAY_AT_COVER_WITH_ENEMY` e `NEXT_COVER_SHORT/LONG`), `LookSimple()`, `method_7()`; desiste depois de 30 s;
  - `stayAtSub`: `method_16()` (encosta na posição de tiro do ponto, sai depois do tempo sorteado, para o lean) e `LookStaingAtSub()` (com posição de tiro lateral → `UpdateLookFromCover`: **lean** (`Tilt.Set`) para o lado do ponto e olha para a parede; postura agachada em `Sit`/`Lay`; senão `method_8` → olhar para onde ouviu algo).
- `method_14(estado)`: troca o estado, guarda os tempos de saída e reseta o olhar. — `:483-498`
- `MoverToMainTarget(ponto)` / `MoveToMainTarget()`: fala (`OnFight`/`OnMutter`), define a cobertura na memória e vai até ela, reaproveitando o caminho emendado (`method_6`) quando possível; ao chegar, pede o próximo ponto ao `BotAttackManager`. — `:177-221`, `:320-343`
- `method_17()`: se já tem cobertura → vai até ela; senão `BotAttackManager.TryPointGetting(...)` com `MoverToMainTarget` como callback e um delegate vazio (`Class118`). — `:583-597`
- `method_10`/`method_11`/`method_12`: interpolações lineares das chances de corrida (cobertura, iniciar, parar). `method_13(a, b)`: **comprimento de caminho via `NavMesh.CalculatePath`**. — `:437-481`

### 5.3 ⚠️ Custo: `method_9` faz muitas buscas de caminho síncronas de uma vez
- Roda **no máximo a cada 2 s**, e só se o tempo de parada já passou e o voxel atual for novo (`:345-367`). Quando roda, **percorre todos os pontos de cobertura do voxel** e, para cada um ainda não usado (`:370-434`):
  1. `NavMesh.CalculatePath(bot → ponto)`;
  2. `NavMesh.CalculatePath(ponto → destino)`;
  3. mais `method_13` **duas vezes** (bot → alvo e ponto → alvo), ou seja, mais 2 `CalculatePath`.
  - Para no primeiro ponto aceito. **Pior caso: 4 × N buscas síncronas no mesmo frame**, com N = pontos do voxel.
- **Alocações quando aceita:** `NavMeshPath_1.corners` e `NavMeshPath_0.corners` (na Unity, `corners` **devolve um array novo a cada acesso**), `new List<Vector3[]>`, `cornersFromIndex.ToArray()`, o array resultante de `LinkWays`, e `Mover.GetCornersFromIndex` (lista). — `:409-419`; `method_6` também usa `corners` e `new List` (`:204-206`).
- **Para o Cortex:** o padrão "procurar cobertura com pathfinding síncrono ponto a ponto" é o mesmo gargalo apontado no SAIN (Gemini v1, a conferir). O Cortex deve ter um serviço de cobertura com cache e orçamento por frame (Pilar 4 das diretrizes) e **não** acionar decisões vanilla `goToCoverPointTactical`/`goToPointTactical` nos bots que controla.

---

## 6. Conclusões do bloco para o Cortex
| # | Conclusão | Uso |
|---|---|---|
| C1 | Dois executores táticos inscritos no `Mover` de **todo** bot sorteiam a corrida a cada caminho novo (§5.1). | O Cortex controla a corrida **depois** de definir o caminho, ou neutraliza os handlers nos bots que controla. **Decisão na spec técnica.** |
| C2 | Flanco e movimento tático fazem pathfinding síncrono em rajada e alocam (`corners`, listas, closures) (§3, §5.3). | O Cortex não usa esses executores vanilla; usa serviço de rota e cobertura com cache e orçamento. |
| C3 | A sequência vanilla de mira e tiro é `GetTarget → SetTarget → NodeUpdate → IsReady → disparo` (§2). | Base para entender o que o SAIN substitui (percepção e mira) e para a mira do Cortex (N04). |
| C4 | Decisões vanilla passam dados reais aos nós (`GClass27/29`) (§2, §3). | Reforça o P5 do BigBrain (N01 §4): o `Data` circula de verdade. |
| C5 | Peculiaridade em `GClass224.NotMovingCheck` (comparação sempre zero) (§4). | Só registro; não afeta o Cortex se ele não usar esse executor. |

## 7. Pendências para os próximos blocos
1. **N04:** `GClass275` (disparo), `AimingManager.CurrentAiming`/`IsReady`/`NodeUpdate`, `BotLight`.
2. **N05:** `BotMover`/`PathControllerClass` completos; confirmar no IL se o `onPathCornerChanged` dispara também por esquina (§5.1).
3. **N06:** `Covers.GetClosestPoint`, `BotAttackManager.PointToGo/TryPointGetting`, `MoveToEnemyData.TryMoveToEnemy`, `BotRun.CalcPathToMoveZigZagAndGo`, voxels e `GroupPoint`.
4. **N07:** o significado de `GClass38.Bool_4` em `GClass39/40`.

## Checklist de cobertura (N02)
Conferida por script contra [`N02-inventario-membros.md`](N02-inventario-membros.md): todos os 129 itens (tipos, campos, propriedades, métodos e classes geradas `Class117`/`Class118`) aparecem nas seções 1–5.
