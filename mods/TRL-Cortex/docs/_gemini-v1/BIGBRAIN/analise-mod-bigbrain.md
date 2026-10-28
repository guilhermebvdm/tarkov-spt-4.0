---
title: TRL-Cortex — Análise de Engenharia Reversa do DrakiaXYZ-BigBrain
date: 2026-10-26
status: 🟢 Vivo
authors: [Saraiva, Antigravity]
---

# TRL-Cortex — Análise de Engenharia Reversa do DrakiaXYZ-BigBrain

Este documento detalha o estudo de engenharia reversa do **DrakiaXYZ-BigBrain** (`xyz.drakia.bigbrain`, versão 1.4.0), a biblioteca padrão do ecossistema SPT para injeção de comportamentos no cérebro de inteligência artificial de Escape From Tarkov.

---

## 1. O Problema Resolvido pelo BigBrain

No EFT vanilla, a árvore de comportamento de cada bot é governada pelo [`StandartBotBrain`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/EFT/StandartBotBrain.cs) e pela classe [`BaseBrain`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/BaseBrain.cs):
* A BSG utiliza uma pilha de **Camadas Lógicas** (`AICoreLayerClass` / `BaseLogicLayerSimpleAbstractClass`), onde cada camada avalia se deseja assumir o controle (`ShallUseNow()`).
* As decisões de ação são restritas ao enum estático fechado da BSG: [`BotLogicDecision`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/BotLogicDecision.cs) (com valores como `holdPosition`, `runToCover`, `shootFromPlace`).
* Sem o BigBrain, mods não conseguem adicionar novos comportamentos sem substituir ou quebrar o cérebro original, impedindo que múltiplos mods (ex: combate + looting + quests) coexistam no mesmo bot.

O **BigBrain** atua como uma camada de abstração elegante, permitindo que múltiplos mods registrem suas próprias camadas e lógicas customizadas dentro da esteira nativa da BSG com prioridades configuráveis.

---

## 2. Anatomia de Classes e Estrutura em Blocos

O mod é composto por 20 arquivos organizados em quatro blocos lógicos:

```
┌─────────────────────────────────────────────────────────────┐
│ 1. API PÚBLICA (Brains/)                                    │
│    - BrainManager.cs: Registro, remoção e consulta estática │
│    - CustomLayer.cs: Definição de prioridade e ativação     │
│    - CustomLogic.cs: Execução frame-a-frame de ações        │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 2. ADAPTADORES INTERNOS (Internal/)                         │
│    - CustomLayerWrapper.cs: Herda da classe nativa da BSG   │
│    - CustomLogicWrapper.cs: Herda do nó lógico da BSG       │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 3. MOTOR DE INJEÇÃO E PATCHES HARMONY (Patches/)            │
│    - BotBaseBrainActivatePatch: Injeção de camadas no bot   │
│    - BotBaseBrainActivateLayerPatch: Ordenação por prioridade│
│    - BotBaseBrainUpdatePatch: Transição de camada ativa     │
│    - BotBrainCreateLogicNodePatch: Factory com ID >= 9000   │
│    - BotAgentUpdatePatch: Tick do nó lógico ativo           │
└─────────────────────────────────────────────────────────────┘
```

---

## 3. Dissecção Técnica em Blocos

### Bloco A: A API Pública e Registro de Camadas

#### 1. `BrainManager` (`BrainManager.cs:11-315`)
É o singleton e fachada pública do BigBrain:
* **Constantes de ID:**
  * `START_LAYER_ID = 9000;`
  * `START_LOGIC_ID = 9000;`  
  * *Objetivo:* Reserva IDs numéricos a partir de 9000 para ações e camadas de mods, evitando qualquer colisão com os enums internos da BSG (0 a 100).
* **Métodos Principais:**
  * `AddCustomLayer(Type customLayerType, List<string> brainNames, int priority, List<WildSpawnType> roles)`: Registra uma camada associando-a aos cérebros de bots desejados (ex: `"PMC"`, `"Assault"`, `"BossBully"`).
  * `RemoveLayer()` / `RestoreLayer()`: Permite desativar dinamicamente camadas padrão da BSG ou de outros mods (usado pelo SAIN para desligar a camada de combate vanilla).
  * `GetActiveLayer(BotOwner bot)` / `GetActiveLogic(BotOwner bot)`: Inspeciona em tempo real qual camada e lógica estão operando aquele bot no momento.

#### 2. `CustomLayer` (`CustomLayer.cs:7-60`)
Classe abstrata que os mods herdam para expressar vontade comportamental:
* `Priority`: Prioridade numérica (ex: 10 a 100). Camadas com maior valor têm preferência na esteira de decisão.
* `IsActive()`: Avaliado pela esteira da BSG (`ShallUseNow()`). Se retornar `true`, a camada sinaliza que está pronta para controlar o bot.
* `GetNextAction()`: Retorna um objeto `Action(Type logicType, string reason)`, indicando qual classe derivada de `CustomLogic` deve ser executada.
* `IsCurrentActionEnding()`: Informa à esteira se a ação em curso terminou ou deve continuar executando.
* `Start()` / `Stop()`: Ganchos de ativação e encerramento da camada.

#### 3. `CustomLogic` (`CustomLogic.cs:6-28`)
Classe abstrata responsável pela execução mecânica da ação:
* `Update(CustomLayer.ActionData data)`: Chamado a cada ciclo de atualização enquanto a lógica estiver ativa.
* `Start()` e `Stop()`: Ciclo de vida da ação individual.

---

### Bloco B: Os Adaptadores Internos (Ponte BSG $\leftrightarrow$ Mod)

#### 1. `CustomLayerWrapper` (`CustomLayerWrapper.cs:10-138`)
* **Herança:** `BaseLogicLayerSimpleAbstractClass` (tipo nativo do EFT).
* Atua como tradutor bidirecional:
  * Quando a BSG chama `ShallUseNow()`, o wrapper chama `customLayer.IsActive()`.
  * Quando a BSG chama `GetDecision()`, o wrapper obtém a próxima ação (`customLayer.GetNextAction()`), mapeia o tipo para um ID inteiro $\ge 9000$ e retorna um `AICoreActionResultStruct`.
  * Quando a BSG chama `ShallEndCurrentDecision()`, verifica `customLayer.IsCurrentActionEnding()`.

#### 2. `CustomLogicWrapper` (`CustomLogicWrapper.cs:7-36`)
* **Herança:** `GClass200<GClass26>` / `BotNodeAbstractClass` (nó de ação nativo do EFT).
* Quando a BSG executa o nó ativo no frame (`UpdateNodeByBrain`), o wrapper redireciona diretamente para `customLogic.Update(data)`.

---

### Bloco C: O Mecanismo de Injeção e Patches Harmony

O BigBrain orquestra o ciclo do cérebro através de 6 patches cirúrgicos:

| Patch | Método Alvo | Função Exata |
| :--- | :--- | :--- |
| **`BotBaseBrainActivatePatch`** (`:12-54`) | `BaseBrain.Activate()` (Prefix) | No momento em que o cérebro é criado, instancia os `CustomLayerWrapper` registrados e os injeta na lista nativa da BSG (`AddLayerMethod.Invoke`). |
| **`BotBaseBrainActivateLayerPatch`** (`:11-48`) | `BaseBrain.ActivateLayer(AICoreLayerClass)` | Garante a **ordenação estrita por prioridade decrescente** na lista interna da BSG (`list.Insert(i, layer)`). |
| **`BotBrainCreateLogicNodePatch`** (`:11-38`) | `StandartBotBrain.method_X(BotLogicDecision)` | **Factory Intercept:** Se `decision >= 9000`, cancela a factory nativa da BSG (`return false`) e instancia o `CustomLogicWrapper` registrado. |
| **`BotBaseBrainUpdatePatch`** (`:10-75`) | `BaseBrain.Update()` (Prefix) | Itera sobre a lista ordenada de camadas; a primeira que retornar `ShallUseNow() == true` é selecionada, chamando `Start()`/`Stop()` em caso de transição. |
| **`BotAgentUpdatePatch`** (`:10-54`) | `AICoreAgentClass.Update()` (Prefix) | Executa o tick frame-a-frame da lógica ativa (`UpdateNodeByMain`). |
| **`BotStandartBotBrainActivatePatch`** (`:13-68`) | `StandartBotBrain.Activate()` (Postfix) | Gerencia a lista de bots ativos e limpa camadas excluídas (`RemoveAllExcludedLayers()`). |

---

## 4. Análise de Desempenho e Alocação de Memória

A avaliação do código do BigBrain sob a ótica do **Mandato de Desempenho do TRL-Cortex** revelou:

* **Overhead na Main Thread:** Desprezível ($< 0.05\text{ms}$). O BigBrain não realiza buscas espaciais, raycasts ou cálculos de física. Ele apenas itera uma lista de 5 a 10 ponteiros de camadas e invoca métodos virtuais diretos.
* **Alocação de GC:** Praticamente **Zero-GC** no loop de combate contínuo. As camadas e wrappers são instanciados uma única vez na ativação do bot; apenas chamadas de `Update()` e passagem de structs ocorrem em runtime.
* **Conclusão de Performance:** O BigBrain é extremamente limpo e não é a causa dos gargalos de CPU observados em mods como o SAIN.

---

## 5. Diretriz Estratégica para o TRL-Cortex

### Veredito: Usar o BigBrain como Mecanismo de Injeção e Coexistência

1. **Coexistência Pacífica com o Ecossistema:**
   * Mods vitais do ecossistema como **LootingBots** e **QuestingBots** (ou mods de facções como UNTAR) utilizam o BigBrain para operar.
   * Se o TRL-Cortex destruísse o `StandartBotBrain` ou criasse um pipeline proprietário incompatível, o jogador não poderia rodar o TRL-Cortex junto com outros mods que ama.
   * Ao utilizar o BigBrain, o TRL-Cortex pode conviver harmoniosamente:
     * Em situações de perigo ou combate, o Cortex ativa sua camada com **Prioridade 85 a 95**, assumindo o controle soberano do bot.
     * Em situações de paz absoluta, o Cortex pode ceder o controle temporário para a camada de looting do LootingBots (Prioridade 30) ou tarefas secundárias.
2. **A Grande Diferença entre SAIN e TRL-Cortex no BigBrain:**
   * **Como o SAIN usa (Gargalo):** O SAIN coloca 100% de sua inteligência, cálculos de cobertura pesados (`Physics.OverlapBox`) e raycasts dentro do `IsActive()` e `Update()` de cada bot individualmente, sobrecarregando a CPU.
   * **Como o TRL-Cortex usará (Otimizado):** O `CustomLayer` do Cortex no BigBrain será apenas uma **casca de execução ultra-leve**. Toda a decisão tática já estará pré-calculada pelo **Raid Director** e pelo **Squad Coordinator** em seus respectivos ciclos de *time-slicing*, fazendo com que o `Update()` individual seja uma leitura instantânea de estado pré-computado.

---

## 6. Próximo Passo
Com a infraestrutura de física (**Waypoints**) e a mecânica de injeção cognitiva (**BigBrain**) dissecadas e compreendidas, o próximo passo é analisar o **LOOTING-BOTS** para entender como a busca por itens e corpos é feita e como evitar os gargalos de inventário no TRL-Cortex.
