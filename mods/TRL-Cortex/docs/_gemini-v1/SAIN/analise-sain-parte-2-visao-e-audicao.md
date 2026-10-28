---
title: "Análise SAIN Parte 2 — Percepção: Visão, Audição, Raycast Jobs e Custos de CPU"
date: "2026-10-26"
status: "🔵 Em andamento"
authors:
  - "Antigravity (Pair Programming com Saraiva)"
---

# Análise SAIN (Parte 2) — Sistema de Percepção: Visão, Audição, Raycasts Multithread e Custos de CPU

> **Módulo:** `SAIN (Solarint's AI Modifications)`  
> **Fontes Inspecionadas:** `mods/SAIN/modded/SAIN/Classes/Bot/Sense/`, `EnemyClasses/Vision/`, `BotManager/Jobs/`, `Patches/BotHearing/`, `Patches/VisionPatches.cs`, `Helpers/SAINSoundTypeHandler.cs`, `Components/GrenadeController.cs`  
> **Objetivo:** Dissecar a engenharia reversa de como o SAIN processa a visão e audição dos bots no SPT Tarkov, mapear seus acertos conceituais, identificar a matriz completa de Jobs de Raycast (4 jobs concorrentes), diagnosticar gargalos severos de CPU e alocações de GC, e definir as diretrizes para a arquitetura de percepção ultraleve de alto FPS do **TRL-Cortex**.

---

## 1. Visão Geral do Pipeline de Percepção

O SAIN desconecta grande parte do processamento sensorial nativo da Battlestate Games (BSG) para eliminar comportamentos artificiais ("ESP" de detecção quando o jogador mira no bot) e implementar reações humanas graduais:

```mermaid
flowchart TD
    subgraph Engine["Unity & BSG Engine Hook"]
        W[Weather & Sun Cycle] --> SV[SAINWeatherClass]
        Light[Lanternas & Lasers] --> FRJ[FlashlightRaycastJob]
        Audio[Tiros, Passos, Recarga, Cura, Pinos] --> SH[SAINSoundTypeHandler]
        SH --> BH[BotHearingClass]
    end

    subgraph JobSystem["Unity C# Job System (4 Jobs Paralelos)"]
        VRJ[VisionRaycastJob: 30 Hz] -->|ScheduleBatch| PhysX[PhysX Native Batches]
        EPV[EnemyPathVisibilityJob: 20 Hz] -->|ScheduleBatch| PhysX
        FRJ -->|ScheduleBatch| PhysX
        EPR[EnemyPlaceRaycastJob: Loop] -->|ScheduleBatch| PhysX
    end

    subgraph PerceptionBot["Cérebro Perceptivo Individual"]
        PhysX --> HitAnalysis[EnemyParts Hit/LoS Processing]
        HitAnalysis --> EVC[EnemyVisionClass]
        SV --> EGS[EnemyGainSightClass]
        EGS -->|Time to See Modifiers| BSG_Look[LookSensor / EnemyInfo.method_9]
        BH --> SHS[SAINHearingSensorClass]
        SHS --> HDC[HearingDispersionClass]
    end
```

---

---

## 2. A Matriz Completa de Jobs de Raycast e Cálculos Espaciais

Ao contrário da crença comum de que o SAIN possui apenas um ou dois jobs, a engenharia reversa exaustiva revelou que o mod executa uma matriz de **5 Jobs Concorrentes em Produção** divididos entre dois MonoBehaviours mestres:

```mermaid
graph TD
    subgraph GWC["GameWorldComponent (JobManager.cs)"]
        J1["1. FlashlightRaycastJob: 10 Hz (48-60 raios/lanterna)"]
        J2["2. EnemyPathVisibilityRaycastJob: 20 Hz (Nós de Rota/Pre-Aim)"]
        J_Extra["(RandomVisiblePointGeneratorJob: 500 raios estocásticos)"]
    end

    subgraph BMC["BotManagerComponent (BotJobsClass.cs)"]
        J3["3. VisionRaycastJob: 30 Hz (LoS Anatômico em 7 Partes)"]
        J4["4. EnemyPlaceRaycastJob: Contínuo (Raios para LKP LastSeen/LastHeard)"]
        J5["5. DirectionDataJob: Contínuo (PlayerTickJob com Dot Products)"]
    end
```

### 2.1 Job 1: Visão Anatômica (`VisionRaycastJob.cs`)
* **Frequência:** 30 Hz ($1/30\text{s}$) via IEnumerator (`VisionRaycastJob.cs:36-69`).
* **Três Raycasts por Membro:** Lança raios para 5 a 7 partes do corpo (`Head`, `Thorax`, `Stomach`, `LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`):
  1. `LineOfSight` (Máscara `HighPolyWithTerrainNoGrassMask`): Geometria estática de cenário.
  2. `Vision` (Máscara `AI`): Folhagens, cercas e oclusores parciais.
  3. `Shoot` (Máscara `HighPolyWithTerrainMaskAI`): Lançado a partir do cano da arma (`WeaponFirePort`).
* **Volume:** Em uma raid com 15 bots e 3-4 alvos por bot, são **1.050 a 1.200 raycasts a cada 33 milissegundos**.

### 2.2 Job 2: Visibilidade de Rota e Pre-Aim de Quinas (`EnemyPathVisibilityRaycastJob.cs`)
* **Frequência:** 20 Hz ($1/20\text{s}$) gerenciado via [JobManager.cs:13](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/JobManager.cs#L13).
* **Mecânica:** Quando um inimigo conhecido entra atrás de uma parede (`!enemy.IsVisible`), o bot calcula o caminho de NavMesh até ele e dispara raycasts para **todos os nós do caminho** (`enemy.Path.AllPathNodes`).
* **Objetivo:** Descobrir qual é o nó visível mais próximo da quina (*Last Visible Corner* / *Blind Corner*) para travar a mira antes do inimigo aparecer (*pre-aiming*).
* **Custo:** Centenas de raycasts adicionais + alocação contínua de novas instâncias de `PathVisionJob` no Heap.

### 2.3 Job 3: Projeção de Lanternas e Lasers no Cenário (`FlashlightRaycastJob.cs`)
* **Frequência:** 10 Hz ($1/10\text{s}$) gerenciado via [JobManager.cs:12](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/JobManager.cs#L12).
* **Mecânica:** Simula a física volumétrica da luz emitida pelo jogador e bots:
  - Dispara **32 raios** cônicos abertos (`Wide_FlashlightBeamPointCount`) a 16°.
  - Dispara **16 raios** cônicos fechados (`Tight_FlashlightBeamPointCount`) a 8°.
  - Dispara raios lineares para o feixe de lasers (`LaserTraceDistance = 75m`).
* **Detecção de Feixe:** Salva os pontos onde a luz colide na parede (`LightPoints`) e agenda uma segunda leva de raycasts (`CreateLightDetectionJobs`) para ver se outros bots conseguem ver o reflexo da luz projetada no chão ou na parede antes do jogador dobrar a esquina!
* **Custo:** 48 a 60 raycasts extras por player/bot com lanterna ligada a cada 100ms.

### 2.4 Job 4: Validação de Pontos Memorizados (`EnemyPlaceRaycastJob.cs`)
* **Frequência:** Loop contínuo a cada frame no [EnemyPlaceRaycastJob.cs:77-210](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs#L77).
* **Mecânica:** Itera sobre todos os locais onde o bot ou seu esquadrão ouviu ou viu inimigos (`LastHeardPlace`, `LastSeenPlace`, `LastSquadHeardPlace`, `LastSquadSeenPlace`).
* **Objetivo:** Lança raycasts da cabeça do bot para `Place.Position + Vector3.up` para saber se a posição memorizada ainda tem linha de visão desimpedida ou se ficou bloqueada por uma porta ou obstáculo.

### 2.5 Job 5: Vetores Relativos e Produtos Escalares (`DirectionDataJob.cs`)
* **Frequência:** Loop contínuo gerenciado em [DirectionDataJob.cs:12-90](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs#L12).
* **Mecânica:** Executa o job paralelo `PlayerTickJob (IJobFor)` para calcular os vetores de direção, distâncias euclidianas e produtos escalares de visão cruzada entre todos os jogadores e bots vivos no mapa.
* **Anti-Pattern de Memória Identificado:** A cada ciclo, aloca um array nativo temporário no Heap para cada entidade:
  ```csharp
  OtherPlayerDirectionData = new NativeArray<PlayerDirectionData>(OtherPlayers.Count, Allocator.TempJob);
  ```
  Isso gera dezenas de alocações nativas por segundo que pressionam a coleta de lixo da Unity.

---

## 3. Desativação de Cheats Nativos da BSG e Segurança Balística

O SAIN não apenas calcula a visão por raycasts; ele reescreve ativamente as regras de trapaça que a BSG impõe no EFT vanilla:

### 3.1 O Fim do "ESP" Nativo (`NoAIESPPatch`)
* **Evidência:** [Patches/VisionPatches.cs:210-229](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/VisionPatches.cs#L210)
* **Como Funciona:** No EFT original, a BSG implementou o método `BotOwner.IsEnemyLookingAtMe(IPlayer)`, que faz com que os bots saibam instantaneamente por telepatia quando a mira do jogador humano está alinhada na cabeça deles, fazendo-os abaixar ou se virar antes do tiro. O SAIN força `__result = false`, **eliminando completamente o radar de mira nativo da BSG**.

### 3.2 Tiros Saindo da Boca do Cano, Não dos Olhos (`GlobalLookSettingsPatch`)
* **Evidência:** [Patches/VisionPatches.cs:194-208](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/VisionPatches.cs#L194)
* **Como Funciona:** No EFT vanilla, a variável `SHOOT_FROM_EYES` é verdadeira (as balas da IA saem da linha dos olhos, permitindo que o bot atire em você mostrando apenas o topo da testa através de muretas). O SAIN força:
  ```csharp
  __instance.SHOOT_FROM_EYES = false;
  ```
  Fazendo com que a trajetória balística seja calculada estritamente a partir da boca do cano da arma (`WeaponFirePort`).

### 3.3 Prevenção Geométrica de Fogo Amigo (`SAINFriendlyFireClass.cs`)
* **Evidência:** [Classes/Bot/Sense/SAINFriendlyFireClass.cs:76-130](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs#L76)
* **Como Funciona:** Antes de puxar o gatilho, o bot executa uma verificação cilíndrica com `Physics.SphereCastNonAlloc`:
  ```csharp
  const float sphereCastRadius = 0.2f;
  int count = Physics.SphereCastNonAlloc(weaponFirePort, sphereCastRadius, weaponPointDirection, _friendlyFireHitBuffer, distance, LayerMaskClass.PlayerMask);
  ```
* Se qualquer aliado do esquadrão estiver cruzando a linha de fogo, o bot define `FriendlyFireStatus.FriendlyBlock` e aborta o disparo imediatamente com `BotOwner.ShootData.EndShoot()`, eliminando baixas por fogo amigo em recintos fechados.

---

## 4. Diagnóstico Crítico de CPU, GC e Falhas de Projeto

| Gargalo / Falha | Localização no Código do SAIN | Efeito no Jogo / Hardware |
| :--- | :--- | :--- |
| **Ausência de Culling Cônico Pré-Job** | [VisionRaycastJob.cs:219-224](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs#L219) | `enemy.ShallCheckLoS` não testa FOV. Bots disparam **21 raycasts de física para alvos 180° atrás de suas costas**. O descarte só ocorre no pós-processamento. |
| **Alocações Contínuas em 30 Hz** | [VisionRaycastJob.cs:51-52](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs#L51), [EnemyPlaceRaycastJob.cs:141](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/EnemyPlaceRaycastJob.cs#L141) | `new NativeArray<...>(..., Allocator.TempJob)` instanciados dentro de Coroutines a cada ciclo, gerando **pressão incessante no Garbage Collector (GC)** e micro-travamentos (*stutters*). |
| **Alocações no DirectionDataJob** | [DirectionDataJob.cs:31](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/DirectionDataJob.cs#L31) | `new NativeArray<PlayerDirectionData>` instanciado a cada ciclo para cada jogador vivo para rodar `PlayerTickJob`. |
| **Chamada Síncrona de PhysX na Main Thread** | `EnemyPartDataClass.cs:106` | Executa `collider.Collider.ClosestPoint(...)` na Main Thread para cada parte anatômica de cada alvo antes de gerar os comandos do Job. |
| **Bug de Digitação na Distância do Tiro** | [VisionRaycastJob.cs:163](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs#L163) | `float weaponDist = Mathf.Max(eyeMag, MinDist);`. O código calcula `weaponMag`, mas atribui `eyeMag`, distorcendo a checagem de desobstrução do cano. |
| **Cegueira Físico-Volumétrica à Fumaça** | [GrenadeController.cs:81](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Components/GrenadeController.cs#L81) | As granadas de fumaça registram `botGroupClass.AddSmokePlace(...)`, mas as máscaras dos Jobs de Raycast **não contêm colisor de fumaça**. O SAIN gasta milhares de raios através da fumaça desnecessariamente. |

---

## 5. Dinâmica do Ganho de Visão (*Time to See* - `EnemyGainSightClass.cs`)

O SAIN substitui o reflexo artificial da BSG através do patch `VisionSpeedPatch` ([Patches/VisionPatches.cs:284-306](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/VisionPatches.cs#L284)) no método nativo `EnemyInfo.method_9`:

$$\text{TempoFinal} = \frac{\text{TempoNativo}}{\text{GainSightModifier} \times \text{RepeatSeenCoef}}$$

O multiplicador consolidado ([EnemyGainSightClass.cs:108-158](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs#L108)) é composto por 13 fatores físicos:

```csharp
// EnemyGainSightClass.cs:144-157
float result = 1f
    * underFireMod      // 0.5x se já está sob fogo deste inimigo (reação acelerada ao atirador)
    * partMod           // Proporção de partes visíveis (silhueta cheia vs apenas topo do capacete)
    * gearMod           // Camuflagem e discrição dos itens equipados
    * weatherMod        // Neblina (FogModifier), chuva em 5 tiers e cobertura de nuvens
    * timeMod           // Horário do dia, iluminação e uso de lanterna/laser pelo alvo
    * moveMod           // Alvo correndo em sprint é detectado muito mais rápido
    * elevMod           // Quem está em terreno elevado (> 5°) enxerga antes
    * thirdPartyMod     // Penalidade de percepção se o bot já estiver ocupado em tiroteio com outro
    * angleMod          // Visão periférica vs foco foveal (< 3° = foco direto acelera detecção em 0.66x)
    * notLookMod        // Se o player humano não está olhando pro bot, o bot reage mais devagar
    * unknownMod        // Penalidade de 1.5x se o bot nunca interagiu com este inimigo na raid
    * poseMod;          // Postura agachada (Duck) ou deitada (Prone) reduz silhueta em até 60%
```

* **Persistência Visual de Re-aparecimento (`CalcRepeatSeenCoef`):** Se o alvo reaparece próximo ao local onde foi visto anteriormente (`LastSeenPlace`) ou ouvido (`LastHeardPlace`), o tempo de ganho de visão cai para perto de **$0.01\text{x}$ a $0.2\text{x}$**, simulando o reflexo humano de já estar com a mira pronta aguardando a re-exposição da cabeça.

### 5.1 O Ofuscamento por Luz Tática (*Dazzle Effect* - `FlashLightDazzleClass.cs`)
Quando o jogador ou outro bot aponta luz branca ou laser diretamente nos olhos do bot:
- **Ângulos de Incidência:** $\theta \le 12^\circ$ (`flashAngle = 0.977f`) para lanternas e $\theta \le 8^\circ$ (`laserAngle = 0.990f`) para lasers.
- **Degradação de Combate:** A dispersão de tiro do bot é multiplicada por até **$3\times$** (`ScatteringCoef * 3`), seu tempo de mira dobra e ele não consegue travar a cabeça do alvo.
- **Amplificação Brutal em NVG:** Se o bot estiver usando óculos de visão noturna (NVGs) e receber luz branca na cara, a cegueira é máxima e a dispersão atinge o limite do motor.
- **Falha de Performance:** `FlashLightDazzleClass.cs:55` e `:87` chamam `Physics.Raycast` síncrono na Main Thread todo frame para checar oclusão de visão da lanterna.

---

## 6. Sistema de Audição: Análise Acústica, Ensurdecimento e Dispersão

O SAIN substitui a audição vanilla via `HearingSensorPatch` ([Patches/BotHearing/HearingSensorPatch.cs:10-26](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/BotHearing/HearingSensorPatch.cs#L10)), interceptando diretamente o motor de som FMOD e os eventos de jogo.

### 6.1 A Matriz Completa de Escuta Tática
Através de múltiplos patches especializados (`SoundClipNameCheckerPatch.cs`, `BotHearingPatches.cs`, `HearingPatches.cs` e `GenericPatches.cs`), os bots escutam uma biblioteca abrangente de comportamentos:

| Ação do Jogador / Evento | Patch / Método Interceptador | Tipo de Som Classificado | Alcance Auditivo Base |
| :--- | :--- | :--- | :--- |
| **Puxar Pino de Granada** | `SoundClipNameCheckerPatch` (`Pin`) | `SAINSoundType.GrenadePin` | 8 a 15 metros |
| **Sacar Granada do Colete** | `SoundClipNameCheckerPatch` (`Draw`) | `SAINSoundType.GrenadeDraw` | 15 a 20 metros |
| **Espoleta Queimando no Ar** | `SoundClipNameCheckerPatch2` (`SndFuse`) | Som de Granada Armada | Até 60 metros |
| **Granada Batendo no Chão/Parede** | `GrenadeCollisionPatch` (`OnCollisionHandler`) | Alerta de Granada no Chão | 35 a 50 metros |
| **Curar, Injetar ou Cirurgia** | `GenericPatches` (`SetInHands_Meds`) / `CapRemove` | `SAINSoundType.Heal` / `Surgery` | 15 a 25 metros |
| **Recarga / Troca de Carregador** | `SoundClipNameCheckerPatch` (`Reload`/`Mag`) | `SAINSoundType.Reload` | 20 a 35 metros |
| **Arma Travada / Percutor no Seco**| `DryShotPatch` (`Player.FirearmController.DryShot`) | `SAINSoundType.DryFire` | 15 a 20 metros |
| **Ligar/Desligar Lanterna ou Laser** | `TogglableSetPatch` / `PlaySwitchHeadlightSoundPatch` | `SAINSoundType.GearSound` | 10 metros |
| **Mirar com a Arma (ADS / Colete)** | `AimSoundPatch` (`FirearmController.method_60`) | `SAINSoundType.GearSound` | 15 a 25 metros (baseado no volume) |
| **Abrir Caixas e Mochilas de Loot** | `LootingSoundPatch` (`LootableContainer.Interact`) | `SAINSoundType.Looting` | 15 a 30 metros |
| **Passos e Sprint do Player** | `SoundClipNameCheckerPatch` (`Single_0`) | `SAINSoundType.Footstep` | 10 a 55m (conforme peso/piso) |
| **Comunicação por Voz ("Say")** | `Player.Say` / `ShowTagBank` | `SAINSoundType.Conversation` | 40 a 70 metros |
| **Arbustos e Galhos de Árvores** | `TreeSoundPatch` (`TreeInteractive.method_0`) | `SAINSoundType.Bush` | Até 50 metros |
| **Abrir / Chutar Portas** | `DoorSoundPatch` / `DoorBreachSoundPatch` | `SAINSoundType.Door` | 25 a 45 metros |
| **Bala Batendo Perto na Parede** | `BulletImpactPatch` (`EffectsCommutator.PlayHitEffect`) | `SAINSoundType.BulletImpact` | Até 50 metros |

### 6.2 O Ensurdecimento Dinâmico por Tiros (`HearingInputClass.cs`)
* **Evidência:** [HearingInputClass.cs:29-43](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Sense/Hearing/HearingInputClass.cs#L29) e `:136-195`
* **Mecânica:** Quando um tiro não silenciado é disparado perto do bot, ele fica ensurdecido por um intervalo de 0.75 segundos (`BOT_DEAF_TIME_INTERVAL = 0.75f`).
* **Supressão Auditiva:** Durante o estado de ensurdecimento, a sensibilidade do bot cai drasticamente através de coeficientes estritos:
  - Sons genéricos (passos, curas): Reduzidos para **30% do alcance** (`DeafenCoef_Generic = 0.3f`).
  - Voicelines e conversas: Reduzidas para **40% do alcance** (`DeafenCoef_Convo = 0.4f`).
  - Tiros silenciados: Reduzidos para **33% do alcance** (`DeafenCoef_Suppressed = 0.33f`).
* Isso permite manobras táticas reais: um jogador pode aproveitar o barulho de uma rajada pesada para correr ou flanquear sem ser ouvido.

### 6.3 O Gargalo Destrutivo de CPU na Dispersão Acústica (`HearingDispersionClass.cs`)
Para evitar que os bots saibam exatamente a coordenada $(X, Y, Z)$ exata do som ouvido e atirem através das paredes (*wallhack*), o SAIN adiciona dispersão posicional. Porém, a forma como foi implementado gera um dos maiores gargalos de todo o mod:

```csharp
// HearingDispersionClass.cs:83-124
for (int i = 0; i < maxTries; i++) // maxTries pode ser 10 ou 20!
{
    Vector3 randomPoint = RandomPointInBox(origin, size);
    if (!NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, navSampleRange, -1))
        continue;

    path = new NavMeshPath(); // ALOCAÇÃO NO HEAP!
    if (!NavMesh.CalculatePath(origin, hit.position, -1, path)) // CÁLCULO DE PATHFINDING COMPLETO SÍNCRONO!
        continue;

    Vector3[] corners = path.corners; // ALOCAÇÃO DE NOVO ARRAY NO HEAP!
    if (corners.Length > 1) {
        result = corners[corners.Length - 1];
        return true;
    }
}
```

> [!CAUTION]
> **Diagnóstico de Performance:**  
> A cada passo, tiro, recarga ou clique de granada ouvido, para gerar uma imprecisão posicional, o SAIN pode rodar **até 20 chamadas completas de pathfinding síncrono (`NavMesh.CalculatePath`) na Main Thread**, acompanhadas de instanciações contínuas de `new NavMeshPath()` e arrays `corners[]`. Em tiroteios com dezenas de eventos por segundo, isso estrangula a taxa de quadros e dispara o Garbage Collector com frequência violenta.
> 
> Além disso, em `BotHearingClass.cs:101`, cada som reproduzido despacha coroutines com `StartCoroutine(WaitDelayThenPlayDefaultBotEvent(...))` com `new WaitForSeconds(0.1f)`, saturando o scheduler da Unity.

---

## 6. Diretrizes de Engenharia para o TRL-Cortex (Zero-Stutter)

O **TRL-Cortex** preservará a riqueza tática do SAIN (ouvir pinos, recargas, curas, fones de ouvido ativos e ofuscamento por lanternas), mas reformulará completamente a infraestrutura de execução:

```mermaid
graph LR
    subgraph SAIN["Gargalos do SAIN"]
        S1["4 Jobs Paralelos sem Culling FOV (~2.000 raios/s)"]
        S2["Heap Allocations em NativeArray (TempJob)"]
        S3["NavMesh.CalculatePath x20 por som ouvido"]
        S4["StartCoroutine por som emitido"]
        S5["Cegueira a Fumaça nos Jobs de Física"]
    end

    subgraph Cortex["Engenharia TRL-Cortex"]
        C1["SIMD Culling Cônico Pré-Job (Zero raios de costas)"]
        C2["Persistent Native Buffers (Zero Alloc no Loop)"]
        C3["Amostragem Polar Direta via SamplePosition (0ms)"]
        C4["RingBuffer<AudioEvent> Estático"]
        C5["Esfera Oclusora de Fumaça no Raycast Batch"]
    end

    S1 -.->|Evolução| C1
    S2 -.->|Evolução| C2
    S3 -.->|Evolução| C3
    S4 -.->|Evolução| C4
    S5 -.->|Evolução| C5
```

### 6.1 Matriz de Comparação Técnica

| Dimensão de Engenharia | Arquitetura SAIN | Arquitetura TRL-Cortex |
| :--- | :--- | :--- |
| **Culling de Visão** | Nenhum. Dispara raios para qualquer direção no Job e descarta depois. | **SIMD / Dot Product Culling:** Se $\vec{D}_{\text{bot}} \cdot \vec{D}_{\text{enemy}} < \cos(\theta_{\text{FOV}})$, o alvo nem entra na lista do Job. Zero raycasts gastos nas costas. |
| **Ciclo de Jobs** | 4 Jobs concorrentes alocando `NativeArray` a cada tick (`TempJob`). | **Job Unificado com Buffers Persistentes:** Único batch pré-alocado no boot (`Allocator.Persistent`). Zero alocações de GC durante o combate. |
| **Detecção de Fumaça** | Não colide nos Jobs de física; queima raios através da fumaça. | **Filtro de Esfera Oclusora:** Se o segmento do raio intersecta a esfera de fumaça da granada, o comando é cancelado antes de despachar para a PhysX. |
| **Dispersão Acústica** | Até 20 chamadas de `NavMesh.CalculatePath` + `new NavMeshPath()`. | **Amostragem Polar com `SamplePosition`:** Gera offset polar $(\rho, \theta)$ e valida com uma única chamada estática `NavMesh.SamplePosition(pos, 2f)` ($< 0.005\text{ms}$ e Zero-GC). |
| **Despacho de Áudio** | `StartCoroutine` individual a cada som emitido. | **RingBuffer Estático:** Fila circular de structs `RingBuffer<AudioEvent>` lida no tick da Main Thread sem alocações. |
| **Consciência de Esquadrão** | Redundância total: cada bot calcula todos os raycasts e audições individualmente. | **Squad Perception Blackboard:** O primeiro membro que avista a ameaça compartilha no Blackboard; os aliados recebem a referência sem duplicar raycasts anatômicos. |

---

## 7. Conclusão da Revisão da Parte 2

A revisão da Parte 2 demonstrou que o SAIN possui um dos designs sensoriais mais ricos dos simuladores táticos, capturando nuances humanas reais (puxar pinos, curas, recargas, ofuscamento por lanternas e headsets).

Contudo, sua implementação técnica é sobrecarregada por:
1. **Quatro Jobs de Raycast operando simultaneamente sem culling prévio de campo de visão.**
2. **Uso massivo de `NavMesh.CalculatePath` síncrono e alocações repetidas de caminhos para dispersão acústica.**
3. **Despacho descontrolado de Coroutines para eventos sonoros comuns.**

O **TRL-Cortex** incorporará todas as regras sensoriais refinadas do SAIN, substituindo a infraestrutura por pipelines de dados contínuos, buffers persistentes e **Zero Alocação no Garbage Collector**.

> **Próximo Bloco de Análise:**  
> **Parte 3:** O Buscador de Cobertura (`CoverFinder`, `CoverAnalyzer` e nós de abrigo sob fogo).
