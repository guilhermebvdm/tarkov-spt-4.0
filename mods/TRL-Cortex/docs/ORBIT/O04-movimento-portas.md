---
title: ORBIT — O04 — Movimento, portas, olhar e apoios
mod: ORBIT 1.2.1 (original) + forks 1.2.2 e 1.2.3 como delta
date: 2026-11-05
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-05)
executor: Claude (formato profundo)
---

# ORBIT — O04 — Movimento, portas, olhar e apoios

> Fonte: `mods/ORBIT/original` (caminhos relativos a essa pasta). Lista: [`O04-lista-arquivos.txt`](O04-lista-arquivos.txt). Inventário: [`O04-inventario-membros.md`](O04-inventario-membros.md) (12 arquivos, 2529 linhas).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O ORBIT troca o motor de movimento do jogo.** Enquanto ele comanda o bot, o movimento original fica desligado, e o bot anda pelo mesmo caminho de controle de um jogador humano. Por isso a movimentação parece mais natural.
- **Porta é o assunto mais difícil do bloco.** Os comentários do código registram muita tentativa e erro: o bot precisa parar, ficar em pé, soltar o movimento e esperar a animação, senão a porta nunca abre e ele atravessa a folha.
- **Bot preso tem escada de socorro.** Primeiro tenta escalar e pular, depois recalcula o caminho e fecha as portas que abriu, e por último teleporta, só se nenhum humano puder ver.
- **Bot nascido em pedaço solto do mapa é detectado e resgatado.** Essa busca já derrubou o FPS em Streets na versão 1.2.0, quando rodava a cada frame. Virou lição: tentar de novo com espera crescente.
- **Risco no coop:** abrir e fechar porta chega aos convidados, mas destrancar não usa esse caminho. Porta destrancada por bot pode ficar diferente no host e no convidado. Não testei em raid.
- **Sobra de código:** duas funções nunca usadas, uma delas com defeito, e informações de portas que não são limpas entre raids.
- **O custo por frame não foi medido.** O ORBIT tem um medidor próprio, mas ele estava desligado.

## 2. Respostas às perguntas do bloco

1. **O movimento próprio substitui o do jogo? Em que condições?** Sim, enquanto o bot está ativo no ORBIT, ou seja, fora de combate (§3).
2. **Como trata portas e bot preso?** Portas no §4, bot preso no §5.
3. **Quanto custa por frame?** Não medido. Pela leitura, o trabalho por bot é leve e sem alocação no caminho normal (§8).

## 3. O motor próprio — `MovementSystem`, `MovementContextHumanizePatch`, `ManualFixedUpdateSkipPatch` e `BotVaultingPatch`

`ManualFixedUpdateSkipPatch` (`Orbit/Patches/MovementFixes.cs:128`) desliga o movimento original para bots ativos. `MovementContextHumanizePatch` (`Orbit/Patches/MovementFixes.cs:106`) responde "não é IA" para eles, e o bot passa pela suavização usada em humanos. `BotVaultingPatch` (`Orbit/Patches/MovementFixes.cs:147`) libera a escalada para todos os bots.

`MoveToByPath` (`Orbit/Systems/MovementSystem.cs:120`) pede o caminho à fila, sem travar o frame. `UpdateMovement` (`Orbit/Systems/MovementSystem.cs:184`) segue o caminho de quina em quina e faz o resto:

- Antecipa a quina quando já vê a próxima, e o bot corta a curva como uma pessoa.
- Puxa o bot de volta com `pathDeviationSpring` (`Orbit/Systems/MovementSystem.cs:301`) se ele desvia, olhando só o plano, para não arrastar em rampa.
- Reduz a velocidade a 25% perto de porta.

**Âncora do motor original.** A cada frame, `LastGoodCastPoint` (`Orbit/Systems/MovementSystem.cs:89`) recebe a posição real do bot. Sem isso, um resgate do jogo teleportaria o bot para um ponto velho, às vezes o local de nascimento.

**Corrida.** `CanSprint` (`Orbit/Systems/MovementSystem.cs:892`) só libera fora de prédios, sem alvo de olhar e em caminho sem curvas fechadas. `SprintGate` (`Orbit/Helpers/SprintGate.cs:9`) barra scav sempre, e PMC Timmy.

⚠️ `IsAllowedByFaction` (`Orbit/Helpers/SprintGate.cs:11`) trata scav de jogador como scav, então ele nunca corre. Nos objetivos e na extração ele é tratado como PMC.

**Lógica a aproveitar:** caminho por quinas com mola, velocidade reduzida perto de porta e regras simples de corrida. Com motor próprio, é obrigatório manter a âncora do motor original.

## 4. Portas — `DoorSystem`, `DoorNavMesh`, `DoorRoutingDiag`, `DoorOpenWatch`, `Pending` e `DoorUnlockTracePatch`

`HandleDoors` (`Orbit/Systems/MovementSystem.cs:458`) olha as portas perto do bot. `IsBotApproachingDoor` (`Orbit/Systems/MovementSystem.cs:809`) só aceita a porta se a direção do bot cruza o vão, senão todo bot abriria toda porta do corredor. Também descarta porta em outro andar.

**A receita para abrir**, em `OpenDoor` (`Orbit/Systems/MovementSystem.cs:582`):

1. Parar de correr, ficar em pé e andar normal. O jogo ignora o pedido de quem corre, deita ou mira.
2. Pedir a interação com os dados validados pelo próprio jogo.
3. Parar de avançar por 1,25 s (`DoorInteractHoldSeconds`, `Orbit/Systems/MovementSystem.cs:353`). Qualquer movimento cancela a abertura. `HoldForDoorInteraction` (`Orbit/Systems/MovementSystem.cs:327`) recua um pouco, o que também tira o bot do arco da porta.
4. Esperar 1,5 s antes de tentar de novo na mesma porta. Repetir a cada frame fazia a porta nunca abrir.

**Colisão por porta.** `DoorSystem` (`Orbit/Systems/DoorSystem.cs:19`) liga a colisão entre bot e porta conforme o estado: fechada bloqueia, aberta deixa passar (`IsPassable`, `Orbit/Systems/DoorSystem.cs:44`). Substituiu o antigo "ignorar toda porta", que deixava bot atravessar folha trancada.

**Porta trancada.** `OpenCarver` (`Orbit/Helpers/DoorNavMesh.cs:51`) libera o caminho na malha, sem destrancar. Quando um PMC chega, o ORBIT destranca direto (`Unlock`, `Orbit/Systems/MovementSystem.cs:544`) e toca a animação da chave. Não exige chave: o caminho normal quebraria num bot sem chave. `CloseCarver` (`Orbit/Helpers/DoorNavMesh.cs:66`) devolve o bloqueio quando o esquadrão desiste.

**Estado da porta.** Interação de bot nunca termina sozinha no jogo. `TickDoorOpenWatches` (`Orbit/Systems/MovementSystem.cs:402`) confere depois de 3 s e grava o estado à mão (`DoorState`, `Orbit/Systems/MovementSystem.cs:445`).

**PMC abre sem chave, de propósito.** A chance vai de 10% (Timmy e Cautious) a 60% (VeryAggressive, `lockedDoor`, `Orbit/Plugin.cs:682`), e é de 100% quando o ponto é objetivo principal do esquadrão (`proba`, `Orbit/Systems/WaypointSystem.cs:1779`). Sala marcada é o tipo de lugar que entra nas células mais valiosas, e o próprio código cita salas marcadas (`_rawLockedDoors`, `Orbit/Systems/WaypointSystem.cs:97`).

⚠️ **Risco no coop.** Abrir e fechar passam por `vmethod_1`, que o FIKA envia aos convidados (`vmethod_1`, `FikaPlayer.cs:1361`). Já o destrancar direto e a gravação à mão não passam por lá, e o FIKA não escuta a troca de estado. Pela leitura, a porta pode ficar trancada no convidado enquanto o host manda abrir. Não testei em raid. A comparação de estado que o FIKA faz (`DoorState`, `FikaServer.Callbacks.cs:533`) só serve para reconexão, então não atenua isso em jogo.

⚠️ **Estado que sobra entre raids.** `DoorNavMesh` (`Orbit/Helpers/DoorNavMesh.cs:20`) é estático e não tem limpeza: guarda referências da raid anterior e a lista de portas abertas. O vazamento é pequeno, mas é o erro clássico de estado entre raids.

⚠️ Comentários velhos: o de `DoorNavMesh` ainda diz que bots ignoram a colisão das portas, e o de `DoorSystem` diz que o `WaypointSystem` lê a lista dele, o que não acontece.

⚠️ **Bot atravessando porta fechada.** `OpenDoor` desliga a colisão daquele bot com a porta (`IgnoreInteractionCollision`, `Orbit/Systems/MovementSystem.cs:630`). Quem devolve a colisão é a saída do estado de interação do jogo (`Exit`, `DoorInteractionStateClass.cs:96`), ou o `DoorSystem`, quando a porta muda de estado. Se o jogo ignora o pedido em silêncio, nenhum dos dois roda: a porta segue fechada e o bot passa. O comentário do próprio código descreve esse atravessar. Pela leitura, é a causa mais provável do que o usuário já viu em raid. O teleporte explica menos, porque é bloqueado quando um humano da lista está vendo. Sem prova em log: o de 02/11 não tem nenhum aviso `PHANTOM-WALKED`.

**Lógica a aproveitar:** a receita de abertura e a colisão por estado. Vale como lista de armadilhas do jogo, independente do desenho do Cortex.

## 5. Bot preso — `StuckRemediation`, `SoftStuckRemediation`, `HardStuckRemediation`, `PositionHistory` e `RollingAverage`

`StuckRemediation` (`Orbit/Systems/MovementSystem.cs:1249`) roda a cada 0,1 s e tem dois níveis:

| Nível | Quando | O que faz |
|---|---|---|
| Leve (`SoftStuckRemediation`, `Orbit/Systems/MovementSystem.cs:1266`) | Andou bem menos que o esperado para a velocidade | Em 1,5 s escala, em 3 s pula |
| Pesado (`HardStuckRemediation`, `Orbit/Systems/MovementSystem.cs:1343`) | Ficou no mesmo raio por tempo demais | Em 5 s fecha portas e recalcula, em 10 s teleporta, em 15 s desiste |

`PositionHistory` (`Orbit/Helpers/PositionHistory.cs:12`) e `RollingAverage` (`Orbit/Helpers/MiscHelpers.cs:98`) dão a referência. O raio depende da velocidade pretendida, para andar devagar de propósito não contar como preso.

`CloseRecentDoorsBehindAgent` (`Orbit/Systems/MovementSystem.cs:721`) fecha as portas que o bot abriu, porque porta aberta costuma prender. `RegisterPoiBlacklistAndMaybeCloseDoors` (`Orbit/Systems/MovementSystem.cs:694`) faz o mesmo se ele queima 3 alvos em 10 s.

**Teleporte com escalada.** `AttemptTeleport` (`Orbit/Systems/MovementSystem.cs:1435`) prefere um ponto ligado ao objetivo, depois perto de um colega. Se o bot volta a travar no mesmo lugar, salta para mais longe.

**Quem pode ver.** `TeleportSafe` (`Orbit/Systems/MovementSystem.cs:930`) recusa com humano a até 10 m, ou com visão de qualquer parte do corpo do bot.

⚠️ Essa conferência usa a lista fixa de humanos: quem entrou depois pode ver bot sumir. É o item 001.

⚠️ **Teleporte atravessa parede e porta trancada.** `RescueTeleportToConnectedPoint` (`Orbit/Systems/MovementSystem.cs:1023`) testa pontos em anéis de 4 a 45 m em volta do bot e só exige caminho completo até o objetivo. Não confere parede nem porta. Com o objetivo dentro de uma sala trancada, o ponto aceito fica dentro da sala, e o bot entra sem abrir nada. Para sair vale o mesmo, ou `RescueTeleportNearSquadmate` (`Orbit/Systems/MovementSystem.cs:1054`). Isso combina com o relato de um amigo do usuário (2026-11-05): bot dentro de sala trancada, que depois saiu sem abrir a porta, e sala marcada encontrada vazia. Pela leitura o caminho existe. Falta prova em log.

**Posição do usuário (2026-11-05):** não gosta do teleporte de resgate. Prefere bot mais inteligente, que acha sozinho como sair da situação ([perguntas §11](../perguntas-para-depois.md)).

## 6. Ilhas da malha — `MovementSystem`

`TryIdleIslandRescue` (`Orbit/Systems/MovementSystem.cs:976`) pega o bot parado 25 s longe do objetivo, e o teleporta uma vez. `TrySpawnIslandRescue` (`Orbit/Systems/MovementSystem.cs:1099`) pega quem nasceu em pedaço solto: depois de 30 s perto do nascimento, testa se alcança outro bot. Se não alcança nenhum, vai ao ponto alcançável mais próximo.

**Lição guardada no código.** A busca custa até "número de bots + 40" cálculos de caminho. Rodava a cada frame e derrubava o FPS em Streets na 1.2.0. `SpawnIslandRetryDelay` (`Orbit/Systems/MovementSystem.cs:1096`) agora espera 3 s, depois 5 s, depois 10 s, sem nunca desistir.

**Lógica a aproveitar:** detectar o problema direto, e tentar de novo com espera crescente. Trabalho caro nunca roda por frame sem freio.

## 7. Olhar e apoios — `LookSystem`, `PathHelper`, `SprintGate`, `ListHelpers`, `VectorExtensions`, `TimePacing`, `FramePacing`, `ColliderDistanceComparer` e `ControllerExtensions`

`LookSystem` (`Orbit/Systems/LookSystem.cs:15`) vira a cabeça para um ponto à frente no caminho, e ela chega à curva antes do corpo. `CalcForwardPoint` (`Orbit/Helpers/PathHelper.cs:75`) acha esse ponto. Quem precisa olhar para algo define o alvo e o sistema respeita.

`CalculatePathAngleJitter` (`Orbit/Helpers/PathHelper.cs:132`) mede as curvas do caminho, e `Segments2dIntersectXZ` (`Orbit/Helpers/PathHelper.cs:109`) testa o cruzamento do vão da porta.

`TimePacing` (`Orbit/Helpers/MiscHelpers.cs:50`) limita a frequência das tarefas. `ControllerExtensions` (`Orbit/Helpers/MiscHelpers.cs:170`) evita LINQ em leitura frequente.

⚠️ **Código morto.** `FramePacing` (`Orbit/Helpers/MiscHelpers.cs:73`) compara segundos com número de frames, e travaria para sempre. Nada usa. `MoveToDirect` (`Orbit/Systems/MovementSystem.cs:136`) só lança erro, e nada chama.

## 8. Custo e medição — `PerfMonitor`, `SoftTeleportTracePatch` e `HardTeleportTracePatch`

**Por frame, por bot ativo:** ajuste de postura, portas perto, seguir a quina, olhar e testes baratos de bot preso. Sem alocação no caminho normal. `NavMesh.Raycast` só roda a menos de 1 m da quina.

**Sem medição.** `PerfMonitor` (`Orbit/Helpers/PerfMonitor.cs:11`) grava FPS, travadas, coletas de memória e contadores a cada 30 s, mas "Performance logging" está desligado, e o log de 02/11 não tem nenhuma linha.

**Bom desenho de diagnóstico.** `SoftTeleportTracePatch` (`Orbit/Patches/MovementFixes.cs:16`) e `HardTeleportTracePatch` (`Orbit/Patches/MovementFixes.cs:65`) ficam em método por onde passam os bots normais. Eles saem na primeira linha com o debug desligado. O comentário registra outra queda de FPS na 1.2.0 quando montavam texto sempre.

## 9. Diferenças dos forks

Só `MiscHelpers.cs` muda: os forks 1.2.2 e 1.2.3 acrescentam `IsUnityNull`, do item 002, para detectar objeto Unity destruído. Os dois forks têm esse arquivo igual.

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| O4-C1 | Movimento pelo caminho de controle humano, com quinas e mola. | **Aproveitar a lógica**, mantendo a âncora do motor original. |
| O4-C2 | Receita de porta: preparar, parar, esperar, não repetir. | **Aproveitar a lógica**. É a lista de armadilhas do jogo. |
| O4-C3 | Colisão de porta conforme o estado. | **Aproveitar a lógica**. |
| O4-C4 | Destrancar e gravar estado fora do caminho do FIKA. | Toda mudança de porta passa pelo caminho sincronizado. Testar em coop. |
| O4-C5 | Bot preso em dois níveis, com teleporte só sem testemunha. | **Aproveitar a detecção** em S8-C2. A saída é o bot resolver sozinho, não teleportar. |
| O4-C11 | Bot entra em sala trancada sem chave, por teleporte ou pelo sorteio de porta. | Porta trancada é barreira real no Cortex: abre por chance, só com motivo de saque, e nunca é atravessada ([perguntas §11](../perguntas-para-depois.md)). |
| O4-C6 | Trabalho caro com espera crescente, nunca por frame. | Regra de desempenho do Cortex. |
| O4-C7 | Estado estático sem limpeza entre raids. | Todo estado da raid nasce e morre com ela. |
| O4-C8 | Regras de corrida: fora de prédio, sem alvo, caminho reto. | **Aproveitar a lógica**. |
| O4-C9 | Olhar à frente no caminho. | **Aproveitar a lógica**. |
| O4-C10 | Medidor interno leve e diagnóstico que não custa quando desligado. | Ter desde o início no Cortex. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `SoftTeleportTracePatch`

`typeof(BotMover).GetMethod(nameof(BotMover.Teleport))` · `GetTargetMethod`

### `HardTeleportTracePatch`

`typeof(BotMover).GetMethod(nameof(BotMover.method_10))` · `GetTargetMethod`

### `ManualFixedUpdateSkipPatch`

`typeof(BotMover).GetMethod(nameof(BotMover.ManualFixedUpdate))` · `GetTargetMethod` · `PatchPrefix`

### `BotVaultingPatch`

`typeof(Player).GetMethod(nameof(Player.InitVaultingComponent))` · `GetTargetMethod`

### `DoorUnlockTracePatch`

`typeof(WorldInteractiveObject).GetMethod(nameof(WorldInteractiveObject.Unlock))` · `GetTargetMethod`

### `MovementSystem`

`TargetEps` · `TargetEpsSqr` · `CornerWalkEpsSqr` · `CornerSprintEpsSqr` · `RetryLimit` · `_navJobExecutor` · `_moveJobs` · `_stuckRemediation` · `_humanPlayers` · `_waypointSystem` · `_rescuePath` · `_wpScratch` · `IsMovementTargetCurrent` · `ResetGait` · `MoveToDirect` · `MoveRetry` · `ScheduleMoveJob` · `StartMovement` · `CalcMoveDirection` · `HoldForDoorInteraction` · `DoorHoldMoveSpeed` · `DoorInteractHoldSeconds` · `DoorKeyUnlockMaxDistanceSqr` · `_pendingDoorOpens` · `DoorWatchTimeoutSeconds` · `DoorWatchMinPhaseDistance` · `DoorWatchKey` · `StartDoorWatch` · `_doorWatchRemoveBuffer` · `TickDoorOpenWatches` · `HandleDoors` · `OpenDoor` · `_doorInteractCooldown` · `DoorInteractCooldownSeconds` · `MaxRecentOpenedDoors` · `CloseDoorBehindMinDistance` · `CloseDoorBehindMaxDistance` · `RapidChurnWindowSeconds` · `RapidChurnThreshold` · `RegisterPoiBlacklistAndMaybeCloseDoors` · `CloseRecentDoorsBehindAgent` · `XzDistance` · `PathCrossLookaheadSegments` · `IsBotApproachingDoor` · `VerticalReachMeters` · `ForwardRayLength` · `DoorColliderRayLength` · `ResetPath` · `AssignPath` · `TeleportVisLayerMask` · `TeleportVisBodyParts` · `TeleportSafe` · `IdleRescueNoMoveRadiusSqr` · `IdleRescueThresholdSeconds` · `IdleRescueMinObjectiveDistSqr` · `IdleRescueRingRadii` · `SpawnIslandGraceSeconds` · `SpawnIslandMoveRadiusSqr` · `SpawnIslandMinReferenceDistSqr` · `SpawnIslandBotSafetyRadiusSqr` · `SpawnIslandWaypointSearchRadius` · `RescueTeleportToConnectedPoint` · `RescueTeleportNearSquadmate` · `minDistSqr` · `TryFindReachableWaypoint` · `IsPathComplete` · `IsClearOfPlayersAndBots`

### `DoorOpenWatch`

`Agent` · `RequestedAtTime` · `DoorPos` · `InitDistance` · `Kind`

### `StuckRemediation`

`_softRemediation` · `_hardRemediation` · `Update`

### `SoftStuckRemediation`

`SpeedThreshold` · `VaultAttemptDelay` · `JumpAttemptDelay` · `FailedDelay` · `Update`

### `HardStuckRemediation`

`StuckRadiusSqr` · `PathRetryDelay` · `TeleportDelay` · `FailedDelay` · `Update` · `Reset` · `reStuckRadiusSqr`

### `DoorSystem`

`_startedLocked` · `RegisterBot` · `UnregisterBot` · `HandleDoorStateChanged` · `SetIgnored`

### `LookSystem`

`MoveLookAheadDistSqr` · `MoveTargetProxmityDistSqr` · `Update` · `LookToPoint` · `LookToDirection` · `RandomDirectionInEllipse`

### `DoorNavMesh`

`_linksByDoorInstanceId` · `_linksByDoorId` · `_carverOpenedDoorIds` · `RegisterLink` · `GetLink` · `IsCarverOpened` · `LogLinkCensus`

### `DoorRoutingDiag`

`AfterDelaySeconds` · `_pending` · `_path` · `LogBefore` · `Snapshot` · `CarverStr`

### `Pending`

`Link` · `Origin` · `Target` · `Label` · `DueTime`

### `PathHelper`

`ClosestPointOnLine` · `TotalLength`

### `PositionHistory`

`_bufferSize` · `_positions` · `_writeIndex` · `_validCount` · `Update` · `GetDistanceSqr` · `Reset`

### `SprintGate`

`IsAllowedByFaction`

### `PerfMonitor`

`WindowSeconds` · `HitchThreshold` · `BigHitchThreshold` · `_windowStart` · `_frames` · `_sumDt` · `_maxDt` · `_hitches` · `_bigHitches` · `_gc0` · `SpawnIslandProbes` · `RallyWaypointsCreated` · `SweepJobsSubmitted` · `SweepJobsCompleted` · `SweepJobsDrained` · `NavJobsQueuedPeak` · `Reset` · `Tick`

### `ListHelpers`

`SwapRemove` · `SwapRemoveAt`

### `VectorExtensions`

`ToVector2` · `ToVector3`

### `TimePacing`

`Interval` · `_triggerTime` · `Blocked` · `Allowed`

### `FramePacing`

`_triggerCount` · `Blocked` · `Allowed`

### `RollingAverage`

`_buffer` · `_writeIndex` · `_sum` · `_count` · `_updatesSinceRecalc` · `Update` · `Recalculate` · `Reset`

### `ControllerExtensions`

`IsChangingWeaponNonLinq` · `HasAnyHandsActionNonLinq`

### `MovementContextHumanizePatch`

`GetTargetMethod`
