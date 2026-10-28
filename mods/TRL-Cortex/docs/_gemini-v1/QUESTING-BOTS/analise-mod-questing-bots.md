---
title: TRL-Cortex — Análise de Engenharia Reversa do Mod SPTQuestingBots e Comparativo com ORBIT
date: 2026-10-26
status: 🟢 Vivo
authors: [Saraiva, Antigravity]
---

# TRL-Cortex — Análise de Engenharia Reversa do Mod SPTQuestingBots e Comparativo com ORBIT

Este documento apresenta a análise técnica de engenharia reversa do mod **SPTQuestingBots** (v0.11.0, por DanW / dwesterwick) e estabelece o **comparativo técnico aprofundado entre SPTQuestingBots e ORBIT**, dois mods de macro-navegação que concorrem diretamente pelo controle dos bots fora de combate.

---

## 1. Visão Geral e Filosofia do SPTQuestingBots

O **SPTQuestingBots** foi concebido com uma premissa fundamental: fazer os bots de SPT se comportarem como **jogadores reais progredindo em suas tarefas de Escape From Tarkov**.

Em vez de vagar a esmo ou patrulhar pontos aleatórios de spawn, os bots recebem missões humanas reais dos traders (Prapor, Therapist, Skier, Peacekeeper, Mechanic, Ragman, Jaeger), viajam até os locais de missão, destrancam portas com chaves, deitam no chão para plantar itens (câmeras, sinalizadores MS2000), acionam disjuntores de energia e se posicionam em emboscadas ou pontos de tiro (sniping).

### Declaração Explícita de Incompatibilidade
No arquivo [`QuestingBotsPlugin.cs:20`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/QuestingBotsPlugin.cs#L20), o autor declara explicitamente:
```csharp
[BepInIncompatibility("com.chazut.orbit")]
```
Os dois mods são concorrentes diretos e mutuamente exclusivos. Ambos competem pela macro-navegação e pela tomada de decisão tática de deslocamento do bot fora de combate.

---

## 2. Arquitetura do Mod: Client e Server

O SPTQuestingBots opera em modelo híbrido Client-Server:

```
┌─────────────────────────────────────────────────────────────┐
│ SERVIDOR SPT (C# / DI - SPT 4.0)                           │
│   - QuestTemplatesRouter.cs: Rota /QuestingBots/GetAll...   │
│   - ZoneAndItemPositionsRouter.cs: Posições de triggers     │
│   - ModIntegrityTestingUtil.cs: Validação de consistência   │
└──────────────────────────────┬──────────────────────────────┘
                               │ HTTP JSON (no boot da raid)
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ CLIENT (BepInEx / DrakiaXYZ.BigBrain)                       │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ CAMADA 1: SleepingLayer (Prioridade 99)                 │ │
│ │   Congela IA para bots distantes (>200m)                │ │
│ └─────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ CAMADA 2: BotFollowerRegroupLayer (Prioridade 26)       │ │
│ │   Força seguidores atrasados a correr até o líder       │ │
│ └─────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ CAMADA 3: BotFollowerLayer (Prioridade 19)              │ │
│ │   Acompanha a escolta do líder da patrulha              │ │
│ └─────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ CAMADA 4: BotObjectiveLayer (Prioridade 18)             │ │
│ │   Executa tarefas, caminha para POIs e extrai           │ │
│ └─────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

---

## 3. Dissecção Técnica das Camadas no BigBrain

O QuestingBots injeta quatro camadas personalizadas no cérebro dos bots via BigBrain ([`BrainLayerPrioritiesConfig.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/Helpers/BrainLayerPrioritiesConfig.cs)):

### 3.1 `SleepingLayer` (Prioridade 99 — Ultra-Alta)
* **Objetivo:** Implementar um sistema de *AI Limiting / LOD* para poupar CPU. Se um bot está muito longe de qualquer jogador humano, ele entra em modo "adormecido".
* **Código Chave:** [`SleepingLayer.cs:81-91`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/BotLogic/Sleep/SleepingLayer.cs#L81-L91)
* **Ação Executada:** `SleepingAction.cs`, que suspende a atualização de patrulha e congela as árvores decisórias.
* **⚠️ Gargalo Severo de Desempenho Identificado:**
  O método `IsActive()` roda a cada 250ms por bot e executa filtros LINQ pesados:
  ```csharp
  IEnumerable<Player> allPlayers = Singleton<GameWorld>.Instance.AllAlivePlayersList.Where(p => !p.IsAI);
  if (allPlayers.Any(p => Vector3.Distance(BotOwner.Position, p.Position) < distanceFromHumans))
  ```
  Isso aloca iteradores `WhereEnumerableIterator` e delegados de fechamento (closures) no Heap C# dezenas de vezes por segundo, provocando **picos periódicos de Garbage Collection (GC Stutter)** durante a raid.

### 3.2 `BotFollowerRegroupLayer` (Prioridade 26) e `BotFollowerLayer` (Prioridade 19)
* **Objetivo:** Manter a integridade de squads e patrulhas com líderes e seguidores.
* Se a distância do seguidor até o líder ultrapassar o limite, a camada de regroup (prioridade 26) sobrepõe as demais tarefas e força um sprint imediato até a formação.

### 3.3 `BotObjectiveLayer` (Prioridade 18)
* **Objetivo:** Conduzir o bot pelas etapas de suas missões ativas.
* **Código Chave:** [`BotObjectiveLayer.cs:80-174`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/BotLogic/Objective/BotObjectiveLayer.cs#L80-L174)
* O método `trySetNextAction()` avalia o `CurrentQuestAction` e comuta dinamicamente entre as ações físicas especializadas.

---

## 4. O Catálogo de Ações Físicas Realistas

Ao contrário de outros mods que apenas movem o bot até uma coordenada e o deixam em pé esperando, o QuestingBots simula o comportamento corporal completo do operador:

### 4.1 Deitar para Plantar (`PlantItemAction.cs`)
* **Código Chave:** [`PlantItemAction.cs:14`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/BotLogic/Objective/PlantItemAction.cs#L14)
  ```csharp
  SetBaseAction(BotActionNodesClass.CreateNode(BotLogicDecision.lay, BotOwner));
  ```
* **Comportamento:** Ao chegar na zona do objetivo (ex: colocar câmera no corredor da Factory ou sinalizador no caminhão em Customs), o bot força a pose deitada (`Prone`/`lay`).
* **Vigilância de Retaguarda:** Em [`PlantItemAction.cs:43`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/BotLogic/Objective/PlantItemAction.cs#L43), invoca `TryLookToLastCorner()`. Enquanto deitado plantando, o bot mira em direção à quina ou porta de onde ele veio, protegendo as próprias costas contra surpresas.

### 4.2 Destrancar Portas com Chaves (`UnlockDoorAction.cs`)
* **Código Chave:** [`UnlockDoorAction.cs:20-60`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/BotLogic/Objective/UnlockDoorAction.cs#L20-L60)
* Interage com o `WorldInteractiveObject` da porta. Se a porta de missão estiver trancada, o bot executa a animação de chave (`KeyInteraction`), destranca o recinto e abre caminho para ele e seus companheiros.

### 4.3 Acionamento de Interruptores (`ToggleSwitchAction.cs`)
* **Código Chave:** [`ToggleSwitchAction.cs:15-45`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/BotLogic/Objective/ToggleSwitchAction.cs#L15-L45)
* Move o bot até alavancas de eletricidade reais do mapa (ZB-013 em Customs, disjuntores da Reserva para abrir o bunker D-2, alavancas do Labs) e comuta o estado do switch.

### 4.4 Emboscada Tática e Supressão de Audição (`AmbushAction.cs`)
* **Código Chave:** [`AmbushAction.cs:99-105`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPTQuestingBots/original/Client/BotLogic/Objective/AmbushAction.cs#L99-L105)
* O bot se posiciona em uma quina ou cobertura e assume pose de espera silenciosa.
* **Truque Anticonflito com o SAIN:** O código desativa temporariamente o sensor de audição do bot (`TrySetIgnoreHearing`). Isso impede que o SAIN assuma o bot a qualquer barulho de passos a 60 metros de distância, garantindo que o bot mantenha a tocaia ("mocado") até o alvo passar bem na sua frente!

---

## 5. Comparativo Direto: SPTQuestingBots vs ORBIT

A tabela abaixo disseca as diferenças de paradigma e mecânica entre os dois mods concorrentes:

| Critério de Comparação | SPTQuestingBots (v0.11.0) | ORBIT (v0.x) |
| :--- | :--- | :--- |
| **Filosofia Central** | **Simulação Humana de Missões:** Foca em fazer o bot cumprir objetivos específicos dos traders como se fosse um player progredindo no jogo. | **Simulação Orgânica de Tráfego:** Foca em fluxo contínuo de mapa, circulação natural e densidade viva de PMCs pelo cenário. |
| **Fonte dos Objetivos / POIs** | Base oficial do servidor SPT (`quests.json`) via rotas HTTP + mapeamento manual procedural em JSON. | Varredura em tempo de execução dos Colliders da cena Unity (`TriggerWithId`, containers, caixas). |
| **Camada no BigBrain** | **4 Camadas Ativas:**<br>• Sleeping (99)<br>• Regroup (26)<br>• Follower (19)<br>• Objective (18) | **1 Camada Interruptora (Prioridade 19):**<br>Usa `IdleAction` vazia para desarmar o cérebro nativo e rodar sistemas próprios fora do BigBrain. |
| **Mecânica de Navegação** | Utiliza o **`Mover` nativo da BSG** com caminhos ponto-a-ponto da NavMesh. Sujeito a travamentos e movimentação robótica. | **Desacopla o `Mover` da BSG:** Utiliza cinemática customizada com suavização de aceleração, curvas de velocidade e rally de squad. |
| **Estrutura Espacial** | Listas lineares de waypoints calculados por distância euclidiana (`Vector3.Distance`). | **Grid Celular 2D (`Cell[,]`) + Campos Vetoriais:** Advecção de relevo e Convergência de players reais a cada 30 segundos. |
| **Ações Físicas nos Objetivos** | **Excepcional:** Deita no chão para plantar (`lay`), destranca portas com chaves, aciona alavancas de luz/exfil, embosca em quinas. | **Rudimentar:** O bot chega na coordenada e simplesmente fica em guarda estática em pé (`guard wait`) até o timer zerar. |
| **Comportamento em Combate** | Cede para a camada de combate do SAIN (Prioridade 20). | Cede para a camada de combate do SAIN e impõe **janela de espera de 15 segundos** pós-tiroteio. |
| **Impacto na CPU e Stutter** | ⚠️ **Alto Risco de Stutter:** O `SleepingLayer` e a fábrica de tarefas usam LINQ com geração contínua de lixo para o Garbage Collector. Loop síncrono com `Stopwatch` na seleção de quests. | 🟡 **Moderado:** Desacopla o tickrate de bots distantes (`DegradedTickrateEnabled`), mas sofre com varredura de raycast para checar corpos em células. |
| **Gerenciamento de Spawns** | Possui gerador próprio embutido de PMCs e Scavs (`PMCGenerator`, `PScavGenerator`). | Não gera bots; governa apenas os bots já instanciados pelo jogo/Donuts. |

---

## 6. Diagnóstico Técnico de Conflito: Por que Não Funcionam Juntos?

1. **Guerra de Prioridades no BigBrain:**
   * A camada principal do QuestingBots (`BotObjectiveLayer`) opera em prioridade **18**.
   * A camada do ORBIT (`OrbitBrainLayer`) opera em prioridade **19**.
   * Como o BigBrain executa apenas a camada de maior prioridade ativa, o ORBIT atropela completamente o QuestingBots e nunca permite que a camada de missões (18) execute.
2. **Controle Mutuamente Exclusivo do `Mover`:**
   * O QuestingBots precisa do `BotOwner.Mover` e `BotOwner.PatrollingData` nativos para conduzir o bot até as portas e zonas de plantio.
   * O ORBIT desativa explicitamente as chamadas nativas do `Mover` para assumir o controle cinemático através do seu próprio `MovementSystem`. Dois pilotos tentando segurar o mesmo volante geram congelamento do bot ou teletransporte anômalo.

---

## 7. Como o TRL-Cortex Vai Superar Ambos (A Solução Definitiva)

O **TRL-Cortex** não precisa escolher entre a fluidez orgânica do ORBIT e o realismo humano do QuestingBots. Ele unifica o que há de melhor em ambos, eliminando as fraquezas de desempenho:

```
┌────────────────────────────────────────────────────────────────────────┐
│                        ARQUITETURA TRL-CORTEX                          │
├────────────────────────────────────────────────────────────────────────┤
│ 1. NAVEGAÇÃO ESPACIAL ESTILO ORBIT (Zero Allocations)                  │
│    - Grid celular 2D e campos vetoriais de convergência orgânica.      │
│    - Controle cinemático suave, sem solavancos do Mover BSG.           │
│    - Estruturas de dados pré-alocadas (sem LINQ, sem GC Stutter).      │
├────────────────────────────────────────────────────────────────────────┤
│ 2. CORPUS DE AÇÕES FÍSICAS ESTILO QUESTINGBOTS                         │
│    - Poses táticas reais: deitar para plantar itens (Prone).           │
│    - Interação inteligente com portas trancadas e chaves.              │
│    - Acionamento autônomo de interruptores (ZB-013, D-2).              │
│    - Tocaia em quinas com supressão temporária de audição para         │
│      emboscadas perfeitas sem que o SAIN quebre a posição.             │
├────────────────────────────────────────────────────────────────────────┤
│ 3. COORDENAÇÃO DE COMBATE E TÁTICA DE MATILHA (Autônomo)               │
│    - IA de emboscada coordenada com bots isca e atiradores de flanco.  │
│    - Sistema de LOD e adormecimento por anéis radiais baseado em       │
│      distância quadrada (`sqrMagnitude`), sem loops de alocação heap. │
└────────────────────────────────────────────────────────────────────────┘
```

### Síntese de Decisão Arquitetural para o TRL-Cortex
1. **Zero LINQ no Game Loop:** Todo cálculo de distância usa `sqrMagnitude` em arrays estáticos ou `NativeArray`/unmanaged structs, garantindo 0 bytes de alocação de Heap por frame.
2. **Camadas Coesas:** Uma única máquina de estados centralizada no Cortex governa tanto o tráfego espacial quanto as micro-ações táticas, evitando brigas de prioridade no BigBrain.
3. **Imersão Total:** Bots que parecem veteranos jogando Tarkov: se movimentam fluidamente, cumprem tarefas, destrancam portas, plantam deitados vigiando a retaguarda e montam emboscadas reais em pontos de interesse.
