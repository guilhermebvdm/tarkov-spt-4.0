---
title: "Análise SAIN Parte 1 — Arquitetura, Injeção, Camadas e Ciclo de Vida"
date: "2026-10-26"
status: "🔵 Em andamento"
authors:
  - "Antigravity (Pair Programming com Saraiva)"
---

# Análise SAIN (Parte 1) — Arquitetura Global, Injeção, Camadas e Ciclo de Vida

> **Módulo:** `SAIN (Solarint's AI Modifications)`  
> **Fontes Inspecionadas:** `mods/SAIN/modded/SAIN/SAINPlugin.cs`, `Plugin/BigBrainHandler.cs`, `Plugin/SAINEnableClass.cs`, `Components/GameWorldComponent.cs`, `Components/BotManagerComponent.cs`, `Classes/BotManager/BotSpawnController.cs`, `Components/BotComponent.cs`, `Layers/`, `Patches/GameWorld/`  
> **Objetivo:** Mapear a arquitetura técnica global do SAIN, o pipeline de inicialização BepInEx, a orquestração de camadas no BigBrain (incluindo desativação cirúrgica de camadas vanilla), os MonoBehaviours de controle do GameWorld, a exclusão estrita de tipos de IA (`StrictExclusionList`), o ciclo de execução com time-slicing e a descoberta de stubs vazios de esquadrão.

---

## 1. Visão Geral da Arquitetura e Injeção

O SAIN é um mod Client C# BepInEx projetado para substituir o cérebro engessado e onisciente da BSG por uma árvore de tomada de decisão tática e reações físicas realistas.

Ao contrário de mods convencionais que injetam apenas patches pontuais, o SAIN estabelece uma **infraestrutura dual no GameWorld** através de dois componentes mestres:

```mermaid
flowchart TD
    subgraph Boot["Inicialização do Plugin (SAINPlugin.cs)"]
        Plugin[SAINPlugin.Awake] --> Presets[PresetHandler.Init: Carrega JSONs e Dificuldades]
        Plugin --> Patches[PatchManager: Ativa > 60 Patches Harmony]
        Plugin --> BBInit[BigBrainHandler.Init: Desativa Vanilla & Injeta SAIN]
    end

    subgraph World["Infraestrutura de Topo no GameWorld"]
        GWPatch[AddGameWorldPatch] --> GWC[GameWorldComponent: MonoBehaviour]
        BCPatch[GetBotControllerPatch] --> BMC[BotManagerComponent: MonoBehaviour]
        GWC --> PT[PlayerSpawnTracker: Rastreia Players e IAs]
        GWC --> JM[JobManager: 4 Jobs de Raycast]
        GWC --> DH[DoorHandler & ExtractFinder]
        GWC --> TB[TrackBullet: Rastreio de Fly-by Balístico]
        GWC -->|WorldTick| BMC
    end

    subgraph Lifecycle["Ciclo de Vida do Bot (BotComponent.cs)"]
        BMC --> BSC[BotSpawnController: Filtro de Exclusão e Grupos 1 e 2]
        BSC -->|AddComponent| BC[BotComponent por Bot Ativo]
        BC --> T1[AlwaysTick: Steering, Mover]
        BC --> T2[ActiveTick: EnemyController, Decisões]
        BC --> T3[NoSleepTick: Visão, Audição, Cobertura]
        BC --> T4[CombatTick: Supressão, Lean, DogFight]
    end
```

---

## 2. Orquestração de Camadas no BigBrain (`BigBrainHandler.cs`)

O SAIN não apenas adiciona suas próprias camadas ao BigBrain, mas **remove ativamente 11 camadas nativas de combate da BSG** para evitar que a IA vanilla brigue pelo controle do corpo do bot ([BigBrainHandler.cs:19-32](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Plugin/BigBrainHandler.cs#L19)).

### 2.1 As Camadas Vanilla Desativadas pelo SAIN
Através do método `BrainManager.RemoveLayers(layersToRemove, brainList)`:
* **Camadas Globais Removidas:** `"Help"`, `"AdvAssaultTarget"`, `"AssaultEnemyFar"`, `"Hit"`, `"Simple Target"`, `"Pmc"`, `"AssaultHaveEnemy"`, `"Assault Building"`, `"Enemy Building"`, `"PushAndSup"`, `"Pursuit"`.
* **Camadas Específicas de PMCs Removidas:** `"Request"`, `"KnightFight"`, `"PmcBear"`, `"PmcUsec"`.
* **Camadas Específicas de Bosses/Followers Removidas:** Camadas de combate engessado de Kaban, Glukhar, Killa, Kollontay e Sanitar (ex: `"BossBoarFight"`, `"BossGlFight"`, `"Bully Layer"`, `"KolontayFight"`).

### 2.2 Hierarquia das Camadas do SAIN
As camadas do SAIN são injetadas em ordem de prioridade estrita:

```mermaid
graph TD
    L99["Prioridade 99: DebugLayer (Gizmos e Inspeção)"]
    L80["Prioridade 80: SAINAvoidThreatLayer (Evasão de Granada e DogFight)"]
    L24["Prioridade 24: ExtractLayer (Deslocamento para Exfil)"]
    L22["Prioridade 22: CombatSquadLayer (Coordenação de Esquadrão)"]
    L20["Prioridade 20: CombatSoloLayer (Combate Solo / Árvore de Decisão)"]

    L99 --> L80 --> L24 --> L22 --> L20
```

1. **`DebugLayer` (Prioridade 99):** Ativada via tecla F6 ou debug GUI para desenhar linhas de visão e vetores de cobertura.
2. **`SAINAvoidThreatLayer` (Prioridade 80):** Camada de emergência máxima. Se uma granada pousar nos pés do bot (`ECombatDecision.AvoidGrenade`) ou se o abrigo for comprometido a curta distância (`DogFight`), ela sobrepõe todo o combate regular e força a evasão.
3. **`ExtractLayer` (Prioridade 24):** Conduz o bot até o ponto de extração quando o tempo de raid ou objetivos são atingidos.
4. **`CombatSquadLayer` (Prioridade 22):** Camada teórica de combate em grupo.
5. **`CombatSoloLayer` (Prioridade 20):** Camada principal de combate individual, responsável por engajar alvos, buscar coberturas e disparar.

> [!IMPORTANT]
> **A Descoberta dos Stubs Vazios de Esquadrão:**  
> A inspeção dos arquivos em `mods/SAIN/modded/SAIN/Layers/Combat/Squad/` revelou uma descoberta surpreendente:  
> Arquivos como `AssaultAction.cs`, `HuntAction.cs`, `FlankAction.cs` e `ShootAction.cs` possuem **zero bytes (arquivos vazios)**. O `CombatSquadLayer` na verdade redireciona o bot para ações individuais da pasta `Solo/` (`SearchAction`, `RushEnemyAction`). Os bots do SAIN atuam como atiradores solos com canais de rádio compartilhados, mas sem manobras físicas reais de avanço alternado militar.

---

## 3. Os Dois MonoBehaviours Mestres: `GameWorldComponent` e `BotManagerComponent`

O SAIN divide a governança do jogo em dois componentes essenciais:

### 3.1 `GameWorldComponent.cs` (Governança Espacial e Balística)
Injetado no GameObject do `GameWorld` através do patch `AddGameWorldPatch` ([Patches/GameWorld/AddGameWorldPatch.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/GameWorld/AddGameWorldPatch.cs)):
* **`PlayerSpawnTracker`:** Rastreia e armazena todos os jogadores vivos (humanos e bots), instanciando um `PlayerComponent` dedicado para cada entidade.
* **`JobManager`:** Orquestra a execução dos 4 Jobs assíncronos no Unity C# Job System (`VisionRaycastJob`, `EnemyPathVisibilityRaycastJob`, `FlashlightRaycastJob`, `EnemyPlaceRaycastJob`).
* **`DoorHandler` e `ExtractFinderComponent`:** Mapeia o estado físico das portas interativas e calcula pontos de exfiltração válidos.
* **`TrackBullet` (Coroutine Balística):** Rastreia em tempo real a trajetória de cada bala viva disparada na raid, calculando se o projétil passou a menos de 10 metros da cabeça de algum bot (`RegisterFlyBy` / `MaxFlyByDistSqr = 100`) para disparar reflexos de abaixar e supressão.

### 3.2 `BotManagerComponent.cs` (Cérebro Central da IA)
Conectado ao `BotsController` nativo da BSG via `GetBotControllerPatch` ([Patches/GameWorld/GetBotControllerPatch.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/GameWorld/GetBotControllerPatch.cs)):
* **Ciclo de Atualização:** Acionado pelo método `WorldTick` do `GameWorldComponent`.
* **Gerenciadores Satélites:**
  * `TimeVision`: Calcula a posição do sol, hora do servidor e iluminação ambiental.
  * `WeatherVision`: Consulta `WeatherController.Instance` para calcular modificadores de neblina, chuva e nuvens.
  * `BotHearing`: Centraliza a escuta acústica da raid.
  * `GrenadeController`: Monitora granadas vivas no mundo.
  * `BotSpawnController`: Gerencia o ciclo de vida e a inclusão de bots na IA.

---

## 4. Regras de Inclusão e Exclusão Estrita (`SAINEnableClass.cs` e `BotSpawnController.cs`)

O SAIN não é injetado indiscriminadamente em todas as IAs que nascem no mapa. Ele implementa uma política rigorosa de filtragem:

### 4.1 A Lista de Exclusão Estrita (`StrictExclusionList`)
Em [BotSpawnController.cs:34-48](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/BotSpawnController.cs#L34), o SAIN rejeita categoricamente os seguintes papéis da BSG:

```csharp
public static List<WildSpawnType> StrictExclusionList { get; } = new()
{
    WildSpawnType.bossZryachiy,           // Sniper de 500m do Farol (quebra com o pathfinding do SAIN)
    WildSpawnType.followerZryachiy,       // Guardas do Farol com rotinas de campo minado
    WildSpawnType.peacefullZryachiyEvent,
    WildSpawnType.ravangeZryachiyEvent,
    WildSpawnType.shooterBTR,             // Artilheiro fixo da torre do veículo blindado BTR
    WildSpawnType.marksman,               // Snipers em cima de chaminés e telhados sem malha de fuga
    WildSpawnType.infectedAssault,        // Zumbis do evento de Halloween (não usam armas nem cobertura)
    WildSpawnType.infectedCivil,
    WildSpawnType.infectedLaborant,
    WildSpawnType.infectedPmc,
    WildSpawnType.infectedTagilla,
};
```

### 4.2 Exclusão Granular por Preset (`VanillaBotSettings`)
Através da classe [SAINEnableClass.cs:179-223](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Plugin/SAINEnableClass.cs#L179), o mod confere as opções do menu F6:
* Se `VanillaBosses == true`, Bosses usam a IA vanilla da BSG e as camadas do SAIN são removidas.
* Se `VanillaScavs == true`, Scavs normais mantêm a lógica vanilla.
* Rogues (`exUsec`), Cultistas (`sectantPriest` / `sectantWarrior`) e BloodHounds podem ser individualmente revertidos para o código nativo.

### 4.3 Divisão em Baldes de Execução (`BotGroup1` e `BotGroup2`)
Para reduzir picos de processamento na Main Thread durante o cálculo do `LookSensor`, o `BotSpawnController` divide os bots ativos em dois grupos balanceados ([BotSpawnController.cs:131-140](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/BotSpawnController.cs#L131)):
* `BotGroup1` atualiza a visão em frames pares.
* `BotGroup2` atualiza a visão em frames ímpares.

---

## 5. Abstração Universal de Entidades: `PlayerComponent.cs`

Para unificar o tratamento de jogadores humanos e bots sem bifurcação de código, o SAIN instancia um MonoBehaviour `PlayerComponent` ([PlayerComponent.cs:21-97](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Components/PlayerComponent.cs#L21)) para cada entidade viva no mapa (`PlayerTracker`):

* **Camada de Dados Comum (`ISPlayer`):** Expõe `Position`, `LookDirection`, `NavMeshPosition` e dados cinemáticos de alta frequência.
* **Espelhamento de Equipamento (`SAINEquipmentClass`):** Rastreia armas em mãos, miras ópticas montadas, lanternas táteis e supressores, atualizado via eventos `OnWeaponEquipped` e pelos patches `SetInHands_*_Patch`.
* **Disparo e Balística:** Emite os eventos de topo `OnShoot` e `OnBulletFlyBy`, permitindo que os bots reajam acusticamente ou se protejam de tiros passando perto.

---

## 6. Interoperabilidade e Detecção de Mods (`ModDetection.cs`)

O SAIN não opera no vácuo; ele audita ativamente a cadeia de plugins do BepInEx ([ModDetection.cs:11-129](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Plugin/ModDetection.cs#L11)) para adaptar seu comportamento às modificações do ecossistema:

* **Integração com Project Fika (Coop Multi-Client):**
  * O SAIN detecta `com.fika.core` e `com.fika.headless`.
  * Através da classe interna `FikaInterop`, ele resolve em runtime os métodos de `Fika.Core.Main.Utils.FikaBackendUtils` e compila delegates tipados (`Func<bool>` para `IsServer` e `IsClient`), eliminando qualquer alocação por Reflection no hot path do `WorldTickPatch`.
  * Em sessões coop, a execução da árvore de decisão da IA é reservada estritamente ao Host/Server, prevenindo divergência de estados e spam de RPCs.
* **Integração Balística com Realism Mod:**
  * Se o Realism Mod estiver ativo, o SAIN ajusta dinamicamente o coeficiente de penetração de blindagem da IA: `EFTCoreSettings.UpdateArmorClassCoef(3.5f)` (vs. `6f` vanilla), garantindo que a tomada de decisão balística dos bots compreenda a nova balística do mod.
* **Compatibilidade com QuestingBots e LootingBots:**
  * Detecta a presença dos mods para ajustar a coabitação de camadas no BigBrain.
* **Incompatibilidades Declaradas (`SAINPlugin.cs`):**
  * Declara `[BepInIncompatibility("com.dvize.BushNoESP")]` e `[BepInIncompatibility("com.dvize.NoGrenadeESP")]`, pois o SAIN implementa soluções nativas superiores para visão através de folhagens e reação acústica a granadas.

---

## 7. Patches de Modificação Profunda da Engine EFT

Para permitir que a IA aja como um jogador humano real, o SAIN aplica mais de 60 patches Harmony que reescrevem o comportamento dos subsistemas da BSG:

### 7.1 Física Humana vs IA Vanilla (`MovementPatches.cs`)
* **`MovementContextIsAIPatch` ([MovementPatches.cs:87-99](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L87)):**  
  Força o getter `MovementContext.IsAI` a retornar categoricamente `false`. Isso desativa a física de "marionete" simplificada que a BSG impõe aos bots, destravando as regras de inércia, transições e acelerações do jogador humano.
* **`EnableVaultPatch` ([FixPatches.cs:129-146](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/FixPatches.cs#L129)):**  
  Habilita a mecânica de saltar/escalar obstáculos (*Vaulting* do EFT 0.14+) para bots, forçando `aiControlled = false` em `Player.InitVaultingComponent`.
* **`SprintLookDirPatch` ([MovementPatches.cs:13-59](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L13)):**  
  Impede que bots corram de costas ou de lado enquanto miram no jogador: bloqueia o sprint caso o ângulo entre o vetor de olhar e o destino seja superior a 20°.
* **`RotateClampPatch` ([FixPatches.cs:197-212](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/FixPatches.cs#L197)):**  
  Ignora as travas de rotação de tronco em sprint (`ignoreClamp = true`), permitindo viradas reativas rápidas para engajar ameaças.
* **`EncumberedPatch` ([MovementPatches.cs:250-301](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L250)):**  
  Ajusta os limites de peso da IA (`9000f, 10000f`), impedindo que bots fiquem completamente paralisados no chão por sobrepeso gerado por armaduras ou mochilas pesadas.

### 7.2 Remoção de Cheats Vanilla e Desacoplamento da IA (`GenericPatches.cs`)
* **`BotOwnerActivatePatch` ([GenericPatches.cs:246-277](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/GenericPatches.cs#L246)):**  
  Remove ativamente os buffs de "god-mode" e efeitos infinitos de analgésico da BSG (`DoPainKiller`, `DoScavRegeneration`) para Bosses e guardas, mantendo apenas a desativação de metabolismo (`DisableMetabolism()`).
* **Supressão do Sistema Vanilla de Requisições:**  
  `BlockVoiceRequestsPatch`, `BlockGrenadeThrowRequestsPatch` e `BlockRequestPatch` bloqueiam os métodos nativos da BSG (`BotReceiver.method_5`, `AIDataRequestController.TryAdd`) quando os bots estão em combate, impedindo que interações de voz do jogo forcem o bot a parar de lutar para gesticular ou lançar granadas aleatórias.
* **Supressão de Teleporte na NavMesh (`StopSetToNavMeshPatch`):**  
  Cancela as rotinas vanilla de snap forçado (`method_9`), evitando que o bot sofra solavancos visuais de teleporte enquanto se movimenta taticamente.

---

## 8. Ciclo de Vida Interno do Bot: Os 4 Baldes de Tick (`BotComponent.cs`)

Quando um bot é aprovado pelo filtro de inclusão, o SAIN adiciona o MonoBehaviour `BotComponent` ao GameObject do bot.

Para evitar chamar dezenas de classes a cada frame, o SAIN organiza seus módulos internos em **quatro baldes de execução** baseados no estado do bot ([BotComponent.cs:14-20](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Components/BotComponent.cs#L14)):

```mermaid
graph TD
    Update[BotComponent.ManualUpdate] --> B1["Balde 1: _alwaysTickClasses (Steering, Mover, Transform)"]
    Update --> CheckActive{Bot Ativo?}
    CheckActive -->|Sim| B2["Balde 2: _tickWhenActiveClasses (EnemyController, Decisões)"]
    Update --> CheckSleep{Bot Acordado?}
    CheckSleep -->|Sim| B3["Balde 3: _tickWhenNoSleepClasses (Visão, Audição, Cobertura)"]
    Update --> CheckCombat{Em Combate?}
    CheckCombat -->|Sim| B4["Balde 4: _tickWhenCombatClasses (Supressão, Lean, DogFight)"]
```

### 8.1 O Sistema de Limite de IA (`SAINAILimit.cs`)
Para impedir que bots a 400 metros de distância consumam CPU desnecessariamente, o SAIN classifica a distância ao jogador humano em 4 faixas:
1. **`None` ($< 100\text{m}$):** Execução plena com fidelidade máxima.
2. **`Far` ($100\text{m} - 200\text{m}$):** Redução na frequência de raycasts e pathfinding.
3. **`VeryFar` ($200\text{m} - 400\text{m}$):** Desativação de busca ativa de abrigo dinâmico.
4. **`Narnia` ($> 400\text{m}$):** O bot entra em suspensão quase total; apenas o movimento macro de patrulha é preservado, e a visão/audição detalhada é suspensa.

---

## 9. Diagnóstico Crítico: Pontos Fortes vs Fragilidades do SAIN

| Aspecto Arquitetural | O que o SAIN Faz com Maestria | Fragilidade / Anti-Pattern Identificado |
| :--- | :--- | :--- |
| **Injeção no BigBrain** | Limpeza cirúrgica das 11 camadas vanilla de combate, eliminando interferências da BSG. | Prioridades fixas (80, 22, 20) que canibalizam outros mods de questing/looting durante o combate. |
| **Arquitetura de Esquadrão** | Infraestrutura com `BotSquads` e canais de rádio compartilhados. | **Stubs Vazios (Zero Bytes):** As ações de avanço tático e flanco em equipe não existem no código; os bots atuam como atiradores solo com rádio. |
| **Governança do GameWorld** | Desacoplamento entre `GameWorldComponent` e `BotManagerComponent`, com excelente rastreio balístico de fly-by. | Sobrecarga de classes duplicadas no Heap por bot (cada bot instancia dezenas de classes isoladas). |
| **Física e Motor** | Quebra inteligente de `MovementContext.IsAI = false` destravando inércia e vaulting humano. | Dezenas de patches de hooks pontuais espalhados que exigem manutenção contínua a cada patch do EFT. |
| **Interoperabilidade** | `FikaInterop` Zero-Reflection compilado e integração com Realism Mod. | Não orquestra papéis com mods de Questing; limita-se a disputar tempo de CPU. |

---

## 10. Diretrizes Técnicas para o TRL-Cortex

A análise aprofundada da arquitetura do SAIN fornece lições essenciais para a fundação do **TRL-Cortex**:

1. **Adotar a Remoção de Camadas Vanilla:** O Cortex deve utilizar o mesmo mecanismo de `BrainManager.RemoveLayers` para desativar as 11 camadas de combate quebradas da BSG, garantindo controle pleno sobre a movimentação e combate.
2. **Destravar a Física Humana (`MovementContext.IsAI = false`):** Adotar o patch comprovado do SAIN para permitir que os bots tenham animações com inércia real e capacidade de transpor obstáculos via vaulting.
3. **Respeitar a Lista de Exclusão Estrita:** O Cortex manterá a rejeição a Snipers de torre (`marksman`), Zryachiy e atirador do BTR, focando exclusivamente em tropas de infantaria tática (PMCs, Scavs, Raiders, Rogues e Bosses dinâmicos).
4. **Construir a Coordenação Real que Falta no SAIN:** Preencher o vazio deixado pelos stubs de esquadrão do SAIN, implementando um **Squad Coordinator** real com papéis atribuídos (Âncora, Flanqueador, Suporte, Médico) e avanço militar alternado (*Bounding Overwatch*).
5. **Arquitetura de Dados Contínua (Zero-GC):** Substituir a proliferação de classes MonoBehaviour e objetos no Heap por structs unificadas governadas pelo Blackboard do Esquadrão, atingindo a meta inegociável de **$\le 1.0\text{ms}$ de processamento por frame**.

---

## 11. Conclusão da Revisão Exaustiva da Parte 1

A revisão da Parte 1 através do **Protocolo de Inventário Exaustivo em Três Etapas** transformou a documentação inicial em uma autópsia técnica completa:
* Desvendou a desativação de 11 camadas de combate vanilla da BSG.
* Revelou os stubs vazios de esquadrão de 0 bytes.
* Mapeou a governança dual entre `GameWorldComponent` e `BotManagerComponent`.
* Documentou a interoperabilidade compilada Zero-Reflection com Project Fika e Realism Mod.
* Dissecou os patches de motor que destravam a física de jogador humano nos bots (`MovementContext.IsAI = false`) e o vaulting dinâmico.

Com essa fundação global 100% cercada e auditada, estamos prontos para avançar para as próximas fases com precisão cirúrgica.
