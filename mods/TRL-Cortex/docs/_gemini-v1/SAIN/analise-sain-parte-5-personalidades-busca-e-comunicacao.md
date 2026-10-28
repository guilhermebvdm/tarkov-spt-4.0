---
title: "Engenharia Reversa SAIN - Parte 5: Personalidades, Sistema de Busca, Steering e Comunicação Vocal"
date: "2026-10-27"
status: "🟢 Vivo"
authors: ["TRL Team", "Antigravity"]
---

# Engenharia Reversa SAIN — Parte 5: Personalidades, Sistema de Busca, Steering e Comunicação Vocal

Este documento disseca exaustivamente a quinta camada do SAIN (`Solarint's AI Modifications`): a **Matriz de Personalidades**, a **Lógica de Busca e Perseguição (Search)**, o **Sistema de Controle de Olhar e Orientação de Tronco (Steering)** e a **Rede de Comunicação Vocal e Gestos Táticos (Talk System)**.

---

## 1. Mapeamento Estrutural e Inventário de Componentes

O comportamento cognitivo de perseguição, atitude tática e comunicação do SAIN está estruturado nos seguintes componentes:

| Módulo / Subdiretório | Arquivo Fonte | Responsabilidade Principal |
| :--- | :--- | :--- |
| **Matriz de Personalidades** | [`PersonalityDefaultsClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs) | Definição de parâmetros comportamentais para 8 arquétipos de IA (`GigaChad`, `Chad`, `Wreckless`, `SnappingTurtle`, `Rat`, `Timmy`, `Coward`, `Normal`). |
| | [`PersonalityManagerClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs) | Dicionário global de personalidades, serialização JSON e atualização em runtime. |
| | [`PersonalityDictionary.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Models/Preset/Personalities/PersonalityDictionary.cs) | Algoritmo estrito de 5 etapas de atribuição de personalidade (Streamers, Bosses, Random e Escala por Power Level). |
| | [`SAINBotInfoClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Info/SAINBotInfoClass.cs) | Cálculo de atraso de mira (`HoldGroundDelay`), persistência de perseguição e sincronização de extração. |
| | [`BotProfile.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Info/BotProfile.cs) | Extração do `PowerLevel` (`BotOwner.AIData.PowerOfEquipment`) e cálculo do `DifficultyModifier` (0.5 a 1.75). |
| **Sistema de Busca e LKP** | [`SAINSearchClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SAINSearchClass.cs) | Máquina de estados de perseguição (`ESearchMove`: `DirectMove`, `Advance`, `Wait`, `None`), posturas de stealth e controle de lanterna. |
| | [`SearchDeciderClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SearchDeciderClass.cs) | Heurísticas de decisão para iniciar, continuar ou abortar a busca a um inimigo oculto. |
| | [`SearchPathFinder.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SearchPathFinder.cs) | Navegação física até a Última Posição Conhecida (LKP) e validação de chegada com propagação ao esquadrão. |
| | [`SearchAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/SearchAction.cs) | Ação solo no BigBrain executando os passos da busca, verificação de câmara/carregador e murmúrios de Scavs. |
| | [`FollowSearchParty.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Squad/FollowSearchParty.cs) | Ação de seguidor no esquadrão que caminha atrás do líder de busca. |
| **Orientação e Olhar (Steering)** | [`SAINSteeringClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/SAINSteeringClass.cs) | Gerenciador central de vetores de mira, rotação suave de tronco e controle inercial. |
| | [`SteerPriorityClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/SteerPriorityClass.cs) | Hierarquia estrita de 10 prioridades de foco visual (`Aiming` $\rightarrow$ `LastHit` $\rightarrow$ `UnderFire` $\rightarrow$ `HeardThreat` $\rightarrow$ `LKP` $\rightarrow$ `RandomLook`). |
| | [`HeardSoundSteeringClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs) | Resposta reflexa do pescoço em direção a ruídos de ameaça detectados com temporizador de foco de $3\text{s}$. |
| | [`RandomLookClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/RandomLookClass.cs) | Varredura estocástica de ambiente executando até 6 raycasts síncronos de $12\text{m}$. |
| **Comunicação Vocal e Gestos** | [`SAINBotTalkClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs) | Orquestrador de fala, fila de frases por prioridade e substituição silenciosa por gestos manuais. |
| | [`EnemyTalkClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/EnemyTalkClass.cs) | Provocações de combate (*taunts*), simulação de morte falsa (*Fake Death*) e súplica pela vida (*Beg for Life*). |
| | [`GroupTalk.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/GroupTalk.cs) | Comunicação militar interna (ordens do líder, confirmações `Roger`, avisos de recarga e ferimento). |
| | [`TalkPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/TalkPatches.cs) | Patches que suprimem o loop nativo da BSG (`BotTalk.ManualUpdate`) e interceptam danos/falas de jogadores. |

---

## 2. A Matriz de Personalidades do SAIN

O SAIN classifica cada agente através do enum `EPersonality` ([`PersonalityDefaultsClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs)). A atribuição combina o nível do personagem, seu Power Level de equipamento ($\text{Armor} + \text{Weapon Modifiers}$) e regras estritas de facção:

```mermaid
flowchart TD
    Spawn([Spawn do Bot]) --> CheckForce{Personalidade Forçada via Config?}
    CheckForce -- Sim --> ForceAssign[Atribuir Personalidade Forçada]
    CheckForce -- Não --> CheckNick{Nickname de Streamer / Especial?}
    
    CheckNick -- Match JSON SPT --> NickAssign[Atribuir por Nickname: Lvndmark, Pestily, etc.]
    CheckNick -- Não --> CheckBossRole{É Boss / Guarda Canônico?}
    
    CheckBossRole -- Sim --> BossAssign[Atribuir Personalidade do Boss: Killa, Tagilla, Knight]
    CheckBossRole -- Não --> CheckRandom{Sorteio Aleatório Direto Passou?}
    
    CheckRandom -- Sim --> RandomAssign[Atribuir via RandomlyAssignedChance]
    CheckRandom -- Não --> PowerScale{Cumpre Requisitos de Nível & PowerLevel?}
    
    PowerScale -- Sim --> CalcChance[Calcular Chance Linear / Inversa por PowerLevel]
    CalcChance --> ChanceRoll{Passou no RandomBool?}
    ChanceRoll -- Sim --> ScaledAssign[Atribuir Personalidade Ponderada]
    ChanceRoll -- Não --> FallbackPMC{É PMC?}
    
    PowerScale -- Não --> FallbackPMC
    FallbackPMC -- Sim & RandomBool 33% --> ChadFallback[Atribuir Chad]
    FallbackPMC -- Demais Casos --> NormalFallback[Atribuir Normal]
```

### 2.1 Algoritmo de Atribuição em 5 Estágios (`PersonalityDictionary.cs`)

O método [`PersonalityDictionary.GetPersonality`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Models/Preset/Personalities/PersonalityDictionary.cs#L27-L69) segue uma ordem de precedência estrita:

1. **Prioridade 0 (Depuração/Forçada):** Se houver uma personalidade ativada no menu de debug (`checkForcePersonality`).
2. **Prioridade 1 (Easter Egg / Nicknames de Streamers):**
   No construtor estático, o SAIN realiza uma requisição HTTP ao servidor SPT (`RequestHandler.GetJson("/sain/namepersonalities")`). Se o apelido do bot contiver nomes catalogados (ex.: "Lvndmark", "Pestily", "GeneralSam", "AquaFPS"), atribui imediatamente a respectiva personalidade (ex.: `GigaChad` para Lvndmark, `Rat` para GeneralSam).
3. **Prioridade 2 (Papéis Canônicos de Boss):**
   Consulta o dicionário `GlobalSettingsClass.Instance.Mind.PERS_BOSSES`. Killa, Tagilla e Goons recebem personalidades agressivas dedicadas.
4. **Prioridade 3 (Atribuição Aleatória Direta):**
   Avalia `settings.Assignment.CanBeRandomlyAssigned`. Se habilitado, testa `EFTMath.RandomBool(assignment.RandomlyAssignedChance)` (ex.: GigaChad tem 3% de chance direta).
5. **Prioridade 4 (Ponderação Matemática por Power Level):**
   Se o bot atender aos filtros de tipo de spawn (`AllowedTypes`), faixa de nível de jogador (`MinLevel` a `MaxLevel`) e faixa de poder de equipamento (`PowerLevelMin` a `PowerLevelMax`), a probabilidade de atribuição é calculada por interpolação linear ([`PersonalityDictionary.cs:161-175`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Models/Preset/Personalities/PersonalityDictionary.cs#L161-L175)):

   $$\mu = \frac{\text{PowerLevel} - \text{ScaleStart}}{\text{ScaleEnd} - \text{ScaleStart}}$$

   Se `assignment.InverseScale == true` (utilizado para os arquétipos `Rat`, `Timmy` e `Coward`, onde equipamentos fracos elevam a chance da personalidade covarde):

   $$\mu_{\text{inv}} = 1.0 - \mu$$

   $$\text{Chance} = \text{Clamp}(\text{MaxChanceIfMeetRequirements} \times \mu, 0, 100)$$

6. **Prioridade 5 (Fallback):**
   Se o bot for PMC e não caiu em nenhum critério anterior, tem $33\%$ de chance de ser classificado como `Chad` (`infoClass.Profile.IsPMC && EFTMath.RandomBool(33)`). Caso contrário, recai em `Normal`.

### 2.2 Comparativo Paramétrico dos 8 Arquétipos

| Arquétipo | Power Level | Arromba Portas | Pulo de Quina / Bunny Hop | Comportamento ao Ouvir Som em Paz | Taunts / Falas | Furtividade (Sneaky) |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **GigaChad** | $250 - 1000$ | **Sim** (Chute) | $40\% \text{ Pulo} / 5\% \text{ Hop}$ | `SearchNow` (Busca imediata) | Constante ($45\%$ a cada $8\text{s}$) | Não |
| **Wreckless** | $250 - 1000$ | **Sim** (Chute) | $80\% \text{ Pulo} / 40\% \text{ Hop}$ | `Charge` (Carga frontal) | Frequente ($33\%$ a cada $4\text{s}$) | Não |
| **SnappingTurtle**| $150 - 1000$| Não | $100\% \text{ Pulo} / 20\% \text{ Hop}$| `Freeze` (Congela imóvel) | Raro ($10\%$ morte falsa) | **Sim** (Velocidade $0.33$) |
| **Chad** | $100 - 1000$ | Não | $0\%$ | `Freeze` (Pausa tática) | Frequente ($60\%$ a cada $20\text{s}$)| Não |
| **Rat** | $0 - 200$ | Não | $0\%$ | `Freeze` (Congelamento longo) | Desativado ($0\%$) | **Sim** (Busca de $240\text{s}$) |
| **Timmy** | $0 - 150$ | Não | $0\%$ | `Freeze` (Pânico) | Implora pela vida (`CanBegForLife`) | Não |
| **Coward** | $0 - 250$ | Não | $0\%$ | `Freeze` (Fuga imediata) | Implora pela vida (`CanBegForLife`) | Não (Foge de buscas) |
| **Normal** | $0 - 1000$ | Não | $0\%$ | `Freeze` | Padrão moderado | Não |

### 2.3 Cálculo do Power Level e Modificador de Dificuldade (`BotProfile.cs`)
- **`PowerLevel`:** Extraído diretamente de `BotOwner.AIData.PowerOfEquipment`, que soma os pontos de proteção balística da armadura, capacete, calibre e modificações da arma principal.
- **`DifficultyModifier`:** Multiplicador que afeta tempos de reação, recuo e tolerância a estresse:
  - `BotDifficulty.easy`: $\times 0.50$
  - `BotDifficulty.normal`: $\times 1.00$
  - `BotDifficulty.hard`: $\times 1.50$
  - `BotDifficulty.impossible`: $\times 1.75$

### 2.4 Sincronização de Esquecimento de Inimigo (`SAINBotInfoClass`)
O tempo que um bot leva para desistir de um inimigo que sumiu da vista é calculado dinamicamente em [`SAINBotInfoClass.cs:114-149`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Info/SAINBotInfoClass.cs#L114-L149):

$$T_{\text{search}} = \frac{\text{SearchBaseTime} \times \text{Random}(0.66, 1.33)}{\text{AggressionMultiplier}}$$

$$T_{\text{forget}} = T_{\text{search}} + \text{Random}(20, 60)\text{ segundos}$$

Esse valor é injetado diretamente na variável nativa da BSG:
```csharp
BotOwner.Settings.FileSettings.Mind.TIME_TO_FORGOR_ABOUT_ENEMY_SEC = forgetTime;
```

---

## 3. Mecânica de Busca, Rastreamento e LKP

Quando o contato visual é quebrado, o bot ativa o subsistema [`SAINSearchClass`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SAINSearchClass.cs) e seu decodificador [`SearchDeciderClass`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SearchDeciderClass.cs).

### 3.1 Máquina de Estados da Busca (`ESearchMove`)
1. **`DirectMove`:** Deslocamento em direção ao LKP. Se o bot estiver em sprint, corre com pose ereta; se estiver em postura furtiva (`Sneaky`), caminha com pose agachada ($0.6$) e velocidade reduzida ($0.25$ a $0.33$).
2. **`Advance`:** Avanço lento de 5 segundos nos metros finais antes de alcançar a quina da cobertura do inimigo.
3. **`Wait`:** Pausa tática no local por $3\text{s} \times \text{SearchWaitMultiplier} \times \text{Random}(0.25, 1.25)$. Se o bot precisar recarregar o carregador durante a busca, a transição para `Wait` é compulsória ([`SAINSearchClass.cs:300-309`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SAINSearchClass.cs#L300-L309)).

### 3.2 Validação de Chegada e Limpeza de LKP (`SearchPathFinder`)
O agente valida se a Última Posição Conhecida foi inspecionada com sucesso ([`SearchPathFinder.cs:83-96`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SearchPathFinder.cs#L83-L96)):
- A distância do bot até o ponto de destino for $\le 2.0\text{ metros}$.
- O caminho de NavMesh restante tiver $\le 2$ quinas (`corners.Length <= 2`).
- Ao cumprir essas condições, executa `enemy.KnownPlaces.SetPlaceAsSearched(targetPlace)`. O LKP é marcado como inspecionado para todo o esquadrão (`HasArrivedSquad = true`), encerrando perseguições redundantes dos companheiros.

### 3.3 Microcomportamentos em Busca (`SearchAction.cs`)
- **Checagem de Arma e Câmara (`checkWeapon`):** Se o alvo não atualiza a posição há mais de 30 segundos, o bot simula o comportamento de desconfiança de um jogador real:
  - 50% de chance de inspecionar o carregador: `Bot.Player.HandsController.FirearmsAnimator.CheckAmmo()`.
  - 50% de chance de inspecionar a câmara da arma: `Bot.Player.HandsController.FirearmsAnimator.CheckChamber()`.
- **Sprint Contra Snipers (`ENEMYSNIPER_ALWAYS_SPRINT_SEARCH`):** Se o alvo for classificado como sniper, o bot força sprint contínuo durante a busca para não ser alvejado na cabeça por tiros estáticos a longa distância.
- **Gestão de Lanternas:** Se estiver em busca furtiva (`Sneaky` ou `stealthy`), a lanterna é desligada compulsoriamente (`ToggleLight(false)`). Caso contrário, é ativada dinamicamente ao contornar cantos.

---

## 4. O Sistema de Olhar e Orientação (Steering)

O direcionamento da visão e rotação do tronco é governado por [`SAINSteeringClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/SAINSteeringClass.cs) e despachado via [`SteerPriorityClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/SteerPriorityClass.cs).

### 4.1 Pirâmide de Prioridades de Olhar (`ESteerPriority`)

A orientação visual segue uma ordem de relevância tática inflexível:

```mermaid
flowchart TD
    TickSteer([Tick SteerByPriority]) --> CheckStrict{Checagens Rígidas}
    
    CheckStrict -- Mirando com Linha de Fogo --> P1[1. Aiming]
    CheckStrict -- Disparo Cego / Supressão --> P2[2. ManualShooting]
    CheckStrict -- Inimigo Visível < 0.5s --> P3[3. EnemyVisible]
    
    CheckStrict -- Nenhuma --> CheckReactive{Checagens Reativas}
    CheckReactive -- Tomou Tiro há < 3s --> P4[4. LastHit - Vira para Origem do Disparo]
    CheckReactive -- Sob Fogo Próximo --> P5[5. UnderFire - Vira para Posição do Inimigo]
    
    CheckReactive -- Nenhuma --> CheckSensorial{Checagens Sensoriais}
    CheckSensorial -- Ouviu Passos / Recarga / Vidro --> P6[6. HeardThreat]
    CheckSensorial -- LKP Atualizado < 3s --> P7[7. EnemyLastKnown]
    CheckSensorial -- LKP Antigo < 60s --> P8[8. EnemyLastKnownLong]
    
    CheckSensorial -- Nenhuma --> P9[9. RandomLook - Varredura Ambiente]
```

### 4.2 Foco Acústico Reflexo (`HeardSoundSteeringClass.cs`)
Ao detectar um ruído de ameaça ([`HeardSoundSteeringClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs)):
- `TIME_TO_LOOK = 3.0f`: O pescoço do bot é cravado na coordenada exata de origem do som por 3 segundos.
- `TIME_TO_CLEAR = 10.0f`: Se nenhum novo estímulo for gerado no local em 10 segundos, o registro de ameaça é liberado.
- Se a origem do som estiver atrás de uma quina cega, o bot mira no **vértice geométrico da esquina** (`visibleDanger.Value.Enemy.GetVisibilePathPoint`), esperando o inimigo cruzar o ponto de estrangulamento (*choke point*).

### 4.3 Alinhamento Angular e Suavização de Mira
Para checar se o bot já concluiu a rotação antes de autorizar o disparo, o sistema calcula o produto escalar (*Dot Product*) entre o vetor de visão do CharacterController e o vetor em direção ao alvo:

$$\mathbf{Dot} = \mathbf{V}_{\text{look}} \cdot \frac{\mathbf{P}_{\text{target}} - \mathbf{P}_{\text{weapon}}}{\|\mathbf{P}_{\text{target}} - \mathbf{P}_{\text{weapon}}\|}$$

Se $\mathbf{Dot} \ge 0.66$ ($\approx 48^\circ$) para transição ou $\ge 0.85$ ($\approx 31^\circ$) para mira fina, o alinhamento é validado ([`SAINSteeringClass.cs:224-230`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/SAINSteeringClass.cs#L224-L230)).

---

## 5. A Rede de Comunicação Vocal e Gestos Táticos

O módulo de fala do SAIN substitui o falatório caótico vanilla por uma rede militar estruturada entre [`SAINBotTalkClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs), [`GroupTalk.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/GroupTalk.cs), [`EnemyTalkClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/EnemyTalkClass.cs) e [`TalkPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/TalkPatches.cs).

### 5.1 Patches de Supressão do Falatório Vanilla (`TalkPatches.cs`)
- **`BotTalkManualUpdatePatch`:** Intercepta `BotTalk.ManualUpdate` nativo da BSG e desativa completamente o loop padrão de mumble desordenado da IA original.
- **`BotTalkPatch`:** Intercepta `BotTalk.Say`, bloqueando chamadas redundantes da BSG e repassando apenas eventos críticos de ossos quebrados (`HandBroken`, `LegBroken`) para o `GroupSay` do SAIN.
- **`PlayerHurtPatch`:** Se o bot sofrer dano $> 4\text{ HP}$ e não estiver sob efeito de analgésicos (`!OnPainkillers`), grita de dor organicamente via `Speaker.Play(EPhraseTrigger.OnBeingHurt)`.
- **`PlayerTalkPatch`:** Intercepta frases ditas pelo jogador humano e despacha para `BotManagerComponent.Instance.BotHearing.PlayerTalked`, permitindo que bots reajam acusticamente a provocações de voz no VoIP e comandos de roda.

### 5.2 Protocolo Silencioso por Gestos Manuais
Quando o esquadrão opera próximo ao inimigo, se o líder estiver no campo de visão do liderado e o inimigo **não** estiver visível, os bots suprimem frases de voz e utilizam animações nativas de gestos manuais da BSG ([`SAINBotTalkClass.cs:101-121`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs#L101-L121)):
- Resposta a ordens de recuo/cobertura: executa `EInteraction.OkGesture` (sinal de positivo) ou `NoGesture`.
- Ordens de líder para avanço/rush: executa `EInteraction.ThereGesture` (apontar para frente).
- Ordens para reagrupamento: executa `EInteraction.ComeWithMeGesture` (acenar chamando o aliado).

### 5.3 Truques Psicológicos de Combate (`EnemyTalkClass`)
1. **Simulação de Morte Falsa (*Fake Death*):**
   - Se o bot estiver com saúde crítica (`Dying` ou `BadlyInjured`) ou se uma granada explodir a menos de $25\text{m}$, bots com personalidade adequada disparam intencionalmente o gatilho vocal `EPhraseTrigger.OnDeath` sem terem morrido.
   - O jogador humano escuta o gemido de morte característico do Tarkov e baixa a guarda para saquear, caindo na emboscada do bot que permanece mirando na porta.
2. **Súplica pela Vida (*Beg for Life*):**
   - Scavs ou PMCs inexperientes (`Timmy` / `Coward`) encurralados a menos de $50\text{m}$ e feridos emitem frases de pânico implorando por misericórdia (`EPhraseTrigger.NeedHelp` ou frases de cessar-fogo).
3. **Provocações Dinâmicas (*Taunts*):**
   - Ao abater um oponente, emite `EPhraseTrigger.GoodWork` ou `OnFight` com $70\%$ de chance, modulando a frequência pelo nível de agressividade.

---

## 6. Diagnóstico de Gargalos de CPU e Anti-patterns

A análise minuciosa dos módulos da Parte 5 revelou novos anti-patterns de sobrecarga:

| Componente | Linha / Método | Anti-pattern Identificado | Causa Raiz e Impacto |
| :--- | :--- | :--- | :--- |
| **`RandomLookClass`** | [`RandomLookClass.cs:79-96`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Steering/RandomLookClass.cs#L79-L96) | Até 6 `Physics.Raycast` síncronos na Main Thread | `GenerateRandomLookPos` dispara múltiplos raios físicos de $12\text{m}$ simplesmente para escolher onde o bot olha em momentos de tranquilidade. |
| **`SearchPathFinder`** | [`SearchPathFinder.cs:133`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Search/SearchPathFinder.cs#L133) | `Physics.SphereCast` síncrono na Main Thread | Executado repetidamente durante a validação da rota de busca para cada bot; compete com a renderização física da Unity. |
| **`GroupTalk`** | [`GroupTalk.cs:32-40`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/GroupTalk.cs#L32-L40) | Polling constante de distância euclidiana | `FriendIsClose` itera e calcula magnitudes de vetores com frequência excessiva no ciclo de frame. |
| **`EnemyTalk`** | [`EnemyTalkClass.cs:63-97`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Talk/EnemyTalkClass.cs#L63-L97) | Sorteios estocásticos frequentes em tick curto | Laço executando a cada $100\text{ms}$ chamando múltiplos `Random.Range` e instanciando delegates de probabilidade. |
| **Busca Individual Desconexa** | [`SearchAction.cs:1-150`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/SearchAction.cs) | Ausência de doutrina de varredura militar | Bots de um mesmo squad entram em salas um atrás do outro em fila indiana, sem varredura em setores opostos (*Sector Stacking*). |

---

## 7. Diretrizes Arquiteturais para o TRL-Cortex

Para superar as limitações identificadas na Parte 5, o **TRL-Cortex** implementará:

1. **Varredura Tática CQB em Dupla (*Two-Man Room Clearing*):**
   - Em vez de bots vagarem sozinhos em direção ao LKP, o Squad Coordinator despachará parelhas coordenadas: o **Ponto (Lead)** fatia o ângulo da porta enquanto o **Asa (Wingman)** crava a mira na quina oposta em apoio mútuo.
2. **Matriz de Personalidade Baseada em Doutrina e Treinamento:**
   - Superação de rótulos de meme (*GigaChad/Timmy*) em favor de categorização militar real:
     - **Operadores PMC Veteranos:** Disciplina de rádio absoluto, zero taunts desnecessários em combate, fatiamento angular metódico e uso prévio de granadas de concussão.
     - **Scavs Locais:** Hesitação, disparos cegos de intimidação, quebra de moral sob baixas e diálogo desorganizado.
3. **Orientação Visual sem Raycasts Síncronos (Zero-Raycast RandomLook):**
   - Substituição do loop de até 6 raycasts síncronos de `RandomLookClass` por direções pré-computadas baseadas na orientação dos nós da malha do NavMesh, economizando ciclos preciosos da Main Thread.
4. **Gestos e Rádio Assíncronos sem Alocações:**
   - Centralização dos eventos vocais no Blackboard do esquadrão, eliminando os múltiplos timers de polling de `GroupTalk`. Se o esquadrão tiver rádio, a comunicação tática ocorre em silêncio acústico total.
5. **Validação de Destino LKP Zero-Physics:**
   - Substituição de `Physics.SphereCast` por checagens de proximidade ortogonal em coordenadas de NavMesh pré-calculadas, com custo $\le 0.01\text{ms}$ na Main Thread.
