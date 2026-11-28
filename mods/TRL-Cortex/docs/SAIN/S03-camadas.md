---
title: SAIN — S03 — Camadas BigBrain e ações
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S03 — Camadas BigBrain e ações

> Fonte: `mods/SAIN/original/SAIN/Layers` (caminhos abaixo relativos a `mods/SAIN/original`). Lista: [`S03-lista-arquivos.txt`](S03-lista-arquivos.txt). Inventário: [`S03-inventario-membros.md`](S03-inventario-membros.md): 33 arquivos e 3662 linhas, dos quais 4 são arquivos vazios (`FlankAction.cs`, `ShootAction.cs`, `AssaultAction.cs`, `HuntAction.cs`).

## 1. Resumo em linguagem simples

- **As camadas do SAIN não decidem nada.** Cada uma só pergunta à decisão do SAIN (S09) qual é a escolha atual e liga a ação correspondente. A camada fica ativa quando a decisão do SAIN não é "nenhuma". **Se o bot está passivo, a causa está na decisão (S09) e nos valores do preset (S14), não aqui.**
- **Quatro camadas valem em jogo:**
  - **Evitar ameaça** (80): luta corpo a corpo e fuga de granada;
  - **Grupo** (22);
  - **Solo** (20);
  - **Extração** (24): só com a extração do SAIN ligada, e ela vem **desligada** por padrão.
  
  A camada de depuração (99) só liga com opções de depuração. As camadas de paz e de atordoamento existem, mas não são registradas (S01 §10.2).
- **A camada de grupo tem prioridade sobre a solo.** Com uma decisão de grupo ativa (reagrupar, suprimir, procurar em grupo), o bot faz a ação de grupo mesmo tendo uma decisão de combate solo.
- **Achados de comportamento:**
  1. **"Avançar até o inimigo" não anda quando ele está a mais de 40 m** e o bot não está sob fogo. A linha que mandaria correr está **comentada**, e o bot só olha na direção do movimento. É um candidato forte a parte da "passividade" de longe.
  2. **A cirurgia cura de graça.** Depois de 30 s com a área livre, ou ao terminar uma cirurgia sem inimigo visto há 90 s, o bot recupera **a vida inteira** sem item. Ao sair da ação, braços, pernas e estômago destruídos voltam com 1 de vida.
  3. **A ação "jogar granada" não joga granada.** Ela só fala a frase. O arremesso fica em outro sistema (S10).
  4. **Ficar e atirar** dá um passo lateral aleatório de ~6 m (70° a 110° da direção do inimigo) ao começar.
  5. **O avanço agressivo (rush)** pode pular quinas e até "pular coelho" (bunny hop), conforme a personalidade.
- **O SAIN nunca impede o LootingBots de saquear durante o combate.** As duas funções para isso existem no código de interop, mas nada as chama. A interação SAIN × LootingBots fica para a análise do LootingBots.
- **Fork:** corrige a comparação de distância da extração. Em compensação, faz o bot **parar de atirar em cobertura** quando a ameaça nunca foi vista (⚠️, vai na direção da passividade).

## 2. Base — `SAINLayer`, `BotAction` e `IBotAction`

### 2.1 `SAINLayer`

`SAIN/Layers/SAINLayer.cs:12-147`, herda de `CustomLayer` do BigBrain.
- `BuildLayerName` (`:14-17`): nomes "SAIN : <nome>". `GetName` (`:128-131`) devolve `LayerName`, e `ELayer` guarda o tipo.
- Construtor `SAINLayer` (`:79-85`): assina `BaseBrain.OnLayerChangedTo += OnLayerChanged`, uma vez por camada por bot; nunca é cancelada, mas cérebro e camada são do mesmo bot.
- `GetBotComponent` (`:19-30`):
  - acha o `BotComponent` (campo `Bot`) na primeira chamada;
  - assina `DecisionManager.OnDecisionMade += BotDecisionMade` (`:58-70`): a cada decisão nova do SAIN, uma camada ativa (`_wasActive`) marca `_actionReset`;
  - `IsCurrentActionEnding` (`:32-40`) consome a marca e encerra a ação, para o BigBrain pedir a próxima.
- `CheckActiveChanged` (`:42-54`): ao ativar, **pausa a patrulha vanilla** e grava a camada ativa no bot (`SetLayer`, `:113-126`). É o que liga as peças de combate do S02 §6.1.
- `OnLayerChanged` (`:87-111`), usando `_currentLayerName`:
  - ao entrar numa camada do SAIN, para o movimento vanilla;
  - ao sair, "reancora" o movimento vanilla na posição atual (`LastGoodCastPoint`, `PrevLinkPos` etc.) e chama `SetPlayerToNavMesh`, para o vanilla não voltar ao destino antigo.
- `BotController` (`:133-136`) é atalho estático. `BuildDebugText` (`:140-146`) é o texto de depuração do BigBrain.

### 2.2 `BotAction` e `IBotAction`

- `IBotAction` (`SAIN/Layers/BotAction.cs:11-20`): `Name`, `OnPathSteeringTicked`, `OnSteeringTicked` e `UpdateMovement`. É o contrato que o sistema de movimento e de direção do SAIN chama (S08).
- `BotAction` (`:22-87`), herda de `CustomLogic`:
  - `Name`; `Bot`, achado uma vez e guardado em `_bot`; `KnownEnemies`;
  - `Start` (`:78-82`) pausa a patrulha vanilla e se registra como ação atual. `Stop` é vazio;
  - `OnSteeringTicked` (`:65-70`) é o padrão: atirar em quem der (`TryShootAnyTarget`, `:72-76`: tiro em inimigo visível ou supressão) e virar pela prioridade da direção;
  - `OnPathSteeringTicked` repassa para ele. `UpdateMovement` é vazio. `BuildDebugText` mostra o texto de depuração.
- **Instâncias:** o BigBrain cria uma lógica por bot por tipo e a **reaproveita** (BIGBRAIN 02 §8, item 3). Os campos de estado das ações sobrevivem entre usos, e cada ação zera os seus no `Start`/`Stop` (ou não; §3.7).

## 3. Camada solo — `CombatSoloLayer`

`SAIN/Layers/Combat/Solo/CombatSoloLayer.cs:8-119`. `Name` "SAIN : Combat Layer"; prioridade 20 (69 nos bosses e seguidores, 62 nos Goons; S01 §3.1).
- `IsActive` (`:72-83`): bot fora de espera, com componente, e **decisão de combate do SAIN diferente de "nenhuma"**.
- `GetNextAction` (`:12-70`): traduz a decisão (`_lastDecision`, `_lastSelfDecision`) em ação.

  | Decisão de combate | Ação |
  |---|---|
  | (cirurgia pendente, `_doSurgeryAction`) | `DoSurgeryAction` |
  | `MoveToEngage` | `MoveToEngageAction` |
  | `MeleeAttack` | `MeleeAttackAction` |
  | `FightZombies` | `FightZombiesAction` |
  | `RushEnemy` | `RushEnemyAction` |
  | `ThrowGrenade` | `ThrowGrenadeAction` |
  | `ShiftCover` | `ShiftCoverAction` |
  | `SeekCover`, `Retreat` | `SeekCoverAction` (rótulo com a autoação: recarregar, curar, estimulante) |
  | `ShootDistantEnemy`, `StandAndShoot` | `StandAndShootAction` |
  | `Search` | `SearchAction` |
  | `Freeze` | `FreezeAction` |
  | qualquer outra (`RunAway`, `CreepOnEnemy`, `DebugNoDecision`) | `StandAndShootAction` com rótulo "DEFAULT!" |

  `DogFight` e `AvoidGrenade` ficam com a camada de ameaça (§5). Se a decisão (S09) produz `RunAway` ou `CreepOnEnemy`, o bot só "fica e atira". A conferir no S09.
- `IsCurrentActionEnding` (`:85-104`): termina quando a decisão muda, quando a cirurgia passa a valer com cobertura em uso (o próprio comentário diz "this is dumb im sorry") ou quando a cirurgia acaba.
- Estado: `_currentDecision` e `_currentSelfDecision`, que são leitores públicos da decisão do bot.

### 3.1 `MoveToEngageAction` (avançar até o inimigo)

`SAIN/Layers/Combat/Solo/MoveToEngageAction.cs:8-120`.
- `Update` (`:12-91`):
  - sem inimigo, só vira;
  - **se pode atirar** (`CheckShoot`, `:101-119`: inimigo visível e olhando para o bot, ou ao alcance efetivo e com tiro livre), atira e não anda;
  - destino: última posição conhecida, ou a atual se visto há menos de 5 s; procura um ponto de cobertura no caminho (`FindPointInDirection`).
- ⚠️ **Defeito de comportamento:** com o inimigo a **mais de 40 m** e o bot sem estar sob fogo (`:63-73`), a cada 2 s (`RecalcPathTimer`) o bot só olha na direção do movimento, porque a ordem de correr `BotOwner.BotRun.Run(...)` está **comentada** (`:68`), e então **sai sem se mover**. Se o bot já estava andando, continua; se estava parado, **fica parado**.
- A menos de 40 m: corrida pedida se já se move e `TryMoveToEnemy` do vanilla a cada 2 s.
- `OnSteeringTicked` (`:93-99`): atira, olha para onde anda ou para a última posição do inimigo.

### 3.2 `RushEnemyAction` (avanço agressivo)

`SAIN/Layers/Combat/Solo/RushEnemyAction.cs:10-180`.
- `Update` → `updateRushBehavior` (`:19-35`):
  - com o inimigo na linha de visão, `enemyInSight` (`:37-46`): para a corrida e faz o movimento de luta próxima;
  - senão, `checkUpdateMove` (`:102-113`) e `updateMove` (`:121-156`): corre pelo caminho até o inimigo (S06) se ele for mais longo que `RUN_TO_COVER_MIN` do vanilla, ou anda por ele. Recalcula quando a última posição muda mais de 1 m (`CHANGE_MOVE_THRESHOLD`, `_lastMovePos`, `_updateMoveTime`).
- Pulos:
  - `checkJump` (`:60-76`) pula na quina final do caminho;
  - `checkJumpEnemyInSight` (`:78-100`) pula, ou entra em "pulo coelho" (`_shallBunnyHop`), com o inimigo à vista;
  - o controle fica em `TryJumpTimer` e `_shallTryJump`, sorteados no `Start` (`:161-170`) pelas chances da personalidade (`CanJumpCorners`, `JumpCornerChance`, `BunnyHopChance`). Precisa de `JUMP_TOGGLE` no bot e no preset global.
  
  **Responde em parte à pergunta 1 do Waypoints: o SAIN faz o bot pular, mas só no rush.**
- `OnSteeringTicked` (`:48-58`): atira ou suprime. `Stop` (`:175-179`) zera o estado de luta próxima. `_enemy` guarda o alvo.

### 3.3 `StandAndShootAction` (ficar e atirar)

`SAIN/Layers/Combat/Solo/StandAndShootAction.cs:11-85`.
- `Start` (`:24-34`): `moveShoot` (`:36-47`) tenta um **passo lateral** com `FindSwingMovePosition` (`:49-79`):
  - ângulo de 70° a 110° para um lado sorteado, 6 m + ruído;
  - um `NavMesh.SamplePosition` de 3 m e um `NavMesh.Raycast`;
  - só a menos de 50 m e fora da posição deitada.
  
  Sem passo, para. Segura a inclinação por `STAND_AND_SHOOT_HOLDLEAN_DURATION` (0,66 s). O resultado fica em `shallMoveShoot`.
- `Update` (`:13-20`): só ajusta a postura para a cobertura (S08). `Stop` (`:81-84`).

### 3.4 Cobertura — `SeekCoverAction`, `ShiftCoverAction` e `DoSurgeryAction`

- `SeekCoverAction` (`SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:12-242`), usada em procurar cobertura, recuar e fugir de granada:
  - `Update` (`:14-47`): atualiza a cobertura (S07). Sem cobertura em uso, ajusta a postura. Com cobertura, pode deitar (`TrySetProneConditional`). Há um caso estranho: deita se o inimigo está visível e o bot **recarregando** em pé.
  - `OnSteeringTicked` (`:49-62`): atira ou suprime; se não pode, larga a mira; vira; inclina (`checkSetLean`).
  - Inclinação, com `CurrentLean` e `ChangeLeanTimer`:
    - `checkSetLean` (`:64-89`) e `setLean` (`:91-118`) alternam entre inclinar para a quina cega (`FindLeanFromBlindCornerAngle`, S08) e voltar, com tempos sorteados;
    - `ShallHoldLean` (`:137-157`) mantém a inclinação com o inimigo visível e no tiro, ou visto há menos de 3 s;
    - `checkLeanIntoObject` (`:122-135`) evita inclinar para dentro de uma parede (raio de `RAYCAST_LEAN_HITOBJECT_DIST` = 0,5 m).
  - `Start` (`:162-167`) e `Stop` (`:169-175`; para de procurar cobertura). `BuildDebugText`.
- `ShiftCoverAction` (`SAIN/Layers/Combat/Solo/Cover/ShiftCoverAction.cs:11-145`), trocar de cobertura:
  - `Update` (`:13-34`): procura um ponto novo (`FindPointToGo`, `:55-100`): mais **alto** que o atual, não usado (`UsedPoints`), a mais de ~2,2 m de um usado. Vai até ele (`NewPoint`, com velocidade e postura da personalidade em `GetSpeed`/`GetPose`). Ao chegar, ou sem ponto, avisa a decisão (`ShiftCoverComplete`).
  - ⚠️ O laço interno aceita o ponto se ele estiver longe de **qualquer** ponto usado, não de **todos**, e pede o movimento a cada candidato testado. Detalhe no S07.
  - `OnSteeringTicked`, `Start`, `Stop` e `BuildDebugText`.
- `DoSurgeryAction` (`SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs:9-112`), cirurgia:
  - `checkDoSurgery` (`:16-46`): com a área livre (S12), para, deita se puder e usa o kit cirúrgico do vanilla (`SurgicalKit.ApplyToCurrentPart`). Sem área livre, levanta, cancela a cura e faz o movimento de luta próxima.
  - ⚠️ **Cura de graça:**
    - passados 30 s na ação sem conseguir começar (`_actionStartedTime`), `RestoreFullHealth` (`:31-35`);
    - ao terminar uma cirurgia (`onSurgeryDone`, `:54-70`) ainda com trabalho e sem inimigo visto há 90 s, `RestoreFullHealth` também;
    - no `Stop` (`:83-92`), **todas** as partes de `SurgeryParts` (braços, pernas, estômago) recebem `RestoreBodyPart(part, 1f)`: uma parte destruída volta com 1 de vida.
    
    Conflita com o realismo do ICM (TRL-ImmersiveCombatMedicine) e com a medicina vanilla (N12). Detalhe no S12.
  - `OnSteeringTicked`, `Start` (pausa 3 s; `_startSurgeryTime`) e `BuildDebugText`.

### 3.5 Busca — `SearchAction`

`SAIN/Layers/Combat/Solo/SearchAction.cs:12-253`. Também usada pela camada de grupo.
- `Start` (`:29-34`): `subscribeToBotEvents` (`:238-246`; `OnEnemyRemoved` e `OnEnemyChanged`, uma vez por instância, porque a instância é reaproveitada, `_subscribed`) e `setSearchTarget` (`:143-146`).
- `Update` (`:43-65`):
  1. `setTargetEnemy` (`:124-141`) troca o alvo se ele sumiu;
  2. se o alvo está visível, faz luta próxima;
  3. se o alvo foi **ouvido em paz** (furtivo), não corre;
  4. senão, `checkShouldSprint` (`:186-236`): corre com chance da personalidade, sempre se o pedido é "ajudar", se o alvo é atirador de elite ou se o equipamento dele vale menos da metade do do bot. Estado em `_sprintEnabled` e `_sprintTimer`;
  5. `talk` (`:148-165`): Scav murmura (40%) perto do lugar procurado (`_haveTalked`);
  6. `Search.Search` (S11).
- `OnSteeringTicked` (`:67-92`): atira ou suprime, olha para a última posição. `checkWeapon` (`:167-184`, `_nextCheckWeaponTime`) **confere munição ou câmara** a cada ~3 min, se o alvo sumiu há mais de 30 s.
- `checkClearEnemy` (`:94-104`), `enemyChanged` (`:106-117`), `clearSearchTarget` (`:119-122`) e `Stop` (`:36-41`). `BuildDebugText`.

### 3.6 Outras ações solo — `DogFightAction`, `FreezeAction`, `MeleeAttackAction`, `FightZombiesAction` e `ThrowGrenadeAction`

- `DogFightAction` (`SAIN/Layers/Combat/Solo/DogFightAction.cs:8-37`): movimento de luta próxima (S08) com tiro. `Update`, `OnSteeringTicked`, `Stop` e `BuildDebugText`.
- `FreezeAction` (`SAIN/Layers/Combat/Solo/FreezeAction.cs:7-20`): para (`Start`) e ajusta a postura (`Update`).
- `MeleeAttackAction` (`SAIN/Layers/Combat/Solo/MeleeAttackAction.cs:31-45`): repassa ao corpo a corpo do vanilla (`Melee.RunToEnemyUpdate`). O construtor `MeleeAttackAction` e o `Update` fazem isso; `OnSteeringTicked` é vazio.
- `FightZombiesAction` (`:7-29`): contra infectado, recua se a menos de 10 m, para se a mais de 20 m e atira. Sem alvo de tiro, faz luta próxima. Método `Update`.
- `ThrowGrenadeAction` (`SAIN/Layers/Combat/Solo/ThrowGrenadeAction.cs:7-29`):
  - `Start` só grita "granada" se há um colega perto;
  - `Update` marca `Stopped` depois de 1 s (`StartTime`) ou com os membros protegidos;
  - **não lança nada**. ⚠️ `Stopped` nunca volta a `false`: com a instância reaproveitada, fica `true` depois do primeiro uso. Sem efeito, porque nada lê o campo. O lançamento real fica no S10.

### 3.7 Estado reaproveitado entre usos

Como a lógica é reaproveitada (§2.2), cada ação precisa zerar o próprio estado:
- `ShiftCoverAction` zera no `Stop`;
- `RushEnemyAction` e `SearchAction` zeram no `Start`/`Stop`;
- `ThrowGrenadeAction` não zera (`Stopped`, §3.6);
- `MoveToEngageAction` mantém o `RecalcPathTimer`. Inofensivo.

## 4. Camada de grupo — `CombatSquadLayer`

`SAIN/Layers/Combat/Squad/CombatSquadLayer.cs:10-90`. `Name` "SAIN : Squad Layer"; prioridade 22 (acima da solo; 70 e 64 nos bosses e Goons).
- `IsActive` (`:46-73`): bot ativo, **sem autoação** (recarregar, curar), decisão de combate diferente de luta próxima e **decisão de grupo diferente de "nenhuma"**. Ou seja, **a decisão de grupo vence a solo** sempre que existe.
- `GetNextAction` (`:14-44`), guardando `LastActionDecision`:

  | Decisão de grupo | Ação |
  |---|---|
  | `Regroup` | `RegroupAction` |
  | `Suppress` | `SuppressAction` |
  | `Search`, `Help` | `SearchAction` |
  | `GroupSearch` | líder: `SearchAction`; outros: `FollowSearchParty` |
  | `PushSuppressedEnemy` | `RushEnemyAction` |
  | qualquer outra (`Surround`, `Retreat`, `BoundingRetreat`, `SpreadOut`, `HoldPositions`) | `RegroupAction` com rótulo "DEFAULT!" |

  Cercar, recuar em lances, espalhar e segurar posição **não têm ação**: viram reagrupar. A conferir no S09 se a decisão chega a produzi-las.
- `IsCurrentActionEnding` (`:75-87`): termina quando a decisão de grupo muda.

### 4.1 Ações de grupo — `RegroupAction`, `SuppressAction` e `FollowSearchParty`

- `RegroupAction` (`SAIN/Layers/Combat/Squad/RegroupAction.cs:8-55`): vai até o líder, correndo se o líder está a mais de 30 m e o inimigo longe (mais de 50 m) e fora de vista. Reavalia a cada 1 s (`_nextChangeSprintTime`). Métodos `Update` e `OnSteeringTicked`.
- `SuppressAction` (`SAIN/Layers/Combat/Squad/SuppressAction.cs:7-54`): anda pelo caminho até o inimigo enquanto suprime (`Update`, `OnSteeringTicked`). `Start`; `Stop` zera a supressão.
- `FollowSearchParty` (`SAIN/Layers/Combat/Squad/FollowSearchParty.cs:9-129`): segue o líder na busca em grupo.
  - `MoveToLead` (`:46-89`) recalcula a posição a cada 0,25 a 2 s (`_nextUpdatePosTime`, `_LastLeadPos`).
  - `GetPosNearLead` (`:91-109`) põe o bot 2 m atrás do líder, com `SamplePosition` e `NavMesh.Raycast`.
  - Corre se a mais de 20 m. `_enemy` liga a busca. Métodos `Update`, `OnSteeringTicked`, `Start` e `Stop`.

## 5. Ameaça imediata — `SAINAvoidThreatLayer`

`SAIN/Layers/SAINAvoidThreatLayer.cs:10-82`. `Name` "SAIN : Avoid Threat"; prioridade 80, empatada com a `AvoidDanger` vanilla. No empate a camada de mod vence (BIGBRAIN 02 §3.3).
- `IsActive` (`:45-56`) e `CheckDecisionsForBot` (`:58-66`): decisão de combate `DogFight` ou `AvoidGrenade`.
- `GetNextAction` (`:14-43`): `DogFightAction` (o rótulo diz o motivo: inimigo perto, cobertura descoberta ou tiro na cobertura) ou `SeekCoverAction` para a granada. Guarda `_lastActionDecision`.
- `IsCurrentActionEnding` (`:68-75`) e `CurrentDecision`.
- **Fora desses dois casos**, a `AvoidDanger` vanilla (80) continua com flash, luz, artilharia, BTR, fumaça e mina (N07b C1). O SAIN não a remove (S01 §3.2).

## 6. Extração — `ExtractLayer`, `ExtractAction`, `LootingBotsInterop` e `SAINLootingBotsIntegration`

### 6.1 `ExtractLayer`

`SAIN/Layers/Extract/ExtractLayer.cs:11-196`. `Name` "SAIN : Extract"; prioridade 24; construtor `ExtractLayer`.
- `IsActive` (`:23-34`) exige três coisas:
  - `allowedToExtract` (`:45-50`): extração ligada no bot, `SAIN_EXTRACT_TOGGLE` ligado (**`false` por padrão**) e bot autorizado (S12);
  - um motivo (`hasExtractReason`, `:52-55`);
  - um ponto (`hasExtractLocation`, `:57-74`: procura uma saída e descarta uma que deixou de valer, como o carro que já partiu).
  
  **Com o preset padrão a camada nunca liga, e os PMCs saem pela `Exfiltration` vanilla (79), que só age sem inimigo (N08 §6).**
- Motivos:
  - `ExtractFromTime` (`:82-103`): pouco tempo de raid sobrando (fração da personalidade) e sem inimigo, ou menos de 2 min. **Desligado com o QuestingBots**;
  - `ExtractFromInjury` (`:105-131`): morrendo e sem item de cura, sem inimigo visto há 30 s (falas `_nextSayNeedMedsTime`, `_nextSayImLeavingTime`);
  - `ExtractFromLoot` (`:137-163`): mochila cheia de valor, com o LootingBots (`SAINLootingBotsIntegration`, `FullOnLoot`, `HasActiveThreat`, `_loggedExtractLoot`);
  - `ExtractFromExternal` (`:180-192`): pedido externo (QuestingBots, S01 §7.1; `_loggedExtractExternal`).
- `IsInExtractArea` (`:76-80`): ⚠️ compara a distância **ao quadrado** com `MinDistanceToStartExtract` (6), que é linear: na prática, ~2,45 m. O fork corrige só na ação.
- `GetNextAction`, `IsCurrentActionEnding` e `Logged`.

### 6.2 `ExtractAction`

`SAIN/Layers/Extract/ExtractAction.cs:15-296`.
- `Update` (`:37-98`): corre ao ar livre fora de combate (`shallSprint`, `IsFightingEnemy` em `:107-110`). Chegando, `StartExtract`; senão, `MoveToExtract`. `SetStatus` grava o estado.
- `MoveToExtract` (`:114-169`): recalcula o caminho a cada 4 s (`ReCalcPathTimer`).
  - `canMoveToExtract` (`:190-218`) testa o caminho.
  - Se o caminho é parcial e o bot chegou ao fim dele, troca de saída. **Já trata caminho parcial**, que é a obrigação WO1 do Waypoints para o Cortex.
- `shouldStartExtract` (`:171-188`, `ExtractStarted`): ⚠️ compara a distância ao quadrado com 6 e 12 (lineares). Começa a ~2,45 m e reseta a ~3,46 m. O fork corrige.
- `StartExtract` (`:220-258`, `ExtractTimer`):
  - pega o tempo da saída e `ActivateExfil` (`:260-291`): **o bot aciona a saída** (`OnItemTransferred`, contagem do carro), como faria o jogador;
  - para o movimento;
  - no fim, registra, **marca o bot como morto** (`IsAlive = false`, para os outros bots largarem a informação dele) e tira do mapa (`LeaveData.RemoveFromMap`).
- `Start`/`Stop`, `_sayExitLocatedTime` e `MinDistanceToStartExtract` (6 m).

### 6.3 Interop com o LootingBots — `LootingBotsInterop` e `SAINLootingBotsIntegration`

- `LootingBotsInterop` (`SAIN/Layers/Extract/LootingBotsInterop.cs:10-159`), namespace `LootingBots`, cópia do modelo do LootingBots.
  - `IsLootingBotsLoaded` (`:27-37`) e `Init` (`:43-70`), com `_LootingBotsLoadedChecked`, `_LootingBotsInteropInited`, `_IsLootingBotsLoaded` e `_LootingBotsExternalType`. Procura `"LootingBots.External, skwizzy.LootingBots"`, que bate com o mod (`mods/SPT-LootingBots/original/LootingBots/External.cs:7-9`, assembly `skwizzy.LootingBots`).
  - Resolve os métodos: `AccessTools.Method(_LootingBotsExternalType, "ForceBotToScanLoot")`, `AccessTools.Method(_LootingBotsExternalType, "PreventBotFromLooting")`, `AccessTools.Method(_LootingBotsExternalType, "CheckIfInventoryFull")`, `AccessTools.Method(_LootingBotsExternalType, "GetNetLootValue")` e `AccessTools.Method(_LootingBotsExternalType, "GetItemPrice")`. Ficam em `_ForceBotToScanLootMethod`, `_PreventBotFromLootingMethod`, `_CheckIfInventoryFullMethod`, `_GetNetLootValueMethod` e `_GetItemPriceMethod`.
  - Embrulhos por `Invoke`: `TryForceBotToScanLoot` (`:75-87`), `TryPreventBotFromLooting` (`:94-106`), `CheckIfInventoryFull` (`:111-123`), `GetNetLootValue` (`:128-140`) e `GetItemPrice` (`:146-158`).
  - ⚠️ **`TryForceBotToScanLoot` e `TryPreventBotFromLooting` não são chamados em lugar nenhum do SAIN.** O SAIN nunca manda o LootingBots parar de saquear em combate.
  - ⚠️ `GetItemPrice` passa um `LootItem`, mas o LootingBots espera um `Item` (`External.cs:109`). Chamado, daria erro de argumento. Só o chama um método privado sem uso (`SAINLootingBotsIntegration.GetItemPrice`).
- `SAINLootingBotsIntegration` (`SAIN/Layers/Extract/SAINLootingBotsIntegration.cs:8-90`), criada sob demanda pela camada de extração. Campos `BotOwner` e `SAIN`.
  - `Update` → `UpdateLootingBotsInfo` (`:59-71`): a cada 5 s (`UpdateInfoTimer`), lê `NetLootValue` e `FullInventory` do LootingBots por reflexão.
  - `CheckStatus` (`:26-35`) e `CanExtractFromLootValue` (`:37-44`): marcam `FullOnLoot` com valor acima do limite de exceção, ou mochila cheia e valor acima do mínimo por tipo (`GetMinNetLootValue`, `MinLootValPMC`, `MinLootValSCAV`, `MinLootValOther`, `MinLootValException`, `randomizationFactor`).
  - `GetItemPrice` sem uso.
  - Só roda com a extração do SAIN ligada.

## 7. Depuração e camadas não registradas — `DebugLayer`, `RunningAction`, `CrawlAction`, `DebugOverlay`, `PeacefulLayer` e `FlashBangedLayer`

- `DebugLayer` (`SAIN/Layers/Debug/DebugLayer.cs:7-67`): `Name` "SAIN : SAIN Debug"; prioridade 99 em todos os grupos; construtor `DebugLayer`.
  - `IsActive` (`:34-46`) liga com "forçar correr" ou "forçar rastejar".
  - ⚠️ A expressão `GetBotComponent() && A || B` (`:42-43`) deixa a camada ativa com "rastejar" **mesmo sem componente**, por precedência de operadores. Só com depuração ligada.
  - `GetNextAction` (o teste de granada está comentado), `IsCurrentActionEnding` e `CurrentDecision`.
- `RunningAction` (`SAIN/Layers/Debug/RunningAction.cs:9-66`) e `CrawlAction` (`SAIN/Layers/Debug/CrawlAction.cs:9-55`): correm até um ponto aleatório a 100 m, com até 10 `SamplePosition` + `CalculatePath` por tentativa (`findRandomPlace`/`FindRandomPlace`, `_runDestination`, `nextRandomRunTime`). Métodos `Update`, `OnSteeringTicked` e `BuildDebugText`.
- `DebugOverlay` (`SAIN/Layers/DebugOverlay.cs:13-466`): monta o texto de depuração do BigBrain com `AddBaseInfo`, `AddMoveData`, `getEnemy2Show`, `decisionInfo`, `CreateEnemyInfo`, `getPercentSpotted` e `addPlaceInfo`. Só aparece com a depuração do BigBrain.
- A camada de paz (`SAIN/Layers/Peace/PeacefulLayer.cs:11-196`), classe `PeacefulLayer`:
  - cópia da camada de extração (`Name` "SAIN : Peaceful"), com os mesmos motivos e membros (construtor `PeacefulLayer`, `GetNextAction`, `IsActive`, `allowedToExtract`, `hasExtractReason`, `hasExtractLocation`, `IsInExtractArea`, `ExtractFromTime`, `ExtractFromInjury`, `ExtractFromLoot`, `ExtractFromExternal`, `HasActiveThreat`, `FullOnLoot`, `SAINLootingBotsIntegration`, `_nextSayImLeavingTime`, `_nextSayNeedMedsTime`, `_loggedExtractLoot`, `_loggedExtractExternal`, `Logged`, `IsCurrentActionEnding`);
  - devolve `ExtractAction`;
  - **não é registrada** (S01 §10.2).
- `FlashBangedLayer` (`SAIN/Layers/Flashbanged/PeacefulLayer.cs:7-40`): `Name` "SAIN : FlashBanged"; construtor `FlashBangedLayer`. `IsActive` sempre `false`; `GetNextAction` e `IsCurrentActionEnding` copiados. **Não registrada.** Código morto.
- Arquivos vazios: `Combat/Solo/FlankAction.cs`, `Combat/Solo/ShootAction.cs`, `Combat/Squad/AssaultAction.cs` e `Combat/Squad/HuntAction.cs`. Os nomes indicam táticas planejadas e não feitas: **flanquear**, atirar, assaltar e caçar.

## 8. As camadas vanilla que ficam acima do SAIN (pergunta do S01)

Com base no S01 §3.2 e nas condições do EFT núcleo:

| Camada vanilla | Prioridade | Quando age (EFT núcleo) | Efeito sobre o SAIN |
|---|---|---|---|
| `AvoidDanger` | 80 | flash, luz, artilharia, granada, BTR, fumaça em paz, mina (N07b §1) | Correto: o SAIN só cobre a luta próxima e a granada. O vanilla trata o resto, e no empate o SAIN vence quando também quer agir |
| `Malfunction` | 78 | arma em pane (N07b §2) | Correto e curto: segura 0,25 s, depois manda consertar |
| `Exfiltration` (PMC) | 79 | quer sair, **sem inimigo** (N08 §6) | Não rouba combate. É a saída padrão do PMC, porque a do SAIN vem desligada |
| `FightRequest` (`FightReqNull`) | 65–74 | pedido de um colega; só granada e "ir até ponto" têm quem peça (N07b, N05b) | Raro. Quando acontece, o vanilla assume até cumprir o pedido |
| `Warn` | 73–75 | avisar um jogador (Rogue, raiders, bosses) (N08 §6) | Atrasa o combate desses bots enquanto avisam. É parte do comportamento deles |
| lutas próprias dos bosses (ex.: Partisan, sectário com granada suicida) | 70–150 | específicas | Esses bosses ficam majoritariamente vanilla; o SAIN entra só quando elas não agem |

**Conclusão:** as camadas que sobram acima do SAIN **não explicam a passividade**. São reações curtas ou específicas. A passividade vem da decisão do SAIN (S09) e dos valores (S14), mais o defeito de 40 m do §3.1.

## 9. Diferenças do fork multithread

| Arquivo | Original | Fork | Origem | Veredito |
|---|---|---|---|---|
| `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs:52-61`, `:100-139` | Em cobertura, atira e suprime sempre que pode | Se a ameaça é **pessoal e nunca vista** (levou tiro de alguém que não viu), **para de atirar** quando chega à cobertura e só inclina, com espera de 1 a 5 s | Item de comportamento do fork ("01-spec §10"), `CR-01-04`, `CR-02-02` | ⚠️ Arriscado: reduz o fogo de resposta, ou seja, deixa o bot mais passivo exatamente quando leva tiro. Não medido isolado. O próprio comentário registra parte da spec não implementada ("raio crescente") |
| `SAIN/Layers/Extract/ExtractAction.cs:171-181` | Distância ao quadrado comparada com 6 e 12 | Compara com 36 e 144 | `AUD-04-06` | 🔧 Correção (a extração começa a 6 m de verdade). ⚠️ A mesma comparação errada continua em `ExtractLayer.IsInExtractArea` |

Os outros 31 arquivos são iguais, fora o BOM (➖). **O fork não muda** o defeito dos 40 m, a cura de graça, a granada que não é lançada nem o interop do LootingBots não usado.

## 10. Respostas às perguntas do S03

1. **Prioridade e condição de entrada de cada camada; convivência com vanilla e outros mods.** As prioridades estão no S01 §3.1.
   - Condições (§3, §4, §5, §6): todas dependem da decisão do SAIN (S09), exceto a extração, que depende de motivos próprios e de uma opção desligada.
   - Convivência com o vanilla: §8.
   - Com o LootingBots, o SAIN não o freia em combate (§6.3). Com o QuestingBots, desliga a extração por tempo (§6.1). Os dois ficam para a análise de interop.
2. **Onde o fork com config personalizada pode ter ficado passivo.** Não há trava nas camadas: elas seguem a decisão.
   - Dois pontos de código empurram para a passividade: o avanço que não anda a mais de 40 m (§3.1, original e fork) e, só no fork, o "parar de atirar em cobertura" contra ameaça não vista (§9).
   - O resto está na decisão e nos valores (S09, S14).

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S3-C1 | Camadas finas que só traduzem a decisão. | **Copiar a ideia:** no Cortex, a camada BigBrain é só hospedeira (BIGBRAIN O1), e a decisão fica num sistema próprio. |
| S3-C2 | Avanço a mais de 40 m com a ordem de correr comentada. | **Corrigir no desenho:** avanço de longe com rota coberta (lances, cobertura em cobertura), não ficar parado. |
| S3-C3 | Decisões sem ação (cercar, recuar em lances, espalhar, segurar posição, flanquear, caçar) e arquivos vazios de flanco e caça. | São **táticas que o SAIN prometeu e não fez**. Entram como candidatas do Cortex (doutrina CQB, emboscada, escalonamento em campo aberto). |
| S3-C4 | Cura de graça na cirurgia. | **Não copiar.** No Cortex, a cura usa itens e tempo de verdade (ICM). |
| S3-C5 | Pulo só no rush; bunny hop por personalidade. | Avaliar no S08 (pergunta 1 do Waypoints); pulo como parte do movimento, não só do rush. |
| S3-C6 | SAIN não freia o LootingBots em combate. | Decidir na análise de interop do LootingBots (saque embutido × LootingBots). |
| S3-C7 | Fork: parar de atirar em cobertura contra ameaça não vista. | **Não adotar** sem medir; vai contra a meta "agressivo e perigoso". |

## Checklist de cobertura (S03)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Layers/SAINLayer.cs`, `SAIN/Layers/BotAction.cs` | `SAINLayer`, `BotAction`, `IBotAction` | §2 |
| `SAIN/Layers/Combat/Solo/*` (12 com código + 2 vazios) | `CombatSoloLayer`, `MoveToEngageAction`, `RushEnemyAction`, `StandAndShootAction`, `SeekCoverAction`, `ShiftCoverAction`, `DoSurgeryAction`, `SearchAction`, `DogFightAction`, `FreezeAction`, `MeleeAttackAction`, `FightZombiesAction`, `ThrowGrenadeAction` | §3 |
| `SAIN/Layers/Combat/Squad/*` (4 com código + 2 vazios) | `CombatSquadLayer`, `RegroupAction`, `SuppressAction`, `FollowSearchParty` | §4 |
| `SAIN/Layers/SAINAvoidThreatLayer.cs` | `SAINAvoidThreatLayer` | §5 |
| `SAIN/Layers/Extract/*` (4) | `ExtractLayer`, `ExtractAction`, `LootingBotsInterop`, `SAINLootingBotsIntegration` | §6 |
| `SAIN/Layers/Debug/*` (3), `SAIN/Layers/DebugOverlay.cs`, `SAIN/Layers/Peace/PeacefulLayer.cs`, `SAIN/Layers/Flashbanged/PeacefulLayer.cs` | `DebugLayer`, `RunningAction`, `CrawlAction`, `DebugOverlay`, `PeacefulLayer`, `FlashBangedLayer` | §7 |

## Errata

- **2026-11-01 (achado no S09):** o resumo, o §3.1, a conclusão do §8 e a resposta 2 do §10 tratam o defeito dos 40 m do `MoveToEngageAction` como candidato à passividade. **A decisão `MoveToEngage` nunca é escolhida.** A função que a escolheria (`shallMoveToEngage`) existe, mas nada a chama ([S09 §4](S09-decisao-combate.md)). O defeito dos 40 m está **adormecido**. A passividade vem de a árvore de decisão não ter um ramo de "avançar" ([S09 §4.3](S09-decisao-combate.md)).
- **Também do S09:** `RunAway`, `CreepOnEnemy` e `AvoidGrenade` também nunca são produzidas, então o "fica e atira" com rótulo "DEFAULT!" do §2 não acontece na prática. Das decisões de grupo, só quatro são produzidas: empurrar o suprimido, busca em grupo, suprimir e ajudar. "Reagrupar" e as que viram reagrupar (§6) não acontecem.
- **2026-11-01 (achado no S12):** o resumo e o §3.4 dizem que a cirurgia cura de graça por três caminhos. Dois deles **não acontecem**: `AreaClearForSurgery` nunca é escrito (só lido), então a ação nunca entra no ramo "área livre", nunca usa o kit e nunca chama `RestoreFullHealth`. O que acontece de fato é o terceiro caminho: a decisão de cirurgia acende por 0,1 s a cada ~2 s, e a cada saída da ação o `Stop` restaura braços, pernas e estômago **destruídos** com 1 de vida e a máxima cheia, sem kit e sem olhar inimigos. Detalhe no [S12 §2.2](S12-medicina-extracao-ambiente.md).
