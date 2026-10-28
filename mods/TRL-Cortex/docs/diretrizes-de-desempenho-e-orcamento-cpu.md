---
title: TRL-Cortex — Diretrizes de Desempenho, Orçamento de CPU e Zero-Stutter
date: 2026-10-26
status: 🟢 Vivo
authors: [Saraiva, Antigravity]
---

# TRL-Cortex — Diretrizes de Desempenho, Orçamento de CPU e Zero-Stutter

## 1. O Mandato de Desempenho (Alvo Principal do Mod)

> [!IMPORTANT]
> **A REGRA DE OURO DO TRL-CORTEX:**  
> **O desempenho e a fluidez do jogo são o requisito prioritário absoluto do projeto.**  
> Nenhuma funcionalidade tática, animação complexa ou comportamento de IA será aceito se comprometer a taxa de quadros (FPS) ou causar engasgos (*stuttering/micro-freezes*). A complexidade da inteligência deve se submeter estritamente ao orçamento de tempo de CPU disponível na *Main Thread*, nunca o inverso.

No histórico de mods de IA para Escape From Tarkov (como o SAIN e o jogo base), o grande vilão não é a falta de ideias táticas, mas o **custo descontrolado de CPU**: à medida que 20 a 35 bots são instanciados simultaneamente em mapas densos como *Streets of Tarkov*, *Lighthouse* ou *Interchange*, o tempo de processamento por quadro da IA dispara de 1.5ms para 8ms a 14ms. Isso derruba taxas de quadros de 100 FPS para 40 FPS e gera micro-travamentos severos no momento em que combates se iniciam.

O **TRL-Cortex** foi desenhado desde o primeiro dia sob a premissa de **Zero Overhead Desnecessário**, aplicando as melhores práticas de computação gráfica e engenharia de jogos para garantir alta fidelidade tática com impacto imperceptível no framerate.

---

## 2. Orçamento Rígido de CPU por Frame (*Frame Budget*)

Em uma taxa de atualização de 60 a 144 Hz, o tempo total de cada quadro é extremamente curto:
* **60 FPS:** 16.6ms por frame
* **100 FPS:** 10.0ms por frame
* **144 FPS:** 6.9ms por frame

O EFT consome a esmagadora maioria desse orçamento em renderização gráfica, física do PhysX, simulação balística e áudio do Steam/Oculus.

### 2.1 Limites Orçamentários do TRL-Cortex
| Cenário de Raid | Quantidade de Bots Ativos | Orçamento Máximo na Main Thread | Meta de Consumo Médio |
| :--- | :--- | :--- | :--- |
| **Mapa Pequeno / Médio** (Factory, Customs, Woods) | 10 a 18 bots | $\le 0.8\text{ ms}$ | **0.3 a 0.5 ms** |
| **Mapa Denso / Extenso** (Streets, Lighthouse, Reserve) | 20 a 35 bots | $\le 1.2\text{ ms}$ | **0.6 a 0.8 ms** |
| **Pico de Combate Intenso** (3 Esquadrões trocando tiro) | 12 bots em combate simultâneo | $\le 1.5\text{ ms}$ | **0.9 a 1.1 ms** |

Qualquer rotina que exceda esses tetos é automaticamente truncada e postergada pelo sistema de segurança (*Throttling Watchdog*).

---

## 3. Os 6 Pilares Técnicos de Otimização

```
┌─────────────────────────────────────────────────────────────────────────┐
│                      PILAR 1: POLÍTICA ZERO-GC                          │
│        Zero alocações no heap em runtime. Proibição de LINQ/Lambdas     │
├─────────────────────────────────────────────────────────────────────────┤
│                      PILAR 2: TIME-SLICING INTERCALADO                  │
│       Bots nunca pensam no mesmo frame; divisão em fatias temporais     │
├─────────────────────────────────────────────────────────────────────────┤
│                      PILAR 3: AI DISTANCE-LOD                           │
│        Fidelidade decresce conforme distância e relevância visual       │
├─────────────────────────────────────────────────────────────────────────┤
│                      PILAR 4: VARREDURA ESPACIAL EM CACHE               │
│        1 varredura por sala/zona compartilhada por todos os bots        │
├─────────────────────────────────────────────────────────────────────────┤
│                      PILAR 5: RAYCASTING COM FRUSTUM CULLING            │
│         Corte prévio por ângulo e distância antes de despachar raios    │
├─────────────────────────────────────────────────────────────────────────┤
│                      PILAR 6: WATCHDOG DE FRAME TIME                    │
│      Disjuntor que aborta tarefas pesadas se o frame atingir 1.2ms      │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### Pilar 1: Política Rigorosa de Zero Alocação de GC (*Zero-GC Runtime*)
O *Garbage Collector* (GC) do Unity Mono roda de forma síncrona: quando o heap atinge o limite, o GC paralisa a *Main Thread* por 10ms a 30ms para coletar lixo, causando o clássico travamento que faz o jogador perder um tiroteio.

* **Proibição Absoluta no Loop Principal (`Update`, `LateUpdate`, Coroutines):**
  * ❌ Proibido uso de `LINQ` (`.Where()`, `.Select()`, `.OrderBy()`, `.FirstOrDefault()`).
  * ❌ Proibido criar coleções dinâmicas (`new List<T>()`, `new HashSet<T>()`, `new Dictionary<K,V>()`).
  * ❌ Proibido closures e expressões lambda que capturem variáveis externas (criam classes anônimas no heap).
  * ❌ Proibido concatenação de strings (`"Bot: " + id`) em loops; utilizar logs condicionais compilados apenas em debug.
* **Técnicas Obrigatórias:**
  * Uso de buffers pré-alocados estáticos ou por instância (`NativeArray<T>`, `ArrayPool<T>.Shared`).
  * Passagem de estruturas de dados pesadas por referência (`in` ou `ref readonly Struct`).
  * Reutilização de arrays de colisão não-alocativos (`Physics.OverlapSphereNonAlloc`).

---

### Pilar 2: Escalonamento Temporal Intercalado (*Interleaved Time-Slicing*)
No jogo base e no SAIN, todos os bots executam suas tomadas de decisão pesadas no mesmo frame da Unity, criando picos de lag (*frame spikes*).

O TRL-Cortex implementa **Fatiamento Intercalado**:
* Se existem 20 bots ativos na partida, eles são distribuídos em **4 a 5 baldes temporais (*buckets*)**.
* No Frame 0, apenas os bots 0 a 4 processam decisões táticas complexas;
* No Frame 1, apenas os bots 5 a 9;
* No Frame 2, apenas os bots 10 a 14;
* No Frame 3, apenas os bots 15 a 19;
* No Frame 4, o ciclo reinicia.
* **Resultado:** A curva de tempo de CPU fica perfeitamente horizontal e suave, sem oscilações bruscas.

---

### Pilar 3: Nível de Detalhe de IA por Distância (*AI Distance-LOD*)
Nem todos os bots no mapa precisam calcular fatiamento militar de cantos e micro-expressões a cada milissegundo:

| Nível de LOD | Distância do Player Humano | Estado do Bot | Frequência de Decisão | Carga de Fidelidade |
| :--- | :--- | :--- | :--- | :--- |
| **LOD 0 (Máxima)** | $0 - 50\text{ m}$ ou Linha de Visão Direta | Combate Iminente ou Ativo | $60\text{ Hz}$ (Reflexo) / $10\text{ Hz}$ (Tático) | CQB avançado, pre-aiming, micro-movimentos, supressão coordenada. |
| **LOD 1 (Média)** | $50 - 120\text{ m}$ sem Visão | Alerta ou Busca em Sala | $5\text{ Hz}$ | Uso de coberturas simplificadas, navegação direta, sem fatiamento fino. |
| **LOD 2 (Baixa)** | $120 - 250\text{ m}$ | Patrulha / Deslocamento | $1\text{ a } 2\text{ Hz}$ | Movimentação linear no NavMesh, sem checagens físicas de colisão local. |
| **LOD 3 (Mínima/Sono)** | $> 250\text{ m}$ (fora de combate) | Ocioso em Zona Distante | $0.2\text{ Hz}$ (a cada 5s) | Congelamento de raycasts; apenas avanço de coordenada de patrulha. |

---

### Pilar 4: Varredura Espacial Centralizada em Cache Único
No SAIN original, cada bot no esquadrão roda sua própria rotina de `Physics.OverlapBoxNonAlloc` (raio de 35m) a cada 100ms para encontrar cobertura (`CoverFinderComponent.cs:112-200`). Um grupo de 4 bots gera até 40 varreduras de colisão por segundo varrendo os mesmos objetos idênticos.

**A Solução Cortex:**
* O **Squad Coordinator** realiza uma **única consulta espacial** para o centro do esquadrão.
* Os pontos de abrigo e vértices de parede são indexados em uma lista compartilhada do esquadrão.
* Os membros recebem seus slots de cobertura via ponteiros diretos, eliminando 75% a 85% dos testes de física no PhysX.

---

### Pilar 5: Raycasting de Visão com Frustum Culling Prévio
O SAIN Multithread agenda dezenas de raios no Unity Jobs (`RaycastCommand.ScheduleBatch`), mas dispara raios para partes do corpo mesmo quando o inimigo está 180° atrás do bot (`VisionRaycastJob.cs:255-272`).

**O Filtro de 3 Estágios do Cortex (Antes de alocar raios no Job):**
1. **Filtro de Distância (Esfera Máxima):** Se a distância for superior ao alcance visual atual (ajustado por clima/noite), rejeição imediata (0 raios).
2. **Frustum Culling por Produto Escalar (`Vector3.Dot`):**
   $$\cos(\theta) = \vec{LookDir} \cdot \frac{\vec{TargetPos} - \vec{BotPos}}{\|\vec{TargetPos} - \vec{BotPos}\|}$$
   Se o alvo estiver fora do cone de visão periférica (ex: ângulo $> 65^\circ$ sem ter ouvido ruído), o teste é descartado imediatamente na matemática vetorial da CPU (custo desprezível de 1 instrução assembly).
3. **Teste de Setor Ocluso (Room Occlusion):** Se ambos estão em cômodos diferentes sem portal ou janela interligada, nenhum raio é despachado.
* **Economia:** Redução de até 70% na quantidade de raios de visão submetidos à GPU/Jobs por segundo.

---

### Pilar 6: Watchdog de Frame Time (Disjuntor de Segurança)

Para blindar totalmente o framerate do jogador contra picos anômalos, o loop mestre do TRL-Cortex monitora seu próprio consumo com timers de alta precisão:

```csharp
long startTicks = Stopwatch.GetTimestamp();
double budgetMs = 1.2; // Teto rígido para o frame

for (int i = 0; i < pendingTasks.Count; i++)
{
    // Verifica se já consumiu o orçamento máximo do frame
    if ((Stopwatch.GetTimestamp() - startTicks) * TicksToMs >= budgetMs)
    {
        // Interrompe imediatamente tarefas não-críticas
        PostponeRemainingTasksToNextFrame(i);
        break;
    }
    
    pendingTasks[i].Execute();
}
```

Se o hardware do usuário estiver sob alta carga de renderização gráfica, o Cortex detecta e **desacelera automaticamente tarefas secundárias**, priorizando a taxa de quadros e a fluidez dos controles do jogador humano.

---

## 4. Comparativo de Impacto no Desempenho

| Métrica | EFT Vanilla | SAIN (Original) | **TRL-Cortex (Meta)** |
| :--- | :--- | :--- | :--- |
| **Tempo na Main Thread (25 bots)** | $3.5\text{ a } 6.0\text{ ms}$ | $5.0\text{ a } 12.0\text{ ms}$ | **$\le 1.0\text{ ms}$** |
| **Alocações no GC por segundo** | $150\text{ a } 400\text{ KB/s}$ | $300\text{ a } 800\text{ KB/s}$ | **$\approx 0\text{ KB/s}$ (Zero GC)** |
| **Micro-stutters em início de combate** | Frequentes | Severos | **Inexistentes (Zero-Stutter)** |
| **Escalonamento em mapas pesados (Streets)** | Queda drástica de FPS | Perda de 25-40 FPS | **Perda inferior a 3-5 FPS** |
| **Concorrência de Física por Esquadrão** | Nenhuma | 4x varreduras redundantes | **1x varredura compartilhada** |

---

## 5. Conclusão

No **TRL-Cortex**, alta inteligência tática e alto desempenho não são metas concorrentes: são a mesma meta. Ao centralizar as tomadas de decisão pesadas, filtrar o que é redundante antes de tocar a física do Unity e orquestrar as fatias de tempo com precisão cirúrgica, o mod entrega combates inteligentes de alto nível mantendo a taxa de quadros alta e sem micro-travamentos.
