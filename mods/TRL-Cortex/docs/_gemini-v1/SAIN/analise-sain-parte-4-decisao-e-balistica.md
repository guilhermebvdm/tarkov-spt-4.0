---
title: "Engenharia Reversa SAIN - Parte 4: Decisão de Combate e Comportamento Balístico"
date: "2026-10-27"
status: "🟢 Vivo"
authors: ["TRL Team", "Antigravity"]
---

# Engenharia Reversa SAIN — Parte 4: Decisão de Combate e Comportamento Balístico

Este documento disseca exaustivamente a camada de **Decisão de Combate, Funções de Armamento, Balística, Recuo Físico e Arremesso de Granadas** do SAIN (`Solarint's AI Modifications`), mapeando 100% de seus componentes de software, fluxos de execução, formulações matemáticas, patches no motor da Battlestate Games (BSG) e gargalos de performance que orientarão a arquitetura do **TRL-Cortex**.

---

## 1. Mapeamento Estrutural e Inventário de Componentes

A inteligência de combate, decisões táticas e mecânicas de disparo do SAIN estão concentradas em quatro diretórios principais do assembly `SAIN`:

| Módulo / Subdiretório | Arquivo Fonte | Responsabilidade Principal |
| :--- | :--- | :--- |
| **Decisão de Combate** | [`BotDecisionManager.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/BotDecisionManager.cs) | Orquestrador central de prioridades de decisão a 10 Hz (`DECISION_FREQUENCY = 0.1s`). |
| | [`EnemyDecisionClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs) | Árvore de decisão de combate solo (`StandAndShoot`, `RushEnemy`, `Freeze`, `ShiftCover`, etc.). |
| | [`DogFightDecisionClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs) | Gatilho e persistência de combate cerrado/queima-roupa. |
| | [`SquadDecisionClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/SquadDecisionClass.cs) | Decisões táticas coordenadas (`PushSuppressedEnemy`, `Suppress`, `Help`, `GroupSearch`). |
| | [`SelfActionDecisionClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs) | Autopreservação médica, recarga de munição e cirurgia em cobertura. |
| **Funções de Arma e Balística** | [`Recoil.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Recoil.cs) | Simulação física de recuo vertical e horizontal com decaimento temporal inercial. |
| | [`AimClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/AimClass.cs) | Cálculo de mira preditiva balística real e suavização de posição do alvo. |
| | [`AimDownSightsController.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs) | Alternância dinâmica entre mira holográfica/óptica (ADS) e tiro instintivo (Point Fire). |
| | [`SAINBotSuppressClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs) | Fogo cego de supressão no LKP do inimigo e absorção de supressão de projéteis próximos. |
| | [`ManualShootClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs) | Execução programática de disparos forçados fora da mira direta da BSG. |
| | [`Firerate.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Firerate.cs) / [`Firemode.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Firemode.cs) | Seleção de cadência semi-auto simulando dedo humano e seletor de tiro tático. |
| **Granadas Táticas** | [`GrenadeThrowDecider.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs) | Dispersão estocástica de arremesso, ângulos indoor/outdoor e checagem anti-fogo amigo. |
| | [`GrenadeReactionClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs) | Detecção de ameaça de explosivos e acionamento de fuga de emergência. |
| **Ações de Combate (Layers)** | [`RushEnemyAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/RushEnemyAction.cs) | Avanço agressivo em sprint com pulo dinâmico de quina (*corner jump* e *bunny hop*). |
| | [`StandAndShootAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/StandAndShootAction.cs) | Disparo estático com swing lateral em arco e inclinação (*lean*) prolongada. |
| | [`DogFightAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/DogFightAction.cs) | Manobra de strafe evasivo recuando ou avançando a curta distância. |
| | [`MoveToEngageAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/MoveToEngageAction.cs) | Aproximação tática para alcance de tiro efetivo da arma primária. |
| | [`FreezeAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/FreezeAction.cs) | Congelamento absoluto do bot ao ouvir barulho em salas fechadas. |
| **Tiro às Cegas** | [`BlindFireController.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Mover/BlindFireController.cs) | Fogo às cegas por cima de cobertura (*overhead*) ou ao redor da quina (*side*). |
| **Patches de Injeção** | [`AimDataPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/Shoot/AimDataPatches.cs) | Interceptação do tempo de mira, offsets, dispersão e interpolação inercial de tronco. |
| | [`RateofFirePatch.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/Shoot/RateofFirePatch.cs) | Modulação de duração de rajadas automáticas e cliques semi-automáticos. |
| | [`BodyPartToShootPatch.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/Aim/BodyPartToShootPatch.cs) | Supressão de tiros instantâneos na cabeça (*head, eyes*) em favor do centro de massa. |

---

## 2. Orquestração e Árvore de Decisão de Combate

### 2.1 Fluxo de Prioridade do `BotDecisionManager`

A seleção do estado cognitivo ocorre a cada $100\text{ms}$ (`DECISION_FREQUENCY = 1f / 10`) em [`BotDecisionManager.getDecision()`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/BotDecisionManager.cs#L108-L184), respeitando uma hierarquia estrita de sobrevivência:

```mermaid
flowchart TD
    Start([Tick getDecision 10Hz]) --> HasEnemy{Inimigo Válido?}
    HasEnemy -- Não --> SetNone[Decisão: None / Patrulha]
    HasEnemy -- Sim --> SelfActionCheck{Precisa Curar / Cirurgia / Recarga?}
    
    SelfActionCheck -- Sim --> SeekCoverSelf[Decisão: SeekCover + Ação Médica]
    SelfActionCheck -- Não --> BossTagilla{Boss Tagilla com Martelo?}
    
    BossTagilla -- Sim --> MeleeAttack[Decisão: MeleeAttack]
    BossTagilla -- Não --> ZombieCheck{Alvo é Zumbi sem Atirador?}
    
    ZombieCheck -- Sim --> FightZombies[Decisão: FightZombies]
    ZombieCheck -- Não --> DogFightCheck{Distância <= DogFight?}
    
    DogFightCheck -- Sim --> DogFight[Decisão: DogFight]
    DogFightCheck -- Não --> ContinueCoverCheck{Já Correndo para Cobertura?}
    
    ContinueCoverCheck -- Sim --> SeekCoverKeep[Manter SeekCover Histerese]
    ContinueCoverCheck -- Não --> SquadDecisionCheck{Comando de Esquadrão?}
    
    SquadDecisionCheck -- Sim --> ApplySquad[Decisão: SquadDecision]
    SquadDecisionCheck -- Não --> SoloDecisionCheck[Avaliar EnemyDecisionClass]
    
    SoloDecisionCheck --> FinalDecision[Aplicar ECombatDecision Solo]
```

### 2.2 Árvore Solo em `EnemyDecisionClass`

Quando o bot opera sob combate solo ([`EnemyDecisionClass.GetDecision()`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs#L34-L181)), as decisões são avaliadas em cascata:

1. **Checagem de Falta Crítica de Munição:**
   - Se `!weaponManager.HaveBullets` ou `weaponManager.Reload.Reloading == true`, retorna forçadamente `ECombatDecision.Retreat`.
2. **Verificação de Supressão (`CanBeAggressive`):**
   - Se o estado de supressão for `ESuppressionState.Heavy` ou `ESuppressionState.Extreme`, a flag `canTakeAggressiveAction` é desativada, proibindo rush, busca e arremesso de granadas.
3. **Disparo Imediato (`shallStandAndShoot`):**
   - Inimigo visível e com linha de tiro direta (`enemy.CanShoot`).
   - Distância real $\le \text{EffectiveWeaponDistance} \times 1.25$.
   - **Janela de Exposição Humana (`holdGroundInterval`):** Obtida por `Bot.Info.HoldGroundDelay`.
     - Se o inimigo não estiver olhando (`!enemy.EnemyLookingAtMe`), atira livremente (`enemyNotLooking`).
     - Se o inimigo estiver olhando para o bot e o tempo exposto for maior que `holdGroundInterval`, o bot recusa atirar e busca abrigo (`visibleTooLong`).
     - Se o tempo exposto for menor que $\frac{\text{holdGroundInterval}}{1.5}$, dispara. Se estiver nos momentos finais da janela, só continua atirando se tiver proteção física parcial de membros (`Bot.Cover.CheckLimbsForCover(enemy)`).
4. **Engajamento à Longa Distância (`shallShootDistantEnemy`):**
   - Acionado quando o inimigo está visível além de `MaxPointFireDistance`.
   - Modula disparos controlados com ciclos temporais de rajada $\Delta t = \frac{\text{timeAdd}}{3}$ onde $\text{timeAdd} = 6\text{s} \times \text{Random}(0.75, 1.25)$.
5. **Ações Agressivas (se `canTakeAggressiveAction == true`):**
   - **`shallRushEnemy`:** Rush avassalador em sprint contra o alvo. Requer que o bot não esteja morrendo, tenha caminho completo de NavMesh e munição $> 50\%$. Ocorre quando:
     - Inimigo está vulnerável em cirurgia (`UsingSurgery` dobra o alcance de rush de 10m/20m para 20m/40m).
     - Inimigo está em recarga ou curando (`VulnerableAction != None`).
     - Inimigo está em estado agonizante (`Dying`) ou gravemente ferido e deitado em prone (`BadlyInjured && IsInPronePose`).
   - **`shallThrowGrenade`:** Despachado para o subsistema de granadas.
   - **`shallSearch`:** Inicia perseguição ativa se o inimigo sumiu de vista.
6. **Ações Defensivas e Furtivas:**
   - **`shallFreezeAndWait`:** Se o bot tiver perfil furtivo e ouviu barulho em ambiente interno fechado (`IsIndoors`), congela totalmente imóvel por $\frac{\text{Random}(10, 120)\text{s}}{\text{AggressionMultiplier}}$.
   - **`shallShiftCover`:** Relocaliza para outro abrigo se estiver há mais de 3 segundos em cobertura sem contato visual com o inimigo.
   - **Fallback:** `ECombatDecision.SeekCover`.

---

## 3. Dinâmica de Esquadrão e Comunicação Tática

O módulo [`SquadDecisionClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/SquadDecisionClass.cs) introduz coordenação entre membros de um mesmo time:

### 3.1 Push em Inimigo Suprimido (`shallPushSuppressedEnemy`)
Quando um companheiro de esquadrão está atirando e suprimindo ativamente o inimigo (`SquadInfo.SquadIsSuppressEnemy == true`), outro bot com boa saúde e munição realiza um avanço em sprint de até $100\text{ metros}$ para flanquear o alvo enquanto este está com a cabeça abaixada.

### 3.2 Fogo de Cobertura para Aliado em Retirada (`shallSuppressEnemy`)
Se um membro do esquadrão a menos de $30\text{m}$ entra em decisão de retirada de emergência (`ECombatDecision.Retreat`), o bot abre fogo de cobertura imediato contra a última posição conhecida do perseguidor, mantendo o fogo até que o aliado atinja abrigo seguro.

### 3.3 Alcance de Comunicação Rádio vs. Voz
O SAIN simula a presença de equipamento de rádio militar através da checagem de headset ([`SquadDecisionClass.cs:159-162`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Decision/SquadDecisionClass.cs#L159-L162)):
- **Com Headset Militar (`HasEarPiece == true`):** A comunicação tática do esquadrão não tem limite de distância no mapa.
- **Sem Headset Militar (Comunicação por Grito de Voz):** A troca de decisões táticas só é permitida se a distância entre os bots for menor que $\sqrt{1200} \approx 34.64\text{ metros}$.

---

## 4. Modelo Balístico, Simulação de Recuo e Controle de Mira

### 4.1 Fórmulas e Comportamento Físico de Recuo (`Recoil.cs`)

O SAIN não utiliza a compensação de mira perfeita nativa dos bots da BSG. Em [`Recoil.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Recoil.cs), cada tiro disparado (`WeaponShot`) calcula uma força de recuo angular em graus:

$$\text{recoilNum} = \left( \frac{\text{weapon.RecoilTotal}}{\text{BOT\_RECOIL\_BASELINE}} \right) \times \text{shootModClamped}() \times \text{Random}(0.8, 1.2) + \text{BOT\_RECOIL\_ADD}$$

$$\text{calcdRecoil} = \text{recoilNum} \times \text{calcRecoilMod}()$$

#### Modificadores Físicos de Recuo:
- **Posição Prone:** $\times 0.70$ (redução de 30%).
- **Posição Agachada (Duck/Crouch):** $\times 0.90$ (redução de 10%).
- **Mirando em ADS (`IsAiming`):** $\times 0.90$ (redução de 10%).
- **Velocidade Estática ($\text{Velocity} < 0.1$):** $\times 0.85$ (redução de 15%).
- **Ferimentos nos Braços:** $\times \sqrt{\text{ArmInjuryModifier}}$, onde ferimentos leves aplicam $\times 1.15$, pesados $\times 1.35$ e membros destruídos (*blackout*) aplicam $\times 1.65$.

O recuo angular resultante é distribuído estocasticamente entre os eixos vertical e horizontal com sinais aleatórios e sofre decaimento inercial frame a frame no loop físico:

$$\theta_{\text{decay}} = \text{Mathf.LerpAngle}(0, \theta_{\text{current}}, 1 - \text{fixedDeltaTime} \times \text{BOT\_RECOIL\_DECAY\_COEF})$$

### 4.2 Compensação Balística Real e Suavização (`AimClass.cs`)

Em vez de atirar no ponto exato onde o player está, o SAIN calcula o ponto de impacto balístico futuro baseado no tempo de voo do projétil ([`AimClass.cs:73-79`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/AimClass.cs#L73-L79)):

$$\Delta t_{\text{flight}} = \frac{\|\mathbf{P}_{\text{target}} - \mathbf{P}_{\text{muzzle}}\|}{V_{\text{bullet}}}$$

$$\mathbf{P}_{\text{aim}} = \mathbf{P}_{\text{target}} + (\mathbf{V}_{\text{enemy}} \times \Delta t_{\text{flight}}) + \mathbf{Offset}_{\text{ballistic}}$$

Para evitar snaps instantâneos de mira, a posição calculada é injetada em um `PositionSmoother` com inércia física antes de ser repassada ao motor de tiro da Unity.

### 4.3 Alternância entre ADS e Point Fire (`AimDownSightsController.cs`)

O bot modula dinamicamente a postura de mira com base na distância e contexto tático:
- **$\text{Distância} > 10\text{m}$ (ou $> 5\text{m}$ se já em ADS):** O bot ergue a arma e mira pela lente/alça de mira (`HardAim = true`).
- **$\text{Distância} \le 5\text{m}$:** O bot transiciona para Point Fire (tiro instintivo a partir do ombro), garantindo mobilidade superior e campo de visão aberto.
- **Regra de Discrição Furtiva:** Se o bot tiver personalidade `Sneaky` e o inimigo estiver a menos de $40\text{m}$ fora da linha de visão, o bot **não comuta o ADS** para evitar que o clique mecânico da arma alerte o jogador humano.

---

## 5. Fogo de Supressão e Disparo Cego no LKP

O sistema em [`SAINBotSuppressClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs) gerencia tanto os disparos de intimidação quanto as penalidades sofridas pelo bot:

### 5.1 Supressão Sofrida (Impacto Próximo de Balas)
Quando projéteis passam rente ao bot, um valor de supressão é acumulado com base no calibre da munição (calibres pesados como 7.62x54R ou .338 Lapua causam supressão exponencialmente maior que 9x19mm). A penalidade degrada os atributos do bot via struct `TemporaryStatModifiers`:
- **`ScatteringCoef`:** Eleva massivamente a dispersão da arma, gerando tiros erráticos.
- **`AccuracySpeedCoef` & `PrecisionSpeedCoef`:** Retarda drasticamente a velocidade de alinhamento de mira.
- **`GainSightCoef`:** Aumenta o tempo necessário para detectar e processar ameaças visuais.

### 5.2 Disparo Cego no LKP (`SuppressPosition`)
Quando o inimigo desaparece atrás de uma mureta ou quina, se o bot tiver ao menos $33\%$ de munição no carregador e o alvo tiver sido visto há poucos segundos, o bot continua disparando rajadas no ponto exato onde o inimigo entrou em cobertura ou no LKP (`SuppressionTarget`), forçando o jogador humano a permanecer abrigado.

---

## 6. Dispersão e Mecânica de Granadas

O módulo [`GrenadeThrowDecider.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs) anula o clássico "laser" de granadas da IA vanilla:

1. **Dispersão Estocástica por Distância:**
   - Para alvos a $\le 10\text{m}$, a dispersão do ponto de impacto é de no mínimo $0.5\text{m}$.
   - Para alvos a $\ge 50\text{m}$, a dispersão atinge até $5.0\text{m}$ (interpolação linear).
2. **Ângulos Confinados (Indoor vs. Outdoor):**
   - Em ambientes internos (`IsIndoors`), o bot só é autorizado a arremessar em ângulos baixos ($5^\circ$ e $15^\circ$) para não colidir a granada contra o teto e derrubá-la aos próprios pés.
   - Em campo aberto, ângulos parabólicos de $15^\circ, 25^\circ, 35^\circ$ e $45^\circ$ são validados.
3. **Proteção Rigorosa Anti-Fogo Amigo:**
   - O ponto de impacto da trajetória parabólica é testado contra todos os aliados do esquadrão. Se qualquer companheiro estiver a menos de $8\text{ metros}$ ($\text{sqrMagnitude} < 64$), o arremesso é **abortado imediatamente**.
4. **Comunicação Tática:** Se o bot precisar desalojar um inimigo e estiver sem granadas no inventário, emite o chamado de rádio `EPhraseTrigger.NeedFrag`.

---

## 7. Tiro às Cegas e Ações Especiais de Combate

### 7.1 Tiro às Cegas (`BlindFireController.cs`)
Em situações de combate intenso onde o bot está sob cobertura e conhece a posição do inimigo a menos de $10\text{m}$:
- Testa um raycast do cano da arma até o alvo. Se houver colisão com a quina ou mureta:
  - Testa linha de visada $15\text{cm}$ acima da cabeça (`HeadPosition + Vector3.up * 0.15f`). Se desobstruída, engatilha `Player.MovementContext.SetBlindFire(1)` (**Overhead Blindfire**).
  - Se bloqueada acima, desloca $20\text{cm}$ para o lado (`Quaternion.Euler(0, 90, 0) * direction * 0.2f`). Se desobstruída, ativa `SetBlindFire(-1)` (**Side Blindfire**).
  - Descarrega a arma com dispersão angular aleatória de $\pm 3^\circ$ sem expor o corpo.

### 7.2 Pulos Táticos e Ações Agressivas (`RushEnemyAction.cs`)
Durante o rush, bots configurados com agressividade elevada utilizam a mecânica de `checkJump()`: ao se aproximarem da penúltima quina do NavMesh que antecede o contato visual com o inimigo, executam um pulo em velocidade de sprint para abrir ângulo rápido (*corner jump / bunny hop*), desestabilizando a mira do oponente.

---

## 8. Diagnóstico de Gargalos de CPU e Anti-patterns

A análise minuciosa do código revelou pontos críticos de sobrecarga de processamento no SAIN:

| Anti-pattern / Gargalo | Localização no Código | Causa Raiz | Impacto no Frame Rate |
| :--- | :--- | :--- | :--- |
| **Raycasts Síncronos em Tiro às Cegas** | [`BlindFireController.cs:176-199`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Mover/BlindFireController.cs#L176-L199) | `Physics.Raycast` síncrono com máscara `HighPolyWithTerrainMask` rodando a 5 Hz na Main Thread por bot em cobertura. | Queda de FPS e stutters durante tiroteios intensos com múltiplos bots abrigados. |
| **Simulação de Trajetória de Granada Síncrona** | [`GrenadeThrowDecider.cs:367-385`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs#L367-L385) | Laço `for` síncrono chamando `CanThrowGrenade2` da BSG para múltiplos ângulos sucessivos na mesma iteração. | Picos de frame time ($\ge 3.5\text{ms}$) no exato instante em que bots decidem arremessar explosivos. |
| **Ordenação In-Place de Inimigos com Alocação** | [`SAINBotSuppressClass.cs:209-210`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs#L209-L210) | `knownEnemies.SortBy(VisiblePathPointDistanceToEnemy)` executado síncronamente durante o loop de supressão. | Alocações constantes de delegates na Heap e ativação frequente do Garbage Collector. |
| **Amostragem Iterativa de NavMesh no DogFight** | [`DogFight.cs:180-197`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Mover/DogFight.cs#L180-L197) | Loop de 5 iterações executando `NavMesh.SamplePosition` síncrono para encontrar pontos de strafe de recuo. | Multiplica o custo de pathfinding no momento mais crítico do combate próximo. |

---

## 9. Diretrizes Arquiteturais para o TRL-Cortex

Para superar as limitações do SAIN e estabelecer um padrão de combate militar profissional de alta performance, o **TRL-Cortex** adotará as seguintes diretrizes:

1. **Doutrina Militar Real (Bounding Overwatch / Fogo e Movimento):**
   - Substituição de decisões individuais soltas por papéis táticos sincronizados: enquanto um elemento da parelha (*Mover*) avança sprintando, o outro (*Shooter / Base of Fire*) crava a mira com pre-aiming no setor de ameaça e abre fogo contínuo de supressão.
2. **Setorização Angular e Pre-Aiming de Quina ("Slicing the Pie"):**
   - Ao se aproximar de esquinas cegas, os agentes do TRL-Cortex não dependerão de raycasts imediatos na quina; utilizarão matrizes de pre-aiming angular preditivo, alinhando a arma gradualmente no ângulo provável da ameaça com postura de contenção.
3. **Cálculo de Balística e Trajetórias via Unity Job System (C# Burst):**
   - Todas as checagens de linha de tiro cego, trajetórias parabólicas de granadas e dispersão angular serão executadas em Jobs assíncronos (`RaycastCommand` e jobs matemáticos em threads de apoio), garantindo tempo de execução $\le 0.1\text{ms}$ na Main Thread.
4. **Política Rigorosa Zero-GC e Buffers Circulares Nativos:**
   - Eliminação de ordenações de listas de inimigos em runtime (`SortBy`). Uso de estruturas de dados de tamanho fixo (`UnsafeList` ou arrays nativos pré-alocados), assegurando Zero alocações por frame no ciclo de disparo e combate.
