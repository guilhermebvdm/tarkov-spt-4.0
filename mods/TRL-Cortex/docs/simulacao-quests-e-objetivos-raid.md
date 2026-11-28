---
title: TRL-Cortex — Simulação de Quests, Objetivos de Raid e Fluxo de PMCs
date: 2026-10-26
status: 🟢 Vivo
authors: [Saraiva, Antigravity]
---

# TRL-Cortex — Simulação de Quests, Objetivos de Raid e Fluxo de PMCs

Este documento detalha o sistema de **Simulação de Quests, Ciclo de Objetivos de Raid e Dinâmica de Trânsito de PMCs** do TRL-Cortex.

Em servidores SPT (Single Player Tarkov), o maior fator de quebra de imersão é a presença de bots sem propósito: ou vagando em círculos aleatórios como patrulhas zumbis, ou correndo cegamente na direção do jogador humano. No jogo online ao vivo (Live EFT), jogadores reais entram no mapa com objetivos claros: visitar locais de tarefas (*quests*), pegar pastas de documentos, plantar marcadores MS2000, destrancar salas com chaves específicas, farmar locais de alto loot e, finalmente, marchar até a extração viva.

O TRL-Cortex recria com precisão essa ecologia de raid através da cooperação de suas 3 camadas de inteligência.

---

## 1. Benchmarking: Como Outros Mods Fazem (ORBIT e QuestingBots)

Para projetar uma arquitetura superior, analisamos a engenharia reversa do código-fonte do mod **ORBIT** (`mods/ORBIT/modded/Orbit/`) e referências do ecossistema SPT:

### 1.1 A Abordagem do ORBIT
No ORBIT, a identificação dos pontos de interesse de quest é realizada por scraping direto na cena do Unity durante o carregamento da raid (`WaypointGatherer.cs:33-59`):

```csharp
// Extraído de Orbit/Navigation/WaypointGatherer.cs:33-59
foreach (var trigger in Object.FindObjectsOfType<TriggerWithId>())
{
    if (trigger.transform == null) continue;
    var position = trigger.transform.position;
    var maxNavDist = 2f;
    var triggerCollider = trigger.GetComponent<Collider>();
    if (triggerCollider != null)
    {
        var bounds = triggerCollider.bounds;
        position = bounds.center;
        if (bounds.extents.y > 1.5f)
            position.y = bounds.min.y + 0.75f; // Snap ao piso navegável
        if (bounds.size.sqrMagnitude > 100f) maxNavDist = 10f;
    }
    ValidateAndAddWaypoint(collection, WaypointCategory.Quest, trigger.name, position, maxNavDist);
}
```

* **Geração de Objetivos (`MainObjectiveBuilder.cs:115-177`)**: Sorteia ponderações entre `Quest`, `Kills` e `LootValue` para PMCs e PlayerScavs.
* **Teste de Alcance (`NavMesh.CalculatePath`)**: Valida se o trigger sorteado é alcançável a partir do spawn do bot para não enviar a IA a áreas inacessíveis.
* **Execução e Espera (`GotoObjectiveStrategy.cs:331-332`)**: O bot viaja até o trigger e executa um timer de guarda (*guard wait*). Ao alcançar, marca o trigger como concluído e, após terminar as tarefas da lista, altera o estado do squad para `ExtractRequested = true`.

### 1.2 Limitações das Implementações Atuais
1. **Falta de Tática de Esquadrão na Quest**: Quando um esquadrão chega na sala de quest, os bots empilham-se todos no mesmo ponto ou ficam vagando sem rumo ao redor. Não há distribuição militar de papéis (quem opera a quest vs. quem vigia o corredor).
2. **Ausência de Micro-Comportamentos Visuais**: No ORBIT, o bot apenas fica em pé no collider esperando o cronômetro zerar. Não há agachamento, inspeção de prateleiras, animação simulada de plantio de sinalizador (*beacon*), nem conferência de munição.
3. **Inexistência de Emboscadas Deliberadas em Quests (*Quest Camping*)**: Em EFT Live, um dos comportamentos humanos mais comuns é montar campana em áreas de quest conhecidas (ex: caminhão do Pocket Watch, quarto 206 de Dorms, Tarcone Office) para abater quem tentar concluir o objetivo. Os bots atuais não fazem isso intencionalmente.

### 1.3 Decisão de Engenharia: Lista Real de Quests vs Simulação Inteligente
Uma dúvida comum de projeto é: *o bot deve carregar a lista de 300 quests reais do banco da BSG (como faz o QuestingBots) ou devemos simular?*

* **A Abordagem de Lista Real (QuestingBots):** Baixa via HTTP os templates de quests do servidor uma vez, na carga da raid, lê nível e quest anterior, e soma 751 quests escritas à mão. A escolha roda inteira no frame em que o bot pede, com LINQ, e um laço pode repetir a busca por até 250 ms quando não há quest possível. **Impacto:** picos na escolha, não medidos (correção de 2026-11-06, [Q04](QUESTING-BOTS/Q04-quests-modelo-construcao.md) §7).
* **A Ilusão de Gameplay:** O jogador humano **nunca** tem acesso ao menu de tarefas de um bot inimigo. O jogador avalia o realismo do bot exclusivamente através de **sinais visuais e sonoros no mundo**: se o bot viajou até a sala certa, se destrancou a porta com a chave, se deitou para plantar o marcador, se vigiou as costas e se o esquadrão cobriu os corredores.
* **A Solução TRL-Cortex (Simulação Inteligente por Hotspots):** Criamos um catálogo leve e pré-compilado de **Hotspots Semânticos por Mapa** (15 a 25 POIs chave por cenário salvos em structs estáticas). O sorteio deve ser quase instantâneo, com **meta** de zero alocação no GC (meta sem medição), entregando 100% da imersão visual e corporal do QuestingBots sem nenhuma penalidade de desempenho.

---

## 2. Arquitetura TRL-Cortex para Quests e Objetivos

O TRL-Cortex organiza a simulação de quests e ciclo de raid nas 3 camadas fundamentais do mod:

```
┌─────────────────────────────────────────────────────────────┐
│ 1. RAID DIRECTOR (Blackboard Global)                        │
│    - Mapeamento estático de TriggerWithId (zero alocação)   │
│    - Matriz de Chokepoints e Quests de Alta Fricção         │
│    - Orquestração de Convergência Temporal de Rotas (PvP)   │
└──────────────────────────────┬──────────────────────────────┘
                               │ Atribui Ciclo de Missão
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 2. SQUAD COORDINATOR (Coordenação Tática de Missão)         │
│    - Designação: 1 Operador de Quest + N Sentinelas         │
│    - Estabelecimento de Perímetro e Overwatch               │
│    - Decisão Tática: "Concluir Quest" vs "Fazer Campana"    │
└──────────────────────────────┬──────────────────────────────┘
                               │ Instruções Específicas
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 3. BOT EXECUTOR (Microcomportamento Humano)                 │
│    - Poses de Interação: Agachar, Investigar Mesas/Carros   │
│    - Cronômetro de Plantio Falso (10-30s com interrupção)   │
│    - Som de Destrancar Chave (Lockpicking/Key Simulation)   │
│    - Transição Orgânica para Rota de Extração (Exfil)       │
└─────────────────────────────────────────────────────────────┘
```

---

## 3. Camada 1: Raid Director & Ciclo de Vida da Raid

### 3.1 Coleta e Indexação de Zonas de Quest
No momento em que a cena do mapa é carregada (`OnRaidStarted`), o Raid Director executa uma varredura única (sem custo contínuo de CPU):
* **Triggers de Quest (`TriggerWithId`)**: Indexa todos os colliders de objetivos e calcula a coordenada projetada no solo (`bounds.min.y + 0.75f`).
* **Itens de Quest do EFT (`LootItem.Item.QuestItem`)**: Detecta itens fixos de tarefas (pastas 0052, documentos, caixas de amostras).
* **Portas Trancadas de Missão (`WorldInteractiveObject` com `KeyId`)**: Mapeia as portas que dão acesso às quests clássicas (Dorms 114, 206, 214, 303; Cottage Key; Sanatorium East/West rooms).

### 3.2 A Escolha de Rota: Vetor de Travessia Macro vs Proximidade do Bot/Player
A seleção de rota para os bots de quest e loot segue a política de **Travessia Orgânica de Cenário**:

* **Por que NÃO escolher apenas perto do Bot?** Se os objetivos forem restritos a um raio curto (ex: 50m do spawn), os bots nunca cruzam o mapa, ficando confinados em suas bolhas de nascimento. O cenário parecerá deserto e desconectado.
* **Por que NÃO escolher na posição do Jogador Humano?** Isso cria o efeito "radar/aimbot de zumbi", onde todos os bots convergem milagrosamente para a cabeça do jogador, arruinando a imersão e gerando a sensação óbvia de trapaça da IA.
* **A Regra de Ouro da Rota Macro (Vetor Atravessador):**
  Assim como um jogador real que spawna na Big Pipe (Customs) com objetivo no Dormitórios e extração na ZB-1011, o esquadrão de bots recebe um vetor de travessia completo:
  $$\text{Spawn (Periferia)} \longrightarrow \text{POI Intermediário} \longrightarrow \text{Hotspot Principal (Zona Quente)} \longrightarrow \text{Exfil Oposto}$$
  A convergência com o jogador humano ocorre de forma **indireta e natural**: ambos são atraídos para os mesmos Hotspots clássicos do mapa (Dorms, Resort, D-2, Serraria) ou por sons de disparos recentes (atração acústica num raio de 200m).

### 3.3 Estrutura de Dados dos Hotspots Semânticos (`QuestHotspot`)
Para garantir alocação zero no Heap e execução instantânea $O(1)$, os pontos são representados por structs compactas de memória contígua:

```csharp
public struct QuestHotspot
{
    public Vector3 Position;              // Coordenada do objetivo no solo
    public EHotspotType Type;             // PlantItem, SearchItem, UnlockDoor, ToggleSwitch, Ambush
    public float ActionDuration;          // Tempo de simulação da barra de progresso (10 a 25s)
    public byte Stance;                   // 0 = Prone (deitar), 1 = Crouch (agachar)
    public bool WatchBackCorner;          // Se deve vigiar as próprias costas
    public short RequiredKeyId;           // ID da chave caso exija destrancar porta
}
```

### 3.4 O Ciclo de Vida do PMC (*Raid Lifecycle*)
Cada PMC (solo ou líder de squad) recebe um plano de raid coerente com sua facção e traço de personalidade:

| Fase | Duração | Ação Primária | Comportamento do Bot |
| :--- | :--- | :--- | :--- |
| **Fase 1: Infiltração** | 0 – 3 min | Deslocamento Inicial | Sai do spawn em postura cautelosa, evitando descampados imediatos. |
| **Fase 2: Objetivo Primário** | 3 – 12 min | Visita à Quest Principal | Marcha direta para o trigger de quest sorteado (ex: Pocket Watch em Customs). |
| **Fase 3: Oportunismo** | 12 – 22 min | Looting & Caça a Scavs | Deslocamento secundário para áreas de contêineres/loot ou áreas de tiroteio. |
| **Fase 4: Objetivo Secundário / Quest 2** | 22 – 32 min | Tarefa Opcional ou PvP | Segunda quest ou patrulha agressiva em hotspot. |
| **Fase 5: Exfiltração** | Restante da Raid | Marcha de Extração | Navega até o ponto de extração válido (`ExfiltrationPoint`). |

### 3.5 Convergência Temporal de Esquadrões (Geração de Fricção PvP)
Para evitar que o jogador humano ande em um mapa vazio onde os bots nunca se encontram:
* O Raid Director calcula as rotas e **gera colisões intencionais de horário**: se o Squad A (BEAR) e o Squad B (USEC) estão no mapa, o Diretor agenda a chegada de ambos em uma mesma zona de quest (ex: dormitórios ou serraria) com uma diferença de **45 a 90 segundos**.
* O resultado é uma batalha orgânica entre esquadrões de bots que o jogador humano pode ouvir à distância, interceptar ou encontrar os rastros de sangue e corpos ao chegar.

---

## 4. Camada 2: Squad Coordinator na Área de Quest

Quando o esquadrão chega nas proximidades do ponto de quest (raio de 25m), o Squad Coordinator assume o controle e executa um dos dois protocolos:

### 4.1 Protocolo A: Operação de Segurança e Execução da Quest (Sentinela em Cobertura com Lean)

Ficar parado no centro de um corredor aberto (*Fatal Funnel*) é suicídio balístico e amadorismo. No TRL-Cortex, os sentinelas operam sob rigorosa **doutrina militar de abrigo e inclinação tática (Lean / Tilt com teclas Q e E)**:

```
          [ CORREDOR / LINHA DE TIRO ]
    ───────────────────────────────────────────┐
       Sentinela 1 (Abrigado no Batente)       │ ◄── [Vetor de Invasão]
       [Corpo Oculto + Lean Q/E 'Cravado']      │
    ─────────────────┐   ┌─────────────────────┘
                     │   │
           [ QUARTO VIZINHO / COBERTURA ]
                     │
           [ PORTA DA SALA DE QUEST ]
                     │
            Operador da Quest (Agachado/Deitado)
           [Simulando Busca / Plantio]
```

1. **Designação do Operador**: O membro com menor nível ou função de apoio assume o papel de **Operador de Quest** e entra na sala.
2. **Proibição Estrita de Exposição no Corredor Aberto**: Os sentinelas **nunca** ficam em pé no meio do corredor. Eles buscam obrigatoriamente um batente de porta vizinha, pilar, coluna ou quina de parede.
3. **Mecânica de Inclinação Tática (`Player.MovementContext.SetTilt`, -5f / +5f)**:
   Os sentinelas utilizam a física nativa de inclinação do Tarkov (Q/E) alternando entre três modos táticos dependendo da personalidade e do nível de alerta:
   * **Modo A — Cravado no Ângulo (*Hard Angle Hold / Pre-Aim Lean*):**
     O bot mantém 80% do corpo protegido atrás da alvenaria e inclina apenas a cabeça e o fuzil (`SetTilt(5f)` ou `-5f`), com a mira cravada na altura do tórax no ponto cego do corredor. Qualquer inimigo que cruzar a linha de visão é alvejado no primeiro frame.
   * **Modo B — Espiadinha Periódica (*Jiggle Peek / Intermittent Lean*):**
     Para evitar que um atirador de elite no fundo do corredor mire na cabeça da sentinela enquanto ela espera estática, o bot permanece **100% oculto atrás da parede**. A cada 3 a 5 segundos, inclina rapidamente (`SetTilt`), varre o corredor por 1 segundo, desinclina (`SetTilt(0)`) e volta para cobertura total.
   * **Modo C — Emboscada Acústica (*Sound-Triggered Lean*):**
     O sentinela aguarda totalmente escondido dentro de um vão ou sala ao lado sem expor qualquer silhueta. Ele atua como **sensor acústico passivo**. Ao escutar passos rápidos ou caminhada no corredor, executa o lean milimétrico no momento exato em que o inimigo cruza a soleira da porta, pegando o invasor de flanco e indefeso.
4. **Alerta de Inimigo e Retração**: Se qualquer sentinela detectar ameaça confirmada, emite o alerta no Blackboard do esquadrão, cancelando imediatamente a ação do Operador de Quest para convergência de fogo.

### 4.2 Protocolo B: Tocaia de Quest (*Quest Ambush / Ratting*)
Se o esquadrão ou bot solo possui personalidade furtiva (*Rat*, *Timid*, *Recon*) ou se o Raid Director determinar que a área já foi violada:
* O bot entra na sala de quest e **monta emboscada deliberada** aguardando a chegada de jogadores reais ou outros PMCs.
* **Tática da Porta Entreaberta / Fechada**:
  * Em salas que começam trancadas (ex: Quarto 206), o bot simula ter destrancado a porta e a deixa encostada ou fecha atrás de si.
  * O jogador real que estiver vindo fazer a mesma missão vê a porta já destrancada e acredita que o local está seguro ou abandonado, sendo surpreendido à queima-roupa.
* **Tempo Limite de Espera**: Se nenhum alvo passar pelo local em 3 a 5 minutos, o bot encerra a campana e retoma a rota padrão.

---

## 5. Camada 3: Bot Executor e Micro-Comportamentos Críveis

No nível individual, a inteligência simula a fisicalidade de um jogador humano executando uma tarefa:

### 5.1 Tipos de Ação e Animações Simuladas

| Tipo de Quest | Ação Simulada pelo Bot Executor | Feedback Visual / Sonoro |
| :--- | :--- | :--- |
| **Plantio de Marcador / Câmera** (*Beacon/Camera Stashing*) | O bot aproxima-se do objeto de colisão, abaixa a postura totalmente (`SetPose(0f)`), abaixa a arma e permanece estático durante **15 a 25 segundos**. | Simula exatamente o tempo de espera da barra de progresso do jogo. |
| **Coleta de Item de Quest** (*Item Retrieval*) | O bot aproxima-se da mesa, estante ou caixa onde o item existe, orienta o olhar diretamente para o objeto e executa micro-giros suaves simulando leitura/busca visual. | Dispara som sutil de revista/coleta e remove o marcador para aquele squad. |
| **Simulação de Chave** (*Key Unlocking*) | Ao encontrar porta trancada de quest mandatória de seu perfil, o bot para diante da maçaneta por 2 a 3 segundos antes de abri-la. | Pode acionar áudio de destrancar fechadura (*door unlock sfx*), avisando quem estiver perto. |
| **Checagem de Zona / Exploração** | O bot adentra a área demarcada pelo `TriggerWithId`, faz uma varredura visual em arco de 180° e aguarda de 5 a 10 segundos antes de avançar. | Postura de alerta tático. |

### 5.2 Cancelamento Reativo de Ação
Diferente de rotinas rígidas onde o bot morre agachado sem reagir:
* Qualquer ruído sonoro de ameaça imediata (passos correndo a menos de 15m, som de granada quicando ou disparo não silenciado) **cancela a interação de quest no mesmo frame (0ms de latência)**.
* O bot levanta a postura instantaneamente, assume a arma pronta para fogo e recua para a cobertura mais próxima do cômodo.

---

## 6. Fluxo de Fim de Missão e Marcha de Extração (*Exfil Route*)

A simulação de quests se conecta diretamente com a dinâmica de extração:

```
[ Quests Concluídas ] OR [ Tempo de Raid Acabando ] OR [ Mochila Cheia de Alto Loot ]
                               │
                               ▼
            [ Transição de Estado: ExfilRequested ]
                               │
            [ Seleção de Exfiltração Válida no Mapa ]
                               │
        ┌──────────────────────┴──────────────────────┐
        ▼                                             ▼
[ Marcha de Esquadrão ]                     [ Chegada ao Exfil ]
- Bounding Overwatch                        - Cobertura da zona
- Uso de Coberturas                         - Espera do Timer (7s)
- Sem disparos desnecessários               - Despawn Limpo com Sucesso
```

1. **Gatilhos de Extração**:
   * **Todas as Missões Concluídas**: Após realizar 1 ou 2 quests com sucesso.
   * **Inventário Valioso**: Acúmulo de loot de alto valor recolhido em contêineres e corpos.
   * **Tempo Crítico de Raid**: Restando 8 a 10 minutos para o fim do tempo de raid da partida.
   * **Dano Crítico sem Recursos Médicos**: Membro com sangramento pesado não estancado ou membros destruídos sem cirurgia disponível.
2. **Seleção de Ponto de Extração Real**:
   * O bot seleciona um `ExfiltrationPoint` compatível com sua facção (USEC/BEAR), priorizando o ponto mais distante do spawn original para simular a travessia real do mapa.
3. **Despawn Seguro e Orgânico**:
   * Ao adentrar a zona do `ExfiltrationPoint`, o bot não evapora de imediato: aguarda o tempo oficial de contagem regressiva da extração (ex: 7 segundos) em posição defensiva.
   * Se for atacado durante o timer, defende-se; caso sobreviva até o zeramento do cronômetro, realiza a saída com sucesso da raid.

---

## 7. Rastreabilidade e Comparativo Técnico

| Funcionalidade | EFT Vanilla | SAIN (Original) | ORBIT / QuestingBots | **TRL-Cortex** |
| :--- | :--- | :--- | :--- | :--- |
| **Navegação para Zonas de Quest** | ❌ Inexistente | ❌ Não gerencia quests | 🟡 Sim (via Waypoints/Orbit) | 🟢 **Nativo (Indexed TriggerWithId)** |
| **Tática de Esquadrão no Ponto** | ❌ Não | ❌ Não | ❌ Não (aglomeração em fila) | 🟢 **1 Operador + N Sentinelas Overwatch** |
| **Micro-Comportamento Humano** | ❌ Não | ❌ Não | 🟡 QuestingBots: deita para plantar e olha de onde veio. ORBIT: vigia em cobertura | 🟢 **Planting Pose, Look-at item, Key sfx** |
| **Emboscada em Quests (Camp)** | ❌ Não | ❌ Não | 🟢 QuestingBots: emboscada e tiro de longe | 🟢 **Quest Camping intencional em quartos** |
| **Convergência Temporal (PvP)** | ❌ Aleatória | ❌ Não coordena mapa | 🟡 Colisão de células estática | 🟢 **Orquestração de Fricção no Blackboard** |
| **Marcha Coordenada para Exfil** | ❌ Não extrai | ❌ Não extrai | 🟡 Sim (bee-line para exfil) | 🟢 **Bounding Overwatch até contagem final** |

---

## 8. Conclusão

Com a introdução deste sistema, o **TRL-Cortex** assegura que os bots deixem de ser meros obstáculos estáticos e tornem-se participantes vivos e críveis do mundo de Tarkov. O jogador encontrará PMCs agachados plantando tarefas em locais icônicos, sentinelas vigiando corredores de dormitórios para proteger seus companheiros em missão e emboscadas calculadas nas salas mais disputadas de cada mapa.
