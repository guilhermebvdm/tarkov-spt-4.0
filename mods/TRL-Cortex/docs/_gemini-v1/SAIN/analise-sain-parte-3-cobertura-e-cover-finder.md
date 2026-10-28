---
title: "Análise SAIN Parte 3 — Buscador de Cobertura: CoverFinder, CoverAnalyzer e Doutrina sob Fogo"
date: "2026-10-27"
status: "🔵 Em andamento"
authors:
  - "Antigravity (Pair Programming com Saraiva)"
---

# Análise SAIN (Parte 3) — O Buscador de Cobertura: CoverFinder, CoverAnalyzer e Doutrina sob Fogo

> **Módulo:** `SAIN (Solarint's AI Modifications)`  
> **Fontes Inspecionadas:** `mods/SAIN/modded/SAIN/Components/CoverFinderComponent.cs`, `Classes/Coverfinder/CoverAnalyzer.cs`, `Classes/Coverfinder/CoverPoint.cs`, `Classes/Coverfinder/CoverHitCounts.cs`, `Classes/Coverfinder/SainBotCoverData.cs`, `Classes/Coverfinder/SpottedCoverPoint.cs`, `Classes/Bot/SAINCoverClass.cs`, `Layers/Combat/Solo/Cover/SeekCoverAction.cs`, `ShiftCoverAction.cs`, `DoSurgeryAction.cs`, `Layers/SAINAvoidThreatLayer.cs`  
> **Objetivo:** Dissecar a engenharia reversa de como o SAIN encontra, analisa, pontua, utiliza e abandona coberturas físicas no cenário de Tarkov, identificar os gargalos severos de memória (`Collider[500]` por bot e `OverlapBox` 35m a 10 Hz), mapear a cirurgia em cobertura e a fuga de granadas, e consolidar o design do **Squad Cover Cache** do **TRL-Cortex**.

---

## 1. Visão Geral do Ciclo de Cobertura

No Tarkov vanilla da BSG, os bots dependem de pontos estáticos de cobertura embutidos no mapa (`CoverPoint` pré-colocados no editor da Unity), que frequentemente são escassos, posicionados em descampados ou obsoletos após a destruição dinâmica do cenário.

O SAIN implementou um sistema dinâmico em tempo de execução que substitui integralmente a base de dados da BSG, varrendo a geometria 3D do mundo em tempo real:

```mermaid
flowchart TD
    subgraph Detection["Varredura e Filtragem de Colisores (SainBotCoverData)"]
        Bot[Bot sob Fogo / Com Inimigo] --> CFC[CoverFinderComponent: 10 Hz]
        CFC -->|OverlapBox 35x5x35m a cada 4s| Box[Collider Array 500 posições]
        Box --> Filter[Filtro: Altura >= 0.75m e Largura <= 30m]
        Filter --> SortDist[Sort por Distância ao Bot com Lambdas]
    end

    subgraph Analysis["Análise Geométrica (CoverAnalyzer)"]
        SortDist --> CA[CoverAnalyzer.CheckColliderForCover]
        CA -->|1. Face Oposta| NavMesh[FindNavMesh: SamplePosition + Raycast Down]
        CA -->|2. Jitter Raycasts x5| LoS[CheckLineOfSightToTarget: collider.Raycast]
        CA -->|3. Pathfinding| Path[CheckPath: NavMesh.CalculatePath]
        CA -->|4. Anti-Suicídio| Segment[IsPositionNearLineSegment: Projeção Ortogonal]
        CA -->|5. Desconflito| Bots[checkPositionVsOtherBots: OverlapSphere]
    end

    subgraph Execution["Comportamento Tático no Abrigo"]
        Path --> Seek[SeekCoverAction / SAINCoverClass]
        Seek --> Lean[Jiggle Peek / FastLean Q e E com Raycast 0.5m]
        Seek --> Pose[Postura Adaptativa SetPoseToCover]
        Seek --> Surg[DoSurgeryAction: Cirurgia em Prone com CMS]
        Seek --> Threat[SAINAvoidThreatLayer: Fuga de Granada na Prioridade 80]
        Seek --> HitCheck{Comprometido? 3 tiros / 1 flanco}
        HitCheck -->|Sim| Spotted[SpottedCoverPoint: Expira em 2s]
        Spotted --> Shift[ShiftCoverAction: Relocalizar para Abrigo Maior]
    end
```

---

## 2. Anatomia da Busca Dinâmica (`CoverFinderComponent.cs` e `SainBotCoverData.cs`)

Cada bot gerenciado pelo SAIN instancia seu próprio componente `CoverFinderComponent` ([CoverFinderComponent.cs:25-35](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Components/CoverFinderComponent.cs#L25)), que executa uma Coroutine contínua a 10 Hz (`FIND_COVER_INTERVAL = 1f / 10f`):

### 2.1 Varredura de Caixa 3D e Buffer Fixo de 500 Colisores
A cada 4 segundos (`_nextGetCollidersTime`), o bot emite uma consulta de volume na PhysX da Unity através da classe auxiliar `SainBotCoverData`:
```csharp
// SainBotCoverData.cs:11-28
private const int PRELLOCATED_SIZE = 500;
private readonly Collider[] _preAllocatedColliderArray = new Collider[PRELLOCATED_SIZE];

public int OverlapBoxAndFilter(BotColliderQueryParams parameters)
{
    ClearColliderArray(_preAllocatedColliderArray);
    int hits = Physics.OverlapBoxNonAlloc(
        parameters.origin,
        parameters.halfExtents, // 35m x 5m x 35m (área de 70 metros de diâmetro!)
        _preAllocatedColliderArray,
        Quaternion.identity,
        parameters.mask
    );
    // ...
}
```

### 2.2 Filtragem Iterativa e Alocação de Dados
* **Filtros Físicos:** O colisor precisa ter altura mínima de **$0.75\text{m}$** (`CoverMinHeight`) para proteger o tórax e largura máxima de $30\text{m}$ (evitando selecionar o chão de concreto do mapa inteiro como um bloco único).
* **Alocações no Heap:** Para cada colisor válido, o SAIN instancia `ValidCollidersList.Add(new SainBotColliderData(collider))` no Heap ([SainBotCoverData.cs:35](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Coverfinder/SainBotCoverData.cs#L35)).
* **Ordenação por Distância:** Executa `list.Sort((x, y) => x.SqrMagnitude.CompareTo(y.SqrMagnitude))` com expressões lambda a cada 100ms em `HandleLists`.

---

## 3. Análise Geométrica e Validação de Abrigo (`CoverAnalyzer.cs`)

O método central `CheckColliderForCover` ([CoverAnalyzer.cs:104-137](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Coverfinder/CoverAnalyzer.cs#L104)) submete cada obstáculo a 5 testes físicos rigorosos:

### 3.1 Projeção na Face Oposta (`FindNavMesh`)
O bot precisa se abrigar atrás da face de sombra do obstáculo:
* **Vetor Normal Inverso:** Calcula a direção do inimigo para o obstáculo:
  $$\vec{V}_{\text{oposto}} = \text{Normalize}(\vec{P}_{\text{colisor}} - \vec{P}_{\text{alvo}}) \times (\text{LarguraColisor} + 0.5\text{m})$$
* **Amostragem de NavMesh:** Faz `NavMesh.SamplePosition` no ponto calculado com tolerância de 0.25m.
* **Recuperação de Objetos Flutuantes (Caixas/Muretas):** Se a amostragem falhar (ex: mureta suspensa ou caixa em cima de palete), dispara um `Physics.Raycast` síncrono para baixo (`Vector3.down`) a partir do ponto médio do colisor para encontrar o piso real e reamostrar a NavMesh ([CoverAnalyzer.cs:79-97](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Coverfinder/CoverAnalyzer.cs#L79)).

### 3.2 Teste Estocástico de Linha de Visada (`CheckLineOfSightToTarget`)
Para garantir que o colisor realmente tampa o corpo do bot contra a silhueta do inimigo:
```csharp
// CoverAnalyzer.cs:282-303
private static bool CheckLineOfSightToTarget(Vector3 position, Vector3 targetPosition, Collider collider, int maxIterations = 5)
{
    float colliderHeight = collider.bounds.size.y;
    float heightOffset = colliderHeight - 0.25f;
    Vector3 offset = Vector3.up * heightOffset;
    Vector3 raisedTargetPosition = targetPosition + Vector3.up;

    for (int i = 0; i < maxIterations; i++)
    {
        // Jitter esférico aleatório simulando oscilações de cabeça e ombro
        Vector3 rayOrigin = position + offset + (Random.onUnitSphere * 0.25f);
        Ray ray = new() { origin = rayOrigin, direction = raisedTargetPosition - rayOrigin };
        if (!collider.Raycast(ray, out _, 3f))
        {
            return false; // O raio vazou: a cobertura expõe o bot!
        }
    }
    return true;
}
```

### 3.3 Validação de Rota Segura e Anti-Suicídio (`CheckPath` e `checkPathToEnemy`)
Não adianta o abrigo ser perfeito se o caminho até ele for suicida:
1. Executa `NavMesh.CalculatePath(botPos, coverPos)` completo na Main Thread.
2. Descarta o abrigo se a rota for mais longa que $60\text{m}$ (`MaxCoverPathLength`).
3. **Filtro de Projeção Ortogonal (`IsPositionNearLineSegment`):** Para cada segmento entre cantos de NavMesh (`path.corners[i]` até `corners[i+1]`), calcula a distância mais próxima da linha até o inimigo. Se o caminho passar a menos de $\sqrt{0.5}\text{m}$ ($\approx 0.7\text{m}$) do inimigo, o abrigo é **rejeitado**, impedindo que o bot corra na direção do cano do jogador para se abrigar ([CoverAnalyzer.cs:176-209](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Coverfinder/CoverAnalyzer.cs#L176)).

### 3.4 Desconflito Espacial entre Companheiros (`checkPositionVsOtherBots`)
Para evitar que múltiplos bots tentem entrar na mesma guarita ou se empurrem atrás da mesma pedra:
- Executa `Physics.OverlapSphereNonAlloc` com raio de 0.5m.
- Itera sobre todos os membros do esquadrão (`Bot.Squad.Members`) e sobre a lista de `CoverPoints` de cada aliado: se outro bot já selecionou ou está a menos de 0.5m daquele ponto, o abrigo é descartado ([CoverAnalyzer.cs:220-239](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Coverfinder/CoverAnalyzer.cs#L220)).

---

---

## 4. Doutrina e Microcomportamento no Abrigo

Uma vez alocado no abrigo, o bot assume microcomportamentos físicos realistas gerenciados pela máquina de estados `ECoverSeekingState` ([SAINCoverClass.cs:20-27](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/SAINCoverClass.cs#L20)):

```mermaid
stateDiagram-v2
    [*] --> None
    None --> MoveTo: Ponto Encontrado (FindCoverPoint)
    None --> NoCover: Nenhum Abrigo Válido
    NoCover --> DogFightMove: Ativa Tiro Agressivo em Movimento
    MoveTo --> HoldInCover: Chegou ao Ponto (Dist <= 1.25m)
    HoldInCover --> Shift: Comprometido (3 Tiros / 1 Flanco / >120 Dano)
    Shift --> MoveTo: Seleciona Abrigo Mais Alto (> Altura Atual + 5m)
```

### 4.1 Falha de Abrigo e Transição para DogFight (`NoCover`)
Se o bot estiver sob fogo em um descampado ou sala vazia e o `CoverFinder` não encontrar nenhuma cobertura válida ([SAINCoverClass.cs:237-241](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/SAINCoverClass.cs#L237)):
* O bot **não congela** nem fica correndo contra a parede:
  ```csharp
  const bool AGGRESSIVE_NO_COVER = true;
  Bot.Mover.DogFight.DogFightMove(AGGRESSIVE_NO_COVER, enemy);
  SetCoverSeekingState(ECoverSeekingState.NoCover);
  ```
* Ele ativa o modo de tiroteio de desespero/agressivo (`DogFightMove`), disparando em movimento frontal ou lateral contra a ameaça imediata.

### 4.2 Estados de Proximidade e Tolerância de Permanência (`CoverStatus`)
A distância entre o bot e o ponto de cobertura é monitorada tanto em linha reta (`StraightDistanceStatus`) quanto pela malha de caminho (`PathDistanceStatus`):
* **`InCover`:** Distância $\le 1.0\text{m}$ (ou tolerância de permanência $\le 1.25\text{m} - 1.5\text{m}$ em `DIST_COVER_INCOVER_STAY`).
* **`CloseToCover`:** Distância entre $1.25\text{m}$ e $10\text{m}$.
* **`MidRangeToCover`:** Distância entre $10\text{m}$ e $20\text{m}$.
* **`FarFromCover`:** Distância $> 20\text{m}$.

### 4.3 Postura Adaptativa à Altura do Muro (`SetPoseToCover`)
O bot ajusta a altura de agachamento da BSG (`MovementContext.SetPose`) proporcionalmente à altura calculada do colisor (`collider.bounds.size.y`). Ele não agacha no chão se o muro for alto (economizando estamina), nem fica em pé se a mureta for baixa de cintura.

### 4.4 Recarga em Prone (Deitado)
Se o bot estiver trocando o carregador da arma (`BotOwner.WeaponManager.Reload.Reloading`) e o inimigo estiver visível, ele deita no chão imediatamente (`Bot.Mover.Prone.SetProne(true)` em [SeekCoverAction.cs:31-41](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs#L31)) para recarregar protegido pela linha do chão.

### 4.5 Cirurgia de Emergência em Cobertura (`DoSurgeryAction.cs`)
Quando o bot sofre ferimentos críticos e tem membros destruídos (braços, pernas ou estômago *blacked out*):
* Entra em cobertura profunda e deita no chão (`TrySetProneConditional`).
* Aplica kit cirúrgico CMS ou Surv12 (`SurgicalKit.ApplyToCurrentPart`).
* **Interrupção de Emergência:** Se o inimigo avançar e a área deixar de ser segura (`!sainSurgery.AreaClearForSurgery`), o bot **cancela a cirurgia instantaneamente a 0ms**, levanta em pé (`SetTargetPose(1)`) e entra em modo de tiro de desespero (`DogFightMove` em [DoSurgeryAction.cs:37-45](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs#L37)).

### 4.6 Fuga de Granadas em Cobertura (`SAINAvoidThreatLayer.cs`)
Na camada de evasão de ameaças (Prioridade 80 no BigBrain):
* Se uma granada de fragmentação for arremessada no abrigo do bot (`ECombatDecision.AvoidGrenade`), a camada 80 sobrepõe qualquer ação de combate solo e força o `CoverFinder` a encontrar uma nova cobertura longe da trajetória de explosão.

### 4.7 Jiggle Peek e Inclinação Tática (Lean Q/E)
O método `checkSetLean` ([SeekCoverAction.cs:64-118](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs#L64)) comanda a física de inclinação:
1. `FindLeanFromBlindCornerAngle`: Descobre de qual lado da quina o inimigo está posicionado.
2. **Raycast Anti-Cabeçada na Parede (`checkLeanIntoObject`):** Lança um raio de 0.5m na direção lateral (`Bot.Transform.Right()` ou `Left()`). Se houver parede sólida colada na orelha, o lean é cancelado para evitar colisão grotesca de câmera na alvenaria.
3. Alterna entre espiar durante 0.5s a 2s e voltar para o abrigo durante 0.75s a 4s, realizando *jiggle peeks* orgânicos.

### 4.8 Cobertura Comprometida e Relocalização Tática (`ShiftCoverAction.cs`)
O objeto [CoverHitCounts.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Coverfinder/CoverHitCounts.cs) rastreia detalhadamente o perfil dos impactos sofridos no abrigo:

| Condição de Ruptura | Limite no SAIN | Reação do Bot |
| :--- | :--- | :--- |
| **Disparos Recebidos no Abrigo** | 3 impactos no total (`SPOTTED_HITINCOVER_COUNT_TOTAL = 3`) | Marca o ponto como `Spotted`. Abandona a posição. |
| **Disparo de Terceiro (Flanco)** | **1 único impacto** (`SPOTTED_HITINCOVER_COUNT_THIRDPARTY = 1`) | Invalidação imediata: percebe que o abrigo foi flanqueado. |
| **Tiros nas Pernas** | 2 impactos nos membros inferiores (`SPOTTED_HITINCOVER_COUNT_LEGS = 2`) | Abrigo considerado raso/vazado (ex: por baixo de carros). |
| **Dano Severo de Calibre Alto** | Mais de 120 HP de dano em um único tiro (`HITINCOVER_MAX_DAMAGE = 120f`) | Ativa `Spotted = true` imediatamente no primeiro tiro recebido. |

* **Ação de Relocalização (`ShiftCoverAction.cs:75-92`):**
  * Quando marcado como `Spotted`, o bot não escolhe qualquer pedra ao lado: ele busca um abrigo que seja **mais alto** que o atual (`shiftCoverTarget.CoverHeight > coverInUse.CoverHeight`) e que esteja a mais de 5 metros de distância do abrigo comprometido (`sqrMagnitude > 5f`).
  * Durante o deslocamento, o bot mantém fogo de supressão contínuo contra a ameaça com `Bot.Suppression.TrySuppressAnyEnemy(enemy)` e `Shoot.ShootAnyVisibleEnemies(enemy)`.
* **Memória de Cobertura Comprometida:** O ponto marcado como `Spotted` expira após **2 segundos** (`SPOTTED_PERIOD = 2f` em [SpottedCoverPoint.cs:7](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Coverfinder/SpottedCoverPoint.cs#L7)), permitindo que o bot volte a usar o mesmo abrigo se o inimigo recuar.

---

## 5. Diagnóstico de Gargalos Críticos de CPU no SAIN

Apesar de entregar uma das melhores dinâmicas visuais de tiroteio do SPT Tarkov, o `CoverFinder` do SAIN é **o principal causador de quedas de FPS prolongadas em combate**:

| Gargalo Estrutural | Como o SAIN Implementa | Consequência no Hardware |
| :--- | :--- | :--- |
| **Trabalho Duplicado por Bot na Mesma Sala** | Cada bot roda seu próprio `OverlapBox` 35m e analisa os mesmos colisores individualmente. | Se 5 PMCs do mesmo esquadrão estiverem na mesma sala de Interchange ou Dorms, **a sala inteira é escaneada e recalculada 5 vezes em paralelo na Main Thread**. |
| **Buffer de 500 Colisores por Bot** | Cada bot aloca `Collider[500]` e instancia objetos `SainBotColliderData` no Heap. | Em uma raid com 20 bots ativos, são **10.000 referências de colisão** sendo limpas e povoadas a cada poucos segundos. |
| **Pathfinding Síncrono em Massa** | `pathData.CalcPath` chama `NavMesh.CalculatePath` síncrono para cada colisor candidato. | Centenas de chamadas de pathfinding por segundo bloqueando a Main Thread. |
| **Alocações no GC a 10 Hz** | Instanciação de `PathData`, `new NavMeshPath()`, listas de `validColliders` e arrays `corners[]` a cada 100ms. | Acúmulo contínuo de lixo no Heap que dispara pausas severas de Garbage Collection (*GC stuttering*). |
| **Critério Simplista de Seleção** | Ordena apenas pela menor distância de corrida até o bot (`PathLength`). | O bot escolhe o abrigo mais próximo mesmo que seja um beco sem saída ou não ofereça ângulo de contra-ataque. |

---

## 6. A Arquitetura de Cobertura do TRL-Cortex: Centralização e Zero-Stutter

O **TRL-Cortex** resolverá a causa-raiz do problema transferindo a busca de cobertura do Bot Individual para o **Squad Coordinator**:

```mermaid
graph LR
    subgraph SAIN["Modelo Descentralizado do SAIN"]
        B1[Bot 1: OverlapBox 35m + Raycasts + NavMesh]
        B2[Bot 2: OverlapBox 35m + Raycasts + NavMesh]
        B3[Bot 3: OverlapBox 35m + Raycasts + NavMesh]
        B4[Bot 4: OverlapBox 35m + Raycasts + NavMesh]
    end

    subgraph Cortex["Modelo Centralizado TRL-Cortex"]
        SC[Squad Coordinator: Varre a Sala 1 Única Vez]
        SC -->|Distribui Tokens de Abrigo| T1[Bot 1: Token Slot A - Âncora]
        SC -->|Distribui Tokens de Abrigo| T2[Bot 2: Token Slot B - Flanco]
        SC -->|Distribui Tokens de Abrigo| T3[Bot 3: Token Slot C - Suporte]
        SC -->|Distribui Tokens de Abrigo| T4[Bot 4: Token Slot D - Médico]
    end

    B1 -.->|Consumo Redundante| Waste[4x a 5x mais chamadas na Main Thread]
    SC -.->|Otimização| Save[Economia de até 80% de CPU em Combate]
```

### 6.1 Diretrizes de Engenharia Superior para o Cortex

1. **Varredura Única por Esquadrão (Squad Cover Cache):**
   - O líder ou o coordenador do squad gera a malha de abrigos da sala uma única vez a 2-3 Hz.
   - Os abrigos são persistidos no Blackboard do Esquadrão em structs leves `CoverSlot` pré-alocadas no boot da raid (**Zero-GC**).
2. **Distribuição Hierárquica por Tokens (`CoverTokens`):**
   - O Squad Coordinator atribui o melhor abrigo para cada membro de acordo com seu papel tático (o atirador pesado guarnece o batente principal; o médico/ferido recebe o abrigo mais recuado; os assaltantes ocupam os flancos).
   - Elimina 100% dos conflitos de bots correndo para a mesma pedra ou se empurrando.
3. **Avaliação Assíncrona de Linha de Visada (Native Job System):**
   - Os 5 raycasts estocásticos de mureta (`CheckLineOfSightToTarget`) deixam de rodar síncronos na Main Thread e passam a ser computados em lote no mesmo Job System unificado de visão.
4. **Desengajamento Coordenado (*Squad Break Contact*):**
   - Quando um abrigo é comprometido (`Spotted`), o bot não apenas corre sozinho: ele avisa o esquadrão no rádio. O companheiro em *Buddy Overwatch* inicia fogo de supressão no ângulo ameaçador enquanto o bot recua em segurança para o próximo slot.

---

## 7. Conclusão da Revisão da Parte 3

A revisão detalhada da Parte 3 comprovou que o SAIN possui rotinas táticas sofisticadas (postura adaptativa milimétrica, recarga em prone, cirurgia cancelável sob perigo, jiggle peeks com proteção contra alvenaria e detecção de flanco por 1 tiro).

No entanto, o motor de execução do SAIN é gravemente prejudicado pela **duplicação estúpida de processamento**: cada bot em combate executa sua própria caixa de 500 colisores e faz pathfindings síncronos na Main Thread, gerando quedas catastróficas de FPS em áreas urbanas e corredores densos.

No **TRL-Cortex**, unificaremos toda a inteligência espacial no **Squad Coordinator**, preservando as reações orgânicas de combate e garantindo execução ultrarrápida ($\le 1.0\text{ms}$) com **Zero Alocação no Garbage Collector**.

> **Próximo Bloco de Análise:**  
> **Parte 4:** Decisão de Combate e Comportamento Balístico (`EnemyDecisionClass`, `SteeringClass`, recuo dinâmico, dispersão e física de tiro `WeaponFunction`).
