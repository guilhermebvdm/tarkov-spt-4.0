---
title: Arquitetura Técnica — TRL-VolumetricSmoke
date: 2026-09-25
status: 🟢 Vivo
authors: [guilhermebvdm, Antigravity]
---

# Arquitetura Técnica — TRL-VolumetricSmoke
## Sistema Híbrido de Fumaça Volumétrica e Dinâmica de Fluidos

---

## 1. Visão Geral e Motivação

As granadas de fumaça (como M18 e RDG-2) no *Escape from Tarkov* sofrem de limitações técnicas crônicas:
* **Efeito visual datado:** Emissão de sprites 2D (*billboards*) translúcidos que giram com a câmera, cortam bruscamente no piso e atravessam paredes (*clipping*).
* **"Pop" instantâneo:** A nuvem surge de forma quase imediata e não orgânica em vez de um jato de gás sob pressão que se acumula gradualmente.
* **Estática perante o ambiente:** A fumaça não é deslocada pelo vento da cena nem reage fisicamente a impactos balísticos ou explosões.
* **Desacoplamento visual vs IA:** A inteligência artificial dos bots enxerga o mundo através de uma esfera analítica invisível que não acompanha fielmente a geometria visual da nuvem.

O projeto **`TRL-VolumetricSmoke`** propõe uma reformulação profunda desse subsistema através de uma **arquitetura híbrida (Dual-Mode)**:
1. **Modo Volumétrico Interativo (Estilo CS2):** Renderização via *Raymarching* volumétrico em Compute Shader sobre um grid tridimensional de voxels, sensível ao vento e perfurável por projéteis (direcionado a GPUs médias/altas).
2. **Modo Clássico Otimizado (Fallback Leve):** Substituição das curvas do sistema de partículas original por emissão gradual e dispersão física de vento, com zero impacto adicional em GPU/VRAM (direcionado a GPUs de entrada, como GTX 1050 Ti).
3. **Consistência Absoluta:** Envelope geométrico de proteção e oclusão de IA perfeitamente alinhados, garantindo paridade em sessões cooperativas no **Fika**.

---

## 2. Diagnóstico da Fumaça Vanilla (Assembly EFT)

A inspeção do código descompilado do jogo revela que a fumaça opera em três camadas totalmente separadas:

```mermaid
flowchart TD
    subgraph Logica ["Lógica da Granada (Tempo & Colisão)"]
        SG["SmokeGrenade.cs"] --> Area["SphereCollider (_emissionArea)"]
        SG --> Curve["_sizeOverTime (AnimationCurve)"]
    end

    subgraph Visual ["Renderização Gráfica (Partículas 2D)"]
        GE["GrenadeEmission.cs"] --> PS["ParticleSystem (Shuriken Billboards)"]
        GE --> MBOIT["Moment-Based Order Independent Transparency"]
        GE --> Fill["_fillSystem (Extrusão simples por Raycasts)"]
    end

    subgraph IA ["Oclusão de Visão dos Bots"]
        BSVS["BotsSmokesVisionSystem.cs"] --> Ray["IsRayIntersectAnySmoke (Raio vs Esfera)"]
        Ray --> G542["GClass542.cs (method_5 e method_6)"]
        G542 --> Modif["BotSmokeGrenade.SmokeModif (Cegueira)"]
    end
```

### 2.1. O Ciclo de Vida da Granada
* **Classe:** [SmokeGrenade.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs) e [SmokeGrenadeSettings.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenadeSettings.cs).
* Ao detonar (`OnExplosion`), executa a corrotina `EmissionAreaHandler(2f)`: a cada 2 segundos, avalia a curva `_sizeOverTime` e redimensiona o transform de um [SphereCollider Area](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L30).
* O colisor é desvinculado do pai (`parent = null`) e permanece fixo no espaço, mesmo que a fumaça visual seja carregada por forças externas.

### 2.2. A Renderização Visual
* **Classe:** [GrenadeEmission.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/GrenadeEmission.cs).
* Controla três subsistemas de partículas: `_particleSystem`, `_crucialSystems` e `_fillSystem`.
* Embora exista o método `UpdateExternalForces(indoor)` ativando forças externas quando em ambiente externo (`!indoor`), o efeito nas partículas é puramente visual e cosmético; a nuvem não se desloca de forma coerente.

### 2.3. Oclusão da IA (Visão dos Bots)
* **Classes:** [BotsSmokesVisionSystem.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/EFT/BotsSmokesVisionSystem.cs), [BotSmokeGrenade.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/BotSmokeGrenade.cs) e [GClass542.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/GClass542.cs).
* O método `BotsSmokesVisionSystem.IsRayIntersectAnySmoke(...)` testa matematicamente se o vetor de visão entre o bot e o alvo cruza o segmento da esfera:
  ```csharp
  smethod_0(from, to, item.WorldPosition, item.WorldRadiusSqr, out intersectionPoint)
  ```
* Se cruzar, [GClass542.cs:L386](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/GClass542.cs#L386) calcula a profundidade de penetração na esfera e atenua `visibilityChangeSpeedK`. **A IA não faz leitura de pixels ou texturas; ela depende exclusivamente da geometria esférica.**

---

## 3. Arquitetura da Solução Híbrida (Dual-Mode)

Para atender tanto a jogadores com hardware entusiasta quanto àqueles com GPUs de entrada (ex: GTX 1050 Ti de 4GB VRAM), o mod implementa dois caminhos de renderização controlados via BepInEx ConfigurationManager (tecla **F12**):

```mermaid
flowchart TD
    Detonacao["Detonação da Granada (OnExplosion)"] --> CoreSync["Camada Comum: Vento Global + Colisor da IA"]
    CoreSync --> Decision{"Modo Configurado no F12"}
    
    Decision -->|"Enable Volumetric Smoke = true"| VolMode["Preset Volumétrico (CS2 Style)"]
    Decision -->|"Enable Volumetric Smoke = false"| LowMode["Preset Clássico Otimizado (Low-End)"]
    
    subgraph VolModePlan ["Pipeline Volumétrico (GPU Média / Forte)"]
        VM1["Ocultar ParticleSystem original"]
        VM2["Instanciar Bounding Box (Cubo 12 triângulos)"]
        VM3["Simulação de Grid 3D de Voxels (32x32x32)"]
        VM4["Shader de Raymarching em Half-Resolution"]
        VM5["Interação com Balas (Carving no Grid)"]
    end
    
    subgraph LowModePlan ["Pipeline Otimizado (GTX 1050 Ti)"]
        LM1["Ajustar curvas do ParticleSystem nativo"]
        LM2["Emissão gradual (startSize baixo + rate progressivo)"]
        LM3["Força externa aplicada ao ParticleSystem pelo Vento"]
        LM4["Zero impacto extra de GPU / VRAM"]
    end
```

### Tabela Comparativa de Presets

| Característica | Preset Volumétrico (CS2) | Preset Clássico Otimizado |
|---|---|---|
| **Público Alvo** | RTX 2060 / 3060 / 4070+ | GTX 1050 Ti / 1650 / iGPU |
| **Tecnologia** | Raymarching 3D + Compute Shader | Unity `ParticleSystem` (Custom Curves) |
| **Crescimento** | Gradual (Expansão no Grid 3D) | Gradual (Curva `_sizeOverTime`) |
| **Vento** | Deslocamento da Bounding Box e densidade | Deslocamento de partículas e emissor |
| **Interação com Tiros** |  Balas abrem furos momentâneos | ❌ Sem furos (textura contínua) |
| **Custo de GPU** | ~5% a 8% (consome folga ociosa) | **0%** (idêntico ao jogo base) |
| **Custo de CPU** | Desprezível (< 0.05 ms) | Desprezível |

---

## 4. Dinâmica de Dispersão e Balística da Fumaça (Física Realista)

O comportamento de dispersão do mod replica a termodinâmica e a mecânica dos fluidos de uma granada fumígena militar real (como a M18 ou RDG-2):

```mermaid
flowchart LR
    A["1. Jato do Bocal
    (Velocidade direcional da lata)"] --> B["2. Arrasto do Ar
    (Freia em ~1 metro)"]
    B --> C["3. Empuxo Térmico (+Y)
    (Gás quente curva para cima)"]
    C --> D{"Ambiente"}
    D -->|Indoor / Sem Vento| E["Coluna vertical + Colchão no teto"]
    D -->|Outdoor / Vento Forte| F["Cortina tática horizontal/diagonal"]
```

### 4.1. Orientação da Lata e Jato Inicial do Bocal
Quando a granada atinge o solo e seu `Rigidbody` cessa o movimento, ela repousa deitada ou inclinada. O bocal de exaustão coincide com o eixo local superior do modelo (`grenade.transform.up`).
* **Vetor de Injeção:** A fumaça não surge como uma esfera concêntrica, mas como um jato cônico pressurizado disparado na direção em que a lata repousa:
  $$\vec{V}_{saida} = \text{grenade.transform.up} \cdot v_{jato}$$
* Esse jato inicial possui alta velocidade (ex: $3.5\text{ a }5.0\text{ m/s}$) e diâmetro reduzido, projetando-se inicialmente rente ao chão ou na horizontal.

### 4.2. A Curva Física de Transição (Horizontal para Vertical)
Conforme a fumaça se distancia do bocal, a interação de forças altera sua trajetória de forma suave:
$$\vec{V}_{fumaca}(t) = \underbrace{\vec{V}_{saida} \cdot e^{-k_{arrasto} \cdot t}}_{\text{Jato inicial freia rapidamente}} + \underbrace{\vec{UP} \cdot F_{termico}}_{\text{Empuxo: curva para cima}} + \underbrace{\vec{V}_{vento}}_{\text{Arrasto do vento (se outdoor)}}$$

1. **0.0s a 0.5s (Jato Linear):** A inércia da queima química predomina, e o gás percorre cerca de 1 metro na direção da lata.
2. **0.5s a 1.5s (A Curva Orgânica):** O atrito com o ar freia a velocidade horizontal. Simultaneamente, o empuxo térmico (o gás de queima química é muito mais quente e menos denso que o ar atmosférico) gera uma aceleração vertical ascendente ($+Y$). **Essa transição cria a curva visual natural da fumaça saindo do chão e subindo em arco.**
3. **Após 2.0s (Dispersão Plena):** A velocidade inicial do bocal decai a zero; a nuvem passa a ser guiada exclusivamente pelo empuxo, pelas correntes de ar ou pelo confinamento do teto.

### 4.3. Detecção Nativa de Ambiente: Fechado (*Indoor*) vs Aberto (*Outdoor*)
O mod utiliza o sistema de zoneamento nativo de ambiente do EFT, implementado em [GrenadeEmission.cs:L243-L247](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/GrenadeEmission.cs#L243-L247):
```csharp
if (EnvironmentManager.Instance != null)
{
    EnvironmentType env = EnvironmentManager.Instance.GetEnvironmentByPos(grenade.transform.position);
    bool isIndoor = (env == EnvironmentType.Indoor);
}
```
* **Outdoor (`isIndoor == false`):** A fumaça recebe 100% da influência do vetor de vento da cena.
* **Indoor (`isIndoor == true`):** A força do vento é forçada a zero ($\vec{V}_{vento} = \vec{0}$). Adicionalmente, um raycast vertical curto (`Physics.Raycast(pos, Vector3.up, out hit, 10f)`) detecta a altura do teto para modular o espalhamento.

### 4.4. Cenários de Comportamento Tático

#### Cenário A: Ambiente Fechado (*Indoor*) ou Pouco Vento
* **Dinâmica:** Sem vento para arrastar a fumaça horizontalmente, o empuxo térmico faz o gás subir em coluna vertical próxima à granada.
* **Efeito "Cogumelo" e Colchão de Teto:** Ao colidir com o teto da sala ou corredor, a fumaça é forçada a se expandir radialmente pelas paredes, resfriando-se e descendo lentamente para formar um colchão espesso que preenche o cômodo de cima para baixo.

#### Cenário B: Vento Forte (*Outdoor*) — Cortina Tática
* **Dinâmica:** Em mapas abertos (Woods, Shoreline, Lighthouse), o vento lido de `TOD_Sky.Instance.Components.Wind` sobrepõe o empuxo vertical:
  ```csharp
  Vector3 windVector = TOD_Sky.Instance.Components.Wind.WindDirection * TOD_Sky.Instance.Components.Wind.WindSpeed;
  ```
* **Efeito Cortina:** A força horizontal "deita" a coluna de fumaça, arrastando o volume na diagonal e ao longo do solo. Isso forma uma verdadeira **cortina de fumaça tática** na mesma direção do vento, ideal para travessias e coberturas militares.

### 4.5. Implementação Técnica nos Dois Presets

| Parâmetro | Preset Volumétrico (CS2 / Compute Shader) | Preset Clássico Otimizado (GTX 1050 Ti) |
|---|---|---|
| **Origem do Jato** | Ponto do bocal injetando densidade no grid 3D (`pos + up * 0.1f`). | Emissor de partículas com `Shape: Cone` alinhado ao eixo `transform.up`. |
| **Arrasto e Curva** | Vetor de advecção inicial desacelerado no buffer de velocidade do fluido + força $+Y$. | `startSpeed` inicial alto, com curva `Limit Velocity over Lifetime` e aceleração positiva em `Force over Lifetime` ($+Y$). |
| **Resposta ao Vento** | Vetor $\vec{V}_{vento}$ somado à advecção do Compute Shader (somente se `!isIndoor`). | Módulo `externalForces` ativado no `ParticleSystem` (somente se `!isIndoor`). |
| **Colisor da IA** | [SphereCollider Area](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L30) transladado gradualmente no mesmo vetor do centro de massa do volume. | Mesma translação síncrona no colisor da IA, garantindo paridade total. |

### 4.6. Resolução do "Pop" Instantâneo
* O tempo padrão para a fumaça atingir volume pleno é calibrado para **6.0 segundos** (configurável entre 1s e 15s via `SmokeGrowthDuration`).
* No primeiro segundo, a granada emite uma coluna estreita e veloz (simulando a pressão de saída do bocal).
* Do segundo 1 ao 6, o volume expande até atingir o raio máximo estabelecido por `_initialRadius * _radiusMultiplier`.
* O colisor da IA acompanha essa curva, eliminando o problema vanilla onde a IA fica cega instantaneamente no milissegundo zero.

---

## 5. Renderização Volumétrica sem Modelagem 3D

Para viabilizar a tecnologia sem necessidade de ferramentas como Blender, adota-se um pipeline 100% procedural e matemático:

### 5.1. A Bounding Box Procedural
* Gerada via C# no BepInEx através de `GameObject.CreatePrimitive(PrimitiveType.Cube)` ou criação direta de `Mesh` com 12 triângulos.
* O cubo engloba o volume total que a fumaça pode ocupar ($8\text{m} \times 4\text{m} \times 8\text{m}$). O shader só processa fragmentos dentro desse volume delimitador.

### 5.2. O Grid de Densidade (Voxels)
* Alocação de uma `RenderTexture` 3D (formato `RHalf` ou `R8`) ou `ComputeBuffer` de dimensões **$32 \times 32 \times 32$** (total de 32.768 células).
* Cada célula armazena a densidade local $\rho \in [0.0, 1.0]$.
* A simulação de difusão e expansão roda em um **Compute Shader** leve a cada frame.

### 5.3. Interação com Balas e Explosões (*Carving*)
* **Interceptação Balística:** Quando o jogador ou um bot dispara, o método de balística do EFT gera a trajetória do projétil.
* Se a linha cruzar a Bounding Box, o C# dispara uma chamada no Compute Shader:
  ```hlsl
  [numthreads(8, 8, 8)]
  void CarveBulletHole(uint3 id : SV_DispatchThreadID) {
      float distToRay = DistancePointToSegment(GetWorldPos(id), RayStart, RayEnd);
      if (distToRay < HoleRadius) {
          DensityBuffer[id] = max(0.0, DensityBuffer[id] - CarveStrength);
      }
  }
  ```
* O Compute Shader zera a densidade das células no túnel do tiro. Conforme novas iterações de difusão acontecem, a fumaça ao redor preenche o buraco organicamente em 1 a 2 segundos.
* **Granadas HE:** Uma explosão zera uma esfera inteira do grid por 2 a 3 segundos, simulando a onda de choque de despressurização.

> [!NOTE]
> **Por que a IA não quebra com os buracos de bala?**
> Como a IA avalia apenas o `SphereCollider` analítico, ela continuará considerando a fumaça opaca. Isso permite que o jogador humano abra "janelas" táticas com disparos para observar inimigos sem que a IA faça o mesmo cálculo pesado, preservando performance e jogabilidade.

---

## 6. Modelo de Desempenho e Otimizações Críticas

O Escape from Tarkov é predominantemente limitado por **CPU / Memória** (física, scripts de IA e thread principal do Unity). Portanto, GPUs intermediárias frequentemente possuem margem ociosa (*headroom* de 25% a 40%).

Para garantir que o Raymarching não cause perdas inaceitáveis de quadros:

1. **Raymarching em Half-Resolution:**
   * A renderização volumétrica é processada em um *Render Target* de **metade da resolução da tela** (ex: 720p em monitor 1440p).
   * O resultado é composto na imagem final através de um filtro de *Bilateral Upsampling*, que lê o Depth Buffer da câmera para manter as bordas dos modelos e armas nítidas.
   * **Ganho:** Reduz o custo de processamento de raios em **75%**.

2. **Early Ray Termination:**
   * O raio avança pelo volume acumulando opacidade:
     $$\alpha_{acc} = \alpha_{acc} + (1.0 - \alpha_{acc}) \cdot \rho_{passo}$$
   * No momento em que $\alpha_{acc} \ge 0.98$, o loop do shader é interrompido imediatamente para aquele pixel (*break*), poupando amostragens desnecessárias no interior denso da nuvem.

3. **Número Adaptativo de Passos:**
   * Máximo de 32 a 48 passos de amostragem no interior da Bounding Box.

---

## 7. Compatibilidade em Rede e Co-op (Fika)

Em partidas cooperativas através do mod **Fika**:
* O pacote de rede [FikaClientSmokeGrenade.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/fika-plugin/Fika.Core/Main/ClientClasses/FikaClientSmokeGrenade.cs#L7) transmite apenas dados de física da granada (`GrenadeDataPacketStruct` contendo posição, rotação e velocidade).
* **Zero tráfego extra de rede:** O grid de voxels e as partículas são simulados 100% no cliente de cada jogador.
* **Paridade de Proteção:** Como o vetor de vento de `TOD_Sky` é sincronizado pelo clima da raid, ambos os jogadores (mesmo com presets gráficos diferentes) verão a fumaça cobrir exatamente a mesma área geográfica.

---

## 8. Roteiro de Implementação Sugerido

O desenvolvimento pode ser decomposto nos seguintes passos de backlog:

1. **Backlog 001 — Core da Física e Expansão Gradual:**
   * Interceptar [SmokeGrenade.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs).
   * Implementar a curva de crescimento suave (1s a 6s) e desacoplar o colisor.
   * Acoplar o vetor de vento de `TOD_Sky` à translação da área da IA.
2. **Backlog 002 — Otimização do Modo Clássico (Low-End Fallback):**
   * Ajustar prefabs de [GrenadeEmission.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/GrenadeEmission.cs).
   * Suavizar partículas 2D para eliminar corte com a geometria e aplicar aceleração do vento.
3. **Backlog 003 — AssetBundle e Pipeline Volumétrico (CS2):**
   * Compilar Shader de Raymarching e Compute Shader em AssetBundle Unity.
   * Carregar bundle via C# e gerenciar ciclo de vida da Bounding Box.
4. **Backlog 004 — Interatividade Balística e Ajuste Fino:**
   * Hookar trajetórias de projéteis para cavar no buffer de densidade.
   * Configuração de meia resolução e acabamento das propriedades F12.
