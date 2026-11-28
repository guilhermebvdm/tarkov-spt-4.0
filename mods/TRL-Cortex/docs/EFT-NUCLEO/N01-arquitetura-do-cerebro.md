---
title: EFT núcleo — N01 — Arquitetura do cérebro
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-27
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N01 — Arquitetura do cérebro

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas confirmadas com `scripts/il-index` (IL do `Assembly-CSharp.dll` instalado). Inventário do bloco: [`N01-inventario-membros.md`](N01-inventario-membros.md) (19 arquivos, 355 itens).
> A visão geral do pipeline (quem chama o cérebro, todo frame, sem LOD; ordem `AICoreController` → `BotOwner.UpdateManual`) já está em [`../BIGBRAIN/02-bloco-integracao-eft.md`](../BIGBRAIN/02-bloco-integracao-eft.md) §1. Este bloco **completa** aquela visão com o que estava fora do escopo do BigBrain.

## Resumo em linguagem simples

O cérebro da BSG tem quatro peças: o **agente** (roda tudo), a **estratégia** (lista de camadas por prioridade), as **camadas** (decidem) e os **nós** (executam). Todo frame, para todo bot, a camada que está no controle responde: *"a decisão atual já terminou?"*.

O achado central deste bloco: **na maioria das decisões, a resposta padrão é "sim, terminou"**. Das 92 checagens de término, **66 terminam sempre**. Delas, 22 são de decisões de depuração, o que deixa **44 decisões reais**. Para essas decisões, a camada **recalcula a decisão em todo frame**, a menos que a camada específica sobrescreva aquela checagem. E toda vez que uma decisão é (re)tomada, o agente **gera texto** para estatísticas (converte a decisão em string e, às vezes, concatena o "motivo"), o que **aloca memória**. Isso é custo vanilla que o Cortex pode cortar nos bots que controlar.

Outros pontos:
- Cada bot cria **67 nós executores logo ao nascer**, mesmo que nunca use a maioria.
- Decisões vanilla carregam **dados próprios** em pelo menos 20 pontos, inclusive em camadas de PMC e Scav. Isso **confirma no código a armadilha P5 do BigBrain**.

---

## 1. As peças e seus papéis

| Peça | Classe | Papel | Referência |
|---|---|---|---|
| Controlador global | `AICoreControllerClass` | Lista de agentes; `Update()` chama todos, todo frame; exceções engolidas | `AICoreControllerClass.cs:37-65` (detalhe no BigBrain 02 §1.1) |
| Agente (base) | `GClass32` (rótulo `AICoreAgentBase`) | Nome, registro de camadas para depuração, **estatísticas de repetição** de nó e motivo | `GClass32.cs:6-307` |
| Agente | `AICoreAgentClass<T> : GClass32` | Roda a estratégia, guarda a última decisão (`Gstruct8_0`) e o cache de nós (`Dictionary_0`), cria nós sob demanda (`Func_0`) | `AICoreAgentClass-1.cs:6-151` |
| Estratégia (base) | `AICoreStrategyAbstractClass<T>` | `Dictionary_0` (todas as camadas) + `List_0` (ativas, em ordem decrescente de prioridade) | `AICoreStrategyAbstractClass-1.cs:8-244` |
| Estratégia do bot | `BaseBrain` | Camada de debug (1000), camadas de evento (501-507), `ShortName()`, `FindPoint`, `CalcActionNextFrame` | `BaseBrain.cs:5-118` |
| Camada (base) | `AICoreLayerClass<T>` | `ShallUseNow`, `GetDecision`, `ShallEndCurrentDecision`, `Update`, eventos de início e fim de decisão | `AICoreLayerClass-1.cs:6-158` |
| Camada BSG | `BaseLogicLayerAbstractClass` | Prioridade fixa, `BotOwner`, **despacho das 92 checagens `End*`** | `BaseLogicLayerAbstractClass.cs:6-762` |
| Camada BSG (helpers) | `BaseLogicLayerSimpleAbstractClass` | Lógica de combate comum (atirar de cobertura, ir ao inimigo, segurar posição) e sobrescritas de `End*` | `BaseLogicLayerSimpleAbstractClass.cs:7-675` |
| Nó (base) | `BotNodeAbstractClass` → `GClass176<T>` → `GClass177<T>` → `GClass200<T>` | `UpdateNodeByMain(data)` → `UpdateNodeByBrain(data as T)`; `GClass176.Awake()` é um gancho virtual vazio, usado por dois nós de debug (`GClass294`, `GClass298`; il-index); `GClass200` é o nó de movimento (portas, minas, perigo) | `BotNodeAbstractClass.cs:2-12`; `GClass176-1.cs`; `GClass177-1.cs`; `GClass200-1.cs` |
| Fábrica de nós | `BotActionNodesClass` | Decisão → nó; cria 67 nós por bot no spawn | `BotActionNodesClass.cs:12-288` |
| Cérebro do bot | `StandartBotBrain : GClass429` | Escolhe o `BaseBrain` pelo papel e cria o agente | `StandartBotBrain.cs:40-209`; `GClass429.cs:5-14` |
| Decisão | `enum BotLogicDecision` | ~92 valores implícitos (0..91) | `BotLogicDecision.cs` |
| Resultado de decisão | `struct AICoreActionResultStruct<T,U>` | `Action` + `Reason` (texto) + `Data` (`U : GClass26`) | `AICoreActionResultStruct-2.cs:2-9` |
| Fim de decisão | `struct AICoreActionEndStruct` | `Value` (terminou?) + `Reason` | `AICoreActionEndStruct.cs:2-19` |
| Parâmetros | `GClass26` (abstrata vazia) e filhas `GClass27`, `GClass28 : GClass27`, `GClass29`, `GClass30`, `GClass31` | Dados que uma decisão passa ao nó | `GClass26.cs`; `GClass28.cs:4` |

---

## 2. O ciclo de uma decisão, passo a passo, com custo

Para **cada bot, todo frame** (BigBrain 02 §1.1):

1. `AICoreAgentClass.Update()` → `strategy.ManualUpdate()` (vazio na base, `AICoreStrategyAbstractClass-1.cs:127-129`) → `strategy.Update(últimaDecisão)`. — `AICoreAgentClass-1.cs:64-67`
2. A estratégia percorre `List_0` e chama `ShallUseNow()` de cada camada **até a primeira que aceitar**. — `AICoreStrategyAbstractClass-1.cs:92-109`
   - **Custo:** a soma dos `ShallUseNow` das camadas acima da vencedora. O que cada uma faz é assunto do N07/N08 e do catálogo.
3. Se trocou de camada, dispara `OnLayerChangedTo` → o agente religa os eventos de início e fim (`method_6/7/8`) e registra o nome da camada (`method_3(Name())`). — `AICoreStrategyAbstractClass-1.cs:110-114`; `AICoreAgentClass-1.cs:103-124`
   - `Name()` pode **montar string** em camadas com nome dinâmico (ex.: `FightRequest`; ver `00a-tabela-cerebros-camadas.md`).
4. `camada.Update(últimaDecisão)` (`AICoreLayerClass-1.cs:107-126`):
   - sem decisão anterior → `GetDecision()`;
   - com decisão → `ManualUpdate()` (vazio na base, `:148-150`) → `ShallEndCurrentDecision(última)`.
5. `ShallEndCurrentDecision` tem **uma única implementação** em todo o jogo, em `BaseLogicLayerAbstractClass.cs:67-271` (il-index `overrides AICoreLayerClass::ShallEndCurrentDecision` → 1 implementação). Ela:
   - se a flag `Bool_1` estiver ligada (`CalcActionNextFrame`, `BaseLogicLayerSimpleAbstractClass.cs:122-126`; `BaseBrain.cs:68-71`), termina com o motivo `"nextFrameDr"` (`:69-73`);
   - senão, faz um `switch` pela decisão atual e chama o `End*` correspondente. **Decisão sem `case` termina** (`default: "any way"`, `:76-77`).
   - O `End*` devolve `AICoreActionEndStruct`, um campo pré-construído com `"Base logic"` e `Value=true`, que **termina** (`:15`); ou `AICoreActionEndStruct_1`, cujo valor `default` é `Value=false` e **continua** (`:18`).
   - **66 dos 92 `End*` terminam sempre** no nível base + `BaseLogicLayerSimpleAbstractClass` (22 deles são de decisões de depuração); só 24 são condicionais e 3 delegam (Apêndice A). As camadas concretas podem sobrescrever; a contagem por camada fica para o N07/N08.
6. Se terminou (`AICoreLayerClass-1.cs:116-124`):
   - `OnEndCurDecision` → `method_9` do agente → grava `EndReason` (`AICoreAgentClass-1.cs:126-129`; `GClass32.cs:244-248`);
   - **`GetDecision()` de novo**: a lógica de escolha da camada roda outra vez;
   - `DecisionChanged(anterior, nova)`: na base de camada BSG, **solta a arma estacionária** se a nova decisão não for `shootFromStationary`/`suppressStationary` (valores 30/31) nem `debugStationary` (`BaseLogicLayerAbstractClass.cs:57-65`);
   - `OnStartCurDecision` → `method_5` do agente → **`decisão.ToString()`** (enum: box + string nova) e `Time.time` → `GClass32.method_2`, que compara com a anterior por `string.Equals` e atualiza `NodeSame`/`ReasonSame`. — `AICoreAgentClass-1.cs:49-52`; `GClass32.cs:250-281`. Confirmado no IL: `callees AICoreAgentClass::method_5` → `System.Object::ToString()`; a inscrição é feita em `method_8` e desfeita em `method_7` (`events AICoreLayerClass::OnStartCurDecision`).
7. O agente pega o nó da decisão no cache (ou cria um) e chama `UpdateNodeByMain(Gstruct8_0.Data)` **com o `Data` da decisão anterior**; só depois grava a nova decisão. — `AICoreAgentClass-1.cs:72-86`
   - O nó vanilla converte com `as` (`GClass176-1.cs:14-17`): tipo errado vira `null`, sem exceção.

### 2.1 Consequência de custo (vanilla)
- **Decisões que terminam sempre são reescolhidas todo frame.** A camada roda `GetDecision()` inteira de novo, e o agente aloca a string da decisão de novo. Isso vale para qualquer decisão sem `End*` condicional na camada concreta.
- **Alocações por decisão (re)tomada:**
  - a string de `ToString()` mais o box do enum;
  - motivos montados por concatenação em vários helpers (ex.: `pref + "ASH"` em `BaseLogicLayerSimpleAbstractClass.cs:201-216`);
  - `Name()` dinâmico na troca de camada.
  - ⚠️ ESTIMATIVA, não medida: com 30 bots reescolhendo a cada frame a 60 FPS, são ~1.800 strings por segundo só do `ToString`.
- **As estatísticas `NodeSame`/`ReasonSame` alimentam uma checagem de "bot travado"** (`IsProblem`/`NodeRepeats`, `GClass32.cs:184-200`), usada por `StandartBotBrain.IsProblem/NodeRepeats` e pelo construtor de `ActorDataStruct` (criado em `EFT/BotSpawner.cs`; il-index `callers GClass32::IsProblem --depth 2`). Ou seja, **o custo de string não é só debug**: ele serve a uma heurística do jogo. Conferir o uso de `ActorDataStruct` no N03 antes de cortar isso.

### 2.2 O que isso significa para o Cortex
| # | Conclusão | Uso |
|---|---|---|
| C1 | O ponto de decisão de cada camada é `GetDecision`, e a BSG o chama **todo frame** na maioria das decisões. | O Cortex decide no próprio ritmo (time-slicing) e devolve uma decisão que **só termina quando o gestor mandar**. Na camada hospedeira, `IsCurrentActionEnding()` (BigBrain) é O(1) e normalmente `false`. |
| C2 | Toda (re)decisão aloca string no agente (`method_5`), código vanilla fora do alcance de uma camada. | Com a hospedeira trocando de decisão só quando necessário, a alocação cai de "todo frame" para "na troca". ⚠️ Eliminá-la por completo exigiria patch em `AICoreAgentClass.method_5`; avaliar depois de conferir `ActorDataStruct` (N03). |
| C3 | O `DecisionChanged` da camada BSG solta a arma estacionária. | O wrapper do BigBrain herda isso (`CustomLayerWrapper : BaseLogicLayerSimpleAbstractClass`). Se o Cortex usar armas estacionárias, as decisões dele passam por aqui; atenção à soltura automática. |
| C4 | `CalcActionNextFrame` (`BaseBrain.cs:68-71`) força o fim da decisão no frame seguinte **só se a camada ativa for BSG**. | Código vanilla que chama isso (a levantar no N04–N06) não afeta a hospedeira do Cortex, que precisa de um mecanismo próprio para reagir a eventos urgentes. |
| C5 | Helpers da base fazem trabalho pesado sob demanda: `TryMoveToEnemy` cria **dois** `NavMeshPath` e chama `NavMesh.CalculatePath` síncrono (`BaseLogicLayerSimpleAbstractClass.cs:30-52`); `method_5` faz `Physics.Linecast` (`:137-149`); `method_10` aloca `GClass365` por chamada (`:223-237`); `method_6` faz um cast de cobertura (`:151-175`). | Mapa de custos para o N07/N08: quais camadas chamam esses helpers, e com que frequência. |
| C6 | `FindPoint` (busca de cobertura) é roteado pela **camada ativa** (`BaseBrain.cs:51-58` → `BaseLogicLayerSimpleAbstractClass.cs:99-102`, `:239-246`); se a ativa não for BSG, cai em `Covers.FindClosestPoint`. | Com a hospedeira do Cortex ativa, quem chama `FindPoint` (subsistemas vanilla, N05/N06) passa a usar o fallback. Avaliar no N06. |

---

## 3. Spawn: o que o cérebro cria por bot
`StandartBotBrain.Activate()` (`StandartBotBrain.cs:40-209`), chamado na ativação do bot (N03):
1. Um `switch` pelo papel cria `new GClassNNN(BotOwner)` (~50 cérebros; tabela em `00a-tabela-cerebros-camadas.md`). O construtor do cérebro cria e registra as camadas (`method_0`) e as de evento e debug (`BaseBrain.cs:17-28`, `:82-118`).
2. Monta o nome do agente com `BotOwner.name + " " + Role` (concatenação + `ToString` do enum, uma vez) (`:206`).
3. `BotActionNodesClass.ActionsList(bot)` cria **67 nós de uma vez** (`BotActionNodesClass.cs:212-283`): um `Dictionary` mais 67 objetos, cada um com o construtor do seu nó.
4. `new AICoreAgentClass(...)` recebe uma **lambda que captura o cérebro** como fábrica de nós (lazy para as decisões fora dos 67) (`:207`). O construtor ativa a estratégia (`AICoreAgentClass-1.cs:35-47`), que registra as camadas no agente.
5. Dispara `OnSetStrategy`. — `:208`
- Decisão sem nó (`default` da fábrica) gera `Debug.LogError` uma vez por tipo (`HashSet_0` estático) e devolve `null`. — `BotActionNodesClass.cs:16-22`
- `Deactivate()`/`Dispose()` liberam estratégia e agente (`StandartBotBrain.cs:221-255`; `AICoreAgentClass-1.cs:136-151`; `AICoreStrategyAbstractClass-1.cs:233-240`). Quem chama, e quando, fica para o N03.
- **Para o Cortex:** o spawn de um bot vanilla inclui ~50 a 70 objetos de nó e de camada. Um bot do Cortex continua nascendo com eles, porque o cérebro BSG não é substituído (BigBrain 90 §C1). Não é custo por frame, mas pesa em ondas de spawn (relevante para o TRL-DynamicSpawn).

---

## 4. Dados das decisões e a armadilha P5 do BigBrain — **confirmada no código**
- `AICoreActionResultStruct.Data` é do tipo `GClass26`. A BSG usa as filhas `GClass27` (posição), `GClass28 : GClass27` (tempo + posição), `GClass29`, `GClass30` (ponto) e `GClass31` (ponto de cobertura).
- **Pelo menos 20 pontos** do jogo devolvem decisões com `Data` não nulo. Exemplos em camadas usadas por PMC/Scav:
  - `GClass39.cs:80` (AssaultHaveEnemy → `attackMovingFlank` com dados);
  - `GClass41.cs:63, 72, 86, 90, 102` (`suppressFire`, `runToCover`, `holdPosition` com `GClass27/28/31`).
  - Também em bosses (`GClass62`, `GClass80`, `GClass146`, `GClass161`, `GClass162`…). Fonte: grep por `new AICoreActionResultStruct<BotLogicDecision, GClass26>(…, …, …)`.
- O agente passa o `Data` **anterior** ao nó (§2, passo 7). O nó vanilla usa `as` e não quebra. Já o `CustomLogicWrapper` do BigBrain faz **cast forçado** `(CustomLayer.ActionData)data` (`references/spt-bigbrain/Internal/CustomLogicWrapper.cs:20`), que lança `InvalidCastException` quando a decisão anterior era vanilla com `GClass27/28/30/31`.
- **Consequência provável:** a exceção ocorre antes de a nova decisão ser gravada (BigBrain 02 §6 P5), o controlador a engole sem log, e a cena se repete todo frame enquanto a camada do mod estiver ativa. ⚠️ **Efeito em jogo a confirmar** (pendência abaixo). Seria um "bot parado" logo depois de sair de `suppressFire`/`runToCover`/`holdPosition`/`attackMovingFlank` vanilla para uma camada de mod (LootingBots, QuestingBots, ICM, ou SAIN em cérebros onde a camada vanilla não foi removida).
- **Para o Cortex:** a hospedeira **não pode** depender do cast do BigBrain. Opções para a spec técnica:
  - (a) a lógica do Cortex tratar a primeira chamada com `Data` estranho (exige receber o `Data` cru, e o wrapper não permite);
  - (b) um patch de correção em `CustomLogicWrapper.UpdateNodeByBrain` trocando o cast por `as`. Beneficia todos os mods e é um ótimo candidato a PR para o DrakiaXYZ, junto com P1/P2.

---

## 5. Controlador global `AICoreControllerClass`: agentes mortos ficam até o fim da raid
- `AddNodeController(agente)` → `HashSet_0` (agentes ativos), chamado no construtor do agente (`AICoreAgentClass-1.cs:46`). — `AICoreControllerClass.cs:22-25`
- `RemoveNodeController(agente)` → **adiciona** a `HashSet_1` (removidos). Chamado só por `AICoreAgentClass.Dispose` ← `StandartBotBrain.Dispose` ← `BotOwner.Dispose` (il-index `callers --depth 3`). — `:27-30`
- `Update()`: se `HashSet_1` tiver itens, **percorre todos e tira cada um de `HashSet_0`, em todo frame**; depois atualiza os ativos; exceções vão para `HashSet_2` (máx. 10, contador `Int_0`) **sem log**. — `:37-65`
- `ListAgents()` devolve `HashSet_0` (`:32-35`); `Stop`/`Activate` ligam e desligam o `Bool_0` (`:67-75`); `OnDrawGizmos` (`:83-89`).
- **`HashSet_1` nunca é esvaziado:** il-index `field AICoreControllerClass::HashSet_1` → só é escrito no construtor; lido só em `RemoveNodeController` e `Update`. O `method_0`, que limpa `HashSet_0` e `HashSet_2` (`:77-81`), **não tem chamadores** (`callers AICoreControllerClass::method_0` → nenhum).
- **Consequências (vanilla):**
  - **Retenção de memória dentro da raid:** cada bot que morre ou sai deixa o agente (e, por referência, estratégia → camadas → `BotOwner`) preso em `HashSet_1` até o `BotsController` da raid ser descartado (N03 confirma quando).
  - **Custo por frame que cresce com as mortes:** um `HashSet.Remove` por bot já removido, a cada frame. ⚠️ ESTIMATIVA: pequeno (µs com centenas de bots), mas cresce sem limite numa raid longa com spawn dinâmico (TRL-DynamicSpawn).
- **Para o Cortex:** registrar no mapa de memória (`spt-memory-leak-analysis`). A correção (limpar `HashSet_1` depois de aplicar as remoções) é um patch pequeno e seguro, candidato a "correção de vanilla" do Cortex. Medir antes (pendência P-2.2 estendida).

## 5b. Agente-base `GClass32`: estatísticas e depuração
- Campos de apoio das propriedades: `String_0` (`Name`), `Int_0`/`Int_1` (`NodeSame`/`ReasonSame`), `Float_0` (`LastPeriod`), `String_1` (`LastNode`), `String_2` (`PrevNode`), `String_3` (`EndReason`), `String_4` (`LastReason`), `String_5` (`UsingLayer`). `GetAllLAyersName()` devolve a lista de camadas e **não tem chamadores** no jogo. — `GClass32.cs:20-54`, `:204-207`
- `Name`, `List_0` (camadas registradas com id, nome e prioridade, ordenadas por `method_4`), `HashSet_0` (nomes das camadas ativas) e `UsingLayer` (nome da camada em uso). — `GClass32.cs:8-63`, `:163-175`, `:204-242`, `:283-307`
- Estatísticas: `NodeSame`, `ReasonSame`, `LastPeriod`, `LastNode`, `PrevNode`, `EndReason`, `LastReason` e as flags `Bool_0`/`Bool_1`. — `:65-160`, `:244-281`
- `IsProblem()` = mais de 10 repetições do mesmo nó **ou** do mesmo motivo; `NodeRepeats()` devolve a contagem quando há problema. — `:184-200`
- `GetCustomData()`, `Update()` e `OnDrawGizmos()` são virtuais ou abstratos, implementados no agente. — `:182`, `:202`, `:209-211`
- `AddLayer`/`ActivateLayer`/`IsLayerActive`/`Deactivate`/`method_0` mantêm o registro de nomes (só para depuração e `UsingLayer`). — `:213-242`
- `method_1(motivo)`: guarda `PrevNode = LastNode` e o `EndReason` (chamado no fim de cada decisão). — `:244-248`
- `method_2(nó, motivo, tempo)`: compara com o nó e o motivo anteriores por `string.Equals` e incrementa ou zera `NodeSame`/`ReasonSame`; é o alvo da string alocada em toda decisão (§2, passo 6). — `:250-281`
- `method_3(camada)`: grava `UsingLayer`. — `:283-286`
- **Para o Cortex:** `UsingLayer` é o que `BrainManager.GetActiveLayerName` lê (BigBrain 01 §2.6). Com a hospedeira, sempre mostrará o nome dela.

## 6. Membros restantes das classes centrais
- **`AICoreStrategyAbstractClass`:**
  - `HaveLayer<T>` (×2) e `IsLayerActive<T>` percorrem `Dictionary_0` com teste de tipo (`:194-231`);
  - `GetActiveLayerDebug` (`:122-125`); `OnDrawGizmos` vazio (`:118-120`);
  - `method_1` ativa uma camada pelo índice (`:146-152`); `method_2` pergunta se ela está ativa (`:154-157`);
  - `Dispose` dispõe todas as camadas do dicionário (`:233-240`);
  - `Gclass32_0`: referência ao agente, gravada em `Activate` (`:17`, `:73`).
  - As demais (`Activate`, `Update`, `method_0`, `method_3`, `method_4`) estão no BigBrain 02 §1.3/§2/§5.
- **`AICoreAgentClass`:** `GetCustomData` (da camada ativa), `LastResult`, `GetActiveNodeName`/`GetActiveNodeReason` (**`ToString` do enum a cada chamada**), `OnDrawGizmos` vazio; campos `String_6`, `GameObject_0`, `Bool_2`, `Gclass35_0` (cópia da camada ativa) e `AICoreControllerClass`. — `AICoreAgentClass-1.cs:8-33`, `:54-62`, `:89-101`
- **`AICoreLayerClass`:**
  - `IsActive` significa "foi ativada pela estratégia", **não** "quero agir";
  - `Activate`/`OnActivate`, `GetCustomData`, `DecisionChanged`, `OnDrawGizmos` e `Dispose` (vazios na base);
  - eventos `OnEndCurDecision`/`OnStartCurDecision` (backing `Action_0`/`Action_1`), com add/remove atômicos via `Interlocked`. — `AICoreLayerClass-1.cs:8-158`
- **`BaseLogicLayerAbstractClass`:** `BotOwner_0`, `Bool_1` (decidir no frame seguinte), `Int_0`/`Priority` selado (`sealed override`: **camadas BSG não mudam de prioridade em runtime**), helpers estáticos `HoldOrCover`/`HoldOrCoverRun` (em cobertura → `holdPosition`; senão → `goToCoverPoint`/`runToCover`). — `BaseLogicLayerAbstractClass.cs:8-55`
- **`BaseLogicLayerSimpleAbstractClass`** (`:9-246`, `:551-576`):
  - constantes `Float_0`/`Float_1` (5 e 6) e estado `Gstruct8_0`;
  - `Bool_2`/`Float_2`: segurar por N segundos (`HoldFor`/`method_7`); `Nullable_0`: próxima decisão sugerida; `Bool_3`: melee;
  - helpers estáticos `CheckMedsToStop` (inimigo a <10 m, ou a <30 m olhando para o bot ou visível → interrompe a medicação) e `IsPointInsideDangerZone`;
  - `method_3`: o bot está em dogfight?
  - `InFightLogic`: atirar já, atirar da cobertura, ou marcar "avistado" perto de porta;
  - `method_4`: atirar imediatamente se o inimigo estiver a menos de `SHOOT_IMMEDIATELY_DIST` ou o grupo já estiver atirando. Escreve `BotsGroup.AnyBodyShootImmediately` — **estado compartilhado do grupo escrito por cada bot**;
  - `method_8`: atacar ou segurar, com motivo concatenado; `method_9`: munição abaixo de `PERCENT_BULLET_TO_RELOAD`;
  - `CanSearchEnemy`; `method_12`: atingido recentemente;
  - `method_11`: implementação de `FindPoint`. Se `checkCurrent`, pergunta ao `CoverPointMaster` do grupo se o ponto atual ainda serve; senão chama a função de busca recebida (il-index: único chamador é `FindPoint`). — `:239-246`
- **`BaseBrain`:** `DEBUG_LOGIC = 1000`, `Owner`, `Debug` (`GClass71`), `CurLayerInfo`, `ActivateDebug`/`DeactivateDebug`, `ActivateLayers`, `DebugHandler`, `EventsPriority()` abstrato, `method_5` (camadas de evento). — `BaseBrain.cs:7-118`
- **`StandartBotBrain`:** `Agent`, `BaseBrain`, `GetStateName`/`SetHandlerName`, `LastDecision`, `OnSetStrategy`, `GetCustomData`, `IsProblem`, `ActiveLayerName` (= `Agent.UsingLayer`), `GetLastNode`, `GetActiveNodeReason`, `FindPoint`, `DebugHandler`, `NodeRepeats`, `method_0` (fábrica lazy, alvo do patch do BigBrain). — `StandartBotBrain.cs:7-266`
- **`BotActionNodesClass`:** `HashSet_0` estático, `CreateNode` (~90 `case`), `ActionsList`, `smethod_0`. — `BotActionNodesClass.cs:9-288`
- **`GClass200`** (nó de movimento): `WithDoor`, `BotObserveDataClass`, `method_0` (minas + perigo + status de porta), `method_1`, `method_2`/`method_3` (postura em pé ou agachado, sem sprint), `method_4` (vetor de observação). — `GClass200-1.cs:5-55`

---

## 7. Pendências e perguntas para os próximos blocos
1. **P5 em jogo:** confirmar se o "bot parado" acontece (diagnóstico com log em `CustomLogicWrapper.UpdateNodeByBrain`, ou prova com um Harmony finalizer). **Afeta mods instalados hoje** (ICM, SAIN, UNTAR, ORBIT, MoreBots).
2. ✅ **Resolvido no N03 (2026-10-28):** `ActorDataStruct` só é criado em `BotSpawner.GetBotDebugData`, que **não tem chamadores** no jogo nem no Fika. As estatísticas `NodeSame`/`ReasonSame`/`LastNode`/`LastReason` só são lidas por `IsProblem`/`NodeRepeats`/`method_1`/`method_2` — código de depuração morto (il-index `field`/`callers` em `Assembly-CSharp` + todos os ~120 plugins instalados). **A string alocada a cada decisão (C2) é desperdício puro**: um patch que elimine `AICoreAgentClass.method_5` é seguro para o jogo e para os mods instalados. Quem chama `StandartBotBrain.Activate/Deactivate/Dispose`: ver `N03-ciclo-de-vida.md`.
3. **N04–N06:** quem chama `BaseBrain.CalcActionNextFrame` e `BaseBrain.FindPoint`.
4. **N07/N08:** para cada camada de PMC/Scav, quais `End*` são sobrescritos (as decisões que **não** se refazem todo frame), o custo de `GetDecision` e o uso dos helpers caros (C5).

---

## Apêndice A — As 92 checagens de término (`End*`) e os helpers `method_N`
Gerado do código (`BaseLogicLayerAbstractClass.cs` e `BaseLogicLayerSimpleAbstractClass.cs`). **Termina sempre** = devolve `AICoreActionEndStruct` (`Value=true`), então a decisão é reescolhida no frame seguinte, salvo sobrescrita na camada concreta.

| Método | Base (`BaseLogicLayerAbstractClass.cs`) | Sobrescrita em `BaseLogicLayerSimpleAbstractClass.cs` (linha: efeito) |
|---|---|---|
| `method_0` | `:273` termina sempre | — |
| `method_1` | `:278` termina sempre | — |
| `EndAttackMovingWithSuppress` | `:283` delega: EndAttackMoving | — |
| `EndGoToPoint` | `:288` termina sempre | 258: condicional |
| `EndStandBy` | `:293` termina sempre | 486: termina sempre |
| `EndGoToLootPointNode` | `:298` termina sempre | — |
| `EndGoToExfiltrationPointNode` | `:303` termina sempre | — |
| `EndKhorovodChristmasEvent` | `:308` termina sempre | — |
| `EndSummon` | `:313` termina sempre | — |
| `method_2` | `:318` condicional | — |
| `EndDoGiftChristmasEvent` | `:328` termina sempre | — |
| `EndTurnAway` | `:333` termina sempre | 491: termina sempre |
| `EndDogFight` | `:338` termina sempre | 496: condicional |
| `EndRunToStationary` | `:343` termina sempre | 425: condicional |
| `EndPanicSitting` | `:348` termina sempre | 438: termina sempre |
| `EndRunToEnemyZigZag` | `:353` termina sempre | 443: delega: EndRunToEnemy |
| `EndRunToEnemy` | `:358` termina sempre | 466: condicional |
| `EndSuppressFire` | `:363` termina sempre | 476: condicional |
| `EndGoToCoverPoint` | `:368` termina sempre | 537: condicional |
| `EndPlayerFollow` | `:373` termina sempre | — |
| `EndRepairMalfunction` | `:378` condicional | — |
| `EndPlantMine` | `:387` condicional | — |
| `EndMoveStealthy` | `:396` termina sempre | — |
| `EndAttackMovingFlank` | `:401` termina sempre | — |
| `EndCrawlNode` | `:406` termina sempre | — |
| `EndLayNode` | `:411` termina sempre | 272: condicional |
| `EndSearch` | `:416` termina sempre | 515: termina sempre |
| `EndShootFromCover` | `:421` termina sempre | 506: condicional |
| `EndHeal` | `:426` termina sempre | 578: condicional |
| `EndSimplePatrol` | `:431` termina sempre | 253: termina sempre |
| `EndShootFromPlace` | `:436` termina sempre | 349: condicional |
| `EndAttackMoving` | `:441` termina sempre | 597: condicional |
| `EndRunToCover` | `:446` termina sempre | 655: condicional |
| `EndSuppressGrenade` | `:451` termina sempre | 520: condicional |
| `EndRunAndThrowGrenadeFromPlace` | `:456` condicional | — |
| `EndThrowGrenadeFromPlace` | `:465` condicional | — |
| `EndOneMeleeAttack` | `:474` termina sempre | 448: condicional |
| `EndHealAnotherTarget` | `:479` termina sempre | 393: termina sempre |
| `EndAxeTarget` | `:484` termina sempre | 388: termina sempre |
| `EndStimulators` | `:489` termina sempre | 398: condicional |
| `EndShootFromStationary` | `:494` termina sempre | — |
| `EndSuppressStationary` | `:499` termina sempre | 407: condicional |
| `EndGrenadeSuicide` | `:504` termina sempre | 383: termina sempre |
| `EndGoSomePointTactical` | `:509` termina sempre | — |
| `EndGoToCoverPointTactical` | `:514` termina sempre | — |
| `EndLeaveMap` | `:519` termina sempre | 344: termina sempre |
| `EndDeadBody` | `:524` termina sempre | 339: termina sempre |
| `EndFriendlyTilt` | `:529` termina sempre | 334: termina sempre |
| `EndEatDrink` | `:534` termina sempre | 329: termina sempre |
| `EndWatchSecondWeapon` | `:539` termina sempre | — |
| `EndRunToCoverZigZag` | `:544` termina sempre | 650: delega: EndRunToCover |
| `EndRunAwayGrenade` | `:549` termina sempre | 248: termina sempre |
| `EndRunAwayBTR` | `:554` termina sempre | — |
| `EndDeactivateMine` | `:559` termina sempre | — |
| `EndFollowerPatrolItem` | `:564` termina sempre | 299: termina sempre |
| `EndAlternativePatrol` | `:569` termina sempre | 294: termina sempre |
| `EndTakeItem` | `:574` termina sempre | 304: termina sempre |
| `EndDropItem` | `:579` termina sempre | 309: termina sempre |
| `EndGestus` | `:584` termina sempre | 314: termina sempre |
| `EndPeaceful` | `:589` termina sempre | — |
| `EndPeaceHardAim` | `:594` termina sempre | 319: termina sempre |
| `EndPeaceLook` | `:599` termina sempre | 324: termina sempre |
| `EndGoToEnemyZigZag` | `:604` termina sempre | — |
| `EndGoToEnemy` | `:609` termina sempre | 587: condicional |
| `EndHoldPosition` | `:614` termina sempre | 618: condicional |
| `EndFlashed` | `:619` condicional | — |
| `EndShootToSmoke` | `:628` termina sempre | — |
| `EndDoorOpenRequest` | `:633` termina sempre | — |
| `EndWarnPlayer` | `:638` termina sempre | — |
| `EndFollowMeRequest` | `:643` termina sempre | — |
| `EndDebugMove` | `:648` termina sempre | — |
| `EndDebugRun` | `:653` termina sempre | — |
| `EndDebugDrop` | `:658` termina sempre | — |
| `EndDebugTake` | `:663` termina sempre | — |
| `EndDebugGestus` | `:668` termina sempre | — |
| `EndDebugLay` | `:673` termina sempre | — |
| `EndDebugGrenade` | `:678` termina sempre | — |
| `EndDebugMelee` | `:683` termina sempre | — |
| `EndDebugTaticalShuttle` | `:688` termina sempre | — |
| `EndDebugShuttle` | `:693` termina sempre | — |
| `EndDebugMeleeChange` | `:698` termina sempre | — |
| `EndDebugRotateHead` | `:703` termina sempre | — |
| `EndDebugRotate` | `:708` termina sempre | — |
| `EndDebugRotateLay` | `:713` termina sempre | — |
| `EndDebugRunToPoint` | `:718` termina sempre | — |
| `EndDebugRunToCloseCover` | `:723` termina sempre | — |
| `EndDebugZigZagRunNode` | `:728` termina sempre | — |
| `EndMedsNode` | `:733` termina sempre | — |
| `EndDebugShoot` | `:738` termina sempre | — |
| `EndDebugStationary` | `:743` termina sempre | — |
| `EndDebugWeaponChange` | `:748` termina sempre | — |
| `EndDebugTacticalMove` | `:753` termina sempre | — |
| `EndRunAwayArtillery` | `:758` termina sempre | — |

## Checklist de cobertura (N01)
Cobertura por tipo e membro conferida por script contra [`N01-inventario-membros.md`](N01-inventario-membros.md): cada nome do inventário aparece neste doc (seções 1–6 e Apêndice A).
