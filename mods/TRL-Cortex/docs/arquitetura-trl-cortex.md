---
title: TRL-Cortex — Documento de Arquitetura e Design da IA
date: 2026-10-26
status: 🟢 Vivo
authors: Guilherme / AI Assistant
---

# TRL-Cortex — Documento de Arquitetura e Design da IA

## 1. Visão Geral e Filosofia do Projeto

O **TRL-Cortex** é um mod de inteligência artificial tática e governança centralizada projetado para o Escape From Tarkov (SPT 4.0 / EFT 0.16.9). 

> [!IMPORTANT]
> **O ALVO PRINCIPAL DO MOD: DESEMPENHO E ZERO-STUTTER**  
> O TRL-Cortex estabelece como dogma primordial de desenvolvimento que **a IA não pode degradar a fluidez do jogo ou a taxa de quadros (FPS)**. Toda funcionalidade tática é subordinada a um orçamento rigoroso de tempo de CPU na *Main Thread* ($\le 1.0\text{ms}$ por frame), operando sob política de **Zero-Allocation no Garbage Collector (Zero-GC)**, time-slicing intercalado e culling agressivo. Para detalhes normativos completos, consulte [`docs/diretrizes-de-desempenho-e-orcamento-cpu.md`](diretrizes-de-desempenho-e-orcamento-cpu.md).

O projeto nasce para resolver a dicotomia histórica entre **desempenho** e **inteligência tática** no Tarkov:
- Mods de IA tradicionais (como o SAIN) tornaram os bots mais ágeis ao custo de descentralizar todo o raciocínio em cada bot individualmente, gerando concorrência violenta pela *main thread* do Unity e cálculos espaciais redundantes.
- O jogo base (EFT vanilla) possui rotinas rígidas e síncronas que geram quedas severas de taxa de quadros (*stuttering*) à medida que dezenas de bots são instanciados em mapas densos como *Streets of Tarkov*.

A filosofia do **TRL-Cortex** adota o modelo consagrado da indústria de jogos táticos (*F.E.A.R.*, *Halo*, *Left 4 Dead*, *The Division*): **centralizar o planejamento tático e o compartilhamento de recursos espaciais, mantendo descentralizada apenas a execução mecânica e reflexa local**.

---

## 2. Diagnóstico Técnico dos Antecessores

A análise aprofundada realizada nas fontes descompiladas do EFT (`references/eft-decompiled`) e na árvore do SAIN (`mods/SAIN/modded-multithread`) revelou as seguintes causas raízes:

### 2.1 Limitações do EFT Vanilla (BSG)
1. **Monolito de Execução por Frame:** Em `BotOwner.UpdateManual()` (`EFT/BotOwner.cs:1021-1050`), cada bot ativo executa em série mais de 25 subsistemas síncronos todo frame (`LookSensor`, `SuppressShoot`, `Mover`, `AimingManager`, `DoorOpener`, `Medecine`, etc.).
2. **Grupo Passivo:** A classe `BotsGroup` (`BotsGroup.cs`) agrega membros, mas atua apenas como repositório de dados passivo com timers longos (2s a 5s). Não existe coordenação tática de avanço, cobertura mútua ou arbitragem de corredores.
3. **Navegação Pré-Compilada Rígida:** Dependência estrita de pontos fixos (`CustomNavigationPoint` via `CoverPointMaster`), incapaz de lidar com geometrias dinâmicas ou combates fluidos fora de coberturas assinaladas.

### 2.2 Gargalos Identificados no SAIN
1. **Varredura Redundante de Cobertura:** Em `CoverFinderComponent.cs:112-200`, **cada bot ativo roda uma coroutine a cada 100ms** executando `Physics.OverlapBoxNonAlloc` (raio de 35 metros) para escanear dezenas de colisores. Em um esquadrão de 4 bots no mesmo cômodo, todos executam os mesmos testes de física para os mesmos objetos.
2. **Decisão Descentralizada ("Pull-Based"):** Em `SquadDecisionClass.cs:23-45`, cada bot tenta "adivinhar" o que os colegas estão fazendo consultando suas listas. Não há um maestro atribuindo papéis.
3. **Falta de Culling Cônico Pré-Raycast:** Em `VisionRaycastJob.cs:255-272`, o agendamento em batch de visão (`RaycastCommand.ScheduleBatch`) agenda 3 raios por parte do corpo para qualquer inimigo no raio de alcance, **sem checagem prévia de cone de visão por produto escalar (dot product)**. Raios são disparados até para alvos que estão 180° atrás do bot.
4. **Coordenação Inacabada:** `ESquadRole.cs` (com os papéis `Assault`, `Support`, `Sniper`, `Leader`) e ações como `AssaultAction.cs` e `FlankAction.cs` são stubs vazios de 3 bytes na base do SAIN.

---

## 3. A Arquitetura Hierárquica em Três Camadas

Para eliminar cálculos redundantes sem criar gargalos de latência, o TRL-Cortex divide a carga computacional em 3 frequências distintas:

```
[ Camada 1: Raid Director & Global Blackboard ] (Baixa Frequência: 1 a 2 Hz)
           │
           │  • Governança e Orçamento de CPU (Time-Slicing)
           │  • Mapa de Calor / Influência Global
           │  • Agendamento em Lote de Raycasts de Visão (Unity Jobs)
           ▼
[ Camada 2: Squad Coordinator ]                (Média Frequência: 5 a 10 Hz)
           │
           │  • Atribuição de Papéis Táticos (Ponta, Flanco, Suporte, Retaguarda)
           │  • Cobertura Espacial Centralizada (Mapeamento de Sala/Zona 1x)
           │  • Arbitragem de Ações por Tokens (Portas, Granadas, Vértices)
           ▼
[ Camada 3: Bot Executor Local ]               (Alta Frequência: 30 a 60 Hz)
              • Reflexos Imediatos: Mira, Gatilho, Flinch, Recuo
              • Vetor de Navegação Local e Animação Mecânica
              • Sobrevivência Reativa: Desvio de Granada, Curar Sangramento
```

### 3.1 Camada 1: Raid Director & Global Blackboard (1 - 2 Hz)
* **Blackboard Espacial:** Registra a Última Posição Conhecida (LKP) das ameaças por setor/sala. Informações confirmadas por um bot de patrulha são registradas no grafo do grupo, eliminando raycasts cegos dos demais integrantes.
* **Orçamento Dinâmico de CPU (Time-Slicing):** Intercala a avaliação tática entre os esquadrões ao longo dos frames da Unity, mantendo o consumo de CPU completamente estável (sem quedas bruscas de FPS).

### 3.2 Camada 2: Squad Coordinator (5 - 10 Hz)
* **Mapeamento Compartilhado de Cobertura:** O esquadrão escaneia o ambiente uma única vez por sala ou corredor e distribui *CoverSlots* para os bots membros com base em suas armas e papéis.
* **Atribuição Ativa de Papéis (*Push-Based*):**
  * **Ponta / Assalto:** Equipado para CQB, assume o avanço prioritário.
  * **Flanqueador:** Recebe rota alternativa calculada para contornar o perigo.
  * **Fogo de Supressão / Suporte:** Fixa o inimigo na quina enquanto o flanco se move.
  * **Retaguarda / Segurança:** Protege as costas do grupo contra terceiros.

### 3.3 Camada 3: Bot Executor Local (30 - 60 Hz)
* O bot individual não gasta processamento avaliando estratégias complexas de raid. Ele apenas executa ordens mecânicas:
  * Deslocar-se para a coordenada $(X, Y, Z)$ mantendo a postura de combate;
  * Ajustar a mira no ângulo de perigo designado;
  * Disparar reflexamente quando houver confirmação de linha de visão limpa.

---

## 4. Governança e Arbitragem de Ações (Sistema de Tokens)

O maior causador de "burrice aparente" em bots (bots empilhados em portas, atirando nas costas uns dos outros ou jogando 4 granadas no mesmo segundo) é a falta de controle de recursos. O TRL-Cortex introduz **Tokens de Ação**:

| Tipo de Token | Regra de Arbitragem | Problema Resolvido |
|---|---|---|
| **`DoorBreachToken`** | Apenas 1 bot do grupo pode iniciar abertura/chute e travessia do marco da porta por vez; os outros aguardam em *Stack-Up* lateral. | Elimina o entupimento de portas e bots travados no NavMesh. |
| **`GrenadeToken`** | Apenas 1 integrante do esquadrão pode preparar e arremessar uma granada/flashbang em um intervalo de 4 segundos. | Evita a chuva irrealista de granadas simultâneas. |
| **`CornerPeekToken`** | Apenas 1 bot assume a linha de visada primária em um vértice de quina (*corner slice*); aliados mantêm distância de segurança e ângulo escalonado. | Evita fogo amigo nas costas e bots competindo pelo mesmo pixel de mira. |

---

## 5. O Mecanismo Anti-Wallhack e Consciência Espacial

Para garantir que a comunicação centralizada **nunca** resulte em bots mirando através de paredes de concreto, o sistema estabelece um desacoplamento estrito:

```
[Informação Tática Centralizada] ──> Define "Objetivo de Setor" (LKP Volumétrica)
                                               │
                                               ▼
                              [Filtro de Oclusão e Steering Local]
                                               │
                 ┌─────────────────────────────┴─────────────────────────────┐
                 ▼                                                           ▼
       Sem Linha de Visão Direta                                Linha de Visão Confirmada
• Mira aponta para o VETOR DE CAMINHO                     • Mira acopla no ALVO REAL
• Pre-aim na próxima porta ou quina                       • Disparo e rastreamento ativados
• NUNCA mira através do concreto sólido
```

### 5.1 Regras de Ouro Anti-Wallhack:
1. **Desacoplamento Alvo Tático vs. Vetor de Mira:** Saber que o jogador está em um prédio vizinho orienta a rota de aproximação do bot, mas a variável de rotação da arma (`WeaponAimDirection`) é estritamente proibida de apontar para coordenadas sem linha de visão direta desobstruída.
2. **LKP Volumétrica com Ruído:** Relatos passados pelo rádio nunca entregam coordenadas milimétricas de ossos; entregam um volume esférico (raio de 6m a 10m) que simula a imprecisão de uma fala humana: *"Inimigo no segundo andar da ala leste"*.
3. **Fatiamento Tático (*Corner Slicing*):** Ao abordar um acesso, o bot mira no **vértice da quina/porta** onde uma ameaça pode despontar, mantendo postura militar e revelando ângulos progressivamente, em vez de girar o cano acompanhando o jogador por trás da parede.

---

## 6. Organicidade e Comportamento Individual

Centralizar a estratégia não transforma os bots em uma "mente de colmeia robótica". A humanização é mantida através de:

1. **Latência Biológica Assimétrica:** Cada bot possui seu próprio tempo de reação visual distribuído em uma curva natural (ex: 180ms para veteranos, até 450ms para novatos/Scavs). Bots nunca começam a atirar no mesmo frame exato.
2. **Descompasso Temporal (*Jitter*):** Frequências de atualização individuais ligeiramente defasadas (`0.18s`, `0.24s`, `0.21s`) eliminam qualquer impressão de balé coreografado.
3. **Veto de Sobrevivência Local (*Instinct Override*):** Ordens do esquadrão são imediatamente suspensas se o bot sofrer perigo iminente (uma granada caindo a seus pés, sangramento arterial crítico ou pane na arma). O instinto biológico sempre prevalece sobre a tática.

---

## 7. Diferenciação de Arquétipos (PMC/Boss vs. Scav)

O modelo hierárquico permite alternar árvores de comportamento completamente distintas com base na facção e perfil do bot:

| Mecânica de Combate | PMCs e Chefes de Facção (Militar Profissional) | Scavs e Civis Armados (Sobrevivência Caótica) |
|---|---|---|
| **Progressão em Grupo** | Avanço alternado (*Bounding Overwatch*): um avança enquanto o outro cobre fixado. | Avanço afobado em massa ou dispersão descoordenada. |
| **Exploração CQB** | Fatiamento de cantos (*slicing the pie*), checagem de quinas e postura de armas prontas. | Olhar desatento, hesitação e verificação descoordenada de salas. |
| **Emprego de Utilitários** | Uso prévio e metódico de **Flashbangs** antes de limpar cômodos suspeitos; fumaça para travessia. | Granadas arremessadas de forma errática, no susto ou ao ser encurralado. |
| **Comportamento sob Dano** | Recuo tático em cobertura mútua para aplicar torniquete e kit cirúrgico. | Fuga desorganizada, gritaria e busca desesperada por abrigo para estancar sangramento. |
| **Linha de Visão e Tiro** | Comunicação de rádio instantânea entre esquadrão; foco em disparos controlados e recarga em cobertura. | Hesitação ao atirar, disparos em rajada desordenada e desespero se a arma travar. |

---

## 8. Engenharia de Performance e Otimizações de CPU

As metas técnicas de desempenho do TRL-Cortex sustentam-se em 4 pilares de engenharia:

1. **Unity C# Job System com Culling Cônico Pré-Raycast:**
   * Antes de incluir qualquer inimigo no buffer de raios de visão, realiza um teste rápido de produto escalar (`Vector3.Dot`) contra o vetor frontal da cabeça do bot.
   * Se o alvo estiver fora do cone de 110°, nenhum raio de física é agendado para aquele alvo, economizando até 60% dos raycasts de combate.
2. **Avaliação Espacial Centralizada de Cobertura:**
   * A detecção de colisores (`OverlapBox`) é feita uma única vez por sala/setor pelo Squad Coordinator. Os pontos válidos de cobertura são armazenados em um cache local e reservados pelos membros do grupo.
3. **Time-Slicing Inteligente de 3 Tiers (LOD):**
   * **Tier 0 (Combate / Próximo ao Jogador < 50m):** Atualização integral rápida (30 a 60 Hz).
   * **Tier 1 (Distância Média 50m - 150m):** Atualização tática espaçada (15 a 20 Hz).
   * **Tier 2 (Longe / Fora de Combate > 150m):** Atualização mínima em baixa cadência (5 a 8 Hz).
4. **Zero Alocação no Ciclo de Atualização (GC Hygiene):**
   * Proibição de uso de LINQ, instanciação de `List` temporária ou `foreach` em coleções não estruturadas dentro dos métodos de tick de combate. Uso estrito de buffers nativos reutilizáveis (`NativeArray`).

---

## 9. Roteiro de Backlog Sugerido

Para guiar o ciclo de desenvolvimento conforme o [WORKFLOW.md](../../WORKFLOW.md) do repositório:

1. `001-cortex-core-hierarchy`: Scaffolding da arquitetura em 3 camadas, BepInEx Plugin base e inicialização do `RaidDirectorComponent`.
2. `002-global-blackboard-lkp`: Implementação da memória compartilhada de ameaças por setor com dispersão de ruído (anti-wallhack).
3. `003-squad-coordinator-tokens`: Sistema de tokens de ação (`DoorBreachToken`, `GrenadeToken`, `CornerPeekToken`).
4. `004-centralized-cover-system`: Mapeamento centralizado de cobertura por zona/sala e reserva de slots de abrigo.
5. `005-cqb-pie-slicing-and-preaim`: Mecânica de fatiamento de cantos e pre-aim geométrico para avanço em ambientes fechados.
6. `006-tactical-flashbang-breach`: Rotina de arremesso prévio de flashbang antes de invadir cômodos suspeitos.
7. `007-archetype-pmc-vs-scav`: Separação estrita de comportamento militar (*bounding overwatch*) vs sobrevivência caótica.
