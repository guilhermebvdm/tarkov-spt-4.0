---
title: TRL-Cortex — Análise de Engenharia Reversa do Mod ORBIT
date: 2026-10-26
status: 🟢 Vivo
authors: [Saraiva, Antigravity]
---

# TRL-Cortex — Análise de Engenharia Reversa do Mod ORBIT

Este documento apresenta a análise técnica de engenharia reversa do mod **ORBIT** (`mods/ORBIT/modded/Orbit/`), dissecando sua arquitetura, sistemas espaciais, despacho de objetivos e sua relação com o ecossistema de bots do SPT.

---

## 1. Visão Geral e Filosofia do ORBIT

O ORBIT é um mod projetado para resolver a **macro-navegação e a vivacidade de raid** dos bots fora de combate. 

Antes do ORBIT, bots de SPT ou patrulhavam pontos rígidos estáticos (EFT vanilla) ou vagavam de forma errática e sem propósito definido. O ORBIT introduziu o conceito de **tráfego orientado a objetivos simulados**:
* Os bots recebem listas de **Objetivos Principais** (`MainObjectives`: Quests, Caça/PvP em zonas quentes, e Looting de alto valor).
* O mapa é dividido em uma malha celular 2D (`Cell[,]`) governada por **Campos de Força Vetoriais** (Advecção de mapa + Convergência de players).
* O mod opera em **Prioridade 19 no BigBrain**, posicionado estrategicamente logo abaixo da camada de combate do SAIN (Prioridade 20).

---

## 2. Estrutura Modular em 4 Blocos

O ORBIT é estruturado em quatro blocos arquiteturais claros:

```
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 1: INTEGRAÇÃO E GATILHO DE DECISÃO                    │
│   - OrbitBrainLayer.cs: Prioridade 19 no BigBrain           │
│   - IdleAction: Ação No-Op (desliga o cérebro vanilla)      │
│   - OnLayerChangedTo: Desativa Mover BSG e cede para o SAIN │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 2: ENTIDADES E COORDENAÇÃO DE GRUPO                   │
│   - Agent.cs: Componentes por bot (Movement, Look, Stuck)   │
│   - Squad.cs: Objetivos de esquadrão, blacklists e cooldowns│
│   - MainObjective.cs: Estrutura de tarefas (Quest, Kills...)│
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 3: SISTEMA ESPACIAL E NAVEGAÇÃO                       │
│   - WaypointSystem.cs: Grid celular 2D, advecção e claims   │
│   - WaypointGatherer.cs: Varredura de triggers no boot      │
│   - MovementSystem.cs: Controle cinemático desacoplado      │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 4: ESTRATÉGIAS E AÇÕES DE TAREFA                      │
│   - GotoObjectiveStrategy.cs: Maestro de despacho e rally   │
│   - Actions: GotoObjective, LootContainer, Guard, Extract   │
│   - MainObjectiveBuilder.cs: Sorteio ponderado com o SAIN   │
└─────────────────────────────────────────────────────────────┘
```

---

## 3. Dissecção Técnica dos Módulos

### 3.1 Bloco 1: A Camada de BigBrain (`OrbitBrainLayer.cs`)
* **Herança:** `CustomLayer` (registrado com Prioridade 19 via BigBrain).
* **A Estratégia da Ação Nula (`IdleAction`, `:19-24`):**
  * O método `GetNextAction()` retorna sempre `IdleAction`, cujo `Update()` é totalmente vazio.
  * **Pulo do Gato:** O ORBIT não usa a esteira do BigBrain para executar ações frame-a-frame. Ele usa a camada apenas como um **interruptor**. Ao estar ativo, cala o cérebro da BSG e transfere a execução para seus próprios sistemas centralizados (`MovementSystem`, `LookSystem`).
* **Coexistência com o SAIN (`:170-200`):**
  * No evento `OnLayerChangedTo`, se a camada ativa for `"SAIN : Combat Layer"`, o ORBIT recua imediatamente e para de mover o bot.
  * Quando o combate do SAIN encerra, o ORBIT aplica uma janela de resfriamento de **15 segundos** (`timeSinceSainCombatEnded < 15f`) antes de reassumir o bot (`IsActive() == true`), evitando que o bot saia correndo no meio de curas ou barulhos residuais.

### 3.2 Bloco 2: Entidades (`Agent.cs` e `Squad.cs`)
* **`Agent.cs:16-110`:**
  * Envelopa o `BotOwner` e o `Player`, mantendo em cache os componentes `Movement`, `Stuck`, `Look`, `Objective` e `Guard`.
  * **Watchdogs Individuais de Travamento:**
    * `LastFailedPoiId` e `ConsecutiveSamePoiFailures`: Se o bot falha 3 vezes em chegar ao mesmo POI, adiciona à lista negra pessoal.
    * `LoSBlockedPoiId`: Detecta quando o bot está dentro do raio do objetivo, mas existe uma parede física entre ele e o alvo (ex: waypoints dentro de paredes).
* **`Squad.cs:14-110`:**
  * **Caches Coletivos de Despacho:**
    * `CompletedPoiIds`: Lista negra permanente de POIs já cumpridos pelo esquadrão.
    * `LootCellCooldowns`: Impõe cooldown de 10 minutos após um squad de PMCs limpar uma célula de loot, forçando-os a viajar pelo mapa.
    * `CellFloorAssignments`: Armazena o andar atual comprometido pelo squad, evitando o efeito "ioiô" em prédios verticais (Dorms/Resort).
    * `ExtractRequested`: Flag acionada quando o valor total de loot ou o tempo de raid atinge o limite crítico.

### 3.3 Bloco 3: O Sistema Espacial (`WaypointSystem.cs`)
* **Grid Celular 2D (`Cell[,] _cells`, `:39-44`):**
  * O mapa é discretizado em uma matriz de células 2D. Cada célula possui sua lista de waypoints, contagem de corpos e nível de congestionamento.
* **Dinâmica de Fluidos / Campos Vetoriais (`:51-63`):**
  * `_advectionField`: Campo vetorial pré-configurado que guia o fluxo natural dos bots (ex: descendo das montanhas para a vila em Lighthouse).
  * `_convergenceField`: Campo vetorial que converge suavemente os bots para áreas de atividade de jogadores reais a cada 30 segundos, sem permitir mira direta (*player-blind*).
* **Cache de Acessibilidade NavMesh (`:85-91`):**
  * **Cache Positivo Global (`_pathReachable`):** Se qualquer bot conseguiu chegar ao waypoint, o ponto é marcado como acessível para todos os outros bots da raid.
  * **Cache Negativo por Squad (`_squadUnreachable`):** Se o bot falhou em alcançar, a marcação é gravada apenas para aquele squad, impedindo que um bot preso em um fragmento quebre a rota dos demais.
* **Reserva de Waypoint (`_claims`, `:74`):**
  * Impede que dois bots corram para abrir a mesma caixa de madeira simultaneamente.

### 3.4 Bloco 4: Estratégias de Missão (`GotoObjectiveStrategy.cs`)
* **Squad Rally / Combat Caller (`:171-197`):**
  * Quando um membro do squad é alvejado, ele se torna o `CombatCaller`.
  * O squad gera um waypoint virtual na posição dele e converge todos os companheiros para prestar apoio.
  * Para economizar CPU, o waypoint de suporte só é recalculado se o aliado mover-se mais de 8 metros (`sqrMagnitude > 64f`).
* **Interrupção Oportunista de Corpos (`:226-250`):**
  * Se um bot passa próximo a um cadáver não saqueado, interrompe a marcha principal temporariamente, vasculha o corpo e retoma a rota original depois.

---

## 4. Pontos Fortes vs. Limitações Críticas do ORBIT

| Aspecto | O que o ORBIT faz com maestria | Onde o ORBIT deixa a desejar |
| :--- | :--- | :--- |
| **Tráfego no Mapa** | Campos de força e advecção geram movimentação crível de trânsito. | Roda apenas em marcha de paz; não opera em combate. |
| **Controle Cinemático** | Movimentação fluida fora de combate desacoplada do motor rígido da BSG. | Não possui animações e posturas de CQB militar. |
| **Cooperação de Grupo** | Rally de esquadrão quando um membro entra em combate. | No momento em que o combate começa, o squad perde a formação e vira bots isolados do SAIN. |
| **Acoplamento** | Compatibilidade nativa com as personalidades do SAIN. | Dependência excessiva das classes do SAIN (`SainCombatLayerName`). |

---

## 5. Como o TRL-Cortex vai Superar o ORBIT

O ORBIT é um excelente despachante de trânsito em paz, mas sofre da divisão fragmentada: **o ORBIT cuida do trânsito, e o SAIN cuida do combate**. Essa divisão gera conflitos de estado, reações tardias e desperdício duplo de CPU.

O **TRL-Cortex** adota as melhores ideias do ORBIT e as funde diretamente com sua Doutrina Tática Militar:

1. **Fusão em 3 Camadas Unificadas:**
   * O **Raid Director** do Cortex absorve o conceito de **Grid Celular e Triggers de Quest** do ORBIT, orquestrando as rotas de infiltração, missões e extração com zero alocação no GC.
   * O **Squad Coordinator** não abandona o esquadrão quando o tiroteio começa: a mesma entidade que conduziu o squad até a sala da quest assume a transição imediata para a **Célula de Assalto / Segurança de Retaguarda** e fatiamento CQB.
2. **Eliminação do SAIN como Muleta de Combate:**
   * O TRL-Cortex é auto-suficiente: possui sua própria camada militar em alta frequência (30-60 Hz), não precisando esperar 15 segundos para reassumir o controle após um combate.
3. **Micro-Comportamento Físico Humano na Missão:**
   * Enquanto no ORBIT o bot fica em pé no collider esperando o timer de guarda expirar, no TRL-Cortex o bot agacha, simula colocar o marcador MS2000, vasculha mesas e fecha portas de quina (*Ratting* e *Overwatch*).

---

## 6. Próximo Passo
Com a infraestrutura de navegação física (**Waypoints**), o barramento de injeção cognitiva (**BigBrain**) e o despachante de objetivos em paz (**ORBIT**) plenamente estudados, o próximo bloco é a análise do **LOOTING-BOTS** para investigar a varredura e manipulação de inventário de Tarkov.
