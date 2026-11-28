---
title: EFT núcleo — N05a — Movimento, giro e portas
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N05a — Movimento, giro e portas

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas, campos, eventos e patches confirmados com `scripts/il-index`. Valores lidos de `references/spt-source/.../database/bots/types/*.json` (dificuldade normal) e dos padrões de `BotGlobalsMoveSettings`. Inventário: [`N05a-inventario-membros.md`](N05a-inventario-membros.md) (18 arquivos, lista em [`N05a-lista-arquivos.txt`](N05a-lista-arquivos.txt)).
> **Divisão do N05 (2026-10-28):** o N05 previsto (~5,1 mil linhas) foi dividido em **N05a** (este: `BotMover` e suas peças, `BotSteering`, `BotDoorOpener`, `BotNearDoorData`) e **N05b** (memória, tática, sono, medicina, chefe, fala, pedidos, granada em portal, aviso, artilharia, checagem de editor). As peças internas do mover (`GClass494`, `GClass493`, `GClass548`, `GClass547`, `GClass545`, `GClass497`, `GClass492`, `GClass496`) e a direção de zumbi (`GClass498`) entram aqui porque são o movimento de verdade. O **seguidor de caminho** (`PathControllerClass`, 765 linhas) e o **buscador de caminho** (`BotPathFinderClass`) ficam no **N06** (pathfinding).

## Resumo em linguagem simples

**Como o bot anda:**
- O bot não anda "livre". Ele segue um **ponto fantasma** (`PositionOnWay`) que desliza sobre o caminho do NavMesh. A cada passo, o corpo é **grudado de volta no NavMesh** (uma busca no NavMesh e um raio para baixo). Se perde o NavMesh, o jogo **teletransporta** o bot para o ponto válido mais próximo (busca de até 100 m).
- **Correndo**, o bot sempre olha para onde corre. **Andando**, ele pode olhar para qualquer lado enquanto se move (anda de lado, de costas): o movimento é convertido para a rotação do corpo. Para a tática, isso é bom: **dá para progredir mirando num ângulo**.
- O giro horizontal tem velocidade limitada (270°/s padrão; 200°/s correndo). O giro vertical é **instantâneo**. Zumbis giram até 180° por frame.
- Os bots **desviam uns dos outros**: no mesmo voxel do NavMesh, a menos de 2,1 m, empurram-se para os lados até 0,3 m. Não é colisão física; é desvio no caminho.
- Perto de uma porta, a velocidade cai para **metade**, sempre.

**Portas — o vanilla já tem uma "entrada em cômodo":**
- Ao chegar a uma porta fechada no caminho, o bot sorteia **arrombar** (PMC: 55%; padrão: 40%) ou abrir. O arrombamento ainda depende de um teste de sucesso da porta.
- Depois de abrir (sem inimigo na memória), ele **espera 3 s**, olha para a frente, **avança 0,75 m** para dentro e **confere os dois lados** em ordem aleatória: só olha para um lado se houver mais de 3 m de espaço livre, e fica 1,2 s em cada lado. Se aparece inimigo, aborta.
- Ele não mexe na porta de novo por 15 s depois de abrir (evita o abre-fecha), e fecha uma porta aberta se a folha estiver cruzando o caminho.
- Ao se aproximar de uma porta sem estar alinhado, para de correr por 4 s.

**Achados:**
- **A "largada suave" do movimento está morta:** o campo que liga a aceleração inicial nunca é ligado. A primeira curva rápida ao começar a correr não existe.
- **Custo:** cada bot que anda faz, por frame, pelo menos 2 buscas no NavMesh e 1 raio físico para se grudar no chão. É o maior custo fixo do movimento vanilla.
- O **SAIN e o ORBIT pulam o mover vanilla** (prefix nos métodos por frame); o SAIN tem o próprio mover.
- `GClass474` (controle de "errar o inimigo", catálogo) **assina de novo no `Dispose`** (`+=` em vez de `-=`), o mesmo tipo de erro do Rogue (N09).

---

## 1. Visão geral: quem chama o quê por frame

- `BotOwner.UpdateManual` (`EFT/BotOwner.cs:1038-1061`), bot ativo, vivo e acordado: `NearDoorData.Update` (vazio), `Mover.ManualUpdate`, `DoorOpener.ManualUpdate` e, **se o `Player` atualiza em `Update`**, `Mover.ManualFixedUpdate` + `Steering.ManualFixedUpdate`.
- `BotOwner.FixedUpdate` (`:1091-1098`): **se o `Player` atualiza em `FixedUpdate`**, `Steering.ManualFixedUpdate` + `Mover.ManualFixedUpdate` (ordem invertida). Esse caminho **não confere `StandBy` nem se o bot está vivo**: um bot dormindo continua com direção e mover rodando a cada passo físico (sem caminho, o mover sai cedo).
- `Player.MovementContext.OnMotionApplied` → `GClass494.method_21`: a cada movimento aplicado ao corpo, o ponto fantasma avança e o corpo é regrudado no NavMesh.
- Os nós de movimento do cérebro (N10) chamam `GoToPoint`, `Sprint`, `SetPose`, `SetTargetMoveSpeed`, `LookTo*` e `UpdateDoorInteractionStatus`.

---

## 2. `BotMover` — o mover (base abstrata)

Rótulo: o próprio nome. Herda `GClass429`. Criado em `BotOwner.PreActivate` por `Create` (`BotMover.cs:233-241`): `GClass493` para o atirador do BTR (`shooterBTR`), `GClass494` para todos os outros.

### 2.1 Construção, ativação e descarte
- Construtor (`:243-253`): cria o desvio local (`LocalAvoidance`, `GClass492`), dois depuradores (`Debuger`, `DebugerWay`, `GClass496`), a máquina de estados (`MoverStateMachine`, `GClass548`), desliga `MovementContext.CanSlope` e assina `OnWayChanged` do caminho padrão em `WayChanged` (repassa o evento `OnWayChanged`, `:255-258`; assinado só pelo `GClass474`).
- `Activate` (`:295-300`): assina `DoorOpener.OnEndInteract` → `method_13` (avisa o caminho que a porta terminou), registra o bot no voxel atual (`method_11`) e põe o ponto fantasma no corpo.
- `Dispose` (`:989-994`): tira o bot do voxel e cancela as duas assinaturas.

### 2.2 Estado
- **Constantes:** `MaxSprintSpeed` (2), `SlowEndDist` (0,5), `SlowPeriod` (0,5), `MAX_DIST_OUT_OF_NAVMESH` (7), `MAX_Y_DELTA_PER_STEP` (0,5), `RELINK_SDIST` (0,0025). Os números aparecem como literais no código; os nomes não são lidos.
- **Ponto fantasma:** `PositionOnWay_1` com as propriedades `PositionOnWayInner` (leitura/escrita) e `PositionOnWay`; `PositionOnWayCasted` (último ponto regrudado, lido também pelos patches de rastreio do ORBIT); `SetPointOnWay` (`:996-999`, sem chamador).
- **Alvo do passo:** `CurrentTargetPoint`/`RealDestPoint` (canto atual), `DirCurPoint_1`/`DirCurPoint` (direção até ele), `NormDirCurPoint` (normalizada), `SDistDestination` (distância² usada pelo `IsComeTo`).
- **Velocidade, postura e pausa:** `DestMoveSpeed`, `TargetPose`, `PoseSpeedChangeFactor` (0,2), `Sprinting`, `SprintStopEnd`/`NoSprint`, `Pause`, `PauseEndTime`/`RemainPause` (sem chamador), `IsMoving`.
- **Largada suave (morta):** `StartSlowActivated`/`ShallSlowAtStart`, `EndSlowTime`, `FirstTurnComplete_1`/`FirstTurnComplete`, `FirstTurnBigSpeed_1`/`FirstTurnBigSpeed`. `StartSlowActivated` só é escrito como `StartSlowActivated && ...` (`:863`): começa falso e **nunca liga**; `EndSlowTime` nunca é escrito. Toda a lógica de aceleração inicial e primeira curva (`:864-869`, `:887-895`, e o ramo correspondente do `BotSteering`) não roda.
- **Grude no NavMesh:** `LinkedToNavmeshInitially`, `PrevSuccessLinkedFrom_1`/`PrevSuccessLinkedFrom`, `PrevPosLinkedTime_1`/`PrevPosLinkedTime` (lidos pelo `BotPathFinderClass`), `PrevLinkPos` (escrito também por SAIN e ORBIT), `LastGoodCastPoint`, `LastGoodCastPointTime`, `PrevOffsetGoodCasted`, `PrevOffsetGoodCastedTime`, `Next` (próxima tentativa de regrudar), `AllowTeleport` (campo + método `AllowTeleport`, `:786-789`).
- **Voxel:** `LastVoxel`, `NextCheckVoxel` (atualiza a posição do bot nos dados de IA a cada 0,5 s).
- **Atalhos para o estado do mover:** `ActualPathController`, `ActualPathFinder`, `CurrentState`, `TargetPoint`, `HasPathAndNoComplete`, `DistDestination`, `CurrentCornerPoint`, `LastPathSetTime`, `LastEndPathTime`, `onPathCornerChanged` (usado pelo nó `GClass236`, que sorteia corrida a cada canto); de depuração `CallstackPathComeFrom` e `String_0` (sem chamador).
- **Virtuais:** `IsImpostorWorks` e `Blocked` (sem chamador fora da classe).
- **Depuração de "travado":** `LastPos`, `LastTimePosChanged`, `LastError` (só no `method_2`, que só roda com `DebugBotData.CheckStuck`); `LastTimeCheckNeedMove` (só no `method_3`, sem chamador).
- **Sem uso:** `PathFinder` (o campo; o real é `ActualPathFinder`), `PrevSuccsesLinkedFrom`, `DebugHolder`, `PrevFramePos`, `PrevFrameTime`; `OffsetCastUp` é escrito no construtor e nunca lido.
- `Player` (o corpo); evento `OnPoseChange` (assinado só pelo `GClass530` morto, N04b).

### 2.3 Por frame: `ManualUpdate` e `ManualFixedUpdate`
- `ManualUpdate` (`:302-312`): `method_19` (velocidade), `method_18` (postura), `method_14` (fim de pausa), `LocalAvoidance.ManualUpdate` (desvio, §6) e, com depuração, `method_2`.
- `method_19` (`:976-987`): perto de porta força `DestMoveSpeed = 0,5`; aproxima a velocidade do corpo da desejada (`Player.ChangeSpeed`).
- `method_18` (`:963-974`): fora de deitado, muda a postura 20% da diferença por frame e dispara `OnPoseChange`.
- `method_14` (`:833-839`): desliga a pausa ao vencer.
- `ManualFixedUpdate` (`:337-341`): `method_16` (o passo) + `method_12` (regrudar).
- `method_16` (`:846-949`), **o passo do movimento**:
  - sem caminho ou em pausa → parado (`IsMoving = false`) e avisa a mira (`Move()` sem velocidade);
  - correndo e liberado → `EnableSprint(true)`; `CheckForRecalcPath` (virtual vazio);
  - pega o canto atual do caminho; se chegou nele, avança o índice;
  - velocidade de corrida: 2, e nos últimos 0,5 m a curva `MoveStartCurv` (`UseFuncAcceleration`, `:672-675`) desacelera; o ramo da largada usa `method_15` (`:841-844`, define `SprintSpeed`);
  - andando: desacelera perto do fim (`START_SLOW_DIST` 1,5 m com `SlowAtTheEnd`, senão `BASESTART_SLOW_DIST` 1,1 m; `SLOW_COEF` 7);
  - avisa a mira da velocidade (`Move(speed)`), registra a direção para a observação (`botObserveData.SetVector`), guarda o contexto (`SetLastContex`), a cada 0,5 s atualiza o voxel de IA, e move o corpo: `CharacterController.SetSteerDirection` + `Player.Move(method_17())`.
- `method_17` (`:955-961`): converte a direção do mundo para a rotação atual do corpo. **É isso que permite andar olhando para outro lado.**

### 2.4 Grudar no NavMesh e teletransporte
- `method_12` (`:791-826`), a cada passo físico:
  - com caminho, sem teletransporte autorizado e já grudado: se o corpo se afastou mais de 0,3 m do último ponto bom, volta o ponto fantasma para lá (`method_9`);
  - senão, a cada 0,3 s (2 s depois de falhar) chama `SetPlayerToNavMesh` com a posição do corpo.
- `SetPlayerToNavMesh` (`:555-629`):
  - busca no NavMesh a 0,4 m (`method_8`, `:699-709`; recusa ponto mais de 0,5 m acima) e regruda (`method_7` → `method_9`);
  - falhou → tenta de novo a 2 m na altura do último ponto bom (`method_6`, `:681-692`);
  - falhou de novo (`superFail`) → **teletransporta** para `method_4` (`:631-665`: um passo à frente no caminho a partir do último ponto bom, ou a busca no NavMesh **num raio de 100 m**, ou 50 m acima), pede ao cérebro decisão no próximo frame (`CalcActionNextFrame`) e zera desvio e inércia;
  - com desenho de depuração (`GClass810.DebugPoint`, `GClass369.DebugDrawArc`) e valores calculados e descartados.
- `method_9` (`:711-750`): soma inércia e desvio ao ponto, tenta grudar (`method_10`); falhou → tenta com o desvio anterior e com "extra". Atualiza o desvio total e a inércia pela razão de distâncias e troca o bot de voxel se mudou (`method_11`, `:780-784`).
- `method_10` (`:756-778`): `NavMesh.SamplePosition` (0,2 m) + `Physics.Raycast` para baixo (0,2 m). Achou chão → move o `Transform` para lá (`complete`); só NavMesh e "extra" → move para o NavMesh (`extraConnect`). Posição com NaN → `Debug.LogError`.
- **Custo:** o `GClass494.method_21` chama `SetPlayerToNavMesh` **a cada movimento aplicado**. Por bot que anda, por frame: 1 busca de 0,4 m + 1 busca de 0,2 m + 1 raio físico + 1 consulta de voxel, no mínimo.
- `Teleport` (`:1021-1026`): autoriza, teletransporta o `Player` e move o ponto fantasma. Chamado por 14 lugares vanilla (sono, pathfinder, nós de boss) e pelo UNTAR. O ORBIT rastreia os teletransportes (`SoftTeleportTracePatch`, `HardTeleportTracePatch` no `method_10`, `RescueInterceptPatch`).
- `InertionOffset` (`:667-670`) e `InertionUpdateOnCoef` (`:752-754`): virtuais vazios aqui; o `GClass494` implementa.

### 2.5 Comandos de movimento
- `GoToPoint` (duas assinaturas, `:491-499`) → buscador do estado **padrão**; `CurrentStateGoToPoint` (`:501-504`) → buscador do estado **atual** (usado pela porta). O TRL-DynamicSpawn faz prefix no `GoToPoint` (`NoTeleportPatch`).
- `GoToByWay` (`:378-381`): segue um caminho pronto. `GoToPointNoWay` (`:372-376`): sem chamador.
- `RecalcWay` (`:534-541`): recalcula até o alvo (chamado ao mudar o NavMesh por obstáculo, `BotNavMeshCutterController`, e pelo destravamento do SAIN).
- `Stop` (`:406-410`), `MovementPause`/`MovementResume` (`:392-404`), `SprintPause` (`:412-415`, usado pela porta), `Sprint` (`:432-450`: liga/desliga a corrida respeitando `NoSprint`), `SetTargetMoveSpeed` (`:452-455`), `SetPose` (`:427-430`), `DoProne` (`:383-390`, deitar; o VisceralCombat faz prefix).
- `SetMoverState` (`:506-509`) → máquina de estados (§4). `SetReachDist` (`:265-268`), `LastDestination` (`:260-263`), `LastTargetPoint` (`:511-514`), `PrevCorner` (`:516-519`), `GetWayPoints` (`:1001-1004`), `TryRelacePathAround` (`:1006-1009`, desvio de perigo e de mina), `FindPointFarThan` (`:1011-1014`), `GetCornersFromIndex` (`:1016-1019`): repassam ao seguidor de caminho (N06).
- `IsComeTo` (`:270-288`): chegou? Em cobertura, mede até o ponto de cobertura ignorando diferença de altura até `Y_APPROXIMATION` (0,7 m); senão usa o resto do caminho. Usado por 34 lugares (fins de nó de corrida, porta, UNTAR).
- `IsPointOnCurrentWay` (`:290-293`): usado pela fuga de mina.
- `ComputePathLengthToPoint` (`:417-425`) → `CalcPath` (`:457-474`): **aloca um `NavMeshPath` novo e o array de cantos a cada chamada**; usado por pedido de ajuda, presente, corpo a corpo e patrulha. O ramo "fora do NavMesh" monta um array e descarta.
- `ModifVectorByWallSide` (`:362-370`): sem chamador.
- `SetLastContex`, `CheckIsOnPoint`, `CheckCornerIndexByReachDist` (`:549-553`): abstratos, implementados nos filhos.

### 2.6 Vazios e depuração
- Vazios: `method_0` (`:314-316`), `method_1` (`:318-320`), `LateFixedUpdate` (`:358-360`), `method_5` (`:677-679`), `CheckForRecalcPath` (`:951-953`).
- `method_2` (`:322-335`): log de "parece travado" depois de 560 s parado (só com depuração). `method_3` (`:343-356`): log de "andou depois de parar"; sem chamador.
- Gizmos e depuração: `OnDrawGizmosPrevWay` (`:476-483`), `DrawVisionLines` (`:485-489`), `DrawSelectedGizmosWay` (`:521-527`), `DebugDrawLastPath` (`:529-532`), `CantFindWayErrorTraceLog` (`:543-547`).
- `method_13` (`:828-831`): fim de interação com porta → avisa o caminho.

---

## 3. Os movers concretos — `GClass494` e `GClass493`

**`GClass494`** (rótulo "BotMoverImpostor"), o mover de todos os bots exceto o BTR:
- Campos: `Gclass545_0` (contexto do último passo, §5), `Bool_0`/`IsImpostorWorks` (houve movimento aplicado com caminho), `CollisionFlags_0`/`Blocked` (bateu em algo), `Gclass497_0` (inércia, §5), `Float_0` (0,3, passo máximo, como literal).
- Construtor (`GClass494.cs:28-37`): cria a inércia e a reativa a cada troca de estado do mover (lambda `method_22`, `:193-197`).
- `Activate` (`:44-50`): assina `MovementContext.OnMotionApplied` → `method_21` e `OnWayChanged` → `method_20` (`:52-58`: caminho novo sem anterior → ponto fantasma no corpo).
- `method_21` (`:103-174`), **a cada movimento aplicado**: avança o ponto fantasma pelo deslocamento real (até 0,3 m), atravessando cantos se sobrar distância; aplica a inércia; regruda no NavMesh (`SetPlayerToNavMesh`) e grava no depurador (`Debuger.AddDebugPos`).
- `SetLastContex` (`:70-86`): guarda direção, resto, alvo e próximo caminho. `CheckIsOnPoint` (`:88-101`): sem direção → avança o canto. `CheckCornerIndexByReachDist` (`:65-68`): sempre verdadeiro.
- `InertionOffset` (`:176-183`), `InertionUpdateOnCoef` (`:39-42`): repassam à inércia. `OnDrawGizmosPrevWay` (`:60-63`). `Dispose` (`:185-191`).

**`GClass493`** (rótulo "BotMoverBTR"), o atirador do BTR:
- `ManualUpdate` (`GClass493.cs:34-55`): **teletransporta o bot para a torre do BTR em todo frame** e gira para o inimigo (ou para a frente da metralhadora). Postura de pé.
- `SetPose`, `Sprint`, `GoToByWay`, `SetLastContex` vazios; `CheckCornerIndexByReachDist` e `CheckIsOnPoint` sempre verdadeiros. Construtor `:8-11`.

---

## 4. Estados do mover — `GClass548`, `GClass547`, `EBotMoverState`

**`EBotMoverState`**: `Default` (1), `NearDoor` (2).

**`GClass547`** (rótulo "BotMoverState"): um estado = um seguidor de caminho (`PathController`/`PathControllerClass`) + um buscador (`PathFinder`/`BotPathFinderClass`) próprios, o estado (`State`/`EbotMoverState_0`) e o último alvo (`LastTargetPoint`/`Nullable_0`). Construtor `GClass547.cs:66-71`. **Cada bot tem dois seguidores e dois buscadores de caminho** (um por estado).

**`GClass548`** (rótulo "BotMoverStateMachine"):
- `Dictionary_0` com os dois estados (criados por `method_0`, `GClass548.cs:45-48`); `CurrentMoverState`/`Gclass547_0`; `DefaultMoverState`; `BotOwner_0`; `OnStateChanged` (delegate; o `GClass494` usa para reativar a inércia).
- `SetState` (`:50-70`): guarda o alvo do estado que sai; ao **voltar para `Default`**, refaz o caminho até o alvo (ou o último alvo) com `force: true` e cálculo pelo NavMesh nativo. Construtor `:37-43`.

---

## 5. Contexto, inércia e depuração — `GClass545`, `GClass497`, `GClass496`, `EBotLinkResult`

**`GClass545`** (rótulo "BotFrameMoveContext"): `DirectionMove`, `RemainDist`, `NextTargetPath`, `Used` (lidos pelo `method_21`); `PrevPosPlayer`, `PrevPosWay`, `TargetPos` (escritos e nunca lidos); `FrameIndex` (sem uso).

**`GClass497`** (rótulo "BotMoverInertion"): faz o bot **abrir a curva** em vez de virar em quina.
- `AddToInertion` (`GClass497.cs:49-91`): acumula o ângulo de mudança de direção (`Float_0`, limitado a ±85°, `CLAMP_ANG`, via `method_2`, `:124-135`), reduz o avanço pelo cosseno do ângulo, joga a sobra para o lado (`Vector3_1`, limitado a 0,3 m, `MAX_INERTION`) e a dissipa por `InertiaonDownSpeed`; o ângulo volta a zero por `_collectedAngDownSpeed` (`method_1`, `:103-122`). Os dois vêm do `BotOwner` (`InertiaonDownSpeedTEMP`, `CollectedAngDownSpeedTEMP`). `Vector3_0`: último avanço.
- `Activate` (`:33-41`): troca o caminho assinado (`PathControllerClass`); caminho novo → `method_0` (`:98-101`) → `DropOffset` (`:43-47`). `GetOffset` (`:93-96`), `UpdateOnCoef` (`:142-145`), `Dispose` (`:137-140`). Construtor `:28-31`.

**`GClass496`** (rótulo "BotMoverDebug"): anel de 100 posições (`Struct14_0`, `Int_0` = 100, índice `Int_1`) com `Struct14` (`WayPos`, `Pos`, `StartPos`, `Type`). `AddDebugPos` (`GClass496.cs:77-91`) roda **a cada movimento aplicado** (só cópia de struct, sem alocação). `OnDrawGizmosPrevWay` (`:29-57`), `CantFindWayErrorTraceLog` (`:59-75`, monta string só com rastreio ligado), `method_0` (`:93-112`, cor por resultado).

**`EBotLinkResult`**: `complete`, `fail`, `superFail` (vira teletransporte), `extraConnect`.

---

## 6. `GClass492` — desvio entre bots

Rótulo: "BotLocalAvoidance".
- `ManualUpdate` (`GClass492.cs:48-92`), todo frame, fora do estado de porta: percorre os bots do **mesmo voxel** (`curVoxel.BotsInside`, lista); para cada vivo, fora de porta, na mesma altura (±0,5 m) e a menos de 2,52 m (`Float_5`) no ponto fantasma: se também estão a menos de 2,1 m (`Float_4`), calcula o lado de desvio (girando 90° se o outro está quase na frente, cosseno 0,985) e, **se os dois têm caminho**, empurra um para cada lado (`method_1`).
- `method_1` (`:108-118`): soma o empurrão (`Float_2` = 1,2 × dt), limitado a 0,3 m (`Float_3`), em `Vector3_1`/`NotLinkedOffset`; liga `Bool_0`. `Float_0`: até quando o desvio fica ativo (0,15 s).
- `method_0` (`:94-106`): sem vizinho, o desvio decai (`Float_1` = 0,9 × dt).
- `UpdateTotal` (`:120-123`) → `Vector3_0`/`TotalOffset` (sem chamador externo). `DropOffset` (`:125-129`): zera (chamado também por dois patches do SAIN). Construtor `:42-46`. `Bool_1`: sem uso.
- **Para o Cortex:** a correção do N03 ("bots ignoram colisão entre si") vale para a **física**; no caminho existe desvio, limitado ao voxel e a bots que estão andando. Dois bots parados podem se sobrepor.

---

## 7. `BotSteering` e `EBotSteering` — o giro

**`EBotSteering`** (`EFT/EBotSteering.cs`): `ToDestPoint` (olhar para o destino), `ToMovingDirection` (para onde anda), `ToCustomPoint` (um ponto), `Direction` (uma direção).

**`BotSteering`**, criado por `Create` (`BotSteering.cs:46-53`) em `BotOwner.Create`; zumbis (`UseSimpleAnimator`) recebem o `GClass498`.
- **Estado:** `LookDirection_1`/`LookDirection` (para onde quer olhar), `SteeringMode`, `Speed` (graus/s do giro horizontal), `CustomPoint`, `CustomDirection`, `FirstTurnSpeed` (160), `FirstTurnBigSpeed` (320), `TurnSpeedSprint` (200), `BlockSteering` (`BLOCK_STEERING`, trava tudo), `Player`, `OwnerTransform`, `IsErrorLogged` (marca, sem log). `IsErrorDirectionLog`: sem uso.
- Construtor (`:55-61`) e `Activate` (`:63-68`): leem as velocidades do arquivo.
- **Comandos:** `LookToPoint` (`:85-88`, `:100-105`; padrão `BASE_ROTATE_SPEED` 270°/s; 33 chamadores vanilla, mais ORBIT, ICM e UNTAR), `LookToMovingDirection` (`:95-98`, `:107-111`; 23 chamadores), `LookToDirection` (`:113-126`; a mira usa 500°/s), `LookToPathDestPoint` (`:90-93`, `:128-132`; sem chamador externo). Todos definem a velocidade (`method_0`, `:148-151`) e o modo.
- `Steering` (`:179-276`), a cada passo físico:
  - **correndo com caminho → olha para onde corre**, sempre (`DirCurPoint`), a 200°/s (o ramo de primeira curva depende da largada morta, §2.2);
  - perto de porta → força `ToCustomPoint`;
  - senão, conforme o modo; `ToMovingDirection` só gira se a velocidade for ≥ 0,04 (`CanSteerToMovingDirection`, `:278-281`);
  - direção sem componente horizontal → mantém a anterior;
  - chama `SetXAngle(Speed)` e acerta o vertical (zero ou pela direção).
- `SetXAngle` (`:153-177`): gira no máximo `degPerSec × dt` rumo ao alvo (ou ao `LookedTransform` do bot); deitado e girando mais que `ANGLE_FOR_GETUP` (30° no Scav) → **levanta**; avisa a mira (`RotateX`).
- `SetYAngle` (`:75-83`): gira o vertical **de uma vez** (sem limite de velocidade); avisa a mira (`RotateY`). `SetYByDir` (`:134-137`) e `CalcYByDir` (`:139-146`): ângulo vertical a partir de uma direção.
- `ManualFixedUpdate` (`:70-73`) → `Steering`.
- O SAIN faz prefix em `Steering` (`SmoothTurnPatch`, pode pular) e `SetYAngle` (`BotSteeringPitchLimitPatch`).

**`GClass498`** (rótulo "BotSteeringWithConstrains"), zumbis:
- `SetXAngle` (`GClass498.cs:13-40`): o limite é **180° fixos por chamada**, sem multiplicar por `Time.deltaTime`: o zumbi vira praticamente na hora. Calcula um ângulo e descarta.
- `CanSteerToMovingDirection` (`:42-45`): sempre verdadeiro. Construtor `:8-11`.

---

## 8. `BotDoorOpener` — portas

Criado pelo `BotOwner`; não herda `GClass429`.

### 8.1 Estado
- **Constantes:** `DIR_SIDE_MAX_SQRT` (4), `MAX_DIST_SQR` (4 = 2 m), `CHECK_RUN_DIST_SQR` e `STOP_SPRINT_DIST_SQR` (27,04 = 5,2 m), `OPEN_DIST_SQR` (16 = 4 m), `INTERACT_PERIOD_BREACH` (2,7 s), `PERIOD_DOOR_OPEN` (3 s), `PERIOD_FOR_DOOR_FORCED_STAY_OPENED_AFTER_OPEN_BY_BOT` (15 s), `STOP_SPRINT_PERIOD` (4 s), `DIST_TO_INTERACT` (0,3), `DIST_SQR_TO_INTERACT` (0,09). Valores usados como literais.
- **Porta atual:** `CurrentDoorLink`/`HaveDoorToOpen`, `LookPoint` (ponto de interação visto de 2 m; lido pela observação e pela audição), `InteractPosition`, `NearDoor` (força meia velocidade no mover), `_lastFrameDoorInteractionStatus`.
- **Interação:** `Interacting`, `TraversingEnd`, `LastInteractingDoor`, `LastInteractingDoorState` (escrito, nunca lido), `ShallStartInteract`, `DoBreach`, `BreachRolledForCurrentDoor`, `EnteringDoorSequence`, `Single_0` (`WAIT_DOOR_OPEN_SEC`, padrão 2,5 s).
- **Tempos:** `SearchCloseDoorTime` (procura a cada 0,05 s), `NextWantPassCheck` (1,5 s), `ComeToDoorLast`, `NextWaitInteractedDoor`, `PrevFrameSDistToDoorInteractionPoint` e `LastSDistToDoorInteractPointUpdateTime` (detecta que parou de se aproximar).
- **Sem uso:** `NextStartStop`, `RefreshWayPeriod`.
- `Owner`; evento `OnEndInteract` (assinado pelo mover). Construtor `BotDoorOpener.cs:318-321`.

### 8.2 Detectar a porta — `UpdateDoorInteractionStatus`, `method_1`, `method_3`, `method_5`, `method_10`
- `UpdateDoorInteractionStatus` (`:375-405`), chamado **todo frame** pelos nós de movimento (6 nós vanilla, mais MoreBots):
  - já no estado de porta → `OpeningDoor`;
  - interagindo → zera o vertical e, ao vencer, encerra e dispara `OnEndInteract`;
  - a cada 0,05 s → `method_3`; se quer passar → `method_2` (vai até a porta).
- `method_1` (`:437-453`): portas do voxel atual (`NearDoorData.CurrentDoorLinks`); porta em uso por alguém → `method_0` (`:428-435`: para e espera se a porta ainda está até 90°). Sem porta atual → volta o mover para `Default`.
- `method_3` (`:485-526`):
  - pega a porta mais próxima (`method_5`, `:574-591`: menos de 2 m do meio da porta, ignorando a que ele mesmo abriu se ainda está aberta; `method_4`, `:568-572`, mede até o meio aberto ou fechado);
  - descarta se o batente está a mais de 10,4 m;
  - a menos de 5,2 m confere o alinhamento (`method_6`);
  - a menos de 4 m pergunta se o caminho cruza a porta (`method_10`); se não, tenta a segunda porta mais próxima.
- `method_6` (`:593-624`): se o bot olha quase de frente para a porta (cosseno 0,94 ≈ 20°) → não pode correr; senão, a menos de 5,2 m, **pausa a corrida por 4 s**.
- `method_10` (`:791-865`):
  - porta aberta por ele há menos de 15 s → não mexe (`method_9`, `:782-789`);
  - porta em outra altura (±0,6 m) → ignora;
  - porta sendo usada → pausa a corrida 2 s;
  - **o segmento do caminho (do bot até o destino) cruza a porta?** fechada → quer abrir; aberta e com a folha cruzando → quer fechar (`DoorActionType`).

### 8.3 Ir até a porta e interagir — `method_2`, `ManualUpdate`, `TraverseDoorLink`, `method_8`, `Interact`
- `method_2` (`:455-483`): sorteia **uma vez por porta** se vai arrombar (`BREACH_CHANCE_100`: 55% BEAR, 40% padrão para Scav); muda o mover para `NearDoor` e anda até o ponto de interação (0,3 m).
- `ManualUpdate` (`:323-373`), todo frame, **só no estado de porta**: a cada 1,5 s confirma que ainda quer passar (senão volta ao normal); porta sumiu ou em uso → volta; parou de se aproximar por 1 s → força a travessia; chegou (0,09 m²) e a porta pede interação → `TraverseDoorLink`.
- `TraverseDoorLink` (`:528-532`): reseta o sorteio de arrombar e chama `method_8`.
- `method_8` (`:737-780`): pausa a corrida 4 s e o movimento por `WAIT_DOOR_OPEN_SEC`; na segunda chamada dentro de 3 s, interage: fechada → arromba (se o sorteio e o **teste de sucesso da porta** passarem) ou abre; aberta → fecha.
- `Interact` (`:534-566`): evita interagir duas vezes na mesma porta em 1 s; ao abrir ou arrombar, marca a hora e **inicia a sequência de entrada** (`method_7`); define o fim (`2,7 s` arrombando, senão `WAIT_DOOR_OPEN_SEC`) e manda o `Player` interagir (`StartDoorInteraction`). Também chamado pelo nó `GClass259`.

### 8.4 A sequência de entrada — `method_7` e `Class184`
`method_7` (`:626-735`) só roda **sem inimigo na memória**. Monta dois pontos a 0,75 m de cada lado do vão e escolhe o mais longe do bot (o lado de dentro):
1. Olha para a frente (100 m adiante).
2. **3 s depois**: avança para o ponto de dentro (`CurrentStateGoToPoint`, forçado).
3. **1,5 s depois**: se chegou, para. Lança um raio de 10 m para o **primeiro lado** (sorteado: esquerda ou direita, 30 m ao lado a 5 m de profundidade); se há mais de 3 m livres, olha para lá por **1,2 s**.
4. Faz o mesmo para o **segundo lado**.
5. Volta o mover ao normal e olha para a direção do movimento.

Em cada etapa, se aparecer inimigo, aborta. As etapas são tarefas atrasadas do `AITaskManager` (N04a). **`Class184`** é a closure gerada pelo compilador: guarda `botDoorOpener_0`, `pointLookForward`, `pointAfterDoor`, `firstLookDirection`, `secondLookDirection`, `magnitude` (10 m) e as ações encadeadas (`action_0`, `action_1`, `action_2`). Cada etapa vira um método da closure: `method_0` (`:31-102`) é a etapa 2 (avançar), `method_1` (`:104-163`) a etapa 3 (primeiro lado), `method_2` (`:165-198`) a etapa 4 (segundo lado) e `method_3` (`:200-208`) a etapa 5 (encerrar). ⚠️ HIPÓTESE: a etapa 2 (`method_0`, `:31-102`) não confere se o bot morreu antes de ler a memória; se ele morrer nos 3 s de espera, o acesso pode falhar dentro do agendador. Conferir no log.

### 8.5 Outros
- `DogFightHaveNearestDoor` (`:407-426`): há porta fechada a menos de 1,2 m? (impede o recuo do dogfight, N04b).
- **Para o Cortex:** a sequência de entrada é curta, fixa e só sem inimigo. É a base para as doutrinas de CQB (fatiar o canto, entrar em dupla, cobrir o ponto cego), mas precisa de: tempos variáveis, entrada com inimigo **suspeito** (não só visto), coordenação entre dois bots na mesma porta e escolha de lado pelo cômodo, não por sorteio.

---

## 9. `BotNearDoorData`, `DoorInteractionStatus`, `DoorActionType`

**`BotNearDoorData`** (construtor primário, `BotNearDoorData.cs:7`):
- `CurrentDoorLinks` (`:21-28`): portas do voxel atual, ou a lista vazia `StubLinks`.
- `GetNearestDoor` (`:30-45`): porta a menos de 2 m (usado pela camada base, `BaseLogicLayerSimpleAbstractClass.method_10`).
- `Update` (`:17-19`): **vazio**, chamado **todo frame** pelo `BotOwner.UpdateManual`. `Activate` (`:12-15`) chama `Update`.
- `RecentlyClosedDoorCheckTime`: lido pela camada base (`InFightLogic`), **nunca escrito** (sempre 0).
- `DrawGizmosSelected` (`:47-54`).

**`DoorInteractionStatus`**: `CanRun` (1), `OpeningDoor` (2). **`DoorActionType`**: `none`, `wantClose`, `wantOpen`.

---

## 10. Patches de mods nesta área

| Alvo | Mod | Patch | Efeito (detalhe nos blocos dos mods) |
|---|---|---|---|
| `BotMover.ManualUpdate` | SAIN | `BotMoverManualUpdatePatch` (prefix, pode pular) | SAIN assume o mover |
| `BotMover.ManualFixedUpdate` | SAIN, ORBIT | `BotMoverManualFixedUpdatePatch`, `ManualFixedUpdateSkipPatch` (prefix, podem pular) | pulam o passo vanilla |
| `BotMover.Sprint` | SAIN | `SprintLookDirPatch` (prefix) | direção do olhar na corrida |
| `BotMover.method_9` | SAIN | `StopSetToNavMeshPatch` (prefix, pode pular) | evita o regrude |
| `BotMover.DoProne` | VisceralCombat | `ProneMoverDoPronePatch` (prefix, pode pular) | deitar com membros perdidos |
| `BotMover.GoToPoint` | TRL-DynamicSpawn | `NoTeleportPatch` (prefix) | evitar teletransporte |
| `BotMover.Teleport`, `BotMover.method_10` | ORBIT | `SoftTeleportTracePatch`, `HardTeleportTracePatch`, `RescueInterceptPatch` | rastreio e resgate de teletransporte |
| `BotSteering.Steering`, `BotSteering.SetYAngle` | SAIN | `SmoothTurnPatch`, `BotSteeringPitchLimitPatch` | giro suave, limite vertical |

---

## 11. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | Andando, o bot **pode olhar para qualquer lado** (o movimento é relativo à rotação). Correndo, não. | Progressão mirando, recuo de costas, fatiar canto: tudo viável no motor vanilla, desde que sem corrida. |
| C2 | Giro horizontal limitado (270°/s), vertical instantâneo. | A "reação" do Cortex (N04b: tempo de mira por ângulo) combina com esse limite; o vertical instantâneo é irreal, mas barato. |
| C3 | **Entrada em cômodo vanilla existe**, curta e só sem inimigo. | Base para CQB; o Cortex estende (inimigo suspeito, dupla, lado por geometria). |
| C4 | Arrombar: sorteio por porta + teste de sucesso da porta; 15 s sem mexer na porta que abriu; pausa de corrida perto de porta. | Regras para respeitar ou ajustar nas doutrinas de invasão. |
| C5 | O grude no NavMesh custa ≥2 buscas + 1 raio **por bot andando, por frame**; perder o NavMesh vira teletransporte (busca de até 100 m). | Maior custo fixo do movimento; candidato a LOD (bots longe com regrude espaçado) no Cortex. |
| C6 | Desvio entre bots existe só no mesmo voxel e entre bots com caminho. | Formações e duplas do Cortex precisam do próprio espaçamento. |
| C7 | Largada suave morta; `PathFinder` e vários campos sem uso; `NearDoorData.Update` vazio por frame. | Inventário de corte; sem custo relevante. |
| C8 | SAIN e ORBIT pulam o mover vanilla. | Ao substituir o SAIN, decidir se o Cortex usa o mover vanilla (com LOD) ou um próprio. |
| C9 | Cada bot tem **dois** seguidores e buscadores de caminho (normal e porta). | Memória por bot; ver o custo no N06. |
| C10 | `GClass474` assina de novo no `Dispose` (`+=`). | Bug vanilla do mesmo tipo do Rogue; impacto baixo (o mover morre junto). |
| C11 | `CalcPath` aloca um `NavMeshPath` por chamada. | Pequeno; evitar no Cortex. |

## 12. Pendências para os próximos blocos
1. **N05b:** `BotMemoryClass` (inclui `GoalEnemy`, `IsInCover`, `HaveEnemy` usados aqui), `BotTacticData`, `BotStandBy` (teletransporte no sono), `BotBoss.MoveSpeed`.
2. **N06:** `PathControllerClass` (seguidor de caminho, `onPathCornerChanged`, `CheckShouldMove`, `TryReplacePathAround`), `BotPathFinderClass` (`GoToPosition`), `GClass474` (o `+=` no `Dispose`), `BotRun.method_3`, `LookData.SetLookPointByHearing`, voxels (`VoxelesPersonalData`, `NavGraphVoxelSimple`).
3. **N10:** nós de movimento (`GClass191`, `GClass200`, `GClass236` com o sorteio de corrida por canto, `GClass259` porta, `GClass281`, `GClass286`, `GClass287`, `GClass304`).
4. **SAIN:** o mover próprio (`BotPathDataManual`, `SAINMoverClass`), o giro suave, o limite vertical e o `StopSetToNavMeshPatch`.
5. **Em jogo:** medir o custo do regrude por bot andando; conferir a hipótese da etapa 2 da entrada em cômodo.

## Checklist de cobertura (N05a)
Conferida com `checar_cobertura.py` contra [`N05a-inventario-membros.md`](N05a-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
