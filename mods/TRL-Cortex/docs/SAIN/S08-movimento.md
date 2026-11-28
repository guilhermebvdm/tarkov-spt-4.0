---
title: SAIN — S08 — Movimento
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S08 — Movimento

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S08-lista-arquivos.txt`](S08-lista-arquivos.txt). Inventário: [`S08-inventario-membros.md`](S08-inventario-membros.md) (28 arquivos, 5603 linhas, 46 tipos, 12 patches).
> Contexto vanilla: EFT núcleo [N05a](../EFT-NUCLEO/N05a-movimento-giro-portas.md) (andar, giro e portas do jogo) e [N06c](../EFT-NUCLEO/N06c-caminhos.md) (caminhos). Waypoints: [W01](../WAYPOINTS/W01-malha-caminho-ativacao.md) e [W02](../WAYPOINTS/W02-portas-bloqueios-depuracao.md).

## 1. Resumo em linguagem simples

- **Em combate, o SAIN anda com um motor próprio e desliga o do jogo.**
  - Ele calcula o caminho na malha, segue esquina por esquina e decide quando correr pela estamina e pelo ângulo da curva.
  - Enquanto isso, o andar do jogo base fica parado: dois patches desligam o motor vanilla, e um terceiro faz o cálculo de caminho do jogo falhar sempre.
  - Nenhuma ação do SAIN usa o motor vanilla, então isso não quebra nada por dentro.
- **Travou no caminho?** O seguidor de caminho tenta, em ordem:
  1. com 0,5 a 1 s parado, **escalar** (a escalada do jogo);
  2. com 1 a 2 s parado, **pular**;
  3. com 2 s parado, **recalcular** o caminho.
- **Resposta à pergunta 1 do Waypoints:** o SAIN **não planeja** pulo nem escalada na rota. Ele só escala ou pula **depois de travar**. Existe um buscador de "atalho por cima do obstáculo" (`FindVaultPoint`), mas **nada o chama**.
- **O destravamento "de verdade" está desligado.** A classe de destravamento (teleporte quando nenhum humano vê, escalada automática, checagem de posição) só roda uma corrotina **vazia** por bot a cada frame. A opção `VAULT_UNSTUCK_TOGGLE` desliga só essa classe morta: **não desliga** a escalada que acontece de fato. O fork mantém tudo igual.
- **Para onde o bot olha:** existe uma fila de prioridades:
  1. mirando;
  2. atirando à mão;
  3. inimigo visível;
  4. levou tiro de um terceiro;
  5. sob fogo;
  6. som de perigo;
  7. última posição do inimigo (até 3 s, depois até 60 s);
  8. olhar aleatório.
- **Postura:** abaixa atrás de obstáculo baixo, deita para curar ou recarregar se o inimigo está longe, inclina só na esquina por onde o inimigo pode aparecer, e atira às cegas por cima ou pelo lado da cobertura. Sem inimigo, **usa a postura de patrulha do jogo** (arma baixa), o que interessa às stances (perguntas para depois §1).
- **Defeitos:**
  1. **Portas: o intervalo entre interações nunca é gravado.** O bot pode mexer na mesma porta a cada ~1 s. Pior: uma porta **aberta** que fica no caminho é **fechada**. Juntos, explicam bot abrindo e fechando porta sem parar (a confirmar em jogo).
  2. **Patch de postura do fork morto (❌):** o fork trocou a leitura do jogador por um campo (`IsBot`) que o jogo nunca preenche. A regra "bot correndo fica de pé" deixou de funcionar no fork.
  3. **Patches que valem para todos os bots, até os sem SAIN:**
     - o jogo passa a tratar todo bot como jogador na física do corpo;
     - bot atira em qualquer estado do corpo (correndo, pulando, abrindo porta);
     - mudar de postura e mirar não gastam estamina;
     - bot do SAIN nunca fica sobrecarregado pelo peso.
  4. Rastejar não foi implementado (as funções lançam erro; nada as chama).
- **Custo invisível ao BotMeter:** tudo isso roda no tick do componente do bot (S02), que o gancho `sain_bot` não mede. O caro é o cálculo de caminho **síncrono**: cada pedido de movimento faz um `NavMesh.CalculatePath` e cria um caminho novo.
- **Moita (perguntas §4):** não existe lógica de "sair da moita". A detecção de travado só funciona **com o bot andando** (falta de progresso até a esquina). Um bot parado e cego dentro da moita não aciona nada.

## 2. O motor de movimento — `SAINMoverClass` e `IBotPathFinder`

`SAIN/Classes/Bot/Mover/SAINMoverClass.cs:11-658`. Tick "fora de espera". O construtor `SAINMoverClass` cria as peças `BlindFire`, `Lean`, `Prone`, `Pose` e `DogFight` (§5, §6), e dois caminhos preparados (`_preparedPath1`, `_preparedPath2`, §3).
- `ManualUpdate` (`:52-75`):
  1. postura, inclinação e tiro às cegas a cada frame;
  2. com camada do SAIN ativa: `Bot.CurrentAction.UpdateMovement` (a ação de S03 decide o destino);
  3. depois `CheckTickPath` (`:77-97`): se há caminho ativo (`_activePath`), recalcula quando pedido (`TriggerRecalcPath`, `:361-374`) e avança o caminho (`TickPath`). Sem caminho, só gira o olhar (`TickPlayerSteering`);
  4. `UpdateStance` (§5.4).
- **Pedidos de movimento:**
  - `RunToPoint` (`:142-183`), `WalkToPoint` (`:247-281`): chegou perto (`BASE_DESTINATION_REACH_DIST` 0,5 m)? Pronto. O destino é quase o mesmo (`TryUpdatePath`)? Só ajusta a corrida. Senão, `CanGoToPoint` e `TriggerNewMove`;
  - `RunToPointByWay` (`:185-243`) e `WalkToPointByWay` (`:283-334`) recebem um caminho já calculado (cobertura, caminho até o inimigo);
  - `TriggerNewMove` (`:341-359`): com caminho ativo, cancela (efeito em 0,33 s, §3) e prepara o **outro**. `PathComplete` (`:101-136`) troca para o preparado quando o ativo termina. Dois caminhos fixos, sem alocar a cada troca.
- `CanGoToPoint` (`:432-454`): exige o bot na malha, `SamplePosition` de 0,5 m no destino e **um `NavMesh.CalculatePath` síncrono com um `NavMeshPath` novo** a cada chamada. Caminho parcial é recusado quando `mustHaveCompletePath` (o padrão).
- Cobertura: `GoToCoverPoint` (`:456-472`) e `CanGoToCoverPoint` (`:474-491`) recalculam o caminho do ponto (S07 §3.4) se tem mais de 0,5 s, também síncrono. `TryRecalcCoverPointPath` (`:493-507`) sem uso.
- Pulo e escalada: `TryJump` (`:538-548`, no máximo um a cada 0,5 s, `_nextJumpTime`, `TimeLastJumped`) e `TryVault` (`:550-558`, `MovementContext.TryVaulting`, `TimeLastVaulted`).
- Outros: `SetTargetPose`, `SetTargetMoveSpeed`, `Stop`, `PauseMovement`, `RecalcPath`, `Dispose` (`_disposing`).
- **Sem uso ou incompletos:**
  - `CrawlToPoint` (`:427-430`) lança `NotImplementedException`;
  - `CheckSetBotToNavMesh` (`:594-627`) não é chamado e termina num `if` vazio (`_ungroundedTime`, `_movingTime`, `_timeAfterJumpVaultReset`).
- `IBotPathFinder` (`SAIN/Classes/Bot/Mover/BotPathData.cs:12-38`): `ActivePath`, `Moving`, `Running`, `Crawling` e os eventos `OnPathComplete`, `OnPathCornerSet` e `OnPathCornerComplete`, disparados por `PathComplete`, `PathCornerSet` e `PathCornerComplete`. `PathSteeringTicked` gira o olhar quando o caminho não está correndo.
- **Interop:** os eventos de esquina não têm ouvinte no SAIN.

## 3. Seguir o caminho — `BotPathDataManual`, `IBotPathData`, `BotPathCorner`, `CornerMoveData`, `Util` e os enums

`SAIN/Classes/Bot/Mover/BotPathData.cs:40-815`. O contrato é `IBotPathData` (`SAIN/Classes/Bot/Mover/IBotPathData.cs:8-69`): `Moving`, `Running`, `PathFinder`, `CurrentSprintStatus`, `SprintUrgency`, `UpdateSprint`, `WantToSprint`, `RequestStartSprint`, `RequestEndSprint`, `SprintReason`, `Crawling`, `RequestStartCrawl`, `RequestEndCrawl`, `CurrentIndex`, `CurrentCornerMoveData`, `Status`, `StartPosition`, `Destination`, `PathCorners`, `PathPoints`, `TimeStarted`, `PathLength`, `OnLastCorner`, `CurrentCornerDistanceSqr`, `DestinationReachDistance`, `PathStatus`, `NavMeshPath`, `Start`, `Pause`, `UnPause`, `Cancel`, `RecalcPath`, `GetCurrentCorner` e `GetLastCorner`.

### 3.1 Preparar e encerrar

- `Initialize` (`SAIN/Classes/Bot/Mover/BotPathData.cs:261-280`): limpa (`ClearCachedData`, `:395-420`), guarda `NavMeshPath`, `StartPosition`, `Destination`, a corrida pedida e a urgência, cria as esquinas (`CreatePath`, `:292-302`, pula a primeira) e mede `PathLength`. Fica em "pronto" até `Start` (`TimeStarted`).
- `CancelRequested` e `PathRecalcRequested` são os pedidos que o motor lê (§2). `Stop` (`:387-393`) avisa o motor (`PathFinder.PathComplete`) e limpa. `Dispose` chama `Stop`.
- `Cancel` (`:368-376`): o parâmetro pede 0,25 s, mas o mínimo é **0,33 s** (`_cancelTime`). `Pause` e `UnPause` (`:339-362`, `PausedRequested`, `_pauseStartTime`, `_unpauseTime`): pausa de no mínimo 0,25 s, que começa 0,25 s depois do pedido. `CheckPaused` (`:464-481`) aplica.
- `TryUpdatePath` (`:310-322`): "mesmo destino" se a diferença ao quadrado for menor que `MIN_DIST_CHANGE_DESTINATION` (0,5). Compara metro com metro², então o limite real é ~0,7 m. Detalhe pequeno.
- `RecalcPath` (`:324-327`), `RequestStartCrawl` e `RequestEndCrawl` (`:186-194`) lançam `NotImplementedException`. `Crawling` nunca fica verdadeiro. `PathPoints` nunca é preenchido. `Id` vem de `_moveID`; `Bot` é o dono.

### 3.2 O passo por frame — `TickPath`

`TickPath` (`SAIN/Classes/Bot/Mover/BotPathData.cs:44-129`), a cada frame com caminho ativo:
1. `CanProceedWithPath` (`:149-162`): cancelado ou chegou (`DestinationReachDistance`, `SetDestinationReachDistance`) → encerra;
2. `CalculateMoveData` (`:615-630`) mede, a partir de `BotPosition` (posição na malha, ou a do corpo fora dela), a distância e o alinhamento até a esquina atual (`CurrentCornerMoveData`);
3. porta no caminho (`InteractWithDoor`, `:427-462`, §9): para, levanta, larga a mira, abre ou fecha, e anda para trás até a esquina anterior enquanto a porta mexe;
4. pausa → para;
5. `Bot.Mover.Prone.SetProne(Crawling)`: como `Crawling` é sempre falso, **andar levanta o bot deitado**;
6. corrida: `GetSprintStatus` (`:642-689`) e `SetSprint` (`:610-613`);
7. velocidade e direção (`SetTargetMoveDirection`, §4). Ao **procurar** com a opção `SlowAtCorners` da personalidade, desacelera a 2 m de **cada esquina**, e não só do destino;
8. correndo, olha para o chão da esquina (`CheckSprintSteering`, `:691-717`) e **corta o tiro, a mira e a supressão**. O bot do SAIN não atira enquanto corre pelo caminho;
9. esquina feita (`CheckCornerComplete`, `:131-147`): a `CornerReachDist` (`:584-589`) ou, a menos de 1 m, se há linha reta na malha até a próxima (`NavMesh.Raycast`). `CompleteCorner` e `StartCorner` (`:591-608`) avisam o motor;
10. senão, `CheckStuck` (§3.3).

### 3.3 Travado — `CheckStuck`

`CheckStuck` (`SAIN/Classes/Bot/Mover/BotPathData.cs:483-548`), a cada 0,5 s (`_lastCheckStuckTime`), só depois de 1 s na mesma esquina:
- desalinhado (produto escalar < 0,75 com a direção da esquina) → recalcula;
- sem progresso (`_lastCheckedMoveData`, `_timeNotMoving`):
  - obstáculo a 1 m na altura de 1 m (`CheckObjectInWay`, `:550-575`, `SphereCast` na máscara de colisão do jogador) → recalcula;
  - 2 s parado → recalcula (fixo no código, a opção de 3 s ficou comentada);
  - mais de 1 s → `TryJump`;
  - mais de 0,5 s → `TryVault`.
- Os tempos vêm de `BOT_NOMOVE_TRYVAULT_TIME` 0,5 s e `BOT_NOMOVE_TRYJUMP_TIME` 1 s (`SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs:75-82`). Mesmo com `VAULT_UNSTUCK_TOGGLE` desligado (`:46`), a escalada roda (o parâmetro `canTryVault` é sempre verdadeiro).
- O recálculo (`TriggerRecalcPath`, §2) exige caminho completo; se falhar, **cancela o movimento**.

### 3.4 Corrida e estamina

- `GetSprintStatus` (`SAIN/Classes/Bot/Mover/BotPathData.cs:642-689`): não corre se cancelando, pausando, sem poder correr, sem estamina, ou com a curva a mais de 45° do olhar (`SPRINT_CORNER_DIR_ANGLE_MAX`). `START_SPRINT_CORNER_MIN_DIST` ficou sem uso (a linha que o usava está comentada).
- Estamina por urgência (`Util`, `:783-813`):

| Urgência (`ESprintUrgency`) | Começa a correr com | Para com |
|---|---|---|
| nenhuma ou baixa | 90% | 25% |
| média | 60% | 15% |
| alta | 40% | 1% |

- Estados: `EBotSprintStatus` (`SAIN/Classes/Bot/Mover/EBotSprintStatus.cs:3-12`), `EBotMoveStatus` (`SAIN/Classes/Bot/Mover/EBotMoveStatus.cs:3-11`), `EBotCornerStatus` (`SAIN/Classes/Bot/Mover/EBotCornerStatus.cs:3-8`), `EBotCornerType` (`SAIN/Classes/Bot/Mover/EBotCornerType.cs:3-12`). O tipo da esquina vem de `FindCornerType`.
- `Util` (`SAIN/Classes/Bot/Mover/BotPathData.cs:724-814`) também tem `PrepareBot` e `StopVanillaMover` (**sem uso**; a chamada no `TickPath` está comentada), `DrawMoverDebug`, `FindStartSprintStamina`, `FindEndSprintStamina`, `ShallPauseSprintStamina` e `ShallStartSprintStamina`.

### 3.5 Esquina e medida — `BotPathCorner` e `CornerMoveData`

`BotPathCorner` (`SAIN/Classes/Bot/Mover/BotPathCorner.cs:7-23`): `Status`, `Type`, `Index`, `Position`, `DirectionFromPrevious`, `DirectionToNext` (sempre nulo), `TimeStarted`, `TimeComplete` e `GetPercentageOfCornerComplete`. `CornerMoveData` (`:25-33`): `CornerDirectionFromBot`, `CornerDirectionFromBotNormal`, `Dot`, `SqrMagnitude`, `PercentageComplete` e `Magnitude`. Os dois são `struct` guardados numa lista: sem alocação por esquina.

## 4. Velocidade, corrida e giro — `PlayerMovementController`, `Util` e `SmoothDampenedFloat`

`SAIN/Classes/Player/PlayerMovementController.cs:14-426`, um por jogador (o `CharacterController` do componente do jogador, S02).
- `SetTargetMoveDirection` (`:199-234`), chamado pelo `TickPath`:
  - corrida: pode correr se faltam mais de 1,25 × a distância de parar (`CheckCanSprintByDistanceRemaining`, `:94-110`, sem histerese de fato) e se o bot quer (`SetWantToSprint`, `_wantToSprint`);
  - velocidade (`SetPlayerSpeed`, `:67-84`, `ChangeSpeed`): correndo, máxima; andando, a pedida (`SetTargetMoveSpeed`, `_targetMoveSpeed`). Perto do fim, multiplica por `distância / 10` (`SLOW_COEF`): a 0,85 m, 8,5% da velocidade;
  - **para o motor vanilla e o pausa** (`BotOwner.Mover.Stop()`, `Pause = true`, `:228-229`) e move o `Player` direto (`player.Move`, `FindMoveDirection`). O `TickPath` tira a pausa no fim de cada passo (`SAIN/Classes/Bot/Mover/BotPathData.cs:128`). Liga e desliga a cada frame; inofensivo, mas contraditório.
- **Giro** (rodado pelo patch de mira do S04, `SAIN/Patches/Shoot/AimDataPatches.cs:405-412`):
  - `UpdateTurnSettings` e `GetTurnSettings` (`SAIN/Classes/Player/PlayerMovementController.cs:305-352`): suavização por estado (mirando, correndo, olhar aleatório, inimigo visível, combate, paz). Com a mira pronta, 360°/s (`AIM_COMPLETE_SETTINGS`);
  - `UpdateBotTurnData` (suavização preditiva, `TurnData`, `CurrentControlLookDirection`) e `RotatePlayer` (`:38-48`): soma o balanço aleatório (`RandomSwayOffset`, `CalcRandomSway`, `loopTime`, `UpdateRandomSway`, `CalcRandomSwayModifier`) e o recuo, e aplica `SetXAngle` e `SetYAngle` (olhar para baixo limitado a −65°, `CalcYByDir`);
  - `SetTargetLookDirection` recebe a direção do olhar (§8).
- `Util` (`:354-425`): `CalculateBallisticOffset`, `CalculateSimpleBallisticOffset` e `CalculateTimeOfFlight` são da mira (S10, `AimClass`), apenas guardados aqui.
- `SmoothDampenedFloat` (`SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs:5-30`): suavizador (`Get`, `Set`, `LastSmoothedValue`, `TargetValue`, `_smoothingValue`, `_maxVelocity`, `_velocity`) usado na postura e na inclinação.

## 5. Postura — `PoseClass`, `ProneClass` e `LeanClass`

### 5.1 Altura — `PoseClass`

`SAIN/Classes/Bot/Mover/PoseClass.cs:11-200`. O construtor `PoseClass` só liga ao bot.
- `ManualUpdate` (`:16-34`): só com camada do SAIN e inimigo. Correndo, e até 0,5 s depois (`_stopSprintAndPoseChangeTime`), fica de pé. Senão, aplica a altura suavizada (`PoseValue`).
- `SetPlayerPoseLevel` (`:36-49`, `poseChangeSpeedCoef`): não mexe deitado; chama `BotOwner.SetPose` **e** `Player.ChangePose`.
- `SetTargetPose` e `canChangePose`: bloqueados correndo ou deitado.
- `SetPoseToCover` (`:67-79`), com `AUTOCROUCH_TOGGLE` no bot e no global: `FindObjectsInFront` (a cada 0,33 s, `UpdateFindObjectTimer`) → `FindCrouchFromCover` → `FindCrouchHeightRaycast` (`:145-171`):
  - até 7 raios de 4 m para o ponto de olhar do inimigo, descendo de 1,6 m (`StartHeight`) em passos de 1/6 (`max`, `heightStep`);
  - no primeiro que bate, a altura vira `altura − 0,5` (`FindCrouchHeight`, `min`).
  
  ⚠️ Aproximação: a conta usa **metros como nível de postura** (0 a 1). `ObjectTargetPoseCover` e `ObjectInFront` guardam o resultado.
- **Sem uso:**
  - `FindCrouchHeightColliderSphereCast` (`:173-190`), porque o parâmetro que o liga é sempre falso;
  - `UpdateFindObjectInCoverTimer`;
  - **`SetTargetSpeed` e `SetPlayerSpeed`** (`:51-65`, `SPEED_CHANGE_SPEED_COEF`): nada chama. `SpeedValue` só aparece na depuração.

### 5.2 Deitar — `ProneClass`

`SAIN/Classes/Bot/Mover/ProneClass.cs:10-121`. O construtor `ProneClass` só liga ao bot.
- `SetProne` (`:19-22`) escreve `BotOwner.BotLay.IsLay`. O setter do jogo faz a transição completa (`EFT: BotLay.cs:34-60`), então é o caminho canônico.
- `ShallProne` (`:24-47`): com `PRONE_TOGGLE`, se pode deitar e o inimigo está a mais de 25 m; opcionalmente, se dá para atirar deitado (`CanShootFromProne`, `:110-120`: ângulo máximo do jogo e raio até o alvo).
- `ShallProneHide` (`:49-96`): só durante autoação (curar, recarregar), com o inimigo visível e a mais de 10 m da última posição conhecida. `_nextChangeProneTime` nunca é escrito; a parte que o usava está comentada.
- Sem uso: `CheckShootProne` (`:98-108`), `_canshoot` e `_nextCheckShootTime`.

### 5.3 Inclinar — `LeanClass`

`SAIN/Classes/Bot/Mover/LeanClass.cs:11-372`, a 20 Hz (o construtor `LeanClass` põe `TickInterval`).
- `ManualUpdate` → `UpdateLeanSetting` (`:78-99`) e `SetTilt` (`:42-62`): ±5 (inclinação máxima) suavizado por `LeanAngleValue`; zero ao correr.
- `CheckCanLeanByState` (`:101-141`, `CanLeanByState`): `LEAN_TOGGLE`, sem correr, com inimigo, fora de `DontLean` (recuar, fugir, faca), sem supressão pesada, sem segurar inclinação (`IsHoldingLean`, `HoldLean`, `ResetHoldLean`, `_stopHoldLeanTime`), sem cobertura em uso.
  - ⚠️ A primeira condição usa `!SAINLayersActive && !HasEnemy`. Com outra camada ativa (outro mod) e um inimigo alvo, a inclinação do SAIN **continua rodando**. Provável `||` trocado por `&&`.
- `FindLean` (`:143-172`, `_leanTimer`, `LEAN_UPDATE_FOUND_FREQ` 0,33 s, `LEAN_UPDATE_NOT_FOUND_FREQ` 0,25 s): **só** pelo ângulo da esquina por onde o inimigo pode aparecer (`FindLeanFromBlindCornerAngle`, `:174-202`, vem do S06), a até 12 m (`MAX_CORNER_DISTANCE_LEAN`, `MAX_CORNER_DISTANCE_LEAN_SQR`). Ângulo positivo → esquerda.
- **Desligado** (a chamada está comentada): a inclinação por raios para os lados, `FindLeanDirectionRayCast` (`:231-278`), com `GetSettingFromResults`, `CheckOffSetRay`, `LineOfSight`, `FindOffset`, `LEAN_RAYCAST_OFFSET_DIST`, `LEAN_MAX_RAYCAST_DIST`, `RESET_LEAN_AFTER_TIME`, `DirectLineOfSight`, `LeftLos`, `LeftLosPos`, `LeftHalfLos`, `LeftHalfLosPos`, `RightLos`, `RightLosPos`, `RightHalfLos`, `RightHalfLosPos`, `IsRaycastLeaning` e `_timeLastLeaned`.
- Estado: `LeanDirection`, `LastLeanDirection`, `FastLean` e `ResetLean`.

### 5.4 Postura de patrulha e lado da arma — `SAINMoverClass`

`UpdateStance` (`SAIN/Classes/Bot/Mover/SAINMoverClass.cs:563-592`, a cada 0,25 s, `CHANGE_STANCE_INTERVAL`, `_nextChangeStanceTime`):
- **patrulha** (arma baixa, `MovementContext.SetPatrol`) quando não corre, não tem inimigo e não está numa porta (`WantsPatrolStance`, `:376-382`), e as mãos estão livres (`CanSetPatrol`, `:384-410`, regras tiradas do Realism);
- **arma do lado esquerdo** (`LeftStanceController`) quando a inclinação alvo é para a esquerda.

Isto liga com a pergunta das stances (perguntas para depois §1): o jogo já tem uma postura de patrulha para bot, que o SAIN liga e desliga.

## 6. Tiro às cegas e luta próxima — `BlindFireController`, `DogFight` e `EDogFightStatus`

### 6.1 Tiro às cegas — `BlindFireController`

`SAIN/Classes/Bot/Mover/BlindFireController.cs:11-207`. O construtor `BlindFireController` só liga ao bot.
- `CheckAllowBlindFire` (`:16-56`): camada do SAIN, arma pronta e com bala, parado, **numa cobertura**, inimigo visto há menos de 30 s, e sem vê-lo agora. Também pede a trava IA × IA e `ManualShoot.CanShoot`.
- `ManualUpdate` (`:58-128`, a cada 0,2 s, `_nextBlindFireCheck`):
  - acha o ponto de olhar do inimigo; `checkBlindFire` (`:173-198`) testa se o cano está bloqueado a 5 m;
  - se sim, tenta **por cima** (cabeça + 15 cm) e depois **pelo lado** (20 cm);
  - troca a postura de tiro às cegas no máximo a cada 1 s (`_changeBlindFireTime`, `SetBlindFire`, `_blindFire`);
  - sorteia o alvo com ±3° a cada 1,5 s (`BlindFireTargetPos`, `_nextUpdateAimTargetTime`) e atira (`TryShoot`, `_manualShooting`).
- `ResetBlindFire` desfaz.

### 6.2 Luta próxima — `DogFight`

`SAIN/Classes/Bot/Mover/DogFight.cs:10-238`. O construtor `DogFight` só liga ao bot. Estados `EDogFightStatus` (`:10-16`: nenhum, recuando, indo ao inimigo, atirando; `Status`, `ResetDogFightStatus`).
- `DogFightMove` (`:33-117`, `_updateDogFightTimer`):
  - com faca, corre ao inimigo;
  - deitado vendo o inimigo, segura;
  - senão, velocidade de passo lateral (`STRAFE_SPEED`), sem correr;
  - indo ao inimigo e com linha de visão → para e atira (0,25 s);
  - senão tenta **recuar** (`BackUpFromEnemy`, `:119-140`);
  - agressivo e sem recuo possível → anda pelo caminho até o inimigo (`canMoveToEnemy`).
- Recuo:
  - `findStrafePoint` (`:169-201`, `MaxIterations` 5): 3 m para trás + sorteio de 2 m na malha;
  - `findStrafePoint2` (`:203-235`, `dogFightPath`, `_enemyTimeSinceSeenThreshold` 1 s): 1 a 2 m para trás + 1,25 a 2 m de sorteio, ajustado por `NavMesh.Raycast`. Aceita **caminho parcial** (`WalkToPoint(…, false)`).
- ⚠️ `findBackupTarget` (`:144-160`): o teste "recarregando, sem bala ou se curando" lê `Enemy.Bot.BotOwner`. `Enemy.Bot` é **o dono da ficha** (o próprio bot, `Enemy : BotBase`, S06), não o inimigo. O bot recua quando **ele mesmo** recarrega ou se cura (faz sentido), e **não** aproveita o inimigo recarregando. A intenção do autor é ambígua.

## 7. Escalada, pulo e destravamento — `SAINVaultClass`, `SAINVaultPoint` e `SAINBotUnstuckClass`

### 7.1 Escalada — `SAINVaultClass` e `SAINVaultPoint`

`SAIN/Classes/Bot/Mover/SAINVaultClass.cs:10-225`. O construtor `SAINVaultClass` desliga o tick (`CanEverTick = false`); o bot guarda a peça em `Vault`.
- `FindVaultPoint` (`:39-94`): percorre as esquinas do caminho e procura um atalho por cima de um obstáculo baixo (`SpherecastCheck`, `:96-123`; `CheckObstacleForVault`: altura do colisor menor que a do jogador). Guarda em `CurrentVaultPoint`, `VaultPointHistory` e na lista estática `GlobalVaultPoints`.
  - **Nada chama `FindVaultPoint`.** É o "pulo na rota" que nunca foi ligado.
- `TryVaulting` e `CanVault` (`:148-207`), `VaultMaxHeight`: também sem uso. O bot escala pelo `TryVault` do motor (§2), direto na escalada do jogo.
- Depuração: `DebugCheckObstacles`, `DebugVaultPointCount` e `DebugTimer`.
- `SAINVaultPoint` (`:210-225`): `Position`, `TimeCreated`, `ID` (`PointCount`).

### 7.2 Destravamento — `SAINBotUnstuckClass`

`SAIN/Classes/Bot/SAINBotUnstuckClass.cs:12-380`. O construtor `SAINBotUnstuckClass` põe o tick "bot ativo". `Init` (`:20-25`) pega o `PathController` vanilla e isenta atirador de elite e o atirador do BTR (`DontUnstuckTheseTypes`, `DontUnstuckMe`).
- `ManualUpdate` (`:147-158`) liga a corrotina `BotUnstuck` (`StartCoroutine`, `_botUnstuckCoroutine`). **O corpo da corrotina está comentado** (`:170-182`): ela só faz `yield return null` a cada frame, para sempre, por bot.
  - Em espera, a corrotina é parada, mas a referência não é zerada; ela **não volta** quando o bot acorda. Hoje isso não muda nada, porque ela é vazia.
- **Tudo o resto é código morto** (nada de fora chama):
  - `CheckIfPositionChanged` (`DistThreshold`, `_checkPositionTimer`, `_lastPos`, `BotHasChangedPosition`, `TimeStartedChangingPosition`, `TimeSpentNotMoving`);
  - `TryAutoVault` (`VAULT_TOGGLE`, `_nextVaultCheckTime`, `_botVaulted`), `TryVault` (`VAULT_UNSTUCK_TOGGLE`, `_botVaultedTime`) e `checkResetPathFromVault` (`_botStuckAfterVault`);
  - `CheckIfTeleport` (`:191-272`): teleporta o bot para a próxima esquina **se nenhum humano** estiver a menos de 100 m (`_minDistance`) nem a menos de 125 m de caminho (`_maxDistance`, `_pathLengthCoef`, `_minDistancePathLength`, `CalcPath`, `CheckPathLength`, `_pathToPlayer`, `minTeleDist`). Também `TeleportWithLimit` (`teleportTimer`), `Teleport`, `IsTeleporting`, `GetHumanPlayers` (`_humanPlayers`), `IsHumanVisible` e `IsHumanClose`;
  - `ShallCheckPlayer` (`:276-283`) testa o **próprio** bot (`Player`), e não o jogador da lista;
  - `BotIsStuck` nunca fica verdadeiro; `TimeStuck` e `TimeSinceStuck` nunca são escritos.

## 8. Para onde olhar — `SAINSteeringClass`, `SteerPriorityClass`, `HeardSoundSteeringClass`, `SoundStruct` e `RandomLookClass`

### 8.1 Direção e prioridade — `SAINSteeringClass` e `SteerPriorityClass`

`SAIN/Classes/Bot/Steering/SAINSteeringClass.cs:10-247`. O construtor `SAINSteeringClass` cria `_randomLook`, `_steerPriorityClass` e `HeardSoundSteering`. `Init`, `ManualUpdate` e `Dispose` repassam ao som.
- `SteerByPriority` (`:38-86`), chamado pelas ações (S03), pega a prioridade e aponta:
  - `LookToPoint`, `LookToFloorPoint` (soma a altura da arma), `LookToEnemy`, `LookToRandomPosition`, `LookToLastKnownEnemyPosition`, `LookToUnderFirePos`, `LookToLastHitPos` e `LookToMovingDirection`;
  - `FindLastKnownTarget` (`:177-194`) usa o ponto de olhar do inimigo (S06) e guarda o motivo em `EnemySteerDir`;
  - só grava `_targetLookDirection`. Quem gira é `TickPlayerSteering` (`:232-235`) → `SetTargetLookDirection` (§4).
- "Mirando" não aponta nada: a mira cuida do giro.
- Ajudas: `AngleToPointFromLookDir`, `AngleToDirectionFromLookDir` e `IsLookingAtPoint`.

A prioridade sai de `SteerPriorityClass` (`SAIN/Classes/Bot/Steering/SteerPriorityClass.cs:8-190`, `GetCurrentSteerPriority`, `CurrentSteerPriority`, `LastSteerPriority`), por `FindSteerPriority` (`:37-65`), em três grupos:
1. `StrickChecks` (`:67-88`):
   - mirando com alvo visível e atirável (`LookToAimTarget`, `CanSeeAndShoot`);
   - tiro à mão;
   - inimigo visível, ou visto há menos de 0,5 s (`EnemyVisible`).
2. `ReactiveSteering` (`:90-104`):
   - levou tiro de um inimigo **que não é o alvo**, entre 0,2 e 3 s atrás (`EnemyShotMe`, `EnemyWhoLastShotMe`);
   - sob fogo.
3. `SenseSteering` (`:106-126`):
   - som de perigo (`HeardThreat`);
   - última posição do alvo atualizada há menos de 3 s (`Steer_TimeSinceLocationKnown_Threshold`) ou há menos de 60 s (`Steer_TimeSinceSeen_Long`).

Sem nada disso, olha ao acaso.

### 8.2 Som e acaso — `HeardSoundSteeringClass`, `SoundStruct` e `RandomLookClass`

- `HeardSoundSteeringClass` (`SAIN/Classes/Bot/Steering/HeardSoundSteeringClass.cs:47-191`):
  - assina o "inimigo ouvido" (`enemyHeard`, `:147-176`) e guarda o último perigo ouvido num lugar visível (`LastHeardVisibleDanger`, `LastHeardDanger`, `setLastVisSound`);
  - olha para lá por 3 s e esquece em 10 s (`SoundStruct`, `:6-45`: `TIME_TO_LOOK`, `TIME_TO_CLEAR`, `Enemy`, `Place`);
  - `checkClearPlaces` limpa a cada 1 s (`CHECK_CLEAR_FREQ`, `_nextCheckClearTime`, `clearPlace`);
  - durante a busca, só o som do lugar visível conta (§8.1);
  - `LookToHeardPosition` aponta para o lugar ou para o ponto visível do caminho do inimigo.
  - O `OnDispose -= clearPlace` não tem `+=` correspondente (inofensivo).
- `RandomLookClass` (`SAIN/Classes/Bot/Steering/RandomLookClass.cs:7-102`):
  - `UpdateRandomLook` (`:12-29`, `_randomLookTime`, `_randomLookPoint`): troca a cada 2 a 4 s;
  - `FindRandomLookPos` (`:31-66`, `_lookRandomToggle`): 40% de chance de olhar ao acaso (`GenerateRandomLookPos`, `:68-97`: até 6 raios de 12 m, `MaxIterations`, `RaycastDistance`), senão a última posição de um inimigo conhecido;
  - ⚠️ `Random.Range(0, enemyCount - 1)` com inteiros **exclui o último**: o último inimigo da lista nunca é sorteado. Com dois inimigos, olha sempre para o primeiro.

## 9. Portas — `DoorOpener`, `DoorDataStruct` e `DoorHandler`

### 9.1 O bot e a porta — `DoorOpener` e `DoorDataStruct`

`SAIN/Classes/Bot/Doors/DoorOpener.cs:10-411`. O construtor `DoorOpener` põe o tick "fora de espera". Chamado pelo `TickPath` (§3.2).
- `SearchForDoors` (`:117-156`), a 2 Hz (`DOOR_UPDATE_INTERVAL`, `_nextDoorUpdateTime`):
  - usa o voxel do jogo (`CurrentVoxel`, ligações de porta da malha, W02);
  - junta as portas operáveis (`IsDoorOpenable`) em `_allDoors`;
  - copia para `_interactionDoors` as que estão a menos de 3 m e fora do intervalo (`InRangeToInteract`, `CanInteractByTime`).
- `SelectDoor` (`:56-103`, `RAY_LENGTH` 3 m): um raio na direção da esquina, de três formas (`RaycastToDoors`, `:183-283`; `SPHERECAST_RADIUS`, `SPHERECAST_DISTANCE` 1,5 m; `FindDoorFromCollider`, `CanInteract`):
  - porta **fechada** → abrir;
  - porta **aberta** → **fechar**.
- `TryInteractWithDoor` (`:28-45`): `InteractWithDoor` (`:315-354`) chama a interação canônica do jogo (`Door.Interact` + a animação do jogador). Liga `Interacting` por 1 s, ou 1,25 s se a porta abre para o bot (`IsDoorPullOpen`, `_doorInteractionEndTime`). Durante a interação, ignora a colisão com a porta. `Clear` desfaz. `ActiveDoor`, `GetActiveDoor`, `_interactionDoorIndex`, `InteractionType`.
- ⚠️ **Defeito: o intervalo entre interações nunca vale.**
  - `InteractWithDoor` grava a hora (`LastInteractTime`, `LastOpenTime`, `LastCloseTime`) na cópia que vai para `_interactionDoors[_interactionDoorIndex]` (`:38`).
  - A cada 0,5 s, `SearchForDoors` **apaga** `_interactionDoors` e a recria a partir de `_allDoors`, que nunca recebeu a hora.
  - Resultado: `CanInteractByTime` (`SAIN/Classes/Bot/Doors/DoorData.cs:14-29`; `DOOR_INTERACTION_INTERVAL` 3,5 s, `DOOR_OPEN_INTERVAL` e `DOOR_CLOSE_INTERVAL` 5 s) **sempre deixa**. A única trava é o `Interacting` de ~1 s.
- **Efeito provável (a confirmar em jogo):**
  1. o bot fecha uma porta aberta que está no caminho;
  2. ~1 s depois, ela está fechada e no caminho: o bot a abre;
  3. o ciclo pode se repetir.
  
  O fork mantém.
- Chutar a porta: `ShallKickOpen` e `WantToKick` (`DoorOpener.cs:356-397`: personalidade "chuta todas", sob fogo, inimigo visto há menos de 3 s, ou 5 s em linha de visão) **não são chamados**. O bot do SAIN nunca arromba.
- `DoorDataStruct` (`SAIN/Classes/Bot/Doors/DoorData.cs:6-77`):
  - `Link`, `Door`, `Id`;
  - medidas: `CurrentSqrMagnitude`, `Direction`, `DirectionNormal` (`ManualUpdate`, até o meio da porta fechada);
  - distâncias `DOORS_POSSIBLE_OPEN_DISTANCE_SQR` e `DOORS_POSSIBLE_CLOSE_DISTANCE_SQR`;
  - `OnInteract`, sem uso.

### 9.2 Todas as portas — `DoorHandler`

`SAIN/Classes/PlayerManager/Doors/DoorHandler.cs:10-149`, no mundo (S02). O construtor `DoorHandler` liga ao mundo; `Init` é vazio.
- `ManualUpdate` → `checkDoors` (`:61-84`): se a opção global `DisableAllDoors` (ou `HostDisabledDoors`, `_doorsDisabledByHost`) liga, desativa todas as portas operáveis da camada interativa (`disableDoors` → `DisableDoor`, `_disabledDoors`, código do Door Randomizer do Drakia). Se desliga, reativa (`enableDoors`). Avisa por `OnDoorsDisabled` (`_doorsDisabled`).
- Sem uso:
  - `ChangeDoorState` e `OnDoorStateChanged`;
  - `HostDisabledDoors` (nada chama);
  - `_doorsWithTriggers` (nunca preenchido; `Dispose` o percorre vazio).
- Interop FIKA: desligar as portas só no host deixaria os convidados com portas ligadas. A trava para o FIKA ficou comentada no `DoorOpener` (`IsDoorOpenable`).

## 10. Outros — `PlayerLocationClass` e `NavMeshHelpers`

- `PlayerLocationClass` (`SAIN/Classes/Player/PlayerLocationClass.cs:5-22`): `InBunker` e `BunkerDepth` a partir do gatilho de ambiente interno (`UpdateEnvironment`, chamado pelo gerente, S02). O construtor `PlayerLocationClass` liga aos dados do jogador. Usado na audição (S05).
- `NavMeshHelpers` (`SAIN/Helpers/NavMeshHelpers.cs:9-76`), para a extração (S12) e o nascimento (S02):
  - `DoesCompletePathExist` cria um `NavMeshPath` por chamada;
  - `GetNearbyNavMeshPoint`;
  - `GetNavMeshTestPoints` (duas versões) monta uma grade de pontos de teste. ⚠️ A menor medida usa `size.x` três vezes (`:38`), em vez da menor entre x, y e z: a checagem de raio pequeno demais olha só a largura.

## 11. Patches de movimento — `SprintLookDirPatch`, `PlayerSetPosePatch`, `MovementContextIsAIPatch`, `CanBeSnappedPatch`, `GlobalShootSettingsPatch`, `StopShootCauseAnimatorPatch`, `PoseStaminaPatch`, `BotMoverManualUpdatePatch`, `BotMoverManualFixedUpdatePatch`, `AimStaminaPatch`, `CrawlPatch` e `EncumberedPatch`

`SAIN/Patches/MovementPatches.cs`. Todos ligados sempre (S01 §2). "Em combate" = bot do SAIN com camada SAIN ativa (`IsBotInCombat`, S01).

| Patch | Alvo (`GetTargetMethod`) | Método | O que faz | Para quem |
|---|---|---|---|---|
| `SprintLookDirPatch` (`:13-59`) | `BotMover.Sprint` | `Patch` (prefixo) | Em combate, o motor vanilla não corre. Fora dele, só corre se o olhar está a menos de 20° do destino | todos os bots |
| `PlayerSetPosePatch` (`:64-93`) | `RunStateClass.ChangePose` | `Patch` (prefixo), `playerField` (reflexão) | Bot correndo fica de pé e não muda de postura | todos os bots |
| `MovementContextIsAIPatch` (`:98-111`) | getter `MovementContext.IsAI` | `Patch` (prefixo) | **Sempre falso.** O jogo trata todo bot como jogador no corpo (abaixo) | **todos** |
| `CanBeSnappedPatch` (`:116-129`) | getter `Player.CanBeSnapped` | `Patch` (prefixo) | Sempre falso: ninguém é "encaixado" na posição da porta ao interagir (`InteractionParameters.Snap`, `EFT/MovementContext.cs:3098`) | **todos** |
| `GlobalShootSettingsPatch` (`:131-144`) | `BotGlobalShootData.Update` | `PatchPrefix` (é posfixo) | `MAX_DIST_COEF` = 100 | todos os bots |
| `StopShootCauseAnimatorPatch` (`:146-159`) | `ShootData.method_1` | `PatchPostfix` (é prefixo) | Pula o vanilla e deixa `CanShootByState` sempre verdadeiro | todos os bots |
| `PoseStaminaPatch` (`:161-177`) | `PlayerPhysicalClass.ConsumePoseLevelChange` | `PatchPrefix` | Bot não gasta estamina ao mudar de postura | todos os bots |
| `BotMoverManualUpdatePatch` (`:182-205`) | `BotMover.ManualUpdate` | `PatchPrefix` | Em combate, só mantém a posição no caminho e uma rotina interna; desvio local desligado | bot do SAIN em combate |
| `BotMoverManualFixedUpdatePatch` (`:210-222`) | `BotMover.ManualFixedUpdate` | `PatchPrefix` | Em combate, pula | bot do SAIN em combate |
| `AimStaminaPatch` (`:224-240`) | `PlayerPhysicalClass.Aim` | `PatchPrefix` | Bot não gasta estamina ao mirar | todos os bots |
| `CrawlPatch` (`:242-259`) | `BotPathFinderClass.method_0` | `PatchPrefix` | Em combate, devolve falso: **o cálculo de caminho do jogo falha sempre** (`GoToPosition` vira inválido, `EFT/BotPathFinderClass.cs:478-508`) | bot do SAIN em combate |
| `EncumberedPatch` (`:261-312`) | `BasePhysicalClass.UpdateWeightLimits` | `PatchPrefix` | Limites de peso de 9000 a 10000 kg: **nunca sobrecarregado**. A inércia segue a força | bot do SAIN |

Efeitos que valem nota:
- **`MovementContextIsAIPatch`** muda o corpo de **todo** bot, até os sem SAIN:
  - ao levantar de deitado, passa a testar se cabe de pé (`EFT/MovementContext.cs:690`);
  - ao deitar, deixa de usar o atalho de bot (`:714`);
  - o estado parado cria a lógica de parado do jogador (`IdleStateClass.cs:36`);
  - a velocidade ganha a suavização de inércia do jogador (`RunStateClass.cs:349`).
  
  Movimento mais parecido com o do jogador, com algum custo a mais por bot (não medido). O próprio comentário do autor diz que "pode quebrar coisas no futuro".
- **`StopShootCauseAnimatorPatch`**: o vanilla proíbe atirar correndo, pulando, caindo, em transição, arrombando, saqueando, abrindo, fechando, plantando ou trocando de deitado (`ShootData.cs:93-118`). Com o patch, **todo bot pode atirar em qualquer desses estados**. O SAIN corta o próprio tiro ao correr pelo caminho (§3.2), mas os outros estados ficam livres. A pesar no S10.
- `CrawlPatch` não quebra o SAIN, que tem motor próprio (§1). Mas **qualquer camada de outro mod que use o andar do jogo** com a camada do SAIN ativa falharia. Hoje só uma camada roda por vez, então não há conflito conhecido.

## 12. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `MovementPatches.cs` (`PlayerSetPosePatch`) | Troca a reflexão em `_player` por `MovementContext.IsBot` (fork, linha 75) | `AUD-04-04` | ❌ **Descartar.** O campo `IsBot` (`EFT/MovementContext.cs:160`, `[NonSerialized]`) não é escrito em lugar nenhum do jogo, do FIKA ou do SPT. O patch nunca dispara, e o bot correndo pode mudar de postura. Voltar à leitura do jogador, com o `FieldInfo` em cache |
| `LeanClass.cs` | `DontLean` com LINQ vira comparação direta; checagem de nulo | `AUD-04-05`, `AUD-28-01` | ✅ pequeno (20 Hz por bot); o resto ➖ |
| `DoorOpener.cs` | Checagem de nulo na colisão; `Dispose` desfaz a colisão ignorada e limpa as listas | `AUD-10-01`, `AUD-04-03`, `AUD-04-01` | 🔧 (`Dispose`: um bot descartado no meio de uma porta deixava a colisão ignorada) ; ➖ o resto |
| `PoseClass.cs`, `ProneClass.cs`, `BlindFireController.cs` | Checagens de nulo | `AUD-16-01`, `AUD-16-02`, `AUD-28-02` | ➖ |
| `SAINVaultClass.cs` | `Dispose` limpa o histórico | `AUD-22-01` | ➖ (a classe não é usada) |
| `DoorHandler.cs` | `Dispose` zera os eventos | `AUD-19-02` | ➖ |
| `BotPathCorner.cs` | Anotação de nulo | — | ➖ |

O fork **não** corrige:
- o intervalo das portas e o "fecha a porta aberta";
- o destravamento morto e a escalada na rota nunca ligada;
- o `&&` da inclinação e o sorteio que exclui o último inimigo;
- os patches que valem para todos os bots.

## 13. Respostas às perguntas do S08

1. **Como o SAIN anda, corre, inclina e abre portas, comparado ao vanilla (P-02 a P-05 do EFT núcleo)?**
   - **Anda** com motor próprio em combate (§2, §3) e desliga o vanilla (§11).
   - **Corre** por estamina e urgência, nunca numa curva de mais de 45°, e **sem atirar**.
   - **Inclina** só para a esquina por onde o inimigo pode aparecer, a até 12 m.
   - **Abre portas** com a interação canônica do jogo, mas com o intervalo quebrado e fechando portas abertas no caminho (§9).
   - O olhar segue uma fila de prioridades (§8). Fora de combate, o andar é o do jogo.
2. **Destravamento, escalada e pulo (pergunta 1 do Waypoints).**
   - Só **depois de travar**, e só **andando**: escala com 0,5 s, pula com 1 s e recalcula com 2 s (§3.3).
   - Não existe pulo nem escalada **planejados na rota**: o buscador existe, mas está desligado (§7.1).
   - Teleporte e destravamento automático são código morto (§7.2). Para o Cortex, pular e escalar na rota exige **ligações na malha** (como as portas do Waypoints, W02) ou o buscador de atalho ligado de verdade.
3. **Caminho parcial (WO1).**
   - O SAIN recusa caminho parcial quase sempre: pedidos de movimento, recálculo e cobertura (S07).
   - A exceção é o recuo da luta próxima (§6.2), que aceita parcial.
   - Quando o recálculo não acha caminho completo, **o movimento é cancelado**. O bot fica parado e a ação decide de novo no próximo tick.

## 14. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S8-C1 | Motor próprio por esquinas, dois caminhos preparados, corrida por estamina e urgência. | **Copiar a ideia**, com o caminho pedido a um serviço com orçamento (cálculo assíncrono ou em lote) em vez de `CalculatePath` síncrono por pedido. |
| S8-C2 | Destravar só andando; nada para bot parado preso (moita, quina). | Destravamento **por estado**: sem progresso, sem visão útil ou dentro de folhagem → sair para o ponto livre mais próximo (perguntas §4). Teleporte só como último recurso e longe de humanos (a ideia do SAIN está certa, só nunca foi ligada). |
| S8-C3 | Pulo e escalada só como reação. | Ligações na malha para escalada e pulo (Waypoints), usadas pelo planejador de rota. |
| S8-C4 | Portas: intervalo quebrado, fecha porta aberta no caminho, nunca arromba. | Memória por porta **compartilhada no grupo**; abrir, arrombar, deixar aberta ou fechar atrás por doutrina (CQB). |
| S8-C5 | Patches que mudam o corpo e o tiro de todos os bots. | O Cortex só mexe nos **seus** bots e decide cada regra (atirar correndo? estamina na mira?) de forma explícita e configurável. |
| S8-C6 | Olhar por fila de prioridades, com terceiro atirador e som. | **Copiar**, e somar **setores de vigia por grupo** (cada membro cobre um lado). |
| S8-C7 | Postura de patrulha do jogo já usada pelo SAIN. | Ponto de partida para as stances do jogador nos bots (Low Ready na patrulha, High Ready ao entrar em cômodo; perguntas §1). |
| S8-C8 | Inclinar só pela esquina do caminho do inimigo. | Manter, e somar a inclinação ao **espiar da cobertura** (o SAIN só atira às cegas da cobertura, não espia inclinando). |

## Checklist de cobertura (S08)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Classes/Bot/Mover/SAINMoverClass.cs` | `SAINMoverClass` | §2, §5.4 |
| `SAIN/Classes/Bot/Mover/BotPathData.cs`, `IBotPathData.cs`, `BotPathCorner.cs`, enums | `IBotPathFinder`, `BotPathDataManual`, `Util`, `IBotPathData`, `BotPathCorner`, `CornerMoveData`, `EBotCornerStatus`, `EBotCornerType`, `EBotMoveStatus`, `EBotSprintStatus`, `ESprintUrgency` | §2, §3 |
| `SAIN/Classes/Player/PlayerMovementController.cs`, `SAIN/Classes/Bot/Mover/SmoothDampenedFloat.cs` | `PlayerMovementController`, `Util`, `SmoothDampenedFloat` | §4 |
| `SAIN/Classes/Bot/Mover/PoseClass.cs`, `ProneClass.cs`, `LeanClass.cs` | `PoseClass`, `ProneClass`, `LeanClass` | §5 |
| `SAIN/Classes/Bot/Mover/BlindFireController.cs`, `DogFight.cs` | `BlindFireController`, `DogFight`, `EDogFightStatus` | §6 |
| `SAIN/Classes/Bot/Mover/SAINVaultClass.cs`, `SAIN/Classes/Bot/SAINBotUnstuckClass.cs` | `SAINVaultClass`, `SAINVaultPoint`, `SAINBotUnstuckClass` | §7 |
| `SAIN/Classes/Bot/Steering/` | `SAINSteeringClass`, `SteerPriorityClass`, `HeardSoundSteeringClass`, `SoundStruct`, `RandomLookClass` | §8 |
| `SAIN/Classes/Bot/Doors/`, `SAIN/Classes/PlayerManager/Doors/DoorHandler.cs` | `DoorOpener`, `DoorDataStruct`, `DoorHandler` | §9 |
| `SAIN/Classes/Player/PlayerLocationClass.cs`, `SAIN/Helpers/NavMeshHelpers.cs` | `PlayerLocationClass`, `NavMeshHelpers` | §10 |
| `SAIN/Patches/MovementPatches.cs` | 12 patches | §11 |
